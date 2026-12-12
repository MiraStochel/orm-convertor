using Model.AbstractRepresentation;
using Model.QueryInstructions;
using Model.QueryInstructions.Conditions;
using Model.QueryInstructions.Enums;

namespace JakartaPersistence;

/// <summary>
/// The one rule about which join cannot repeat a row (decisions 227 and 229), asked by the
/// parser of a source that hands each entity over once and by the builder of a target that
/// does: a join onto the whole primary key of the joined entity brings at most one row of it
/// for each row so far, as a join along a single-valued association does - which reaches the
/// builder as exactly such a condition, FK(left) = PK(right) (decision 101).
/// </summary>
internal static class EntityJoinKey
{
    /// <summary>
    /// Whether the condition of a join equates every column of the joined entity's primary
    /// key with a value of another row - conjuncts beside the equalities only narrow -, so
    /// that the join brings at most one row of the entity for each row so far. False where
    /// the join has no condition or the entity no known key.
    /// </summary>
    /// <param name="condition">The condition of the join; null for a cross join.</param>
    /// <param name="alias">The name the joined entity is read under in the condition.</param>
    /// <param name="map">The map of the joined entity, where the conversion holds one.</param>
    public static bool IsJoinedOnto(ConditionNode? condition, string alias, EntityMap? map)
    {
        if (condition is null || map?.PrimaryKey is not { Parts.Count: > 0 } key)
        {
            return false;
        }

        var equated = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var pending = new Stack<ConditionNode>();
        pending.Push(condition);

        while (pending.Count > 0)
        {
            switch (pending.Pop())
            {
                case LogicalCondition { Operator: LogicalOperator.And } all:
                    foreach (var operand in all.Operands)
                    {
                        pending.Push(operand);
                    }

                    break;

                case ComparisonCondition { Operator: ComparisonOperator.Equal, Right: { } right } equality:
                    bool OfTheEntity(QueryOperand side)
                        => side is { IsColumn: true, IsAggregate: false } && string.Equals(side.Table, alias, StringComparison.OrdinalIgnoreCase);

                    if (OfTheEntity(equality.Left) != OfTheEntity(right))
                    {
                        equated.Add((OfTheEntity(equality.Left) ? equality.Left : right).Property!);
                    }

                    break;
            }
        }

        return key.Parts.All(part => equated.Contains(part.PropertyMap.ColumnName ?? part.PropertyMap.Property.Name));
    }
}

using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using Model.AbstractRepresentation;
using Model.QueryInstructions;
using Model.QueryInstructions.Conditions;

namespace AbstractWrappers;

/// <summary>
/// A property whose value code converts between the column and the object
/// (<see cref="PropertyMap.ValueConversion"/>, decision 223): the query representation carries
/// the column, not the conversion, so a query that compares, orders, groups or returns such a
/// property works with the value as stored where the source works with the converted one -
/// 'Y' where the source has true, cents where it has the amount, the cipher where it has the
/// text. Such a query is refused, naming the property and the conversion: wherever the column
/// stands - a condition, a key, a projection, a subquery, a definition - and wherever the
/// query hands the whole entity over, which is what the program receives at the top, as the
/// projection of the row or as a body without a projection (rule Q3).
/// </summary>
public abstract partial class AbstractQueryBuilder
{
    private bool GateConvertedValues(IReadOnlyList<QueryInstruction> body)
    {
        var read = new List<(EntityMap Map, PropertyMap Property)>();

        void Whole(EntityMap map)
        {
            foreach (var property in map.PropertyMaps.Where(p => p.ValueConversion is not null))
            {
                read.Add((map, property));
            }
        }

        void Column(EntityMap map, string column)
        {
            if (ColumnMember.ScalarOf(map, column) is { ValueConversion: not null } property)
            {
                read.Add((map, property));
            }
        }

        ReadColumns(body, new Dictionary<string, EntityMap>(StringComparer.OrdinalIgnoreCase), top: true, Column, Whole);

        foreach (var definition in gatedDefinitions)
        {
            ReadColumns(Unwrap(definition.Body.Instructions), new Dictionary<string, EntityMap>(StringComparer.OrdinalIgnoreCase), top: false, Column, Whole);
        }

        foreach (var (map, property) in read.Distinct())
        {
            Report(
                ConversionRecordKind.Failure,
                $"The query reads the property '{map.Entity.Name}.{property.Property.Name}', whose value {property.ValueConversion} converts between the column and the object, which the query representation does not carry; compared, ordered or returned without it, the value is the stored one, not the one the source works with; no artifact was generated.",
                QueryFeature.Expression,
                map.Entity.Name,
                property.Property.Name);
        }

        return read.Count == 0;
    }

    /// <summary>
    /// A member of an entity that left the model with the construct that maps it
    /// (<see cref="EntityMap.ExcludedMembers"/>, decisions 177 and 230) - a formula, a column
    /// of a secondary table, a component, a member inherited from a class the source maps as
    /// no entity: the entity has no property and no column of the name, and a query that
    /// names it would go out naming a column no table has, for the compiler, the framework or
    /// the server to refuse. It is refused here, naming the member and the construct, wherever
    /// the name stands. A query that hands the whole entity over is not: it returns the rows
    /// of the source as an entity poorer by the member, which the loss at the mapping says.
    /// </summary>
    private bool GateExcludedMembers(IReadOnlyList<QueryInstruction> body)
    {
        var named = new List<(EntityMap Map, string Member)>();

        void Column(EntityMap map, string column)
        {
            if (map.ExcludedMembers.ContainsKey(column) && ColumnMember.TypedBy(map, column) is null)
            {
                named.Add((map, map.ExcludedMembers.Keys.First(key => string.Equals(key, column, StringComparison.OrdinalIgnoreCase))));
            }
        }

        ReadColumns(body, new Dictionary<string, EntityMap>(StringComparer.OrdinalIgnoreCase), top: true, Column, _ => { });

        foreach (var definition in gatedDefinitions)
        {
            ReadColumns(Unwrap(definition.Body.Instructions), new Dictionary<string, EntityMap>(StringComparer.OrdinalIgnoreCase), top: false, Column, _ => { });
        }

        foreach (var (map, member) in named.Distinct())
        {
            Report(
                ConversionRecordKind.Failure,
                $"The query names '{map.Entity.Name}.{member}', a member the entity does not carry in the model: it is mapped by {map.ExcludedMembers[member]}. The entity has no column of that name, and a query emitted over it would name a column no table has; no artifact was generated.",
                QueryFeature.Expression,
                map.Entity.Name,
                member);
        }

        return named.Count == 0;
    }

    /// <summary>
    /// Walks every place of a query that reads a column of an entity - a condition, a key, a
    /// projection, a subquery, the bodies a set operation joins - and tells
    /// <paramref name="column"/> the entity and the name, and <paramref name="whole"/> the
    /// entity the query hands over whole at the top: the projection of the row, or a body
    /// without a projection (rule Q3).
    /// </summary>
    private void ReadColumns(
        IReadOnlyList<QueryInstruction> body,
        Dictionary<string, EntityMap> enclosing,
        bool top,
        Action<EntityMap, string> column,
        Action<EntityMap> whole,
        Func<string, EntityMap?>? resolve = null)
    {
        var aliases = ScopeAliases(body, enclosing, resolve ?? EntityFor);

        void Operand(QueryOperand? operand)
        {
            if (operand is null)
            {
                return;
            }

            if (operand.IsColumn && operand.Table is { } table && aliases.TryGetValue(table, out var map))
            {
                if (operand.Property == "*")
                {
                    if (top && !operand.IsAggregate)
                    {
                        whole(map);
                    }
                }
                else
                {
                    column(map, operand.Property!);
                }
            }

            if (operand.SubQuery is { } nested)
            {
                ReadColumns(Unwrap(nested.Instructions), aliases, top: false, column, whole, resolve);
            }

            if (operand.Expression is { } expression)
            {
                foreach (var leaf in expression.Leaves())
                {
                    Operand(leaf);
                }

                foreach (var branch in expression.Branches ?? [])
                {
                    Condition(branch.When);
                }
            }

            foreach (var value in operand.Values ?? [])
            {
                Operand(value);
            }
        }

        void Condition(ConditionNode? node)
        {
            switch (node)
            {
                case ComparisonCondition comparison:
                    Operand(comparison.Left);
                    Operand(comparison.Right);
                    break;
                case LogicalCondition logical:
                    foreach (var inner in logical.Operands)
                    {
                        Condition(inner);
                    }

                    break;
                case NotCondition negation:
                    Condition(negation.Operand);
                    break;
            }
        }

        foreach (var instruction in body)
        {
            switch (instruction)
            {
                case ProjectInstruction projection:
                    Operand(projection.Operand);
                    break;
                case OrderByInstruction order:
                    Operand(order.Operand);
                    break;
                case GroupByInstruction grouping:
                    Operand(grouping.Key);
                    break;
                case SelectInstruction filter:
                    Condition(filter.Condition);
                    break;
                case HavingInstruction postFilter:
                    Condition(postFilter.Condition);
                    break;
                case JoinInstruction join:
                    Condition(join.OnCondition);
                    break;
                case SubQueryInstruction nested:
                    ReadColumns(Unwrap(nested.Instructions), aliases, top, column, whole, resolve);
                    break;
                case SetOperationInstruction operation:
                    ReadColumns(Unwrap(operation.Left.Instructions), aliases, top, column, whole, resolve);
                    ReadColumns(Unwrap(operation.Right.Instructions), aliases, top, column, whole, resolve);
                    break;
            }
        }

        // A body without a projection hands its source over whole (rule Q3).
        if (top
            && !body.OfType<ProjectInstruction>().Any()
            && !body.OfType<SetOperationInstruction>().Any()
            && body.OfType<FromInstruction>().FirstOrDefault() is { } source
            && aliases.TryGetValue(source.Alias ?? source.Table, out var root))
        {
            whole(root);
        }
    }
}

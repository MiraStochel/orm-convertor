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
        ReadConvertedValues(body, new Dictionary<string, EntityMap>(StringComparer.OrdinalIgnoreCase), top: true, read);

        foreach (var definition in gatedDefinitions)
        {
            ReadConvertedValues(Unwrap(definition.Body.Instructions), new Dictionary<string, EntityMap>(StringComparer.OrdinalIgnoreCase), top: false, read);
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

    private void ReadConvertedValues(
        IReadOnlyList<QueryInstruction> body,
        Dictionary<string, EntityMap> enclosing,
        bool top,
        List<(EntityMap, PropertyMap)> read)
    {
        var aliases = ScopeAliases(body, enclosing, EntityFor);

        void Whole(EntityMap map)
        {
            foreach (var property in map.PropertyMaps.Where(p => p.ValueConversion is not null))
            {
                read.Add((map, property));
            }
        }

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
                        Whole(map);
                    }
                }
                else if (ColumnMember.ScalarOf(map, operand.Property!) is { ValueConversion: not null } property)
                {
                    read.Add((map, property));
                }
            }

            if (operand.SubQuery is { } nested)
            {
                ReadConvertedValues(Unwrap(nested.Instructions), aliases, top: false, read);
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
                    ReadConvertedValues(Unwrap(nested.Instructions), aliases, top, read);
                    break;
                case SetOperationInstruction operation:
                    ReadConvertedValues(Unwrap(operation.Left.Instructions), aliases, top, read);
                    ReadConvertedValues(Unwrap(operation.Right.Instructions), aliases, top, read);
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
            Whole(root);
        }
    }
}

using Model.QueryInstructions;
using Model.QueryInstructions.Conditions;

namespace AbstractWrappers;

/// <summary>
/// The tables a query reads, wherever they stand: the source and the joined tables of the
/// body, of every subquery in a condition, a projection or a join, of both sides of a set
/// operation and of every intermediate result - the walk <see cref="ModelDepth"/> makes, here
/// collecting names (decision 222).
/// </summary>
public static class QueryTables
{
    public static IReadOnlyList<string> Of(IEnumerable<QueryInstruction> instructions)
    {
        ArgumentNullException.ThrowIfNull(instructions);

        var tables = new List<string>();
        var pending = new Stack<object>(instructions);

        while (pending.Count > 0)
        {
            switch (pending.Pop())
            {
                case FromInstruction from:
                    tables.Add(from.Table);
                    break;
                case JoinInstruction join:
                    tables.Add(join.RightTable);
                    if (join.OnCondition is { } condition)
                    {
                        pending.Push(condition);
                    }

                    break;
                case ProjectInstruction projection:
                    pending.Push(projection.Operand);
                    break;
                case OrderByInstruction order:
                    pending.Push(order.Operand);
                    break;
                case GroupByInstruction grouping:
                    pending.Push(grouping.Key);
                    break;
                case SelectInstruction filter:
                    pending.Push(filter.Condition);
                    break;
                case HavingInstruction postFilter:
                    pending.Push(postFilter.Condition);
                    break;
                case SetOperationInstruction set:
                    pending.Push(set.Left);
                    pending.Push(set.Right);
                    break;
                case SubQueryInstruction subQuery:
                    foreach (var inner in subQuery.Instructions)
                    {
                        pending.Push(inner);
                    }

                    break;
                case WithInstruction definition:
                    pending.Push(definition.Body);
                    break;
                case NotCondition negation:
                    pending.Push(negation.Operand);
                    break;
                case LogicalCondition logical:
                    foreach (var operand in logical.Operands)
                    {
                        pending.Push(operand);
                    }

                    break;
                case ComparisonCondition comparison:
                    pending.Push(comparison.Left);
                    if (comparison.Right is { } right)
                    {
                        pending.Push(right);
                    }

                    break;
                case QueryOperand operand:
                    if (operand.Expression is { } expression)
                    {
                        pending.Push(expression);
                    }

                    if (operand.SubQuery is { } nested)
                    {
                        pending.Push(nested);
                    }

                    foreach (var value in operand.Values ?? [])
                    {
                        pending.Push(value);
                    }

                    break;
                case QueryExpression computed:
                    foreach (var leaf in computed.Leaves())
                    {
                        pending.Push(leaf);
                    }

                    foreach (var branch in computed.Branches ?? [])
                    {
                        pending.Push(branch.When);
                    }

                    break;
            }
        }

        return tables;
    }
}

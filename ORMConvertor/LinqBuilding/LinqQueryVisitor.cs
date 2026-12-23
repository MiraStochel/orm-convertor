using System.Globalization;
using System.Text.RegularExpressions;
using AbstractWrappers;
using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using Common.Convertors;
using Common.Naming;
using Model.AbstractRepresentation;
using Model.AbstractRepresentation.Enums;
using Model.QueryInstructions;
using Model.QueryInstructions.Conditions;
using Model.QueryInstructions.Enums;

namespace LinqBuilding;

/// <summary>
/// Writes query instructions as LINQ (decisions 022 and 118). Unlike the SQL visitor this one
/// is stateful: it reads <see cref="LinqScope"/> to know what the current lambda parameter
/// stands for. The chain is C# over the standard query operators, which both LINQ targets
/// share; what a provider spells on its own - the LIKE it offers beside the string methods,
/// a date difference, the shapes its translation refuses - is the hook of a subclass, one per
/// target, so that the spelling the query takes is the spelling the provider translates.
/// </summary>
/// <param name="members">How a column is reached as a member of its entity in this target's LINQ (decision 118).</param>
/// <param name="typing">The typed view of the query's expressions the builder's gate filled (decision 107): the scalar of a CASE without an ELSE, which C# needs to spell its null.</param>
public abstract class LinqQueryVisitor(
    LinqScope scope,
    ILinqMembers members,
    Action<ConversionRecordKind, string, QueryFeature?> report,
    Func<SubQueryInstruction, ComparisonOperator, string?> renderSubQuery,
    ExpressionTyping typing,
    LinqQueryVisitor? outer = null)
    : IQueryVisitor
{
    public LinqScope Scope { get; } = scope;

    /// <summary>How a column is reached as a member of its entity (decision 118).</summary>
    protected ILinqMembers Members { get; } = members;

    /// <summary>The typed view of the query's expressions the builder's gate filled (decision 107).</summary>
    protected ExpressionTyping Typing { get; } = typing;

    /// <summary>
    /// The limits the conversion runs under (decision 194), lent by the builder: the text of an
    /// operand is held to <see cref="ParseLimits.MaxQueryTextLength"/> as it is written, because
    /// a comparison tested for NULL writes its operand twice and an operand that nests such a
    /// comparison doubles at every level.
    /// </summary>
    public ParseLimits Limits { get; set; } = ParseLimits.Default;

    /// <summary>
    /// Whether the cap on the text was reached in this chain, held by the outermost visitor so
    /// that the nested scopes of one query report it once (decision 066).
    /// </summary>
    private bool TextCapped
    {
        get => outer?.TextCapped ?? textCapped;
        set
        {
            if (outer is not null)
            {
                outer.TextCapped = value;
            }
            else
            {
                textCapped = value;
            }
        }
    }

    private bool textCapped;

    /// <summary>
    /// True while the final projection of the chain is being written - the Select the rows
    /// come back through -, where a provider may evaluate an expression on the client rather
    /// than translate it (decision 118); set by the builder's projection step.
    /// </summary>
    public bool InProjection { get; set; }

    /// <summary>The provider and its version, as the records name it: "EF Core 10", "NHibernate 5.7.0".</summary>
    protected abstract string Provider { get; }

    /// <summary>
    /// True while the argument of an aggregate is being written: the lambda there ranges
    /// over the elements of the group, so a column is a member of the element rather than
    /// a key of the grouping.
    /// </summary>
    private bool insideAggregate;

    /// <summary>
    /// True while a value is being written whose NULL sources an enclosing guard already
    /// tests (<see cref="GuardedConcatenation"/>): a concatenation inside it is written bare,
    /// and anything that is NULL on a condition of its own - COALESCE, CASE, an aggregate, a
    /// list - starts afresh.
    /// </summary>
    private bool nullTested;

    /// <summary>The escape character of the LIKE whose pattern is being written (decision 107); null outside a pattern.</summary>
    private string? patternEscape;

    /// <summary>The C# type the element of the next aggregate is lifted into, for the left side of a <c>??</c> (<see cref="Lifted"/>); null otherwise.</summary>
    private string? liftedElement;

    /// <summary>Whether the alias belongs to this scope or one enclosing it (decision 061).</summary>
    public bool Knows(string alias) => Scope.Aliases.Contains(alias) || outer?.Knows(alias) == true;

    /// <summary>
    /// The entity behind a table name, lent by the builder (decision 119): a quantified
    /// comparison asks it about the column a subquery projects after that subquery's scope
    /// has closed. Null until the builder sets it, in which case every such column may hold
    /// NULL as far as the visitor knows.
    /// </summary>
    public Func<string, EntityMap?>? EntityByName { get; set; }

    /// <summary>
    /// Whether the provider carries C#'s two-valued logic into the SQL it writes. EF Core does:
    /// the negation inside its NOT EXISTS for All() holds over a NULL on either side, which is
    /// exactly what makes All() select the rows SQL's ALL selects. A provider that writes the
    /// negation as SQL's NOT (NHibernate 5.7.0) leaves the NULL unknown, so All() keeps rows
    /// ALL drops, and the lambda has to test for the NULL itself (decision 119).
    /// </summary>
    protected virtual bool CompensatesNullSemantics => true;

    /// <summary>
    /// Whether the provider writes Sum as COALESCE(SUM(x), 0) - the sum Enumerable.Sum gives
    /// over no values -, where SQL's SUM over no values is NULL (decision 155). EF Core 10.0.10
    /// does, over a group and in a subquery alike, whatever the type of the element; NHibernate
    /// 5.7.0 writes the bare sum. Where it does, a SUM is written in a shape that is NULL over
    /// no values, and COALESCE(SUM(x), 0) as the plain Sum it is.
    /// </summary>
    public virtual bool CoalescesSum => true;

    /// <summary>
    /// True while the SUM inside COALESCE(SUM(x), 0) is being written (decision 155): the
    /// aggregate over the group, or the scalar subquery whose chain the builder renders, ends
    /// in the plain Sum rather than in a shape that is NULL over no values.
    /// </summary>
    public bool WritesCoalescedSum { get; private set; }

    /// <summary>Whether the builder writes a query of nothing but aggregates over one group (decision 246), which decides what the record of an ungrouped aggregate says; the builder sets it.</summary>
    public bool WritesWholeResultAggregates { get; set; }

    /// <summary>Puts a record on the builder's channel; a Fallback says the provider does not translate the shape (decision 113).</summary>
    protected void Report(ConversionRecordKind kind, string reason, QueryFeature? feature) => report(kind, reason, feature);

    public string Visit(FromInstruction instr) => Scope.Param;

    public string Visit(ProjectInstruction instr) => Operand(instr.Operand);

    public string Visit(SelectInstruction instr) => instr.Condition.Accept(this);

    public string Visit(HavingInstruction instr) => instr.Condition.Accept(this);

    /// <summary>The value a key selector of GroupBy returns (decision 113): a column, or an expression over the row.</summary>
    public string Visit(GroupByInstruction instr) => Operand(instr.Key);

    public string Visit(OrderByInstruction instr) => Operand(instr.Operand);

    /// <summary>The condition of a join, which the builder places itself (decision 113); a cross join has none (decision 196).</summary>
    public string Visit(JoinInstruction instr) => instr.OnCondition?.Accept(this) ?? string.Empty;

    /// <summary>
    /// The set operations LINQ names, exhaustively. ExceptAll has no LINQ method and used to
    /// fall into the Except branch, which deduplicates rows the source keeps - a silent change
    /// of meaning of exactly the kind decision 004 forbids, closed here by decision 053.
    /// </summary>
    public string Visit(SetOperationInstruction instr)
    {
        switch (instr.OperationType)
        {
            case SetOperationType.Union: return "Union";
            case SetOperationType.UnionAll: return "Concat";
            case SetOperationType.Intersect: return "Intersect";
            case SetOperationType.Except: return "Except";
            default:
                report(
                    ConversionRecordKind.Fallback,
                    $"The set operation {instr.OperationType} has no LINQ form",
                    QueryFeature.SetOperation);
                return string.Empty;
        }
    }

    /* ---- conditions in SQL's three-valued logic (decision 156) ----------------------- */

    // A condition of SQL, HQL and JPQL selects where it is true and drops a row where it is
    // false or unknown; a C# predicate has two values, and both providers carry them into
    // the SQL they write - EF Core 10.0.10 compensates ==, != and every negation for NULL,
    // NHibernate 5.7.0 == and != (measured, EFCore/EFCoreNullSemanticsProviderTest). So a
    // condition is written as the predicate that is true exactly where it is true, and under
    // NOT as the one true exactly where it is false: the negation goes down to the
    // comparisons by De Morgan, as a quantifier's does (decision 119), and the provider is
    // given no ! over anything it would compensate. A side that may be NULL is tested where
    // the predicate would otherwise hold over it.

    public string Visit(ComparisonCondition cond) => Holds(cond);

    /// <summary>The predicate that is true exactly where the comparison is true in SQL.</summary>
    private string Holds(ComparisonCondition cond)
    {
        // EXISTS carries its subquery as the left operand, the way IS NULL carries its
        // column (decisions 002 and 061). LINQ's EXISTS is Any() on the nested chain; the
        // chain itself is the builder's to render, and null means it refused.
        if (cond.Operator == ComparisonOperator.Exists)
        {
            var sub = renderSubQuery(cond.Left.SubQuery!, cond.Operator);
            return sub is null ? string.Empty : $"{sub}.Any()";
        }

        if (cond.Quantifier is not null)
        {
            return QuantifiedComparison(cond);
        }

        // A null test over a scalar subquery (decision 156): the chain's terminal aggregate is
        // a value C# may type as one that cannot be null, so it is lifted.
        if (cond.Operator is ComparisonOperator.IsNull or ComparisonOperator.IsNotNull && cond.Left.IsSubQuery)
        {
            var tested = Lifted(cond.Left);
            return tested.Length == 0 ? tested : $"{tested} {(cond.Operator == ComparisonOperator.IsNull ? "==" : "!=")} null";
        }

        if (cond.Left.IsSubQuery || cond.Right?.IsSubQuery == true)
        {
            return SubQueryComparison(cond);
        }

        // The left side is rendered by the branch that writes it: a relational comparison
        // renders it beside the right side, and rendering it here as well would render an
        // operand that nests another comparison twice at every level of the nesting.
        if (cond.Operator == ComparisonOperator.IsNull)
        {
            return $"{Operand(cond.Left)} == null";
        }

        if (cond.Operator == ComparisonOperator.IsNotNull)
        {
            return $"{Operand(cond.Left)} != null";
        }

        if (cond.Right is null)
        {
            // Unreachable: the template refuses such a tree before any step runs
            // (decision 053). Reported rather than substituted, because a tautology in
            // place of a filter returns rows the source excluded.
            report(ConversionRecordKind.Failure, $"Operator {cond.Operator} has no right operand; the query was not generated.", QueryFeature.Filtering);
            return string.Empty;
        }

        if (cond.Operator == ComparisonOperator.Like)
        {
            return Like(Operand(cond.Left), cond.Right, cond.Escape);
        }

        if (cond.Operator == ComparisonOperator.In)
        {
            var left = Operand(cond.Left);

            // IN over enumerated values (decision 074) turns around into Contains on an
            // inline array of constants, which the provider translates back to IN (...). The
            // subquery right side went through SubQueryComparison above; anything else is
            // unreachable, because the template's gate refuses it (decisions 061 and 074).
            if (cond.Right.IsValueList)
            {
                return $"{ValueList(cond.Right, NullableElementType(cond.Left), cond.Left)}.Contains({left})";
            }

            // A collection parameter turns around the same way (decision 083): the sequence
            // the caller binds is the receiver, which is the shape the source wrote in the
            // first place when the source was LINQ. The sequence is declared over the plain
            // scalar (decision 083), and IEnumerable<int> has no Contains that takes an
            // int?, so a nullable column offers its value - which the provider translates as
            // the column itself, and IN never matches a NULL anyway.
            if (cond.Right.IsParameter && cond.Right.Parameter!.IsCollection)
            {
                var member = NullableElementType(cond.Left) is null ? left : $"{left}.Value";
                return $"{QueryParameterNaming.IdentifierFor(cond.Right.Parameter!)}.Contains({member})";
            }

            report(ConversionRecordKind.Failure, "An IN whose right side is neither a subquery, a list of values nor a collection parameter has no LINQ form; the query was not generated.", QueryFeature.Filtering);
            return string.Empty;
        }

        return Tested($"{Beside(cond.Left, cond.Right)} {Operator(cond.Operator)} {Beside(cond.Right, cond.Left)}", cond.Operator, cond.Left, cond.Right);
    }

    /// <summary>
    /// The predicate that is true exactly where the condition is false in SQL - the place a
    /// NOT selects: a negation is the condition under it, a conjunction the disjunction of
    /// where its parts fail and the other way round, a comparison the one of the negated
    /// operator (a NULL leaves both unknown), a quantified comparison its De Morgan
    /// (decision 119), and LIKE, IN and EXISTS their negation where the value is there.
    /// </summary>
    private string Fails(ConditionNode node)
    {
        // Where no value may be NULL the two logics agree, and the negation stands as written.
        if (MeetsNoNull(node))
        {
            return $"!({node.Accept(this)})";
        }

        switch (node)
        {
            case NotCondition negation:
                return negation.Operand.Accept(this);

            case LogicalCondition junction:
                return Junction(junction.Operands, junction.Operator == LogicalOperator.And ? LogicalOperator.Or : LogicalOperator.And, Fails);

            case ComparisonCondition { Quantifier: not null } quantified:
                return Visit(quantified.NegatedQuantified());

            case ComparisonCondition { Operator: ComparisonOperator.Exists } exists:
                var sub = renderSubQuery(exists.Left.SubQuery!, exists.Operator);
                return sub is null ? string.Empty : $"!{sub}.Any()";

            case ComparisonCondition { Operator: ComparisonOperator.IsNull } isNull:
                return Holds(isNull with { Operator = ComparisonOperator.IsNotNull });

            case ComparisonCondition { Operator: ComparisonOperator.IsNotNull } isNotNull:
                return Holds(isNotNull with { Operator = ComparisonOperator.IsNull });

            case ComparisonCondition { Operator: ComparisonOperator.In, Right.IsSubQuery: true } inSubQuery:
                return NotInSubQuery(inSubQuery);

            case ComparisonCondition { Operator: ComparisonOperator.Like or ComparisonOperator.In } predicate:
                var held = Holds(predicate);
                if (held.Length == 0)
                {
                    return held;
                }

                return MayBeNull(predicate.Left) ? $"!({held}) && {NotNullTest(predicate.Left)}" : $"!({held})";

            case ComparisonCondition comparison when comparison.Operator.IsRelational():
                return Holds(comparison with { Operator = comparison.Operator.Negated() });

            default:
                return $"!({node.Accept(this)})";
        }
    }

    /// <summary>
    /// A comparison with the tests that keep it from holding over a NULL: equality, which
    /// C# makes true over two NULLs, needs one side tested where both may be NULL, and
    /// inequality, which C# makes true over one NULL, each side that may be NULL. The other
    /// operators are false over a NULL in C# already, as SQL leaves them unknown.
    /// </summary>
    private string Tested(string comparison, ComparisonOperator op, QueryOperand left, QueryOperand right)
    {
        // The value of the row around a correlated join beside a value of the joined row: its
        // null test is the one the provider may leave out of the join it makes (decision 156).
        var lost = InCorrelatedJoin && DropsOuterNullTestOfCorrelatedJoin && ReadsOwnRow(left) != ReadsOwnRow(right)
            ? ReadsOwnRow(left) ? right : left
            : null;

        var tests = new List<QueryOperand>();
        if (op == ComparisonOperator.Equal && MayBeNull(left) && MayBeNull(right))
        {
            // Either side keeps two NULLs from matching, so the joined row's is tested there.
            tests.Add(ReferenceEquals(lost, left) || (left.IsSubQuery && !right.IsSubQuery) ? right : left);
        }
        else if (op == ComparisonOperator.NotEqual)
        {
            tests.AddRange(new[] { left, right }.Where(MayBeNull));
        }

        return tests.Count == 0
            ? comparison
            : $"{comparison} && {string.Join(" && ", tests.Select(value => ReferenceEquals(value, lost) ? $"({NotNullTest(value)} ? true : false)" : NotNullTest(value)))}";
    }

    /// <summary>
    /// Whether the condition being written is the one of a correlated SelectMany the builder
    /// writes a join as (decision 113), where the scope is the joined row alone and the rows
    /// around it are the enclosing visitor's.
    /// </summary>
    public bool InCorrelatedJoin { get; set; }

    /// <summary>
    /// Whether the provider, turning a correlated SelectMany into a join, takes a null test of
    /// the outer value of a comparison for redundant and leaves it out, while it keeps the
    /// comparison true over NULL as C# has it. The test of an equality then goes to the value
    /// of the joined row, and that of an inequality is written as a conditional, which the
    /// provider does not recognize as a null test.
    /// </summary>
    protected virtual bool DropsOuterNullTestOfCorrelatedJoin => false;

    /// <summary>Whether the value reads a column of the scope's own row, rather than of the enclosing ones alone.</summary>
    private bool ReadsOwnRow(QueryOperand operand)
        => operand.IsColumn ? operand.Table is null || Scope.Aliases.Contains(operand.Table)
            : operand.IsExpression && operand.Expression!.Leaves().Any(ReadsOwnRow);

    /// <summary>
    /// The test that a value is there, as the left side of C#'s != null: lifted where C#
    /// types it as a value that cannot be null - a member so declared on the optional side
    /// of an outer join, an aggregate over one, a scalar subquery - which the provider writes
    /// as IS NOT NULL of the column or the subquery itself.
    /// </summary>
    private string NotNullTest(QueryOperand value) => $"{Lifted(value)} != null";

    /// <summary>
    /// Whether the condition compares no value that may be NULL - a null test and EXISTS are
    /// two-valued whatever they test -, so that C# and SQL agree on it under a negation too.
    /// A quantified comparison is pushed through by De Morgan whatever it compares (decision 119).
    /// </summary>
    private bool MeetsNoNull(ConditionNode node) => node switch
    {
        NotCondition negation => MeetsNoNull(negation.Operand),
        LogicalCondition junction => junction.Operands.All(MeetsNoNull),
        ComparisonCondition { Quantifier: not null } => false,
        ComparisonCondition { Operator: ComparisonOperator.IsNull or ComparisonOperator.IsNotNull or ComparisonOperator.Exists } => true,
        ComparisonCondition { Operator: ComparisonOperator.In, Right.IsSubQuery: true } inSubQuery
            => !MayBeNull(inSubQuery.Left) && !ProjectedValueMayBeNull(inSubQuery.Right.SubQuery!),
        ComparisonCondition comparison => !MayBeNull(comparison.Left) && (comparison.Right is null or { IsValueList: true } || !MayBeNull(comparison.Right)),
        _ => false,
    };

    /// <summary>The conjunction or disjunction of the parts, each written by <paramref name="write"/>; a part that is itself a junction stands in parentheses.</summary>
    private string Junction(IReadOnlyList<ConditionNode> operands, LogicalOperator op, Func<ConditionNode, string> write)
    {
        var keyword = op == LogicalOperator.And ? "&&" : "||";
        return string.Join($" {keyword} ", operands.Select(operand => IsJunction(operand) ? $"({write(operand)})" : write(operand)));
    }

    /// <summary>Whether the condition is written as a conjunction or a disjunction - a negated one is too, its dual.</summary>
    private static bool IsJunction(ConditionNode node) => node switch
    {
        LogicalCondition => true,
        NotCondition negation => IsJunction(negation.Operand),
        _ => false,
    };

    /// <summary>
    /// An operand rendered beside the other operand of its comparison or arithmetic: a
    /// numeric literal has no scale of its own, so beside a floating-point or a decimal value
    /// it takes that value's scalar - the suffix C# needs for the two to be one type, as SQL
    /// Server makes them one when it computes (found over the FIBEN catalog, decision 149:
    /// a FLOAT column compared with 50.0, which T-SQL reads as a decimal).
    /// </summary>
    private string Beside(QueryOperand operand, QueryOperand other)
    {
        // T-SQL compares a BIT column with 0 or 1, and reads any other number as 1; C# compares
        // a bool with a bool, so the number becomes the truth value it stands for (found over
        // the SEDE catalog, decision 208: WHERE TagBased = 0 over a BIT column).
        if (operand.IsConstant && operand.Constant!.Type is { } whole && IsIntegral(whole) && ScalarOf(other) == ScalarType.Bool)
        {
            return operand.Constant.Text.Trim().TrimStart('+', '-').TrimStart('0').Length == 0 ? "false" : "true";
        }

        if (operand.IsConstant && operand.Constant!.Type is { } type && IsFractional(type))
        {
            var scalar = ScalarOf(other);
            if (scalar is not null && IsFractional(scalar.Value) && scalar.Value != type)
            {
                return Literal(QueryConstant.Of(operand.Constant.Text, scalar.Value));
            }
        }

        return Operand(operand);
    }

    private static bool IsFractional(ScalarType scalar) => scalar is ScalarType.Decimal or ScalarType.Double or ScalarType.Float;

    private static bool IsIntegral(ScalarType scalar) => scalar is ScalarType.Byte or ScalarType.Short or ScalarType.Int or ScalarType.Long;

    /// <summary>
    /// The inline array of an IN list (decision 074). Its element type is inferred from the
    /// literals unless the column it is compared with is a nullable value type: int[] has
    /// no Contains that takes an int?, so against such a column the array declares the
    /// nullable element type and the artifact compiles - which the inferred form did not.
    /// </summary>
    /// <param name="operand">The list.</param>
    /// <param name="elementType">The element type to declare, null to have it inferred.</param>
    /// <param name="compared">The value the list is compared with, whose scalar a number takes (<see cref="Beside"/>).</param>
    private string ValueList(QueryOperand operand, string? elementType = null, QueryOperand? compared = null)
        => $"new{(elementType is null ? string.Empty : " " + elementType)}[] {{ {string.Join(", ", operand.Values!.Select(value => compared is null ? Operand(value) : Beside(value, compared)))} }}";

    /// <summary>
    /// The C# spelling of the column's type when the mapping makes it a nullable value
    /// type (<c>int?</c>), which is the one case an IN over it has to be typed for; null
    /// for a column that is not mapped, not nullable, or of a reference type, where the
    /// inferred element type is the right one already.
    /// </summary>
    protected string? NullableElementType(QueryOperand operand)
    {
        if (!operand.IsColumn || operand.Function is not null)
        {
            return null;
        }

        var type = PropertyType(operand.Table, operand.Property!);
        if (type?.ScalarType is not { } scalar || !type.IsNullable || scalar is ScalarType.String or ScalarType.Object or ScalarType.ByteArray)
        {
            return null;
        }

        // The generated entity declares a part of the key non-nullable whatever the language
        // type says - a MyBatis source's Integer key comes out an int (decision 113, found by
        // the fourth level over a key converted to text).
        if (IsKeyPart(operand.Table, operand.Property!))
        {
            return null;
        }

        return CSharpTypeConvertor.ToString(LangType.Scalar(scalar)) + "?";
    }

    /// <summary>Whether the column is a part of the primary key of its entity, in this scope or an enclosing one.</summary>
    private bool IsKeyPart(string? alias, string column)
    {
        if (alias is not null && outer is not null && !Scope.Aliases.Contains(alias) && outer.Knows(alias))
        {
            return outer.IsKeyPart(alias, column);
        }

        var map = alias is not null && Scope.Entities.TryGetValue(alias, out var found) ? found : null;
        return map?.PrimaryKey?.Parts.Any(part =>
            string.Equals(part.PropertyMap.ColumnName ?? part.PropertyMap.Property.Name, column, StringComparison.OrdinalIgnoreCase)) == true;
    }

    /// <summary>
    /// Whether the column holds no NULL where it stands: its nullability as a column where a
    /// source or the catalog states one - a Java String is a reference whatever the column
    /// holds -, else the nullability of its language type (decision 113); and never on the
    /// optional side of an outer join, where the row itself may be missing.
    /// </summary>
    protected bool HoldsNoNull(string? alias, string column)
    {
        if (alias is not null && outer is not null && !Scope.Aliases.Contains(alias) && outer.Knows(alias))
        {
            return outer.HoldsNoNull(alias, column);
        }

        if (alias is not null && Scope.OptionalAliases.Contains(alias))
        {
            return false;
        }

        var map = alias is not null && Scope.Entities.TryGetValue(alias, out var found) ? found : null;
        var mapped = map?.PropertyMaps
            .FirstOrDefault(p => string.Equals(p.ColumnName ?? p.Property.Name, column, StringComparison.OrdinalIgnoreCase));

        return mapped is not null && (mapped.IsNullable ?? mapped.Property.Type?.IsNullable) == false;
    }

    /// <summary>The language type the mapping gives a column of the scope, or of an enclosing scope for a correlated reference; null where nothing maps it.</summary>
    protected LangType? PropertyType(string? alias, string column)
    {
        if (alias is not null && outer is not null && !Scope.Aliases.Contains(alias) && outer.Knows(alias))
        {
            return outer.PropertyType(alias, column);
        }

        var map = alias is not null && Scope.Entities.TryGetValue(alias, out var found) ? found : null;
        return Members.TypeOf(map, column);
    }

    /// <summary>
    /// A comparison one of whose sides is a subquery (decision 061). IN turns around into
    /// Contains on the nested chain; the scalar operators compare against the chain's
    /// terminal aggregate.
    /// </summary>
    private string SubQueryComparison(ComparisonCondition cond)
    {
        if (cond.Operator == ComparisonOperator.In)
        {
            var values = renderSubQuery(cond.Right!.SubQuery!, cond.Operator);
            var element = OperandOrSubQuery(cond.Left);
            if (values is null || element is null)
            {
                return string.Empty;
            }

            // The nested chain projects the plain scalar where its column is not nullable -
            // a key the catalog supplied is not -, and IQueryable<int> has no Contains that
            // takes an int?, so a nullable column on the left offers its value, exactly as
            // it does against a collection parameter below. The provider translates the
            // value as the column itself, and IN never matches a NULL anyway. Found by the
            // fourth level over the categories of T2: a MyBatis source declares the column as
            // Integer, the catalog makes the product's key an int, and the artifact did not
            // compile in that one direction.
            if (NullableElementType(cond.Left) is not null)
            {
                element += ".Value";
            }

            // EF Core 10.0.10 translates Contains over a subquery whose value may be NULL as
            // EXISTS of v = x OR both NULL (decision 156): a NULL on the left is tested away,
            // as IN leaves it unknown.
            var contains = $"{values}.Contains({element})";
            return MayBeNull(cond.Left) && ProjectedValueMayBeNull(cond.Right!.SubQuery!)
                ? $"{contains} && {NotNullTest(cond.Left)}"
                : contains;
        }

        var left = OperandOrSubQuery(cond.Left);
        var right = OperandOrSubQuery(cond.Right!);
        if (left is null || right is null)
        {
            return string.Empty;
        }

        return Tested($"{left} {Operator(cond.Operator)} {right}", cond.Operator, cond.Left, cond.Right!);
    }

    /// <summary>
    /// Where NOT IN over a subquery is true (decision 156): the value is there and differs
    /// from every value of the subquery, and where the subquery may project a NULL, none of
    /// them is one - over a NULL among them NOT IN is unknown. Written as All() over the
    /// projected values, which both providers translate to NOT EXISTS over the ones that
    /// break it; where the subquery projects no NULL, as the negated Contains.
    /// </summary>
    private string NotInSubQuery(ComparisonCondition cond)
    {
        var values = renderSubQuery(cond.Right!.SubQuery!, ComparisonOperator.In);
        var left = OperandOrSubQuery(cond.Left);
        if (values is null || left is null)
        {
            return string.Empty;
        }

        var tested = MayBeNull(cond.Left) ? $"{NotNullTest(cond.Left)} && " : string.Empty;
        if (ProjectedValueMayBeNull(cond.Right.SubQuery!))
        {
            var element = ElementNameFreeIn(left, values);
            return $"{tested}{values}.All({element} => {element} != null && {element} != {left})";
        }

        var member = NullableElementType(cond.Left) is null ? left : $"{left}.Value";
        return $"{tested}!{values}.Contains({member})";
    }

    /// <summary>
    /// The operand's text, rendering a subquery in a scalar position - which is what a
    /// subquery standing anywhere but as IN's right side is, whatever the operator around
    /// it says.
    /// </summary>
    private string? OperandOrSubQuery(QueryOperand operand)
        => operand.IsSubQuery ? renderSubQuery(operand.SubQuery!, ComparisonOperator.Equal) : Operand(operand);

    /* ---- quantified comparison (decision 119) ---------------------------------------- */

    /// <summary>
    /// A quantified comparison in LINQ, which has no quantifier of its own (decision 119). The
    /// subquery is rendered as the set of values it projects - the position IN has, a
    /// one-column Select - and the comparison moves into the lambda of All() or Any() over
    /// it: <c>values.All(v =&gt; x &gt; v)</c>. Any() is EXISTS over the rows the comparison
    /// holds for, which is <c>x &gt; ANY</c> exactly, NULLs included - a comparison with a NULL
    /// holds in neither logic. All() is NOT EXISTS over the rows it does not hold for, and
    /// there the logics part: SQL's ALL is unknown over a NULL and drops the row, C#'s All()
    /// is true over it and keeps it. A provider that compensates for C#'s semantics writes the
    /// NULL into its NOT EXISTS itself; for one that does not, the lambda tests each side
    /// that may be NULL, so that a NULL excludes the row as SQL does. A negated quantified
    /// comparison never reaches here under <c>!</c> - <see cref="Visit(NotCondition)"/> flips
    /// it first.
    /// </summary>
    private string QuantifiedComparison(ComparisonCondition cond)
    {
        var values = renderSubQuery(cond.Right!.SubQuery!, ComparisonOperator.In);
        var outer = OperandOrSubQuery(cond.Left);
        if (values is null || outer is null)
        {
            return string.Empty;
        }

        var element = ElementNameFreeIn(outer, values);
        var valueMayBeNull = ProjectedValueMayBeNull(cond.Right.SubQuery!);
        var outerMayBeNull = MayBeNull(cond.Left);

        // Where the comparison holds in SQL (decision 156): = tests one side where both may
        // be NULL, <> each side that may be; inside the All() of a provider that does not
        // compensate its negation, every side that may be NULL.
        var tests = new List<string>();
        var guardsAll = cond.Quantifier == Quantifier.All && !CompensatesNullSemantics;
        if (valueMayBeNull && (guardsAll || cond.Operator == ComparisonOperator.NotEqual))
        {
            tests.Add($"{element} != null");
        }

        if (outerMayBeNull && (guardsAll || cond.Operator == ComparisonOperator.NotEqual
                               || (cond.Operator == ComparisonOperator.Equal && valueMayBeNull)))
        {
            tests.Add(NotNullTest(cond.Left));
        }

        var comparison = string.Join(" && ", tests.Prepend($"{outer} {Operator(cond.Operator)} {element}"));
        return cond.Quantifier == Quantifier.Any
            ? $"{values}.Any({element} => {comparison})"
            : $"{values}.All({element} => {comparison})";
    }

    /// <summary>A lambda parameter for the projected value that neither side of the comparison uses as a name.</summary>
    private static string ElementNameFreeIn(string outer, string values)
    {
        foreach (var candidate in new[] { "v", "value", "each" })
        {
            var used = new Regex($@"\b{candidate}\b");
            if (!used.IsMatch(outer) && !used.IsMatch(values))
            {
                return candidate;
            }
        }

        return "v_";
    }

    /// <summary>
    /// Whether the value compared may be NULL, by the rule the guard of a concatenation
    /// follows (decision 107): what <see cref="IsNeverNull"/> does not vouch for, except a
    /// parameter, which the caller binds.
    /// </summary>
    private bool MayBeNull(QueryOperand operand) => !operand.IsParameter && !IsNeverNull(operand);

    /// <summary>
    /// Whether the one value the subquery projects may be NULL. The subquery's scope has
    /// closed, so its aliases are resolved against its own FROM and joins and the entity is
    /// looked up by name through <see cref="EntityByName"/>; where nothing settles it, it may.
    /// </summary>
    private bool ProjectedValueMayBeNull(SubQueryInstruction subQuery)
    {
        IReadOnlyList<QueryInstruction> body = subQuery.Instructions;
        while (body.Count == 1 && body[0] is SubQueryInstruction wrapped)
        {
            body = wrapped.Instructions;
        }

        // A set operation projects what its members project: a NULL of either is one of its.
        if (body is [SetOperationInstruction setOperation])
        {
            return ProjectedValueMayBeNull(setOperation.Left) || ProjectedValueMayBeNull(setOperation.Right);
        }

        var operand = body.OfType<ProjectInstruction>().FirstOrDefault()?.Operand;
        if (operand is null)
        {
            return true;
        }

        if (operand.IsConstant || string.Equals(operand.Function, "COUNT", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (!operand.IsColumn || operand.Function is not null)
        {
            return true;
        }

        var from = body.OfType<FromInstruction>().FirstOrDefault();
        string? table = operand.Table is null
            ? from?.Table
            : from is not null && (string.Equals(from.Alias, operand.Table, StringComparison.OrdinalIgnoreCase) || string.Equals(from.Table, operand.Table, StringComparison.OrdinalIgnoreCase))
                ? from.Table
                : body.OfType<JoinInstruction>()
                    .FirstOrDefault(j => string.Equals(j.RightTableAlias ?? j.RightTable, operand.Table, StringComparison.OrdinalIgnoreCase))
                    ?.RightTable;

        var map = table is null ? null : EntityByName?.Invoke(table);
        var mapped = map?.PropertyMaps
            .FirstOrDefault(p => string.Equals(p.ColumnName ?? p.Property.Name, operand.Property, StringComparison.OrdinalIgnoreCase));

        return mapped is null || (mapped.IsNullable ?? mapped.Property.Type?.IsNullable) != false;
    }

    /* ---- LIKE (decisions 051, 102, 107) ------------------------------------------------ */

    /// <summary>
    /// Whether the provider escapes the argument of StartsWith, EndsWith and Contains before
    /// it becomes the core of a LIKE pattern. EF Core does, so <c>StartsWith("A_")</c> matches
    /// a literal underscore; NHibernate's generators concatenate the argument with the
    /// wildcard as written, so there the same call matches any character. Where the provider
    /// does not escape, a core that holds a wildcard character, and a value the source
    /// escaped itself, go out through the provider's own LIKE instead (decision 118).
    /// </summary>
    protected virtual bool EscapesStringMethodArguments => true;

    /// <summary>
    /// The provider's own LIKE over a pattern that is no plain string method: EF Core's
    /// <c>EF.Functions.Like</c>, NHibernate's <c>Like</c> extension of <c>NHibernate.Linq</c>.
    /// </summary>
    /// <param name="pattern">The pattern as C#: a string literal, or an expression over the row.</param>
    /// <param name="escape">The escape character of the source, or null where it stated none.</param>
    protected abstract string LikeCall(string left, string pattern, string? escape);

    /// <summary>
    /// A LIKE pattern in LINQ (decision 051). Where the pattern is anchored only at its ends
    /// and its core carries no wildcard, the exact LINQ counterpart exists and is written:
    /// <c>%x%</c> is Contains, <c>x%</c> StartsWith, <c>%x</c> EndsWith and a pattern without
    /// wildcards is equality. Anything else - a wildcard in the middle, an underscore, a
    /// character class, or a right side that is not a literal at all - goes out through the
    /// provider's LIKE, which it translates to LIKE unchanged. Handing the pattern to
    /// Contains verbatim, as this used to, searched for literal percent signs.
    ///
    /// With an escape character (decision 102) the pattern is read past it: a wildcard
    /// behind the escape is a literal character, the core goes out without the escapes -
    /// a provider that escapes the argument of a string method makes <c>'A!_%' ESCAPE '!'</c>
    /// into <c>StartsWith("A_")</c> - and where the split is not exact, the escape travels
    /// as the third argument of the provider's LIKE.
    ///
    /// A pattern that is an expression (decision 107) is the same table over a value the
    /// caller binds: a wildcard concatenated onto an <see cref="QueryFunction.EscapePattern"/>
    /// of a value is the string method over that value - <c>StartsWith(prefix)</c>, exact,
    /// because the provider escapes the argument -, and a concatenation without the
    /// escaping is the provider's LIKE over the concatenation, which is what the source
    /// meant: a wildcard in the value stays a wildcard there.
    /// </summary>
    private string Like(string left, QueryOperand right, string? escape)
    {
        var literalPattern = right.IsConstant && right.Function is null ? right.Constant!.Text : null;

        if (literalPattern is not null && TryReadPattern(literalPattern, escape, out var method, out var core))
        {
            if (method is null)
            {
                return $"{left} == {StringLiteral(core)}";
            }

            // A core free of wildcards is the string method's argument in every provider; one
            // that keeps a character the source escaped is so only where the provider escapes
            // the argument itself - elsewhere the literal underscore would match any character.
            if (EscapesStringMethodArguments || core.IndexOfAny(['%', '_', '[']) < 0)
            {
                return $"{left}.{method}({StringLiteral(core)})";
            }
        }

        if (right.IsExpression && right.Function is null && TryReadAnchoredValue(right.Expression!, out var anchoredMethod, out var value))
        {
            if (EscapesStringMethodArguments)
            {
                return $"{left}.{anchoredMethod}({Operand(value!)})";
            }

            // The provider does not escape, so the escaping the source wrote stays in the
            // pattern - the chain of Replace - and the LIKE names the character it escapes with.
            escape ??= "!";
        }

        // A LIKE pattern is a string whatever scalar the parser managed to put on it, so a
        // constant goes out quoted rather than through the general literal rendering, which
        // would spell an untyped one bare and the result would not compile.
        patternEscape = escape;
        var pattern = literalPattern is not null ? StringLiteral(literalPattern) : Operand(right);
        patternEscape = null;

        return LikeCall(left, pattern, escape);
    }

    /// <summary>
    /// The three anchored shapes over an escaped value (decision 107): <c>EscapePattern(x) + '%'</c>
    /// is StartsWith, <c>'%' + EscapePattern(x)</c> EndsWith, <c>'%' + EscapePattern(x) + '%'</c>
    /// Contains, the concatenations nested as the reader nests them.
    /// </summary>
    private static bool TryReadAnchoredValue(QueryExpression pattern, out string? method, out QueryOperand? value)
    {
        method = null;
        value = null;

        if (pattern.Operator is not (ExpressionOperator.Concat or ExpressionOperator.Add))
        {
            return false;
        }

        var (left, right) = (pattern.Left!, pattern.Right!);

        if (IsWildcard(right))
        {
            if (Escaped(left) is { } startsWith)
            {
                (method, value) = ("StartsWith", startsWith);
                return true;
            }

            if (left is { IsExpression: true, Function: null }
                && left.Expression!.Operator is ExpressionOperator.Concat or ExpressionOperator.Add
                && IsWildcard(left.Expression.Left!)
                && Escaped(left.Expression.Right!) is { } contains)
            {
                (method, value) = ("Contains", contains);
                return true;
            }

            return false;
        }

        if (IsWildcard(left) && Escaped(right) is { } endsWith)
        {
            (method, value) = ("EndsWith", endsWith);
            return true;
        }

        return false;
    }

    private static bool IsWildcard(QueryOperand operand)
        => operand is { IsConstant: true, Function: null } && operand.Constant!.Text == "%";

    private static QueryOperand? Escaped(QueryOperand operand)
        => operand is { IsExpression: true, Function: null }
           && operand.Expression!.Function == QueryFunction.EscapePattern
            ? operand.Expression.Arguments![0]
            : null;

    /// <summary>
    /// Splits a LIKE pattern into its anchors and its core, or refuses. The core has to be
    /// free of every wildcard: a provider that escapes the argument of Contains and friends
    /// would make a core holding <c>_</c> match a literal underscore where the source matched
    /// any character. A character behind the escape (decision 102) is no wildcard and reaches
    /// the core without its escape; an escape character with nothing behind it refuses the
    /// split, so that the text goes out as it was written.
    /// </summary>
    /// <param name="method">The string method to call, or null for plain equality.</param>
    private static bool TryReadPattern(string pattern, string? escape, out string? method, out string core)
    {
        method = null;
        core = pattern;

        var characters = new List<(char Value, bool Literal)>(pattern.Length);
        for (var i = 0; i < pattern.Length; i++)
        {
            if (escape is not null && pattern[i] == escape[0])
            {
                if (i + 1 >= pattern.Length)
                {
                    return false;
                }

                characters.Add((pattern[++i], true));
                continue;
            }

            characters.Add((pattern[i], false));
        }

        var leading = characters.Count > 0 && characters[0] is ('%', false);
        var trailing = characters.Count > (leading ? 1 : 0) && characters[^1] is ('%', false);

        var inner = characters[(leading ? 1 : 0)..(characters.Count - (trailing ? 1 : 0))];

        if (inner.Any(c => !c.Literal && c.Value is '%' or '_' or '['))
        {
            return false;
        }

        core = new string(inner.Select(c => c.Value).ToArray());

        method = (leading, trailing) switch
        {
            (true, true) => "Contains",
            (false, true) => "StartsWith",
            (true, false) => "EndsWith",
            _ => null,
        };

        return true;
    }

    protected static string StringLiteral(string text)
        => $"\"{text.Replace("\\", "\\\\").Replace("\"", "\\\"")}\"";

    public string Visit(LogicalCondition cond) => Junction(cond.Operands, cond.Operator, operand => operand.Accept(this));

    /// <summary>
    /// A negation, as where the condition under it is false (<see cref="Fails"/>) and never
    /// as <c>!</c> over it: the provider would take <c>!</c> over a comparison with a NULL as
    /// true (decision 156), and over a quantified comparison <c>!</c> would turn the rows
    /// All() dropped into kept ones (decision 119) - <c>NOT (x &gt; ALL S)</c> goes out as
    /// <c>x &lt;= ANY S</c>.
    /// </summary>
    public string Visit(NotCondition cond) => Fails(cond.Operand);

    /// <summary>
    /// The relational operators, exhaustively. No catch-all branch: a value the target has
    /// no form for used to come out as the neighbouring operator, which is a silent change
    /// of meaning rather than a loss (decision 053). Like, In and the null tests never reach
    /// here - they have their own shapes above.
    /// </summary>
    private string Operator(ComparisonOperator op)
    {
        switch (op)
        {
            case ComparisonOperator.Equal: return "==";
            case ComparisonOperator.NotEqual: return "!=";
            case ComparisonOperator.GreaterThan: return ">";
            case ComparisonOperator.GreaterThanOrEqual: return ">=";
            case ComparisonOperator.LessThan: return "<";
            case ComparisonOperator.LessThanOrEqual: return "<=";
            default:
                report(ConversionRecordKind.Failure, $"Operator {op} has no LINQ form; the query was not generated.", QueryFeature.Filtering);
                return string.Empty;
        }
    }

    /// <summary>
    /// An operand in the current scope: a list, a parameter captured under its own name
    /// (decision 083 - LINQ has no placeholder), a constant, a subquery in a scalar position,
    /// an expression (decision 107), or a column; an aggregate over any of the last three is
    /// the aggregate call over the group's elements.
    /// </summary>
    /// <summary>
    /// The text of an operand, held to the cap on the text of one query (decision 194). Every
    /// place that writes an operand twice - the NULL test of a comparison, the guard of a
    /// concatenation, the lambda of a quantifier - takes the text from here, so a text past the
    /// cap is caught at the latest one doubling after it crosses; the operand is then written as
    /// nothing and the query refused once.
    /// </summary>
    public string Operand(QueryOperand operand)
    {
        var text = WriteOperand(operand);

        if (Limits.CapsQueryText && text.Length > Limits.MaxQueryTextLength)
        {
            if (!TextCapped)
            {
                TextCapped = true;
                report(ConversionRecordKind.Failure, QueryTextCap.TextReason("An operand of the query, written in LINQ with the tests for NULL it needs,", text.Length, Limits), QueryFeature.Expression);
            }

            return string.Empty;
        }

        return text;
    }

    private string WriteOperand(QueryOperand operand)
    {
        if (operand.IsValueList)
        {
            return ValueList(operand);
        }

        if (operand.IsAggregate)
        {
            return Afresh(() => Aggregate(operand));
        }

        // After GroupBy a value equal to a key is read off the key object - g.Key, or a member
        // of it - whether it is a column or an expression (decision 113); the structural
        // equality is the one the template's rule of grouping holds the projection to.
        if (Scope.Grouped && !insideAggregate && KeyPath(operand) is { } key)
        {
            return key;
        }

        if (operand.IsParameter)
        {
            return QueryParameterNaming.IdentifierFor(operand.Parameter!);
        }

        if (operand.IsConstant)
        {
            return Literal(operand.Constant!);
        }

        if (operand.IsSubQuery)
        {
            return renderSubQuery(operand.SubQuery!, ComparisonOperator.Equal) ?? string.Empty;
        }

        if (operand.IsExpression)
        {
            return Expression(operand.Expression!);
        }

        return Column(operand.Table, operand.Property!, null);
    }

    /// <summary>
    /// Renders a column reference in the current scope: a plain member access, a group key,
    /// an element of the group inside an aggregate's lambda, or an aggregate over the
    /// group's elements - over their distinct values when <paramref name="distinct"/> says
    /// so (decision 102).
    /// </summary>
    public string Column(string? alias, string attribute, string? function, bool distinct = false)
    {
        // A reference this scope does not declare but an enclosing one does is a correlated
        // reference: it renders through the outer visitor, whose lambda parameter is still
        // in scope inside the nested chain (decision 061).
        if (alias is not null && outer is not null && !Scope.Aliases.Contains(alias) && outer.Knows(alias))
        {
            return outer.Column(alias, attribute, function, distinct);
        }

        if (function is not null)
        {
            return Aggregate(QueryOperand.Column(alias, attribute, function, distinct));
        }

        if (Scope.Grouped && insideAggregate)
        {
            return $"{Scope.ElementRow(alias)}.{Property(alias, attribute)}";
        }

        if (Scope.Grouped)
        {
            var key = KeyPath(QueryOperand.Column(alias, attribute));
            if (key is not null)
            {
                return key;
            }

            report(
                ConversionRecordKind.Loss,
                $"Column {attribute} is neither a grouping key nor an aggregate, so it cannot be read after GroupBy; it was dropped.",
                QueryFeature.Projection);
            return $"{Scope.Param}.Key";
        }

        return $"{Scope.Row(alias)}.{Property(alias, attribute)}";
    }

    /* ---- aggregates (decisions 022 and 102) ------------------------------------------- */

    /// <summary>
    /// COUNT over a value that may be NULL, as the count of the group's elements whose value
    /// is not null - the shape the provider translates to the COUNT of the column's non-null
    /// values. EF Core 10 translates <c>g.Count(e =&gt; e.X != null)</c> so (measured with
    /// ToQueryString); NHibernate 5.7.0 refuses that call over a group of join tuples and
    /// translates <c>g.Sum(e =&gt; e.X != null ? 1 : 0)</c> instead (decision 118, probed).
    /// </summary>
    /// <param name="element">The lambda parameter over the group's elements.</param>
    /// <param name="tested">The value tested for null, written over <paramref name="element"/>.</param>
    protected virtual string CountOfNonNull(string element, string tested)
        => $"{Scope.Param}.Count({element} => {tested} != null)";

    /// <summary>
    /// Whether the provider translates <c>g.Select(e =&gt; e.X).Distinct().{function}()</c>
    /// over a group to the aggregate over the distinct values of the column (decision 102).
    /// EF Core 10 does for every aggregate; NHibernate 5.7.0 for COUNT alone (decision 118).
    /// </summary>
    protected virtual bool AggregatesOverDistinctValues(string function) => true;

    /// <summary>
    /// An aggregate over the group's elements (decisions 022 and 102): the parameterless
    /// Count() for a count of rows, the aggregate method with a lambda over the element for
    /// a column or an expression (decision 107), and a Select of the argument, collapsed,
    /// then the parameterless aggregate for one over distinct values.
    /// </summary>
    private string Aggregate(QueryOperand operand)
    {
        var function = operand.Function!;
        var bare = operand.Bare();
        var coalesced = WritesCoalescedSum;
        WritesCoalescedSum = false;

        // An aggregate over an ungrouped scope has no place inside a LINQ projection. Writing
        // the bare column instead answers with every row where the source answered with one
        // number - a different result, not a poorer one (decision 053) - and over COUNT(*) it
        // wrote `c.*`, which is not even valid C#; a grouping by a constant alone returns no
        // row over an empty table where SQL returns one with a zero. A query that is nothing
        // but aggregates the builder writes over one group completed by DefaultIfEmpty(), for
        // a provider measured to translate it (decision 246), and never arrives here
        // ungrouped; any other goes out in native SQL (decision 113). The same shape inside a
        // subquery operand goes the same way from RenderSubQuery.
        if (!Scope.Grouped)
        {
            report(
                ConversionRecordKind.Fallback,
                WritesWholeResultAggregates
                    ? $"{function} is projected without a grouping in a query that is more than aggregates over all its rows - a value beside them, a filter of the one row, an ordering, a slice or a collapse - or is a part of a larger one, a definition or a member of a set operation, which the one group a LINQ chain says such a query by does not carry"
                    : $"{function} is projected without a grouping, and {Provider} has no chain measured to answer with the one row of such a query over no rows",
                QueryFeature.Aggregation);
            return string.Empty;
        }

        // COUNT(column) counts the non-null values of the column, not the rows.
        if (function == "COUNT" && !operand.Distinct)
        {
            return CountOf(bare);
        }

        var method = function switch
        {
            "COUNT" => "Count",
            "SUM" => "Sum",
            "MIN" => "Min",
            "MAX" => "Max",
            "AVG" => "Average",
            _ => null,
        };

        if (method is null)
        {
            report(
                ConversionRecordKind.Loss,
                $"Aggregate function {function} has no LINQ counterpart; it was dropped.",
                QueryFeature.Aggregation);
            return $"{Scope.Param}.Count()";
        }

        var lift = liftedElement is null ? string.Empty : $"({liftedElement}?)";
        liftedElement = null;

        var wasInsideAggregate = insideAggregate;
        insideAggregate = true;
        var element = $"{Scope.ElementParam} => {lift}{Operand(bare)}";
        insideAggregate = wasInsideAggregate;

        // The aggregate over the distinct values of the argument (decision 102): a Select of
        // the argument, collapsed, then the parameterless aggregate - the shape the provider
        // translates to COUNT(DISTINCT ...). It counts distinct non-null values, exactly as
        // COUNT(DISTINCT x) does, so unlike Count() it needs no record.
        string aggregate;
        if (operand.Distinct)
        {
            if (!AggregatesOverDistinctValues(function))
            {
                report(
                    ConversionRecordKind.Fallback,
                    $"{function}(DISTINCT {bare}) is the aggregate over the distinct values of the group, which LINQ says as a Select collapsed by Distinct before the aggregate, and {Provider} does not translate that chain",
                    QueryFeature.Aggregation);
                return string.Empty;
            }

            aggregate = $"{Scope.Param}.Select({element}).Distinct().{method}()";
        }
        else
        {
            aggregate = $"{Scope.Param}.{method}({element})";
        }

        return function switch
        {
            "SUM" when !coalesced => SumOverValues(bare, aggregate),
            "AVG" => AverageOverValues(bare, aggregate, mayBeNull: !IsNeverNull(bare) || Scope.OneGroup),
            _ => aggregate,
        };
    }

    /// <summary>
    /// SQL's AVG as LINQ says it (decision 161): Average over a whole number is the average in
    /// floating point - EF Core 10.0.10 and NHibernate 5.7.0 write AVG(CAST(x AS float)) -, so it
    /// is cast back into the integer SQL answers in, which both providers translate to a CAST
    /// that cuts the quotient off as SQL does (measured); nullable where the average may be NULL
    /// - over a value that may be, or over the one group a scalar subquery may not have. Over a
    /// decimal or a floating-point number Average answers what AVG does. Where the argument has
    /// no scalar, no cast can be chosen and the query goes out in native SQL (decision 113).
    /// </summary>
    protected internal string AverageOverValues(QueryOperand bare, string average, bool mayBeNull)
    {
        var type = SqlAverage.RestorationOf(ScalarOf(bare)) switch
        {
            AverageRestoration.IntoInt => "int",
            AverageRestoration.IntoLong => "long",
            AverageRestoration.Unknown => null,
            _ => string.Empty,
        };

        if (type is null)
        {
            report(
                ConversionRecordKind.Fallback,
                $"Average over a whole number is the average in floating point in {Provider}, where SQL's AVG cuts the quotient off, and the scalar of '{bare}' does not follow from the mapping, so no cast restores it",
                QueryFeature.Aggregation);
            return string.Empty;
        }

        return type.Length == 0 ? average : $"({type}{(mayBeNull ? "?" : string.Empty)}){average}";
    }

    /// <summary>
    /// COUNT over a value, the count of its non-null values - over a nullable column Count()
    /// answered with another number, the kind of difference decision 004 forbids. A count of
    /// rows and a constant (the representation carries no NULL literal) are the group's
    /// Count(), and so is a member the entity declares as a value type that cannot be null, a
    /// key part included - unless the row stands on the side of an outer join that may find no
    /// match, where the column is null exactly when the row is missing, so the row itself is
    /// what is tested. Any other is counted through a test for null, which EF Core 10.0.10
    /// translates to the COUNT of the column's non-null values (measured with ToQueryString).
    /// </summary>
    private string CountOf(QueryOperand bare)
    {
        if (bare.Property == "*" || bare.IsConstant)
        {
            return $"{Scope.Param}.Count()";
        }

        var map = bare.Table is not null && Scope.Entities.TryGetValue(bare.Table, out var found) ? found : null;
        if (bare.IsColumn && Members.DeclaredValue(map, bare.Property!) is { Nullable: false })
        {
            return bare.Table is not null && Scope.OptionalAliases.Contains(bare.Table)
                ? CountOfNonNull(Scope.ElementParam, Scope.ElementRow(bare.Table))
                : $"{Scope.Param}.Count()";
        }

        var wasCounting = insideAggregate;
        insideAggregate = true;
        var counted = Operand(bare);
        insideAggregate = wasCounting;

        return CountOfNonNull(Scope.ElementParam, counted);
    }

    /// <summary>
    /// SQL's SUM over the group as a provider that coalesces Sum spells it (decision 155): the
    /// plain Sum where the group has a value whatever happens - a group of GROUP BY over a value
    /// that holds no NULL -, otherwise lifted into its nullable type, and over a value that may
    /// be NULL guarded by the count of the values, so that it is NULL where there is none, as
    /// SQL's SUM is. The one group of a scalar subquery may be absent, and its sum is lifted
    /// whatever it ranges over, so that the value Max() takes over that group has a type that
    /// holds the NULL where there is none (decision 159). Without a C#
    /// type of the sum there is no nullable to lift it into, and the query goes out in native
    /// SQL (decision 113).
    /// </summary>
    private string SumOverValues(QueryOperand bare, string sum)
    {
        var valued = IsNeverNull(bare);
        if (!CoalescesSum || (valued && !Scope.OneGroup))
        {
            return sum;
        }

        if (SumType(bare) is not { } type)
        {
            report(
                ConversionRecordKind.Fallback,
                $"SUM({bare}) is NULL over no values, where {Provider} sums to 0, and the C# type of the sum, which would hold that NULL, does not follow from the mapping",
                QueryFeature.Aggregation);
            return string.Empty;
        }

        return valued ? $"({type}?){sum}" : $"({CountOf(bare)} > 0 ? ({type}?){sum} : null)";
    }

    /// <summary>
    /// Whether the operand is a value over all the rows of an ungrouped query (decision 246):
    /// an aggregate, or the COALESCE(SUM(x), 0) that is the provider's own Sum (decision 155).
    /// </summary>
    public bool AggregatesAllRows(QueryOperand operand)
        => operand.IsAggregate || IsCoalescedSum(operand);

    private bool IsCoalescedSum(QueryOperand operand)
        => CoalescesSum
           && operand is { IsExpression: true, IsAggregate: false }
           && operand.Expression!.Function is QueryFunction.Coalesce or QueryFunction.IsNull
           && operand.Expression.Arguments is [{ Function: "SUM" }, { IsConstant: true } zero]
           && IsZero(zero.Constant!);

    /// <summary>
    /// A value projected from the one group of an aggregate over the whole result (decision
    /// 246), in a type that holds NULL - the row <c>DefaultIfEmpty()</c> supplies where there
    /// is no group hands every value over as NULL, and a member typed as a value that cannot be
    /// null would fail to read it. <paramref name="zeroOverNoRows"/> says the value SQL answers
    /// with over no rows is 0 - a count, and the provider's own Sum -, where any other aggregate
    /// answers NULL. Null, after a Fallback record, where the value has no form or its C# type
    /// does not follow from the mapping.
    /// </summary>
    public string? OverWholeResult(QueryOperand operand, out bool zeroOverNoRows)
    {
        var count = string.Equals(operand.Function, "COUNT", StringComparison.OrdinalIgnoreCase);
        var coalescedSum = IsCoalescedSum(operand);
        zeroOverNoRows = count || coalescedSum;

        var value = Operand(operand);
        if (value.Length == 0)
        {
            return null;
        }

        var bare = coalescedSum ? operand.Expression!.Arguments![0].Bare() : operand.Bare();
        var function = coalescedSum ? "SUM" : operand.Function!.ToUpperInvariant();
        var scalar = ScalarOf(bare);

        var type = function switch
        {
            "COUNT" => "int",
            "SUM" => SumType(bare),
            "AVG" => SqlAverage.RestorationOf(scalar) switch
            {
                AverageRestoration.IntoInt => "int",
                AverageRestoration.IntoLong => "long",
                AverageRestoration.Unknown => null,
                _ => CSharpTypeConvertor.ToString(LangType.Scalar(scalar!.Value)),
            },
            _ => scalar switch
            {
                null => null,
                ScalarType.String or ScalarType.ByteArray or ScalarType.Object => string.Empty,
                _ => CSharpTypeConvertor.ToString(LangType.Scalar(scalar.Value)),
            },
        };

        if (type is null)
        {
            report(
                ConversionRecordKind.Fallback,
                $"{operand} over the whole result is NULL over no rows, and the C# type of the value, which would hold that NULL, does not follow from the mapping",
                QueryFeature.Aggregation);
            return null;
        }

        return type.Length == 0 || value.StartsWith($"({type}?)", StringComparison.Ordinal) ? value : $"({type}?)({value})";
    }

    /// <summary>The C# type Sum yields over a value: int over the whole numbers up to int, which C# widens to it, otherwise the value's own number type; null for anything else.</summary>
    private string? SumType(QueryOperand value) => ScalarOf(value) switch
    {
        ScalarType.Byte or ScalarType.Short or ScalarType.Int => "int",
        ScalarType.Long => "long",
        ScalarType.Decimal => "decimal",
        ScalarType.Double => "double",
        ScalarType.Float => "float",
        _ => null,
    };

    /// <summary>
    /// The path to the grouping key the operand is equal to, or null when it is none. A
    /// single key is reached through Key itself; a key of several parts through the member
    /// the builder named it by (decision 113).
    /// </summary>
    private string? KeyPath(QueryOperand operand)
    {
        foreach (var key in Scope.GroupKeys)
        {
            if (OperandStructure.Same(key.Key, operand))
            {
                return key.Member is null ? $"{Scope.Param}.Key" : $"{Scope.Param}.Key.{key.Member}";
            }
        }

        return null;
    }

    /// <summary>
    /// The member a column is written as: its property, or for a foreign key column no
    /// property of the source maps, the member the target reaches it through
    /// (<see cref="ILinqMembers"/>).
    /// </summary>
    public string Property(string? alias, string column)
    {
        var map = alias is not null && Scope.Entities.TryGetValue(alias, out var found) ? found : null;
        return Members.PathOf(map, column) ?? column;
    }

    /* ---- expressions (decision 107) --------------------------------------------------- */

    /// <summary>
    /// A shape of an expression the provider does not translate, as the reason of the record
    /// that says so, or null where it translates the shape; asked before an expression is
    /// written (decision 118). The base speaks everything the vocabulary has a C# spelling
    /// for; a provider narrows it here.
    /// </summary>
    protected virtual string? Unspoken(QueryExpression expression) => null;

    /// <summary>
    /// An expression in C#'s spelling (decision 107): the operators as written, <c>+</c> for
    /// a concatenation as for an addition, the string methods and members of System.String
    /// and System.DateTime, <c>??</c> for COALESCE, <c>Math.Abs</c>, <c>DateTime.Now</c>, the
    /// conditional operator for a searched CASE, and a chain of Replace for the escaping of
    /// a pattern value. SUBSTRING's position is translated, not carried: the model counts
    /// from one, C# from zero.
    /// </summary>
    private string Expression(QueryExpression expression)
    {
        // LINQ has no function over a window - neither a ranking nor an aggregate -; the
        // descriptor says so and the template sends the query to native SQL before any step
        // runs (decisions 113 and 161).
        if (expression.IsWindow)
        {
            report(ConversionRecordKind.Fallback, "LINQ has no function over a window", QueryFeature.WindowFunction);
            return string.Empty;
        }

        if (Unspoken(expression) is { } unspoken)
        {
            report(ConversionRecordKind.Fallback, unspoken, expression.IsListAggregate ? QueryFeature.ListAggregation : QueryFeature.Expression);
            return string.Empty;
        }

        if (expression.IsListAggregate)
        {
            return Afresh(() => ListAggregate(expression));
        }

        if (expression.IsBinary)
        {
            if (!nullTested && GuardsConcatenation && Typing.IsConcatenation(expression) && NullableValues(expression) is { Count: > 0 } nullable)
            {
                return GuardedConcatenation(expression, nullable);
            }

            var symbol = expression.Operator!.Value switch
            {
                ExpressionOperator.Concat or ExpressionOperator.Add => "+",
                ExpressionOperator.Subtract => "-",
                ExpressionOperator.Multiply => "*",
                ExpressionOperator.Divide => "/",
                ExpressionOperator.Modulo => "%",
                _ => throw new ArgumentOutOfRangeException(nameof(expression), expression.Operator, null),
            };

            return $"{Side(expression.Left!, expression, rightSide: false)} {symbol} {Side(expression.Right!, expression, rightSide: true)}";
        }

        if (expression.IsCall)
        {
            var arguments = expression.Arguments!;
            return expression.Function!.Value switch
            {
                QueryFunction.Upper => $"{Receiver(arguments[0])}.ToUpper()",
                QueryFunction.Lower => $"{Receiver(arguments[0])}.ToLower()",
                QueryFunction.Trim => $"{Receiver(arguments[0])}.Trim()",
                QueryFunction.TrimEnd => $"{Receiver(arguments[0])}.TrimEnd()",
                QueryFunction.Substring => $"{Receiver(arguments[0])}.Substring({ZeroBased(arguments[1])}, {Operand(arguments[2])})",
                QueryFunction.Length => $"{Receiver(arguments[0])}.Length",
                QueryFunction.Coalesce or QueryFunction.IsNull => Afresh(() => Coalesce(arguments)),
                QueryFunction.Abs => $"Math.Abs({Operand(arguments[0])})",
                QueryFunction.Year => $"{Receiver(arguments[0])}.Year",
                QueryFunction.Month => $"{Receiver(arguments[0])}.Month",
                QueryFunction.Day => $"{Receiver(arguments[0])}.Day",
                QueryFunction.CurrentTimestamp => "DateTime.Now",
                QueryFunction.EscapePattern => EscapePattern(Receiver(arguments[0]), patternEscape ?? "!"),
                QueryFunction.DateAdd => DateAdd(expression),
                QueryFunction.DateDiff => DateDiff(expression),
                QueryFunction.Round => Round(arguments[0], arguments[1]),
                QueryFunction.Sqrt => $"Math.Sqrt({AsDouble(arguments[0])})",
                QueryFunction.Cast => Cast(arguments[0], expression.CastTo!.Value),
                _ => throw new ArgumentOutOfRangeException(nameof(expression), expression.Function, null),
            };
        }

        return Afresh(() => Case(expression));
    }

    /// <summary>
    /// Whether a concatenation over a value that may be NULL is written under a guard
    /// (<see cref="GuardedConcatenation"/>). True for a provider that translates C#'s
    /// <c>+</c> over text as C# evaluates it, a null as the empty string; a provider that
    /// hands the concatenation to the database as it stands turns the guard off.
    /// </summary>
    protected virtual bool GuardsConcatenation => true;

    /// <summary>
    /// A concatenation that may be NULL, written so that it is: C# takes a null in <c>+</c>
    /// over text as the empty string and EF Core 10 translates it so - <c>COALESCE(a, N'')
    /// + COALESCE(b, N'')</c> -, where SQL, HQL and JPQL yield NULL (decision 107), and a
    /// path that concatenates <c>',' + CAST(NULL AS NVARCHAR(MAX))</c> came out as <c>,</c>
    /// instead of NULL. The values whose NULL makes the concatenation NULL are tested first
    /// and the concatenation stands in the else: <c>(a == null || b == null ? null : a + b)</c>,
    /// which the provider translates to a CASE over IS NULL. The tests name the values the
    /// mapping does not vouch for - a column that may hold NULL, on the optional side of an
    /// outer join too, an aggregate, a subquery, a CASE without an ELSE, a COALESCE whose
    /// last value may be NULL -, not a literal, a column declared NOT NULL or a parameter,
    /// which the caller binds. A NULL literal among them is the whole value: the
    /// concatenation is NULL and is written as the typed null. The reader takes the guard
    /// back as the bare concatenation.
    /// </summary>
    private string GuardedConcatenation(QueryExpression concatenation, List<QueryOperand> nullable)
    {
        if (nullable.Any(value => value.IsConstant))
        {
            return "(string)null";
        }

        var tests = nullable
            .Select(value => $"{Afresh(() => Operand(value))} == null")
            .Distinct(StringComparer.Ordinal);

        var wasTested = nullTested;
        nullTested = true;
        var text = Expression(concatenation);
        nullTested = wasTested;

        return $"({string.Join(" || ", tests)} ? null : {text})";
    }

    /// <summary>The values of the concatenation a guard has to test (<see cref="GuardedConcatenation"/>), in the order they stand.</summary>
    private List<QueryOperand> NullableValues(QueryExpression concatenation)
        => [.. OperandStructure.NullSources(concatenation).Where(value => !value.IsParameter && !IsNeverNull(value))];

    /// <summary>A value written outside any guard: what it holds is NULL on a condition of its own, which an enclosing guard does not test.</summary>
    private string Afresh(Func<string> write)
    {
        var wasTested = nullTested;
        nullTested = false;
        var text = write();
        nullTested = wasTested;
        return text;
    }

    /// <summary>
    /// COALESCE as C#'s <c>??</c>, every side but the last lifted to hold null. COALESCE(SUM(x), 0)
    /// - over the group, or over a scalar subquery whose one value is an ungrouped SUM - is
    /// exactly the Sum of a provider that coalesces it (decision 155) and is written as that
    /// plain Sum, with a zero of any number type.
    /// </summary>
    private string Coalesce(IReadOnlyList<QueryOperand> arguments)
    {
        if (CoalescesSum
            && arguments is [var summed, { IsConstant: true } zero]
            && IsZero(zero.Constant!)
            && ((summed.Function == "SUM" && Scope.Grouped) || (summed.IsSubQuery && IsUngroupedSum(summed.SubQuery!))))
        {
            WritesCoalescedSum = true;
            var sum = Operand(summed);
            WritesCoalescedSum = false;
            return sum;
        }

        return $"({string.Join(" ?? ", arguments.Select((argument, i) => i < arguments.Count - 1 ? Lifted(argument) : Operand(argument)))})";
    }

    private static bool IsZero(QueryConstant constant)
        => constant.Type is ScalarType.Byte or ScalarType.Short or ScalarType.Int or ScalarType.Long or ScalarType.Decimal or ScalarType.Double or ScalarType.Float
           && decimal.TryParse(constant.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
           && value == 0;

    /// <summary>Whether the one value a subquery projects is a SUM over no grouping - the subquery the plain Sum of a scalar subquery stands for.</summary>
    private static bool IsUngroupedSum(SubQueryInstruction subQuery)
    {
        var body = subQuery.Instructions;
        while (body.Count == 1 && body[0] is SubQueryInstruction inner)
        {
            body = inner.Instructions;
        }

        return body.OfType<ProjectInstruction>().ToList() is [{ Operand.Function: "SUM" }]
            && !body.OfType<GroupByInstruction>().Any();
    }

    /// <summary>
    /// A side of COALESCE before the last, as the left side of C#'s <c>??</c>, which has to be
    /// able to hold null. A value C# types as a non-nullable value - a member declared so, on
    /// the optional side of an outer join too, an aggregate over such a member, a count - does
    /// not compile there (CS0019), so it is lifted: an aggregate through its element,
    /// <c>g.Sum(t =&gt; (int?)t.fs.Score)</c>, which EF Core 10.0.10 translates to the
    /// COALESCE(SUM(…), 0) of any Sum (measured, decision 155) - over a group that has a value
    /// in every element the same number -; a count, whose Count() is an int, and a member by a
    /// cast of the whole. A value that is nullable already, or whose type nothing states, stays
    /// as it is.
    /// </summary>
    private string Lifted(QueryOperand operand)
    {
        if (string.Equals(operand.Function, "COUNT", StringComparison.OrdinalIgnoreCase))
        {
            return $"(int?){Operand(operand)}";
        }

        // A scalar subquery that is one aggregate - COALESCE((SELECT MIN(…) …), 0) - is a
        // Min() or Max() whose C# type is the non-nullable scalar of what it aggregates, so
        // the ?? needs it lifted, as a column that holds no NULL is lifted below; a SUM there
        // is nullable already (decision 155), and the cast changes nothing.
        if (operand.IsSubQuery && SubQueryScalar(operand.SubQuery!) is { } scalar
            && scalar is not (ScalarType.String or ScalarType.Object or ScalarType.ByteArray))
        {
            return $"({CSharpTypeConvertor.ToString(LangType.Scalar(scalar))}?){Operand(operand)}";
        }

        if (!operand.IsColumn
            || operand.Property is null or "*"
            || !Scope.Entities.TryGetValue(operand.Table ?? string.Empty, out var map)
            || Members.DeclaredValue(map, operand.Property) is not { Nullable: false } value)
        {
            return Operand(operand);
        }

        var type = CSharpTypeConvertor.ToString(LangType.Scalar(value.Scalar));
        if (operand.Function is not null && Scope.Grouped)
        {
            liftedElement = type;
            var aggregate = Operand(operand);
            liftedElement = null;
            return aggregate;
        }

        return $"({type}?){Operand(operand)}";
    }

    /// <summary>The scalar of the one value a subquery projects, where this visitor can know it.</summary>
    private ScalarType? SubQueryScalar(SubQueryInstruction subQuery)
    {
        var body = subQuery.Instructions;
        while (body.Count == 1 && body[0] is SubQueryInstruction inner)
        {
            body = inner.Instructions;
        }

        var projections = body.OfType<ProjectInstruction>().ToList();
        return projections.Count == 1 ? ScalarOf(projections[0].Operand) : null;
    }

    /* ---- the functions of decision 113 ------------------------------------------------ */

    /// <summary>
    /// DATEADD as the Add method of the moment's type - AddYears through AddSeconds, which
    /// the provider translates to DATEADD with that unit. A date without a time of day has
    /// no AddHours, AddMinutes, AddSeconds or AddMilliseconds, and .NET has no method that
    /// adds weeks or quarters (decision 247); the query goes out in native SQL.
    /// </summary>
    private string DateAdd(QueryExpression expression)
    {
        var (count, moment) = (expression.Arguments![0], expression.Arguments[1]);
        if (expression.Unit is DateUnit.Week or DateUnit.Quarter)
        {
            report(ConversionRecordKind.Fallback, $"A moment has no Add{expression.Unit}s in .NET", QueryFeature.Expression);
            return string.Empty;
        }

        // A whole number where the moment stands - T-SQL reads it as a day counted from
        // 1900-01-01 (decision 249) - is no moment in C#, and has no Add method.
        if (moment is { IsConstant: true, IsAggregate: false, Constant.Type: ScalarType.Byte or ScalarType.Short or ScalarType.Int or ScalarType.Long })
        {
            report(ConversionRecordKind.Fallback, "A number stands where the moment of DATEADD stands, which T-SQL reads as a day counted from 1900-01-01 and .NET has no moment for", QueryFeature.Expression);
            return string.Empty;
        }

        if (ScalarOf(moment) == ScalarType.Date && expression.Unit is DateUnit.Hour or DateUnit.Minute or DateUnit.Second or DateUnit.Millisecond)
        {
            report(ConversionRecordKind.Fallback, $"A date without a time of day has no Add{expression.Unit}s in .NET", QueryFeature.Expression);
            return string.Empty;
        }

        return $"{Receiver(moment)}.Add{expression.Unit}s({Operand(count)})";
    }

    /// <summary>
    /// DATEDIFF in the provider's own spelling - there is none in the standard operators -,
    /// or the empty string after a Fallback record where the provider has no form of it.
    /// </summary>
    protected abstract string DateDiff(QueryExpression expression);

    /// <summary>
    /// ROUND as Math.Round(x, places), which the provider translates to ROUND for the
    /// database to compute. A whole number - or a value whose scalar the gate could not
    /// derive - has no unambiguous Math.Round in C#: an int converts to decimal and to double
    /// alike, and the call does not compile; the query goes out in native SQL.
    /// </summary>
    private string Round(QueryOperand value, QueryOperand places)
    {
        if (ScalarOf(value) is not (ScalarType.Decimal or ScalarType.Double or ScalarType.Float) || ScalarOf(value) is not { } scalar)
        {
            report(ConversionRecordKind.Fallback, $"Math.Round over '{value}' has no overload C# can choose without the value being a decimal or a floating-point number", QueryFeature.Expression);
            return string.Empty;
        }

        // Math.Round takes no nullable value: one that may be null is rounded through its
        // Value and the result made nullable again, which EF Core 10.0.10 and the provider of
        // NHibernate 5.7.0 translate as a ROUND of the value itself, NULL where it is NULL
        // (Combined/BenchmarkTrialDefectTest, NHibernate/NHibernateLinqProviderTest).
        if (!LiftsToNullable(value))
        {
            return $"Math.Round({Operand(value)}, {Operand(places)})";
        }

        var receiver = value is { IsColumn: true } ? Operand(value) : $"({Operand(value)})";
        return $"({CSharpTypeConvertor.ToString(LangType.Scalar(scalar))}?)Math.Round({receiver}.Value, {Operand(places)})";
    }

    /// <summary>
    /// Whether C# types the value as a nullable value type: a column of one, an aggregate other
    /// than a count over one, arithmetic with such a side, a conversion of a nullable column, a
    /// COALESCE ending in such a value, a ROUND of one, and a CASE without an ELSE or with such
    /// a branch.
    /// </summary>
    private bool LiftsToNullable(QueryOperand operand)
    {
        if (operand.IsAggregate)
        {
            if (string.Equals(operand.Function, "COUNT", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            return operand.IsColumn
                ? NullableElementType(QueryOperand.Column(operand.Table, operand.Property!)) is not null
                : operand.IsExpression && LiftsToNullable(QueryOperand.Computed(operand.Expression!));
        }

        if (operand.IsColumn)
        {
            return NullableElementType(operand) is not null;
        }

        if (!operand.IsExpression)
        {
            return false;
        }

        var expression = operand.Expression!;
        if (expression.IsBinary)
        {
            return expression.Operator != ExpressionOperator.Concat
                   && (LiftsToNullable(expression.Left!) || LiftsToNullable(expression.Right!));
        }

        if (expression.IsCase)
        {
            return expression.Else is null || expression.Branches!.Any(b => LiftsToNullable(b.Then)) || LiftsToNullable(expression.Else);
        }

        return expression.IsCall && expression.Function switch
        {
            QueryFunction.Cast => NullableElementType(expression.Arguments![0]) is not null,
            QueryFunction.Coalesce or QueryFunction.IsNull => LiftsToNullable(expression.Arguments![^1]),
            QueryFunction.Round => LiftsToNullable(expression.Arguments![0]),
            _ => false,
        };
    }

    /// <summary>The argument of Math.Sqrt, which takes a double: a decimal or a value of no known scalar is cast, which the provider translates to the CAST AS float SQL Server makes of it anyway.</summary>
    private string AsDouble(QueryOperand value)
        => ScalarOf(value) is ScalarType.Double or ScalarType.Float or ScalarType.Int or ScalarType.Long or ScalarType.Short or ScalarType.Byte
            ? Operand(value)
            : $"(double)({Operand(value)})";

    /// <summary>
    /// A conversion: into text by ToString(), which the provider translates to a conversion
    /// of the database - the same text for a number or a moment -, into a number by a C#
    /// cast, nullable where the column is, because SQL converts a NULL into NULL. A text
    /// converted into a number has no C# cast, and the query goes out in native SQL.
    /// </summary>
    private string Cast(QueryOperand value, ScalarType into)
    {
        if (into == ScalarType.String)
        {
            return $"{Receiver(value)}.ToString()";
        }

        if (ScalarOf(value) is ScalarType.String or ScalarType.Char)
        {
            report(ConversionRecordKind.Fallback, $"The text '{value}' has no C# cast into {into}", QueryFeature.Expression);
            return string.Empty;
        }

        var type = CSharpTypeConvertor.ToString(LangType.Scalar(into));
        var nullable = NullableElementType(value) is not null || (value.IsConstant && IsNullLiteral(value.Constant!));
        return $"({type}{(nullable ? "?" : string.Empty)})({Operand(value)})";
    }

    /// <summary>
    /// STRING_AGG as string.Join over the elements of the group, ordered by the steps before
    /// its Select (decision 113). EF Core 10 translates it to STRING_AGG over values it first
    /// turns from NULL into the empty string, and the whole from NULL into the empty string
    /// too - verified -, which is STRING_AGG exactly over a value of text that is never NULL,
    /// in a group, which never is empty: a column that holds no NULL, or an expression - a
    /// concatenation, a conversion into text - over such columns alone, which SQL turns into
    /// NULL only through a NULL in one of them. Anywhere else - a value that may be NULL, a
    /// value that is not text, a chain from a query root, where EF Core 10 joins the list on
    /// the client - the query goes out in native SQL; a list over a correlated subquery
    /// reaches here as the one group of the chain the builder grouped by a constant. A
    /// provider without the translation declares the category inexpressible and never reaches
    /// here.
    /// </summary>
    private string ListAggregate(QueryExpression expression)
    {
        var value = expression.Listed!;

        if (!Scope.Grouped || insideAggregate)
        {
            report(ConversionRecordKind.Fallback, $"string.Join over anything but the elements of a group is not translated by {Provider}, which joins the list on the client", QueryFeature.ListAggregation);
            return string.Empty;
        }

        if (!IsTextThatHoldsNoNull(value))
        {
            report(ConversionRecordKind.Fallback, $"string.Join over '{value}', which is not a value of text known to hold no NULL, takes a NULL as the empty string in {Provider}, where STRING_AGG leaves it out", QueryFeature.ListAggregation);
            return string.Empty;
        }

        var wasInsideAggregate = insideAggregate;
        insideAggregate = true;

        var element = Scope.ElementParam;
        var chain = Scope.Param;
        for (var i = 0; i < expression.Ordering!.Count; i++)
        {
            var key = expression.Ordering[i];
            var method = (i == 0, key.Ascending) switch
            {
                (true, true) => "OrderBy",
                (true, false) => "OrderByDescending",
                (false, true) => "ThenBy",
                (false, false) => "ThenByDescending",
            };

            chain += $".{method}({element} => {Operand(key.Operand)})";
        }

        chain += $".Select({element} => {Operand(value)})";
        insideAggregate = wasInsideAggregate;

        return $"string.Join({StringLiteral(expression.Separator!)}, {chain})";
    }

    /// <summary>
    /// Whether a value string.Join and STRING_AGG join alike (decision 113): a column of text
    /// the mapping says holds no NULL, or an expression of text whose leaves are such columns
    /// and literals alone - a value SQL makes NULL only through a NULL in a column, so one
    /// that is never NULL. A parameter, a subquery or a column that may hold NULL inside it
    /// leaves the difference open, and the value is not admitted.
    /// </summary>
    private bool IsTextThatHoldsNoNull(QueryOperand value)
    {
        if (value.IsColumn)
        {
            return !value.IsAggregate
                && PropertyType(value.Table, value.Property!) is { ScalarType: ScalarType.String }
                && HoldsNoNull(value.Table, value.Property!);
        }

        return value.IsExpression && ScalarOf(value) == ScalarType.String && IsNeverNull(value);
    }

    /// <summary>
    /// A literal other than NULL, a column that holds no NULL, a COUNT, an aggregate over such
    /// a column in a grouped query - a group is never empty -, a COALESCE whose last value is
    /// never NULL, or an expression - no list, no window, no CASE without an ELSE - over such
    /// values alone.
    /// </summary>
    private bool IsNeverNull(QueryOperand operand)
    {
        if (operand.IsConstant)
        {
            return !IsNullLiteral(operand.Constant!);
        }

        if (string.Equals(operand.Function, "COUNT", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (operand.IsColumn)
        {
            return (!operand.IsAggregate || Scope.Grouped) && operand.Property is not null and not "*" && HoldsNoNull(operand.Table, operand.Property);
        }

        if (!operand.IsExpression || operand.IsAggregate)
        {
            return false;
        }

        if (operand.Expression!.Function is QueryFunction.Coalesce or QueryFunction.IsNull)
        {
            return IsNeverNull(operand.Expression.Arguments![^1]);
        }

        return !operand.Expression.IsListAggregate
            && !operand.Expression.IsWindow
            && (!operand.Expression.IsCase || operand.Expression.Else is not null)
            && OperandStructure.Inside(operand.Expression).All(IsNeverNull);
    }

    /// <summary>
    /// The scalar of an operand as this visitor can know it: a constant's own, a column's from
    /// the mapping, an expression's from the typed view, a COUNT's a count; null for the rest.
    /// </summary>
    protected ScalarType? ScalarOf(QueryOperand operand)
    {
        if (string.Equals(operand.Function, "COUNT", StringComparison.OrdinalIgnoreCase))
        {
            return ScalarType.Long;
        }

        if (operand.IsConstant)
        {
            return operand.Constant!.Type;
        }

        if (operand.IsExpression)
        {
            return Typing.ScalarOf(operand.Expression!);
        }

        return operand.IsColumn && operand.Property != "*" && PropertyType(operand.Table, operand.Property!) is { Category: LangTypeCategory.Scalar } type
            ? type.ScalarType
            : null;
    }

    /// <summary>
    /// A searched CASE as nested conditional operators, parenthesized as a whole because the
    /// conditional binds weaker than any comparison around it. Without an ELSE the value is
    /// the null of the branches' scalar, which the gate derived (decision 107); a scalar
    /// nobody derived leaves C# no type to spell the null in, and the CASE is refused rather
    /// than emitted uncompilable.
    /// </summary>
    private string Case(QueryExpression expression)
    {
        string otherwise;
        if (expression.Else is not null)
        {
            otherwise = Operand(expression.Else);
        }
        else if (Typing.ScalarOf(expression) is { } scalar)
        {
            var type = CSharpTypeConvertor.ToString(LangType.Scalar(scalar));
            otherwise = scalar is ScalarType.String or ScalarType.Object or ScalarType.ByteArray
                ? $"({type})null"
                : $"({type}?)null";
        }
        else
        {
            report(
                ConversionRecordKind.Failure,
                $"The CASE '{expression}' has no ELSE and the scalar of its branches does not follow from the mapping, so C# has no type to spell its null in; no artifact was generated.",
                QueryFeature.Expression);
            otherwise = "null";
        }

        var text = otherwise;
        foreach (var branch in expression.Branches!.Reverse())
        {
            text = $"{branch.When.Accept(this)} ? {Operand(branch.Then)} : {text}";
        }

        return $"({text})";
    }

    /// <summary>
    /// One side of a binary expression, parenthesized where C# would regroup it otherwise -
    /// the same precedence the SQL visitor follows.
    /// </summary>
    private string Side(QueryOperand side, QueryExpression parent, bool rightSide)
    {
        var text = Beside(side, rightSide ? parent.Left! : parent.Right!);
        return ExpressionSpelling.NeedsParentheses(side, parent, rightSide) ? $"({text})" : text;
    }

    /// <summary>
    /// The receiver of a member access: an operation is parenthesized, everything else binds
    /// tighter than the dot already. A column of a nullable value type is reached through its
    /// Value - DateTime? has no Year and no AddDays -, which the provider translates as the
    /// column itself (decision 113; the shape a MyBatis source declares a moment in).
    /// </summary>
    protected string Receiver(QueryOperand operand)
    {
        if (operand is { IsExpression: true, IsAggregate: false } && operand.Expression!.IsBinary)
        {
            return $"({Operand(operand)})";
        }

        return Unwrapped(operand);
    }

    /// <summary>The operand, through its Value where it is a column of a nullable value type.</summary>
    private string Unwrapped(QueryOperand operand)
        => NullableElementType(operand) is null ? Operand(operand) : $"{Operand(operand)}.Value";

    /// <summary>
    /// The start of a SUBSTRING as C# counts it (decision 107): the model carries the
    /// position from one, so a number goes out one less, a position the LINQ reader wrote
    /// as <c>x + 1</c> goes out as <c>x</c>, and anything else as <c>x - 1</c>.
    /// </summary>
    private string ZeroBased(QueryOperand position)
    {
        if (position is { IsConstant: true, Function: null }
            && long.TryParse(position.Constant!.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number))
        {
            return (number - 1).ToString(CultureInfo.InvariantCulture);
        }

        if (position is { IsExpression: true, Function: null }
            && position.Expression!.Operator == ExpressionOperator.Add
            && position.Expression.Right is { IsConstant: true, Function: null } one
            && one.Constant!.Text == "1")
        {
            return Operand(position.Expression.Left!);
        }

        return $"{Receiver(position)} - 1";
    }

    /// <summary>
    /// The value with every wildcard of SQL Server made literal (decision 107), as the chain
    /// of Replace calls the provider translates to REPLACE: the escape character first, then
    /// <c>%</c>, <c>_</c> and <c>[</c>.
    /// </summary>
    private static string EscapePattern(string receiver, string escape)
    {
        var text = $"{receiver}.Replace({StringLiteral(escape)}, {StringLiteral(escape + escape)})";
        foreach (var wildcard in new[] { "%", "_", "[" })
        {
            text += $".Replace({StringLiteral(wildcard)}, {StringLiteral(escape + wildcard)})";
        }

        return text;
    }

    /// <summary>
    /// Writes a constant the way C# wants it (decision 024). The model carries the value
    /// undecorated, so the quoting and the numeric suffix are added here from the scalar
    /// type rather than carried over from whatever the source language wrote.
    /// </summary>
    private string Literal(QueryConstant constant) => constant.Type switch
    {
        ScalarType.String => StringLiteral(constant.Text),
        ScalarType.Char => $"'{constant.Text}'",
        ScalarType.Bool => constant.Text.ToLowerInvariant(),
        ScalarType.Long => constant.Text + "L",
        ScalarType.Decimal => constant.Text + "m",
        ScalarType.Double => constant.Text + "d",
        ScalarType.Float => constant.Text + "f",
        ScalarType.DateTime => $"DateTime.Parse(\"{constant.Text}\")",
        ScalarType.Guid => $"Guid.Parse(\"{constant.Text}\")",
        // The same shape for the temporal scalars of decision 071: a parsed constant the
        // provider evaluates on the client and sends as a parameter, like DateTime above.
        ScalarType.Date => $"DateOnly.Parse(\"{constant.Text}\")",
        ScalarType.TimeOfDay => $"TimeOnly.Parse(\"{constant.Text}\")",
        ScalarType.DateTimeOffset => $"DateTimeOffset.Parse(\"{constant.Text}\")",
        ScalarType.Duration => $"TimeSpan.Parse(\"{constant.Text}\")",
        // NULL reaches here as the literal outside the vocabulary that it is (the reader says
        // so); C# spells it in lower case, and the whole point of a NULL projected under a
        // conversion - CAST(NULL AS BIGINT), the empty slot of a path - is the type the cast
        // gives it, which Cast makes nullable.
        _ => IsNullLiteral(constant) ? "null" : constant.Text,
    };

    private static bool IsNullLiteral(QueryConstant constant)
        => constant.Type is null && constant.Text.Equals("NULL", StringComparison.OrdinalIgnoreCase);
}

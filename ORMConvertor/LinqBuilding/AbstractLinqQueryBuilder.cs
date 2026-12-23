using AbstractWrappers;
using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using Common.Convertors;
using Common.Naming;
using Microsoft.CodeAnalysis.CSharp;
using Model;
using Model.AbstractRepresentation;
using Model.QueryInstructions;
using Model.QueryInstructions.Conditions;
using Model.QueryInstructions.Enums;

namespace LinqBuilding;

/// <summary>
/// Emits a LINQ method chain, the query form the two LINQ targets share (decisions 022 and
/// 118): EF Core's own, and the second form of NHibernate's query beside its HQL. The chain
/// is written here once, over the standard query operators, and a target supplies what its
/// provider spells on its own - the root of the chain and the handle it takes, the member a
/// column is reached through, the join operators it translates and the visitor of its
/// expressions.
///
/// The artifact is a method taking the framework's handle and returning <c>IQueryable</c>,
/// with the root written as a call over the handle. Both are deliberate and both are what
/// make the third verification level possible: a query that returns a list would have to be
/// executed to be judged, and a root naming a property of a context would need a generated
/// context class the query builder has no way to produce (decision 027).
/// </summary>
public abstract class AbstractLinqQueryBuilder : AbstractQueryBuilder
{
    /// <summary>LINQ names a column as a member of the row it belongs to, so a column whose row nobody knows and an alias that is no identifier have no spelling here.</summary>
    protected override bool WritesColumnsAsMembers => true;

    private LinqScope scope = new();
    private LinqQueryVisitor visitor = null!;
    private readonly List<string> tupleAliases = [];

    /// <summary>
    /// The alias of every join of the chain being written, the ones still to come included:
    /// the row of a chain past its first join is a lambda parameter that sits beside the
    /// joined alias in the result selector of each later join, so it must not take a name a
    /// later join declares - (t, t) => ... does not compile.
    /// </summary>
    private List<string> joinAliases = [];
    private string orderingAfterProjection = string.Empty;

    /// <summary>
    /// The visitor of the scope a subquery is being rendered inside, so that the nested
    /// visitor can resolve correlated references to the outer lambda's parameter; null at
    /// the top level (decision 061).
    /// </summary>
    private LinqQueryVisitor? enclosingVisitor;

    /// <summary>
    /// Lambda parameters of every enclosing scope. C# forbids a nested lambda parameter
    /// shadowing an enclosing one, so the nested source step renames on collision.
    /// </summary>
    private HashSet<string> enclosingParams = new(StringComparer.Ordinal);

    /// <summary>
    /// Set while composing a subquery operand: the operator decides the chain's ending -
    /// a bare one-column Select for IN, no projection for EXISTS, a terminal aggregate call
    /// appended by the renderer for a scalar comparison (decision 061).
    /// </summary>
    private ComparisonOperator? operandContext;

    /// <summary>
    /// How many parts of a larger query are being composed: a definition the query reads, a
    /// member of a set operation. The one group of an aggregate over a whole result is written
    /// for the query itself only (decision 246): joined as a definition, EF Core 10.0.10 reads
    /// the row DefaultIfEmpty() supplies into the value type of the count and fails over no
    /// rows (measured, <c>Combined/WholeResultAggregateTest</c>).
    /// </summary>
    private int partsOfAQuery;

    /* ---- what a target supplies (decision 118) ----------------------------------------- */

    /// <summary>The provider and its version, as the records name it: "EF Core 10", "NHibernate 5.7.0".</summary>
    protected abstract string Provider { get; }

    /// <summary>The root of a chain over an entity's set, written over the handle: <c>ctx.Set&lt;T&gt;()</c>, <c>session.Query&lt;T&gt;()</c>.</summary>
    protected abstract string Root(string entity);

    /// <summary>The first parameter of the generated method, type and name: <c>DbContext ctx</c>, <c>ISession session</c>.</summary>
    protected abstract string Handle { get; }

    /// <summary>The name of the handle, which no local of the method may take.</summary>
    protected abstract string HandleName { get; }

    /// <summary>How a column is reached as a member of its entity in this target's LINQ.</summary>
    protected abstract ILinqMembers Members { get; }

    /// <summary>The member this target's LINQ names the column as (decision 259 asks whether there is one).</summary>
    protected override string? MemberPathOf(EntityMap map, string column) => Members.PathOf(map, column);

    /// <summary>The visitor of the target's provider over a scope of the chain; <paramref name="outer"/> is the visitor of the scope around a subquery (decision 061).</summary>
    protected abstract LinqQueryVisitor CreateVisitor(
        LinqScope scope,
        Action<ConversionRecordKind, string, QueryFeature?> report,
        Func<SubQueryInstruction, ComparisonOperator, string?> renderSubQuery,
        ExpressionTyping typing,
        LinqQueryVisitor? outer);

    /// <summary>
    /// Appends the join over the equalities of its keys in the operator the provider
    /// translates, or says the provider has none for the kind (<see cref="AbstractQueryBuilder.ReportUnspoken"/>)
    /// and returns false. The sequence, the key selectors and the result selector are
    /// derived; which operator carries them is the target's (decision 118).
    /// </summary>
    protected abstract bool WriteJoin(LinqJoinCall call, QueryArtifact artifact);

    /// <summary>
    /// Where the ordering of a DISTINCT query stands (decision 073): after Distinct(), over
    /// the collapsed shape, for a provider that drops an ordering before a Distinct() without
    /// a row-limiting operator (EF Core 10); before the projection, over the row, for a
    /// provider that keeps it there and refuses an ordering after Distinct() (NHibernate
    /// 5.7.0, decision 118). The keys are projected ones either way - the template's gate
    /// guarantees it - so both shapes name the same values.
    /// </summary>
    protected virtual bool OrdersAfterDistinct => true;

    /// <summary>
    /// Whether the provider translates an aggregate over a whole result as a query (decision
    /// 246): the chain grouped by a constant, the aggregates projected from that one group in
    /// types that hold NULL, <c>DefaultIfEmpty()</c>, and a second projection - which EF Core
    /// 10.0.10 writes as a one-row source left-joined to the grouped query, so the result has
    /// its one row over no rows too (measured, <c>EFCore/EFCoreWholeResultAggregateProviderTest</c>).
    /// A provider the chain was not measured against keeps the answer of decision 113: the
    /// aggregate has no form as a query and the visitor says so.
    /// </summary>
    protected virtual bool WritesAggregateOverWholeResult => false;

    /* ---- the steps -------------------------------------------------------------------- */

    private LinqQueryVisitor NewVisitor(LinqScope of, LinqQueryVisitor? outer)
    {
        var created = CreateVisitor(of, (kind, reason, feature) => Report(kind, reason, feature), RenderSubQuery, Expressions, outer);

        // The visitor resolves the entity behind a subquery's own source when it writes a
        // quantified comparison (decision 119): the nested scope has closed by then, so the
        // lookup by name is the builder's to lend.
        created.EntityByName = EntityFor;
        created.Limits = Limits;
        created.WritesWholeResultAggregates = WritesAggregateOverWholeResult;
        return created;
    }

    protected override void BuildSource(QueryClauses clauses, QueryArtifact artifact)
    {
        // An intermediate result is the local variable that holds its chain (decision 112);
        // its element is an anonymous type, so it names no entity.
        var definition = IsDefinition(clauses.From.Table);
        var map = EntityFor(clauses.From.Table);
        var entity = definition ? null : map?.Entity.Name ?? SingularOf(clauses.From.Table);

        scope = new LinqScope
        {
            Entities = AliasedEntities(clauses),
            Param = FreshName(clauses.From.Alias ?? "c"),
        };
        scope.ElementParam = FreshName(scope.Param == "e" ? "el" : "e");
        scope.Aliases.Add(clauses.From.Alias ?? clauses.From.Table);

        visitor = NewVisitor(scope, enclosingVisitor);

        tupleAliases.Clear();
        tupleAliases.Add(clauses.From.Alias ?? entity ?? clauses.From.Table);
        orderingAfterProjection = string.Empty;

        // The entity the chain yields: the source's, or the one behind the range variable a
        // whole-row projection selects out of the joined row (Select(x => x.t)).
        artifact.ResultEntity = clauses.MaterializesTheSource || clauses.MaterializedTable is not { } materialized
            ? entity
            : IsDefinition(materialized) ? null : EntityFor(materialized)?.Entity.Name ?? SingularOf(materialized);
        artifact.Source.Append(definition ? Variables[clauses.From.Table] : Root(entity!));

        if (map is null && !definition && !IsPairedByConvention(clauses.From.Table))
        {
            Report(
                ConversionRecordKind.Convention,
                $"No entity was mapped to table '{clauses.From.Table}', so the entity name '{entity}' was derived from it.",
                QueryFeature.Projection,
                entity: entity);
        }
    }

    protected override void BuildJoins(QueryClauses clauses, QueryArtifact artifact)
    {
        joinAliases = [.. clauses.Joins.Select(join => join.RightTableAlias ?? Bare(join.RightTable).ToLowerInvariant())];

        foreach (var join in clauses.Joins)
        {
            var rightAlias = join.RightTableAlias ?? Bare(join.RightTable).ToLowerInvariant();
            var rightMap = EntityFor(join.RightTable);
            var rightEntity = rightMap?.Entity.Name ?? SingularOf(join.RightTable);

            // The inner sequence: the entity's set, or the variable of an intermediate result
            // (decision 112), which the provider joins as a derived table.
            var rightSequence = IsDefinition(join.RightTable) ? Variables[join.RightTable] : Root(rightEntity);

            // A cross join has no condition to split (decision 196): it is the SelectMany over
            // the joined sequence itself, below.
            var condition = join.Kind == JoinKind.Cross ? new JoinCondition([], [], [], null) : SplitJoinCondition(join, rightAlias);
            if (condition.Unplaced is { } unplaced)
            {
                ReportUnspoken(
                    $"The condition of the join onto '{join.RightTable}' names the column '{unplaced}' without its table, so a LINQ join cannot tell which of the two rows it belongs to",
                    QueryFeature.Join);
                return;
            }

            // Beyond its keys, a LINQ join can filter only the sequence it joins, which narrows
            // the rows of an inner or a left join exactly and removes rows a right or a full
            // join keeps; a condition naming both rows has no place in it at all. Neither join
            // has a correlated form either, so the query goes out in native SQL (decision 113).
            var beyondKeys = condition.RightOnly.Count > 0 || condition.Rest.Count > 0;
            if (beyondKeys && join.Kind is JoinKind.Right or JoinKind.Full)
            {
                ReportUnspoken(
                    $"The {(join.Kind == JoinKind.Right ? "right" : "full")} join onto '{join.RightTable}' has a condition beyond equalities of columns of the two rows, which LINQ can put neither into the keys of the join nor into a filter of either sequence",
                    QueryFeature.Join);
                return;
            }

            var leftParam = scope.Param;

            // The lambda over the joined sequence's rows: the alias, unless a lambda around this
            // one or a local of the method already holds the name, or - nested in a SelectMany -
            // the row of the chain does.
            var innerParam = rightAlias;
            for (var i = 1; innerParam == leftParam || enclosingParams.Contains(innerParam) || Variables.ContainsValue(innerParam); i++)
            {
                innerParam = rightAlias + i;
            }

            // Each row enters the tuple under the alias the visitor resolves it by (LinqScope.Row),
            // whatever its lambda parameter is called: a parameter is renamed where the alias is
            // taken by an enclosing lambda or by the variable of a derived table, which a lambda
            // may not shadow (decisions 061 and 112), and the member then names the alias.
            var rootMember = scope.Composite ? tupleAliases[0] : clauses.From.Alias ?? leftParam;
            var leftMembers = scope.Composite
                ? tupleAliases.Select(a => $"{leftParam}.{a}").ToList()
                : [leftParam];
            var leftNamed = scope.Composite ? leftMembers : [LinqJoinCall.Member(rootMember, leftParam)];
            var members = string.Join(", ", leftNamed) + $", {LinqJoinCall.Member(rightAlias, innerParam)}";
            var resultSelector = $"({leftParam}, {innerParam}) => new {{ {members} }}";

            // A cross join is the SelectMany over the joined sequence itself (decision 196),
            // which both providers translate to SQL's CROSS JOIN (EFCoreCrossJoinProviderTest,
            // NHibernateLinqProviderTest); whatever the source said about the two rows stays in
            // the filter.
            if (join.Kind == JoinKind.Cross)
            {
                artifact.Joins.Append($"\n        .SelectMany({leftParam} => {rightSequence}, {resultSelector})");
                AdvanceScope(join, rightAlias);
                continue;
            }

            // A condition that names both rows other than as keys, or no key at all, is the
            // correlated SelectMany (decision 113): the joined sequence filtered by the whole
            // condition for each row of the chain, which the provider translates to a join with
            // that condition - and to a left one over DefaultIfEmpty(), which keeps a row of the
            // chain that found no match.
            if (condition.Rest.Count > 0 || condition.Pairs.Count == 0)
            {
                if (InnerPredicate(join, rightAlias, innerParam, join.OnCondition!, correlatedTo: leftParam) is not { } correlated)
                {
                    return;
                }

                var collection = $"{rightSequence}.Where({innerParam} => {correlated})"
                                 + (join.Kind == JoinKind.Left ? ".DefaultIfEmpty()" : string.Empty);

                artifact.Joins.Append($"\n        .SelectMany({leftParam} => {collection}, {resultSelector})");
                AdvanceScope(join, rightAlias);
                continue;
            }

            // Conjuncts that name the joined row alone filter the joined sequence before the
            // join (decision 113): exact for an inner join, and for a left one too, where a row
            // of the chain that finds no match keeps its row exactly as under the ON.
            if (condition.RightOnly.Count > 0)
            {
                var filter = condition.RightOnly.Count == 1
                    ? condition.RightOnly[0]
                    : new LogicalCondition(LogicalOperator.And, condition.RightOnly);

                if (InnerPredicate(join, rightAlias, innerParam, filter, correlatedTo: null) is not { } predicate)
                {
                    return;
                }

                rightSequence += $".Where({innerParam} => {predicate})";
            }

            // The joined row's entity as the scope resolves its alias - through the naming
            // convention too, where the source states no table (decision 050) -, so that the
            // key selectors type its members as the class declares them.
            var keyMap = scope.Entities.GetValueOrDefault(join.RightTableAlias ?? join.RightTable) ?? rightMap;
            var (leftKeys, rightKeys) = KeySelectors(condition.Pairs, keyMap, innerParam);

            var call = new LinqJoinCall(
                join.Kind,
                rightSequence,
                leftParam,
                leftKeys,
                innerParam,
                rightKeys,
                rightAlias,
                leftMembers,
                resultSelector,
                string.Concat(artifact.Source.ToString(), artifact.Joins.ToString()),
                rootMember);

            if (!WriteJoin(call, artifact))
            {
                return;
            }

            AdvanceScope(join, rightAlias);
        }
    }

    /// <summary>From here on the lambdas of the chain range over the joined row, which carries the joined table under its alias.</summary>
    private void AdvanceScope(JoinInstruction join, string rightAlias)
    {
        var declared = join.RightTableAlias ?? join.RightTable;

        // An outer join leaves the rows of one side or both missing where it finds no match,
        // and a COUNT over a column of such a row counts the match, not the row (decision 053).
        if (join.Kind is JoinKind.Right or JoinKind.Full)
        {
            scope.OptionalAliases.UnionWith(scope.Aliases);
        }

        if (join.Kind is JoinKind.Left or JoinKind.Full)
        {
            scope.OptionalAliases.Add(declared);
        }

        tupleAliases.Add(rightAlias);
        scope.Aliases.Add(declared);
        scope.Composite = true;
        scope.Param = FreshParam();
    }

    /// <summary>
    /// The two key selectors of a LINQ join over the column pairs of its condition. A single
    /// key is the member itself: C# infers the key type even where one side is nullable and
    /// the other not. A composite key is an anonymous type on each side, and the two are one
    /// type only where their members agree in name and in type, so a member whose nullability
    /// differs from its counterpart's is cast to the nullable form - a foreign key the entity
    /// declares nullable beside the key it points at -, and where the members would be named
    /// differently, or a cast leaves one without an inferred name, both sides name them after
    /// the joined side's members.
    /// </summary>
    private (string Left, string Right) KeySelectors(
        IReadOnlyList<(QueryOperand Left, QueryOperand Right)> pairs, EntityMap? rightMap, string innerParam)
    {
        var left = pairs.Select(p => visitor.Operand(p.Left)).ToList();
        var right = pairs
            .Select(p => $"{innerParam}.{Members.PathOf(rightMap, p.Right.Property!) ?? p.Right.Property}")
            .ToList();

        if (pairs.Count == 1)
        {
            return (left[0], right[0]);
        }

        var names = right.Select(InferredMember).ToList();
        var named = left.Select(InferredMember).Where((name, i) => name != names[i]).Any()
                    || names.Distinct(StringComparer.Ordinal).Count() != names.Count;

        for (var i = 0; i < pairs.Count; i++)
        {
            var leftMap = pairs[i].Left.Table is { } table ? scope.Entities.GetValueOrDefault(table) : null;
            var leftValue = Members.DeclaredValue(leftMap, pairs[i].Left.Property!);
            var rightValue = Members.DeclaredValue(rightMap, pairs[i].Right.Property!);

            if (leftValue is not { } l || rightValue is not { } r || l.Scalar != r.Scalar || l.Nullable == r.Nullable)
            {
                continue;
            }

            var nullable = $"({CSharpTypeConvertor.ToString(LangType.Scalar(l.Scalar))}?)";
            if (l.Nullable)
            {
                right[i] = nullable + right[i];
            }
            else
            {
                left[i] = nullable + left[i];
            }

            named = true;
        }

        if (named)
        {
            if (names.Distinct(StringComparer.Ordinal).Count() != names.Count)
            {
                names = [.. names.Select((_, i) => $"Key{i + 1}")];
            }

            left = [.. left.Select((key, i) => $"{names[i]} = {key}")];
            right = [.. right.Select((key, i) => $"{names[i]} = {key}")];
        }

        return ($"new {{ {string.Join(", ", left)} }}", $"new {{ {string.Join(", ", right)} }}");
    }

    /// <summary>
    /// A part of a join condition written as the body of a lambda over the joined row
    /// (decision 113): the joined table is that lambda's parameter, every other alias is
    /// reached through the scope of the chain the way a correlated subquery reaches the
    /// query around it (decision 061). A subquery inside it correlates through the same
    /// scope, which is why the builder's own scope is this one while it is written. Null
    /// when a part could not be written, the reason being on the channel already.
    /// </summary>
    /// <param name="correlatedTo">The parameter of the lambda the predicate is nested in - the row of the chain in a SelectMany -, which no lambda inside it may shadow; null where the predicate stands outside any.</param>
    private string? InnerPredicate(JoinInstruction join, string rightAlias, string innerParam, ConditionNode predicate, string? correlatedTo)
    {
        var declared = join.RightTableAlias ?? join.RightTable;
        var inner = new LinqScope
        {
            Entities = new Dictionary<string, EntityMap>(scope.Entities, StringComparer.OrdinalIgnoreCase),
            Param = innerParam,
        };
        inner.ElementParam = FreshName(innerParam == "e" ? "el" : "e");
        inner.Aliases.Add(declared);
        inner.Aliases.Add(rightAlias);
        if (inner.Entities.TryGetValue(declared, out var map))
        {
            inner.Entities.TryAdd(rightAlias, map);
        }

        var innerVisitor = NewVisitor(inner, visitor);
        innerVisitor.InCorrelatedJoin = correlatedTo is not null;

        var savedScope = scope;
        var savedVisitor = visitor;
        var savedEnclosingParams = enclosingParams;

        scope = inner;
        visitor = innerVisitor;
        if (correlatedTo is not null)
        {
            enclosingParams = new HashSet<string>(enclosingParams, StringComparer.Ordinal) { correlatedTo };
        }

        try
        {
            var text = predicate.Accept(innerVisitor);
            return text.Length == 0 ? null : text;
        }
        finally
        {
            scope = savedScope;
            visitor = savedVisitor;
            enclosingParams = savedEnclosingParams;
        }
    }

    private string FreshParam()
    {
        foreach (var candidate in new[] { "t", "row", "q", "z" })
        {
            if (!tupleAliases.Contains(candidate, StringComparer.OrdinalIgnoreCase)
                && !joinAliases.Contains(candidate, StringComparer.OrdinalIgnoreCase)
                && !enclosingParams.Contains(candidate)
                && !Variables.ContainsValue(candidate))
            {
                return candidate;
            }
        }

        return "row" + tupleAliases.Count;
    }

    /// <summary>
    /// A name not taken by any enclosing lambda parameter (decision 061), nor by a variable
    /// that holds an intermediate result (decision 112): C# forbids a lambda parameter that
    /// shadows a local of the method, and the alias of a derived table is its name.
    /// </summary>
    protected string FreshName(string candidate)
    {
        var name = candidate;
        for (int i = 1; enclosingParams.Contains(name) || Variables.ContainsValue(name); i++)
        {
            name = candidate + i;
        }

        return name;
    }

    private IReadOnlyList<WithInstruction>? variablesOf;
    private Dictionary<string, string> variables = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// The local variable of the generated method that holds each intermediate result
    /// (decision 112): the definition's own name, made a C# identifier where it is a
    /// keyword, and numbered on where it would clash with the handle or a parameter of the
    /// method - the variable is a detail of the generated code, as a lambda parameter is,
    /// and is renamed on collision the way a lambda parameter is. Derived once per Build,
    /// before the first step names a lambda parameter.
    /// </summary>
    private Dictionary<string, string> Variables
    {
        get
        {
            if (ReferenceEquals(variablesOf, Definitions))
            {
                return variables;
            }

            variablesOf = Definitions;
            variables = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            var taken = new HashSet<string>(StringComparer.Ordinal) { HandleName };
            foreach (var parameter in Parameters)
            {
                taken.Add(QueryParameterNaming.IdentifierFor(parameter));
            }

            foreach (var definition in Definitions)
            {
                var name = SyntaxFacts.GetKeywordKind(definition.Name) == SyntaxKind.None ? definition.Name : "@" + definition.Name;
                var candidate = name;
                for (var i = 1; taken.Contains(candidate); i++)
                {
                    candidate = name + i;
                }

                taken.Add(candidate);
                variables[definition.Name] = candidate;
            }

            return variables;
        }
    }

    /// <summary>
    /// The declarations of the intermediate results, one statement each, in the order the
    /// query defines them, so that a definition reading an earlier one finds its variable
    /// declared (decision 112). Each body is a chain composed through the eight steps, from
    /// its own root, exactly as an operand of a set operation is. Null when a body could not
    /// be rendered and the reason is on the channel.
    /// </summary>
    private string? DefinitionStatements()
    {
        var statements = new System.Text.StringBuilder();

        foreach (var definition in Definitions)
        {
            var clauses = NormalizeDefinition(definition, out var setOperation);
            var chain = setOperation is not null
                ? RenderSetOperation(setOperation, out _)
                : clauses is not null ? ComposeChain(clauses) : null;

            if (chain is null)
            {
                return null;
            }

            statements.Append($"var {Variables[definition.Name]} = {chain};\n    ");
        }

        return statements.ToString();
    }

    /// <summary>One set of clauses as a whole chain from its root, with the scope it leaves behind restored.</summary>
    private string ComposeChain(QueryClauses clauses)
    {
        var savedScope = scope;
        var savedVisitor = visitor;
        var savedTuples = tupleAliases.ToList();
        var savedJoinAliases = joinAliases;
        var savedOrderingAfter = orderingAfterProjection;

        partsOfAQuery++;
        var artifact = Compose(clauses);
        partsOfAQuery--;
        var chain = Chain(artifact);

        scope = savedScope;
        visitor = savedVisitor;
        tupleAliases.Clear();
        tupleAliases.AddRange(savedTuples);
        joinAliases = savedJoinAliases;
        orderingAfterProjection = savedOrderingAfter;

        return chain;
    }

    /// <summary>The slots of one composed scope as the chain they make, in relational order, the ordering after the projection included.</summary>
    private string Chain(QueryArtifact artifact)
        => string.Concat(
            artifact.Source,
            artifact.Joins,
            artifact.Filter,
            artifact.Grouping,
            artifact.PostFilter,
            artifact.Ordering,
            artifact.Projection,
            orderingAfterProjection,
            artifact.Pagination);

    /// <summary>
    /// The conjuncts of a join condition sorted by where LINQ can put them (decision 113).
    /// <paramref name="Pairs"/> are equalities of a column of the chain's row and a column of
    /// the joined row, which go into the two key selectors; <paramref name="RightOnly"/> names
    /// no row of the chain - the joined row, values, a row of a query around this one -, and
    /// filters the joined sequence; <paramref name="Rest"/> names a row of the chain otherwise,
    /// or holds a subquery, which may. <paramref name="Unplaced"/> is a column the condition
    /// names without a table, which belongs to neither side for certain.
    /// </summary>
    private sealed record JoinCondition(
        List<(QueryOperand Left, QueryOperand Right)> Pairs,
        List<ConditionNode> RightOnly,
        List<ConditionNode> Rest,
        QueryOperand? Unplaced);

    /// <summary>
    /// Sorts the conjuncts of the join's condition (<see cref="JoinCondition"/>). The rows of
    /// the chain are the aliases the scope has declared so far - the source and the joins
    /// before this one -, the joined row is this join's alias, or its table where it has none.
    /// </summary>
    private JoinCondition SplitJoinCondition(JoinInstruction join, string rightAlias)
    {
        var conjuncts = new List<ConditionNode>();
        Conjuncts(join.OnCondition!, conjuncts);

        bool IsRight(string? table)
            => table is not null
               && (string.Equals(table, join.RightTableAlias ?? join.RightTable, StringComparison.OrdinalIgnoreCase)
                   || string.Equals(table, rightAlias, StringComparison.OrdinalIgnoreCase));

        bool IsLeft(string? table) => table is not null && !IsRight(table) && scope.Aliases.Contains(table);

        var split = new JoinCondition([], [], [], null);

        foreach (var conjunct in conjuncts)
        {
            if (conjunct is ComparisonCondition { Operator: ComparisonOperator.Equal, Left: { IsColumn: true, IsAggregate: false } left, Right: { IsColumn: true, IsAggregate: false } right })
            {
                if (IsRight(right.Table) && IsLeft(left.Table))
                {
                    split.Pairs.Add((left, right));
                    continue;
                }

                if (IsRight(left.Table) && IsLeft(right.Table))
                {
                    split.Pairs.Add((right, left));
                    continue;
                }
            }

            var leaves = LeavesOf(conjunct).ToList();
            if (leaves.FirstOrDefault(leaf => leaf.IsColumn && leaf.Table is null) is { } unqualified)
            {
                return split with { Unplaced = unqualified };
            }

            var namesTheChain = leaves.Any(leaf => leaf.IsSubQuery || (leaf.IsColumn && IsLeft(leaf.Table)));
            (namesTheChain ? split.Rest : split.RightOnly).Add(conjunct);
        }

        return split;
    }

    /// <summary>The operands of a top-level conjunction, nested ones flattened; any other condition is a single conjunct.</summary>
    private static void Conjuncts(ConditionNode node, List<ConditionNode> into)
    {
        if (node is LogicalCondition { Operator: LogicalOperator.And } conjunction)
        {
            foreach (var operand in conjunction.Operands)
            {
                Conjuncts(operand, into);
            }

            return;
        }

        into.Add(node);
    }

    /// <summary>The leaves of a condition short of a subquery: columns, values, parameters, and the subqueries themselves.</summary>
    private static IEnumerable<QueryOperand> LeavesOf(ConditionNode node) => node switch
    {
        ComparisonCondition comparison => comparison.Right is null
            ? LeavesOf(comparison.Left)
            : LeavesOf(comparison.Left).Concat(LeavesOf(comparison.Right)),
        LogicalCondition logical => logical.Operands.SelectMany(LeavesOf),
        NotCondition negation => LeavesOf(negation.Operand),
        _ => [],
    };

    private static IEnumerable<QueryOperand> LeavesOf(QueryOperand operand)
    {
        if (operand.IsExpression)
        {
            return OperandStructure.Inside(operand.Expression!).SelectMany(LeavesOf);
        }

        if (operand.IsValueList)
        {
            return operand.Values!.SelectMany(LeavesOf);
        }

        return [operand];
    }

    protected override void BuildFilter(QueryClauses clauses, QueryArtifact artifact)
    {
        if (clauses.Filter is null)
        {
            return;
        }

        artifact.Filter.Append($"\n        .Where({scope.Param} => {clauses.Filter.Accept(visitor)})");
    }

    protected override void BuildGrouping(QueryClauses clauses, QueryArtifact artifact)
    {
        if (clauses.GroupBys.Count == 0)
        {
            // An aggregate over the whole result (decision 246): the one group a grouping by a
            // constant makes, which the projection step completes with the row SQL answers
            // with over no rows.
            if (operandContext is null && partsOfAQuery == 0 && WritesAggregateOverWholeResult && IsAggregateOverWholeResult(clauses))
            {
                artifact.Grouping.Append($"\n        .GroupBy({scope.Param} => 1)");
                EnterGroup([]);
                scope.OneGroup = true;
                scope.WholeResult = true;
            }

            return;
        }

        // One key is g.Key itself. Several go into an anonymous key object, each under a name:
        // a column under its property, which C# infers from the member access, an expression
        // under the alias of the projection that projects the same value. Two columns whose
        // properties share a name - the Id of two tables - would infer one member twice, which
        // C# refuses, so each of them goes under the alias of the projection that projects it.
        // An expression, or such a column, that no projection names has no name the tool may
        // give it (decision 028), and LINQ cannot say the grouping without one, so the query
        // goes out in native SQL (decision 113).
        var inferred = clauses.GroupBys
            .Select(g => g.Key.IsColumn ? InferredMember(visitor.Property(g.Key.Table, g.Key.Property!)) : null)
            .ToList();
        var keys = new List<LinqGroupKey>(clauses.GroupBys.Count);
        var members = new List<string>(clauses.GroupBys.Count);
        for (var i = 0; i < clauses.GroupBys.Count; i++)
        {
            var grouping = clauses.GroupBys[i];
            var key = grouping.Key;
            if (clauses.GroupBys.Count == 1)
            {
                keys.Add(new LinqGroupKey(key, null));
                members.Add(visitor.Visit(grouping));
                continue;
            }

            var own = inferred[i];
            if (own is not null && !inferred.Where((other, j) => j != i && other == own).Any())
            {
                keys.Add(new LinqGroupKey(key, own));
                members.Add(visitor.Visit(grouping));
                continue;
            }

            var name = clauses.Projections.FirstOrDefault(p => p.Alias is not null && OperandStructure.Same(p.Operand, key))?.Alias;
            if (name is null)
            {
                ReportUnspoken(
                    own is null
                        ? $"The grouping key '{key}' is an expression no projection names, and a LINQ key of several parts names every member of its key object"
                        : $"The grouping key '{key}' is a column whose property '{own}' another key shares, no projection names it, and a LINQ key of several parts names each member of its key object once",
                    own is null ? QueryFeature.ComputedGrouping : QueryFeature.Grouping);
                return;
            }

            keys.Add(new LinqGroupKey(key, name));
            members.Add($"{name} = {visitor.Visit(grouping)}");
        }

        // An alias may still meet the property another key infers; C# takes no name twice.
        if (keys.Count > 1 && keys.Select(k => k.Member).Distinct(StringComparer.Ordinal).Count() != keys.Count)
        {
            ReportUnspoken(
                $"Two parts of the grouping key would be one member '{keys.GroupBy(k => k.Member, StringComparer.Ordinal).First(g => g.Count() > 1).Key}' of the LINQ key object, which names each member once",
                QueryFeature.Grouping);
            return;
        }

        var selector = members.Count == 1 ? members[0] : $"new {{ {string.Join(", ", members)} }}";

        artifact.Grouping.Append($"\n        .GroupBy({scope.Param} => {selector})");
        EnterGroup(keys);
    }

    /// <summary>
    /// Whether the query is nothing but aggregates over all its rows (decision 246): no
    /// grouping, every projection an aggregate or the COALESCE(SUM(x), 0) that is the
    /// provider's own Sum (decision 155), and nothing after them - a filter of the one row, an
    /// ordering, a slice or a collapse has no place in the form and the query goes out in
    /// native SQL as before. So does the aggregate of a part of a larger query, a definition
    /// or a member of a set operation, which the caller rules out.
    /// </summary>
    private bool IsAggregateOverWholeResult(QueryClauses clauses)
        => clauses.Projections.Count > 0
           && clauses.Projections.All(p => visitor.AggregatesAllRows(p.Operand))
           && clauses.PostFilter is null
           && clauses.OrderBys.Count == 0
           && clauses.Offset is null
           && clauses.Limit is null
           && !clauses.Distinct;

    /// <summary>
    /// From here on the lambda parameter holds a grouping, which is why the projection step
    /// has to run after the grouping step: the row the chain ranged over is now the element
    /// of the group, and the chain's parameter is the group.
    /// </summary>
    private void EnterGroup(IReadOnlyList<LinqGroupKey> keys)
    {
        scope.ElementParam = scope.Param;
        scope.Grouped = true;
        scope.GroupKeys = keys;
        scope.Param = "g";
    }

    /// <summary>
    /// A scalar subquery whose one value is taken over one group: a list (decision 113), which
    /// the provider translates to STRING_AGG only over the elements of a group, and a SUM under
    /// a provider that coalesces Sum (decision 155), whose subquery is NULL over no rows only
    /// where there is no group. The clauses composed as usual, then grouped by a constant, so
    /// that the value ranges over the elements of the one group, projected as the group's value
    /// and taken by Max() (decision 159): the maximum over at most one group is its value, and
    /// NULL where there is none, as FirstOrDefault() would give - but EF Core writes
    /// FirstOrDefault() as TOP(1), past which SQL Server does not decorrelate the subquery and
    /// runs its joins once per outer row, while Max() is an aggregate it does decorrelate. Null
    /// when the value has no form the provider translates faithfully, which the visitor has
    /// reported.
    /// </summary>
    private string? OverOneGroup(QueryClauses clauses)
    {
        var artifact = Compose(clauses);

        artifact.Grouping.Append($"\n        .GroupBy({scope.Param} => 1)");
        EnterGroup([]);
        scope.OneGroup = true;

        visitor.InProjection = true;
        var value = visitor.Visit(clauses.Projections[0]);
        visitor.InProjection = false;

        if (value.Length == 0)
        {
            return null;
        }

        artifact.Projection.Append($"\n        .Select({scope.Param} => {value})");
        return Chain(artifact) + ".Max()";
    }

    protected override void BuildPostFilter(QueryClauses clauses, QueryArtifact artifact)
    {
        if (clauses.PostFilter is null)
        {
            return;
        }

        artifact.PostFilter.Append($"\n        .Where({scope.Param} => {clauses.PostFilter.Accept(visitor)})");
    }

    protected override void BuildOrdering(QueryClauses clauses, QueryArtifact artifact)
    {
        if (clauses.OrderBys.Count == 0)
        {
            return;
        }

        // Under DISTINCT every ordering follows Distinct() (decision 073) where the provider
        // drops an ordering that precedes a Distinct() without a row-limiting operator, so the
        // artifact would lose an ordering the source stated. The keys are projected ones -
        // the template's gate guarantees it - so they are named on the shape after the
        // collapse: the row itself for a whole entity, a member of the projection otherwise.
        // A provider that refuses an ordering after Distinct() gets it before the projection,
        // over the row, an alias resolved to the value the projection gives it.
        if (clauses.Distinct)
        {
            if (OrdersAfterDistinct)
            {
                orderingAfterProjection = Chain(
                    [.. clauses.OrderBys],
                    clauses.ProjectsWholeEntity && !scope.Grouped ? scope.Param : "p",
                    o => KeyAfterDistinct(clauses, o));
            }
            else
            {
                artifact.Ordering.Append(Chain([.. clauses.OrderBys], scope.Param, o => KeyBeforeProjection(clauses, o)));
            }

            return;
        }

        var before = new List<OrderByInstruction>();
        var after = new List<OrderByInstruction>();

        foreach (var order in clauses.OrderBys)
        {
            // Ordering by a projection alias can only happen once the projection exists, so
            // it goes after Select. The slotted artifact is what makes that possible without
            // the step order having to change (decision 023).
            var byAlias = order.Operand is { IsColumn: true, Table: null, IsAggregate: false }
                          && clauses.Projections.Any(p =>
                              string.Equals(p.Alias, order.Operand.Property, StringComparison.OrdinalIgnoreCase));

            (byAlias ? after : before).Add(order);
        }

        // An OrderBy after the projection starts a new ordering, and the provider discards the
        // one before it (verified against EF Core 10: ORDER BY keeps the later keys alone). So
        // where some keys need the projection and others stand before it, every key goes
        // after it, named by the projected member that carries it - the order of the keys
        // is the source's, and a key left in front would be lost. A key the projection does
        // not carry cannot follow it. Over a grouped scope every key goes before the
        // projection instead, over the group: the template's rule of grouping holds each
        // ordering key of such a scope to the grouping keys and the aggregates of the group,
        // which the lambda over the grouping spells - g.Key.Id, g.Count() -, and a key that
        // names a projection by its alias is the value the projection gives it. EF Core
        // 10.0.10 translates an ordering between GroupBy and Select with an aggregate in its
        // lambda, and the provider of NHibernate 5.7.0 does too (both measured; decision 118
        // for the latter), so the ordering, the projection and the slice name the same rows.
        // Over an ungrouped scope the key stays lost: with a slice it would select other
        // rows, so the query is refused (decision 053); without one only the order of ties
        // changes.
        if (after.Count > 0 && before.Count > 0)
        {
            if (before.All(o => clauses.Projections.Any(p => Projects(p, o))))
            {
                orderingAfterProjection = Chain([.. clauses.OrderBys], "p", o => KeyAfterDistinct(clauses, o));
                return;
            }

            if (scope.Grouped)
            {
                artifact.Ordering.Append(Chain([.. clauses.OrderBys], scope.Param, o => KeyBeforeProjection(clauses, o)));
                return;
            }

            var lost = before.First(o => !clauses.Projections.Any(p => Projects(p, o)));
            if (clauses.Offset is not null || clauses.Limit is not null)
            {
                ReportUnspoken(
                    $"The ordering key '{lost.Operand}' is not projected and stands before a key that names the projection; a LINQ ordering after the projection discards the one before it, so the slice would select other rows",
                    QueryFeature.Ordering);
                return;
            }

            Report(
                ConversionRecordKind.Loss,
                $"The ordering key '{lost.Operand}' is not projected and stands before a key that names the projection; a LINQ ordering after the projection discards the one before it, so the rows come back ordered by the keys after the projection alone.",
                QueryFeature.Ordering);
        }

        artifact.Ordering.Append(Chain(before, scope.Param, o => visitor.Visit(o)));
        orderingAfterProjection = Chain(after, "p", o => $"p.{o.Operand.Property}");
    }

    /// <summary>
    /// The ordering key as the element after Distinct() spells it (decision 073): the row
    /// itself for a whole entity, a member of the grouping key for a grouped whole-entity
    /// projection, and a member of the projected anonymous type otherwise.
    /// </summary>
    private string KeyAfterDistinct(QueryClauses clauses, OrderByInstruction order)
    {
        if (clauses.ProjectsWholeEntity)
        {
            var key = visitor.Visit(order);
            var groupKey = $"{scope.Param}.Key";
            return scope.Grouped && key.StartsWith(groupKey, StringComparison.Ordinal)
                ? "p" + key[groupKey.Length..]
                : key;
        }

        var projection = clauses.Projections.FirstOrDefault(p => Projects(p, order));
        var member = projection?.Alias ?? MemberName(projection?.Operand ?? order.Operand);
        return $"p.{member}";
    }

    /// <summary>
    /// The ordering key before the projection, over the row or over the group: a key that
    /// names a projection by its alias is the value that projection gives it, any other key
    /// is itself.
    /// </summary>
    private string KeyBeforeProjection(QueryClauses clauses, OrderByInstruction order)
    {
        var projection = order.Operand is { IsColumn: true, Table: null, IsAggregate: false }
            ? clauses.Projections.FirstOrDefault(p => string.Equals(p.Alias, order.Operand.Property, StringComparison.OrdinalIgnoreCase))
            : null;

        return projection is null ? visitor.Visit(order) : visitor.Visit(projection);
    }

    /// <summary>
    /// The member a projected operand is named by in the anonymous type when it carries no
    /// alias: the property behind a column - an aggregate over a column included, as it has
    /// been all along. An expression without an alias never reaches here: the template's
    /// gate refuses it (decision 107).
    /// </summary>
    private string MemberName(QueryOperand operand)
        => operand.IsColumn ? InferredMember(visitor.Property(operand.Table, operand.Property!)) : operand.ToString();

    /// <summary>
    /// The member C# infers for an anonymous type from a member access: the last name of the
    /// path - <c>id</c> for a foreign key column written through its navigation as
    /// <c>customer.id</c> (<see cref="ColumnMember"/>), the property itself otherwise.
    /// </summary>
    private static string InferredMember(string path) => path[(path.LastIndexOf('.') + 1)..];

    private static string Chain(
        List<OrderByInstruction> orders,
        string param,
        Func<OrderByInstruction, string> key)
    {
        var text = string.Empty;
        for (int i = 0; i < orders.Count; i++)
        {
            var method = (i == 0, orders[i].Asc) switch
            {
                (true, true) => "OrderBy",
                (true, false) => "OrderByDescending",
                (false, true) => "ThenBy",
                (false, false) => "ThenByDescending",
            };

            text += $"\n        .{method}({param} => {key(orders[i])})";
        }

        return text;
    }

    protected override void BuildProjection(QueryClauses clauses, QueryArtifact artifact)
    {
        // Inside a subquery operand the operator owns the ending (decision 061): EXISTS
        // needs no projection under its Any(), IN needs the single column bare - an
        // anonymous type would not Contains against the outer operand - and a scalar
        // comparison gets its terminal aggregate appended by the renderer.
        if (operandContext is { } context)
        {
            if (context == ComparisonOperator.In)
            {
                artifact.Projection.Append(
                    $"\n        .Select({scope.Param} => {visitor.Visit(clauses.Projections[0])})");
            }

            // IN and EXISTS carry a DISTINCT literally (decision 073). A scalar operand never
            // arrives with one: it is a single ungrouped aggregate, over which the template's
            // gate has already left the collapse out as the identity it is.
            AppendDistinct(clauses, artifact);
            return;
        }

        // Rule Q3: no projection means the whole entity is materialized, and in LINQ that is
        // simply the absence of a Select.
        if (clauses.ProjectsWholeEntity && !scope.Grouped)
        {
            // The whole row of one range variable of a join is that member of the joined row,
            // selected out of the tuple - the source's own as much as any other's; only the
            // absence of a projection is the whole joined row, the tuple itself.
            if (clauses.ProjectsOneWholeRow && scope.Composite)
            {
                artifact.Projection.Append($"\n        .Select({scope.Param} => {scope.Row(clauses.MaterializedAlias)})");
            }

            AppendDistinct(clauses, artifact);
            return;
        }

        if (clauses.ProjectsWholeEntity)
        {
            artifact.Projection.Append($"\n        .Select({scope.Param} => {scope.Param}.Key)");
            AppendDistinct(clauses, artifact);
            return;
        }

        // A member of the anonymous type needs a name of its own: an aggregate over the whole
        // row carries none without an alias - SQL gives the column none, and the tool does not
        // invent one -, and two columns of one name are two members C# refuses (CS0833). The
        // query goes out in native SQL, whose row class holds both to the same rule and says
        // so (decision 113).
        var names = clauses.Projections.Select(p => p.Alias ?? MemberName(p.Operand)).ToList();
        if (names.FirstOrDefault(name => !SyntaxFacts.IsValidIdentifier(name.TrimStart('@'))) is { } nameless)
        {
            ReportUnspoken(
                $"The column '{clauses.Projections[names.IndexOf(nameless)].Operand}' of the result carries no name, and a member of an anonymous type needs one",
                QueryFeature.Projection);
            return;
        }

        if (names.GroupBy(name => name, StringComparer.Ordinal).FirstOrDefault(g => g.Count() > 1) is { } twice)
        {
            ReportUnspoken(
                $"Two columns of the result are named '{twice.Key}', and an anonymous type has one member of one name",
                QueryFeature.Projection);
            return;
        }

        // The one group of an aggregate over the whole result (decision 246): each value in a
        // type that holds NULL, then the row DefaultIfEmpty() supplies where there is no group
        // - every value NULL there -, and over it the values SQL answers with: 0 for a count
        // and for the provider's own Sum, NULL for any other aggregate.
        if (scope.WholeResult)
        {
            var row = FreshName("r");
            var grouped = new List<string>(clauses.Projections.Count);
            var answered = new List<string>(clauses.Projections.Count);

            visitor.InProjection = true;
            for (var i = 0; i < clauses.Projections.Count; i++)
            {
                if (visitor.OverWholeResult(clauses.Projections[i].Operand, out var zeroOverNoRows) is not { } value)
                {
                    visitor.InProjection = false;
                    return;
                }

                grouped.Add($"{names[i]} = {value}");
                answered.Add(zeroOverNoRows ? $"{names[i]} = {row}.{names[i]} ?? 0" : $"{names[i]} = {row}.{names[i]}");
            }

            visitor.InProjection = false;

            artifact.Projection.Append($"\n        .Select({scope.Param} => new {{ {string.Join(", ", grouped)} }})");
            artifact.Projection.Append("\n        .DefaultIfEmpty()");
            artifact.Projection.Append($"\n        .Select({row} => new {{ {string.Join(", ", answered)} }})");
            return;
        }

        visitor.InProjection = true;
        var members = clauses.Projections
            .Select(p => $"{p.Alias ?? MemberName(p.Operand)} = {visitor.Visit(p)}")
            .ToList();
        visitor.InProjection = false;

        artifact.Projection.Append($"\n        .Select({scope.Param} => new {{ {string.Join(", ", members)} }})");
        AppendDistinct(clauses, artifact);
    }

    /// <summary>
    /// Distinct() follows the projection it collapses (decision 073), which is why it is
    /// written by the projection step rather than by a step of its own; the ordering and the
    /// slice are appended after it.
    /// </summary>
    private static void AppendDistinct(QueryClauses clauses, QueryArtifact artifact)
    {
        if (clauses.Distinct)
        {
            artifact.Projection.Append("\n        .Distinct()");
        }
    }

    protected override void BuildPagination(QueryClauses clauses, QueryArtifact artifact)
    {
        if (clauses.Offset is null && clauses.Limit is null)
        {
            return;
        }

        // T-SQL counts rows in bigint, Skip and Take in Int32; a value between the two has
        // no faithful LINQ form and dropping it would change which rows come back, so the
        // query goes out in native SQL, which counts in bigint (decision 113). Only a stated
        // number can be out of range: a bound count is typed Int by the template
        // (decision 085) and has nothing left to overflow.
        if (clauses.Offset?.Value > int.MaxValue || clauses.Limit?.Value > int.MaxValue)
        {
            ReportUnspoken(
                "The pagination value exceeds Int32, which Skip and Take cannot carry",
                QueryFeature.Pagination);
            return;
        }

        // A bound count is the parameter of the generated method, captured by the chain the
        // way a parameter of a condition is captured by its lambda.
        if (clauses.Offset is { } offset)
        {
            artifact.Pagination.Append($"\n        .Skip({Spelled(offset)})");
        }

        if (clauses.Limit is { } limit)
        {
            artifact.Pagination.Append($"\n        .Take({Spelled(limit)})");
        }
    }

    /// <summary>
    /// Renders a subquery operand as a nested chain from its own root (decision 061). The
    /// visitor decides what surrounds it - Contains for IN, Any for EXISTS, nothing for a
    /// scalar - and this renderer decides how the chain ends: bare for EXISTS, a one-column
    /// Select for IN, a terminal aggregate call for a scalar, and for a scalar that is a list,
    /// or a SUM under a provider that coalesces Sum, the chain grouped by a constant
    /// (<see cref="OverOneGroup"/>). A scalar subquery
    /// that is not a single ungrouped aggregate has no faithful LINQ form - First() would
    /// silently pick one row where SQL refuses several - and the query goes out in native
    /// SQL, which writes the subquery as the source did (decision 113).
    /// </summary>
    private string? RenderSubQuery(SubQueryInstruction subQuery, ComparisonOperator op)
    {
        var clauses = NormalizeSubQueryOperand(subQuery, op, out var setOperation);

        var scalar = op is not (ComparisonOperator.Exists or ComparisonOperator.In);

        // A set operation as the body (decision 120): the members compose into one chain -
        // a.Union(b) - which Contains and Any range over the way they range over one chain.
        // A scalar comparison against it has no terminal aggregate to take, so it goes out in
        // native SQL (decision 113), which writes the subquery as the source did.
        if (setOperation is not null)
        {
            if (scalar)
            {
                ReportUnspoken(
                    "A scalar comparison against a set operation has no LINQ form - the composed rows carry no single aggregate to take",
                    QueryFeature.Subquery);
                return null;
            }

            return InNestedFrame(op, () => RenderSetOperation(setOperation, out _));
        }

        if (clauses is null)
        {
            return null;
        }

        // A list joined over a correlated subquery (decision 113): EF Core 10 does not
        // translate string.Join over a chain from a query root - it fetches the rows and joins
        // them on the client -, but it does over the elements of a group, and a scalar
        // subquery has a form with exactly one group: the chain grouped by a constant, the
        // list over that group, and Max() over its at most one value (decision 159). Over no
        // rows there is no group and the subquery yields NULL, as STRING_AGG over nothing does - the
        // reason a grouping by a constant is no form for an aggregate over a whole result,
        // which must yield its one row, does not hold for a scalar operand (verified against
        // 10.0.10). What the list may join - a value of text that holds no NULL - the visitor
        // rules on as it does inside a grouped query.
        if (scalar && clauses.GroupBys.Count == 0 && clauses.Projections[0].Operand is { IsExpression: true } listed && listed.Expression!.IsListAggregate)
        {
            return InNestedFrame(op, () => OverOneGroup(clauses));
        }

        // A SUM, which over no rows is NULL, under a provider whose Sum is 0 there (decision
        // 155): the same one group, absent over no rows, so the subquery yields NULL - unless
        // the subquery stands inside COALESCE(…, 0), which is the plain Sum exactly.
        if (scalar && clauses.GroupBys.Count == 0 && clauses.Projections[0].Operand is { Function: "SUM" }
            && visitor.CoalescesSum && !visitor.WritesCoalescedSum)
        {
            return InNestedFrame(op, () => OverOneGroup(clauses));
        }

        if (scalar && (clauses.GroupBys.Count > 0 || !clauses.Projections[0].Operand.IsAggregate))
        {
            ReportUnspoken(
                "A scalar subquery that is not a single ungrouped aggregate has no LINQ form - First() would silently pick one row where SQL refuses several",
                QueryFeature.Subquery);
            return null;
        }

        if (op == ComparisonOperator.In
            && clauses.GroupBys.Count == 0
            && clauses.Projections[0].Operand.IsAggregate)
        {
            ReportUnspoken(
                "An aggregate projected without a grouping cannot stand inside a LINQ subquery's Select",
                QueryFeature.Subquery);
            return null;
        }

        return InNestedFrame(op, () =>
        {
            var chain = Chain(Compose(clauses));
            if (!scalar)
            {
                return chain;
            }

            // SQL's average is the provider's cast back where it averages a whole number in
            // floating point, nullable because the subquery may select nothing (decision 161).
            var terminated = chain + TerminalAggregate(clauses.Projections[0]);
            return SqlAverage.IsAverage(clauses.Projections[0].Operand)
                ? visitor.AverageOverValues(clauses.Projections[0].Operand.Bare(), terminated, mayBeNull: true)
                : terminated;
        });
    }

    /// <summary>
    /// Renders a nested scope inside the enclosing one (decision 061): the enclosing scope,
    /// visitor and aliases are set aside, the nested chain sees them as the scope it
    /// correlates with - the lambda parameters it must not shadow -, and everything is
    /// restored when the chain is done. The chain was written for a multi-line method body;
    /// embedded in a condition it reads as one expression, so the step breaks are flattened.
    /// </summary>
    private string? InNestedFrame(ComparisonOperator op, Func<string?> render)
    {
        var savedScope = scope;
        var savedVisitor = visitor;
        var savedTuples = tupleAliases.ToList();
        var savedJoinAliases = joinAliases;
        var savedOrderingAfter = orderingAfterProjection;
        var savedContext = operandContext;
        var savedEnclosingVisitor = enclosingVisitor;
        var savedEnclosingParams = enclosingParams;

        enclosingVisitor = visitor;
        enclosingParams = new HashSet<string>(enclosingParams, StringComparer.Ordinal)
        {
            savedScope.Param,
            savedScope.ElementParam,
        };
        operandContext = op;

        var chain = render();

        scope = savedScope;
        visitor = savedVisitor;
        tupleAliases.Clear();
        tupleAliases.AddRange(savedTuples);
        joinAliases = savedJoinAliases;
        orderingAfterProjection = savedOrderingAfter;
        operandContext = savedContext;
        enclosingVisitor = savedEnclosingVisitor;
        enclosingParams = savedEnclosingParams;

        return chain?.Replace("\n        ", "");
    }

    /// <summary>
    /// The terminal call a scalar subquery's single aggregate becomes. Over the distinct
    /// values of the column (decision 102) it is a Select of the column, collapsed, then
    /// the parameterless aggregate - <c>.Select(o =&gt; o.CustomerId).Distinct().Count()</c>.
    /// </summary>
    private string TerminalAggregate(ProjectInstruction projection)
    {
        var aggregated = projection.Operand;
        var bare = aggregated.Bare();

        if (aggregated.Function == "COUNT" && !aggregated.Distinct)
        {
            if (bare.Property != "*")
            {
                Report(
                    ConversionRecordKind.Convention,
                    $"COUNT({bare}) was written as Count(), which counts rows rather than non-null values.",
                    QueryFeature.Aggregation);
            }

            return ".Count()";
        }

        var method = aggregated.Function switch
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
            Report(
                ConversionRecordKind.Failure,
                $"Aggregate function {aggregated.Function} has no LINQ counterpart; the query was not generated.",
                QueryFeature.Aggregation);
            return string.Empty;
        }

        // The argument the aggregate ranges over - a column, or an expression (decision 107)
        // - written over the row of the nested scope.
        var argument = $"{scope.Param} => {visitor.Operand(bare)}";
        return aggregated.Distinct
            ? $".Select({argument}).Distinct().{method}()"
            : $".{method}({argument})";
    }

    protected override List<ConversionSource> BuildSetOperation(SetOperationInstruction instruction)
    {
        var chain = RenderSetOperation(instruction, out var elementEntity);
        if (chain is null)
        {
            return [];
        }

        var returnType = elementEntity is not null ? $"IQueryable<{elementEntity}>" : "IQueryable";
        if (DefinitionStatements() is not { } statements)
        {
            return [];
        }

        return [Method(returnType, statements, chain)];
    }

    private string? RenderSetOperation(SetOperationInstruction instruction, out string? elementEntity)
    {
        elementEntity = null;

        // The anonymous types of two projections are one type only when their members are
        // spelled alike, so every member takes the leftmost member's names by position - the
        // names SQL gives the result anyway (decision 112).
        instruction = NamedAfterTheLeftmost(instruction);

        var left = RenderOperandChain(instruction.Left, out var leftEntity);
        var right = RenderOperandChain(instruction.Right, out var rightEntity);
        if (left is null || right is null)
        {
            return null;
        }

        // LINQ set operations compose two queryables of one element type. Two whole-entity
        // operands of the same entity keep that type; two projections each build an anonymous
        // type and are left to the compilation level to judge. What cannot type-check at all
        // is a whole entity against anything else, and emitting it anyway would only move the
        // error into the consumer's build (decision 053) - so the query goes out in native
        // SQL, where a set operation composes rows rather than types (decision 113).
        if (!string.Equals(leftEntity, rightEntity, StringComparison.Ordinal))
        {
            ReportUnspoken(
                "The two sides of the set operation materialize different element types, which LINQ cannot compose",
                QueryFeature.SetOperation);
            return null;
        }

        var method = visitor.Visit(instruction);
        if (method.Length == 0)
        {
            return null;
        }

        elementEntity = leftEntity;
        return $"{left}\n        .{method}({right})";
    }

    /// <summary>
    /// One operand as a full chain from its own root. The entity name comes out only when
    /// the operand materializes whole entities of a nameable type; null stands for an
    /// anonymous element type.
    /// </summary>
    private string? RenderOperandChain(SubQueryInstruction operand, out string? elementEntity)
    {
        var body = Unwrap(operand.Instructions);

        if (body.Count == 1 && body[0] is SetOperationInstruction nested)
        {
            return RenderSetOperation(nested, out elementEntity);
        }

        elementEntity = null;

        var clauses = Normalize(body);
        if (clauses is null)
        {
            return null;
        }

        partsOfAQuery++;
        var artifact = Compose(clauses);
        partsOfAQuery--;
        elementEntity = YieldsAnEntity(clauses) ? artifact.ResultEntity : null;

        return Chain(artifact);
    }

    /// <summary>
    /// Whether the chain's element is an entity: a whole-entity query that is not grouped and
    /// whose row is not the tuple of a join - the source's row before any join, or the one
    /// member of the joined row a whole-row projection selects out of it.
    /// </summary>
    private bool YieldsAnEntity(QueryClauses clauses)
        => clauses.ProjectsWholeEntity && !scope.Grouped && (!scope.Composite || clauses.ProjectsOneWholeRow);

    protected override List<ConversionSource> FinalizeQuery(QueryClauses clauses, QueryArtifact artifact)
    {
        var chain = Chain(artifact);

        // A projection into an anonymous type, a tuple produced by a join and a grouping all
        // have element types the artifact cannot name, so the method is typed non-generically;
        // so has the row of an intermediate result (decision 112).
        var returnType = YieldsAnEntity(clauses) && artifact.ResultEntity is not null
            ? $"IQueryable<{artifact.ResultEntity}>"
            : "IQueryable";

        // The intermediate results as variables before the chain (decision 112), rendered
        // after the chain is assembled, because composing them moves the scope the chain read.
        if (DefinitionStatements() is not { } statements)
        {
            return [];
        }

        return [Method(returnType, statements, chain)];
    }

    /// <summary>
    /// The generated method around the chain. LINQ needs no binding call: the parameters of
    /// the method are captured by the lambdas of the chain, which is how the source wrote
    /// them too (decision 083).
    /// </summary>
    private ConversionSource Method(string returnType, string statements, string chain)
    {
        var method =
            $$"""
            public static {{returnType}} {{MethodName}}({{Handle}}{{CSharpParameters()}})
            {
                {{statements}}return {{chain}};
            }
            """;

        return new() { Content = method, ContentType = MethodArtifact };
    }

    private static string Bare(string table) => EntityTableNaming.BareName(table);

    private static string SingularOf(string table) => EntityTableNaming.EntityNameFor(table);
}

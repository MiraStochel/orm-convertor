using AbstractWrappers;
using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using Common.Naming;
using JavaEntityParsing;
using Model;
using Model.AbstractRepresentation;
using Model.QueryInstructions;
using Model.QueryInstructions.Conditions;
using Model.QueryInstructions.Enums;

namespace JakartaPersistence;

/// <summary>
/// Emits JPQL (decision 077): the query language both implementations share, in the
/// standard form wherever JPQL 3.2 has one. Two artifacts leave here, as for NHibernate
/// (decision 025): a Java method over the EntityManager, and the bare JPQL. Pagination
/// lives on the query object outside the text, exactly as with HQL (decision 060);
/// set operations, standard since JPQL 3.2, compose the operands through the same eight
/// steps the Dapper builder uses.
/// </summary>
public abstract class AbstractJpaQueryBuilder : AbstractQueryBuilder
{
    private JpqlQueryVisitor visitor = null!;

    private Dictionary<string, EntityMap> currentAliases = new(StringComparer.OrdinalIgnoreCase);

    private Dictionary<string, EntityMap>? enclosingAliases;

    protected override ConversionContentType MethodArtifact => ConversionContentType.JavaQuery;

    /// <summary>Java methods are camelCase, so the name of a named query is spelled that way (decision 081).</summary>
    protected override string MethodName => QueryMethodNaming.CamelCase(QueryName, "query");

    /// <summary>The method in a class of the entities' package (decision 267), with the imports of the types it names.</summary>
    public override string AsFile(ConversionSource artifact)
    {
        if (artifact.ContentType != ConversionContentType.JavaQuery)
        {
            return base.AsFile(artifact);
        }

        var package = EntityMaps.Select(map => map.Entity.Namespace).FirstOrDefault(name => !string.IsNullOrEmpty(name));
        return QueryFile.Java(
            artifact.Content,
            "public final class",
            QueryFile.TypeName(MethodName, "Query", EntityMaps.Select(map => map.Entity.Name)),
            package,
            [
                "jakarta.persistence.EntityManager", "jakarta.persistence.Query", "jakarta.persistence.TypedQuery",
                .. Profile.QueryImports ?? [],
                .. QueryFile.JavaTypes,
            ],
            [.. EntityMaps.Select(map => string.IsNullOrEmpty(map.Entity.Namespace) ? map.Entity.Name : $"{map.Entity.Namespace}.{map.Entity.Name}")]);
    }

    /// <summary>
    /// JPQL is the one target language of the six that spells a positional parameter, so a
    /// positional parameter stays positional here and is renamed nowhere (decision 083).
    /// </summary>
    protected override bool WritesPositionalParameters => true;

    /// <summary>
    /// The slice is setFirstResult and setMaxResults on the query object, so a bound row
    /// count never reaches the JPQL text (decision 085).
    /// </summary>
    protected override bool WritesRowCountsIntoQueryText => false;

    /// <summary>JPQL names a column as a path over the row it belongs to, so a column whose row nobody knows and an alias that is no identifier have no spelling here.</summary>
    protected override bool WritesColumnsAsMembers => true;

    /// <summary>The profile of the implementation whose query this is (decision 076).</summary>
    protected abstract JpaImplementationProfile Profile { get; }

    /// <summary>
    /// What JPQL does not speak goes out as native SQL through createNativeQuery, written by
    /// the shared T-SQL writer under this builder's descriptor (decision 113).
    /// </summary>
    protected override AbstractQueryBuilder NativeSqlBuilder() => new JpaNativeSqlQueryBuilder(Descriptor, Profile);

    /// <summary>The Java type the implementation reads the column into (decision 254).</summary>
    protected override Model.AbstractRepresentation.Enums.ScalarType ScalarOverColumn(Model.AbstractRepresentation.Enums.ScalarType scalar, PropertyMap column)
        => JavaColumnScalar.Of(scalar, column.Type, Profile.GuidAsText);

    /// <summary>
    /// The limit of recursion is a call on the query object where the implementation has one
    /// (decision 139), so the query stays in its language; otherwise it goes to native SQL.
    /// </summary>
    protected override bool WritesRecursionLimit => Profile.RecursionLimitCall is not null;

    protected override void BuildSource(QueryClauses clauses, QueryArtifact artifact)
    {
        var aliased = AliasedEntities(clauses);
        if (enclosingAliases is not null)
        {
            foreach (var (outerAlias, outerMap) in enclosingAliases)
            {
                aliased.TryAdd(outerAlias, outerMap);
            }
        }

        currentAliases = aliased;

        // An intermediate result is read under its own name, and always with an alias: HQL
        // does not resolve a path over a common table expression read without one (decision
        // 112, verified). It materializes into no class, so the query is the untyped one.
        var definition = IsDefinition(clauses.From.Table);
        var map = EntityFor(clauses.From.Table);
        var entity = definition ? clauses.From.Table : map?.Entity.Name ?? EntityTableNaming.EntityNameFor(clauses.From.Table);
        var alias = clauses.From.Alias ?? (definition ? entity : entity.ToLowerInvariant());

        var intermediate = aliased
            .Where(pair => pair.Value.Table is { } table && IsDefinition(table))
            .Select(pair => pair.Key)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        visitor = new JpqlQueryVisitor(
            aliased,
            alias,
            (kind, reason, feature) => Report(kind, reason, feature),
            RenderSubQuery,
            Expressions,
            intermediate,
            Profile,
            () => writesTemporalValueList = true,
            ConversionOf);

        // The entity the query materializes: the source's, or the one behind the range variable
        // a whole-row projection names (select c from R r join C c …).
        artifact.ResultEntity = clauses.MaterializesTheSource || clauses.MaterializedTable is not { } materialized
            ? definition ? null : entity
            : IsDefinition(materialized) ? null : EntityFor(materialized)?.Entity.Name ?? EntityTableNaming.EntityNameFor(materialized);
        artifact.Source.Append($"from {entity} {JpqlNames.Alias(alias)}");

        // JPQL has no other spelling of an entity name than the name itself (JpqlNames).
        if (!definition && Profile.EntityNamesRefused?.Contains(entity) == true)
        {
            ReportUnspoken(
                $"JPQL in {Profile.Implementation} does not read '{entity}', which is spelled like a word of its grammar, as the name of an entity",
                QueryFeature.Projection);
        }

        if (map is null && !definition && !IsPairedByConvention(clauses.From.Table))
        {
            Report(
                ConversionRecordKind.Convention,
                $"No entity was mapped to table '{clauses.From.Table}', so the entity name '{entity}' was derived from it.",
                QueryFeature.Projection,
                entity: entity);
        }
    }

    /// <summary>
    /// Whether the joins of the clauses being composed are written in JPQL's original
    /// spelling of an inner join - further range variables of the from clause, their
    /// conditions conjoined into the where clause - instead of as entity joins.
    /// <see cref="RenderSubQuery"/> sets it for a subquery under an implementation that
    /// leaves an entity join of a subquery out of its SQL
    /// (<see cref="JpaImplementationProfile.DropsJoinsInSubqueries"/>); the top of a query
    /// and a set operation's operands keep the entity join.
    /// </summary>
    private bool joinsAsRangeVariables;

    protected override void BuildJoins(QueryClauses clauses, QueryArtifact artifact)
    {
        if (joinsAsRangeVariables)
        {
            foreach (var join in clauses.Joins)
            {
                artifact.Source.Append(", ").Append(visitor.RangeVariable(join));
            }

            return;
        }

        var innerAliases = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // The range variable the entity joins written after a cross join belong to, with the
        // aliases joined onto it since (decision 196); empty until the first cross join, before
        // which every alias of the scope belongs to the root.
        var boundTo = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var join in clauses.Joins)
        {
            // A cross join is a further range variable of the from clause (decision 196), in the
            // order the query wrote it: in the from clause where no entity join precedes it, else
            // after the last entity join, where JPQL reads it as well.
            if (join.Kind == JoinKind.Cross)
            {
                var written = visitor.RangeVariable(join);
                if (artifact.Joins.Length == 0)
                {
                    artifact.Source.Append(", ").Append(written);
                }
                else
                {
                    artifact.Joins.Append(", ").Append(written);
                }

                boundTo.Clear();
                boundTo.Add(join.RightTableAlias ?? join.RightTable);
                continue;
            }

            // An implementation that binds an entity join to the last range variable before it
            // (Hibernate 7.4.5, measured) refuses the join's condition where it names another
            // root; the native SQL names every table in one join chain (decision 113).
            if (Profile.JoinBindsToTheLastRangeVariable
                && boundTo.Count > 0
                && AliasesNamedIn(join.OnCondition).FirstOrDefault(named => !boundTo.Contains(named) && !string.Equals(named, join.RightTableAlias ?? join.RightTable, StringComparison.OrdinalIgnoreCase)) is { } elsewhere)
            {
                ReportUnspoken(
                    $"{Profile.Implementation} binds the join onto '{join.RightTable}' to the range variable the comma before it declared, and its condition names '{elsewhere}', another root of the from clause",
                    QueryFeature.Join);
                return;
            }

            if (boundTo.Count > 0)
            {
                boundTo.Add(join.RightTableAlias ?? join.RightTable);
            }

            // An implementation that writes the inner joins after every outer join (EclipseLink
            // 5.0.0, measured) leaves the condition of an outer join that names an inner join's
            // alias naming a table SQL Server has not met yet; the native SQL keeps the order
            // of the query (decision 113).
            if (Profile.InnerJoinsFollowOuterJoins
                && join.Kind != JoinKind.Inner
                && AliasesNamedIn(join.OnCondition).FirstOrDefault(innerAliases.Contains) is { } inner)
            {
                ReportUnspoken(
                    $"{Profile.Implementation} writes the inner joins after the outer ones, so the condition of the outer join onto '{join.RightTable}' would name '{inner}' before SQL Server has met it",
                    QueryFeature.Join);
                return;
            }

            // An entity the implementation reads as an attribute of an entity already in the
            // from clause is joined by its fully qualified class name (JpqlQueryVisitor); one
            // without a package has no such name, and the bare one would join the attribute.
            if (Profile.ResolvesNamesAsAttributesBeforeEntities && ShadowedWithoutPackage(join) is { } shadowed)
            {
                ReportUnspoken(
                    $"{Profile.Implementation} reads '{shadowed}' in a join as the attribute of that name of an entity already in the from clause, and the entity has no package to be named by",
                    QueryFeature.Join);
                return;
            }

            if (join.Kind == JoinKind.Inner)
            {
                innerAliases.Add(join.RightTableAlias ?? join.RightTable);
            }

            if (artifact.Joins.Length > 0)
            {
                artifact.Joins.AppendLine();
            }

            artifact.Joins.Append("    ").Append(join.Accept(visitor));
        }
    }

    /// <summary>The name of the entity a join brings in where an attribute of a mapped entity is spelled the same and the entity has no package; null otherwise.</summary>
    private string? ShadowedWithoutPackage(JoinInstruction join)
    {
        if (IsDefinition(join.RightTable))
        {
            return null;
        }

        var map = EntityFor(join.RightTable);
        var entity = map?.Entity.Name ?? EntityTableNaming.EntityNameFor(join.RightTable);
        return string.IsNullOrEmpty(map?.Entity.Namespace)
            && currentAliases.Values.Any(other => other.Entity.Properties.Any(property => property.Name == entity))
            ? entity
            : null;
    }

    /// <summary>The aliases the columns of a join condition name, the columns inside its expressions included.</summary>
    private static IEnumerable<string> AliasesNamedIn(ConditionNode? node) => node switch
    {
        ComparisonCondition comparison => AliasesNamedIn(comparison.Left).Concat(comparison.Right is null ? [] : AliasesNamedIn(comparison.Right)),
        LogicalCondition logical => logical.Operands.SelectMany(AliasesNamedIn),
        NotCondition negation => AliasesNamedIn(negation.Operand),
        _ => [],
    };

    private static IEnumerable<string> AliasesNamedIn(QueryOperand operand)
        => operand.IsExpression
            ? OperandStructure.Inside(operand.Expression!).SelectMany(AliasesNamedIn)
            : operand.IsColumn && operand.Table is { } table ? [table] : [];

    protected override void BuildFilter(QueryClauses clauses, QueryArtifact artifact)
    {
        // The conditions of the joins written as range variables come first, each one
        // parenthesized where it has several conjuncts; a filter whose top is a disjunction
        // is parenthesized beside them, so that the conjunction keeps its meaning.
        var conjuncts = new List<string>();
        if (joinsAsRangeVariables)
        {
            // A cross join among them has no condition to write (decision 196).
            conjuncts.AddRange(clauses.Joins.Select(visitor.RangeVariableCondition).OfType<string>());
        }

        if (clauses.Filter is not null)
        {
            var filter = clauses.Filter.Accept(visitor);
            conjuncts.Add(conjuncts.Count > 0 && clauses.Filter is LogicalCondition { Operator: LogicalOperator.Or } ? $"({filter})" : filter);
        }

        if (conjuncts.Count > 0)
        {
            artifact.Filter.Append("where ").Append(string.Join(" and ", conjuncts));
        }
    }

    protected override void BuildGrouping(QueryClauses clauses, QueryArtifact artifact)
    {
        if (clauses.GroupBys.Count == 0)
        {
            return;
        }

        // An implementation that binds every literal as a parameter (EclipseLink 5.0.0,
        // measured) writes a key with a literal in it as another expression than the same
        // value in the select list, and SQL Server refuses the query. Binding is a setting of
        // the query, not of the language: where the implementation has a call that switches
        // it off, the final step appends it to this query and the key stays JPQL; where it has
        // none, the native SQL writes both the same way (decision 113).
        if (Profile.BindsLiterals && clauses.GroupBys.FirstOrDefault(g => g.Key.IsExpression && ContainsConstant(g.Key)) is { } bound)
        {
            if (Profile.InlineLiteralsCall is null)
            {
                ReportUnspoken(
                    $"{Profile.Implementation} binds the literal of the grouping key '{bound.Key}' as a parameter, so its GROUP BY would differ from the same value in the select list",
                    QueryFeature.ComputedGrouping);
                return;
            }

            writesLiteralsInline = true;
        }

        artifact.Grouping.Append("group by ").Append(string.Join(", ", clauses.GroupBys.Select(g => g.Accept(visitor))));
    }

    /// <summary>
    /// Whether the query being built needs <see cref="JpaImplementationProfile.InlineLiteralsCall"/>
    /// on its query object: set by <see cref="BuildGrouping"/> for a grouping key with a
    /// literal in it, at the top of the query or inside a subquery alike, because the call
    /// belongs to the one query object both are written into; consumed by the final step.
    /// </summary>
    private bool writesLiteralsInline;

    /// <summary>
    /// Whether the query being built writes a value list with a temporal constant in it, at
    /// the top of the query or inside a subquery alike: set by the visitor, consumed with
    /// <see cref="writesLiteralsInline"/> by the final step (decision 235).
    /// </summary>
    private bool writesTemporalValueList;

    /// <summary>Whether a constant stands anywhere in the operand short of a subquery, the conditions of a CASE included.</summary>
    private static bool ContainsConstant(QueryOperand operand)
        => operand.IsConstant || (operand.IsExpression && OperandStructure.Inside(operand.Expression!).Any(ContainsConstant));

    protected override void BuildPostFilter(QueryClauses clauses, QueryArtifact artifact)
    {
        if (clauses.PostFilter is null)
        {
            return;
        }

        // An implementation that rebuilds the having clause on the root of the block when the
        // first path it meets is over another variable (EclipseLink 5.0.0, measured) reads every
        // path of the clause as the root's attribute of that name: refused where the root has
        // none, other rows without an error where it has one. Where the first operand that
        // carries a variable is a path over the root, a CASE or a subquery, every path stands as
        // written and the query stays JPQL; otherwise the native SQL keeps the paths (decision 113).
        if (Profile.RebuildsHavingOnTheRoot
            && FirstVariableIn(clauses.PostFilter) is { Alias: { } alias }
            && !IsRootOf(clauses.From, alias))
        {
            ReportUnspoken(
                $"{Profile.Implementation} rebuilds the having clause on the root of the block when its first path is over another variable, so the paths over '{alias}' would name the root's columns",
                QueryFeature.PostAggregationFiltering);
            return;
        }

        artifact.PostFilter.Append("having ").Append(clauses.PostFilter.Accept(visitor));
    }

    /// <summary>
    /// The first operand of a condition that carries a variable, in the order the visitor
    /// writes the condition - the left side of a comparison before the right, the operands of a
    /// conjunction in turn, the arguments of an operation or a call in turn, constants and
    /// parameters carrying none -: the alias of a path, bare or under an aggregate, or a variable
    /// without an alias for a CASE and a subquery, which <see cref="JpaImplementationProfile.RebuildsHavingOnTheRoot"/>
    /// takes as they stand. Null where no operand carries one.
    /// </summary>
    private static FirstVariable? FirstVariableIn(ConditionNode node) => node switch
    {
        ComparisonCondition comparison => FirstVariableIn(comparison.Left) ?? (comparison.Right is null ? null : FirstVariableIn(comparison.Right)),
        LogicalCondition logical => logical.Operands.Select(FirstVariableIn).FirstOrDefault(found => found is not null),
        NotCondition negation => FirstVariableIn(negation.Operand),
        _ => null,
    };

    private static FirstVariable? FirstVariableIn(QueryOperand operand)
    {
        if (operand.IsSubQuery || operand.Expression is { IsCase: true })
        {
            return new FirstVariable(null);
        }

        if (operand.IsColumn)
        {
            return new FirstVariable(operand.Table ?? string.Empty);
        }

        return operand.IsExpression
            ? operand.Expression!.Leaves().Select(FirstVariableIn).FirstOrDefault(found => found is not null)
            : null;
    }

    /// <summary>Whether a path's alias names the root of the block: its alias, its table where it has none, or no alias at all.</summary>
    private static bool IsRootOf(FromInstruction from, string alias)
        => alias.Length == 0 || string.Equals(alias, from.Alias ?? from.Table, StringComparison.OrdinalIgnoreCase);

    /// <summary>The first variable of a having clause; <see cref="Alias"/> null for a CASE or a subquery.</summary>
    private readonly record struct FirstVariable(string? Alias);

    protected override void BuildOrdering(QueryClauses clauses, QueryArtifact artifact)
    {
        if (clauses.OrderBys.Count > 0)
        {
            artifact.Ordering.Append("order by ").Append(string.Join(", ", clauses.OrderBys.Select(o => o.Accept(visitor))));
        }
    }

    /// <summary>
    /// The select clause, always written: the standard form names the identification
    /// variable for a whole-entity projection (rule Q3 in JPQL's spelling), and DISTINCT
    /// sits inside it (decision 073).
    /// </summary>
    protected override void BuildProjection(QueryClauses clauses, QueryArtifact artifact)
    {
        var distinct = clauses.Distinct ? "select distinct " : "select ";

        // The whole row of an intermediate result is its columns: HQL refuses `select d` over
        // a derived root, which has no identity to select by (decision 112, verified).
        if (clauses.ProjectsWholeEntity && IsDefinition(clauses.MaterializedTable!))
        {
            var row = JpqlNames.Alias(clauses.MaterializedAlias!);
            artifact.Projection.Append(distinct).Append(string.Join(", ", ColumnsOf(clauses.MaterializedTable!).Select(column => $"{row}.{JpqlNames.Alias(column)}")));
            return;
        }

        // The identification variable of the row the query materializes: the source's, or the
        // one a whole-row projection names out of a join.
        if (clauses.ProjectsWholeEntity)
        {
            var alias = JpqlNames.Alias(clauses.MaterializesTheSource
                ? clauses.From.Alias ?? artifact.ResultEntity!.ToLowerInvariant()
                : clauses.MaterializedAlias!);
            artifact.Projection.Append(distinct).Append(alias);
            return;
        }

        artifact.Projection.Append(distinct).Append(string.Join(", ", clauses.Projections.Select(p => p.Accept(visitor))));
    }

    /// <summary>
    /// JPQL has no limit or offset in the text: the slice is setFirstResult and
    /// setMaxResults on the query object (decision 060), so the slot holds API calls the
    /// final step places after createQuery, and the bare artifact does not carry it -
    /// a property of the format, not a finding about the input.
    /// </summary>
    protected override void BuildPagination(QueryClauses clauses, QueryArtifact artifact)
    {
        if (clauses.Offset is null && clauses.Limit is null)
        {
            return;
        }

        // Only a stated number can be out of range; a bound count is typed Int by the
        // template (decision 085). T-SQL counts in bigint, so the native SQL carries it
        // (decision 113).
        if (clauses.Offset?.Value > int.MaxValue || clauses.Limit?.Value > int.MaxValue)
        {
            ReportUnspoken(
                "The pagination value exceeds Integer, which setFirstResult and setMaxResults cannot carry",
                QueryFeature.Pagination);
            return;
        }

        // A bound count is not a parameter of the query here but an argument of the call, so
        // it is passed on where a number would stand and nothing binds it by name.
        if (clauses.Offset is { } offset)
        {
            artifact.Pagination.Append($"\n        .setFirstResult({Spelled(offset)})");
        }

        if (clauses.Limit is { } limit)
        {
            artifact.Pagination.Append($"\n        .setMaxResults({Spelled(limit)})");
        }
    }

    /// <summary>
    /// A subquery operand as a bare JPQL select (decision 061). JPQL admits subqueries in
    /// the where and having clauses and takes neither an ordering nor a slice inside one:
    /// the ordering is dropped with a record, the slice sends the query to native SQL, as
    /// for HQL (decision 113).
    /// </summary>
    private string? RenderSubQuery(SubQueryInstruction subQuery, ComparisonOperator op)
    {
        var clauses = NormalizeSubQueryOperand(subQuery, op, out var setOperation);

        // A set operation as the body (decision 120), rendered as a set operation is at the
        // top of a query and folded onto one line, inside the enclosing aliases the way one
        // SELECT is.
        if (setOperation is not null)
        {
            // An implementation whose parser takes a set operation at the top of a query and
            // refuses the same one inside a subquery (EclipseLink 5.0.0, measured by the Java
            // suite) gets the query in native SQL (decision 113).
            if (Profile.RefusesSetOperationsInSubqueries)
            {
                ReportUnspoken(
                    $"{Profile.Implementation} refuses a set operation inside a subquery with a syntax error",
                    QueryFeature.SetOperation);
                return null;
            }

            var enclosingVisitorOfSet = visitor;
            var enclosingOfSet = enclosingAliases;
            var currentOfSet = currentAliases;
            var enclosingRangeVariablesOfSet = joinsAsRangeVariables;

            enclosingAliases = currentAliases;
            joinsAsRangeVariables = false;
            var composed = RenderSetOperation(setOperation);

            visitor = enclosingVisitorOfSet;
            enclosingAliases = enclosingOfSet;
            currentAliases = currentOfSet;
            joinsAsRangeVariables = enclosingRangeVariablesOfSet;
            return composed?.Replace("\n", " ");
        }

        if (clauses is null)
        {
            return null;
        }

        if (clauses.Offset is not null || clauses.Limit is not null)
        {
            ReportUnspoken(
                "A pagination inside a subquery cannot be carried in JPQL text - setFirstResult and setMaxResults live on the query object",
                QueryFeature.Pagination);
            return null;
        }

        // An implementation that leaves an entity join of a subquery out of its SQL (EclipseLink
        // 5.0.0, measured) would answer other rows without an error: the joined entity and its
        // condition disappear and its column is read from the subquery's own entity. An inner
        // join has JPQL's original spelling as well - a further range variable of the from
        // clause with the condition in where -, which the implementation writes as a cross join
        // with the condition in WHERE, the same rows; an outer join has no such spelling, so the
        // native SQL writes it (decision 113).
        var rangeVariables = Profile.DropsJoinsInSubqueries && clauses.Joins.Count > 0;
        if (rangeVariables && clauses.Joins.FirstOrDefault(join => join.Kind is not (JoinKind.Inner or JoinKind.Cross)) is { } outer)
        {
            ReportUnspoken(
                $"{Profile.Implementation} leaves the outer join onto '{outer.RightTable}' inside a subquery out of the SQL it writes, and only an inner join can stand as a range variable instead, so the subquery would answer other rows",
                QueryFeature.Subquery);
            return null;
        }

        if (clauses.OrderBys.Count > 0)
        {
            Report(
                ConversionRecordKind.Loss,
                "JPQL does not allow an ordering inside a subquery; it was dropped, which does not change which rows the outer query returns.",
                QueryFeature.Ordering);
        }

        var enclosingVisitor = visitor;
        var enclosing = enclosingAliases;
        var current = currentAliases;
        var enclosingRangeVariables = joinsAsRangeVariables;

        enclosingAliases = currentAliases;
        joinsAsRangeVariables = rangeVariables;
        var artifact = Compose(clauses);

        joinsAsRangeVariables = enclosingRangeVariables;
        visitor = enclosingVisitor;
        enclosingAliases = enclosing;
        currentAliases = current;

        return OneLine(artifact, withOrdering: false);
    }

    /// <summary>
    /// Set operations, standard since JPQL 3.2: each operand rendered through the eight
    /// steps and joined by the operator; a chain is written bare from the left and only a
    /// nested right operand is parenthesized, so that its grouping survives
    /// (<see cref="RenderSetOperand"/>). An ordering or a slice over the composed result has
    /// no place in the text - the ordering is dropped with a record, a slice refuses
    /// (decision 060).
    /// </summary>
    protected override List<ConversionSource> BuildSetOperation(SetOperationInstruction instruction)
    {
        var text = RenderSetOperation(instruction);
        return text is null || WithClause() is not { } with ? [] : FinalizeText(with + text, null, string.Empty);
    }

    /// <summary>
    /// The parameters a slice inside an intermediate result names in the text (decision
    /// 112): the slice of the query lives on the query object, but a definition's slice is
    /// part of its body, so its parameter is bound by name like any other.
    /// </summary>
    private readonly HashSet<string> boundInText = new(StringComparer.Ordinal);

    /// <summary>
    /// The definitions of the query as HQL's with clause before the statement (decision
    /// 112): each body composed through the eight steps on one line, its slice written into
    /// the text - offset and fetch first, which HQL takes inside a common table expression
    /// where JPQL takes no slice at all. Empty for a query that defines nothing, null when a
    /// body could not be rendered and the reason is on the channel. Only Hibernate reaches
    /// here: EclipseLink's descriptor sends a query with an intermediate result to native SQL
    /// before any step (decision 113).
    /// </summary>
    private string? WithClause()
    {
        boundInText.Clear();

        if (Definitions.Count == 0)
        {
            return string.Empty;
        }

        var rendered = new List<string>(Definitions.Count);
        foreach (var definition in Definitions)
        {
            var clauses = NormalizeDefinition(definition, out var setOperation);
            var body = setOperation is not null
                ? RenderSetOperation(setOperation, spread: true)
                : clauses is not null ? OneLine(Compose(clauses), withOrdering: true) + SliceText(clauses) : null;

            if (body is null)
            {
                return null;
            }

            // A body that is a set operation - a recursive one is (decision 113) - spans lines,
            // and every one of them is indented, not only the first.
            var indented = string.Join("\n", body.Split('\n').Select(line => "    " + line));
            rendered.Add($"{definition.Name} as (\n{indented}\n)");
        }

        return $"with {string.Join(",\n", rendered)}\n";
    }

    /// <summary>The slice of a definition's body as HQL text: a number, or the parameter by the name the method binds it under.</summary>
    private string SliceText(QueryClauses clauses)
    {
        string Count(RowCount count)
        {
            if (count.Parameter is not { } parameter)
            {
                return count.Value!.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
            }

            boundInText.Add(QueryParameterNaming.IdentifierFor(parameter));
            return parameter.IsPositional ? $"?{parameter.Position}" : $":{parameter.Name}";
        }

        var text = string.Empty;
        if (clauses.Offset is { } offset)
        {
            text += $" offset {Count(offset)} rows";
        }

        if (clauses.Limit is { } limit)
        {
            text += $" fetch first {Count(limit)} rows only";
        }

        return text;
    }

    /// <param name="spread">
    /// Whether each operand is written a clause to a line, as the body of a definition is - a
    /// recursive one is a set operation (decision 113) -, so that its filter stands on a line
    /// of its own as in every other query; elsewhere each operand is one line.
    /// </param>
    private string? RenderSetOperation(SetOperationInstruction instruction, bool spread = false)
    {
        var left = RenderSetOperand(instruction.Left, spread, rightSide: false);
        var right = RenderSetOperand(instruction.Right, spread, rightSide: true);
        if (left is null || right is null)
        {
            return null;
        }

        var keyword = instruction.OperationType switch
        {
            SetOperationType.Union => "union",
            SetOperationType.UnionAll => "union all",
            SetOperationType.Intersect => "intersect",
            SetOperationType.Except => "except",
            SetOperationType.ExceptAll => "except all",
            _ => null,
        };

        if (keyword is null)
        {
            ReportUnspoken($"The set operation {instruction.OperationType} has no JPQL form", QueryFeature.SetOperation);
            return null;
        }

        return $"{left}\n{keyword}\n{right}";
    }

    /// <summary>
    /// One operand of a set operation: a SELECT through the eight steps, or a nested set
    /// operation. A chain is left-associated in the representation - every reader folds
    /// A op B op C into (A op B) op C, the SQL reader after SQL Server's precedence - and
    /// both implementations read a bare chain the same way whatever its operators
    /// (measured 2026-11-01 by the Java suite's SetOperationChainClaimsTest of each:
    /// "a union b intersect c" is (a union b) intersect c under Hibernate 7.4.5 and under
    /// EclipseLink 5.0.0 alike), so a nested left operand is written bare and its grouping
    /// survives without parentheses. A nested right operand - A UNION (B INTERSECT C) - has
    /// to say its grouping out loud: Hibernate takes the parentheses, EclipseLink's parser
    /// takes none anywhere in a chain (the same measurement; a leading one it refuses as
    /// "The query does not start with a valid identifier"), so under that profile the
    /// operation goes out in native SQL (decision 113).
    /// </summary>
    /// <param name="rightSide">Whether the operand is the right one of its operation.</param>
    private string? RenderSetOperand(SubQueryInstruction operand, bool spread, bool rightSide)
    {
        var body = Unwrap(operand.Instructions);

        if (body.Count == 1 && body[0] is SetOperationInstruction nested)
        {
            if (!rightSide)
            {
                return RenderSetOperation(nested, spread);
            }

            if (Profile.RefusesParenthesizedSetOperands)
            {
                ReportUnspoken(
                    $"{Profile.Implementation} takes no parenthesized operand of a set operation, and a nested right operand has no other spelling of its grouping",
                    QueryFeature.SetOperation);
                return null;
            }

            var text = RenderSetOperation(nested, spread);
            return text is null ? null : $"({text})";
        }

        var clauses = Normalize(body);
        if (clauses is null)
        {
            return null;
        }

        // An implementation that leaves the entity joins of a member out of its SQL
        // (EclipseLink 5.0.0, measured over the FIBEN catalog) would answer other rows without
        // an error; the set operation goes out in native SQL (decision 113).
        if (Profile.DropsJoinsInSetOperations && clauses.Joins.Count > 0)
        {
            ReportUnspoken(
                $"{Profile.Implementation} leaves the joins of a member of a set operation out of the SQL it writes, so the member onto '{clauses.Joins[0].RightTable}' would answer other rows",
                QueryFeature.SetOperation);
            return null;
        }

        if (clauses.Offset is not null || clauses.Limit is not null)
        {
            ReportUnspoken(
                "A pagination inside a set operation operand cannot be carried in JPQL text",
                QueryFeature.Pagination);
            return null;
        }

        var artifact = Compose(WithoutUnslicedOrdering(clauses));
        return spread ? Lines(artifact) : OneLine(artifact, withOrdering: true);
    }

    /// <summary>The clauses of a composed query a line each, in the order the final step writes them.</summary>
    private static string Lines(QueryArtifact artifact)
    {
        var parts = new[]
        {
            artifact.Projection, artifact.Source, artifact.Joins, artifact.Filter,
            artifact.Grouping, artifact.PostFilter, artifact.Ordering,
        };

        return string.Join("\n", parts.Where(p => p.Length > 0).Select(p => p.ToString()));
    }

    private static string OneLine(QueryArtifact artifact, bool withOrdering)
    {
        var parts = new List<System.Text.StringBuilder>
        {
            artifact.Projection, artifact.Source, artifact.Joins, artifact.Filter, artifact.Grouping, artifact.PostFilter,
        };

        if (withOrdering)
        {
            parts.Add(artifact.Ordering);
        }

        return string.Join(" ", parts
            .Where(p => p.Length > 0)
            .Select(p => string.Join(" ", p.ToString()
                .Split('\n', StringSplitOptions.RemoveEmptyEntries)
                .Select(line => line.Trim()))));
    }

    protected override List<ConversionSource> FinalizeQuery(QueryClauses clauses, QueryArtifact artifact)
    {
        // An implementation that hands each entity of a result of one entity over once
        // (Hibernate 7.4.5, measured) would return fewer rows than the query asks for where a
        // row source repeats the entity's row; a native query handed the entity class holds
        // the entity once for each row, so the query goes out in native SQL (decision 229).
        if (Profile.HandsAnEntityOverOncePerResult && RepeatedEntityResult(clauses) is { } repeated)
        {
            ReportUnspoken(
                $"{Profile.Implementation} hands each entity of a result of one entity over once, and the query selects the entity '{repeated.Entity}' alone over {repeated.By}, which may repeat its row, so its JPQL would return fewer rows",
                QueryFeature.Projection);
            return [];
        }

        var jpql = Lines(artifact);
        return WithClause() is { } with
            ? FinalizeText(with + jpql, clauses.ProjectsWholeEntity ? artifact.ResultEntity : null, artifact.Pagination.ToString())
            : [];
    }

    /// <summary>
    /// The entity a query selects alone and the first row source that may repeat its row
    /// (decision 229), or null where the result is no single whole entity, says DISTINCT or
    /// groups, or where no row source can repeat it. The shape is the one the parser reads a
    /// source of such an implementation by (decision 227): every join repeats but an inner or
    /// a left one onto the whole key of the joined entity, and an entity selected from the
    /// joined side is repeated by the root already. Asked of the top of a query only: a
    /// subquery and a member of a set operation hand their rows over as SQL returns them,
    /// and the whole row of an intermediate result is written as its columns.
    /// </summary>
    private (string Entity, string By)? RepeatedEntityResult(QueryClauses clauses)
    {
        if (!clauses.ProjectsWholeEntity || clauses.Distinct || clauses.GroupBys.Count > 0
            || IsDefinition(clauses.MaterializedTable ?? clauses.From.Table))
        {
            return null;
        }

        var selected = clauses.MaterializedAlias ?? clauses.SourceAlias;
        if (!clauses.MaterializesTheSource)
        {
            return (selected, $"the rows of '{clauses.From.Table}', which it is joined onto");
        }

        var repeating = clauses.Joins.FirstOrDefault(join =>
            join.Kind is not (JoinKind.Inner or JoinKind.Left)
            || IsDefinition(join.RightTable)
            || !EntityJoinKey.IsJoinedOnto(join.OnCondition, join.RightTableAlias ?? join.RightTable, EntityFor(join.RightTable)));

        return repeating is null ? null : (selected, $"a join onto '{repeating.RightTable}'");
    }

    /// <summary>
    /// The type a parameter is converted into in JPQL (decisions 236 and 237): datetime against
    /// a datetime column where the implementation names it, the type of its ISO text where the
    /// implementation binds the scalar inexactly, nothing otherwise. The parameter comes as the
    /// query names it; its scalar is the resolved one of that name.
    /// </summary>
    private string? ConversionOf(QueryParameter named)
    {
        var identifier = QueryParameterNaming.IdentifierFor(named);
        if (Parameters.FirstOrDefault(p => QueryParameterNaming.IdentifierFor(p) == identifier) is not { } parameter)
        {
            return null;
        }

        if (ComparisonWithDatetime(parameter) == DatetimeComparison.Datetime && Profile.DatetimeCast is { } datetime)
        {
            return datetime;
        }

        return JpaTemporalParameters.BoundAsText(Profile, parameter) ? Profile.TemporalCasts?.For(parameter.Type) : null;
    }

    /// <summary>
    /// The two artifacts: a method returning the typed query for a whole-entity result and
    /// the untyped Query otherwise, and the bare JPQL in a text block. The call that has the
    /// implementation write its literals inline and the one that limits the recursion
    /// (decision 139) sit on the query object between the bindings and the slice, where the
    /// query asked for them; like the slice they are properties of the method, so the bare
    /// JPQL does not carry them.
    /// </summary>
    private List<ConversionSource> FinalizeText(string jpql, string? resultEntity, string pagination)
    {
        var inline = writesLiteralsInline;
        var temporalValueList = writesTemporalValueList;
        writesLiteralsInline = false;
        writesTemporalValueList = false;

        // An implementation that converts the members of a value list by the attribute's type
        // once it writes its literals inline (EclipseLink 5.0.0, measured) writes a temporal
        // constant there as the JDBC escape again, inside the conversion as well, and SQL
        // Server rounds it as a datetime; the native SQL keeps the value (decisions 113, 235).
        if (inline && temporalValueList && Profile.InlineLiteralsConvertValueLists)
        {
            ReportUnspoken(
                $"{Profile.Implementation} writes the literals of this query inline for its grouping key and then converts a temporal constant of a value list by the attribute's type into a datetime",
                QueryFeature.Expression);
            return [];
        }

        // An implementation that writes the value of a parameter into the text once it writes its
        // literals inline (EclipseLink 5.0.0, measured) writes a temporal one as the JDBC escape,
        // which SQL Server reads as a datetime, and a string as a literal without N, which loses
        // a character outside the code page of the column; the native SQL binds both (decision 113).
        if (inline && Profile.InlineLiteralsWriteParametersInexactly is { } inexact
            && Parameters.FirstOrDefault(p => p.Type is { } scalar && inexact.Contains(scalar)) is { } written)
        {
            var name = QueryParameterNaming.IdentifierFor(written);
            var how = JpaTemporalCasts.IsTemporal(written.Type)
                ? $"the temporal parameter '{name}' into the text as a JDBC escape, which SQL Server reads as a datetime"
                : $"the string parameter '{name}' into the text as a literal without N, which loses a character outside the code page of the column's collation";
            ReportUnspoken(
                $"{Profile.Implementation} writes the literals of this query inline for its grouping key and then writes {how}",
                QueryFeature.QueryParameter);
            return [];
        }

        // An implementation that binds a string constant but writes it inline without N once it
        // writes its literals inline (EclipseLink 5.0.0, measured) loses a character outside
        // ASCII to the code page of the database; the native SQL writes N'…' (decision 239).
        if (inline && Profile.InlineLiteralsWithoutN && HoldsNationalText)
        {
            ReportUnspoken(
                $"{Profile.Implementation} writes the literals of this query inline for its grouping key and then writes a text outside ASCII as a literal without N, which the server reads in the code page of the database",
                QueryFeature.Expression);
            return [];
        }

        // A moment compared with a datetime column needs a conversion into datetime, which JPQL of
        // an implementation without one cannot write; its native SQL can (decision 237).
        if (Profile.DatetimeCast is null && Parameters.Any(p => !p.IsCollection && ComparisonWithDatetime(p) == DatetimeComparison.Datetime))
        {
            ReportUnspoken(
                $"JPQL in {Profile.Implementation} has no conversion of a parameter into datetime, which a moment compared with a datetime column needs, because the driver binds it as a datetime2",
                QueryFeature.QueryParameter);
            return [];
        }

        // A parameter no spelling of JPQL or of the native SQL reaches (decisions 236 and 237).
        if (JpaTemporalParameters.Refused(Profile, Parameters, ComparisonWithDatetime) is { } refused)
        {
            Report(ConversionRecordKind.Failure, refused, QueryFeature.QueryParameter);
            return [];
        }

        // A coalesce over times of day the implementation returns at milliseconds (decision 236).
        if (Profile.CoalesceReadsTimeOfDayAtMilliseconds
            && JpaTemporalParameters.ProjectedAtMilliseconds(ResultColumns(), JpaTemporalParameters.HoldsCoalesce, $"A coalesce in the select list of {Profile.Implementation}") is { } lost)
        {
            Report(ConversionRecordKind.Loss, lost, QueryFeature.Projection);
        }

        var hints = inline ? $"\n        {Profile.InlineLiteralsCall}" : string.Empty;

        if (RecursionLimit is { } limit && Profile.RecursionLimitCall is { } limitCall)
        {
            hints += "\n        " + string.Format(System.Globalization.CultureInfo.InvariantCulture, limitCall, limit);
        }

        var indented = JpaQueryMethod.TextBlock(jpql);
        var typed = resultEntity is not null;
        var returnType = typed ? $"TypedQuery<{resultEntity}>" : "Query";
        var resultClass = typed ? $", {resultEntity}.class" : string.Empty;

        // setParameter takes the name or the order, whichever the query wrote, and takes a
        // collection for a collection parameter without a call of its own (decision 083).
        // Only the parameters the JPQL names are bound: the slice lives on the query object,
        // so a row count is an argument of setMaxResults and binding it by name again would
        // name a parameter the query does not have, which JPA rejects (decision 085). A temporal
        // value the implementation binds inexactly goes as its ISO text, which the JPQL converts
        // (decisions 236 and 237).
        var bound = BoundParameters.ToList();
        var binding = string.Concat(Parameters.Where(p => bound.Contains(p) || boundInText.Contains(QueryParameterNaming.IdentifierFor(p))).Select(p =>
        {
            var name = QueryParameterNaming.IdentifierFor(p);
            var key = p.IsPositional ? p.Position!.Value.ToString() : $"\"{p.Name}\"";
            return $"\n        .setParameter({key}, {JpaTemporalParameters.BoundValue(Profile, p, name)})";
        }));

        var method =
            $$""""
            public static {{returnType}} {{MethodName}}(EntityManager em{{JpaQueryMethod.Parameters(Parameters, Profile.GuidAsText)}}) {
                return em.createQuery("""
            {{indented}}
                    """{{resultClass}}){{binding}}{{hints}}{{pagination}};
            }
            """";

        return
        [
            new() { Content = method, ContentType = ConversionContentType.JavaQuery },
            new() { Content = jpql, ContentType = ConversionContentType.JpqlQuery },
        ];
    }
}

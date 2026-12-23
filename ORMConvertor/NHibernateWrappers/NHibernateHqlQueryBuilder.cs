using AbstractWrappers;
using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using Common.Naming;
using Model;
using Model.AbstractRepresentation;
using Model.QueryInstructions;
using Model.QueryInstructions.Conditions;

namespace NHibernateWrappers;

/// <summary>
/// Emits HQL, NHibernate's own query language (decision 022) and the binding form of its
/// query: the one the levels of verification judge and the Advisor measures. HQL rather than
/// LINQ as the binding form, because HQL covers the whole of the representation and keeps the
/// translation matrix its only non-LINQ .NET target; the LINQ form the framework has too is
/// written beside it, by <see cref="NHibernateLinqQueryBuilder"/> over the shared LINQ
/// writer, as the second form of decision 118.
///
/// Two artifacts leave here: the runnable C# method and the bare HQL, so that verification
/// and any other consumer can take the query itself without digging it out of the code
/// (decision 025); the template appends the LINQ form as a third where the provider speaks
/// the query.
/// </summary>
public class NHibernateHqlQueryBuilder : AbstractQueryBuilder
{
    protected override string FormName => "HQL";

    /// <summary>The same query as LINQ over <c>session.Query&lt;T&gt;()</c>, beside the HQL (decision 118).</summary>
    protected override AbstractQueryBuilder? SecondFormBuilder() => new NHibernateLinqQueryBuilder();

    private NHibernateHqlQueryVisitor visitor = null!;

    /// <summary>
    /// Alias dictionary of the scope currently being composed, kept so that a nested
    /// subquery can merge it under its own aliases: HQL writes a correlated reference to
    /// the outer query's alias verbatim, so the inner visitor has to know the outer
    /// entities too, with its own aliases shadowing (decision 061).
    /// </summary>
    private Dictionary<string, EntityMap> currentAliases = new(StringComparer.OrdinalIgnoreCase);

    private Dictionary<string, EntityMap>? enclosingAliases;

    public override TargetFrameworkDescriptor Descriptor => NHibernateDescriptor.Instance;

    protected override IReadOnlyList<string> FileUsings => ["NHibernate", "NHibernate.Linq"];

    /// <summary>What HQL does not speak goes out as native SQL through CreateSQLQuery (decision 113).</summary>
    protected override AbstractQueryBuilder NativeSqlBuilder() => new NHibernateNativeSqlQueryBuilder();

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
        visitor = new NHibernateHqlQueryVisitor(
            aliased,
            (kind, reason, feature) => Report(kind, reason, feature),
            RenderSubQuery,
            Expressions);

        var map = EntityFor(clauses.From.Table);
        var entity = map?.Entity.Name ?? SingularOf(clauses.From.Table);
        var alias = HqlNames.Alias(clauses.From.Alias ?? entity.ToLowerInvariant());

        // The entity the query materializes: the source's, or the one behind the declared
        // alias a whole-row projection names out of a join (select r from R r join C c …).
        artifact.ResultEntity = clauses.MaterializesTheSource || clauses.MaterializedTable is not { } materialized
            ? entity
            : EntityFor(materialized)?.Entity.Name ?? SingularOf(materialized);

        // A few keywords the parser refuses as an entity name even here; qualified with its
        // namespace the name is read (HqlNames), without one only native SQL names it.
        var written = HqlNames.Entity(entity, map?.Entity.Namespace, joined: false);
        if (written is null)
        {
            ReportUnspoken(
                $"HQL in NHibernate 5.7.0 reads the entity '{entity}', which is spelled like a keyword of its grammar, at the head of a from clause only qualified with its namespace, and the entity has none",
                QueryFeature.Projection);
        }

        // HQL names the entity, not the table: the source's own qualified table name never
        // appears in the output, which is the clearest single sign that this is not SQL.
        artifact.Source.Append($"from {written ?? entity} {alias}");

        if (map is null && !IsPairedByConvention(clauses.From.Table))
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
        foreach (var join in clauses.Joins)
        {
            if (artifact.Joins.Length > 0)
            {
                artifact.Joins.AppendLine();
            }

            artifact.Joins.Append("    ").Append(join.Accept(visitor));
        }
    }

    protected override void BuildFilter(QueryClauses clauses, QueryArtifact artifact)
    {
        if (clauses.Filter is null)
        {
            return;
        }

        artifact.Filter.Append("where ").Append(clauses.Filter.Accept(visitor));
    }

    protected override void BuildGrouping(QueryClauses clauses, QueryArtifact artifact)
    {
        if (clauses.GroupBys.Count == 0)
        {
            return;
        }

        artifact.Grouping
            .Append("group by ")
            .Append(string.Join(", ", clauses.GroupBys.Select(g => g.Accept(visitor))));
    }

    protected override void BuildPostFilter(QueryClauses clauses, QueryArtifact artifact)
    {
        if (clauses.PostFilter is null)
        {
            return;
        }

        artifact.PostFilter.Append("having ").Append(clauses.PostFilter.Accept(visitor));
    }

    protected override void BuildOrdering(QueryClauses clauses, QueryArtifact artifact)
    {
        if (clauses.OrderBys.Count == 0)
        {
            return;
        }

        artifact.Ordering
            .Append("order by ")
            .Append(string.Join(", ", clauses.OrderBys.Select(o => o.Accept(visitor))));
    }

    protected override void BuildProjection(QueryClauses clauses, QueryArtifact artifact)
    {
        // Rule Q3: without a projection HQL materializes the whole entity, and the way to
        // say that is to leave the select clause out entirely. DISTINCT needs the clause,
        // though (decision 073), so a distinct whole-entity projection names the source
        // alias - the one case in which a select clause is written without a projection.
        // The whole row of one range variable of a join names the clause as well, the source's
        // own included: without it HQL returns the pair of rows the join composes.
        if (clauses.ProjectsWholeEntity)
        {
            if (clauses.Distinct || !clauses.MaterializesTheSource || (clauses.ProjectsOneWholeRow && clauses.Joins.Count > 0))
            {
                var alias = HqlNames.Alias(clauses.MaterializesTheSource
                    ? clauses.From.Alias ?? artifact.ResultEntity!.ToLowerInvariant()
                    : clauses.MaterializedAlias!);
                artifact.Projection.Append(clauses.Distinct ? $"select distinct {alias}" : $"select {alias}");
            }

            return;
        }

        artifact.Projection
            .Append(clauses.Distinct ? "select distinct " : "select ")
            .Append(string.Join(", ", clauses.Projections.Select(p => p.Accept(visitor))));
    }

    /// <summary>
    /// The slice is not in the HQL, so neither is a bound row count (decision 085).
    /// </summary>
    protected override bool WritesRowCountsIntoQueryText => false;

    /// <summary>HQL names a column as a path over the row it belongs to, so a column whose row nobody knows and an alias that is no identifier have no spelling here.</summary>
    protected override bool WritesColumnsAsMembers => true;

    /// <summary>
    /// HQL in NHibernate 5.7.0 has no limit or offset of its own: pagination belongs to the
    /// IQuery the generated method returns, so this slot holds API calls rather than query
    /// text and the final step places it after CreateQuery (decision 060). That the bare
    /// HQL artifact does not carry it is a property of the format, not a finding about the
    /// input, so no record is issued - the same reasoning decision 028 applied to the
    /// missing assembly attribute.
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
                "The pagination value exceeds Int32, which SetFirstResult and SetMaxResults cannot carry",
                QueryFeature.Pagination);
            return;
        }

        // A bound count is not a parameter of the query here but an argument of the call, so
        // it is passed on where a number would stand and nothing binds it by name.
        if (clauses.Offset is { } offset)
        {
            artifact.Pagination.Append($"\n        .SetFirstResult({Spelled(offset)})");
        }

        if (clauses.Limit is { } limit)
        {
            artifact.Pagination.Append($"\n        .SetMaxResults({Spelled(limit)})");
        }
    }

    /// <summary>
    /// Renders a subquery operand as a bare HQL select (decision 061). HQL admits subqueries
    /// only in the select and where clauses, and inside one it takes neither an ordering nor
    /// a pagination: the ordering is dropped with a record - reordering the rows of an IN,
    /// EXISTS or scalar operand does not change which rows the outer query returns - while a
    /// pagination lives only on the IQuery API, which cannot reach inside the HQL text, so
    /// the query goes out in native SQL, which writes the slice inside the subquery
    /// (decisions 060 and 113).
    /// </summary>
    private string? RenderSubQuery(SubQueryInstruction subQuery, ComparisonOperator op)
    {
        // HQL 5.7 has no set operation, so a body that is one has already been reported by
        // the template and sends the query out in native SQL (decisions 113, 120).
        var clauses = NormalizeSubQueryOperand(subQuery, op, out _);
        if (clauses is null)
        {
            return null;
        }

        if (clauses.Offset is not null || clauses.Limit is not null)
        {
            ReportUnspoken(
                "A pagination inside a subquery cannot be carried in HQL text - SetFirstResult and SetMaxResults live on the IQuery, outside the query",
                QueryFeature.Pagination);
            return null;
        }

        if (clauses.OrderBys.Count > 0)
        {
            Report(
                ConversionRecordKind.Loss,
                "HQL does not allow an ordering inside a subquery; it was dropped, which does not change which rows the outer query returns.",
                QueryFeature.Ordering);
        }

        var enclosingVisitor = visitor;
        var enclosing = enclosingAliases;
        var current = currentAliases;

        enclosingAliases = currentAliases;
        var artifact = Compose(clauses);

        visitor = enclosingVisitor;
        enclosingAliases = enclosing;
        currentAliases = current;

        var parts = new[]
        {
            artifact.Projection,
            artifact.Source,
            artifact.Joins,
            artifact.Filter,
            artifact.Grouping,
            artifact.PostFilter,
        };

        // The slots are written for a multi-line query; inside parentheses the subquery
        // reads as one line, so the lines are joined with their indentation trimmed.
        return string.Join(" ", parts
            .Where(p => p.Length > 0)
            .Select(p => string.Join(" ", p.ToString()
                .Split('\n', StringSplitOptions.RemoveEmptyEntries)
                .Select(line => line.Trim()))));
    }

    protected override List<ConversionSource> FinalizeQuery(QueryClauses clauses, QueryArtifact artifact)
    {
        // NHibernate binds a DateTime as a datetime2, which SQL Server compares with a datetime
        // column only after converting the column; HQL has no conversion of a parameter into a
        // datetime, the native SQL has (decision 238).
        if (NHibernateMoments.Refused(Parameters, ComparisonWithDatetime) is { } refused)
        {
            Report(ConversionRecordKind.Failure, refused, QueryFeature.QueryParameter);
            return [];
        }

        if (Parameters.Any(p => !p.IsCollection && ComparisonWithDatetime(p) == DatetimeComparison.Datetime))
        {
            ReportUnspoken(
                "HQL in NHibernate 5.7.0 has no conversion of a parameter into datetime, which a moment compared with a datetime column needs, because NHibernate binds it as a datetime2",
                QueryFeature.QueryParameter);
            return [];
        }

        // HQL clause order is SQL's, so the projection moves back to the front here - the
        // steps themselves ran in relational order (decision 023).
        var parts = new[]
        {
            artifact.Projection,
            artifact.Source,
            artifact.Joins,
            artifact.Filter,
            artifact.Grouping,
            artifact.PostFilter,
            artifact.Ordering,
        };

        var hql = string.Join("\n", parts.Where(p => p.Length > 0).Select(p => p.ToString()));
        var indented = string.Join("\n", hql.Split('\n').Select(line => "        " + line));

        // A list is bound by its own call, because NHibernate expands it into as many
        // placeholders as the list has members (decision 083). The binding comes before the
        // pagination, which is the call the slice goes on - and it covers only the
        // parameters the HQL names, since a row count of the slice is an argument of that
        // call and SetParameter would name one the query does not have (decision 085).
        var binding = string.Concat(BoundParameters.Select(p =>
        {
            var name = QueryParameterNaming.IdentifierFor(p);
            return p.IsCollection
                ? $"\n        .SetParameterList(\"{name}\", {name})"
                : $"\n        .SetParameter(\"{name}\", {name})";
        }));

        var method =
            $$""""
            public static IQuery {{MethodName}}(ISession session{{CSharpParameters()}})
            {
                return session.CreateQuery(
                    """
            {{indented}}
                    """){{binding}}{{artifact.Pagination}};
            }
            """";

        return
        [
            new() { Content = method, ContentType = ConversionContentType.CSharpQuery },
            new() { Content = hql, ContentType = ConversionContentType.HqlQuery },
        ];
    }

    private static string SingularOf(string table) => EntityTableNaming.EntityNameFor(table);
}

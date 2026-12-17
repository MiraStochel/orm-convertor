using AbstractWrappers;
using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using Common.Naming;
using Model;
using Model.QueryInstructions;
using Model.QueryInstructions.Conditions;

namespace TransactSql;

/// <summary>
/// Emits T-SQL through the steps of the template (decision 023): clause order,
/// placement of TOP and OFFSET/FETCH, set operations, subqueries and the result type
/// derived from the table. Everything here is a property of the language, so it is shared
/// by every framework whose queries are SQL (decision 082) - what is framework-specific is
/// the single step that wraps a finished SELECT into artifacts, and that is
/// <see cref="Emit"/>, which the wrapper supplies.
/// </summary>
public abstract class AbstractSqlQueryBuilder : AbstractQueryBuilder
{
    private readonly IQueryVisitor visitor;

    protected AbstractSqlQueryBuilder()
    {
        // The visitor reports into this builder's channel, the same wiring the other two
        // targets do inside BuildSource; the SQL visitor is stateless, so it is built once
        // (decision 053). Rendering a subquery operand comes back here, because composing a
        // nested scope is the builder's work (decision 061).
        visitor = new SqlQueryVisitor((kind, reason, feature) => Report(kind, reason, feature), RenderSubQuery);
    }

    /// <summary>
    /// Renders a subquery operand as a bare SELECT (decision 061). The nested scope runs
    /// through the same normalization and steps as a set-operation operand does. An ordering
    /// without a pagination is dropped with a record: T-SQL does not allow ORDER BY inside a
    /// subquery without TOP or OFFSET, and reordering the rows of an IN, EXISTS or scalar
    /// operand does not change which rows the outer query returns.
    /// </summary>
    private string? RenderSubQuery(SubQueryInstruction subQuery, ComparisonOperator op)
    {
        var clauses = NormalizeSubQueryOperand(subQuery, op, out var setOperation);

        // A set operation as the body (decision 120): the members compose the rows the
        // operand ranges over, rendered as a set operation is at the top of a query, on one
        // line. Whether the members materialize different rows is a fact about the outer
        // query's result and is left as it was: an operand returns no rows to the caller.
        if (setOperation is not null)
        {
            var differ = OperandsMaterializeDifferentRows;
            var composed = RenderSetOperation(setOperation, out _);
            OperandsMaterializeDifferentRows = differ;
            return composed is null
                ? null
                : string.Join(" ", composed.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
        }

        if (clauses is null)
        {
            return null;
        }

        if (clauses.OrderBys.Count > 0 && clauses.Offset is null && clauses.Limit is null)
        {
            Report(
                ConversionRecordKind.Loss,
                "T-SQL does not allow ORDER BY inside a subquery without TOP or OFFSET; the ordering was dropped, which does not change which rows the outer query returns.",
                QueryFeature.Ordering);

            clauses = WithoutOrdering(clauses);
        }

        return RenderSelect(Compose(clauses)).Replace("\n", " ");
    }

    protected override void BuildSource(QueryClauses clauses, QueryArtifact artifact)
    {
        artifact.Source.Append("FROM ").Append(clauses.From.Accept(visitor));

        // A framework whose queries are SQL materializes into a type the query itself never
        // names - Dapper's Query<T>, a MyBatis resultType. The entities of the
        // conversion are the first answer - the orchestration hands them over before
        // generating, the same inverse move the two name-based targets make - and only where
        // no entity is mapped to the table does the name come from the table itself, which is
        // a convention of ours and is reported as one.
        //
        // Only a query without a projection materializes into that type (rule Q3). A
        // projection names its own columns - an alias, an aggregate, a column of a joined
        // table - and neither framework would find them on the entity: Dapper skips a column
        // with no property and MyBatis ignores an unknown one, both in silence, so the rows
        // would come back as instances holding none of the projected values. Such a query
        // materializes as an untyped row instead, which is what a null result entity means to
        // the wrapper (decision 104), and no type is derived or reported for it. The whole row
        // of an intermediate result goes the same way: a definition has no class to
        // materialize into (decision 112). The entity is the one behind the row the query
        // materializes - the source's, or the one range variable a whole-row projection names
        // (SELECT t.* over a join), whose columns are exactly the entity's.
        if (clauses.MaterializedTable is not { } materialized || IsDefinition(materialized))
        {
            return;
        }

        // The whole row goes over as the entity of its table, and the output of the conversion
        // declares none for a table no entity maps or whose entity the target refused (decision
        // 259): the method would name a type nobody declares.
        if (UndeclaredRow(materialized) is { } why)
        {
            Report(
                ConversionRecordKind.Failure,
                $"The query hands over the whole row of '{materialized}', which {Descriptor.Framework} hands over as an entity of the output, and the output declares none for it: {why.TrimEnd('.')}; no artifact was generated.",
                QueryFeature.Projection,
                entity: RenderedEntity(materialized));
            return;
        }

        var map = EntityFor(materialized);
        var table = materialized.Split('.').LastOrDefault();

        if (map is not null)
        {
            artifact.ResultEntity = map.Entity.Name;
        }
        else if (!string.IsNullOrEmpty(table))
        {
            artifact.ResultEntity = EntityTableNaming.EntityNameFor(table);
            Report(
                ConversionRecordKind.Convention,
                $"The result type '{artifact.ResultEntity}' was derived from the table name '{materialized}'; the query does not name it.",
                QueryFeature.Projection,
                entity: artifact.ResultEntity);
        }
    }

    protected override void BuildJoins(QueryClauses clauses, QueryArtifact artifact)
    {
        foreach (var join in clauses.Joins)
        {
            // A line feed, as every other line of the statement: AppendLine would write the
            // platform's line end, and on Windows the subquery flattened by its line feeds
            // kept a bare carriage return, which ends a line of the raw string in C#.
            if (artifact.Joins.Length > 0)
            {
                artifact.Joins.Append('\n');
            }

            artifact.Joins.Append(join.Accept(visitor));
        }
    }

    protected override void BuildFilter(QueryClauses clauses, QueryArtifact artifact)
    {
        if (clauses.Filter is null)
        {
            return;
        }

        artifact.Filter.Append("WHERE ").Append(clauses.Filter.Accept(visitor));
    }

    protected override void BuildGrouping(QueryClauses clauses, QueryArtifact artifact)
    {
        if (clauses.GroupBys.Count == 0)
        {
            return;
        }

        artifact.Grouping
            .Append("GROUP BY ")
            .Append(string.Join(", ", clauses.GroupBys.Select(g => g.Accept(visitor))));
    }

    protected override void BuildPostFilter(QueryClauses clauses, QueryArtifact artifact)
    {
        if (clauses.PostFilter is null)
        {
            return;
        }

        artifact.PostFilter.Append("HAVING ").Append(clauses.PostFilter.Accept(visitor));
    }

    protected override void BuildOrdering(QueryClauses clauses, QueryArtifact artifact)
    {
        if (clauses.OrderBys.Count == 0)
        {
            return;
        }

        artifact.Ordering
            .Append("ORDER BY ")
            .Append(string.Join(", ", clauses.OrderBys.Select(o => o.Accept(visitor))));
    }

    protected override void BuildProjection(QueryClauses clauses, QueryArtifact artifact)
    {
        // DISTINCT is a word inside the SELECT clause, so the projection step writes it
        // (decision 073); the final step slots TOP in after it, as T-SQL's grammar orders them.
        artifact.Projection.Append(clauses.Distinct ? "SELECT DISTINCT " : "SELECT ");

        // Rule Q3: no projection means the whole entity is materialized; the whole row of one
        // range variable of a join is that row's columns, `t.*`.
        artifact.Projection.Append(clauses.Projections.Count == 0
            ? "*"
            : string.Join(", ", clauses.Projections.Select(p => p.Accept(visitor))));
    }

    /// <summary>
    /// A limit alone is TOP; an offset needs OFFSET/FETCH, which T-SQL only writes after an
    /// ORDER BY. Where the query has none, an order-neutral ORDER BY (SELECT NULL) carries
    /// it - a rewrite rule Q14 permits, and one that asserts nothing the source did not say:
    /// the source without an ordering returned a nondeterministic slice and so does this
    /// (decision 060).
    ///
    /// A bound count is written as the placeholder of the language (decision 085). TOP takes
    /// it only in parentheses, which is where this step puts it either way, and OFFSET and
    /// FETCH take a parameter as they take a constant. A framework whose placeholder is
    /// spelled otherwise - MyBatis - rewrites it with the rest of them on the way out.
    /// </summary>
    protected override void BuildPagination(QueryClauses clauses, QueryArtifact artifact)
    {
        if (clauses.Offset is null && clauses.Limit is null)
        {
            return;
        }

        if (clauses.Offset is null)
        {
            artifact.Pagination.Append($"TOP ({Placeholder(clauses.Limit!)}){(clauses.WithTies ? " WITH TIES" : string.Empty)}");
            return;
        }

        if (clauses.OrderBys.Count == 0)
        {
            artifact.Pagination.Append("ORDER BY (SELECT NULL)\n");
            Report(
                ConversionRecordKind.Convention,
                "T-SQL does not write OFFSET/FETCH without an ORDER BY; an order-neutral ORDER BY (SELECT NULL) was added, which asserts no ordering.",
                QueryFeature.Pagination);
        }

        artifact.Pagination.Append($"OFFSET {Placeholder(clauses.Offset)} ROWS");

        if (clauses.Limit is not null)
        {
            artifact.Pagination.Append($" FETCH NEXT {Placeholder(clauses.Limit)} ROWS ONLY");
        }
    }

    /// <summary>The count as T-SQL writes it: the number, or the parameter behind an @.</summary>
    private static string Placeholder(RowCount count)
        => count.IsParameter ? $"@{Spelled(count)}" : Spelled(count);

    /// <summary>T-SQL states the limit of recursion as OPTION (MAXRECURSION n) at the end of the statement (decision 113).</summary>
    protected override bool WritesRecursionLimit => true;

    /// <summary>The OPTION clause that closes a statement whose recursion the query limits; empty otherwise.</summary>
    private string RecursionOption()
        => RecursionLimit is { } limit
            ? $"\nOPTION (MAXRECURSION {limit.ToString(System.Globalization.CultureInfo.InvariantCulture)})"
            : string.Empty;

    protected override List<ConversionSource> FinalizeQuery(QueryClauses clauses, QueryArtifact artifact)
    {
        if (WithClause() is not { } with)
        {
            return [];
        }

        // Asked of the statement, not of a definition's body the WITH clause just wrote.
        OperandsMaterializeDifferentRows = false;
        return Emit(with + RenderSelect(artifact) + RecursionOption(), artifact.ResultEntity);
    }

    /// <summary>
    /// The definitions of the query as one WITH before the statement (decision 112), each
    /// body composed through the eight steps; empty for a query that defines nothing, null
    /// when a body could not be rendered and the reason is on the channel. T-SQL takes a
    /// common table expression only before the statement, which is exactly where the model
    /// keeps every definition, so a derived table of the source comes out as one too - the
    /// rows are the same, and the model does not keep which of the two the source wrote.
    /// TOP and OFFSET/FETCH stand inside a common table expression as they stand anywhere. A
    /// name spelled like a reserved word is bracketed, as every name the statement writes
    /// (<see cref="SqlNames"/>).
    /// </summary>
    private string? WithClause()
    {
        if (Definitions.Count == 0)
        {
            return string.Empty;
        }

        var rendered = new List<string>(Definitions.Count);
        foreach (var definition in Definitions)
        {
            var clauses = NormalizeDefinition(definition, out var setOperation);
            var body = setOperation is not null
                ? RenderSetOperation(setOperation, out _)
                : clauses is not null ? RenderSelect(Compose(clauses)) : null;

            if (body is null)
            {
                return null;
            }

            var indented = string.Join("\n", body.Split('\n').Select(line => line.Length == 0 ? line : "    " + line));
            rendered.Add($"{SqlNames.Written(definition.Name)} AS (\n{indented}\n)");
        }

        return $"WITH {string.Join(",\n", rendered)}\n";
    }

    /// <summary>
    /// SQL clause order, which is the relational evaluation order with the projection moved
    /// to the front. The steps ran in the other order; joining the slots here is what lets
    /// one template also serve a LINQ target (decision 023). Placement of the pagination is
    /// this step's job too: TOP belongs textually inside the SELECT clause - after DISTINCT,
    /// which is the grammar's order (decision 073) - and OFFSET/FETCH follows the ordering
    /// as its own lines.
    /// </summary>
    private static string RenderSelect(QueryArtifact artifact)
    {
        var projection = artifact.Projection.ToString();
        var pagination = artifact.Pagination.ToString();

        if (pagination.StartsWith("TOP", StringComparison.Ordinal))
        {
            var head = projection.StartsWith("SELECT DISTINCT ", StringComparison.Ordinal) ? "SELECT DISTINCT " : "SELECT ";
            projection = $"{head}{pagination} {projection[head.Length..]}";
            pagination = string.Empty;
        }

        var parts = new[]
        {
            projection,
            artifact.Source.ToString(),
            artifact.Joins.ToString(),
            artifact.Filter.ToString(),
            artifact.Grouping.ToString(),
            artifact.PostFilter.ToString(),
            artifact.Ordering.ToString(),
            pagination,
        };

        return string.Join("\n", parts.Where(p => p.Length > 0));
    }

    protected override List<ConversionSource> BuildSetOperation(SetOperationInstruction instruction)
    {
        OperandsMaterializeDifferentRows = false;

        var sql = RenderSetOperation(instruction, out var resultEntity);
        var differ = OperandsMaterializeDifferentRows;

        if (sql is null || WithClause() is not { } with)
        {
            return [];
        }

        // Asked of the statement, not of a definition's body the WITH clause just wrote.
        OperandsMaterializeDifferentRows = differ;
        return Emit(with + sql + RecursionOption(), resultEntity);
    }

    /// <summary>
    /// Whether the operands of the set operation being written materialize different rows -
    /// the whole of two different entities, or the whole of one beside a projection. The
    /// result type <see cref="Emit"/> is handed is the right operand's, which is one of the
    /// two; a framework that materializes the rows of a native query into an entity (decision
    /// 113) asks this before it does, because there the rows of the other operand would come
    /// back as an entity they are not.
    /// </summary>
    protected bool OperandsMaterializeDifferentRows { get; private set; }

    /// <summary>
    /// Refuses, with a record, a set operation whose operands materialize different rows
    /// where the framework would materialize the result into the one entity it was handed
    /// (decision 113): the rows of the other operand would come back as that entity, which
    /// they are not. True when it refused.
    /// </summary>
    protected bool RefusesAnEntityOverDifferentRows(string? resultEntity, string materializer)
    {
        if (resultEntity is null || !OperandsMaterializeDifferentRows)
        {
            return false;
        }

        Report(
            ConversionRecordKind.Failure,
            $"The operands of the set operation materialize different rows, and {materializer} would materialize all of them as {resultEntity}; no artifact was generated.",
            QueryFeature.SetOperation);
        return true;
    }

    /// <summary>
    /// The text for a host that reads characters of a bracketed name as its own (decision
    /// 217) - a ? as a parameter, a colon as a named one, an apostrophe as the start of a
    /// literal. The bracketed name is the only delimited form the shared writer writes, and
    /// the only place outside a literal where the text holds a character the writer did not
    /// choose. Where the host has an escape, each character of <paramref name="read"/> inside
    /// a name goes out behind it and the name reaches the database as the source wrote it;
    /// where it has none, the query has no spelling the host would run, so it is refused
    /// with a record that names the name instead of going out as a method that fails when it
    /// runs. Null when it refused.
    /// </summary>
    /// <param name="text">The statement as the host is handed it, its placeholders already respelled.</param>
    /// <param name="read">The characters the host reads as its own inside a bracketed name, as a run measured them.</param>
    /// <param name="escape">The character that, written before one of them, makes the host pass it as text; null where it has none.</param>
    protected string? SpellBracketedNamesFor(string text, string read, char? escape)
    {
        var characters = read.ToCharArray();
        string? unspoken = null;

        var spelled = SqlNames.RespellDelimited(text, name =>
        {
            if (name.IndexOfAny(characters) < 0)
            {
                return name;
            }

            if (escape is null)
            {
                unspoken ??= name;
                return name;
            }

            return string.Concat(name.Select(c => read.Contains(c, StringComparison.Ordinal) ? $"{escape}{c}" : c.ToString()));
        });

        if (unspoken is null)
        {
            return spelled;
        }

        Report(
            ConversionRecordKind.Failure,
            $"The native SQL names [{unspoken}], and {Descriptor.Framework} reads the {unspoken[unspoken.IndexOfAny(characters)]} inside a bracketed name as its own - a parameter of the query or the start of a literal - and has no spelling that keeps it text; no artifact was generated.",
            QueryFeature.Projection);
        return null;
    }

    private string? RenderSetOperation(SetOperationInstruction instruction, out string? resultEntity)
    {
        var left = RenderOperand(instruction.Left, out var leftEntity);
        var right = RenderOperand(instruction.Right, out resultEntity);

        OperandsMaterializeDifferentRows |= !string.Equals(leftEntity, resultEntity, StringComparison.Ordinal);

        if (left is null || right is null)
        {
            return null;
        }

        var keyword = visitor.Visit(instruction);
        return keyword.Length == 0 ? null : $"{left}\n\n{keyword}\n\n{right}";
    }

    /// <summary>
    /// One operand of a set operation: a SELECT run through the eight steps, or a nested set
    /// operation rendered recursively. The nested case is parenthesized, because T-SQL
    /// evaluates INTERSECT before UNION and EXCEPT and same-precedence operators left to
    /// right, so a nested operand written bare could regroup into a different row set.
    ///
    /// An ORDER BY has no place in a bare operand (decision 240, measured by
    /// SetOperandSliceTest over SQL Server): before an operator it is a syntax error, and
    /// after the last operand it orders the composed rows, so a TOP beside it would take its
    /// rows in no order - other rows than the operand's slice, without an error. An operand
    /// whose text carries one - an ordered slice, and an offset, which T-SQL writes only after
    /// an ORDER BY - is therefore written as the rows of a derived table, in which its
    /// ordering and slice are its own. An ordering without a slice decides no row of the
    /// operation and is dropped with a record (<see cref="AbstractQueryBuilder.WithoutUnslicedOrdering"/>);
    /// a TOP without an ordering stays in the bare operand, where it is legal and means what
    /// it says.
    /// </summary>
    private string? RenderOperand(SubQueryInstruction operand, out string? resultEntity)
    {
        var body = Unwrap(operand.Instructions);

        if (body.Count == 1 && body[0] is SetOperationInstruction nested)
        {
            var inner = RenderSetOperation(nested, out resultEntity);
            return inner is null ? null : $"(\n{inner}\n)";
        }

        var clauses = Normalize(body);
        if (clauses is null)
        {
            resultEntity = null;
            return null;
        }

        clauses = WithoutUnslicedOrdering(clauses);

        var derived = clauses.Offset is not null || (clauses.Limit is not null && clauses.OrderBys.Count > 0);

        if (derived && UnnamedAsDerivedTable(clauses) is { } unnamed)
        {
            Report(
                ConversionRecordKind.Failure,
                $"The operand of the set operation carries an ordered slice, which T-SQL writes there only as a derived table, and {unnamed}, so the derived table would not have one name per column; no artifact was generated.",
                QueryFeature.Pagination);
            resultEntity = null;
            return null;
        }

        var artifact = Compose(clauses);
        resultEntity = artifact.ResultEntity;
        var select = RenderSelect(artifact);

        if (!derived)
        {
            return select;
        }

        var indented = string.Join("\n", select.Split('\n').Select(line => line.Length == 0 ? line : "    " + line));
        return $"SELECT {SlicedOperand}.*\nFROM (\n{indented}\n) AS {SlicedOperand}";
    }

    /// <summary>The alias of the derived table an operand with an ordered slice is written as; the only range variable of the SELECT around it.</summary>
    private const string SlicedOperand = "sliced";

    /// <summary>
    /// Why the columns of an operand could not be the columns of a derived table, which SQL
    /// Server gives one name each: every column of several joined tables, a whole row beside
    /// other columns, a column without a name, or a name twice. Null where each column has
    /// its own name.
    /// </summary>
    private static string? UnnamedAsDerivedTable(QueryClauses clauses)
    {
        if (clauses.Projections.Count == 0)
        {
            return clauses.Joins.Count > 0 ? "the operand selects every column of its joined tables" : null;
        }

        if (clauses.Projections is [{ IsWholeRow: true }])
        {
            return null;
        }

        if (clauses.Projections.Any(p => p.IsWholeRow))
        {
            return "the operand selects a whole row beside other columns";
        }

        var names = clauses.Projections
            .Select(p => p.Alias ?? (p.Operand is { IsColumn: true, IsAggregate: false } column ? column.Property : null))
            .ToList();

        if (names.Contains(null))
        {
            return "a column of the operand has no name";
        }

        return names.GroupBy(name => name!, StringComparer.OrdinalIgnoreCase).FirstOrDefault(group => group.Count() > 1) is { } twice
            ? $"two columns of the operand are named '{twice.Key}'"
            : null;
    }

    /// <summary>
    /// The one step a framework whose queries are SQL does not share: how a finished SELECT
    /// is wrapped into the artifacts it publishes (decision 082). Dapper makes a method over
    /// an IDbConnection and publishes the bare query beside it (decision 025); a MyBatis
    /// mapper puts the same text into a &lt;select&gt; with a resultType. The result type
    /// itself is derived above, because neither framework names it in the query - and it is
    /// null for a query with a projection, which materializes as an untyped row in the
    /// framework's own spelling of one (decision 104).
    /// </summary>
    protected abstract List<ConversionSource> Emit(string sql, string? resultEntity);
}

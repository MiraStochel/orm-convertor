using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using Model.AbstractRepresentation;
using Model.QueryInstructions;

namespace AbstractWrappers;

/// <summary>
/// A query names in the target only what the output of the conversion declares (decision
/// 259). An entity the target refused - a key it requires and nobody supplied, a defect met
/// while generating it - has no type in the output, and a table no entity of the conversion
/// maps never had one. A language over entities - HQL, JPQL, LINQ - cannot name either, nor
/// a column no member of a declared entity maps, so such a query goes out in the native SQL
/// of the dialect (decision 113), which names tables and columns. A query that would hand
/// over the whole row of such a table hands it over as its entity in every target - Dapper's
/// <c>Query&lt;T&gt;</c>, MyBatis' resultType, <c>FromSql</c>, <c>AddEntity</c>,
/// <c>createNativeQuery</c> with the class - and is refused by the SQL writer, naming the
/// entity or the table and why the output declares none.
/// </summary>
public abstract partial class AbstractQueryBuilder
{
    /// <summary>
    /// The member path a language over entities writes a column of the entity as; null where
    /// nothing of the entity maps the column. The member a LINQ target names may differ
    /// (<c>ILinqMembers</c>), so it answers for itself.
    /// </summary>
    protected virtual string? MemberPathOf(EntityMap map, string column) => ColumnMember.PathOf(map, column);

    /// <summary>
    /// Why the output declares no type for the row of <paramref name="table"/>: no entity of
    /// the conversion maps the table, or the target refused the entity that does. Null where
    /// it declares one, for an intermediate result of the query, and outside a conversion.
    /// </summary>
    protected string? UndeclaredRow(string table)
    {
        if (NotDeclared is null || Defines(table))
        {
            return null;
        }

        if (RenderedEntityFor(table) is not { } map)
        {
            return $"no entity of the conversion maps the table '{table}'";
        }

        return NotDeclared(map) is { } why
            ? $"the target did not generate the entity '{map.Entity.Name}' the table '{table}' is mapped to: {why}"
            : null;
    }

    /// <summary>The name of the entity a table renders as, where one of the conversion maps it.</summary>
    protected string? RenderedEntity(string table) => RenderedEntityFor(table)?.Entity.Name;

    /// <summary>
    /// The gate of decision 259 for a language over entities: every table the query reads - a
    /// source, a join, a subquery, an intermediate result's body - whose entity the output
    /// does not declare, and every column of a declared entity no member maps, is a construct
    /// the language does not speak, and the attempt ends in native SQL. A target that writes
    /// SQL names tables and columns and passes; the row it would hand over is its own step's.
    /// </summary>
    private void GateUndeclaredNames(IReadOnlyList<QueryInstruction> body)
    {
        if (NotDeclared is null || !WritesColumnsAsMembers || writesNativeSql)
        {
            return;
        }

        // The walk takes the last instruction first; reversed, the records follow the text.
        var tables = QueryTables.Of(Enumerable.Reverse<QueryInstruction>([.. gatedDefinitions, .. body]))
            .Distinct(StringComparer.OrdinalIgnoreCase);

        var undeclared = false;
        foreach (var table in tables)
        {
            if (UndeclaredRow(table) is { } why)
            {
                undeclared = true;
                ReportUnspoken(
                    $"The query language of {Descriptor.Framework} names entities, and the query reads the table '{table}', for which the output declares none: {why.TrimEnd('.')}",
                    QueryFeature.Projection);
            }
        }

        if (undeclared)
        {
            return;
        }

        var unmapped = new List<(EntityMap Map, string Column)>();

        void Column(EntityMap map, string column)
        {
            if (EntityMaps.Contains(map) && MemberPathOf(map, column) is null)
            {
                unmapped.Add((map, column));
            }
        }

        ReadColumns(body, new Dictionary<string, EntityMap>(StringComparer.OrdinalIgnoreCase), top: true, Column, _ => { }, RenderedEntityFor);

        foreach (var definition in gatedDefinitions)
        {
            ReadColumns(Unwrap(definition.Body.Instructions), new Dictionary<string, EntityMap>(StringComparer.OrdinalIgnoreCase), top: false, Column, _ => { }, RenderedEntityFor);
        }

        foreach (var (map, column) in unmapped.DistinctBy(u => (u.Map, u.Column.ToUpperInvariant())))
        {
            ReportUnspoken(
                $"The query language of {Descriptor.Framework} names members, and the query reads the column '{column}' of the entity '{map.Entity.Name}', which no member of the entity maps",
                QueryFeature.Expression);
        }
    }
}

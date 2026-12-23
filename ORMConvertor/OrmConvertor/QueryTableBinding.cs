using AbstractWrappers;
using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using Common.Naming;
using Model.AbstractRepresentation;

namespace OrmConvertor;

/// <summary>
/// The table of an entity nobody mapped, taken from the text of the queries of the same
/// conversion (decision 264). A source that writes SQL by hand - Dapper, MyBatis - maps no
/// class to a table and names the table, with its schema, in every query. Where no catalog
/// supplied the mapping, a target that writes a class with a mapping and a query over it
/// would otherwise read the table its own convention derives from the class name, which is
/// another table than the text names.
///
/// The pairing is the naming rule of decision 050 and the table is the text's, so the record
/// is a Convention: the tool paired the two, not the source. It is made only where it is
/// unambiguous - one entity without a table for the name, one table for the entity. It states
/// the mapping of the class and nothing more: the gate that types a parameter (decision 105)
/// keeps to stated mappings (<see cref="EntityMap.TableIsConvention"/>).
/// </summary>
internal static class QueryTableBinding
{
    /// <summary>Whether the step has anything to do: an entity without a table, and a target whose mapping could state one.</summary>
    public static bool Concerns(AbstractEntityBuilder entityBuilder)
        => entityBuilder.Descriptor.SupportOf(MappingFactCategory.TableName) != FactSupport.NotExpressible
           && entityBuilder.EntityMaps.Any(IsUnbound);

    /// <param name="entityBuilder">The conversion's entity builder, before it generates anything.</param>
    /// <param name="tables">The tables the queries name, as the texts write them, with the unit of each, in input order.</param>
    /// <returns>What was bound, for <see cref="Release"/> once the target has said which entities it generates.</returns>
    public static IReadOnlyList<Bound> Bind(AbstractEntityBuilder entityBuilder, IReadOnlyList<(string Unit, string Table)> tables)
    {
        var named = tables
            .Select(entry => (entry.Unit, Table: QueryTableDemand.Of(entry.Table)))
            .DistinctBy(entry => entry.Table.QualifiedName, StringComparer.OrdinalIgnoreCase)
            .ToList();

        // One text writes dbo.Orders and another Orders: the default schema makes them one table.
        named = [.. named.Where(entry => entry.Table.Schema is not null || !named.Any(other =>
            string.Equals(other.Table.Schema, "dbo", StringComparison.OrdinalIgnoreCase)
            && string.Equals(other.Table.Table, entry.Table.Table, StringComparison.OrdinalIgnoreCase)))];

        var unbound = entityBuilder.EntityMaps.Where(IsUnbound).ToList();
        var pairs = named
            .SelectMany(entry => unbound
                .Where(em => EntityTableNaming.TableCandidatesFor(em.Entity.Name).Contains(entry.Table.Table, StringComparer.OrdinalIgnoreCase)
                    && (em.Schema is null || entry.Table.Schema is null || string.Equals(em.Schema, entry.Table.Schema, StringComparison.OrdinalIgnoreCase))
                    && !entityBuilder.EntityMaps.Any(other => Maps(other, entry.Table)))
                .Select(em => (entry.Unit, entry.Table, Entity: em)))
            .ToList();

        var bound = new List<Bound>();
        foreach (var em in unbound)
        {
            var own = pairs.Where(pair => ReferenceEquals(pair.Entity, em)).ToList();
            if (own.Count == 0)
            {
                continue;
            }

            var (unit, table, _) = own[0];
            if (own.Count > 1 || pairs.Count(pair => pair.Table.Names(table)) > 1)
            {
                entityBuilder.Report(Record(entityBuilder, em, unit, ConversionRecordKind.Incompleteness, MappingFactCategory.TableName,
                    $"The queries of the conversion name {string.Join(", ", own.Select(pair => $"'{pair.Table.QualifiedName}'"))} and the naming rule "
                    + "pairs the entity with more than one table, or the table with more than one entity, so the mapping of the entity states no table (decision 264)."));
                continue;
            }

            var before = em.Schema;
            em.Table = table.Table;
            em.TableIsConvention = true;
            em.Schema ??= table.Schema;

            bound.Add(new Bound(em, before, Record(entityBuilder, em, unit, ConversionRecordKind.Convention, MappingFactCategory.TableName,
                $"The source maps the entity to no table; it was mapped to '{table.QualifiedName}', the table its queries name and the "
                + "naming rule pairs with the entity (decisions 050 and 264).")));
        }

        return bound;
    }

    /// <summary>
    /// Keeps the table of an entity the target generated, with the record that says so, and
    /// takes it back from one the target refused: its mapping leaves with no artifact, and a
    /// query over the table is a query over a table no entity maps, as the source has it.
    /// </summary>
    public static void Release(AbstractEntityBuilder entityBuilder, IReadOnlyList<Bound> bound)
    {
        foreach (var (em, schema, record) in bound)
        {
            if (entityBuilder.WhyNotGenerated(em) is null)
            {
                entityBuilder.Report(record);
                continue;
            }

            em.Table = null;
            em.Schema = schema;
            em.TableIsConvention = false;
        }
    }

    /// <param name="Entity">The entity.</param>
    /// <param name="Schema">The schema it stated before.</param>
    /// <param name="Record">The record of the pairing.</param>
    internal readonly record struct Bound(EntityMap Entity, string? Schema, ConversionRecord Record);

    private static bool IsUnbound(EntityMap em) => em.Table is null && em.Entity.Name.Length > 0;

    private static bool Maps(EntityMap em, QueryTableDemand table)
        => string.Equals(em.Table, table.Table, StringComparison.OrdinalIgnoreCase)
           && (em.Schema is null || table.Schema is null || string.Equals(em.Schema, table.Schema, StringComparison.OrdinalIgnoreCase));

    private static ConversionRecord Record(
        AbstractEntityBuilder entityBuilder, EntityMap em, string unit, ConversionRecordKind kind, MappingFactCategory category, string reason)
        => new()
        {
            Kind = kind,
            Framework = entityBuilder.Descriptor.Framework,
            Entity = em.Entity.Name,
            Category = category,
            Unit = unit,
            Reason = reason,
        };
}

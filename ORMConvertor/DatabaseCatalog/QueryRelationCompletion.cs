using System.Diagnostics;
using AbstractWrappers;
using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using Common.Naming;
using Common.Sql;
using Model;
using Model.AbstractRepresentation;
using Model.AbstractRepresentation.Enums;

namespace DatabaseCatalog;

/// <summary>
/// The second part of a query's own demand on the catalog (decisions 105 and 262): the
/// foreign key columns of the relations a query joins or correlates along where neither side
/// of the relation carries them - an EF Core navigation over a shadow foreign key is the
/// usual one. The parsers derive such a join from the column pairs (decision 101) and record
/// the relation on the query's builder where there are none; this serves the demands of all
/// queries in one read, and the orchestration reads the queries whose relations got pairs
/// again.
///
/// It serves a target that writes the join condition into the query itself and whose mapping
/// carries no foreign key at all - Dapper and MyBatis, whose descriptors mark the category as
/// not expressible. A target that states the foreign key in its mapping has had the pairs
/// from the entity phase wherever the catalog could pair them (decision 015), and its query
/// navigates the relation through that mapping, so pairs for the query alone would be a join
/// the mapping does not state. The pairs are written into the model after the entity
/// artifacts were built, so nothing of them reaches the mapping and the mechanical loss rule
/// has nothing to report; the record that carries their origin goes to the query that
/// demanded them first and says they serve the queries only.
/// </summary>
public static class QueryRelationCompletion
{
    /// <summary>
    /// Serves the relation demands of the queries, in input order. Returns the state and time
    /// of the step and the relations that got their pairs; a query whose demand included one
    /// of them is to be read again. Records go to the builder that demanded the relation
    /// first: <see cref="ConversionRecordKind.Supplied"/> for pairs written,
    /// <see cref="ConversionRecordKind.Incompleteness"/> for a relation the catalog could not
    /// pair - no connection, no table, no foreign key between the two tables, or more than
    /// one with nothing in the source to choose by.
    /// </summary>
    public static (CatalogPhaseResult Result, IReadOnlySet<Relation> Supplied) Complete(
        AbstractEntityBuilder entityBuilder,
        IReadOnlyList<AbstractQueryBuilder> queryBuilders,
        ICatalogReader? reader,
        SourceSqlDialect? declaredSourceDialect = null)
    {
        ArgumentNullException.ThrowIfNull(entityBuilder);
        ArgumentNullException.ThrowIfNull(queryBuilders);

        var supplied = new HashSet<Relation>(ReferenceEqualityComparer.Instance);
        var state = reader is null ? CatalogConnectionState.NotConfigured : CatalogConnectionState.Unused;

        if (entityBuilder.Descriptor.SupportOf(MappingFactCategory.ForeignKeyColumns) != FactSupport.NotExpressible)
        {
            return (new CatalogPhaseResult(state, null), supplied);
        }

        // One demand per relation across all queries, with the query that demanded it first.
        var demands = new List<(QueryRelationDemand Demand, AbstractQueryBuilder Builder)>();

        foreach (var builder in queryBuilders)
        {
            foreach (var demand in builder.RelationDemand)
            {
                if (!demands.Any(known => ReferenceEquals(known.Demand.Relation, demand.Relation)))
                {
                    demands.Add((demand, builder));
                }
            }
        }

        if (demands.Count == 0)
        {
            return (new CatalogPhaseResult(state, null), supplied);
        }

        if (reader is null)
        {
            foreach (var (demand, builder) in demands)
            {
                Report(builder, demand, ConversionRecordKind.Incompleteness,
                    $"No database connection is configured, so the catalog cannot supply the foreign key columns of the relation "
                    + $"{Named(demand)} the query joins along; the source states none (decision 262).");
            }

            return (new CatalogPhaseResult(state, null), supplied);
        }

        var entities = demands
            .SelectMany(d => new[] { d.Demand.Owner, d.Demand.Target })
            .Distinct()
            .ToList();

        var stopwatch = Stopwatch.StartNew();
        IReadOnlyDictionary<string, TableLookup>? lookups = null;

        try
        {
            lookups = reader.ReadTables([.. entities.Select(em => new TableRequest(
                em.Entity.Name,
                em.Schema,
                em.Table is not null ? [em.Table] : EntityTableNaming.TableCandidatesFor(em.Entity.Name)))]);
            state = CatalogConnectionState.Reached;
        }
        catch (Exception ex)
        {
            state = CatalogConnectionState.Unreachable;

            foreach (var (demand, builder) in demands)
            {
                Report(builder, demand, ConversionRecordKind.Incompleteness,
                    $"The catalog could not be read ({ex.Message}), so it cannot supply the foreign key columns of the relation "
                    + $"{Named(demand)} the query joins along (decision 262).");
            }
        }

        if (lookups is not null)
        {
            foreach (var (demand, builder) in demands)
            {
                if (Pair(builder, demand, lookups, entityBuilder.Descriptor.Framework))
                {
                    supplied.Add(demand.Relation);
                }
            }
        }

        stopwatch.Stop();

        // The one run-level caveat of decision 091, where no other phase wrote it.
        if (supplied.Count > 0
            && ForeignDialect.ContradictsTheCatalog(declaredSourceDialect)
            && !entityBuilder.Records.Any(r => r.Kind == ConversionRecordKind.Conflict && r.Reason == ForeignDialect.CatalogReason))
        {
            entityBuilder.Report(new ConversionRecord
            {
                Kind = ConversionRecordKind.Conflict,
                Framework = entityBuilder.Descriptor.Framework,
                Reason = ForeignDialect.CatalogReason,
            });
        }

        return (new CatalogPhaseResult(state, stopwatch.Elapsed), supplied);
    }

    /// <summary>
    /// The pairs of one relation from the one foreign key between the table that holds the key
    /// - the owner's for an owning relation, the target's for an inverse one (decision 012) -
    /// and the table it references. A foreign key another relation between the two entities
    /// already stands on is not a candidate. Returns whether pairs were written.
    /// </summary>
    private static bool Pair(
        AbstractQueryBuilder builder,
        QueryRelationDemand demand,
        IReadOnlyDictionary<string, TableLookup> lookups,
        ORMEnum target)
    {
        var (holder, referenced) = demand.Relation.Role == RelationRole.Owning
            ? (demand.Owner, demand.Target)
            : (demand.Target, demand.Owner);

        if (lookups.GetValueOrDefault(holder.Entity.Name)?.Image is not { } holderImage
            || lookups.GetValueOrDefault(referenced.Entity.Name)?.Image is not { } referencedImage)
        {
            Report(builder, demand, ConversionRecordKind.Incompleteness,
                $"The catalog holds no single table for {(lookups.GetValueOrDefault(holder.Entity.Name)?.Image is null ? $"'{holder.Entity.Name}'" : $"'{referenced.Entity.Name}'")}, "
                + $"so it cannot supply the foreign key columns of the relation {Named(demand)} the query joins along (decision 262).");
            return false;
        }

        var taken = TakenColumnSets(demand, holder, referenced);
        var candidates = holderImage.ForeignKeys
            .Where(fk => string.Equals(fk.ReferencedSchema, referencedImage.Schema, StringComparison.OrdinalIgnoreCase)
                && string.Equals(fk.ReferencedTable, referencedImage.Name, StringComparison.OrdinalIgnoreCase)
                && !taken.Any(columns => columns.SetEquals(fk.Columns.Select(c => c.Column))))
            .ToList();

        if (candidates.Count != 1)
        {
            Report(builder, demand, ConversionRecordKind.Incompleteness,
                candidates.Count == 0
                    ? $"The catalog holds no foreign key from '{holderImage.QualifiedName}' to '{referencedImage.QualifiedName}' for the relation "
                        + $"{Named(demand)}, so its join cannot be derived (decision 262)."
                    : $"The catalog holds {candidates.Count} foreign keys from '{holderImage.QualifiedName}' to '{referencedImage.QualifiedName}' "
                        + $"({string.Join(", ", candidates.Select(fk => fk.Name))}) and nothing in the source says which of them the relation "
                        + $"{Named(demand)} goes over, so none was supplied (decision 262).");
            return false;
        }

        var foreignKey = candidates[0];

        demand.Relation.ColumnPairs = [.. foreignKey.Columns.Select(column => new ColumnPair
        {
            Source = MapOf(holder, column.Column),
            Target = MapOf(referenced, column.ReferencedColumn),
        })];

        Report(builder, demand, ConversionRecordKind.Supplied,
            $"Foreign key columns ({string.Join(", ", foreignKey.Columns.Select(c => c.Column))}) of '{holderImage.QualifiedName}' towards "
            + $"'{referencedImage.QualifiedName}' supplied by the database catalog ({foreignKey.Name}) for the join along the relation "
            + $"{Named(demand)}: the source states none, and {target} writes the join condition into the query while its mapping carries "
            + "no foreign key, so the columns serve the queries of the conversion only (decision 262).");
        return true;
    }

    /// <summary>
    /// The column sets other relations between the two entities already stand on, as the
    /// columns of the table that holds the key: the owning relations of the holder towards the
    /// referenced entity and the inverse ones of the referenced entity towards the holder. The
    /// other side of the demanded relation is no other relation - both sides of one relation
    /// stand on the same pairs (decision 012) - and its columns stay a candidate.
    /// </summary>
    private static List<HashSet<string>> TakenColumnSets(QueryRelationDemand demand, EntityMap holder, EntityMap referenced)
    {
        static bool Towards(Relation r, EntityMap em)
            => string.Equals(SimpleName(r.TargetEntity), em.Entity.Name, StringComparison.OrdinalIgnoreCase);

        var counterpart = Counterpart(demand);

        return [.. holder.Relations.Where(r => r.Role == RelationRole.Owning && Towards(r, referenced))
            .Concat(referenced.Relations.Where(r => r.Role == RelationRole.Inverse && Towards(r, holder)))
            .Where(r => !ReferenceEquals(r, demand.Relation) && !ReferenceEquals(r, counterpart) && r.ColumnPairs.Count > 0)
            .Select(r => r.ColumnPairs.Select(p => p.Source.ColumnName ?? p.Source.Property.Name).ToHashSet(StringComparer.OrdinalIgnoreCase))];
    }

    /// <summary>
    /// The other side of the demanded relation: the one relation of the target with the
    /// opposite role that points back at the owner, pinned by the inverse navigation where
    /// either side names it - the reading the query parsers take the counterpart's pairs by;
    /// null where there is none or more than one.
    /// </summary>
    private static Relation? Counterpart(QueryRelationDemand demand)
    {
        var relation = demand.Relation;
        var candidates = demand.Target.Relations
            .Where(r => r.Role != relation.Role
                && r.Cardinality != Cardinality.ManyToMany
                && string.Equals(SimpleName(r.TargetEntity), demand.Owner.Entity.Name, StringComparison.OrdinalIgnoreCase)
                && (relation.InverseRelationName is null || string.Equals(r.SourceNavigationProperty, relation.InverseRelationName, StringComparison.OrdinalIgnoreCase))
                && (r.InverseRelationName is null || string.Equals(r.InverseRelationName, relation.SourceNavigationProperty, StringComparison.OrdinalIgnoreCase)))
            .ToList();

        return candidates.Count == 1 ? candidates[0] : null;
    }

    /// <summary>The property behind a column, by stated column name first, then by name; a column no member maps stands as itself.</summary>
    private static PropertyMap MapOf(EntityMap em, string column)
        => em.PropertyMaps.FirstOrDefault(pm => !pm.IsTransient && string.Equals(pm.ColumnName, column, StringComparison.OrdinalIgnoreCase))
            ?? em.PropertyMaps.FirstOrDefault(pm => !pm.IsTransient && pm.ColumnName is null && string.Equals(pm.Property.Name, column, StringComparison.OrdinalIgnoreCase))
            ?? new PropertyMap { Property = new Property { Name = column }, ColumnName = column };

    private static string SimpleName(string name)
    {
        var typeName = name.Split(',')[0].Trim();
        var lastDot = typeName.LastIndexOf('.');

        return lastDot < 0 ? typeName : typeName[(lastDot + 1)..];
    }

    private static string Named(QueryRelationDemand demand)
        => $"'{demand.Relation.SourceNavigationProperty}' of '{demand.Owner.Entity.Name}' towards '{demand.Target.Entity.Name}'";

    private static void Report(AbstractQueryBuilder builder, QueryRelationDemand demand, ConversionRecordKind kind, string reason)
        => builder.Report(new ConversionRecord
        {
            Kind = kind,
            Framework = builder.Descriptor.Framework,
            Entity = demand.Owner.Entity.Name,
            Property = demand.Relation.SourceNavigationProperty,
            Feature = QueryFeature.Join,
            Reason = reason,
        });
}

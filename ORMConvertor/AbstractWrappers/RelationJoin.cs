using Model.AbstractRepresentation;
using Model.AbstractRepresentation.Enums;

namespace AbstractWrappers;

/// <summary>
/// What keeps the join a query makes by navigating a relation from being derived from the
/// column pairs of the mapping, although the pairs are there: the source joins other rows
/// than the pairs say. Three facts of a relation say so - a many-to-many the model holds as
/// the one-to-many towards its junction entity (<see cref="Relation.ManyToManyTarget"/>,
/// decision 005), where the source reaches the entity behind the junction and the pairs only
/// the junction; a filter on the rows of the collection (<see cref="Relation.RowFilter"/>,
/// decision 225), which holds for the side that states it; and a foreign key that references
/// another column than the primary key (<see cref="Relation.AlternateKey"/>, decision 226),
/// which holds for both sides of the relation whichever states it. The query parsers that
/// navigate relations - HQL, JPQL and LINQ - ask here and refuse the query by the answer
/// (decision 070).
/// </summary>
public static class RelationJoin
{
    /// <summary>
    /// The reason as the rest of a sentence about the path - "crosses a …" -, or null where
    /// the join is the one the pairs state.
    /// </summary>
    public static string? Uncarried(Relation relation, EntityMap owner, EntityMap target)
    {
        ArgumentNullException.ThrowIfNull(relation);
        ArgumentNullException.ThrowIfNull(owner);
        ArgumentNullException.ThrowIfNull(target);

        if (relation.ManyToManyTarget is { } held)
        {
            return $"crosses the many-to-many relation to '{held}', whose rows are reached over the junction entity '{relation.TargetEntity}' by two joins, "
                + "and that is not derived";
        }

        if (relation.RowFilter is { } filter)
        {
            return $"crosses a collection whose rows the source filters by {filter}, which the query representation does not carry, "
                + "so the join would return rows the source leaves out";
        }

        if ((relation.AlternateKey ?? Counterpart(relation, owner, target)?.AlternateKey) is { } reference)
        {
            return $"crosses a relation whose foreign key references {reference} rather than the primary key the mapping pairs it with (decision 012), "
                + "so the join would reach other rows than the source's";
        }

        return null;
    }

    /// <summary>
    /// The other side of the relation: the one relation of the target with the opposite role
    /// that points back at the owner, pinned by the inverse navigation where either side names
    /// it and by the foreign key columns where both sides state them - two relations between
    /// the same pair of entities stand on different columns; null where there is none or more
    /// than one.
    /// </summary>
    private static Relation? Counterpart(Relation relation, EntityMap owner, EntityMap target)
    {
        var candidates = target.Relations
            .Where(r => r.Role != relation.Role
                        && r.Cardinality != Cardinality.ManyToMany
                        && string.Equals(r.TargetEntity, owner.Entity.Name, StringComparison.OrdinalIgnoreCase)
                        && (relation.InverseRelationName is null || string.Equals(r.SourceNavigationProperty, relation.InverseRelationName, StringComparison.OrdinalIgnoreCase))
                        && (r.InverseRelationName is null || string.Equals(r.InverseRelationName, relation.SourceNavigationProperty, StringComparison.OrdinalIgnoreCase))
                        && (relation.ColumnPairs.Count == 0 || r.ColumnPairs.Count == 0 || SameForeignKey(relation, r)))
            .ToList();

        return candidates.Count == 1 ? candidates[0] : null;
    }

    /// <summary>Whether two relations stand on the same foreign key columns; the pairs of both sides name the columns of the side that holds the key (decision 012).</summary>
    private static bool SameForeignKey(Relation left, Relation right)
    {
        static IEnumerable<string> Columns(Relation relation)
            => relation.ColumnPairs.Select(pair => pair.Source.ColumnName ?? pair.Source.Property.Name);

        return left.ColumnPairs.Count == right.ColumnPairs.Count
            && Columns(left).All(column => Columns(right).Contains(column, StringComparer.OrdinalIgnoreCase));
    }
}

using Model.AbstractRepresentation.Enums;

namespace Model.AbstractRepresentation;

public sealed class Relation
{
    public string? Name { get; set; }                  // distinguishes multiple relations between the same pair of entities
    public required Cardinality Cardinality { get; set; }
    public required RelationRole Role { get; set; }
    public required string SourceEntity { get; set; }  // entity name, not a reference (decision 001)
    public required string TargetEntity { get; set; }

    /// <summary>FK column pairs; empty = columns not yet resolved (see F4/F5).</summary>
    public IReadOnlyList<ColumnPair> ColumnPairs { get; set; } = [];

    /// <summary>Navigation property name on the source entity, if any.</summary>
    public string? SourceNavigationProperty { get; set; }

    public string? InverseRelationName { get; set; }   // pairs Owning <-> Inverse

    /// <summary>
    /// A filter the source framework puts on the rows of the collection this relation stands
    /// for and the representation does not carry (decision 225) - NHibernate's <c>where</c>
    /// and <c>&lt;filter&gt;</c> of a collection, Hibernate's <c>@SQLRestriction</c> on one -,
    /// as the source shows it; null where none is known. A fact of this side alone: the
    /// reference back reads every row. A parser refuses a query that navigates the relation.
    /// </summary>
    public string? RowFilter { get; set; }

    /// <summary>
    /// How the source says the foreign key of the relation references another column than the
    /// primary key of the referenced entity (decision 226) - NHibernate's <c>property-ref</c>,
    /// JPA's <c>referencedColumnName</c>, EF Core's <c>HasPrincipalKey</c> -, while
    /// <see cref="ColumnPairs"/> pair it with the key (decision 012); null where it references
    /// the key. A fact of the foreign key, so of both sides of the relation, whichever states
    /// it: a parser refuses a query that navigates the relation from either.
    /// </summary>
    public string? AlternateKey { get; set; }

    /// <summary>
    /// The entity the collection holds in the source where the relation was stated as a
    /// many-to-many and the synthesis of decision 005 turned it into the one-to-many towards
    /// the junction entity, which <see cref="TargetEntity"/> names since; null for every other
    /// relation. A query of the source that navigates the collection reaches the rows of this
    /// entity, two joins away, not the rows of the junction entity the relation now leads to:
    /// a parser refuses a query that navigates the relation.
    /// </summary>
    public string? ManyToManyTarget { get; set; }
}
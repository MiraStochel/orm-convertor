using Model.AbstractRepresentation.Enums;

namespace Model.AbstractRepresentation;

public class PropertyMap
{
    public required Property Property { get; set; }

    public string? ColumnName { get; set; }

    public DatabaseType? Type { get; set; }

    /// <summary>
    /// Whether the column holds unicode character data - a facet of the type claim, not
    /// part of the family (decision 019). Null means the source did not say and the
    /// target fills in its own convention.
    /// </summary>
    public bool? IsUnicode { get; set; }

    /// <summary>
    /// The literal type as the source spelled it, kept when the family vocabulary does
    /// not capture the type or is coarser than the claim - a record beside the
    /// definition, not part of it (decision 019), the same role SourceStrategyName has
    /// for the key strategy.
    /// </summary>
    public string? SourceSqlType { get; set; }

    public int? Precision { get; set; }

    public int? Scale { get; set; }

    public int? Length { get; set; }

    public bool? IsNullable { get; set; }

    /// <summary>
    /// Whether the column carries the row version for optimistic concurrency - the token
    /// each framework expresses with its own mechanism: [Timestamp] in EF Core, the
    /// version element in NHibernate, @Version in JPA (decision 030). A claim of its own
    /// rather than a type: decision 019 removed RowVersion from the type vocabulary as a
    /// type of one system, and the type family of such a column is plain binary. False
    /// means nobody stated it - no source states the opposite positively.
    /// </summary>
    public bool IsVersion { get; set; }

    /// <summary>
    /// Whether the application, rather than the database or the framework, produces each new
    /// value of the version (decision 116): EF Core's [ConcurrencyCheck] on the one integral
    /// or DateTime property of the class. A qualifier of <see cref="IsVersion"/>, not a fact
    /// of its own - builders ask for it only on a version. Positive-only like the flag it
    /// qualifies: false means nobody stated it, and without it the builders derive the
    /// producer from the type family - a binary version is the store's, any other the
    /// framework's.
    /// </summary>
    public bool IsApplicationManagedVersion { get; set; }

    /// <summary>
    /// Whether the source states that the property is not persisted at all (decision 072):
    /// [NotMapped] in EF Core, a class property the hbm.xml does not name in NHibernate,
    /// @Transient in JPA. The property stays a member of the class with all its language
    /// facts; only the mapping says there is no column behind it. Positive-only like
    /// <see cref="IsVersion"/>: false means nobody stated it, and an empty column name
    /// still means the default column, never "no column". The model does not validate:
    /// the flag may stand beside a key part or column facts, and the completeness gate
    /// and the target builders decide what such a combination means.
    /// </summary>
    public bool IsTransient { get; set; }

    /// <summary>
    /// Whether the catalog, asked for the table of the entity, has the column of the property:
    /// true where it has, false where it has none, null where nobody asked it. A property is
    /// taken to map the column of its own name where the source states none, and a class filled
    /// from a join carries properties whose columns stand in another table: a column a query
    /// writes without its table is given to the row whose entity maps it, and a property the
    /// catalog has no column for maps none.
    /// </summary>
    public bool? InCatalog { get; set; }

    /// <summary>
    /// Whether the source's program receives the values of the column without their
    /// trailing characters up to U+0020 where the column is fixed-width (decision 169):
    /// EclipseLink trims them under its default session, the other frameworks hand over the
    /// value padded to the width as SQL returns it. Stated for every text property of a
    /// source whose framework trims, because whether the column is fixed-width is often
    /// known only after the catalog phase; a builder asks for it together with the type.
    /// Positive-only like <see cref="IsVersion"/>: false means the padded value SQL returns.
    /// </summary>
    public bool TrimmedOnRead { get; set; }

    /// <summary>
    /// Code that converts the value between the column and the object, as the source states it
    /// (decision 223) - EF Core's <c>HasConversion</c>, JPA's <c>@Convert</c>, NHibernate's
    /// <c>YesNo</c>, <c>TrueFalse</c> or a user type -, which the representation does not carry;
    /// null where the value is the column's. A fact, not a conversion: the query builder refuses
    /// a query that reads the property.
    /// </summary>
    public string? ValueConversion { get; set; }
}

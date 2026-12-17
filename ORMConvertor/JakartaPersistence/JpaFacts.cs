using AbstractWrappers;

namespace JakartaPersistence;

/// <summary>
/// The mapping facts one reading of a JPA entity produced, whether from annotations or
/// from orm.xml (decision 077). Both readers fill this one shape and one writer carries
/// it into the builder, so the two spellings of a fact cannot end in two different calls.
/// The facts are what the source stated, nothing more: an absent default of the
/// implementation is not filled in here (decision 067). The name of a table, a schema or a
/// column is the name itself: the delimiters a source spelled it with are not part of it
/// (<see cref="JpaDatabaseNames"/>), whichever reader saw them.
/// </summary>
public sealed class JpaEntityFacts
{
    public required string ClassName { get; init; }

    /// <summary>The entity name @Entity(name) or the name of an orm.xml &lt;entity&gt; states, or null.</summary>
    public string? EntityName { get; set; }

    public string? Table { get; set => field = JpaDatabaseNames.Bare(value); }

    public string? Schema { get; set => field = JpaDatabaseNames.Bare(value); }

    public List<JpaUniqueConstraintFacts> UniqueConstraints { get; } = [];

    /// <summary>The class @IdClass names, or null.</summary>
    public string? IdClass { get; set; }

    /// <summary>Generators declared at class level, by name.</summary>
    public Dictionary<string, JpaGeneratorFacts> Generators { get; } = new(StringComparer.Ordinal);

    public List<JpaAttributeFacts> Attributes { get; } = [];

    /// <summary>Class-level annotations or elements the model has no place for, for the loss records.</summary>
    public List<string> Unread { get; } = [];

    /// <summary>
    /// A vendor annotation that puts a filter on every query over the entity, as written, or
    /// null (decision 225). The annotation stays among the unread ones.
    /// </summary>
    public string? RowFilter { get; set; }

    /// <summary>What the entity reads its rows from where that is not its table, or null (decision 230).</summary>
    public string? RowSource { get; set; }

    /// <summary>
    /// The source declared the class a mapped superclass, which says it is not an entity
    /// at all. Kept apart from <see cref="Unread"/> because the loss is a different one -
    /// see the record the writer emits for it.
    /// </summary>
    public bool IsMappedSuperclass { get; set; }

    /// <summary>
    /// The source declared the class @Embeddable (or &lt;embeddable&gt;): a key class, which
    /// the key dissolution takes care of, or else a value type of the entities holding it,
    /// which leaves the conversion (decision 177).
    /// </summary>
    public bool IsEmbeddable { get; set; }

    /// <summary>
    /// Where the class-level statements stand in the source (decision 125), keyed by the
    /// annotation's simple name - "Table", "IdClass" - whether the reader took them from an
    /// annotation or from the orm.xml element that spells the same statement. The writer
    /// opens the builder's reading scopes from these; a reader that records none states no
    /// positions and the facts stand all the same.
    /// </summary>
    public Dictionary<string, TextRange> Positions { get; } = new(StringComparer.Ordinal);
}

public enum JpaAttributeKind
{
    Basic,
    Id,
    EmbeddedId,
    Version,
    Transient,
    ManyToOne,
    OneToOne,
    OneToMany,
    ManyToMany,
}

public sealed class JpaAttributeFacts
{
    /// <summary>Whether @Enumerated states the attribute is an enumeration (decision 231).</summary>
    public bool Enumerated { get; set; }

    /// <summary>Whether @Enumerated stores the name of the value (EnumType.STRING) rather than its position.</summary>
    public bool EnumeratedAsText { get; set; }

    /// <summary>The @Convert annotation of the attribute as written, or null (decision 223).</summary>
    public string? ValueConversion { get; set; }

    /// <summary>
    /// A vendor annotation that puts a filter on the rows of the collection the attribute
    /// holds, as written, or null (decision 225). The annotation stays among the unread ones.
    /// </summary>
    public string? RowFilter { get; set; }

    /// <summary>
    /// A vendor annotation of the attribute that puts a filter on every query over the entity
    /// that declares it - the tenant of Hibernate's @TenantId -, as written, or null (decision
    /// 225). The annotation stays among the unread ones.
    /// </summary>
    public string? EntityRowFilter { get; set; }

    public required string Name { get; init; }

    public JpaAttributeKind Kind { get; set; } = JpaAttributeKind.Basic;

    /// <summary>The written type of the attribute where the reader knows it; the fallback target of a relation.</summary>
    public string? TypeText { get; set; }

    public string? ColumnName { get; set => field = JpaDatabaseNames.Bare(value); }

    public int? Length { get; set; }

    public int? Precision { get; set; }

    /// <summary>
    /// @Column(secondPrecision), the attribute Jakarta Persistence 3.2 added for the
    /// fractional seconds of a time or timestamp column - the same fact the model carries
    /// as the Precision facet of a temporal family (decisions 019 and 079). Kept apart
    /// from <see cref="Precision"/> here so that the writer can see which of the two the
    /// source actually spelled.
    /// </summary>
    public int? SecondPrecision { get; set; }

    public int? Scale { get; set; }

    public bool? Nullable { get; set; }

    public bool Unique { get; set; }

    public string? ColumnDefinition { get; set; }

    /// <summary>Set by a vendor hook: the column holds national character data.</summary>
    public bool? Nationalized { get; set; }

    /// <summary>GenerationType as written - AUTO, IDENTITY, SEQUENCE, TABLE, UUID - or null.</summary>
    public string? GenerationStrategy { get; set; }

    /// <summary>True when @GeneratedValue stands without a strategy, which means AUTO.</summary>
    public bool Generated { get; set; }

    public string? GeneratorName { get; set; }

    /// <summary>A generator declared on the attribute itself.</summary>
    public JpaGeneratorFacts? Generator { get; set; }

    public string? TargetEntity { get; set; }

    public string? MappedBy { get; set; }

    public bool? Optional { get; set; }

    /// <summary>@MapsId or @PrimaryKeyJoinColumn: the relation shares the primary key.</summary>
    public bool MapsId { get; set; }

    /// <summary>
    /// @Id beside the relation annotation, or id="true" on the element - the derived identity
    /// of Jakarta Persistence 3.2 §2.4.1: the attribute is a relation whose foreign key
    /// column(s) are part of the primary key. The kind stays the relation's, so that the
    /// relation is written as one, and the key reading takes the join columns as its parts.
    /// </summary>
    public bool IsDerivedIdentity { get; set; }

    public List<JpaJoinColumnFacts> JoinColumns { get; } = [];

    public JpaJoinTableFacts? JoinTable { get; set; }

    /// <summary>Annotations or elements on the attribute the model has no place for, for the loss records.</summary>
    public List<string> Unread { get; } = [];

    /// <summary>
    /// The construct of excluded area 2 that maps the attribute - @ElementCollection,
    /// @Embedded, @Column(table) or their orm.xml elements - as the source spelled it, or
    /// null. Such an attribute leaves the model whole (decision 177): the writer writes none
    /// of its other facts and reports none of its other annotations.
    /// </summary>
    public string? ExcludedConstruct { get; set; }

    /// <summary>The excluded construct holds a value type: an embedded class or the element of an element collection.</summary>
    public bool HoldsValue { get; set; }

    /// <summary>
    /// insertable = false and updatable = false on the column, as the source spelled them.
    /// Kept apart from <see cref="Unread"/> because they are a loss only where the column is
    /// the attribute's own: over a column a relation of the same class also maps they are
    /// the read-only idiom the model derives from the relation and writes again (decision
    /// 012), and the writer tells the two apart with the whole class in hand.
    /// </summary>
    public List<string> ReadOnlyFlags { get; } = [];

    /// <summary>
    /// Losses an implementation's own reader states in its own words (decision 080): the
    /// generic sentence about an annotation without a counterpart would not say what the
    /// reader knows, as at a lazy reference under EclipseLink. Each entry is a whole reason.
    /// </summary>
    public List<string> Notes { get; } = [];

    /// <summary>
    /// Where the attribute's statements stand in the source (decision 125), keyed by the
    /// annotation's simple name - "Column", "Id", "GeneratedValue", "ManyToOne", "JoinColumn",
    /// a vendor's "Nationalized" - and "member" for the declaration of the attribute itself,
    /// which is where a fact the language states (a primitive's not-null) stands. The orm.xml
    /// reader uses the same keys for the elements spelling the same statements, so the writer
    /// opens one scope whichever reader filled the facts.
    /// </summary>
    public Dictionary<string, TextRange> Positions { get; } = new(StringComparer.Ordinal);
}

public sealed record JpaUniqueConstraintFacts(string? Name, IReadOnlyList<string> ColumnNames)
{
    public IReadOnlyList<string> ColumnNames { get; init; } = [.. ColumnNames.Select(JpaDatabaseNames.Bare).OfType<string>()];
}

/// <summary>A @SequenceGenerator or @TableGenerator, whichever elements the source stated.</summary>
public sealed record JpaGeneratorFacts(
    bool IsTable,
    string Name,
    string? SequenceName = null,
    string? Schema = null,
    int? AllocationSize = null,
    int? InitialValue = null,
    string? Table = null,
    string? PkColumnName = null,
    string? ValueColumnName = null,
    string? PkColumnValue = null);

/// <summary>
/// One @JoinColumn or &lt;join-column&gt;: the three elements the model reads, and the rest
/// as the source spelled them - <paramref name="Unread"/> for the elements the model has no
/// place for (table, columnDefinition), <paramref name="ReadOnlyFlags"/> for insertable =
/// false and updatable = false, which are a loss only where no basic attribute of the
/// class maps the same column (see <see cref="JpaAttributeFacts.ReadOnlyFlags"/>).
/// </summary>
/// <summary>
/// One @JoinColumn or join-column element. <paramref name="Unique"/> is unique = true as
/// the source spelled it: the specification's shortcut for @UniqueConstraint over the
/// column, which the writer reads as that annotation (decision 127).
/// </summary>
public sealed record JpaJoinColumnFacts(
    string? Name,
    string? ReferencedColumnName,
    bool? Nullable,
    bool Unique,
    IReadOnlyList<string> Unread,
    IReadOnlyList<string> ReadOnlyFlags)
{
    public string? Name { get; init; } = JpaDatabaseNames.Bare(Name);

    public string? ReferencedColumnName { get; init; } = JpaDatabaseNames.Bare(ReferencedColumnName);
}

public sealed record JpaJoinTableFacts(
    string? Name,
    string? Schema,
    IReadOnlyList<JpaJoinColumnFacts> JoinColumns,
    IReadOnlyList<JpaJoinColumnFacts> InverseJoinColumns)
{
    public string? Name { get; init; } = JpaDatabaseNames.Bare(Name);

    public string? Schema { get; init; } = JpaDatabaseNames.Bare(Schema);
}

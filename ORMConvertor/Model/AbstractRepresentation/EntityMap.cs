namespace Model.AbstractRepresentation;

public class EntityMap
{
    public required Entity Entity { get; set; }

    public string? Table { get; set; }

    public string? Schema { get; set; }

    /// <summary>
    /// True where <see cref="Table"/> is stated by nobody and was paired with the entity by the
    /// naming rule out of the tables the queries of the conversion name (decision 264). The
    /// mapping of the target states it like any other; a claim that may follow from a stated
    /// mapping only - the type of a parameter (decision 105) - does not follow from it.
    /// </summary>
    public bool TableIsConvention { get; set; }

    /// <summary>
    /// Whether the source states no database types - it maps no class to a table -, so that a
    /// column without one is of a type nobody knows, rather than of the one the source's
    /// framework takes by its own convention.
    /// </summary>
    public bool ColumnTypesAreUnstated { get; set; }

    /// <summary>
    /// The name the source's query language names the entity by where the source states one
    /// other than the class name - JPA's <c>@Entity(name)</c> and the <c>name</c> of an
    /// <c>&lt;entity&gt;</c> of orm.xml -; null where the class name is that name. A query
    /// parser resolves an entity by it as well as by the class name; the builders name the
    /// entity by its class, so it is a fact of the source's reading alone.
    /// </summary>
    public string? QueryName { get; set; }

    public List<PropertyMap> PropertyMaps { get; set; } = [];
    
    public PrimaryKey? PrimaryKey { get; set; }

    /// <summary>
    /// True when the source explicitly states the entity has no key (decision 063) - a
    /// different claim from <see cref="PrimaryKey"/> being null, which only records that
    /// nobody stated one. The model does not validate: it holds this flag next to a filled
    /// key as well, and the completeness gate is what refuses the contradiction.
    /// </summary>
    public bool HasNoKey { get; set; }

    public List<Relation> Relations { get; set; } = [];

    /// <summary>
    /// Unique constraints of the entity (decision 055). A constraint may cover several
    /// columns, so it belongs here rather than on a property map - like <see cref="Relation"/>.
    /// Empty for most entities, which is why it is not required.
    /// </summary>
    public List<UniqueConstraint> UniqueConstraints { get; set; } = [];

    public bool IsJunctionTable { get; set; } = false;

    /// <summary>
    /// A filter the source framework puts on every query over the entity and the
    /// representation does not carry - EF Core's global query filter, stated by
    /// <c>HasQueryFilter</c> or revealed by <c>IgnoreQueryFilters()</c> over the entity
    /// (decision 222), NHibernate's <c>where</c> and <c>&lt;filter&gt;</c> of a class,
    /// Hibernate's <c>@SQLRestriction</c>, <c>@SoftDelete</c> and <c>@Filter</c>, EclipseLink's
    /// <c>@AdditionalCriteria</c> (decision 225) -, as the source shows it; null where none is
    /// known. A fact about the rows, not a condition: the query builder refuses a query over
    /// the entity that does not ignore it.
    /// </summary>
    public string? RowFilter { get; set; }

    /// <summary>
    /// What the source framework reads the rows of the entity from where that is not the table
    /// the map names and the representation does not carry it (decision 230) - the place of a
    /// subclass in a mapped hierarchy, the tables of the subclasses a table-per-class root
    /// unites, NHibernate's <c>&lt;subselect&gt;</c> -, as the source shows it; null where the
    /// entity reads its table. A fact about the rows like <see cref="RowFilter"/>, which no
    /// query lifts: the query builder refuses every query over the entity.
    /// </summary>
    public string? RowSource { get; set; }

    /// <summary>
    /// How the source states that the model of the entity may be completed by a configuration
    /// the input does not hold (decision 251) - EF Core's <c>ApplyConfigurationsFromAssembly</c>
    /// where the input holds no configuration of the entity, an <c>ApplyConfiguration</c> of a
    /// class it does not hold -, as the source shows it; null where nothing says so. What such
    /// a configuration states - the table, a column, a filter, a conversion - may change the
    /// rows, so the query builder refuses every query over the entity, as over
    /// <see cref="RowSource"/>.
    /// </summary>
    public string? ConfigurationOutsideTheInput { get; set; }

    /// <summary>
    /// The members of the class that left the model with the construct that maps them
    /// (decision 177), each with the construct as the source spells it. The entity has no
    /// property of the name any more, and a query of the conversion may still name it: the
    /// query builder refuses a query that does (decision 230).
    /// </summary>
    public Dictionary<string, string> ExcludedMembers { get; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// The relation a member of a unique constraint stands for when the member names a
    /// navigation rather than a property (decision 130): an owning N:1 or 1:1, the only
    /// relations whose foreign key columns lie in this entity's table. Null when the name
    /// is not such a navigation.
    /// </summary>
    public Relation? ForeignKeyNamedBy(string member)
        => Relations.FirstOrDefault(r =>
            r.Role == Enums.RelationRole.Owning
            && r.Cardinality is Enums.Cardinality.ManyToOne or Enums.Cardinality.OneToOne
            && string.Equals(r.SourceNavigationProperty, member, StringComparison.Ordinal));
}

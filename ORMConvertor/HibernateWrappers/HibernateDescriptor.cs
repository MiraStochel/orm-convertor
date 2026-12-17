using AbstractWrappers.Descriptors;
using JakartaPersistence;
using Model;
using Model.QueryInstructions.Conditions;
using Model.AbstractRepresentation.Enums;

namespace HibernateWrappers;

/// <summary>
/// Hibernate ORM as a target (decision 077): the enforced members and the support of the
/// shared Jakarta Persistence layer, the pinned release, and beside the descriptor the
/// profile of the implementation - what the release number cannot say (decision 076).
/// </summary>
public static class HibernateDescriptor
{
    public static TargetFrameworkDescriptor Instance { get; } = new()
    {
        Framework = ORMEnum.Hibernate,
        Ecosystem = Ecosystem.Java,

        // Pinned by decision 013; the canonical table is in docs/architecture.md. The Java
        // test suite of decision 076 binds this value to the dependency of its pom.xml.
        Version = "7.4.5.Final",

        // The database system these artifacts are written for (decision 086); the
        // only dialect this version targets, declared rather than assumed.
        Dialect = DatabaseDialect.SqlServer2022,

        // Hibernate adds no enforced member of its own to the specification's (decision 077).
        EnforcedMembers = JakartaPersistenceDescriptor.EnforcedMembers,
        Support = JakartaPersistenceDescriptor.Support,

        // HQL 7.4 adds WITH and a subquery in from and after join to JPQL (decision 112,
        // verified against this release), and a WITH that names itself, which it writes as
        // a recursive common table expression of SQL Server (decision 113, verified against
        // 7.4.5 over SQL Server: the definition read from from and from join, a counter,
        // a read from a subquery, a recursive definition over an earlier one). It groups by
        // an expression, ranks over a window and joins a list with listagg, which it writes
        // as STRING_AGG (decision 113, verified against 7.4.5 over SQL Server, a window
        // inside a WITH filtered outside it and listagg in a correlated subquery included).
        QuerySupport = JakartaPersistenceDescriptor.QuerySupportWith(
            QueryFeature.IntermediateResult,
            QueryFeature.Recursion,
            QueryFeature.ComputedGrouping,
            QueryFeature.WindowFunction,
            QueryFeature.ListAggregation),

        // The whole vocabulary: the specification's functions, and timestampadd and
        // timestampdiff, which HQL 7.4 writes as DATEADD and as DATEDIFF_BIG over SQL Server -
        // the number of boundaries, as T-SQL counts them (decision 113, verified against
        // 7.4.5 with moments whose count of boundaries and length differ). Not T-SQL's ISNULL,
        // whose value has the type of its first argument (decision 252).
        Functions = QueryFunctionVocabulary.AllBut(QueryFunction.IsNull),
        // Measured by TypedConstantClaimsTest: HQL 7.4 has no literal of a UUID, and its literal of a
        // duration is a count of nanoseconds, not the time of decision 233.
        Constants = ConstantVocabulary.AllBut(ScalarType.Guid, ScalarType.Duration),
        // Measured by NationalConstantClaimsTest (decision 239): HQL 7.4 writes a string literal
        // as '…' also against a @Nationalized attribute, N'…' is a syntax error, sql('N''…''')
        // is refused in a comparison and hibernate.use_nationalized_character_data leaves the
        // literal as it is; a query with a text outside ASCII goes to native SQL.
        NationalStrings = false,
        NativeSqlApi = JakartaPersistenceDescriptor.NativeSqlApi,
    };

    /// <summary>
    /// The JDBC type an attribute of a time of day names with @JdbcType to be read whole
    /// (decision 236): it reads and writes java.time directly instead of through java.sql.Time,
    /// which carries milliseconds (measured against 7.4.5.Final by hibernate/TimeOfDayFractionClaimsTest).
    /// The builder writes it and the reader takes it as stating nothing the model lacks.
    /// </summary>
    public const string WholeTimeOfDayJdbcType = "org.hibernate.type.descriptor.jdbc.LocalTimeJdbcType";

    /// <summary>
    /// Verified in the Hibernate tutorial and the comparison of the Java frameworks: implicit
    /// names follow the JPA-compliant strategy with no physical transformation (Spring Boot's
    /// snake_case is its own doing), and a String is varchar unless @Nationalized says
    /// otherwise. AUTO, and SEQUENCE without a generator, is a sequence named after the table
    /// - not the entity, as the tutorial had it - with a step of 50, measured by the Java
    /// suite's hibernate/KeyGenerationClaimsTest (decision 187).
    /// </summary>
    public static JpaImplementationProfile Profile { get; } = new(
        Implementation: ORMEnum.Hibernate,
        SpecificationLevel: JakartaPersistenceDescriptor.SpecificationLevel,
        AutoStrategy: PrimaryKeyStrategy.Sequence,
        DefaultAllocationSize: 50,
        DefaultSequenceName: "{0}_SEQ",
        NamingStrategy: "ImplicitNamingStrategyJpaCompliantImpl, PhysicalNamingStrategyStandardImpl",
        NationalizedByDefault: false,
        UppercaseImplicitNames: false,
        VendorAnnotationPackage: "org.hibernate.annotations",

        // fetch = LAZY on a reference does what it says here: the proxy is a subclass and
        // needs nothing of the consumer project (decision 080).
        LazyReferenceNeedsWeaving: false,

        // The counter table of a TABLE generator stays unstated because no run of ours has
        // measured what Hibernate 7.4.5 creates for it; what the tutorial measured was AUTO,
        // and AUTO is a sequence here. An unmeasured default is not ours to write down
        // (decision 080), so a TABLE generator without parameters keeps the target's own.
        DefaultCounterTable: null,

        // Measured against 7.4.5.Final when the escape path was written (decision 113): a
        // List bound to ?1 of a native query is expanded into the list IN (?1) ranges over,
        // and a position named twice binds one value twice.
        NativeQueryExpandsCollection: true,

        // Measured against 7.4.5.Final (decision 217, the Java suite's
        // hibernate/NativeSqlReadingClaimsTest): the reading of a native query's text does not
        // know the square brackets of T-SQL, so inside [..] a ? is a parameter, :name a named
        // one, a backslash is swallowed with the next character passed as text, and an
        // apostrophe or a quote opens a literal in which a later parameter is not found. A
        // backslash before each of the five passes it as text, beside bound parameters too,
        // and the name reaches the database as the source wrote it.
        NativeSqlReadsInIdentifiers: "?:\\'\"",
        NativeSqlIdentifierEscape: '\\',

        // Measured against 7.4.5.Final by the first run of the FIBEN catalog (decision 149):
        // "join POSTALADDRESS oPostalAddress" beside the joined entity ADDRESS, whose column
        // POSTALADDRESS holds the key, joined that column, and every path through the alias
        // failed ("Terminal path 'POSTALADDRESS' has no attribute 'POSTALADDRESSID'"). The
        // fully qualified class name resolves as the entity, so the builder writes it where
        // an attribute of a joined entity shadows the name.
        ResolvesNamesAsAttributesBeforeEntities: true,

        // Measured against 7.4.5.Final over SQL Server (decision 139): a database hint added
        // to the query object closes the SQL with OPTION (MAXRECURSION n), and the database
        // stops the walk at that level, or lets it run on with zero.
        RecursionLimitCall: ".unwrap(org.hibernate.query.Query.class).addQueryHint(\"MAXRECURSION {0}\")",

        // Measured against 7.4.5.Final with every identifier of the JPQL grammar and the
        // keywords of HQL as an entity name - at the head of a from clause, as the target of
        // an inner and a left entity join and in a subquery: the parser takes every one of
        // them for a name but the three literals, which it refuses wherever they stand.
        EntityNamesRefused: new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "true", "false", "null" },

        // Measured against 7.4.5.Final over SQL Server (decision 161, hibernate/AverageClaimsTest):
        // avg(x) is a Double, over a whole number avg(cast(x as float(53))), which does not cut
        // the quotient off as SQL does. cast(… as Integer) and Long cut it off again; a decimal
        // takes its precision and scale - BigDecimal alone is numeric(38,2), which rounds the
        // average -, over a window and inside with as well. A decimal literal converted into
        // BigDecimal of its own precision and scale makes the arithmetic over it a BigDecimal,
        // where HQL reads the bare literal as a Double (decision 260,
        // hibernate/DecimalLiteralClaimsTest).
        NumberCasts: new JpaNumberCasts("Integer", "Long", "BigDecimal({0},{1})"),

        // Measured against 7.4.5.Final by the experiment run of 2026-10-24 (decisions 179 and
        // 180) and pinned by hibernate/BinaryVersionClaimsTest and hibernate/FullJoinClaimsTest:
        // a unit with @Version over byte[] deploys, and HQL reads "full join".
        RefusesBinaryVersion: false,
        RefusesFullJoin: false,

        // Measured against 7.4.5.Final by hibernate/CrossJoinClaimsTest (decision 196): an
        // entity join written after a comma-separated range variable belongs to that range
        // variable, and a condition naming another root is refused with "SqmQualifiedJoin
        // predicate referred to SqmRoot … other than the join's root"; the same join written
        // before the comma, or naming the range variable itself, is read. So the JPQL builder
        // sends a query whose entity join names a root the comma has left behind to native SQL.
        JoinBindsToTheLastRangeVariable: true,

        // Measured against 7.4.5.Final over SQL Server by hibernate/EntityResultClaimsTest
        // (decisions 227 and 229): a result of one entity holds each entity once, whatever
        // repeated its row, and a native query handed the entity class holds it row by row.
        // So the parser reads such a source as select distinct, and the builder sends a
        // query that has to keep the repeated rows of one whole entity to native SQL.
        HandsAnEntityOverOncePerResult: true,

        // Measured against 7.4.5.Final by hibernate/TemporalConstantClaimsTest (decision 235):
        // the JDBC escapes go through the types of java.sql in the zone of the JVM - under
        // Europe/Prague {ts '2025-03-30 02:30:00'} is written 03:30 and an offset escape as the
        // local time without its offset -, {ts} is typed datetimeoffset and cut to six digits,
        // {t} loses its fraction. cast('…' as LocalDateTime) and its kin reach SQL Server as
        // cast('…' as datetime2(7)), date, time and datetimeoffset(7) with the text unchanged.
        TemporalCasts: new JpaTemporalCasts("LocalDateTime", "LocalDate", "LocalTime", "OffsetDateTime"),

        // Measured against 7.4.5.Final with mssql-jdbc 13.4.0 by hibernate/TimeOfDayFractionClaimsTest
        // and hibernate/MomentClaimsTest (decisions 236 and 237): a LocalTime passed to setParameter
        // is a datetime under the driver's default, which SQL Server refuses to compare with time(7),
        // and is cut to milliseconds with sendTimeAsDatetime off; a LocalDateTime goes through
        // java.sql.Timestamp in the zone of the JVM, so a moment in the hour Europe/Prague skips is
        // moved by an hour (hibernate.type.java_time_use_direct_jdbc mends that in JPQL only, not in
        // native SQL); an OffsetDateTime before 1582-10-15 goes through the Julian calendar. The conversion of the
        // ISO text in the query compares each whole. A LocalDate binds exactly. A time of day
        // projected by native SQL comes through java.sql.Time, at milliseconds. No name of HQL
        // converts into datetime, and sql('cast(? as datetime)', :p) is refused in a comparison, so
        // DatetimeCast stays null.
        TemporalParametersAsText: new HashSet<ScalarType> { ScalarType.TimeOfDay, ScalarType.DateTime, ScalarType.DateTimeOffset },
        NativeSqlReadsTimeOfDayAtMilliseconds: true);
}

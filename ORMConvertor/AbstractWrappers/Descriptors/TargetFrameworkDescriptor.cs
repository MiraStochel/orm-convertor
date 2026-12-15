using Model;
using Model.AbstractRepresentation;
using Model.AbstractRepresentation.Enums;
using Model.QueryInstructions.Conditions;

namespace AbstractWrappers.Descriptors;

/// <summary>
/// Single place stating what a target framework requires, can express, and adds to the
/// generated artifact. Consumed by builders during generation, by orchestration before
/// generation to assemble the catalog demand, and by diagnostics to report facts that
/// did not survive the translation.
/// </summary>
public sealed class TargetFrameworkDescriptor
{
    private readonly IReadOnlyDictionary<MappingFactCategory, FactSupport> support =
        new Dictionary<MappingFactCategory, FactSupport>();

    public required ORMEnum Framework { get; init; }

    /// <summary>
    /// The ecosystem this framework's artifacts belong to (decision 090) - the fact of the
    /// same shape as <see cref="Dialect"/>, declared once per framework rather than derived
    /// from a list somewhere else. Nothing in the translation path branches on it: the pivot
    /// is ecosystem-neutral by design (S1) and a builder knows its own language without
    /// asking. What reads it is the verification of F10, which counts translations across
    /// the boundary between the two ecosystems and cannot count a boundary nobody states.
    ///
    /// Declared rather than inferred from the artifacts a framework emits, because the
    /// inference would be a claim about output where the criterion makes a claim about the
    /// framework - and a framework emitting nothing at all would have no ecosystem.
    /// </summary>
    public required Ecosystem Ecosystem { get; init; }

    private readonly string version = "";

    /// <summary>
    /// The framework release everything else in this descriptor - and every generated
    /// artifact - is valid against (decision 013). The pinned set lives canonically in
    /// docs/architecture.md; a conversion has no way to choose another release yet, so
    /// this value always applies, and the run record (S6) reports the version from here,
    /// so it cannot claim anything the generator did not.
    /// </summary>
    public required string Version
    {
        get => version;
        init
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            version = value;
        }
    }

    /// <summary>
    /// The database system the generated artifacts of this framework are written for
    /// (decision 086) - the fact of the same shape as <see cref="Version"/>, which decision
    /// 019 sent here rather than into the type model. It selects the spelling of a literal
    /// column type where the framework's own type vocabulary cannot carry the claim, and
    /// the run record reports it from here (S6), so the record cannot name a system the
    /// generator did not write for.
    ///
    /// Stated per framework rather than once for the tool because a target framework does
    /// not support every database system - NHibernate registers a finite list of dialects,
    /// EclipseLink a finite list of platforms. That all six descriptors name the same value
    /// today is a fact about today, held by a test rather than by the type.
    /// </summary>
    public required DatabaseDialect Dialect { get; init; }

    private readonly IReadOnlyList<EnforcedMember> enforcedMembers = [];

    /// <summary>
    /// Members the builder adds on top of the domain. Empty for frameworks that impose
    /// nothing, which is a statement in itself rather than an omission.
    /// </summary>
    public IReadOnlyList<EnforcedMember> EnforcedMembers
    {
        get => enforcedMembers;
        init
        {
            ArgumentNullException.ThrowIfNull(value);

            foreach (var member in value)
            {
                member.Validate();
            }

            enforcedMembers = value;
        }
    }

    /// <summary>
    /// Support level for every category. Completeness is enforced here so that adding a
    /// category fails loudly on every descriptor instead of defaulting silently.
    /// </summary>
    public required IReadOnlyDictionary<MappingFactCategory, FactSupport> Support
    {
        get => support;
        init
        {
            ArgumentNullException.ThrowIfNull(value);

            var missing = Enum.GetValues<MappingFactCategory>()
                .Where(category => !value.ContainsKey(category))
                .ToList();

            if (missing.Count > 0)
            {
                throw new ArgumentException(
                    $"Descriptor is missing a support level for: {string.Join(", ", missing)}.",
                    nameof(Support));
            }

            support = value;
        }
    }

    public FactSupport SupportOf(MappingFactCategory category) => support[category];

    private readonly IReadOnlyDictionary<QueryFeature, FactSupport> querySupport =
        new Dictionary<QueryFeature, FactSupport>();

    /// <summary>
    /// Support level for every query feature (decision 022). Completeness is enforced the
    /// same way as for mapping facts, so adding a feature fails loudly on every descriptor
    /// instead of defaulting to silence — which is exactly what a capability report must
    /// never do.
    /// </summary>
    public required IReadOnlyDictionary<QueryFeature, FactSupport> QuerySupport
    {
        get => querySupport;
        init
        {
            ArgumentNullException.ThrowIfNull(value);

            var missing = Enum.GetValues<QueryFeature>()
                .Where(feature => !value.ContainsKey(feature))
                .ToList();

            if (missing.Count > 0)
            {
                throw new ArgumentException(
                    $"Descriptor is missing a support level for: {string.Join(", ", missing)}.",
                    nameof(QuerySupport));
            }

            querySupport = value;
        }
    }

    public FactSupport SupportOf(QueryFeature feature) => querySupport[feature];

    /// <summary>
    /// The scalar functions of the expression vocabulary the target's query language speaks
    /// (decision 107) - the check of rule Q14 at a finer grain than <see cref="QuerySupport"/>,
    /// because the spelling of a scalar function is the first place where the six targets
    /// part company inside one category. A set rather than a table with enforced
    /// completeness, because here silence is the safe side: a function a descriptor leaves
    /// out is refused by the builder template with a record naming it and the target, never
    /// emitted under a name the target does not have.
    /// </summary>
    public IReadOnlySet<QueryFunction> Functions { get; init; } = new HashSet<QueryFunction>();

    public bool Speaks(QueryFunction function) => Functions.Contains(function);

    /// <summary>
    /// The scalars whose constant the target's query language writes as a literal (decision
    /// 233) - the same check as <see cref="Functions"/> for the one leaf of the vocabulary that
    /// is not a column: a moment with an offset, a GUID or a duration has a literal in some
    /// query languages and none in others, measured against the pinned release. Silence is
    /// the safe side here too: a query with a constant of a scalar left out goes to native SQL,
    /// or is refused where the framework has no API for that.
    /// </summary>
    public IReadOnlySet<ScalarType> Constants { get; init; } = new HashSet<ScalarType>();

    public bool WritesConstantOf(ScalarType scalar) => Constants.Contains(scalar);

    /// <summary>
    /// Whether the target's query language delivers a string constant with a character outside
    /// ASCII to SQL Server whole (decision 239): it writes the national literal, or binds the
    /// constant, where a run measured that it does. Where it hands the constant over as
    /// <c>'…'</c> without N and has no national form - NHibernate 5.7.0's HQL, Hibernate 7.4.5's
    /// JPQL, measured by <c>Combined/NationalConstantTest</c> and
    /// <c>hibernate/NationalConstantClaimsTest</c> - the server reads it in the code page of
    /// the database and may lose the character, so the query goes to native SQL, which writes
    /// <c>N'…'</c>. True by default: the T-SQL of Dapper and MyBatis writes the national literal
    /// itself (<see cref="NationalText"/>).
    /// </summary>
    public bool NationalStrings { get; init; } = true;

    /// <summary>
    /// Whether the query language of the framework writes a slice that takes the rows tying
    /// with its last one (decision 244): T-SQL's <c>TOP (n) WITH TIES</c>, which Dapper and
    /// MyBatis write. False by default: a target without the form writes such a query in
    /// native SQL.
    /// </summary>
    public bool SlicesWithTies { get; init; }

    /// <summary>
    /// Whether the framework hands a value whose result column is fixed-width text - a
    /// <c>CHAR(n)</c> or <c>NCHAR(n)</c> column, a MIN, MAX, COALESCE or CASE over one -
    /// over without its trailing characters up to U+0020, where a run measured that it does
    /// (decision 169). The value of the model is the padded one SQL returns, so the builder
    /// template writes such a projection as a concatenation with empty text, which reaches
    /// the framework as variable-width text and keeps the padding. EclipseLink 5.0.0 trims
    /// under its default session; the other five hand the value over as it is.
    /// </summary>
    public bool TrimsFixedWidthOnRead { get; init; }

    /// <summary>
    /// The framework's own API for a query written whole in the SQL of <see cref="Dialect"/>,
    /// on which its query builder falls back where the query language does not speak a
    /// construct of the query (decision 113) - named, so that the record of the fallback says
    /// what the artifact calls. Null for a framework whose query language is that SQL itself
    /// (Dapper, MyBatis): there is nothing to fall back from, and a construct its writer does
    /// not take is a refusal. Declared beside <see cref="QuerySupport"/> and
    /// <see cref="Functions"/> because it decides what their silence means: with an API here
    /// a construct the declaration leaves out is written in native SQL, without one it is
    /// refused.
    /// </summary>
    public string? NativeSqlApi { get; init; }

    /// <summary>
    /// How deep a chain of operations, CASEs, negations and set operations the target's own
    /// query parser is held to, where it overflows the stack of a default thread below the cap
    /// of decision 191 (decision 192): the depth of the model, counted as <see cref="ModelDepth"/>
    /// counts it. A deeper query is a construct the language does not speak, so it goes out in
    /// native SQL where <see cref="NativeSqlApi"/> names an API. Null where no such limit was
    /// measured under the cap.
    /// </summary>
    public int? ChainDepth { get; init; }

    /// <summary>
    /// Enforced members applying to a given entity map.
    /// </summary>
    public IEnumerable<EnforcedMember> EnforcedMembersFor(EntityMap entityMap)
    {
        ArgumentNullException.ThrowIfNull(entityMap);

        return EnforcedMembers.Where(member => Applies(member.Condition, entityMap));
    }

    private static bool Applies(EnforcedMemberCondition condition, EntityMap entityMap) => condition switch
    {
        EnforcedMemberCondition.Always => true,
        EnforcedMemberCondition.CompositePrimaryKey => entityMap.PrimaryKey is { Parts.Count: > 1 },
        EnforcedMemberCondition.NoPrimaryKey => entityMap.PrimaryKey is null,
        _ => throw new ArgumentOutOfRangeException(nameof(condition), condition, null),
    };
}
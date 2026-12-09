using AbstractWrappers;
using AbstractWrappers.Diagnostics;
using DatabaseCatalog;
using Model;

namespace ORMConvertorAPI.Dtos;

/// <summary>
/// The answer of a conversion: the generated artifacts, the diagnostic records, the ledger
/// of mapping facts, and the record of the run (S6) - its identifier, the versions of the
/// tool and of both frameworks, the dialects, the state of the catalog and the limits of
/// the instance.
/// </summary>
/// <param name="RunId">Identifier of the conversion run (S6), fresh on every call.</param>
/// <param name="ToolVersion">Version of ORMConvertor itself, read from the assembly. S6
/// asks the run record to carry versions and S2 makes determinism conditional on the
/// version of the tool, so the record names the tool alongside both frameworks.</param>
/// <param name="SourceFramework">The framework the input was read as, as the number of its
/// enum - the <c>sourceOrm</c> of the request.</param>
/// <param name="SourceFrameworkVersion">Framework release the source was read against,
/// from the source framework's descriptor (decision 013).</param>
/// <param name="TargetFramework">The framework the artifacts are written for, as the number
/// of its enum - the <c>targetOrm</c> of the request.</param>
/// <param name="TargetFrameworkVersion">Framework release the artifacts are valid
/// against, from the target framework's descriptor (decision 013).</param>
/// <param name="TargetDatabaseDialect">Database system the artifacts are written for,
/// from the target framework's descriptor (decision 086). It is what the literal column
/// types in the output hold against, and until now the caller had to assume it.</param>
/// <param name="DeclaredSourceDialect">What the source declared about the dialect of its
/// own literal SQL (decision 088), or null where it declared nothing. The two are different
/// facts - read as T-SQL because the source said so, read as T-SQL because nobody said
/// anything - and the run record is where they are told apart (S6).</param>
/// <param name="CatalogState">State of the catalog connection during the run - the
/// completion phase over the target's demand and the one over the queries' (decisions 015
/// and 105), as one state. The connection lives in server configuration and the interface
/// only shows its state (decision 030), so this field is how a user learns whether the
/// translation had the catalog at all.</param>
/// <param name="CatalogReadMilliseconds">Duration of the catalog reads - both phases
/// together (decisions 015 and 105) - reported separately from translation time (S3); null
/// when neither had anything to do.</param>
/// <param name="MaxNestingDepth">How deep this instance let the parsers read, or 0 where
/// the operator switched the cap off (decision 092). It stands beside the tool version for
/// the same reason that one does: S2 promises determinism for the same version of the tool,
/// and a movable cap is the second thing the answer depends on.</param>
/// <param name="MaxQueryTextLength">How many characters the text of one query was allowed on
/// this instance, or 0 where the operator switched the cap off (decision 194); beside
/// <paramref name="MaxNestingDepth"/> for the same reason.</param>
/// <param name="Sources">The generated artifacts. Each carries the entity it was generated
/// for and the input units that declared it, or the one unit a query came from (decision
/// 124) - the pairing of output with input is the server's statement, not a client's
/// reading of names.</param>
/// <param name="Records">The diagnostic records of the run: what did not travel as the
/// source stated it - a failure, a loss, a convention, a value the catalog supplied -, each
/// with its kind, the entity and property or the query concerned, and the reason.</param>
/// <param name="Facts">One row per mapping fact the representation held at generation time:
/// entity, property, category, value, where it came from (a unit, the catalog, the build)
/// and what became of it (carried, dropped, nothing generated) - decision 124. The
/// complement of <paramref name="Records"/>, which speak only about what did not travel.</param>
public record ConvertResponse(
    Guid RunId,
    string ToolVersion,
    ORMEnum SourceFramework,
    string SourceFrameworkVersion,
    ORMEnum TargetFramework,
    string TargetFrameworkVersion,
    DatabaseDialect TargetDatabaseDialect,
    List<ConversionSource> Sources,
    List<ConversionRecord> Records,
    List<ConversionFact> Facts,
    CatalogConnectionState CatalogState,
    double? CatalogReadMilliseconds = null,
    SourceSqlDialect? DeclaredSourceDialect = null,
    int MaxNestingDepth = ParseLimits.DefaultMaxNestingDepth,
    int MaxQueryTextLength = ParseLimits.DefaultMaxQueryTextLength);

using Model;

namespace ORMConvertorAPI.Dtos.Advisor;

/// <summary>
/// Minimal payload for kicking off an advisor optimization run.
/// </summary>
/// <param name="SourceOrm">The framework the entities and the queries are written for, as
/// the number of its enum.</param>
/// <param name="Entities">The units every query shares: the entity classes and their
/// mapping. They are converted with each query.</param>
/// <param name="Queries">The queries of the workload, at least one, each with its weight.</param>
/// <param name="MaxMemoryBytes">The memory budget of the selection in bytes, held against the
/// bytes one execution allocated. Zero or less means no budget.</param>
/// <param name="MaxFrameworksToSelect">The largest number of frameworks the selection may
/// use together.</param>
/// <param name="TargetFrameworks">The candidate frameworks, as numbers of the enum. Omitted
/// or empty, the candidates are the frameworks the Advisor measures - Dapper and EF Core; a
/// framework it does not measure is left out, and a request left with no candidate is
/// refused.</param>
public record AdvisorRunRequest(
    ORMEnum SourceOrm,
    IReadOnlyList<ConversionSource> Entities,
    IReadOnlyList<AdvisorRunQuery> Queries,
    long MaxMemoryBytes,
    int MaxFrameworksToSelect,
    IReadOnlyList<ORMEnum>? TargetFrameworks = null
);

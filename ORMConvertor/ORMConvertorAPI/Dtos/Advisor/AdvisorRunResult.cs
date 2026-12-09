using Model;

namespace ORMConvertorAPI.Dtos.Advisor;

/// <summary>
/// Advisor response containing the recommended framework selection, the collected
/// benchmark measurements for each query/framework pair, and the translations those
/// measurements were taken of (decision 059).
/// </summary>
/// <param name="SelectedFrameworks">The frameworks the selection uses, as numbers of the
/// enum.</param>
/// <param name="QueryAssignments">The framework every query is assigned to, keyed by the
/// identifier of the query.</param>
/// <param name="Measurements">The measurement of every query in every candidate framework,
/// keyed by the identifier of the query and then by the framework.</param>
/// <param name="Translations">The artifacts the run compiled and measured, keyed by the
/// framework - every candidate, not only the selected ones.</param>
/// <param name="Policy">The iteration policy the run measured under.</param>
public record AdvisorRunResult(
    IReadOnlyList<ORMEnum> SelectedFrameworks,
    IReadOnlyDictionary<string, ORMEnum> QueryAssignments,
    IReadOnlyDictionary<string, IReadOnlyDictionary<ORMEnum, BenchmarkMeasurementDto>> Measurements,
    IReadOnlyDictionary<ORMEnum, AdvisorTranslationsDto> Translations,
    BenchmarkPolicyDto Policy
);

/// <summary>
/// The iteration policy the run measured under (decisions 145 and 165), for the record of the
/// run: the values are constants of the methodology, not of the request; the time limit of one
/// execution among them (decision 146).
/// </summary>
/// <param name="WarmupIterations">The executions of a cell that run before the measured
/// ones and are left out.</param>
/// <param name="MinIterations">The fewest measured executions of a cell.</param>
/// <param name="TargetMilliseconds">The accumulated time the measured loop of a cell runs
/// to, in milliseconds.</param>
/// <param name="ExecutionTimeoutSeconds">The time limit of one execution, in seconds.</param>
public sealed record BenchmarkPolicyDto(
    int WarmupIterations,
    int MinIterations,
    double TargetMilliseconds,
    int ExecutionTimeoutSeconds);

/// <summary>
/// One framework's translated artifacts exactly as the run compiled and measured them
/// (decision 059): the entity artifacts once - each query's conversion of the same entity
/// inputs emits the same ones - and each query's own artifacts under the id the
/// measurements use. Keyed like <c>Measurements</c>: every candidate framework, not only
/// the selected ones.
/// </summary>
/// <param name="Entities">The entity artifacts of the framework, once for the whole run.</param>
/// <param name="Queries">The artifacts of every query, keyed by the identifier of the
/// query.</param>
public sealed record AdvisorTranslationsDto(
    IReadOnlyList<ConversionSource> Entities,
    IReadOnlyDictionary<string, IReadOnlyList<ConversionSource>> Queries
);

/// <summary>
/// One measured cell (decision 145): the median time of one execution, the mean bytes one
/// execution allocated, and the warm-up and measured executions behind them.
/// </summary>
/// <param name="MedianDurationMilliseconds">The median time of one execution, in
/// milliseconds.</param>
/// <param name="AllocatedBytes">The mean of the bytes one execution allocated.</param>
/// <param name="WarmupIterations">The executions that ran before the measured ones.</param>
/// <param name="Iterations">The measured executions the median and the mean are over.</param>
public sealed record BenchmarkMeasurementDto(
    double MedianDurationMilliseconds,
    long AllocatedBytes,
    int WarmupIterations,
    int Iterations);

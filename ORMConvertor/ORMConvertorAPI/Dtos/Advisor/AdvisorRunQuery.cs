using Model;

namespace ORMConvertorAPI.Dtos.Advisor;

/// <summary>
/// Represents a single query participating in an advisor run.
/// </summary>
/// <param name="Id">The identifier of the query, chosen by the client and unique within the
/// request. The answer keys the query's assignment, measurements and translations by it.</param>
/// <param name="Query">The query as one input unit in the source framework: its content
/// type and its content, which may not be blank.</param>
/// <param name="Weight">How much the query weighs in the workload - its relative frequency.
/// A value below 1 counts as 1.</param>
public record AdvisorRunQuery(
    string Id,
    ConversionSource Query,
    int Weight
);

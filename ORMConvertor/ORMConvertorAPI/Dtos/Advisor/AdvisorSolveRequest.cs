namespace ORMConvertorAPI.Dtos.Advisor;

/// <summary>
/// The input of the ILP model alone, with the measurements given rather than taken: for Q
/// queries and F frameworks, the cost and the memory of every pair, the weight of every
/// query and the two constraints of the selection.
/// </summary>
/// <param name="Memory">The memory one execution allocates, per query and framework: a flat
/// array of Q*F values, the pair of query q and framework f at index q*F + f.</param>
/// <param name="Cost">The runtime cost, per query and framework: a flat array of Q*F values
/// in the same order as <c>memory</c>.</param>
/// <param name="Z">The weight of every query: Q values.</param>
/// <param name="MEM">The memory budget of the selection.</param>
/// <param name="N">The largest number of frameworks the selection may use.</param>
/// <param name="Q">The number of queries.</param>
/// <param name="F">The number of frameworks.</param>
public record AdvisorSolveRequest(
    long[] Memory, // flat array Q*F
    double[] Cost, // flat array Q*F
    int[] Z, // length Q
    long MEM,
    int N,
    int Q,
    int F
);

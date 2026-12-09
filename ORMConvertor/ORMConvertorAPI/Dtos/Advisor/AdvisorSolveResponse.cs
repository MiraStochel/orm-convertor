namespace ORMConvertorAPI.Dtos.Advisor;

/// <summary>What the ILP solver answered.</summary>
/// <param name="Status">The status of the solver: 0 on success, negative on an error.</param>
/// <param name="Objective">The best combined runtime the solver found.</param>
/// <param name="Selected">Which frameworks the selection uses: F values, non-zero at the
/// index of a selected framework.</param>
/// <param name="Assignment">The framework every query is assigned to: Q values, each the
/// index of a framework.</param>
public record AdvisorSolveResponse(
    int Status,
    int Objective,
    int[] Selected,
    int[] Assignment
);

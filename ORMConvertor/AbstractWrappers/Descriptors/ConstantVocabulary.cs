using Model.AbstractRepresentation.Enums;

namespace AbstractWrappers.Descriptors;

/// <summary>
/// Every scalar of the model, for a descriptor whose query language writes a constant of
/// each (decision 233), and the scalars less what a descriptor leaves out. Which constants a
/// query language writes is a fact about it, held by the claims tests of the framework and
/// not by the type: a seventh framework states its set here, and the gate of the builder
/// template sends a query with a constant of the rest to native SQL, or refuses it where the
/// framework has no API for that, without anything in <c>AbstractWrappers</c> changing (S1).
/// </summary>
public static class ConstantVocabulary
{
    public static IReadOnlySet<ScalarType> All { get; } = Enum.GetValues<ScalarType>().ToHashSet();

    /// <summary>The scalars without those named, for which the query language has no literal.</summary>
    public static IReadOnlySet<ScalarType> AllBut(params ScalarType[] unwritten)
        => All.Except(unwritten).ToHashSet();
}

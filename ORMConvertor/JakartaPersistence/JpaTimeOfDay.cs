using AbstractWrappers;
using Common.Naming;
using Model.AbstractRepresentation.Enums;
using Model.QueryInstructions.Conditions;

namespace JakartaPersistence;

/// <summary>
/// What the two JPA query builders - JPQL and native SQL (decision 113) - do alike with a time
/// of day whose fraction an implementation does not carry whole (decision 236): a parameter
/// it binds at milliseconds or as a datetime is bound as its ISO text and converted in the
/// query, a collection of such values has no spelling, and a value it reads at milliseconds
/// in the select list is recorded as a loss of the fraction.
/// </summary>
internal static class JpaTimeOfDay
{
    /// <summary>Whether the parameter is bound as the ISO text of its value (<see cref="JpaImplementationProfile.BindsTimeOfDayAtMilliseconds"/>).</summary>
    public static bool BoundAsText(JpaImplementationProfile profile, QueryParameter parameter)
        => profile.BindsTimeOfDayAtMilliseconds && parameter is { Type: ScalarType.TimeOfDay, IsCollection: false };

    /// <summary>
    /// Whether a parameter as the query names it - without the scalar the gate resolved - is
    /// one of the resolved parameters bound as text: a parameter is one value under one name,
    /// so the name decides.
    /// </summary>
    public static bool BoundAsText(JpaImplementationProfile profile, IEnumerable<QueryParameter> resolved, QueryParameter named)
    {
        var identifier = QueryParameterNaming.IdentifierFor(named);
        return resolved.Any(p => BoundAsText(profile, p) && QueryParameterNaming.IdentifierFor(p) == identifier);
    }

    /// <summary>
    /// The value setParameter binds for the variable: the variable itself, or its ISO text.
    /// LocalTime.toString writes the ISO form (HH:mm, HH:mm:ss or with a fraction of three,
    /// six or nine digits), which time reads under every language of the connection.
    /// </summary>
    public static string BoundValue(JpaImplementationProfile profile, QueryParameter parameter, string variable)
        => BoundAsText(profile, parameter) ? $"{variable}.toString()" : variable;

    /// <summary>
    /// The reason a query with a collection of times of day is refused, or null: the elements
    /// would be bound as the implementation binds a time of day, and no conversion stands in
    /// IN's place for the whole list.
    /// </summary>
    public static string? RefusedCollection(JpaImplementationProfile profile, IEnumerable<QueryParameter> parameters)
        => profile.BindsTimeOfDayAtMilliseconds
           && parameters.FirstOrDefault(p => p is { Type: ScalarType.TimeOfDay, IsCollection: true }) is { } collection
            ? $"{profile.Implementation} binds a time of day as a datetime, which SQL Server does not compare with a time, or cut to milliseconds, and the collection parameter '{QueryParameterNaming.IdentifierFor(collection)}' has no conversion of its text in the place of IN's list; no artifact was generated."
            : null;

    /// <summary>The loss of the fraction of a time of day the implementation returns at milliseconds, or null where the result has none.</summary>
    public static string? ProjectedAtMilliseconds(IEnumerable<ResultColumn> columns, Func<QueryOperand?, bool> readAtMilliseconds, string how)
        => columns.FirstOrDefault(c => c.Scalar == ScalarType.TimeOfDay && readAtMilliseconds(c.Operand)) is { } column
            ? $"{how} returns the time of day{(column.Name is { } name ? $" '{name}'" : string.Empty)} through java.sql.Time, at milliseconds: a fraction of a second finer than that is lost."
            : null;

    /// <summary>Whether a coalesce stands anywhere in the operand.</summary>
    public static bool HoldsCoalesce(QueryOperand? operand)
        => operand?.Expression is { } expression
           && (expression.Function == QueryFunction.Coalesce
               || HoldsCoalesce(expression.Left)
               || HoldsCoalesce(expression.Right)
               || HoldsCoalesce(expression.Else)
               || HoldsCoalesce(expression.Argument)
               || (expression.Arguments?.Any(HoldsCoalesce) ?? false)
               || (expression.Branches?.Any(b => HoldsCoalesce(b.Then)) ?? false));
}

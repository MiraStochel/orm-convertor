using AbstractWrappers;
using Common.Naming;
using Model.AbstractRepresentation.Enums;
using Model.QueryInstructions.Conditions;

namespace JakartaPersistence;

/// <summary>
/// What the two JPA query builders - JPQL and native SQL (decision 113) - do alike with a
/// temporal value an implementation does not bind or read exactly (decisions 236 and 237): a
/// parameter it binds inexactly is bound as its ISO text and converted in the query, a moment
/// compared with a datetime column is converted into a datetime, a collection that neither
/// can reach is refused, and a time of day it reads at milliseconds in the select list is
/// recorded as a loss of the fraction.
/// </summary>
internal static class JpaTemporalParameters
{
    /// <summary>Whether the parameter is bound as the ISO text of its value (<see cref="JpaImplementationProfile.TemporalParametersAsText"/>).</summary>
    public static bool BoundAsText(JpaImplementationProfile profile, QueryParameter parameter)
        => !parameter.IsCollection && parameter.Type is { } scalar && profile.TemporalParametersAsText?.Contains(scalar) == true;

    /// <summary>
    /// The value setParameter binds for the variable: the variable itself, or its ISO text by
    /// the formatter of java.time that always writes the seconds, qualified so that the artifact asks for no import - SQL Server reads
    /// <c>2025-03-30T02:30</c> as no datetime2, and reads every form the formatters write, a
    /// fraction of up to nine digits included, under every language of the connection. A
    /// parameter the query tests for NULL (decision 241) the caller may leave out, and a formatter
    /// throws on a null, so its null is bound as a null text, which the conversion turns into a
    /// null of the type (hibernate/MomentClaimsTest, decision 241).
    /// </summary>
    public static string BoundValue(JpaImplementationProfile profile, QueryParameter parameter, string variable)
    {
        if (!BoundAsText(profile, parameter))
        {
            return variable;
        }

        var text = parameter.Type switch
        {
            ScalarType.TimeOfDay => $"java.time.format.DateTimeFormatter.ISO_LOCAL_TIME.format({variable})",
            ScalarType.DateTimeOffset => $"java.time.format.DateTimeFormatter.ISO_OFFSET_DATE_TIME.format({variable})",
            _ => $"java.time.format.DateTimeFormatter.ISO_LOCAL_DATE_TIME.format({variable})",
        };

        return parameter.MayBeNull ? $"{variable} == null ? null : {text}" : text;
    }

    /// <summary>
    /// The native placeholder of a scalar parameter: as it is, converted from its text into
    /// the type of SQL Server that holds it whole, and against a datetime column converted
    /// into a datetime - through a datetime2 where the text may carry more than three digits
    /// of the fraction, which a datetime does not read from a string.
    /// </summary>
    public static string NativePlaceholder(JpaImplementationProfile profile, QueryParameter parameter, string placeholder, DatetimeComparison datetime)
    {
        var text = BoundAsText(profile, parameter);
        if (datetime == DatetimeComparison.Datetime)
        {
            return text ? $"cast(cast({placeholder} as datetime2) as datetime)" : $"cast({placeholder} as datetime)";
        }

        return !text ? placeholder : parameter.Type switch
        {
            ScalarType.TimeOfDay => $"cast({placeholder} as time)",
            ScalarType.DateTimeOffset => $"cast({placeholder} as datetimeoffset)",
            _ => $"cast({placeholder} as datetime2)",
        };
    }

    /// <summary>
    /// The reason a query with a parameter no spelling of the target reaches is refused, or
    /// null: a collection of times of day the implementation binds inexactly - no conversion
    /// stands in IN's place for the whole list, and the elements would be bound as a datetime
    /// or cut to milliseconds -, a collection of moments against a datetime column, and a
    /// moment that stands against a datetime and another moment at once, which one binding
    /// cannot answer.
    /// </summary>
    public static string? Refused(JpaImplementationProfile profile, IEnumerable<QueryParameter> parameters, Func<QueryParameter, DatetimeComparison> datetime)
    {
        foreach (var parameter in parameters)
        {
            var name = QueryParameterNaming.IdentifierFor(parameter);
            if (parameter is { IsCollection: true, Type: ScalarType.TimeOfDay } && profile.TemporalParametersAsText?.Contains(ScalarType.TimeOfDay) == true)
            {
                return $"{profile.Implementation} binds a time of day as a datetime, which SQL Server does not compare with a time, or cut to milliseconds, and the collection parameter '{name}' has no conversion of its text in the place of IN's list; no artifact was generated.";
            }

            switch (datetime(parameter))
            {
                case DatetimeComparison.Datetime when parameter.IsCollection:
                    return $"The driver binds a moment as a datetime2, which SQL Server compares with a datetime only after converting the column, and the collection parameter '{name}' compared with a datetime column has no conversion into a datetime in the place of IN's list; no artifact was generated.";
                case DatetimeComparison.DatetimeAndAnotherMoment:
                    return $"The moment parameter '{name}' is compared with a datetime column, against which the driver's datetime2 has to be converted into a datetime, and with another moment, against which it must not be; one binding cannot answer both, so no artifact was generated.";
            }
        }

        return null;
    }

    /// <summary>The loss of the fraction of a time of day the implementation returns at milliseconds, or null where the result has none.</summary>
    public static string? ProjectedAtMilliseconds(IEnumerable<ResultColumn> columns, Func<QueryOperand?, bool> readAtMilliseconds, string how)
        => columns.FirstOrDefault(c => c.Scalar == ScalarType.TimeOfDay && readAtMilliseconds(c.Operand)) is { } column
            ? $"{how} returns the time of day{(column.Name is { } name ? $" '{name}'" : string.Empty)} through java.sql.Time, at milliseconds: a fraction of a second finer than that is lost."
            : null;

    /// <summary>Whether a coalesce stands anywhere in the operand.</summary>
    public static bool HoldsCoalesce(QueryOperand? operand)
        => operand?.Expression is { } expression
           && (expression.Function is QueryFunction.Coalesce or QueryFunction.IsNull
               || HoldsCoalesce(expression.Left)
               || HoldsCoalesce(expression.Right)
               || HoldsCoalesce(expression.Else)
               || HoldsCoalesce(expression.Argument)
               || (expression.Arguments?.Any(HoldsCoalesce) ?? false)
               || (expression.Branches?.Any(b => HoldsCoalesce(b.Then)) ?? false));
}

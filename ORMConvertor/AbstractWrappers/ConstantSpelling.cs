using System.Globalization;
using Model.AbstractRepresentation.Enums;
using Model.QueryInstructions.Conditions;

namespace AbstractWrappers;

/// <summary>
/// The spelling the model carries a constant of a scalar without a literal of its own in -
/// a moment, a date, a time of day, a date and time with an offset, a GUID, a duration -
/// and the forms a source may write it in (decisions 024, 233). One place for both readers
/// of such a constant: the builder template, which types a string by the column it is
/// compared with, and the LINQ reader, which reads the string of a <c>DateTime.Parse("…")</c>
/// and its kin. Accepted are only forms T-SQL, HQL and C# all read the same whatever the
/// language of the machine, and SQL Server whatever the language of the connection - with the
/// one exception of datetime and smalldatetime, which read a date and a moment with a space
/// by the DATEFORMAT of the language; the tool reads them as ISO, as English does, and writes
/// a moment into SQL with a T (<see cref="ForSql"/>, decision 234):
/// <list type="bullet">
/// <item>a moment always with its time of day, one form every writer derives its own from,
/// a fraction of a second only when the source wrote one; extended ISO 8601, a date, a date with a time of day after a space or a T;</item>
/// <item>a date and time with an offset only with the offset - SQL Server reads a string
/// without one as UTC, .NET as the offset of the machine -, written as SQL Server writes
/// it, the offset after a space;</item>
/// <item>a GUID with hyphens, braced or not, in lower case;</item>
/// <item>a duration as a time of day: under a day and not negative, the one range SQL
/// Server's <c>time</c> holds and EF Core writes without dropping the days.</item>
/// </list>
/// </summary>
public static class ConstantSpelling
{
    private static readonly string[] MomentForms =
    [
        "yyyy-MM-dd",
        "yyyy-MM-dd HH:mm",
        "yyyy-MM-dd'T'HH:mm",
        "yyyy-MM-dd HH:mm:ss",
        "yyyy-MM-dd'T'HH:mm:ss",
        "yyyy-MM-dd HH:mm:ss.FFFFFFF",
        "yyyy-MM-dd'T'HH:mm:ss.FFFFFFF",
    ];

    private static readonly string[] TimeOfDayForms =
    [
        "HH:mm",
        "HH:mm:ss",
        "HH:mm:ss.FFFFFFF",
    ];

    /// <summary>Every moment form followed by an offset, with or without a space before it, or by Z.</summary>
    private static readonly string[] OffsetForms = MomentForms
        .Where(form => form.Contains("HH", StringComparison.Ordinal))
        .SelectMany(form => new[] { form + "zzz", form + " zzz", form + "'Z'" })
        .ToArray();

    /// <summary>The scalars this spelling covers: those whose constant a source writes as text or as a call, never as a literal of its own.</summary>
    public static bool Covers(ScalarType? scalar) => scalar is ScalarType.DateTime or ScalarType.Date or ScalarType.TimeOfDay
        or ScalarType.DateTimeOffset or ScalarType.Guid or ScalarType.Duration;

    /// <summary>The text in the spelling the model carries for the scalar, or null where it does not read as one.</summary>
    public static string? Of(string text, ScalarType scalar) => scalar switch
    {
        ScalarType.DateTime => Moment(text),
        ScalarType.Date => Date(text),
        ScalarType.TimeOfDay or ScalarType.Duration => TimeOfDay(text),
        ScalarType.DateTimeOffset => MomentWithOffset(text),
        ScalarType.Guid => Guid(text),
        _ => null,
    };

    /// <summary>What a string has to read as to be a constant of the scalar, with the form it has to be in, in the words of a record.</summary>
    public static string Expected(ScalarType scalar) => scalar switch
    {
        ScalarType.DateTime => "a date or a date with a time of day in the ISO 8601 form",
        ScalarType.Date => "a date in the ISO 8601 form",
        ScalarType.DateTimeOffset => "a date with a time of day and an offset from UTC in the ISO 8601 form",
        ScalarType.Guid => "a GUID of 32 hexadecimal digits in groups of 8-4-4-4-12",
        ScalarType.Duration => "a duration under a day in the form hh:mm:ss",
        _ => "a time of day in the ISO 8601 form",
    };

    /// <summary>
    /// The constant as T-SQL and HQL write it into SQL (decision 234): a moment with a T
    /// between the date and the time of day, the one separated form datetime and
    /// smalldatetime read the same under every language of the connection - with a space they
    /// read it by its DATEFORMAT, under British English, German or Czech as year, day,
    /// month. The model keeps the space, which the readers of LINQ take as
    /// well; every other scalar is written as the model carries it.
    /// </summary>
    public static string ForSql(string text, ScalarType? scalar)
        => scalar == ScalarType.DateTime && text.Length > 10 && text[10] == ' '
            ? string.Concat(text.AsSpan(0, 10), "T", text.AsSpan(11))
            : text;

    /// <summary>
    /// A floating-point constant as T-SQL and JPQL write it (decision 265): with an exponent,
    /// which is what makes SQL Server read a number as a float. Without one <c>1.5</c> is a
    /// decimal and <c>2</c> - the text C#'s <c>2.0</c> carries - a whole number, over which a
    /// quotient is cut off. A text that is no plain number is left as it is.
    /// </summary>
    public static string FloatingPoint(string text)
    {
        var number = text.Trim();
        return number.Length > 0
            && number.Any(char.IsAsciiDigit)
            && number.All(c => char.IsAsciiDigit(c) || c is '.' or '-' or '+')
                ? number + "E0"
                : text;
    }

    /// <summary>
    /// The constant a number of HQL or JPQL is: with an exponent a floating-point number, with a
    /// fraction the scalar the language gives one, else a whole number.
    /// </summary>
    public static QueryConstant Number(string text, ScalarType fractional)
        => text.IndexOfAny(['e', 'E']) >= 0 ? QueryConstant.Of(text, ScalarType.Double)
            : QueryConstant.Of(text, text.Contains('.') ? fractional : ScalarType.Int);

    public static string? Moment(string text)
        => DateTime.TryParseExact(text, MomentForms, CultureInfo.InvariantCulture, DateTimeStyles.None, out var moment)
            ? moment.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) + Fraction(moment.Ticks)
            : null;

    public static string? Date(string text)
        => DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            ? date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
            : null;

    public static string? TimeOfDay(string text)
        => TimeOnly.TryParseExact(text, TimeOfDayForms, CultureInfo.InvariantCulture, DateTimeStyles.None, out var time)
            ? time.ToString("HH:mm:ss", CultureInfo.InvariantCulture) + Fraction(time.Ticks)
            : null;

    public static string? MomentWithOffset(string text)
        => DateTimeOffset.TryParseExact(text, OffsetForms, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var moment)
            ? moment.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) + Fraction(moment.Ticks) + " " + moment.ToString("zzz", CultureInfo.InvariantCulture)
            : null;

    public static string? Guid(string text)
        => System.Guid.TryParseExact(text, "D", out var guid) || System.Guid.TryParseExact(text, "B", out guid)
            ? guid.ToString("D")
            : null;

    /// <summary>The fraction of a second when there is one, without the trailing zeros the source did not write.</summary>
    private static string Fraction(long ticks)
    {
        var rest = ticks % TimeSpan.TicksPerSecond;
        return rest == 0 ? string.Empty : "." + rest.ToString("D7", CultureInfo.InvariantCulture).TrimEnd('0');
    }
}

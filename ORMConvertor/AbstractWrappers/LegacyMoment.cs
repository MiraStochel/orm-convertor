using System.Globalization;

namespace AbstractWrappers;

/// <summary>
/// The two SQL Server types of a moment coarser than datetime2, which a string compared with
/// them is converted into rather than the other way round (decision 234): smalldatetime holds
/// whole minutes, datetime three hundredths of a second. The model carries either as the
/// Timestamp family with the literal name beside it (decision 019); a column without the
/// literal is a datetime2.
/// </summary>
public enum LegacyMomentType
{
    DateTime,
    SmallDateTime,
}

/// <summary>
/// How a moment parameter stands against a datetime column (decision 237): not at all, only
/// against legacy moments with a datetime among them, or against a datetime and another
/// moment besides - a datetime2, an expression -, where one binding cannot answer both.
/// </summary>
public enum DatetimeComparison
{
    None,
    Datetime,
    DatetimeAndAnotherMoment,
}

/// <summary>
/// The moment SQL Server converts a string into for a <see cref="LegacyMomentType"/>
/// (decision 234), as <c>Combined/LegacyMomentTest</c> measures it against the server: a
/// smalldatetime rounds to the minute, 29.998 s down and 29.999 s up; a datetime rounds the
/// milliseconds to its three-hundredths of a second (.002 → .003, .005 → .007, .999 → the next
/// second). Either fails on more than three digits of a second and out of its range. The model
/// carries the converted moment where a decimal spelling states it exactly - every minute does,
/// a datetime only on whole hundredths -, so every target compares the value the source compares,
/// however it writes the constant.
/// </summary>
public static class LegacyMoment
{
    private static readonly DateTime SmallDateTimeFirst = new(1900, 1, 1);
    // The first moments that would round past the last minute and past the last datetime.
    private static readonly DateTime SmallDateTimeBeyond = new(2079, 6, 6, 23, 59, 29, 999);
    private static readonly DateTime DateTimeFirst = new(1753, 1, 1);
    private static readonly DateTime DateTimeBeyond = new(9999, 12, 31, 23, 59, 59, 999);

    /// <summary>The legacy type a literal SQL type names - the name before any argument, in any case - or null for every other type.</summary>
    public static LegacyMomentType? Of(string? sourceSqlType)
    {
        if (string.IsNullOrWhiteSpace(sourceSqlType))
        {
            return null;
        }

        var trimmed = sourceSqlType.Trim().Trim('[', ']');
        var end = 0;
        while (end < trimmed.Length && char.IsLetterOrDigit(trimmed[end]))
        {
            end++;
        }

        return trimmed[..end].ToLowerInvariant() switch
        {
            "smalldatetime" => LegacyMomentType.SmallDateTime,
            "datetime" => LegacyMomentType.DateTime,
            _ => null,
        };
    }

    /// <summary>
    /// The moment, in the spelling of <see cref="ConstantSpelling.Moment"/>, that the server
    /// converts <paramref name="text"/> - a string the source wrote in one of the forms of
    /// <see cref="ConstantSpelling.Moment"/> - into for the type; null with the reason in the
    /// words of a record where the server would fail on it or the result has no exact decimal
    /// spelling. The documented range holds at the lower edge too, where the server takes the
    /// last minute of 1899 for the first of 1900 instead of failing.
    /// </summary>
    public static string? Convert(string text, LegacyMomentType type, out string? refusal)
    {
        refusal = null;
        var spelled = ConstantSpelling.Moment(text)
            ?? throw new ArgumentException($"'{text}' is no moment of ConstantSpelling.", nameof(text));

        // Both types read the form with a T only with the seconds; without them they fail.
        var separator = text.IndexOf('T', StringComparison.Ordinal);
        if (separator >= 0 && text.AsSpan(separator).Count(':') < 2)
        {
            refusal = $"is written with a T and without seconds, a form SQL Server fails converting into a {Name(type)}";
            return null;
        }

        var moment = DateTime.ParseExact(spelled, ["yyyy-MM-dd HH:mm:ss", "yyyy-MM-dd HH:mm:ss.FFFFFFF"], CultureInfo.InvariantCulture, DateTimeStyles.None);
        var fraction = moment.Ticks % TimeSpan.TicksPerSecond;

        // The digits as written count, trailing zeros too: '….1230' fails as '….1234' does.
        var point = text.IndexOf('.', StringComparison.Ordinal);
        if (point >= 0 && text.Length - point - 1 > 3)
        {
            refusal = $"carries more than three digits of a second, on which SQL Server fails converting it into a {Name(type)}";
            return null;
        }

        DateTime converted;
        if (type == LegacyMomentType.SmallDateTime)
        {
            if (moment < SmallDateTimeFirst || moment >= SmallDateTimeBeyond)
            {
                refusal = "lies outside 1900-01-01 to 2079-06-06 23:59, the range of a smalldatetime, and SQL Server fails converting it";
                return null;
            }

            var minute = new DateTime(moment.Ticks - moment.Ticks % TimeSpan.TicksPerMinute);
            var rest = moment.Ticks % TimeSpan.TicksPerMinute;
            converted = rest >= 29_999 * TimeSpan.TicksPerMillisecond ? minute.AddMinutes(1) : minute;
        }
        else
        {
            if (moment < DateTimeFirst || moment >= DateTimeBeyond)
            {
                refusal = "lies outside 1753-01-01 to 9999-12-31 23:59:59.997, the range of a datetime, and SQL Server fails converting it";
                return null;
            }

            // Three hundredths of a second per second; the server rounds half away from zero
            // (.005 is 1.5 of them and becomes .007, .001 is 0.3 and becomes .000).
            var milliseconds = fraction / TimeSpan.TicksPerMillisecond;
            var units = (long)Math.Round(milliseconds * 0.3m, MidpointRounding.AwayFromZero);
            if (units % 3 != 0)
            {
                refusal = $"is converted by SQL Server into the datetime {Spell(moment, units)}, a value in three hundredths of a second that no constant states exactly; write the time to the hundredth of a second";
                return null;
            }

            converted = new DateTime(moment.Ticks - fraction + units * TimeSpan.TicksPerSecond / 300);
        }

        return ConstantSpelling.Moment(converted.ToString("yyyy-MM-dd HH:mm:ss.fffffff", CultureInfo.InvariantCulture));
    }

    private static string Name(LegacyMomentType type) => type == LegacyMomentType.SmallDateTime ? "smalldatetime" : "datetime";

    /// <summary>The datetime as the server displays it, to the millisecond.</summary>
    private static string Spell(DateTime moment, long units)
        => new DateTime(moment.Ticks - moment.Ticks % TimeSpan.TicksPerSecond + units * TimeSpan.TicksPerSecond / 300)
            .ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture);
}

using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Experiments.Judge;

/// <summary>The arguments of an item bound to the parameters of a query method, and the values of its rows.</summary>
internal static class Values
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    // ---- arguments ------------------------------------------------------------------------

    private static readonly Regex Moment = new(@"^[0-9]{4}-[0-9]{2}-[0-9]{2}T[0-9]{2}:[0-9]{2}:[0-9]{2}([.][0-9]{1,7})?$", RegexOptions.CultureInvariant);

    private static readonly Regex GuidForm = new(@"^[0-9A-Fa-f]{8}(-[0-9A-Fa-f]{4}){3}-[0-9A-Fa-f]{12}$", RegexOptions.CultureInvariant);

    /// <summary>
    /// The value of a JSON argument where no parameter type says what it is - for the reference
    /// SQL and for a parameter of type object: a whole number as int (long where it does not
    /// fit), another number as decimal, a flag, null, a string of the form 2024-01-31T00:00:00
    /// as a moment, a string of the form of a GUID as a GUID, another string as it is, an array
    /// as a typed array where its elements share a type.
    /// </summary>
    public static object? Natural(JsonElement value) => value.ValueKind switch
    {
        JsonValueKind.Null or JsonValueKind.Undefined => null,
        JsonValueKind.True => true,
        JsonValueKind.False => false,
        JsonValueKind.String => NaturalText(value.GetString()!),
        JsonValueKind.Number => value.TryGetInt32(out var i) ? i : value.TryGetInt64(out var l) ? l : value.TryGetDecimal(out var d) ? d : value.GetDouble(),
        JsonValueKind.Array => TypedArray([.. value.EnumerateArray().Select(Natural)]),
        _ => value.GetRawText(),
    };

    private static object NaturalText(string text)
        => Moment.IsMatch(text) ? DateTime.Parse(text, Invariant, DateTimeStyles.RoundtripKind)
            : GuidForm.IsMatch(text) ? Guid.Parse(text)
            : text;

    private static Array TypedArray(List<object?> items)
    {
        var types = items.Where(item => item is not null).Select(item => item!.GetType()).Distinct().ToList();
        var type = types.Count == 1 && !items.Contains(null) ? types[0] : typeof(object);
        var array = Array.CreateInstance(type, items.Count);
        for (var index = 0; index < items.Count; index++)
        {
            array.SetValue(items[index], index);
        }

        return array;
    }

    /// <summary>The JSON value as the parameter's type wants it; throws with the reason where it cannot be.</summary>
    public static object? Bind(JsonElement value, Type type)
    {
        var underlying = Nullable.GetUnderlyingType(type);
        var t = underlying ?? type;

        if (value.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
        {
            if (t.IsValueType && underlying is null)
            {
                throw new ArgumentException($"null cannot be bound to {type.Name}");
            }

            return null;
        }

        if (t == typeof(object))
        {
            return Natural(value);
        }

        if (t == typeof(string))
        {
            return value.ValueKind == JsonValueKind.String ? value.GetString() : value.GetRawText();
        }

        if (value.ValueKind == JsonValueKind.Array)
        {
            return BindCollection(value, t);
        }

        if (t.IsEnum)
        {
            return value.ValueKind == JsonValueKind.String
                ? Enum.Parse(t, value.GetString()!, ignoreCase: true)
                : Enum.ToObject(t, value.GetInt64());
        }

        if (t == typeof(bool))
        {
            return value.ValueKind switch
            {
                JsonValueKind.True => true,
                JsonValueKind.False => false,
                JsonValueKind.String => bool.Parse(value.GetString()!),
                _ => value.GetInt64() != 0,
            };
        }

        if (IsNumeric(t))
        {
            if (value.ValueKind == JsonValueKind.String)
            {
                return Convert.ChangeType(decimal.Parse(value.GetString()!, NumberStyles.Float, Invariant), t, Invariant);
            }

            if (t == typeof(double) || t == typeof(float))
            {
                return Convert.ChangeType(value.GetDouble(), t, Invariant);
            }

            var number = value.GetDecimal();
            if (IsInteger(t) && decimal.Truncate(number) != number)
            {
                throw new ArgumentException($"{number} is no whole number and the parameter is {t.Name}");
            }

            return Convert.ChangeType(number, t, Invariant);
        }

        var text = value.ValueKind == JsonValueKind.String ? value.GetString()! : value.GetRawText();
        if (t == typeof(DateTime))
        {
            return DateTime.Parse(text, Invariant, DateTimeStyles.RoundtripKind);
        }

        if (t == typeof(DateOnly))
        {
            return DateOnly.FromDateTime(DateTime.Parse(text, Invariant, DateTimeStyles.RoundtripKind));
        }

        if (t == typeof(DateTimeOffset))
        {
            return DateTimeOffset.Parse(text, Invariant);
        }

        if (t == typeof(TimeSpan))
        {
            return TimeSpan.Parse(text, Invariant);
        }

        if (t == typeof(TimeOnly))
        {
            return TimeOnly.Parse(text, Invariant);
        }

        if (t == typeof(Guid))
        {
            return Guid.Parse(text);
        }

        if (t == typeof(char) && text.Length == 1)
        {
            return text[0];
        }

        throw new ArgumentException($"the JSON value {value.GetRawText()} cannot be bound to {type.Name}");
    }

    private static object BindCollection(JsonElement value, Type t)
    {
        Type element;
        if (t.IsArray)
        {
            element = t.GetElementType()!;
        }
        else if (t == typeof(object))
        {
            return Natural(value)!;
        }
        else if (t.IsGenericType && t.GetGenericArguments() is [var only] && typeof(IEnumerable).IsAssignableFrom(t))
        {
            element = only;
        }
        else if (t.GetInterfaces().FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEnumerable<>)) is { } enumerable)
        {
            element = enumerable.GetGenericArguments()[0];
        }
        else
        {
            throw new ArgumentException($"the JSON array cannot be bound to {t.Name}");
        }

        var listType = typeof(List<>).MakeGenericType(element);
        var list = (IList)Activator.CreateInstance(listType)!;
        foreach (var item in value.EnumerateArray())
        {
            list.Add(Bind(item, element));
        }

        if (t.IsArray)
        {
            var array = Array.CreateInstance(element, list.Count);
            list.CopyTo(array, 0);
            return array;
        }

        if (t.IsAssignableFrom(listType))
        {
            return list;
        }

        var hashSet = typeof(HashSet<>).MakeGenericType(element);
        if (t.IsAssignableFrom(hashSet))
        {
            return Activator.CreateInstance(hashSet, list)!;
        }

        if (!t.IsAbstract && !t.IsInterface)
        {
            return Activator.CreateInstance(t, list)!;
        }

        throw new ArgumentException($"the JSON array cannot be bound to {t.Name}");
    }

    private static bool IsInteger(Type t) =>
        t == typeof(int) || t == typeof(long) || t == typeof(short) || t == typeof(byte)
        || t == typeof(sbyte) || t == typeof(uint) || t == typeof(ulong) || t == typeof(ushort);

    private static bool IsNumeric(Type t) => IsInteger(t) || t == typeof(decimal) || t == typeof(double) || t == typeof(float);

    // ---- rows --------------------------------------------------------------------------------

    public static bool IsScalar(Type type)
    {
        var t = Nullable.GetUnderlyingType(type) ?? type;
        return t.IsPrimitive || t.IsEnum || t == typeof(string) || t == typeof(decimal) || t == typeof(DateTime)
            || t == typeof(DateTimeOffset) || t == typeof(DateOnly) || t == typeof(TimeOnly) || t == typeof(TimeSpan)
            || t == typeof(Guid) || t == typeof(byte[]);
    }

    /// <summary>The rows of a result, each the values of the fields in their order, or the reason a row cannot be read so.</summary>
    public static (List<object?[]> Rows, int Count, string? Problem) ReadRows(IEnumerable items, IReadOnlyList<string> fields)
    {
        var rows = new List<object?[]>();
        var count = 0;
        string? problem = null;
        foreach (var item in items)
        {
            count++;
            if (problem is not null)
            {
                continue;
            }

            var (row, reason) = ReadRow(item, fields);
            if (row is null)
            {
                problem = reason;
            }
            else
            {
                rows.Add(row);
            }
        }

        return (rows, count, problem);
    }

    private static (object?[]? Row, string? Problem) ReadRow(object? item, IReadOnlyList<string> fields)
    {
        if (item is null)
        {
            return fields.Count == 1 ? ([null], null) : (null, $"a row is null and the item states {fields.Count} fields");
        }

        if (item is IDictionary<string, object?> columns)
        {
            var row = new object?[fields.Count];
            for (var index = 0; index < fields.Count; index++)
            {
                var key = columns.ContainsKey(fields[index]) ? fields[index] : columns.Keys.FirstOrDefault(key => key.Equals(fields[index], StringComparison.OrdinalIgnoreCase));
                if (key is null)
                {
                    return (null, $"the row has no column \"{fields[index]}\"; it has {string.Join(", ", columns.Keys)}");
                }

                row[index] = columns[key];
            }

            return (row, null);
        }

        if (item is IDictionary map)
        {
            var keys = map.Keys.Cast<object>().Select(key => key?.ToString() ?? string.Empty).ToList();
            var row = new object?[fields.Count];
            for (var index = 0; index < fields.Count; index++)
            {
                var key = keys.FirstOrDefault(key => key == fields[index]) ?? keys.FirstOrDefault(key => key.Equals(fields[index], StringComparison.OrdinalIgnoreCase));
                if (key is null)
                {
                    return (null, $"the row has no key \"{fields[index]}\"; it has {string.Join(", ", keys)}");
                }

                row[index] = map[map.Keys.Cast<object>().First(candidate => candidate?.ToString() == key)];
            }

            return (row, null);
        }

        if (item is object?[] values)
        {
            return values.Length == fields.Count
                ? (values, null)
                : (null, $"a row came back with {values.Length} values and the item states {fields.Count} fields");
        }

        if (item is ITuple tuple)
        {
            if (tuple.Length != fields.Count)
            {
                return (null, $"a row came back as a tuple of {tuple.Length} values and the item states {fields.Count} fields");
            }

            return (Enumerable.Range(0, tuple.Length).Select(index => tuple[index]).ToArray(), null);
        }

        var type = item.GetType();
        if (IsScalar(type))
        {
            return fields.Count == 1 ? ([item], null) : (null, $"a row is a single value of type {type.Name} and the item states {fields.Count} fields");
        }

        var result = new object?[fields.Count];
        var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance).Where(property => property.GetIndexParameters().Length == 0).ToList();
        var publicFields = type.GetFields(BindingFlags.Public | BindingFlags.Instance);
        for (var index = 0; index < fields.Count; index++)
        {
            var name = fields[index];
            var property = properties.FirstOrDefault(p => p.Name == name) ?? properties.FirstOrDefault(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (property is not null)
            {
                result[index] = property.GetValue(item);
                continue;
            }

            var field = publicFields.FirstOrDefault(f => f.Name == name) ?? publicFields.FirstOrDefault(f => f.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (field is not null)
            {
                result[index] = field.GetValue(item);
                continue;
            }

            return (null, $"the row type {Describe(type)} has no member \"{name}\"; it has {string.Join(", ", properties.Select(p => p.Name).Concat(publicFields.Select(f => f.Name)))}");
        }

        return (result, null);
    }

    private static string Describe(Type type) => type.Name.Contains("AnonymousType", StringComparison.Ordinal) ? "<anonymous>" : type.FullName ?? type.Name;

    // ---- normalization and comparison -------------------------------------------------------

    public static Norm Normalize(object? value) => value switch
    {
        null or DBNull => new Norm(NormKind.Null, null, null, null, "null", "null"),
        bool flag => new Norm(NormKind.Flag, null, null, flag ? "true" : "false", "bool", nameof(Boolean)),
        string text => new Norm(NormKind.Text, null, null, text, "string", nameof(String)),
        char single => new Norm(NormKind.Text, null, null, single.ToString(), "string", nameof(Char)),
        sbyte or byte or short or ushort or int or uint or long or ulong => new Norm(NormKind.Number, Convert.ToDecimal(value, Invariant), null, null, "integer", value.GetType().Name),
        Enum => new Norm(NormKind.Enum, Convert.ToDecimal(Convert.ChangeType(value, Enum.GetUnderlyingType(value.GetType()), Invariant), Invariant), null, value.ToString(), "enum", value.GetType().Name),
        decimal number => new Norm(NormKind.Number, number, null, null, "decimal", nameof(Decimal)),
        float single => Single(single),
        double number => Floating(number, nameof(Double)),
        DateTime moment => new Norm(NormKind.Moment, null, null, moment.ToString("yyyy-MM-dd'T'HH:mm:ss.fff", Invariant), "moment", nameof(DateTime)),
        DateOnly day => new Norm(NormKind.Moment, null, null, day.ToDateTime(TimeOnly.MinValue).ToString("yyyy-MM-dd'T'HH:mm:ss.fff", Invariant), "moment", nameof(DateOnly)),
        DateTimeOffset offset => new Norm(NormKind.Moment, null, null, offset.ToString("yyyy-MM-dd'T'HH:mm:ss.fffzzz", Invariant), "moment", nameof(DateTimeOffset)),
        TimeSpan span => new Norm(NormKind.Moment, null, null, Span(span), "time", nameof(TimeSpan)),
        TimeOnly time => new Norm(NormKind.Moment, null, null, Span(time.ToTimeSpan()), "time", nameof(TimeOnly)),
        Guid guid => new Norm(NormKind.Text, null, null, guid.ToString("D").ToLowerInvariant(), "guid", nameof(Guid)),
        byte[] bytes => new Norm(NormKind.Text, null, null, "0x" + Convert.ToHexString(bytes).ToLowerInvariant(), "bytes", "Byte[]"),
        _ => new Norm(NormKind.Other, null, null, $"{value.GetType().Name}: {value}", "other", value.GetType().Name),
    };

    private static Norm Floating(double number, string clr)
    {
        if (double.IsNaN(number) || double.IsInfinity(number))
        {
            return new Norm(NormKind.Text, null, null, number.ToString(Invariant), "floating", clr);
        }

        return Math.Abs(number) < 7.9e28
            ? new Norm(NormKind.Number, (decimal)number, number, null, "floating", clr)
            : new Norm(NormKind.Number, null, number, null, "floating", clr);
    }

    /// <summary>
    /// A single-precision value as its shortest round-trip decimal text (0.1f is 0.1, not the
    /// 0.100000001490116 of its exact widening), the value Java's Float.toString gives.
    /// </summary>
    private static Norm Single(float number)
    {
        if (float.IsNaN(number) || float.IsInfinity(number))
        {
            return new Norm(NormKind.Text, null, null, ((double)number).ToString(Invariant), "floating", nameof(Single));
        }

        var text = number.ToString("R", Invariant);
        var asDouble = double.Parse(text, NumberStyles.Float, Invariant);
        return decimal.TryParse(text, NumberStyles.Float, Invariant, out var asDecimal)
            ? new Norm(NormKind.Number, asDecimal, asDouble, null, "floating", nameof(Single))
            : new Norm(NormKind.Number, null, asDouble, null, "floating", nameof(Single));
    }

    private static string Span(TimeSpan span)
        => (span.Days != 0 ? span.Days.ToString(Invariant) + "." : string.Empty) + span.ToString(@"hh\:mm\:ss\.fff", Invariant);

    /// <summary>
    /// Whether two values are equal by the rule both judges share (../values-parity.tsv): NULL
    /// equals NULL alone; an enumeration equals a text by its name and a number by its
    /// underlying number, another enumeration by its name; integers and decimals compare exactly;
    /// a tolerance of 1e-9 relative (at least 1e-9 absolute) applies only where a side is floating
    /// point; a flag equals a flag alone; text, moments, GUIDs and bytes compare by their text.
    /// </summary>
    public static bool Same(Norm left, Norm right)
    {
        if (left.Kind == NormKind.Enum || right.Kind == NormKind.Enum)
        {
            var e = left.Kind == NormKind.Enum ? left : right;
            var o = left.Kind == NormKind.Enum ? right : left;
            return o.Kind switch
            {
                NormKind.Enum or NormKind.Text => string.Equals(e.Text, o.Text, StringComparison.Ordinal),
                NormKind.Number => o.Decimal is { } number ? number == e.Decimal : o.Double == (double)e.Decimal!.Value,
                _ => false,
            };
        }

        if (left.Kind != right.Kind)
        {
            return false;
        }

        if (left.Kind != NormKind.Number)
        {
            return string.Equals(left.Text, right.Text, StringComparison.Ordinal);
        }

        if (left.Family != "floating" && right.Family != "floating")
        {
            // Integers and decimals: exactly, 5 equals 5.0 and 3000000001 differs from 3000000000.
            return left.Decimal == right.Decimal;
        }

        if (left.Decimal is { } a && right.Decimal is { } b)
        {
            return Math.Abs(a - b) <= 1e-9m * Math.Max(1m, Math.Max(Math.Abs(a), Math.Abs(b)));
        }

        var x = left.Double ?? (double)left.Decimal!.Value;
        var y = right.Double ?? (double)right.Decimal!.Value;
        return Math.Abs(x - y) <= 1e-9 * Math.Max(1, Math.Max(Math.Abs(x), Math.Abs(y)));
    }

    public static bool SameRow(Norm[] left, Norm[] right)
        => left.Length == right.Length && left.Zip(right).All(pair => Same(pair.First, pair.Second));

    public static JsonNode? Json(Norm value) => value.Kind switch
    {
        NormKind.Null => null,
        NormKind.Flag => JsonValue.Create(value.Text == "true"),
        NormKind.Number when value.Family == "floating" => JsonValue.Create(value.Double ?? (double)value.Decimal!.Value),
        NormKind.Number => JsonValue.Create(value.Decimal!.Value),
        _ => JsonValue.Create(value.Text),
    };

    public static JsonArray JsonRow(Norm[] row) => new([.. row.Select(Json)]);
}

internal enum NormKind
{
    Null,
    Flag,
    Number,
    Text,
    Moment,
    Enum,
    Other,
}

/// <param name="Family">null, bool, integer, decimal, floating, string, moment, time, guid, bytes, enum or other.</param>
/// <param name="Clr">The CLR type the value came as.</param>
internal sealed record Norm(NormKind Kind, decimal? Decimal, double? Double, string? Text, string Family, string Clr);

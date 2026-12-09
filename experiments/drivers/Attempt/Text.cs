using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Experiments.Drivers.Attempts;

/// <summary>An error of the run's setup or of its files: the driver stops, and nothing more is sent.</summary>
internal sealed class DriverException(string message) : Exception(message);

internal static class Text
{
    public static readonly UTF8Encoding Utf8 = new(encoderShouldEmitUTF8Identifier: false);

    public static readonly UTF8Encoding StrictUtf8 = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

    /// <summary>U+FEFF, which some files begin with. It is no part of their text.</summary>
    public const char ByteOrderMark = (char)0xFEFF;

    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    /// <summary>CRLF to LF. A lone CR is content and stays.</summary>
    public static string Lf(string text) => text.Replace("\r\n", "\n", StringComparison.Ordinal);

    public static byte[] Lf(byte[] bytes)
    {
        var result = new List<byte>(bytes.Length);
        for (var i = 0; i < bytes.Length; i++)
        {
            if (bytes[i] == (byte)'\r' && i + 1 < bytes.Length && bytes[i + 1] == (byte)'\n')
            {
                continue;
            }

            result.Add(bytes[i]);
        }

        return [.. result];
    }

    public static string Sha256(byte[] bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes));

    public static string Sha256(string text) => Sha256(Utf8.GetBytes(text));

    /// <summary>A value fit for one cell of a tab-separated file: no tab, no line break, bounded.</summary>
    public static string OneLine(string? text, int max = 400)
    {
        if (string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }

        var builder = new StringBuilder(Math.Min(text.Length, max));
        var space = false;
        foreach (var character in text)
        {
            if (character is '\t' or '\r' or '\n' || char.IsControl(character))
            {
                space = true;
                continue;
            }

            if (space && builder.Length > 0)
            {
                builder.Append(' ');
            }

            space = false;
            builder.Append(character);
            if (builder.Length >= max)
            {
                builder.Append('…');
                break;
            }
        }

        return builder.ToString().Trim();
    }

    public static string Seconds(double seconds) => seconds.ToString("0.000", Invariant);

    public static string Milliseconds(double milliseconds) => milliseconds.ToString("0.###", Invariant);

    public static string Number(long value) => value.ToString(Invariant);

    public static string Money(decimal value) => value.ToString("0.############", Invariant);

    public static string Utc(DateTime moment) => moment.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", Invariant);

    /// <summary>Writes a file through a temporary file in the same folder and a rename.</summary>
    public static void WriteAtomic(string path, string content)
    {
        var directory = Path.GetDirectoryName(Path.GetFullPath(path))!;
        Directory.CreateDirectory(directory);
        var temporary = Path.Combine(directory, $".{Path.GetFileName(path)}.{Environment.ProcessId}.tmp");
        File.WriteAllText(temporary, content, Utf8);
        File.Move(temporary, path, overwrite: true);
    }
}

internal static class Json
{
    public static readonly JsonSerializerOptions Compact = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    public static readonly JsonSerializerOptions Indented = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping, WriteIndented = true };

    public static JsonNode? TryParse(string text)
    {
        try
        {
            return JsonNode.Parse(text);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    public static string? Str(JsonNode? node, string name)
        => node is JsonObject item && item[name] is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;

    public static long? Long(JsonNode? node, string name)
    {
        if (node is not JsonObject item || item[name] is not JsonValue value)
        {
            return null;
        }

        if (value.TryGetValue<long>(out var whole))
        {
            return whole;
        }

        return value.TryGetValue<double>(out var real) && Math.Abs(real - Math.Round(real)) < 1e-9 ? (long)Math.Round(real) : null;
    }

    public static decimal? Decimal(JsonNode? node, string name)
    {
        if (node is not JsonObject item || item[name] is not JsonValue value)
        {
            return null;
        }

        if (value.TryGetValue<decimal>(out var exact))
        {
            return exact;
        }

        return value.TryGetValue<double>(out var real) ? (decimal)real : null;
    }

    public static bool? Bool(JsonNode? node, string name)
        => node is JsonObject item && item[name] is JsonValue value && value.TryGetValue<bool>(out var flag) ? flag : null;

    public static JsonObject? Obj(JsonNode? node, string name) => node is JsonObject item ? item[name] as JsonObject : null;

    public static JsonArray? Arr(JsonNode? node, string name) => node is JsonObject item ? item[name] as JsonArray : null;

    public static List<string> Strings(JsonNode? node, string name)
        => Arr(node, name) is { } array
            ? [.. array.Select(item => item is JsonValue value && value.TryGetValue<string>(out var text) ? text : null).OfType<string>()]
            : [];

    /// <summary>Copies the fields of <paramref name="source"/> into <paramref name="target"/>. Objects merge field by field, everything else replaces.</summary>
    public static void Merge(JsonObject target, JsonObject source, ISet<string>? skip = null)
    {
        foreach (var (name, value) in source)
        {
            if (skip is not null && skip.Contains(name))
            {
                continue;
            }

            if (value is JsonObject child && target[name] is JsonObject existing)
            {
                Merge(existing, child);
            }
            else
            {
                target[name] = value?.DeepClone();
            }
        }
    }

    /// <summary>Whether a property of the given name stands anywhere in the node.</summary>
    public static bool HasProperty(JsonNode? node, string name) => node switch
    {
        JsonObject item => item.Any(pair => pair.Key == name || HasProperty(pair.Value, name)),
        JsonArray array => array.Any(child => HasProperty(child, name)),
        _ => false,
    };
}

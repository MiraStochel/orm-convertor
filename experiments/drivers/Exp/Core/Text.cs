using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Experiments.Drivers;

/// <summary>An error of use or of data: printed as one line, exit code 2.</summary>
internal sealed class ExpException(string message) : Exception(message);

/// <summary>Text, hashes and files as every command reads and writes them: UTF-8 without a byte order mark, LF.</summary>
internal static class Text
{
    private static readonly UTF8Encoding Utf8 = new(encoderShouldEmitUTF8Identifier: false);

    public static readonly JsonSerializerOptions Json = new()
    {
        WriteIndented = true,
        NewLine = "\n",
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public static readonly JsonDocumentOptions TolerantJson = new()
    {
        AllowTrailingCommas = true,
        CommentHandling = JsonCommentHandling.Skip,
    };

    /// <summary>The text with LF line endings and without a byte order mark.</summary>
    public static string Normalize(string text)
    {
        if (text.Length > 0 && text[0] == '﻿')
        {
            text = text[1..];
        }

        return text.Replace("\r\n", "\n").Replace('\r', '\n');
    }

    /// <summary>Reads a text file as UTF-8 and normalizes it, whatever line endings the checkout gave it.</summary>
    public static string Read(string path) => Normalize(File.ReadAllText(path, Utf8));

    public static byte[] Bytes(string text) => Utf8.GetBytes(text);

    public static string Sha256(byte[] bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes));

    /// <summary>The SHA-256 of a text over its UTF-8 bytes with LF.</summary>
    public static string Sha256(string text) => Sha256(Bytes(Normalize(text)));

    /// <summary>The hash of a prompt file: over UTF-8 with LF, so a checkout with CRLF gives the same value.</summary>
    public static string Sha256OfTextFile(string path) => Sha256(Read(path));

    /// <summary>Writes a text file through a temporary file and a rename.</summary>
    public static void Write(string path, string text) => WriteBytes(path, Bytes(Normalize(text)));

    public static void WriteBytes(string path, byte[] bytes)
    {
        var directory = Path.GetDirectoryName(Path.GetFullPath(path))!;
        Directory.CreateDirectory(directory);
        var temporary = Path.Combine(directory, "." + Path.GetFileName(path) + ".tmp");
        File.WriteAllBytes(temporary, bytes);
        File.Move(temporary, path, overwrite: true);
    }

    public static void WriteJson(string path, JsonNode node) => Write(path, node.ToJsonString(Json) + "\n");

    public static JsonObject ReadJsonObject(string path)
    {
        try
        {
            return JsonNode.Parse(Read(path), documentOptions: TolerantJson) as JsonObject
                ?? throw new ExpException($"{path}: not a JSON object.");
        }
        catch (JsonException exception)
        {
            throw new ExpException($"{path}: {exception.Message}");
        }
    }

    public static string Invariant(double value, string format) => value.ToString(format, CultureInfo.InvariantCulture);

    /// <summary>A number as a ledger holds it. A decimal comma, as a spreadsheet of some locales writes it, is read as a point.</summary>
    public static double? Number(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var text = value.Trim();
        if (text.Count(character => character == ',') == 1 && !text.Contains('.'))
        {
            text = text.Replace(',', '.');
        }

        return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) ? number : null;
    }

    /// <summary>A path with forward slashes, relative to a folder when it lies under it.</summary>
    public static string RelativeTo(string folder, string path)
    {
        var relative = Path.GetRelativePath(Path.GetFullPath(folder), Path.GetFullPath(path));
        return (relative.StartsWith("..", StringComparison.Ordinal) || Path.IsPathRooted(relative) ? Path.GetFullPath(path) : relative).Replace('\\', '/');
    }
}

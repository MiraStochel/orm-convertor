using System.Diagnostics;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Experiments.Inputs.Import;

/// <summary>A reason the import or the check stops, or a finding of the check.</summary>
internal sealed class ImportException(string message) : Exception(message);

/// <summary>Reading and writing of text files. Every file is written as UTF-8 with CRLF, so a second import writes the same bytes.</summary>
internal static class Text
{
    public const string SchemaPlaceholder = "{{schema}}";

    private static readonly UTF8Encoding Utf8 = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

    private static readonly JsonSerializerOptions Json = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    /// <summary>The text of a file with LF. A byte order mark stays in the text as its character.</summary>
    public static string Read(string path)
    {
        var text = Utf8.GetString(File.ReadAllBytes(path)).Replace("\r\n", "\n", StringComparison.Ordinal);
        return text.Contains('\r')
            ? throw new ImportException($"{path}: a carriage return outside a CRLF pair.")
            : text;
    }

    public static void Write(string path, string text)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var crlf = text.Replace("\r\n", "\n", StringComparison.Ordinal).Replace("\n", "\r\n", StringComparison.Ordinal);
        File.WriteAllBytes(path, Utf8.GetBytes(crlf));
    }

    /// <summary>Writes a document as FORMATS prints its examples: an object or an array of scalars on one line where the line stays short, everything else a member per line.</summary>
    public static void WriteJson(string path, JsonNode node)
    {
        var text = new StringBuilder();
        Append(text, node, 0, root: true);
        Write(path, text.Append('\n').ToString());
    }

    private static void Append(StringBuilder text, JsonNode? node, int depth, bool root = false)
    {
        const int Width = 110;
        var indent = new string(' ', 2 * (depth + 1));
        var closing = new string(' ', 2 * depth);

        switch (node)
        {
            case JsonObject { Count: 0 }:
                text.Append("{}");
                break;

            case JsonArray { Count: 0 }:
                text.Append("[]");
                break;

            case JsonObject members:
            {
                var inline = "{ " + string.Join(", ", members.Select(member => $"{JsonSerializer.Serialize(member.Key, Json)}: {Scalar(member.Value)}")) + " }";
                if (!root && members.All(member => member.Value is null or JsonValue) && inline.Length <= Width)
                {
                    text.Append(inline);
                    break;
                }

                text.Append("{\n");
                var index = 0;
                foreach (var (key, value) in members)
                {
                    text.Append(indent).Append(JsonSerializer.Serialize(key, Json)).Append(": ");
                    Append(text, value, depth + 1);
                    text.Append(++index < members.Count ? ",\n" : "\n");
                }

                text.Append(closing).Append('}');
                break;
            }

            case JsonArray elements:
            {
                var inline = "[ " + string.Join(", ", elements.Select(Scalar)) + " ]";
                if (elements.All(element => element is null or JsonValue) && inline.Length <= Width)
                {
                    text.Append(inline);
                    break;
                }

                text.Append("[\n");
                for (var index = 0; index < elements.Count; index++)
                {
                    text.Append(indent);
                    Append(text, elements[index], depth + 1);
                    text.Append(index + 1 < elements.Count ? ",\n" : "\n");
                }

                text.Append(closing).Append(']');
                break;
            }

            default:
                text.Append(Scalar(node));
                break;
        }
    }

    private static string Scalar(JsonNode? node) => node is null ? "null" : node is JsonValue ? node.ToJsonString(Json) : string.Empty;

    public static string WithoutByteOrderMark(string text) => text.Replace("﻿", string.Empty, StringComparison.Ordinal);

    public static string EndingInNewline(string text) => text.EndsWith('\n') ? text : text + "\n";

    /// <summary>The tag of the code fence of a file, by its extension (FORMATS, section 2).</summary>
    public static string Language(string file) => Path.GetExtension(file).ToLowerInvariant() switch
    {
        ".cs" => "csharp",
        ".java" => "java",
        ".xml" => "xml",
        ".sql" => "sql",
        ".hql" => "hql",
        ".jpql" => "jpql",
        var other => throw new ImportException($"{file}: no language is defined for the extension \"{other}\"."),
    };

    /// <summary>
    /// The text without the comment it opens with: the leading // lines of a C# or Java file, the leading -- lines of an SQL
    /// file, the comments before the root element of an XML document. The second value says whether anything was removed.
    /// </summary>
    public static (string Text, bool Stripped) WithoutLeadingComment(string file, string text)
    {
        switch (Path.GetExtension(file).ToLowerInvariant())
        {
            case ".cs" or ".java":
                return WithoutLeadingLines(text, "//");
            case ".sql":
                return WithoutLeadingLines(text, "--");
            case ".xml":
            {
                // Walk the prolog - the declaration, the DOCTYPE, white space - and drop every comment met before the
                // root element. A comment may hold text that looks like an element, so the walk reads them in turn.
                var kept = new StringBuilder();
                var position = 0;
                var stripped = false;
                while (position < text.Length)
                {
                    var rest = text.AsSpan(position);
                    if (rest.StartsWith("<!--"))
                    {
                        var end = text.IndexOf("-->", position, StringComparison.Ordinal);
                        if (end < 0)
                        {
                            break;
                        }

                        // The comment goes with the indentation before it and the line break after it.
                        while (kept.Length > 0 && kept[^1] is ' ' or '\t')
                        {
                            kept.Length--;
                        }

                        position = end + 3;
                        while (position < text.Length && text[position] is ' ' or '\t')
                        {
                            position++;
                        }

                        if (position < text.Length && text[position] == '\n')
                        {
                            position++;
                        }

                        stripped = true;
                    }
                    else if (rest.StartsWith("<?") || rest.StartsWith("<!"))
                    {
                        var end = text.IndexOf('>', position);
                        if (end < 0)
                        {
                            break;
                        }

                        kept.Append(text, position, end + 1 - position);
                        position = end + 1;
                    }
                    else if (char.IsWhiteSpace(text[position]))
                    {
                        kept.Append(text[position++]);
                    }
                    else
                    {
                        break;
                    }
                }

                return (kept.Append(text, position, text.Length - position).ToString(), stripped);
            }

            default:
                return (text, false);
        }
    }

    private static (string Text, bool Stripped) WithoutLeadingLines(string text, string marker)
    {
        var lines = text.Split('\n');
        var first = 0;
        while (first < lines.Length && lines[first].TrimStart().StartsWith(marker, StringComparison.Ordinal))
        {
            first++;
        }

        if (first == 0)
        {
            return (text, false);
        }

        while (first < lines.Length && lines[first].Trim().Length == 0)
        {
            first++;
        }

        return (string.Join('\n', lines[first..]), true);
    }

    /// <summary>The first comment the text still holds, or null. An XML document is searched for XML comments only: its DOCTYPE and its namespaces carry slashes.</summary>
    public static string? Comment(string file, string text)
    {
        var pattern = Path.GetExtension(file).ToLowerInvariant() switch
        {
            ".cs" or ".java" => @"(?<!:)//.*|/\*.*",
            ".xml" => "<!--.*",
            _ => @"--.*|/\*.*",
        };

        var match = Regex.Match(text, pattern);
        return match.Success ? match.Value.Trim() : null;
    }

    /// <summary>The batches of a script, split on GO lines.</summary>
    public static List<string> Batches(string script)
        => [.. Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase)
            .Select(batch => batch.Trim())
            .Where(batch => batch.Length > 0)];

    /// <summary>A statement that writes rows, at the start of a line of a batch.</summary>
    public static readonly Regex DataStatement = new(@"^\s*(INSERT|UPDATE|DELETE|MERGE|SET\s+IDENTITY_INSERT)\b", RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.CultureInvariant);

    public static string Script(IEnumerable<string> batches) => string.Join("\nGO\n", batches) + "\nGO\n";
}

/// <summary>The sections of a "key = value" file, the format of categories.txt and matrix.txt.</summary>
internal static class Sections
{
    public static List<(string Id, List<KeyValuePair<string, string>> Values)> Read(string path)
    {
        var sections = new List<(string, List<KeyValuePair<string, string>>)>();
        string? id = null;
        var values = new List<KeyValuePair<string, string>>();

        foreach (var raw in Text.WithoutByteOrderMark(Text.Read(path)).Split('\n'))
        {
            var line = raw.Trim();
            if (line.Length == 0 || line.StartsWith('#'))
            {
                continue;
            }

            if (line.StartsWith('[') && line.EndsWith(']'))
            {
                if (id is not null)
                {
                    sections.Add((id, values));
                }

                id = line[1..^1].Trim();
                values = [];
                continue;
            }

            var separator = line.IndexOf('=');
            if (separator < 0 || id is null)
            {
                throw new ImportException($"{path}: \"{line}\" is neither a section nor a key of one.");
            }

            var key = line[..separator].Trim();
            values.RemoveAll(pair => pair.Key == key);
            values.Add(new KeyValuePair<string, string>(key, line[(separator + 1)..].Trim()));
        }

        if (id is not null)
        {
            sections.Add((id, values));
        }

        return sections;
    }

    public static List<string> List(string value)
        => [.. value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)];
}

/// <summary>The repository the import reads: its commit, and the date a path was first committed.</summary>
internal sealed class Repository(string root)
{
    public string Root { get; } = Path.GetFullPath(root);

    public string PathOf(string relative) => Path.Combine(Root, relative.Replace('/', Path.DirectorySeparatorChar));

    public string Commit() => Git("rev-parse", "HEAD").Trim();

    /// <summary>The paths among the given ones that differ from the commit. The import records the commit as the origin, so it reads nothing that differs from it.</summary>
    public string Changed(params string[] paths) => Git(["status", "--porcelain", "--", .. paths]).Trim();

    /// <summary>The date of the commit that first added any of the paths, as <c>git log --diff-filter=A --format=%as -- paths | tail -1</c> gives it.</summary>
    public string FirstAdded(IEnumerable<string> paths)
    {
        var dates = Git(["log", "--diff-filter=A", "--format=%as", "--", .. paths])
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        return dates.Length > 0
            ? dates[^1]
            : throw new ImportException($"git knows no commit that added {string.Join(", ", paths)}.");
    }

    private string Git(params string[] arguments)
    {
        var start = new ProcessStartInfo("git")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            StandardOutputEncoding = Encoding.UTF8,
        };

        start.ArgumentList.Add("-C");
        start.ArgumentList.Add(Root);
        start.ArgumentList.Add("-c");
        start.ArgumentList.Add("core.quotepath=off");
        foreach (var argument in arguments)
        {
            start.ArgumentList.Add(argument);
        }

        using var process = Process.Start(start) ?? throw new ImportException("git did not start.");
        var output = process.StandardOutput.ReadToEnd();
        var error = process.StandardError.ReadToEnd();
        process.WaitForExit();

        return process.ExitCode == 0
            ? output
            : throw new ImportException($"git {string.Join(' ', arguments)} failed: {error.Trim()}");
    }
}

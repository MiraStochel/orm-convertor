using System.Text.Json;
using System.Text.RegularExpressions;

namespace Experiments.Drivers;

/// <summary>
/// A reply read as far as the pipeline needs it: where its fenced blocks are, whether it has the
/// line `REPORT:`, and the report. The reader tolerates emphasis, `#`, `&gt;` and backticks around
/// a marker line, fences of three or more backticks or tildes, and CRLF.
/// </summary>
internal sealed partial class Reply
{
    public List<(string Name, string Role)> Files { get; } = [];

    /// <summary>The text of the first fenced block of every file of <see cref="Files"/>, empty where it has none.</summary>
    public List<string> Contents { get; } = [];

    public bool HasReportLine { get; private set; }

    /// <summary>The text ends inside a fenced block that was never closed.</summary>
    public bool EndsInsideFence { get; private set; }

    /// <summary>The text of the block after `REPORT:`, or null.</summary>
    public string? ReportText { get; private set; }

    /// <summary>The report as a JSON object, or null where the block is missing or is no JSON object.</summary>
    public JsonElement? Report { get; private set; }

    [GeneratedRegex(@"^ {0,3}(`{3,}|~{3,})(.*)$")]
    private static partial Regex Fence();

    public static Reply Parse(string text)
    {
        var reply = new Reply();
        string? fence = null;
        var afterReport = false;
        List<string>? block = null;
        List<string>? content = null;
        foreach (var line in Text.Normalize(text).Split('\n'))
        {
            var match = Fence().Match(line);
            if (fence is not null)
            {
                var closes = match.Success && match.Groups[1].Value[0] == fence[0] && match.Groups[1].Length >= fence.Length
                    && match.Groups[2].Value.Trim().Length == 0;
                if (!closes)
                {
                    block?.Add(line);
                    content?.Add(line);
                    continue;
                }

                fence = null;
                if (block is not null && reply.ReportText is null)
                {
                    reply.ReportText = string.Join('\n', block);
                }

                block = null;
                EndContent();
                continue;
            }

            if (match.Success)
            {
                fence = match.Groups[1].Value;
                block = afterReport && reply.ReportText is null ? [] : null;
                content = !afterReport && reply.Files.Count > 0 && reply.Contents[^1].Length == 0 ? [] : null;
                continue;
            }

            var marker = line.Trim().TrimStart('*', '_', '#', '>', '`', ' ').TrimEnd('*', '_', '`', ' ');
            if (marker.StartsWith("FILE:", StringComparison.Ordinal))
            {
                var parts = marker[5..].Split('|', 2);
                reply.Files.Add((Clean(parts[0]), parts.Length > 1 ? Clean(parts[1]) : string.Empty));
                reply.Contents.Add(string.Empty);
            }
            else if (marker.StartsWith("REPORT:", StringComparison.Ordinal))
            {
                reply.HasReportLine = true;
                afterReport = true;
            }
        }

        reply.EndsInsideFence = fence is not null;
        EndContent();
        if (reply.ReportText is not null)
        {
            try
            {
                using var document = JsonDocument.Parse(reply.ReportText, Text.TolerantJson);
                if (document.RootElement.ValueKind == JsonValueKind.Object)
                {
                    reply.Report = document.RootElement.Clone();
                }
            }
            catch (JsonException)
            {
                // An unreadable report is no report. The caller notes it.
            }
        }

        return reply;

        // A block cut by the end of the reply counts as far as it goes.
        void EndContent()
        {
            if (content is not null)
            {
                reply.Contents[^1] = string.Join('\n', content);
                content = null;
            }
        }

        static string Clean(string part) => part.Trim().Trim('*', '_', '`', ' ');
    }

    /// <summary>The entries of a list of the report, as texts. A single value that is no list counts as one entry.</summary>
    public IReadOnlyList<string> ReportList(string name)
    {
        if (Report is not { } report || !report.TryGetProperty(name, out var value))
        {
            return [];
        }

        return value.ValueKind switch
        {
            JsonValueKind.Array => [.. value.EnumerateArray().Select(Entry).Where(entry => entry.Length > 0)],
            JsonValueKind.Null or JsonValueKind.Undefined or JsonValueKind.False => [],
            _ => Entry(value) is { Length: > 0 } entry ? [entry] : [],
        };

        static string Entry(JsonElement element) =>
            element.ValueKind == JsonValueKind.String ? element.GetString()!.Trim() : element.ValueKind == JsonValueKind.Null ? string.Empty : element.GetRawText();
    }
}

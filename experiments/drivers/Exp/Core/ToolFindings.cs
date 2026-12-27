using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Experiments.Drivers.Shared;

namespace Experiments.Drivers;

/// <summary>
/// What a user of the tool sees of its translation without any reference: whether the files compile and
/// the framework accepts them, which queries are missing, which fail when they are called, and what the
/// diagnostic records of the tool say. It decides whether a cell goes to the model of the variant
/// `after-tool`, and it is the feedback in its prompt (METHODOLOGY 4.7). That a query returned other rows
/// than the source is known to the judge alone: neither <see cref="NeedsModel"/> nor <see cref="Text"/>
/// depends on it.
/// </summary>
internal sealed partial class ToolFindings
{
    /// <summary>The kinds of record that send a cell to the model: a unit that was not generated, and a query generated although a fact it needs is missing.</summary>
    public const string Rule = "the translation is below level 3, a query is missing or fails when it is called, or the tool has a record Failure, or a record Incompleteness that names a query";

    public string Text { get; }

    public bool NeedsModel { get; }

    private ToolFindings(string text, bool needsModel) => (Text, NeedsModel) = (text, needsModel);

    [GeneratedRegex(@"^(?<kind>Failure|Loss|Incompleteness)(?: \((?<about>[^)]*)\))?: (?<reason>.*)$", RegexOptions.Singleline)]
    private static partial Regex Record();

    [GeneratedRegex(@"(?:^|, )query (?<name>[^,]+)")]
    private static partial Regex QueryOf();

    /// <summary>
    /// The findings of one attempt of the tool, from its verdict after normalization, its reply as
    /// received, whose report holds the records, and the items of the input.
    /// </summary>
    public static ToolFindings Of(string verdictJson, string reply, IReadOnlyList<(string Item, string Query)> items)
    {
        JsonObject verdict;
        List<(string Kind, string? Query, string Sentence)> records;
        try
        {
            verdict = JsonNode.Parse(verdictJson) as JsonObject ?? throw new InvalidDataException("The verdict is no JSON object.");
            records = Records(reply);
        }
        catch (JsonException exception)
        {
            throw new InvalidDataException("The verdict or the report of the tool is no JSON: " + exception.Message);
        }

        var attempt = verdict["attempt"]?.ToString() ?? string.Empty;
        var reached = verdict["reached"] is JsonValue level && level.TryGetValue<int>(out var number) ? number : 0;
        var states = new Dictionary<string, (string Status, string? Error)>(StringComparer.OrdinalIgnoreCase);
        foreach (var item in (verdict["items"] as JsonArray ?? []).OfType<JsonObject>())
        {
            states.TryAdd(item["name"]?.ToString() ?? string.Empty, (item["status"]?.ToString() ?? "missing", item["error"]?.ToString()));
        }

        // The queries of the input in its order, then those only a record names (a query without an item).
        var names = items.Select(item => item.Query).Concat(records.Select(record => record.Query).OfType<string>()).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        List<(string Name, string? Detail)> missing = [], failing = [], doubted = [];
        var kept = new List<string>();
        var needs = reached < 3 || records.Any(record => record.Kind == "Failure" || (record.Kind == "Incompleteness" && record.Query is not null));
        foreach (var name in names)
        {
            var own = items.Where(item => string.Equals(item.Query, name, StringComparison.OrdinalIgnoreCase)).ToList();
            var said = string.Concat(records.Where(record => string.Equals(record.Query, name, StringComparison.OrdinalIgnoreCase)).Select(record => record.Sentence).Distinct().Select(sentence => "\n  - " + sentence));

            // Below level 3 no query is called, so nothing is said of a single one but what the tool says.
            var called = reached < 3 ? [] : own.Select(item => states.TryGetValue(item.Item, out var state) ? state : ("missing", null)).ToList();
            if (called.Any(state => state.Item1 == "missing"))
            {
                missing.Add((name, said));
                needs = true;
            }
            else if (called.FirstOrDefault(state => state.Item1 == "failed") is { Item1: "failed" } failed)
            {
                failing.Add((name, (string.IsNullOrWhiteSpace(failed.Item2) ? string.Empty : ": " + Feedback.Scrub(failed.Item2, attempt).Replace("\n", "\n  ")) + said));
                needs = true;
            }
            else if (said.Length > 0)
            {
                doubted.Add((name, said));
            }
            else
            {
                kept.Add(name);
            }
        }

        var text = new StringBuilder();
        if (reached < 3)
        {
            text.Append($"The translation reaches level {reached} of 3 (0 unreadable, 1 every file read, 2 compiled, 3 the framework accepted the mapping and built the queries), so none of its queries was called. Errors of the compiler and the framework:\n");
            var errors = (verdict["errors"] as JsonArray ?? []).Select(error => error?.ToString()).Where(error => !string.IsNullOrWhiteSpace(error)).Take(Feedback.MostErrors).ToList();
            text.Append(errors.Count == 0 ? "- none was reported\n" : string.Concat(errors.Select(error => "- " + Feedback.Scrub(error!, attempt).Replace("\n", "\n  ") + "\n")));
        }
        else
        {
            text.Append("The translation compiles and the framework accepts its mapping. Every query it holds was called.\n");
        }

        void Section(string title, List<(string Name, string? Detail)> list)
        {
            if (list.Count > 0)
            {
                text.Append($"\n{title}\n\n").Append(string.Concat(list.Select(entry => $"- `{entry.Name}`{entry.Detail}\n")));
            }
        }

        Section("Queries the translation does not hold, with what the program says of them:", missing);
        Section("Queries that fail when they are called, with the error and what the program says of them:", failing);
        Section("Queries the program translated with a reservation, with its records:", doubted);
        var classes = records.Where(record => record.Query is null && record.Kind == "Failure").Select(record => record.Sentence).Distinct().ToList();
        if (classes.Count > 0)
        {
            text.Append("\nWhat the program did not generate beside the queries:\n\n").Append(string.Concat(classes.Select(sentence => $"- {sentence}\n")));
        }

        if (kept.Count > 0)
        {
            text.Append(reached < 3 ? "\nQueries the program has no reservation about: " : "\nQueries that ran without an error and that the program has no reservation about: ")
                .Append(string.Join(", ", kept.Select(name => $"`{name}`"))).Append(".\n");
        }

        return new ToolFindings(text.ToString(), needs);
    }

    /// <summary>The records of the kinds Failure, Loss and Incompleteness: the sentences the driver of the tool writes into the assumptions of its report.</summary>
    private static List<(string Kind, string? Query, string Sentence)> Records(string reply)
    {
        var text = reply.Replace("\r\n", "\n");
        var start = text.LastIndexOf("\nREPORT:\n", StringComparison.Ordinal) is >= 0 and var at ? at + 9 : text.StartsWith("REPORT:\n", StringComparison.Ordinal) ? 8 : -1;
        var open = start < 0 ? -1 : text.IndexOf('\n', start);
        var close = text.LastIndexOf("\n```", StringComparison.Ordinal);
        if (open < 0 || close <= open)
        {
            throw new InvalidDataException("The reply of the tool holds no report.");
        }

        var result = new List<(string, string?, string)>();
        foreach (var sentence in (JsonNode.Parse(text[(open + 1)..close])?["assumptions"] as JsonArray ?? []).Select(node => node?.ToString() ?? string.Empty))
        {
            if (Record().Match(sentence) is { Success: true } match)
            {
                var query = QueryOf().Match(match.Groups["about"].Value);
                result.Add((match.Groups["kind"].Value, query.Success ? query.Groups["name"].Value : null, sentence.Replace("\n", " ")));
            }
        }

        return result;
    }
}

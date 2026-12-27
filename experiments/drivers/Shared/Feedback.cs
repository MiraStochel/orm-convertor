using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Experiments.Drivers.Shared;

/// <summary>
/// What a user who has the judge sees of a verdict, and nothing of the reference: the word of the
/// verdict, the level reached, the errors of the compiler and the framework, and for every item its
/// name and status, with the error of a failed item. It holds no rows, no row counts, no SQL and no
/// note of the judge, because those carry the reference. The schema the judge filled in is written
/// back as <c>{{schema}}</c>, and a path is cut to its file name. The same text is the feedback of a
/// repair round (<c>exp repair</c>) and the result of the tool <c>check</c> (<c>attempt make</c>).
/// It is built from the verdict after normalization, the verdict producers are compared on.
/// </summary>
internal sealed partial class Feedback
{
    /// <summary>At most this many errors of the whole are listed. The rest are counted.</summary>
    public const int MostErrors = 50;

    /// <summary>A text of an error is cut after this many characters.</summary>
    public const int LongestError = 4000;

    public string Text { get; }

    /// <summary>The verdict leaves something to repair: the whole below level 3, or an item that does not agree.</summary>
    public bool NeedsRepair { get; }

    public int Reached { get; }

    private Feedback(string text, bool needsRepair, int reached) => (Text, NeedsRepair, Reached) = (text, needsRepair, reached);

    [GeneratedRegex(@"(?:[A-Za-z]:)?(?:[^\s""'()\[\]<>,;|`]*[\\/])+(?<name>[A-Za-z_][^\s""'()\[\]<>,;|`\\/]*\.[A-Za-z0-9]{1,10})")]
    private static partial Regex PathWithFile();

    /// <summary>
    /// The feedback of a verdict file. <paramref name="inputItems"/> are the items of the input: one the
    /// verdict does not name is <c>missing</c>, as <c>items.tsv</c> counts it. Null where the input is not at hand.
    /// </summary>
    public static Feedback FromVerdict(string verdictJson, IReadOnlyCollection<string>? inputItems = null)
    {
        JsonObject verdict;
        try
        {
            verdict = JsonNode.Parse(verdictJson, documentOptions: new JsonDocumentOptions { AllowTrailingCommas = true, CommentHandling = JsonCommentHandling.Skip }) as JsonObject
                ?? throw new InvalidDataException("The verdict is no JSON object.");
        }
        catch (JsonException exception)
        {
            throw new InvalidDataException("The verdict is no JSON: " + exception.Message);
        }

        var attempt = Str(verdict["attempt"]) ?? string.Empty;
        string Clean(string text) => Scrub(text, attempt);

        var reached = verdict["reached"] is JsonValue level && level.TryGetValue<int>(out var number) ? number : 0;
        var word = Str(verdict["verdict"]) ?? "unknown";
        var errors = (verdict["errors"] as JsonArray ?? []).Select(Str).OfType<string>().Where(error => error.Trim().Length > 0).ToList();

        var items = new List<(string Name, string Status, string? Error)>();
        foreach (var item in (verdict["items"] as JsonArray ?? []).OfType<JsonObject>())
        {
            var name = Str(item["name"]) ?? string.Empty;
            if (name.Length == 0 || items.Any(known => string.Equals(known.Name, name, StringComparison.OrdinalIgnoreCase)))
            {
                continue;
            }

            items.Add((name, Str(item["status"]) is { Length: > 0 } status ? status : "missing", Str(item["error"])));
        }

        foreach (var name in inputItems ?? [])
        {
            if (!items.Any(known => string.Equals(known.Name, name, StringComparison.OrdinalIgnoreCase)))
            {
                items.Add((name, "missing", null));
            }
        }

        var text = new StringBuilder();
        text.Append($"The check gave the verdict `{word}` and reached level {reached} of 3 (0 unreadable, 1 every file read, 2 compiled, 3 the framework accepted the mapping and built the queries).\n");

        text.Append("\nErrors of the compiler and the framework:");
        if (errors.Count == 0)
        {
            text.Append(" none.\n");
        }
        else
        {
            text.Append('\n');
            foreach (var error in errors.Take(MostErrors))
            {
                text.Append(Bullet(Clean(error)));
            }

            if (errors.Count > MostErrors)
            {
                text.Append($"- … and {errors.Count - MostErrors} more errors.\n");
            }
        }

        text.Append("\nQueries:");
        if (items.Count == 0)
        {
            text.Append(" none is run for this task; the check ends when the framework accepts the mapping.\n");
        }
        else
        {
            text.Append('\n');
            foreach (var (name, status, error) in items)
            {
                text.Append(Bullet(status switch
                {
                    "agrees" => $"`{name}`: agrees. It returned the same rows as the source query.",
                    "differs" => $"`{name}`: differs. It returned other rows than the source query returns over the same data.",
                    "missing" => $"`{name}`: missing. No query method of that name was found.",
                    "failed" => $"`{name}`: failed." + (string.IsNullOrWhiteSpace(error) ? string.Empty : " " + Clean(error)),
                    _ => $"`{name}`: {status}.",
                }));
            }
        }

        var needsRepair = reached < 3 || items.Any(item => item.Status != "agrees");
        return new Feedback(text.ToString(), needsRepair, reached);
    }

    /// <summary>The schema both judges give an attempt: <c>x_</c> and the attempt with every other character than a letter or a digit as <c>_</c>, <c>_n</c> for the normalized judging, cut with a hash beyond 100 characters.</summary>
    public static string SchemaOf(string attempt, bool normalized)
    {
        var name = "x_" + Regex.Replace(attempt, "[^A-Za-z0-9]", "_") + (normalized ? "_n" : string.Empty);
        if (name.Length <= 100)
        {
            return name;
        }

        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(name)))[..8].ToLowerInvariant();
        return name[..91] + "_" + hash;
    }

    /// <summary>A text of a verdict of the attempt as it may be shown: without its schema names and without paths.</summary>
    internal static string Scrub(string text, string attempt) => Scrub(text, attempt.Length == 0 ? [] : [SchemaOf(attempt, true), SchemaOf(attempt, false)]);

    /// <summary>The schema names written back as the placeholder, a path cut to its file name, LF, bounded.</summary>
    private static string Scrub(string text, IReadOnlyList<string> schemas)
    {
        var result = text.Replace("\r\n", "\n").Replace('\r', '\n');
        foreach (var schema in schemas)
        {
            result = Regex.Replace(result, Regex.Escape(schema), "{{schema}}", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        }

        result = PathWithFile().Replace(result, match => match.Groups["name"].Value).Trim();
        return result.Length <= LongestError ? result : result[..LongestError] + " …";
    }

    /// <summary>One entry of a list. A line break inside it is kept, with the next lines indented.</summary>
    private static string Bullet(string text) => "- " + text.Replace("\n", "\n  ") + "\n";

    private static string? Str(JsonNode? node) => node is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;
}

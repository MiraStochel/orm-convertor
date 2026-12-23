using System.Text.Json;
using System.Text.RegularExpressions;

namespace Experiments.Drivers;

/// <summary>
/// The causes of the wrong attempts of a run, for a reader of the summary: every wrong attempt under
/// the signature of its error, which is the message without what names one input (positions, quoted
/// parts, names, numbers).
/// </summary>
internal static partial class Causes
{
    public const string OtherRows = "the query ran and returned other rows";
    public const string NoQuery = "no method of the query was found";
    public const string NoMessage = "(the verdict states no error)";

    private const int Longest = 170;

    [GeneratedRegex(@"^[^\s:]+\(\d+,\d+\): ")]
    private static partial Regex Position();

    [GeneratedRegex("'[^']*'|\"[^\"]*\"|`[^`]*`|\u201c[^\u201d]*\u201d|\u2018[^\u2019]*\u2019|<[^<>]*>")]
    private static partial Regex Quoted();

    [GeneratedRegex(@"\[[^\[\]]*\]|\([^()]*\)|\{[^{}]*\}")]
    private static partial Regex Bracketed();

    [GeneratedRegex(@"\bsymbol: +(\w+).*$")]
    private static partial Regex Symbol();

    [GeneratedRegex(@"\b(?:the parameter|property:|of:|entity:|class:|alias:|column|table|name:) +[A-Za-z_]\w*(?:\.\w+)*")]
    private static partial Regex AfterKind();

    [GeneratedRegex(@"[A-Za-z_][\w$]*(?:\.[A-Za-z_][\w$]*)+")]
    private static partial Regex Qualified();

    [GeneratedRegex(@"\b[A-Za-z]*[a-z][A-Z]\w*\b|\b\w*_\w*\b")]
    private static partial Regex Compound();

    [GeneratedRegex(@"(?<![A-Za-z\d.])\d+(?:[.,]\d+)*(?![A-Za-z\d])")]
    private static partial Regex Number();

    /// <summary>The message without what names one input. Exception types and compiler codes stay.</summary>
    public static string Signature(string? error)
    {
        if (string.IsNullOrWhiteSpace(error))
        {
            return NoMessage;
        }

        var text = Regex.Replace(error, @"\s+", " ").Trim();
        // Of a chain of exceptions the first says where it failed and the last why.
        var chain = text.Split(" ---> ");
        if (chain.Length > 2)
        {
            text = chain[0] + " ---> " + chain[^1];
        }

        text = Position().Replace(text, string.Empty);
        text = Symbol().Replace(text, "symbol: $1");
        text = Quoted().Replace(text, "…");
        string before;
        do
        {
            before = text;
            text = Bracketed().Replace(text, string.Empty);
        }
        while (text != before);

        text = AfterKind().Replace(text, match => match.Value[..(match.Value.LastIndexOf(' ') + 1)] + "…");
        text = Qualified().Replace(text, match => match.Value[(match.Value.LastIndexOf('.') + 1)..] is var last && IsType(last) ? last : "…");
        text = Compound().Replace(text, match => IsType(match.Value) ? match.Value : "…");
        text = Number().Replace(text, "N");
        text = Regex.Replace(text, @"…(?:[\s.,=]*…)+", "…");
        text = Regex.Replace(text, @"\s+([.,:;])", "$1");
        text = Regex.Replace(text, @":(\s*:)+", ":");
        text = Regex.Replace(text, @"\s+", " ").Trim().TrimEnd('.', ':', ' ');
        return text.Length <= Longest ? text : text[..Longest].TrimEnd() + " …";

        static bool IsType(string name) => name.EndsWith("Exception", StringComparison.Ordinal) || name.EndsWith("Error", StringComparison.Ordinal);
    }

    /// <summary>
    /// The level a wrong attempt stopped at and its causes: below level 3 the first error of the
    /// verdict (of its first item where the verdict lists none), at level 3 every distinct cause of
    /// its items that do not agree. Null where the attempt is correct or the verdict cannot be read.
    /// </summary>
    public static (int Level, IReadOnlyList<string> Signatures)? Of(string verdictFile)
    {
        if (!File.Exists(verdictFile))
        {
            return null;
        }

        try
        {
            using var document = JsonDocument.Parse(Text.Read(verdictFile), Text.TolerantJson);
            var root = document.RootElement;
            var level = root.TryGetProperty("reached", out var reached) && reached.ValueKind == JsonValueKind.Number ? reached.GetInt32() : 0;
            var items = root.TryGetProperty("items", out var list) && list.ValueKind == JsonValueKind.Array ? list.EnumerateArray().Where(item => item.ValueKind == JsonValueKind.Object).ToList() : [];
            if (level < 3)
            {
                var first = root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Array
                    ? errors.EnumerateArray().Select(Message).FirstOrDefault(message => message is { Length: > 0 })
                    : null;
                first ??= items.Select(item => Field(item, "error")).FirstOrDefault(message => message is { Length: > 0 });
                return (level, [Signature(first)]);
            }

            var signatures = items.Select(item => Field(item, "status") switch
            {
                Items.Agrees => null,
                Items.Differs => OtherRows,
                Items.Missing => NoQuery,
                _ => Signature(Field(item, "error")),
            }).OfType<string>().Distinct(StringComparer.Ordinal).ToList();
            return signatures.Count == 0 ? null : (level, signatures);
        }
        catch (JsonException)
        {
            return null;
        }

        static string? Field(JsonElement item, string name) => item.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

        static string? Message(JsonElement error) => error.ValueKind == JsonValueKind.String ? error.GetString() : error.ValueKind == JsonValueKind.Object ? Field(error, "message") ?? Field(error, "error") : null;
    }
}

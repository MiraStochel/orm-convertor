using System.Text.Json.Nodes;

namespace Experiments.Drivers;

/// <summary>What `exp` reads of a producer file: its protocol and channel, the variants and cells it can serve, and the training cutoff of its model.</summary>
internal static class ProducerFile
{
    /// <summary>
    /// The protocols that serve the variant `tools`: a model over an API runs the loop of tool calls,
    /// the tool takes the cell as one of `schema`. A client and a person through a package cannot be
    /// given the driver's tools (METHODOLOGY 4.3).
    /// </summary>
    public static readonly string[] ToolsProtocols = ["openai", "anthropic", "anthropic-batch", "orm-convertor-http"];

    /// <summary>The settings of the file, or null where there is none.</summary>
    public static JsonObject? Read(Layout layout, string key)
    {
        var file = Path.Combine(layout.Producers, key + ".json");
        return File.Exists(file) ? Text.ReadJsonObject(file) : null;
    }

    /// <summary>The protocol the file names, or null where there is no file or it names none.</summary>
    public static string? Protocol(Layout layout, string key) => Field(Read(layout, key), "protocol");

    /// <summary>The channel the file names, or null.</summary>
    public static string? Channel(Layout layout, string key) => Field(Read(layout, key), "channel");

    /// <summary>
    /// Whether the producer gets rows of the variant `tools`: its protocol serves them and its file does
    /// not say `"servesTools": false` (a model its vendor gives no function calling over the protocol).
    /// A producer without a file is given them: nothing says it cannot serve them.
    /// </summary>
    public static bool ServesTools(Layout layout, string key) =>
        (Protocol(layout, key) is not { } protocol || ToolsProtocols.Contains(protocol, StringComparer.Ordinal))
        && Field(Read(layout, key), "servesTools") != "false";

    /// <summary>
    /// Refuses a producer whose file says `"check": true` in a run that is not a rehearsal: a build of
    /// the working tree is no released version, and no reported number rests on it (METHODOLOGY 10).
    /// </summary>
    public static void RefuseChecks(Layout layout, IEnumerable<string> producers, bool isRehearsal)
    {
        if (!isRehearsal && producers.FirstOrDefault(key => Field(Read(layout, key), "check") == "true") is { } check)
        {
            throw new ExpException($"{check} is a check of a build that is no released version (\"check\" of its file). It takes part only in a rehearsal (`run init --as-rehearsal`).");
        }
    }

    /// <summary>`maxPromptCharacters`: the longest prompt the producer can take, in characters of the rendered prompt, or null for no bound.</summary>
    public static long? MaxPromptCharacters(Layout layout, string key)
    {
        var settings = Read(layout, key);
        if (settings?["maxPromptCharacters"] is not JsonValue value)
        {
            return null;
        }

        return value.TryGetValue<long>(out var count) && count > 0
            ? count
            : throw new ExpException($"producers/{key}.json: \"maxPromptCharacters\" is a whole number above 0.");
    }

    /// <summary>
    /// `trainingCutoff`: the training cutoff of the model as its vendor states it, `yyyy-mm` or
    /// `yyyy-mm-dd`, or null where the file states none.
    /// </summary>
    public static string? TrainingCutoff(Layout layout, string key)
    {
        var cutoff = Field(Read(layout, key), "trainingCutoff");
        return cutoff is null || IsCutoff(cutoff)
            ? cutoff
            : throw new ExpException($"producers/{key}.json: \"trainingCutoff\" is '{cutoff}', not a month (2026-06) or a day (2026-06-30).");
    }

    /// <summary>A month `yyyy-mm` or a day `yyyy-mm-dd`.</summary>
    public static bool IsCutoff(string text) =>
        DateOnly.TryParseExact(text, "yyyy-MM", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out _)
        || DateOnly.TryParseExact(text, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out _);

    /// <summary>
    /// Whether an input first public on <paramref name="firstPublic"/> was public by the cutoff: on or
    /// before its day, or in or before its month where the cutoff is a month.
    /// </summary>
    public static bool PublicByCutoff(string firstPublic, string cutoff) =>
        cutoff.Length == 7
            ? string.CompareOrdinal(firstPublic[..Math.Min(7, firstPublic.Length)], cutoff) <= 0
            : string.CompareOrdinal(firstPublic, cutoff) <= 0;

    private static string? Field(JsonObject? settings, string name) =>
        settings?[name]?.ToString() is { Length: > 0 } value ? value : null;
}

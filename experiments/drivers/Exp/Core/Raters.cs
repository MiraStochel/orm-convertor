using System.Text.Json.Nodes;

namespace Experiments.Drivers;

/// <summary>`raters` of `run.json`: who stands behind each name of `ratings.tsv`, a person or a model.</summary>
internal static class Raters
{
    public const string Person = "person";
    public const string Model = "model";

    /// <summary>Reads `person` or `model:&lt;model id&gt;` into the entry of a rater.</summary>
    public static JsonObject Parse(string text) =>
        text == Person ? new JsonObject { ["kind"] = Person }
        : text.StartsWith(Model + ":", StringComparison.Ordinal) && text[(Model.Length + 1)..].Trim() is { Length: > 0 } model ? new JsonObject { ["kind"] = Model, ["model"] = model }
        : throw new ExpException($"A rater is `person` or `model:<model id>`, not '{text}'.");

    public static bool IsPerson(JsonObject manifest, string rater) => manifest["raters"]?[rater]?["kind"]?.ToString() == Person;

    public static bool Known(JsonObject manifest, string rater) => manifest["raters"]?[rater] is JsonObject;

    public static string Describe(JsonObject manifest, string rater) => manifest["raters"]?[rater] is JsonObject entry
        ? entry["kind"]?.ToString() == Model ? $"a model, {entry["model"]}" : "a person"
        : "not stated";

    public static void Add(JsonObject manifest, string rater, JsonObject entry)
    {
        if (manifest["raters"] is not JsonObject raters)
        {
            manifest["raters"] = raters = [];
        }

        raters[rater] = entry;
    }
}

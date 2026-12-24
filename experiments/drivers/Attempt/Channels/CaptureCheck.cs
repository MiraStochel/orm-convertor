using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Experiments.Drivers.Attempts.Channels;

/// <summary>One text block of a captured request that is not the prompt: where it stood, its text with the volatile parts replaced, and the hash of that text.</summary>
internal sealed record ContextBlock(string Where, string Normalized, string Sha256)
{
    public int Characters => Normalized.Length;
}

/// <summary>What the check of a capture found.</summary>
internal sealed class CaptureFinding
{
    public List<string> Problems { get; } = [];

    public List<ContextBlock> Context { get; } = [];

    public int ModelRequests { get; set; }

    public int OtherRequests { get; set; }

    /// <summary>The requests that did not go to the model, as method and path without the query.</summary>
    public List<string> Others { get; } = [];

    public string? Model { get; set; }

    public bool PromptSeen { get; set; }
}

/// <summary>
/// What the producer file says the request to the model carries: the model, the output cap, the
/// effort and the kind of thinking. Null where the file does not set it, and then not compared.
/// </summary>
internal sealed record CaptureExpectation(string? Model, long? MaxTokens, string? Effort, string? Thinking)
{
    /// <summary>
    /// From the settings of a producer. The thinking is the type of <c>extra.thinking</c> where the
    /// file names one; where it names none and sets an effort, thinking must not be off.
    /// </summary>
    public static CaptureExpectation Of(Producer producer) =>
        new(producer.Model, producer.MaxTokens, producer.Effort, Json.Str(Json.Obj(producer.Extra, "thinking"), "type"));
}

/// <summary>
/// The check of what a client sent (protocol <c>client</c>). An attempt counts only when exactly one
/// request went to the model, a user message of it holds the prompt unchanged, it carries no tool,
/// every other text block is one of the blocks measured beforehand, and the request asks for the
/// model, the output cap, the effort and the thinking of the producer file: a client that falls back
/// to another model or another setting does not stand for the producer.
/// </summary>
internal sealed partial class CaptureCheck(string workingDirectory, IEnumerable<string> measured, IEnumerable<string> volatilePatterns)
{
    private readonly HashSet<string> measured = new(measured.Select(hash => hash.Trim().ToLowerInvariant()), StringComparer.Ordinal);

    private readonly List<Regex> patterns = [.. volatilePatterns.Select(pattern => new Regex(pattern, RegexOptions.CultureInvariant))];

    private readonly List<string> directoryForms = DirectoryForms(workingDirectory);

    [GeneratedRegex(@"[A-Za-z0-9._%+\-]+@[A-Za-z0-9\-]+(?:\.[A-Za-z0-9\-]+)+")]
    private static partial Regex Email();

    [GeneratedRegex(@"\b\d{4}-\d{2}-\d{2}(?:[T ]\d{2}:\d{2}(?::\d{2}(?:\.\d+)?)?(?:Z|[+\-]\d{2}:?\d{2})?)?")]
    private static partial Regex IsoDate();

    [GeneratedRegex(@"\b\d{1,2}/\d{1,2}/\d{4}\b|\b\d{1,2}\.\s?\d{1,2}\.\s?\d{4}\b")]
    private static partial Regex NumericDate();

    [GeneratedRegex(@"\b(?:(?:Mon|Tue|Wed|Thu|Fri|Sat|Sun)[a-z]*,?\s+)?(?:Jan|Feb|Mar|Apr|May|Jun|Jul|Aug|Sep|Oct|Nov|Dec)[a-z]*\.?\s+\d{1,2}(?:st|nd|rd|th)?,?\s+\d{4}\b|\b\d{1,2}(?:st|nd|rd|th)?\s+(?:Jan|Feb|Mar|Apr|May|Jun|Jul|Aug|Sep|Oct|Nov|Dec)[a-z]*\.?,?\s+\d{4}\b")]
    private static partial Regex NamedDate();

    /// <summary>
    /// The text of a block with its volatile parts replaced by placeholders: the working directory,
    /// e-mail addresses, dates, and whatever the producer file's own patterns match. The hash of a
    /// block is the SHA-256 of this text in UTF-8.
    /// </summary>
    public string Normalize(string text)
    {
        var result = Text.Lf(text);
        foreach (var form in directoryForms)
        {
            result = result.Replace(form, "<cwd>", StringComparison.OrdinalIgnoreCase);
        }

        result = Email().Replace(result, "<email>");
        result = IsoDate().Replace(result, "<date>");
        result = NumericDate().Replace(result, "<date>");
        result = NamedDate().Replace(result, "<date>");
        foreach (var pattern in patterns)
        {
            result = pattern.Replace(result, "<volatile>");
        }

        return result.Trim();
    }

    /// <summary>
    /// Checks the one request to the model. <paramref name="resumes"/> is the number of further
    /// requests the client made by itself after a reply reached the output cap: they are expected,
    /// and the first request, the only one whose reply is kept, is the one checked.
    /// </summary>
    public CaptureFinding Evaluate(IReadOnlyList<CapturedRequest> requests, string prompt, bool judgeContext, CaptureExpectation? settings = null, int resumes = 0)
    {
        var finding = new CaptureFinding();
        var model = requests.Where(request => request.IsModelRequest).ToList();
        finding.ModelRequests = model.Count;
        finding.OtherRequests = requests.Count - model.Count;
        foreach (var other in requests.Where(request => !request.IsModelRequest))
        {
            finding.Others.Add($"{other.Method} {other.Path}{(other.Body.Trim().Length == 0 ? ", no body" : string.Empty)}");

            // Another request that asks for a completion has tokens the usage of the reply may not hold.
            if (Json.TryParse(other.Body) is JsonObject otherBody && otherBody["messages"] is not null && !other.Path.TrimEnd('/').EndsWith("/count_tokens", StringComparison.Ordinal))
            {
                finding.Problems.Add($"the client sent another request with messages ({other.Method} {other.Path}{(Json.Str(otherBody, "model") is { } otherModel ? $", model {otherModel}" : string.Empty)})");
            }
        }

        if (model.Count != 1 + resumes)
        {
            finding.Problems.Add($"the capture saw {model.Count} requests to the model, not one" + (resumes == 0 ? string.Empty : $" and {resumes} after the output cap"));
            if (model.Count == 0)
            {
                return finding;
            }
        }

        if (Json.TryParse(model[0].Body) is not JsonObject body)
        {
            finding.Problems.Add("the captured request is not a JSON object");
            return finding;
        }

        finding.Model = Json.Str(body, "model");
        if (settings is not null)
        {
            Compare(finding, body, settings);
        }

        if (body["tools"] is JsonArray { Count: > 0 } tools)
        {
            finding.Problems.Add($"the request carries {tools.Count} tools");
        }

        if (body["mcp_servers"] is JsonArray { Count: > 0 } servers)
        {
            finding.Problems.Add($"the request carries {servers.Count} MCP servers");
        }

        var expected = Text.Lf(prompt).Trim();
        foreach (var (where, text) in Blocks(body["system"], "system", finding.Problems))
        {
            Add(finding, where, text, judgeContext);
        }

        var messages = body["messages"] as JsonArray ?? [];
        for (var i = 0; i < messages.Count; i++)
        {
            var role = Json.Str(messages[i], "role");
            if (role is not ("user" or "system"))
            {
                finding.Problems.Add($"the request carries a message of the role {role ?? "?"}");
            }

            foreach (var (where, text) in Blocks(messages[i]?["content"], $"messages[{i}]", finding.Problems))
            {
                if (role == "user" && !finding.PromptSeen && Text.Lf(text).Trim() == expected)
                {
                    finding.PromptSeen = true;
                    continue;
                }

                Add(finding, $"{where} ({role})", text, judgeContext);
            }
        }

        if (!finding.PromptSeen)
        {
            finding.Problems.Add("no user message carries the prompt unchanged");
        }

        return finding;
    }

    /// <summary>The settings of the captured request against those of the producer file.</summary>
    private static void Compare(CaptureFinding finding, JsonObject body, CaptureExpectation expected)
    {
        if (expected.Model is { } model && finding.Model != model)
        {
            finding.Problems.Add($"the request asks for the model {finding.Model ?? "(none)"}, the producer file for {model}");
        }

        var cap = Json.Long(body, "max_tokens");
        if (expected.MaxTokens is { } maxTokens && cap != maxTokens)
        {
            finding.Problems.Add($"the request has max_tokens {cap?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "(none)"}, the producer file {maxTokens}");
        }

        var effort = Json.Str(Json.Obj(body, "output_config"), "effort");
        if (expected.Effort is { } wanted && effort != wanted)
        {
            finding.Problems.Add($"the request has the effort {effort ?? "(none)"}, the producer file {wanted}");
        }

        var thinking = Json.Str(Json.Obj(body, "thinking"), "type");
        if (expected.Thinking is { } kind)
        {
            if (thinking != kind)
            {
                finding.Problems.Add($"the request has the thinking {thinking ?? "(none)"}, the producer file {kind}");
            }
        }
        else if (expected.Effort is not null && thinking is null or "disabled")
        {
            finding.Problems.Add($"the request has the thinking {thinking ?? "(none)"} while the producer file sets the effort {expected.Effort}");
        }
    }

    private void Add(CaptureFinding finding, string where, string text, bool judge)
    {
        var normalized = Normalize(text);
        var block = new ContextBlock(where, normalized, Text.Sha256(normalized));
        finding.Context.Add(block);
        if (judge && !measured.Contains(block.Sha256))
        {
            finding.Problems.Add($"{where} carries a block that was not measured ({block.Characters} characters, sha256 {block.Sha256[..12]}…): \"{Text.OneLine(normalized, 60)}\"");
        }
    }

    private static IEnumerable<(string Where, string Text)> Blocks(JsonNode? content, string where, List<string> problems)
    {
        switch (content)
        {
            case JsonValue value when value.TryGetValue<string>(out var text):
                yield return (where, text);
                break;
            case JsonArray parts:
                for (var i = 0; i < parts.Count; i++)
                {
                    var kind = Json.Str(parts[i], "type");
                    if (kind == "text" && Json.Str(parts[i], "text") is { } text)
                    {
                        yield return ($"{where}[{i}]", text);
                    }
                    else
                    {
                        problems.Add($"{where}[{i}] is a block of the type {kind ?? "?"}, not text");
                    }
                }

                break;
        }
    }

    /// <summary>The ways a client may write the working directory: as the system gives it, with forward slashes, with doubled backslashes, and as a POSIX path of a Windows drive.</summary>
    private static List<string> DirectoryForms(string directory)
    {
        var full = Path.GetFullPath(directory).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        var forms = new List<string> { full, full.Replace('\\', '/'), full.Replace("\\", "\\\\", StringComparison.Ordinal) };
        if (full.Length > 2 && full[1] == ':')
        {
            forms.Add($"/{char.ToLowerInvariant(full[0])}{full[2..].Replace('\\', '/')}");
        }

        return [.. forms.Distinct(StringComparer.Ordinal).OrderByDescending(form => form.Length)];
    }
}

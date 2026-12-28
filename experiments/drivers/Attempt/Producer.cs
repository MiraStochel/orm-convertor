using System.Text.Json.Nodes;

namespace Experiments.Drivers.Attempts;

/// <summary>A higher price of a request whose input tokens are above a threshold, applied to the whole request.</summary>
internal sealed record PriceTier(long InputTokens, decimal UsdPerMillionIn, decimal UsdPerMillionOut);

internal sealed record Prices(string? Date, string? Source, decimal UsdPerMillionIn, decimal UsdPerMillionOut, PriceTier? Above = null);

internal sealed record Machine(decimal Watts, decimal UsdPerKwh);

/// <summary>The settings of one producer, <c>producers/&lt;key&gt;.json</c>.</summary>
internal sealed class Producer
{
    public const string OpenAi = "openai";
    public const string Anthropic = "anthropic";
    public const string AnthropicBatch = "anthropic-batch";
    public const string Client = "client";
    public const string Tool = "orm-convertor-http";

    private static readonly string[] SecretNames = ["apikey", "api_key", "authorization", "token", "password", "secret"];

    public required string File { get; init; }

    public required string Key { get; init; }

    public required string Kind { get; init; }

    public required string Channel { get; init; }

    public required string Protocol { get; init; }

    public string? Url { get; init; }

    public string? Model { get; init; }

    public string? Version { get; init; }

    public double? Temperature { get; init; }

    public int? MaxTokens { get; init; }

    public string? Effort { get; init; }

    public long? Seed { get; init; }

    public string? ApiKeyVariable { get; init; }

    public Prices? Prices { get; private set; }

    public Machine? Machine { get; private set; }

    public JsonObject Extra { get; init; } = [];

    /// <summary><c>servesTools</c>: false where the vendor gives the model no function calling over the protocol. The producer then gets no cell of <c>tools</c>.</summary>
    public bool ServesTools { get; init; } = true;

    public static Producer Load(string file, string key) => Parse(ReadObject(file), file, key);

    /// <summary>The producer file as a JSON object.</summary>
    public static JsonObject ReadObject(string file)
    {
        if (!System.IO.File.Exists(file))
        {
            throw new DriverException($"{file} does not exist: a producer is a file of the folder producers.");
        }

        return Json.TryParse(System.IO.File.ReadAllText(file)) as JsonObject
            ?? throw new DriverException($"{file} is not a JSON object.");
    }

    /// <summary>The settings of a producer from its JSON object: a producer file, or the copy a run keeps of it (<c>producerSettings</c>). <paramref name="file"/> names where it was read in messages.</summary>
    public static Producer Parse(JsonObject root, string file, string key)
    {
        if (FindSecret(root) is { } secret)
        {
            throw new DriverException($"{file} holds {secret}: a key is never in a producer file. Name the environment variable in \"apiKeyVariable\".");
        }

        string Required(string name) => Json.Str(root, name) is { Length: > 0 } text ? text : throw new DriverException($"{file}: \"{name}\" is missing.");

        if (Required("key") != key)
        {
            throw new DriverException($"{file}: its \"key\" is {Required("key")}, not {key}.");
        }

        var temperature = Json.Decimal(root, "temperature");
        var maxTokens = Json.Long(root, "maxTokens");
        var prices = Json.Obj(root, "prices");
        var machine = Json.Obj(root, "machine");

        return new Producer
        {
            File = file,
            Key = key,
            Kind = Required("kind"),
            Channel = Required("channel"),
            Protocol = Required("protocol"),
            Url = Json.Str(root, "url")?.TrimEnd('/'),
            Model = Json.Str(root, "model"),
            Version = Json.Str(root, "version"),
            Temperature = temperature is null ? null : (double)temperature,
            MaxTokens = maxTokens is > 0 ? (int)maxTokens : null,
            Effort = Json.Str(root, "effort") is { Length: > 0 } effort ? effort : null,
            Seed = Json.Long(root, "seed"),
            ApiKeyVariable = Json.Str(root, "apiKeyVariable") is { Length: > 0 } variable ? variable : null,
            Prices = prices is null
                ? null
                : new Prices(
                    Json.Str(prices, "date"),
                    Json.Str(prices, "source"),
                    Json.Decimal(prices, "usdPerMillionIn") ?? throw new DriverException($"{file}: \"prices\" has no \"usdPerMillionIn\"."),
                    Json.Decimal(prices, "usdPerMillionOut") ?? throw new DriverException($"{file}: \"prices\" has no \"usdPerMillionOut\"."),
                    Tier(file, Json.Obj(prices, "above"))),
            Machine = machine is null
                ? null
                : new Machine(
                    Json.Decimal(machine, "watts") ?? throw new DriverException($"{file}: \"machine\" has no \"watts\"."),
                    Json.Decimal(machine, "usdPerKwh") ?? throw new DriverException($"{file}: \"machine\" has no \"usdPerKwh\".")),
            Extra = Json.Obj(root, "extra") ?? [],
            ServesTools = root["servesTools"]?.ToString() != "false",
        };
    }

    /// <summary>`prices.above`: the threshold in input tokens of one request and the prices of a request above it.</summary>
    private static PriceTier? Tier(string file, JsonObject? above) => above is null
        ? null
        : new PriceTier(
            Json.Long(above, "inputTokens") is > 0 and var threshold ? threshold : throw new DriverException($"{file}: \"prices.above\" has no \"inputTokens\" above 0."),
            Json.Decimal(above, "usdPerMillionIn") ?? throw new DriverException($"{file}: \"prices.above\" has no \"usdPerMillionIn\"."),
            Json.Decimal(above, "usdPerMillionOut") ?? throw new DriverException($"{file}: \"prices.above\" has no \"usdPerMillionOut\"."));

    /// <summary>
    /// The fields of <c>extra</c> that steer the driver around the request and do not change what is
    /// sent: the measured context of a client, the bounds of a usage window, pauses, the time bound,
    /// the pace of asking for a batch, where the client runs. A producer file may change them after the run copied it.
    /// </summary>
    public static readonly string[] OperationalExtra =
    [
        "measuredContext", "volatilePatterns", "stopAfterAttempts", "pauseSecondsBetweenAttempts", "stopAtUtilization",
        "stopAtUtilizationOf", "timeoutSeconds", "workingDirectory", "workingDirectoryVariable", "keepEnvironment", "instructionFiles",
        "pollSeconds",
    ];

    /// <summary>
    /// The fields in which two settings of one producer define another request: every field but
    /// <c>note</c>, <c>prices</c> and <c>machine</c> (the cost, read from the run's copy) and the
    /// operational fields of <c>extra</c>.
    /// </summary>
    public static List<string> RequestDifferences(JsonObject recorded, JsonObject current)
    {
        var skipped = new HashSet<string>(["note", "prices", "machine", "extra"], StringComparer.Ordinal);
        var differences = new List<string>();
        foreach (var name in recorded.Select(pair => pair.Key).Union(current.Select(pair => pair.Key)).Where(name => !skipped.Contains(name)).Order(StringComparer.Ordinal))
        {
            if (!JsonNode.DeepEquals(recorded[name], current[name]))
            {
                differences.Add(name);
            }
        }

        var recordedExtra = recorded["extra"] as JsonObject ?? [];
        var currentExtra = current["extra"] as JsonObject ?? [];
        foreach (var name in recordedExtra.Select(pair => pair.Key).Union(currentExtra.Select(pair => pair.Key)).Where(name => !OperationalExtra.Contains(name)).Order(StringComparer.Ordinal))
        {
            if (!JsonNode.DeepEquals(recordedExtra[name], currentExtra[name]))
            {
                differences.Add("extra." + name);
            }
        }

        return differences;
    }

    /// <summary>Prices the attempts by the price list and the machine rate of another copy of the settings: the one the run recorded.</summary>
    public void UseCostOf(Producer recorded)
    {
        Prices = recorded.Prices;
        Machine = recorded.Machine;
    }

    public string? ExtraString(string name) => Json.Str(Extra, name) is { Length: > 0 } text ? text : null;

    public long? ExtraLong(string name) => Json.Long(Extra, name);

    public decimal? ExtraDecimal(string name) => Json.Decimal(Extra, name);

    public bool ExtraBool(string name, bool fallback = false) => Json.Bool(Extra, name) ?? fallback;

    /// <summary>The key of the producer from the environment, or null where the file names no variable.</summary>
    public string? ApiKey()
    {
        if (ApiKeyVariable is null)
        {
            return null;
        }

        var key = Environment.GetEnvironmentVariable(ApiKeyVariable);
        return string.IsNullOrWhiteSpace(key)
            ? throw new DriverException($"The environment variable {ApiKeyVariable}, named by {File}, is not set.")
            : key.Trim();
    }

    private static string? FindSecret(JsonNode? node, string path = "")
    {
        switch (node)
        {
            case JsonObject item:
                foreach (var (name, value) in item)
                {
                    var here = path.Length == 0 ? name : $"{path}.{name}";
                    if (SecretNames.Contains(name.ToLowerInvariant()) && value is JsonValue)
                    {
                        return $"a field \"{here}\"";
                    }

                    if (FindSecret(value, here) is { } found)
                    {
                        return found;
                    }
                }

                return null;
            case JsonArray array:
                return array.Select(child => FindSecret(child, path)).FirstOrDefault(found => found is not null);
            case JsonValue value when value.TryGetValue<string>(out var text) && (text.StartsWith("sk-", StringComparison.Ordinal) || text.StartsWith("Bearer ", StringComparison.Ordinal)):
                return $"a value that looks like a key (\"{path}\")";
            default:
                return null;
        }
    }
}

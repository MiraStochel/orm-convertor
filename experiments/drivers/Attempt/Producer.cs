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

    public Prices? Prices { get; init; }

    public Machine? Machine { get; init; }

    public JsonObject Extra { get; init; } = [];

    public static Producer Load(string file, string key)
    {
        if (!System.IO.File.Exists(file))
        {
            throw new DriverException($"{file} does not exist: a producer is a file of the folder producers.");
        }

        var root = Json.TryParse(System.IO.File.ReadAllText(file)) as JsonObject
            ?? throw new DriverException($"{file} is not a JSON object.");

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
        };
    }

    /// <summary>`prices.above`: the threshold in input tokens of one request and the prices of a request above it.</summary>
    private static PriceTier? Tier(string file, JsonObject? above) => above is null
        ? null
        : new PriceTier(
            Json.Long(above, "inputTokens") is > 0 and var threshold ? threshold : throw new DriverException($"{file}: \"prices.above\" has no \"inputTokens\" above 0."),
            Json.Decimal(above, "usdPerMillionIn") ?? throw new DriverException($"{file}: \"prices.above\" has no \"usdPerMillionIn\"."),
            Json.Decimal(above, "usdPerMillionOut") ?? throw new DriverException($"{file}: \"prices.above\" has no \"usdPerMillionOut\"."));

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

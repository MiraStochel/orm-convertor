using System.Text.Json;

namespace Experiments.Judge;

/// <summary>A defect of the input, of the command line or of the database: no verdict is written.</summary>
internal sealed class JudgeException(string message, Exception? inner = null) : Exception(message, inner);

/// <summary>One item of input.json: a query, its arguments, the fields the caller reads and its reference.</summary>
internal sealed class Item
{
    public required string Name { get; init; }

    /// <summary>The name of the query the item calls: the item's own name unless input.json states `query`.</summary>
    public required string Query { get; init; }

    /// <summary>The arguments in the order input.json states them.</summary>
    public required List<KeyValuePair<string, JsonElement>> Args { get; init; }

    public bool Ordered { get; init; }

    public required List<string> Fields { get; init; }

    /// <summary>The path of the reference SQL, relative to the input folder.</summary>
    public required string Reference { get; init; }
}

/// <summary>An input folder: input.json, the fixture it names and the reference SQL of its items.</summary>
internal sealed class Input
{
    public required string Directory { get; init; }

    /// <summary>The identifier the verdict carries: the set and the input, as cells.tsv writes it.</summary>
    public required string Id { get; init; }

    public required string Source { get; init; }

    /// <summary>The full path of the fixture: DDL and rows, the schema as {{schema}}.</summary>
    public required string FixturePath { get; init; }

    public required List<Item> Items { get; init; }

    public static Input Load(string directory)
    {
        directory = Path.TrimEndingDirectorySeparator(Path.GetFullPath(directory));
        var manifest = Path.Combine(directory, "input.json");
        if (!File.Exists(manifest))
        {
            throw new JudgeException($"{directory} holds no input.json");
        }

        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(File.ReadAllText(manifest), new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true });
        }
        catch (JsonException exception)
        {
            throw new JudgeException($"{manifest} is no JSON document: {exception.Message}", exception);
        }

        using (document)
        {
            var root = document.RootElement;
            var set = Path.GetDirectoryName(directory) ?? directory;

            var items = new List<Item>();
            if (root.TryGetProperty("items", out var list) && list.ValueKind == JsonValueKind.Array)
            {
                foreach (var entry in list.EnumerateArray())
                {
                    var name = Text(entry, "name") ?? throw new JudgeException($"{manifest}: an item states no name");
                    if (!entry.TryGetProperty("fields", out var fields) || fields.ValueKind != JsonValueKind.Array || fields.GetArrayLength() == 0)
                    {
                        throw new JudgeException($"{manifest}: the item {name} states no fields");
                    }

                    var reference = Text(entry, "reference") ?? $"reference/{name}.sql";
                    var referencePath = Path.GetFullPath(Path.Combine(directory, reference));
                    if (!Within(referencePath, directory))
                    {
                        throw new JudgeException($"{manifest}: the reference of the item {name} lies outside the input folder");
                    }

                    if (!File.Exists(referencePath))
                    {
                        throw new JudgeException($"{manifest}: the reference {reference} of the item {name} does not exist");
                    }

                    items.Add(new Item
                    {
                        Name = name,
                        Query = Text(entry, "query") ?? name,
                        Args = entry.TryGetProperty("args", out var args) && args.ValueKind == JsonValueKind.Object
                            ? [.. args.EnumerateObject().Select(arg => new KeyValuePair<string, JsonElement>(arg.Name, arg.Value.Clone()))]
                            : [],
                        Ordered = entry.TryGetProperty("ordered", out var ordered) && ordered.ValueKind == JsonValueKind.True,
                        Fields = [.. fields.EnumerateArray().Select(field => field.GetString() ?? string.Empty)],
                        Reference = reference,
                    });
                }
            }

            // The fixture: fixture.sql of the input, or the file input.json names - of the input
            // itself or of _shared of its set. No other file stands in for it.
            var fixture = Path.GetFullPath(Path.Combine(directory, Text(root, "fixture") ?? "fixture.sql"));
            if (!Within(fixture, directory) && !Within(fixture, Path.Combine(set, "_shared")))
            {
                throw new JudgeException($"{manifest}: the fixture {fixture} lies neither in the input folder nor in _shared of its set");
            }

            if (items.Count > 0 && !File.Exists(fixture))
            {
                throw new JudgeException($"{manifest}: the fixture {fixture} does not exist");
            }

            return new Input
            {
                Directory = directory,
                Id = Path.GetFileName(set) + "/" + Path.GetFileName(directory),
                Source = Text(root, "source") ?? string.Empty,
                FixturePath = fixture,
                Items = items,
            };
        }
    }

    private static string? Text(JsonElement element, string property)
        => element.ValueKind == JsonValueKind.Object && element.TryGetProperty(property, out var value) && value.ValueKind == JsonValueKind.String && value.GetString() is { Length: > 0 } text
            ? text
            : null;

    private static bool Within(string path, string directory)
    {
        var root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(directory)) + Path.DirectorySeparatorChar;
        var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        return Path.GetFullPath(path).StartsWith(root, comparison);
    }
}

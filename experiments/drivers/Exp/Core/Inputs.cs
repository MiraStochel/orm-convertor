using System.Text.Json;
using System.Text.RegularExpressions;

namespace Experiments.Drivers;

internal sealed record InputFile(string File, string Lang);

internal sealed record InputArgument(string Name, JsonElement Value);

internal sealed record InputItem(
    string Name,
    string Query,
    IReadOnlyList<InputArgument> Args,
    bool Ordered,
    IReadOnlyList<string> Fields,
    string Returns,
    string Reference,
    string ReferenceVerified,
    string Role = "");

/// <summary>One input: `inputs/&lt;set&gt;/&lt;input&gt;/` with its `input.json`.</summary>
internal sealed class Input
{
    /// <summary>`&lt;set&gt;/&lt;input&gt;`, the name cells use.</summary>
    public required string Key { get; init; }

    public required string Folder { get; init; }

    public string Id { get; set; } = string.Empty;

    public string Population { get; set; } = string.Empty;

    public string Source { get; set; } = string.Empty;

    public string Kind { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    /// <summary>`origin.firstPublic`: the date the input was first public, or empty.</summary>
    public string FirstPublic { get; set; } = string.Empty;

    public string SchemaFile { get; set; } = string.Empty;

    public string FixtureFile { get; set; } = string.Empty;

    public List<InputFile> Files { get; } = [];

    public Dictionary<string, string> Call { get; } = new(StringComparer.Ordinal);

    /// <summary>The targets the input is made for. Empty: every target but the source.</summary>
    public List<string> Targets { get; } = [];

    public List<InputItem> Items { get; } = [];

    /// <summary>`NOTICE.md` and `LICENSE.txt` of the input, where it has them.</summary>
    public IEnumerable<string> Notices() =>
        new[] { "NOTICE.md", "LICENSE.txt" }.Select(name => Path.Combine(Folder, name)).Where(File.Exists);
}

/// <summary>Reads the inputs and checks them against the format of an input.</summary>
internal static partial class Inputs
{
    /// <summary>What a source file of an input must not hold: a note of the excerpt, or the words "the tool" (case-insensitive).</summary>
    [GeneratedRegex(@"Excerpt note|\bthe\s+tool\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex SourceNote();

    public static readonly string[] Populations = ["matrix", "external", "benchmark", "adversarial-model", "adversarial-tool", "untranslatable"];

    public static readonly string[] Languages = ["csharp", "java", "xml", "sql", "hql", "jpql"];

    private static readonly string[] Returns = ["entity", "projection"];

    private static readonly string[] Verified = ["source-run", "canonical", "unverified"];

    private static readonly string[] Fields = ["id", "population", "source", "stratum", "origin", "schema", "fixture", "files", "call", "targets", "items"];

    private static readonly string[] ItemFields = ["name", "query", "args", "ordered", "fields", "returns", "reference", "referenceVerified", "role"];

    /// <summary>An item made to fail (`trap`) and an item beside it that is made to succeed (`control`).</summary>
    public static readonly string[] Roles = ["trap", "control"];

    /// <summary>The populations whose items carry a `role`.</summary>
    public static readonly string[] WithRoles = ["adversarial-model", "adversarial-tool", "untranslatable"];

    private const string SchemaPlaceholder = "{{schema}}";

    [GeneratedRegex(@"^[A-Za-z_][A-Za-z0-9_]*$")]
    private static partial Regex Identifier();

    [GeneratedRegex(@"^\d{4}-\d{2}-\d{2}$")]
    private static partial Regex Date();

    /// <summary>The keys of every input under the root, in ordinal order. A folder whose name starts with `_` or `.` holds no input.</summary>
    public static List<string> Keys(string root)
    {
        if (!Directory.Exists(root))
        {
            throw new ExpException($"{root}: the folder of the inputs was not found.");
        }

        var keys = new List<string>();
        foreach (var set in Directory.GetDirectories(root).Where(Visible))
        {
            keys.AddRange(Directory.GetDirectories(set).Where(Visible).Select(input => $"{Path.GetFileName(set)}/{Path.GetFileName(input)}"));
        }

        keys.Sort(StringComparer.Ordinal);
        return keys;

        static bool Visible(string folder) => Path.GetFileName(folder) is var name && !name.StartsWith('_') && !name.StartsWith('.');
    }

    /// <summary>Every input under the root. Problems are added to the list, one line each.</summary>
    public static List<Input> LoadAll(string root, Frameworks frameworks, List<string> problems) =>
        [.. Keys(root).Select(key => Read(root, key, frameworks, problems))];

    /// <summary>
    /// The source files of an input that hold a note of the excerpt or the words "the tool" (case
    /// ignored): such a comment reaches the prompt (METHODOLOGY 3.2). A problem `exp inputs check`
    /// reports; it does not keep an input from being read, so an input frozen with one is still judged.
    /// </summary>
    public static IEnumerable<string> SourceNotes(string root, string key)
    {
        var folder = Path.Combine(root, key.Replace('/', Path.DirectorySeparatorChar));
        // The DDL of schema.sql is the database section of a prompt of the variant schema.
        var schema = Path.Combine(folder, "schema.sql");
        if (File.Exists(schema) && SourceNote().Match(File.ReadAllText(schema)) is { Success: true } inSchema)
        {
            yield return $"{key}: schema.sql holds the text '{inSchema.Value}': the DDL reaches the prompt, so it carries no note of the excerpt and no word of the tool.";
        }

        var files = Path.Combine(folder, "files");
        if (!Directory.Exists(files))
        {
            yield break;
        }

        foreach (var source in Directory.EnumerateFiles(files, "*", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
        {
            if (SourceNote().Match(File.ReadAllText(source)) is { Success: true } note)
            {
                yield return $"{key}: files/{Path.GetRelativePath(files, source).Replace('\\', '/')} holds the text '{note.Value}': a source file carries no note of the excerpt and no word of the tool.";
            }
        }
    }

    /// <summary>
    /// The items whose `role` does not fit the population: none in a population that has roles, or one
    /// in a population that has none. A problem `exp inputs check` reports; an input frozen before the
    /// field existed is still read.
    /// </summary>
    public static IEnumerable<string> RoleProblems(Input input) => input.Items
        .Where(item => WithRoles.Contains(input.Population) == (item.Role.Length == 0))
        .Select(item => item.Role.Length == 0
            ? $"{input.Key}: item {item.Name} states no `role`, which an item of the population {input.Population} has ({string.Join(" or ", Roles)})."
            : $"{input.Key}: item {item.Name} states a `role`, which the population {input.Population} does not have.");

    /// <summary>One input, which must be free of problems.</summary>
    public static Input Load(string root, string key, Frameworks frameworks)
    {
        var problems = new List<string>();
        var input = Read(root, key, frameworks, problems);
        return problems.Count == 0 ? input : throw new ExpException($"{problems[0]} (`exp inputs check` lists every problem.)");
    }

    private static Input Read(string root, string key, Frameworks frameworks, List<string> problems)
    {
        var folder = Path.Combine(root, key.Replace('/', Path.DirectorySeparatorChar));
        var input = new Input { Key = key, Folder = folder };
        void Problem(string message) => problems.Add($"{key}: {message}");

        var file = Path.Combine(folder, "input.json");
        if (!File.Exists(file))
        {
            Problem("input.json is missing.");
            return input;
        }

        JsonElement root_;
        try
        {
            using var document = JsonDocument.Parse(Text.Read(file), Text.TolerantJson);
            root_ = document.RootElement.Clone();
        }
        catch (JsonException exception)
        {
            Problem($"input.json is not valid JSON: {exception.Message}");
            return input;
        }

        if (root_.ValueKind != JsonValueKind.Object)
        {
            Problem("input.json is not a JSON object.");
            return input;
        }

        foreach (var property in root_.EnumerateObject().Where(property => !Fields.Contains(property.Name)))
        {
            Problem($"unknown field `{property.Name}`.");
        }

        string? String(JsonElement parent, string name, string where, bool required = true)
        {
            if (parent.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String && value.GetString()!.Length > 0)
            {
                return value.GetString();
            }

            if (required || (parent.TryGetProperty(name, out value) && value.ValueKind != JsonValueKind.Null))
            {
                Problem($"`{where}{name}` must be a non-empty string.");
            }

            return null;
        }

        var folderName = Path.GetFileName(folder);
        input.Id = String(root_, "id", "") ?? string.Empty;
        if (input.Id.Length > 0 && input.Id != folderName)
        {
            Problem($"`id` is '{input.Id}', the folder is '{folderName}'.");
        }

        input.Population = String(root_, "population", "") ?? string.Empty;
        if (input.Population.Length > 0 && !Populations.Contains(input.Population))
        {
            Problem($"`population` is '{input.Population}'. Known: {string.Join(", ", Populations)}.");
        }

        input.Source = String(root_, "source", "") ?? string.Empty;
        if (input.Source.Length > 0 && !frameworks.Has(input.Source))
        {
            Problem($"`source` is '{input.Source}', which is none of the six frameworks.");
        }

        if (root_.TryGetProperty("stratum", out var stratum) && stratum.ValueKind == JsonValueKind.Object)
        {
            input.Kind = String(stratum, "kind", "stratum.") ?? string.Empty;
            input.Category = String(stratum, "category", "stratum.") ?? string.Empty;
        }
        else
        {
            Problem("`stratum` must be an object with `kind` and `category`.");
        }

        if (root_.TryGetProperty("origin", out var origin) && origin.ValueKind == JsonValueKind.Object)
        {
            String(origin, "from", "origin.");
            if (String(origin, "firstPublic", "origin.") is { } firstPublic
                && !(Date().IsMatch(firstPublic) && DateOnly.TryParseExact(firstPublic, "yyyy-MM-dd", out _)))
            {
                Problem($"`origin.firstPublic` is '{firstPublic}', not a date of the form 2026-07-06.");
            }

            input.FirstPublic = String(origin, "firstPublic", "origin.", required: false) ?? string.Empty;
        }
        else
        {
            Problem("`origin` must be an object with `from`.");
        }

        input.SchemaFile = Shared(String(root_, "schema", "", required: false), "schema.sql", "schema");
        input.FixtureFile = Shared(String(root_, "fixture", "", required: false), "fixture.sql", "fixture");

        if (root_.TryGetProperty("files", out var files) && files.ValueKind == JsonValueKind.Array && files.GetArrayLength() > 0)
        {
            foreach (var entry in files.EnumerateArray())
            {
                if (entry.ValueKind != JsonValueKind.Object)
                {
                    Problem("an entry of `files` is not an object.");
                    continue;
                }

                var name = String(entry, "file", "files[].");
                var lang = String(entry, "lang", "files[].");
                if (name is null || lang is null)
                {
                    continue;
                }

                if (!Languages.Contains(lang))
                {
                    Problem($"file '{name}' has the lang '{lang}'. Known: {string.Join(", ", Languages)}.");
                }

                if (!Inside(Path.Combine(folder, "files"), Path.Combine(folder, "files", name)))
                {
                    Problem($"file '{name}' leaves the folder files/.");
                }
                else if (!File.Exists(Path.Combine(folder, "files", name)))
                {
                    Problem($"files/{name} is missing.");
                }
                else if (input.Files.Any(known => known.File == name))
                {
                    Problem($"file '{name}' is listed twice.");
                }
                else
                {
                    input.Files.Add(new InputFile(name, lang));
                }
            }
        }
        else
        {
            Problem("`files` must be a non-empty array.");
        }

        if (root_.TryGetProperty("call", out var call))
        {
            if (call.ValueKind != JsonValueKind.Object)
            {
                Problem("`call` must be an object of texts by target.");
            }
            else
            {
                foreach (var property in call.EnumerateObject())
                {
                    if (!frameworks.Has(property.Name))
                    {
                        Problem($"`call` names '{property.Name}', which is none of the six frameworks.");
                    }
                    else if (property.Value.ValueKind != JsonValueKind.String || string.IsNullOrWhiteSpace(property.Value.GetString()))
                    {
                        Problem($"`call.{property.Name}` must be a non-empty string.");
                    }
                    else
                    {
                        input.Call[property.Name] = property.Value.GetString()!;
                    }
                }
            }
        }

        if (root_.TryGetProperty("targets", out var targets))
        {
            if (targets.ValueKind != JsonValueKind.Array || targets.GetArrayLength() == 0
                || targets.EnumerateArray().Any(target => target.ValueKind != JsonValueKind.String))
            {
                Problem("`targets` must be a non-empty array of frameworks.");
            }
            else
            {
                foreach (var target in targets.EnumerateArray().Select(target => target.GetString()!))
                {
                    if (!frameworks.Has(target))
                    {
                        Problem($"`targets` names '{target}', which is none of the six frameworks.");
                    }
                    else if (target == input.Source)
                    {
                        Problem($"`targets` names '{target}', the source of the input.");
                    }
                    else if (input.Targets.Contains(target))
                    {
                        Problem($"`targets` names '{target}' twice.");
                    }
                    else
                    {
                        input.Targets.Add(target);
                    }
                }
            }
        }

        if (root_.TryGetProperty("items", out var items))
        {
            if (items.ValueKind != JsonValueKind.Array)
            {
                Problem("`items` must be an array.");
            }
            else
            {
                foreach (var entry in items.EnumerateArray())
                {
                    if (Item(entry) is { } item)
                    {
                        input.Items.Add(item);
                    }
                }
            }
        }

        if (input.Population is "external" or "benchmark" && !File.Exists(Path.Combine(folder, "NOTICE.md")))
        {
            Problem($"an input of the population {input.Population} needs a NOTICE.md.");
        }

        return input;

        // A schema or fixture file: the input's own, or a named file of the input or of `_shared` of its set.
        string Shared(string? named, string fallback, string field)
        {
            var path = Path.GetFullPath(Path.Combine(folder, named ?? fallback));
            var shared = Path.Combine(Path.GetDirectoryName(folder)!, "_shared");
            if (named is not null && !Inside(folder, path) && !Inside(shared, path))
            {
                Problem($"`{field}` names '{named}', which is neither in the input nor in _shared of its set.");
            }
            else if (!File.Exists(path))
            {
                Problem($"{named ?? fallback} is missing.");
            }
            else if (!Text.Read(path).Contains(SchemaPlaceholder, StringComparison.Ordinal))
            {
                Problem($"{named ?? fallback} never writes the schema as {SchemaPlaceholder}.");
            }

            return path;
        }

        InputItem? Item(JsonElement entry)
        {
            if (entry.ValueKind != JsonValueKind.Object)
            {
                Problem("an entry of `items` is not an object.");
                return null;
            }

            var name = String(entry, "name", "items[].");
            if (name is null)
            {
                return null;
            }

            var before = problems.Count;
            foreach (var property in entry.EnumerateObject().Where(property => !ItemFields.Contains(property.Name)))
            {
                Problem($"item {name}: unknown field `{property.Name}`.");
            }

            if (!Identifier().IsMatch(name))
            {
                Problem($"item '{name}': the name is no identifier.");
            }

            if (input.Items.Any(known => known.Name == name))
            {
                Problem($"item {name} is listed twice.");
            }

            var query = String(entry, "query", $"items[{name}].", required: false);
            if (query is not null && !Identifier().IsMatch(query))
            {
                Problem($"item {name}: the query '{query}' is no identifier.");
            }

            var args = new List<InputArgument>();
            if (entry.TryGetProperty("args", out var arguments))
            {
                if (arguments.ValueKind != JsonValueKind.Object)
                {
                    Problem($"item {name}: `args` must be an object.");
                }
                else
                {
                    foreach (var argument in arguments.EnumerateObject())
                    {
                        var scalar = argument.Value.ValueKind is JsonValueKind.Number or JsonValueKind.String or JsonValueKind.True or JsonValueKind.False or JsonValueKind.Null;
                        var array = argument.Value.ValueKind == JsonValueKind.Array
                            && argument.Value.EnumerateArray().All(element => element.ValueKind is JsonValueKind.Number or JsonValueKind.String or JsonValueKind.True or JsonValueKind.False or JsonValueKind.Null);
                        if (!scalar && !array)
                        {
                            Problem($"item {name}: the argument `{argument.Name}` is neither a number, a string, a boolean, null nor an array of them.");
                        }

                        args.Add(new InputArgument(argument.Name, argument.Value));
                    }
                }
            }

            var ordered = false;
            if (entry.TryGetProperty("ordered", out var order) && order.ValueKind is JsonValueKind.True or JsonValueKind.False)
            {
                ordered = order.GetBoolean();
            }
            else
            {
                Problem($"item {name}: `ordered` must be true or false.");
            }

            var fields = new List<string>();
            if (entry.TryGetProperty("fields", out var list) && list.ValueKind == JsonValueKind.Array && list.GetArrayLength() > 0
                && list.EnumerateArray().All(field => field.ValueKind == JsonValueKind.String && field.GetString()!.Length > 0))
            {
                fields.AddRange(list.EnumerateArray().Select(field => field.GetString()!));
            }
            else
            {
                Problem($"item {name}: `fields` must be a non-empty array of names.");
            }

            var returns = String(entry, "returns", $"items[{name}].");
            if (returns is not null && !Returns.Contains(returns))
            {
                Problem($"item {name}: `returns` is '{returns}', not entity or projection.");
            }

            var reference = String(entry, "reference", $"items[{name}].");
            if (reference is not null)
            {
                var path = Path.Combine(folder, reference);
                if (!Inside(folder, path))
                {
                    Problem($"item {name}: the reference '{reference}' leaves the input.");
                }
                else if (!File.Exists(path))
                {
                    Problem($"item {name}: {reference} is missing.");
                }
            }

            var verified = String(entry, "referenceVerified", $"items[{name}].");
            if (verified is not null && !Verified.Contains(verified))
            {
                Problem($"item {name}: `referenceVerified` is '{verified}'. Known: {string.Join(", ", Verified)}.");
            }

            var role = String(entry, "role", $"items[{name}].", required: false);
            if (role is not null && !Roles.Contains(role))
            {
                Problem($"item {name}: `role` is '{role}'. Known: {string.Join(", ", Roles)}.");
            }

            return problems.Count == before
                ? new InputItem(name, query ?? name, args, ordered, fields, returns!, reference!, verified!, role ?? string.Empty)
                : null;
        }
    }

    private static bool Inside(string folder, string path)
    {
        var relative = Path.GetRelativePath(Path.GetFullPath(folder), Path.GetFullPath(path));
        return !relative.StartsWith("..", StringComparison.Ordinal) && !Path.IsPathRooted(relative);
    }
}

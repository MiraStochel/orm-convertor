using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Experiments.Drivers;

/// <summary>A prompt template: the note before the first section is dropped, the sections are kept by name.</summary>
internal sealed partial class Template
{
    public string Id { get; }

    public string Prompt { get; }

    private readonly Dictionary<string, string> sections = new(StringComparer.Ordinal);

    [GeneratedRegex(@"^=== (.+) ===$")]
    private static partial Regex Section();

    private Template(string id, string text)
    {
        Id = id;
        string? name = null;
        var lines = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        foreach (var line in Text.Normalize(text).Split('\n'))
        {
            if (Section().Match(line) is { Success: true } match)
            {
                name = match.Groups[1].Value;
                if (!lines.TryAdd(name, []))
                {
                    throw new ExpException($"The template {id} has the section '{name}' twice.");
                }
            }
            else if (name is not null)
            {
                lines[name].Add(line);
            }
        }

        foreach (var (section, content) in lines)
        {
            sections[section] = string.Join('\n', content).Trim();
        }

        Prompt = sections.TryGetValue("prompt", out var prompt) ? prompt : throw new ExpException($"The template {id} has no section '=== prompt ==='.");
    }

    public static Template Parse(string id, string text) => new(id, text);

    public static Template Load(Layout layout, string id)
    {
        var file = Path.Combine(layout.Prompts, id + ".md");
        return File.Exists(file) ? new Template(id, Text.Read(file)) : throw new ExpException($"The template {id} was not found in prompts/.");
    }

    public string Shape(string framework) =>
        sections.TryGetValue("shape " + framework, out var shape) ? shape : throw new ExpException($"The template {Id} has no section '=== shape {framework} ==='.");
}

/// <summary>Renders the prompt of a cell from a template, the frameworks and an input.</summary>
internal sealed partial class Renderer(Frameworks frameworks, IReadOnlyList<string> forbidden)
{
    public const string Schema = "schema";
    public const string NoSchema = "no-schema";

    [GeneratedRegex(@"\{\{[A-Z_]+\}\}")]
    private static partial Regex Slot();

    [GeneratedRegex(@"^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(\.\d+)?$")]
    private static partial Regex Moment();

    [GeneratedRegex(@"^[0-9A-Fa-f]{8}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{12}$")]
    private static partial Regex Guid();

    [GeneratedRegex(@"^-?\d+$")]
    private static partial Regex Whole();

    /// <summary>
    /// The prompt as it is sent: LF, one line break at the end. Every slot of the template is
    /// filled in one pass, so a slot name inside an inserted text - a source file, the DDL, a
    /// call description - stays as it stands.
    /// </summary>
    public string Render(Template template, Input input, string targetId, string variant)
    {
        var source = frameworks.Get(input.Source);
        var target = frameworks.Get(targetId);
        var hasDatabase = template.Prompt.Contains("{{DATABASE}}", StringComparison.Ordinal);
        if (variant == Schema && !hasDatabase)
        {
            throw new ExpException($"The template {template.Id} has no slot {{{{DATABASE}}}}, which the variant {Schema} needs.");
        }

        if (variant != Schema && hasDatabase)
        {
            throw new ExpException($"The template {template.Id} has the slot {{{{DATABASE}}}}, which only the variant {Schema} fills.");
        }

        var values = new Dictionary<string, Func<string>>(StringComparer.Ordinal)
        {
            ["{{SOURCE}}"] = () => source.Name,
            ["{{SOURCE_VERSION}}"] = () => source.Version,
            ["{{TARGET}}"] = () => target.Name,
            ["{{TARGET_VERSION}}"] = () => target.Version,
            ["{{DIALECT}}"] = () => frameworks.Dialect,
            ["{{SHAPE}}"] = () => template.Shape(target.Id),
            ["{{ROLES}}"] = () => Enumerate(target.Roles.Select(role => $"`{role}`")),
            ["{{CALL}}"] = () => input.Call.TryGetValue(target.Id, out var call) ? Text.Normalize(call).Trim() : Call(input, target),
            ["{{DATABASE}}"] = () => Block("sql", Text.Read(input.SchemaFile)),
            ["{{INPUT}}"] = () => string.Join("\n\n", input.Files.Select(file =>
                $"FILE: {file.File}\n{Block(file.Lang, Text.Read(Path.Combine(input.Folder, "files", file.File)))}")),
        };

        var prompt = Slot().Replace(template.Prompt, match => values.TryGetValue(match.Value, out var value)
            ? value()
            : throw new ExpException($"The template {template.Id} has the unknown slot {match.Value}.")) + "\n";

        foreach (var name in forbidden)
        {
            if (prompt.Contains(name, StringComparison.OrdinalIgnoreCase))
            {
                throw new ExpException($"The prompt of {input.Key} for {target.Id} ({variant}) holds the forbidden name '{name}'.");
            }
        }

        return prompt;
    }

    /// <summary>One fenced block. The fence is longer than the longest run of backticks in the content.</summary>
    private static string Block(string tag, string content)
    {
        var body = content.TrimEnd();
        var longest = 0;
        var run = 0;
        foreach (var character in body)
        {
            run = character == '`' ? run + 1 : 0;
            longest = Math.Max(longest, run);
        }

        var fence = new string('`', Math.Max(3, longest + 1));
        return $"{fence}{tag}\n{body}\n{fence}";
    }

    /// <summary>
    /// How the caller calls the queries, written from the items of the input: the first parameter
    /// of the target, then for every item its name, its arguments with their types, the fields
    /// the caller reads, whether a row is an entity or a projection, and whether order is compared.
    /// </summary>
    public static string Call(Input input, Framework target)
    {
        var handle = target.FirstParameter;
        var opening = handle is null
            ? "Each mapper method takes one parameter for each parameter of its source query, under the name the source gives it."
            : $"Each query method takes {handle} first and then one parameter for each parameter of its source query, under the name the source gives it.";
        if (input.Items.Count == 0)
        {
            return opening + " The caller compiles the translation and lets the framework accept it.";
        }

        var text = new StringBuilder(opening);
        text.Append(" The caller compiles the translation, runs every query below and compares its rows with the rows the source query returns over the same data.\n");
        // Several items may call one query with other arguments: the query is described once, and
        // an argument that is null in the first call takes its type from a call that gives a value.
        foreach (var calls in input.Items.GroupBy(item => item.Query, StringComparer.Ordinal))
        {
            var item = calls.First();
            var name = target.Language == "java" ? char.ToLowerInvariant(item.Query[0]) + item.Query[1..] : item.Query;
            var arguments = item.Args.Count == 0 ? null : Enumerate(item.Args.Select(argument =>
            {
                var values = calls.SelectMany(call => call.Args).Where(other => other.Name == argument.Name).Select(other => other.Value).ToList();
                var stated = values.FirstOrDefault(value => value.ValueKind != JsonValueKind.Null, argument.Value);
                var nullable = values.Any(value => value.ValueKind == JsonValueKind.Null) && stated.ValueKind != JsonValueKind.Null;
                return $"`{argument.Name}` ({TypeWords(stated)}{(nullable ? ", which may be null" : string.Empty)})";
            }));
            text.Append("\n- `").Append(name).Append("`: ");
            text.Append(handle is null
                ? arguments is null ? "The caller calls the mapper method with no argument." : $"The caller calls the mapper method with exactly these arguments, in this order: {arguments}."
                : arguments is null ? $"The caller passes {handle} and no other argument." : $"The caller passes {handle} first and then exactly these arguments, in this order: {arguments}.");
            text.Append(" It reads every row of the result by these fields, in this order: ").Append(string.Join(", ", item.Fields.Select(field => $"`{field}`"))).Append(". ");
            text.Append(item.Returns == "projection"
                ? target.Projection
                : "The query returns whole entities: each row is an instance of the entity class, read by its properties.");
            text.Append(item.Ordered ? " The order of the rows is compared." : " The order of the rows is not compared.");
        }

        return text.ToString();
    }

    /// <summary>The type of an argument as its JSON value shows it.</summary>
    internal static string TypeWords(JsonElement value) => value.ValueKind switch
    {
        JsonValueKind.Array => value.EnumerateArray().Select(Plural).Distinct().ToList() is [{ } elements] ? $"a list of {elements}" : "a list",
        JsonValueKind.Number => Whole().IsMatch(value.GetRawText()) ? "an integer" : "a decimal number",
        JsonValueKind.String when Moment().IsMatch(value.GetString()!) => "a date and time",
        JsonValueKind.String when Guid().IsMatch(value.GetString()!) => "a GUID",
        JsonValueKind.String => "a string",
        JsonValueKind.True or JsonValueKind.False => "a boolean",
        _ => "a null value",
    };

    private static string? Plural(JsonElement value) => TypeWords(value) switch
    {
        "an integer" => "integers",
        "a decimal number" => "decimal numbers",
        "a date and time" => "dates and times",
        "a GUID" => "GUIDs",
        "a string" => "strings",
        "a boolean" => "booleans",
        _ => null,
    };

    /// <summary>`a`, `a and b`, `a, b and c`.</summary>
    internal static string Enumerate(IEnumerable<string> parts)
    {
        var list = parts.ToList();
        return list.Count switch
        {
            0 => string.Empty,
            1 => list[0],
            _ => string.Join(", ", list.Take(list.Count - 1)) + " and " + list[^1],
        };
    }
}

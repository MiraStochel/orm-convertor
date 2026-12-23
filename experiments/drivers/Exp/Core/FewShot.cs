using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Experiments.Drivers;

/// <summary>
/// The worked example of the variant `few-shot` (FORMATS 4.2): `prompts/few-shot/harbour/` holds the
/// tables, the queries and their reference SQL in the form of an input the judges read, and
/// `prompts/few-shot/&lt;Framework&gt;/reply.md` the same classes and queries written for a framework, in
/// the form of a reply. A direction is shown by the files of the source framework and the reply of
/// the target framework, with <see cref="Shown"/> of the queries.
/// </summary>
internal sealed partial class FewShot
{
    /// <summary>The queries a prompt shows. The set has one more, so that a query like the measured one is left out.</summary>
    public const int Shown = 3;

    /// <summary>The roles that hold the text of a query beside its method: part of a reply, not of source files.</summary>
    private static readonly string[] TextRoles = ["HqlQuery", "JpqlQuery", "SqlQuery"];

    private readonly string folder;
    private readonly string schema;
    private readonly List<(string Name, string Skeleton)> queries = [];
    private readonly Dictionary<string, List<ReplyFile>> replies = new(StringComparer.Ordinal);
    private readonly Regex names;

    /// <summary>A file of a reply: its name, its role, the tag of its fence and its content.</summary>
    internal sealed record ReplyFile(string Name, string Role, string Tag, string Content);

    [GeneratedRegex(@"^FILE: (?<name>[^|\n]+?) \| (?<role>\w+)\n(?<fence>`{3,})(?<tag>\w*)\n(?<content>.*?)\n\k<fence>$", RegexOptions.Multiline | RegexOptions.Singleline)]
    private static partial Regex File_();

    [GeneratedRegex(@"\bCREATE\s+TABLE\s+(?:\[?\{\{schema\}\}\]?\.)?\[?(?<name>\w+)", RegexOptions.IgnoreCase)]
    private static partial Regex Table();

    [GeneratedRegex(@"\bclass\s+(?<name>\w+)(?!\w*=)")]
    private static partial Regex Class();

    [GeneratedRegex(@"'(?:[^']|'')*'|\d+(?:\.\d+)?|[@#]\w+|\[[^\]]+\]|\{\{schema\}\}|\w+|<=|>=|<>|!=|[^\s\w]")]
    private static partial Regex Token();

    private static string FolderOf(Layout layout) => Path.Combine(layout.Prompts, "few-shot");

    public static bool Exists(Layout layout) => Directory.Exists(FolderOf(layout));

    public static FewShot Load(Layout layout) => new(FolderOf(layout));

    private FewShot(string folder)
    {
        this.folder = folder;
        var set = Path.Combine(folder, "harbour");
        var manifest = Path.Combine(set, "input.json");
        if (!File.Exists(manifest))
        {
            throw new ExpException($"{manifest}: the examples of the variant {Renderer.Examples} were not found.");
        }

        schema = Text.Read(Path.Combine(set, "schema.sql")).Trim();
        foreach (var item in (Text.ReadJsonObject(manifest)["items"] as JsonArray ?? []).OfType<JsonObject>())
        {
            queries.Add((item["name"]!.ToString(), Skeleton(Text.Read(Path.Combine(set, item["reference"]!.ToString())))));
        }

        var words = Table().Matches(schema).Select(match => match.Groups["name"].Value).Concat(queries.Select(query => query.Name)).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var reply in Directory.EnumerateDirectories(folder).Select(directory => Path.Combine(directory, "reply.md")).Where(File.Exists))
        {
            foreach (var file in Files(Text.Read(reply)))
            {
                words.UnionWith(Class().Matches(file.Content).Select(match => match.Groups["name"].Value));
            }
        }

        names = new Regex($@"(?<![A-Za-z0-9_])(?:{string.Join('|', words.Order(StringComparer.Ordinal).Select(Regex.Escape))})(?![A-Za-z0-9_])", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    }

    private static List<ReplyFile> Files(string reply) =>
        [.. File_().Matches(reply).Select(match => new ReplyFile(match.Groups["name"].Value, match.Groups["role"].Value, match.Groups["tag"].Value, match.Groups["content"].Value))];

    private List<ReplyFile> Reply(string framework)
    {
        if (!replies.TryGetValue(framework, out var files))
        {
            var file = Path.Combine(folder, framework, "reply.md");
            replies[framework] = files = File.Exists(file)
                ? Files(Text.Read(file))
                : throw new ExpException($"The variant {Renderer.Examples} has no example for {framework}: prompts/few-shot/{framework}/reply.md was not found.");
        }

        return files;
    }

    /// <summary>The names of the examples (tables, classes, queries) the input holds in its files, its DDL or its items.</summary>
    public List<string> SharedNames(Input input) =>
        [.. input.Files.Select(file => Text.Read(Path.Combine(input.Folder, "files", file.File)))
            .Append(File.Exists(input.SchemaFile) ? Text.Read(input.SchemaFile) : string.Empty)
            .Concat(input.Items.Select(item => item.Name + " " + item.Query))
            .SelectMany(text => names.Matches(text).Select(match => match.Value))
            .Distinct(StringComparer.OrdinalIgnoreCase).Order(StringComparer.Ordinal)];

    /// <summary>
    /// The queries shown for an input: the first <see cref="Shown"/> of the set, a query left out whose
    /// reference SQL has the skeleton of the reference of an item of the input.
    /// </summary>
    public List<string> QueriesFor(Input input)
    {
        var measured = input.Items.Select(item => Skeleton(Text.Read(Path.Combine(input.Folder, item.Reference)))).ToHashSet(StringComparer.Ordinal);
        return [.. queries.Where(query => !measured.Contains(query.Skeleton)).Take(Shown).Select(query => query.Name)];
    }

    /// <summary>
    /// The form of an SQL text without its names and values: keywords, functions and operators stay,
    /// a name (qualified or not) is `I`, a value `V`, an alias is dropped and a list of the same
    /// entries is one entry.
    /// </summary>
    internal static string Skeleton(string sql)
    {
        var kept = new HashSet<string>(StringComparer.Ordinal)
        {
            "SELECT", "DISTINCT", "TOP", "FROM", "WHERE", "GROUP", "BY", "HAVING", "ORDER", "ASC", "DESC", "OFFSET", "FETCH", "NEXT", "ROWS", "ONLY",
            "INNER", "LEFT", "RIGHT", "FULL", "OUTER", "CROSS", "APPLY", "JOIN", "ON", "AND", "OR", "NOT", "IN", "EXISTS", "BETWEEN", "LIKE", "IS", "NULL", "ESCAPE",
            "UNION", "ALL", "ANY", "SOME", "INTERSECT", "EXCEPT", "CASE", "WHEN", "THEN", "ELSE", "END", "WITH", "OVER", "PARTITION", "CAST", "CONVERT",
            "SUM", "COUNT", "AVG", "MIN", "MAX",
        };
        var text = Regex.Replace(sql, @"--[^\n]*|/\*.*?\*/", " ", RegexOptions.Singleline);
        var tokens = Token().Matches(text).Select(match => match.Value).Select(token =>
            token[0] == '\'' || char.IsAsciiDigit(token[0]) ? "V"
            : token is "{{schema}}" || token[0] == '[' || token[0] == '@' ? "I"
            : char.IsLetter(token[0]) || token[0] == '_' ? (kept.Contains(token.ToUpperInvariant()) ? token.ToUpperInvariant() : token.Equals("AS", StringComparison.OrdinalIgnoreCase) ? "AS" : "I")
            : token).Where(token => token != ";");
        var form = string.Join(' ', tokens);
        form = Regex.Replace(form, @"I( \. (I|\*))+", "I");
        form = Regex.Replace(form, @"SELECT \*", "SELECT I");
        form = Regex.Replace(form, @" AS I\b", string.Empty);
        form = Regex.Replace(form, @"\bI( I)+\b", "I");
        return Regex.Replace(form, @"\bI( , I)+\b", "I");
    }

    /// <summary>The section of the prompt: the tables, the source files and the answer.</summary>
    public string Render(Input input, Framework source, Framework target)
    {
        if (SharedNames(input) is [var shared, ..])
        {
            throw new ExpException($"{input.Key} holds the name '{shared}' of the examples in prompts/few-shot. An example shares no table, class or query with an input.");
        }

        var shown = QueriesFor(input);
        var hidden = queries.Select(query => query.Name).Except(shown, StringComparer.Ordinal).ToList();
        IEnumerable<string> Blocks(string framework, bool reply) => Reply(framework)
            .Where(file => !hidden.Any(query => file.Name.StartsWith(query, StringComparison.OrdinalIgnoreCase)))
            .Where(file => reply || !TextRoles.Contains(file.Role))
            .Select(file => $"FILE: {file.Name}{(reply ? " | " + file.Role : string.Empty)}\n{Renderer.Block(file.Tag, file.Content)}");

        var whole = Text.Read(Path.Combine(folder, target.Id, "reply.md"));
        var report = whole[whole.IndexOf("REPORT:", StringComparison.Ordinal)..].Trim();
        return "The tables of the example:\n\n" + Renderer.Block("sql", schema)
            + $"\n\nIts source files, written for {source.Name}:\n\n" + string.Join("\n\n", Blocks(source.Id, reply: false))
            + $"\n\nThe answer, for {target.Name}:\n\n" + string.Join("\n\n", Blocks(target.Id, reply: true)) + "\n\n" + report;
    }
}

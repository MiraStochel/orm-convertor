using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Experiments.Drivers.Attempts.Channels;

/// <summary>
/// The conversion interface of the tool as its HTTP API defines it: <c>POST /convert</c> with the
/// frameworks and the content types as the numbers of their enumerations, and an answer with the
/// artifacts, the diagnostic records and the record of the run.
/// </summary>
internal static class ToolApi
{
    private sealed record ContentKind(string Name, string Extension, string Fence);

    private static readonly Dictionary<string, int> Frameworks = new(StringComparer.Ordinal)
    {
        ["Dapper"] = 10, ["NHibernate"] = 20, ["EFCore"] = 30, ["Hibernate"] = 40, ["EclipseLink"] = 50, ["MyBatis"] = 60,
    };

    private static readonly Dictionary<int, ContentKind> ContentKinds = new()
    {
        [10] = new("CSharpEntity", ".cs", "csharp"),
        [20] = new("CSharpQuery", ".cs", "csharp"),
        [30] = new("XML", ".xml", "xml"),
        [40] = new("SqlQuery", ".sql", "sql"),
        [50] = new("HqlQuery", ".hql", "hql"),
        [60] = new("JavaEntity", ".java", "java"),
        [70] = new("JavaQuery", ".java", "java"),
        [80] = new("JpqlQuery", ".jpql", "jpql"),
        [90] = new("CSharp", ".cs", "csharp"),
        [100] = new("Java", ".java", "java"),
        [110] = new("CSharpLinqQuery", ".cs", "csharp"),
    };

    private static readonly string[] RecordKinds = ["", "Failure", "Loss", "Convention", "Incompleteness", "Supplied", "Conflict", "Fallback", "Omitted"];

    private static readonly string[] CatalogStates = ["NotConfigured", "Unused", "Reached", "Unreachable"];

    public static int Framework(string name)
        => Frameworks.TryGetValue(name, out var number) ? number : throw new DriverException($"\"{name}\" is none of the six frameworks.");

    /// <summary>
    /// The content type an input file is sent as. A file of an input names its language only, and an
    /// input unit of the tool declares its language only, so the language decides: <c>csharp</c> and
    /// <c>java</c> are whole source files, <c>xml</c>, <c>sql</c> and <c>jpql</c> have one value each,
    /// and <c>hql</c> is the query language of NHibernate for that source and JPQL's superset for a
    /// Java source. An entry of <c>files</c> may name the content type itself (<c>contentType</c>).
    /// </summary>
    public static int ContentType(string lang, string source, string? stated)
    {
        if (stated is { Length: > 0 })
        {
            if (int.TryParse(stated, out var number) && ContentKinds.ContainsKey(number))
            {
                return number;
            }

            var named = ContentKinds.Where(pair => pair.Value.Name.Equals(stated, StringComparison.OrdinalIgnoreCase)).Select(pair => (int?)pair.Key).FirstOrDefault();
            return named ?? throw new DriverException($"\"{stated}\" is no content type of the tool.");
        }

        return lang switch
        {
            "csharp" => 90,
            "java" => 100,
            "xml" => 30,
            "sql" => 40,
            "hql" => source == "NHibernate" ? 50 : 80,
            "jpql" => 80,
            _ => throw new DriverException($"The language \"{lang}\" of an input file has no content type of the tool. Name one in \"contentType\" of the file."),
        };
    }

    public static string CatalogState(JsonObject response)
        => Json.Long(response, "catalogState") is >= 0 and < 4 and var state ? CatalogStates[state] : "?";

    /// <summary>
    /// Where the name of the schema stands as a schema: before the dot of a qualified name
    /// (<c>exp.Products</c>, <c>[exp].[Products]</c>), or alone between quotes or brackets
    /// (<c>Schema = "exp"</c>, <c>schema="exp"</c>). A word that only equals the name - a variable, a
    /// word of a sentence - is not a schema.
    /// </summary>
    private static Regex SchemaUse(string schema, bool ignoreCase)
    {
        var name = Regex.Escape(schema);
        return new Regex(
            $@"(?<![A-Za-z0-9_.]){name}(?=[\]""'`]?\.[\[""'`A-Za-z_])|(?<=[""'\[`]){name}(?=[""'\]`])",
            RegexOptions.CultureInvariant | (ignoreCase ? RegexOptions.IgnoreCase : RegexOptions.None));
    }

    /// <summary>The name of the catalog schema, written back as the placeholder wherever it stands as a schema.</summary>
    public static string PlaceholderBack(string text, string schema) => SchemaUse(schema, ignoreCase: false).Replace(text, "{{schema}}");

    /// <summary>Whether the name of the schema stands in a text as a schema.</summary>
    public static bool Mentions(string text, string schema, bool ignoreCase = false) => SchemaUse(schema, ignoreCase).IsMatch(text);

    /// <summary>One sentence per diagnostic record: its kind, what it concerns, and the tool's reason.</summary>
    public static string Sentence(JsonObject record)
    {
        var kind = Json.Long(record, "kind") is > 0 and < 9 and var number ? RecordKinds[number] : $"kind {record["kind"]}";
        var about = new List<string>();
        if (Json.Str(record, "entity") is { Length: > 0 } entity)
        {
            about.Add(Json.Str(record, "property") is { Length: > 0 } property ? $"{entity}.{property}" : entity);
        }

        if (Json.Str(record, "query") is { Length: > 0 } query)
        {
            about.Add($"query {query}");
        }

        if (Json.Str(record, "unit") is { Length: > 0 } unit)
        {
            about.Add($"unit {unit}");
        }

        if (Json.Long(record, "artifact") is { } artifact && ContentKinds.TryGetValue((int)artifact, out var content))
        {
            about.Add($"artifact {content.Name}");
        }

        return $"{kind}{(about.Count > 0 ? " (" + string.Join(", ", about) + ")" : string.Empty)}: {Json.Str(record, "reason")}";
    }

    /// <summary>
    /// The reply of the tool in the form of a reply of a model: a <c>FILE:</c> block per artifact,
    /// with the content type of the artifact as its role and the content as returned, and a
    /// <c>REPORT:</c> block whose assumptions are the diagnostic records. An artifact has no file
    /// name of its own: it is named after its entity, where whole files were asked for
    /// (<paramref name="wholeFiles"/>) a query after its public type, which a Java compiler demands,
    /// and any other after its role.
    /// </summary>
    public static string Reply(IReadOnlyList<JsonObject> artifacts, IReadOnlyList<string> assumptions, string version, string target, string schema, string? catalogState, bool wholeFiles = false)
    {
        var builder = new StringBuilder();
        var used = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var artifact in artifacts)
        {
            var number = (int)(Json.Long(artifact, "contentType") ?? 0);
            var kind = ContentKinds.GetValueOrDefault(number) ?? new ContentKind($"ContentType{number}", ".txt", "text");
            var content = PlaceholderBack(Text.Lf(Json.Str(artifact, "content") ?? string.Empty), schema);
            var name = Unique(FileName(artifact, kind, target, wholeFiles), used);
            var fence = Fence(content);
            builder.Append("FILE: ").Append(name).Append(" | ").Append(kind.Name).Append('\n');
            builder.Append(fence).Append(kind.Fence).Append('\n');
            builder.Append(content);
            if (!content.EndsWith('\n'))
            {
                builder.Append('\n');
            }

            builder.Append(fence).Append("\n\n");
        }

        var report = new JsonObject
        {
            ["model"] = $"tool {version}",
            ["toolsUsed"] = new JsonArray(),
            ["sourcesConsulted"] = new JsonArray(),
            ["contextUsed"] = catalogState is null ? new JsonArray() : new JsonArray($"database catalog: {catalogState}"),
            ["assumptions"] = new JsonArray([.. assumptions.Select(text => (JsonNode)PlaceholderBack(text, schema))]),
        };
        builder.Append("REPORT:\n```json\n").Append(Text.Lf(report.ToJsonString(Json.Indented))).Append("\n```\n");
        return builder.ToString();
    }

    private static string FileName(JsonObject artifact, ContentKind kind, string target, bool wholeFiles)
    {
        if (Json.Str(artifact, "name") is { Length: > 0 } given)
        {
            return given;
        }

        var extension = kind.Name == "XML" && target == "NHibernate" ? ".hbm.xml" : kind.Extension;
        if (Json.Str(artifact, "entity") is { Length: > 0 } entity)
        {
            return entity + extension;
        }

        var type = wholeFiles && kind.Name is "CSharpQuery" or "CSharpLinqQuery" or "JavaQuery" ? PublicType.Match(Json.Str(artifact, "content") ?? string.Empty) : Match.Empty;
        return (type.Success ? type.Groups["name"].Value : kind.Name) + extension;
    }

    /// <summary>The public type at the start of a line. A bare method has none.</summary>
    private static readonly Regex PublicType = new(@"^public\s+(?:static\s+|final\s+|sealed\s+|abstract\s+)*(?:class|interface)\s+(?<name>\w+)", RegexOptions.CultureInvariant | RegexOptions.Multiline);

    private static string Unique(string name, Dictionary<string, int> used)
    {
        var count = used.GetValueOrDefault(name) + 1;
        used[name] = count;
        if (count == 1)
        {
            return name;
        }

        var dot = name.IndexOf('.');
        return dot > 0 ? $"{name[..dot]}{count}{name[dot..]}" : $"{name}{count}";
    }

    /// <summary>A fence longer than every run of backticks in the content.</summary>
    private static string Fence(string content)
    {
        var longest = 0;
        var run = 0;
        foreach (var character in content)
        {
            run = character == '`' ? run + 1 : 0;
            longest = Math.Max(longest, run);
        }

        return new string('`', Math.Max(3, longest + 1));
    }
}

using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Experiments.Inputs.Import;

/// <summary>
/// The check of written inputs against FORMATS, section 2. It reads the output folder and nothing else. With a database it
/// also loads every schema and fixture and runs every reference.
/// </summary>
internal static class Check
{
    private static readonly string[] Frameworks = ["Dapper", "EFCore", "NHibernate", "Hibernate", "EclipseLink", "MyBatis"];

    private static readonly string[] Languages = ["csharp", "java", "xml", "sql", "hql", "jpql"];

    private static readonly string[] Verifications = ["source-run", "canonical", "unverified"];

    private static readonly string[] InputEntries = ["input.json", "files", "schema.sql", "fixture.sql", "reference", "NOTICE.md", "LICENSE.txt", "README.md"];

    private static readonly string[] InputKeys = ["id", "population", "source", "stratum", "origin", "schema", "fixture", "files", "call", "targets", "items"];

    private static readonly string[] ItemKeys = ["name", "query", "args", "ordered", "fields", "returns", "reference", "referenceVerified"];

    /// <summary>What no file of the inputs may name: the tool, its repository and their authors, a numbered decision, a path or a file outside the repository.</summary>
    private static readonly (string What, Regex Pattern)[] Forbidden =
    [
        ("the name of the tool or of its repository", new Regex("orm-?convertor|ormorpher", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)),
        ("an author of the tool", new Regex("mirastochel|milan252525", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)),
        ("a numbered decision", new Regex(@"\bdecisions?\s+\d+", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)),
        ("a user path", new Regex(@"[A-Za-z]:[\\/]Users[\\/]|/c/Users/|/home/\w", RegexOptions.CultureInvariant)),
    ];

    /// <summary>Checks every input under the root and returns the findings; an empty list is a pass.</summary>
    public static List<string> Run(string root, Database? database, out int inputs, out int references)
    {
        var findings = new List<string>();
        inputs = 0;
        references = 0;

        foreach (var set in Directory.GetDirectories(root).Where(path => !Path.GetFileName(path).StartsWith('_')).Order(StringComparer.Ordinal))
        {
            foreach (var folder in Directory.GetDirectories(set).Where(path => !Path.GetFileName(path).StartsWith('_')).Order(StringComparer.Ordinal))
            {
                inputs++;
                var name = $"{Path.GetFileName(set)}/{Path.GetFileName(folder)}";
                try
                {
                    references += Input(set, folder, database, finding => findings.Add($"{name}: {finding}"));
                }
                catch (Exception exception) when (exception is ImportException or JsonException or InvalidOperationException or KeyNotFoundException or Microsoft.Data.SqlClient.SqlException)
                {
                    findings.Add($"{name}: {exception.Message}");
                }
            }
        }

        Leaks(root, findings);
        return findings;
    }

    private static int Input(string set, string folder, Database? database, Action<string> finding)
    {
        var manifest = Path.Combine(folder, "input.json");
        if (!File.Exists(manifest))
        {
            finding("no input.json");
            return 0;
        }

        var input = JsonNode.Parse(Text.Read(manifest))!.AsObject();
        foreach (var key in input.Select(pair => pair.Key).Where(key => !InputKeys.Contains(key, StringComparer.Ordinal)))
        {
            finding($"input.json has the key \"{key}\", which FORMATS does not name");
        }

        if (String(input, "id") != Path.GetFileName(folder))
        {
            finding("the id is not the name of the folder");
        }

        if (String(input, "population") != Path.GetFileName(set))
        {
            finding("the population is not the name of the set");
        }

        if (!Frameworks.Contains(String(input, "source"), StringComparer.Ordinal))
        {
            finding($"the source \"{String(input, "source")}\" is no framework");
        }

        var stratum = input["stratum"]!.AsObject();
        if (String(stratum, "kind").Length == 0 || String(stratum, "category").Length == 0)
        {
            finding("the stratum has no kind or no category");
        }

        var origin = input["origin"]!.AsObject();
        if (String(origin, "from").Length == 0 || !Regex.IsMatch(String(origin, "firstPublic"), @"^\d{4}-\d{2}-\d{2}$"))
        {
            finding("the origin has no \"from\" or no date in \"firstPublic\"");
        }

        foreach (var entry in Directory.GetFileSystemEntries(folder).Select(Path.GetFileName).Where(entry => !InputEntries.Contains(entry, StringComparer.Ordinal)))
        {
            finding($"the folder holds {entry}, which FORMATS does not name");
        }

        // The schema and the fixture: of the input, or of the shared folder of the set.
        var scripts = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var key in (string[])["schema", "fixture"])
        {
            var stated = input.TryGetPropertyValue(key, out var node) ? node!.GetValue<string>() : key + ".sql";
            var path = Path.GetFullPath(Path.Combine(folder, stated.Replace('/', Path.DirectorySeparatorChar)));
            var shared = Path.GetFullPath(Path.Combine(set, "_shared")) + Path.DirectorySeparatorChar;
            var own = Path.GetFullPath(folder) + Path.DirectorySeparatorChar;

            if (!path.StartsWith(shared, StringComparison.OrdinalIgnoreCase) && !path.StartsWith(own, StringComparison.OrdinalIgnoreCase))
            {
                finding($"the {key} {stated} is neither a file of the input nor of the shared folder of its set");
            }
            else if (!File.Exists(path))
            {
                finding($"the {key} {stated} does not exist");
            }
            else
            {
                scripts[key] = Text.Read(path);
                if (!scripts[key].Contains(Text.SchemaPlaceholder, StringComparison.Ordinal))
                {
                    finding($"the {key} does not write the schema as {Text.SchemaPlaceholder}");
                }
            }
        }

        if (scripts.TryGetValue("schema", out var schemaScript) && Text.DataStatement.IsMatch(schemaScript))
        {
            finding("the schema writes rows");
        }

        // The source files: every one listed exists, every one that exists is listed, the tag follows the extension.
        var listed = new HashSet<string>(StringComparer.Ordinal);
        foreach (var file in input["files"]!.AsArray().Select(node => node!.AsObject()))
        {
            var path = String(file, "file");
            var lang = String(file, "lang");
            listed.Add(path);

            if (!File.Exists(Path.Combine(folder, "files", path.Replace('/', Path.DirectorySeparatorChar))))
            {
                finding($"the file {path} does not exist under files/");
            }

            if (!Languages.Contains(lang, StringComparer.Ordinal) || lang != Text.Language(path))
            {
                finding($"the file {path} has the tag \"{lang}\"");
            }
        }

        if (listed.Count == 0)
        {
            finding("no file");
        }

        var filesFolder = Path.Combine(folder, "files");
        if (Directory.Exists(filesFolder))
        {
            foreach (var path in Directory.GetFiles(filesFolder, "*", SearchOption.AllDirectories))
            {
                var relative = Path.GetRelativePath(filesFolder, path).Replace('\\', '/');
                if (!listed.Contains(relative))
                {
                    finding($"files/{relative} is not listed in input.json");
                }

                if (String(input, "population") == MatrixImport.Population && Text.Comment(path, Text.Read(path)) is { } comment)
                {
                    finding($"files/{relative} carries a comment: {comment}");
                }
            }
        }

        if (String(input, "population") is ExternalImport.Population or BenchmarkImport.Population && !(String(input, "population") == BenchmarkImport.Population && String(input, "id").StartsWith("ldbc-", StringComparison.Ordinal)))
        {
            foreach (var required in (string[])["NOTICE.md", "LICENSE.txt"])
            {
                if (!File.Exists(Path.Combine(folder, required)))
                {
                    finding($"a third-party excerpt without {required}");
                }
            }
        }

        // The items.
        var items = input.TryGetPropertyValue("items", out var itemsNode) ? itemsNode!.AsArray().Select(node => node!.AsObject()).ToList() : [];
        var names = new HashSet<string>(StringComparer.Ordinal);
        var stated2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var item in items)
        {
            var name = String(item, "name");
            foreach (var key in item.Select(pair => pair.Key).Where(key => !ItemKeys.Contains(key, StringComparer.Ordinal)))
            {
                finding($"the item {name} has the key \"{key}\", which FORMATS does not name");
            }

            if (name.Length == 0 || !names.Add(name))
            {
                finding($"the item \"{name}\" has no name or the name of another item");
            }

            if (item["ordered"]?.GetValueKind() is not (JsonValueKind.True or JsonValueKind.False))
            {
                finding($"the item {name} does not say whether it is ordered");
            }

            var fields = item["fields"]?.AsArray().Select(node => node!.GetValue<string>()).ToList() ?? [];
            if (fields.Count == 0 || fields.Distinct(StringComparer.OrdinalIgnoreCase).Count() != fields.Count)
            {
                finding($"the item {name} has no fields or one field twice");
            }

            if (String(item, "returns") is not ("entity" or "projection"))
            {
                finding($"the item {name} returns \"{String(item, "returns")}\"");
            }

            if (!Verifications.Contains(String(item, "referenceVerified"), StringComparer.Ordinal))
            {
                finding($"the item {name} has the referenceVerified \"{String(item, "referenceVerified")}\"");
            }

            if (item["args"] is JsonObject arguments)
            {
                foreach (var (argument, value) in arguments)
                {
                    if (!Argument(value))
                    {
                        finding($"the item {name} binds {argument} to a value that is no number, string, boolean, null or array of them");
                    }
                }
            }
            else if (item.ContainsKey("args"))
            {
                finding($"the item {name} has args that are no object");
            }

            var reference = String(item, "reference");
            stated2.Add(reference);
            var referencePath = Path.Combine(folder, reference.Replace('/', Path.DirectorySeparatorChar));
            if (reference != $"reference/{name}.sql" || !File.Exists(referencePath))
            {
                finding($"the item {name} has the reference \"{reference}\", which is not reference/{name}.sql or does not exist");
            }
        }

        var referenceFolder = Path.Combine(folder, "reference");
        if (Directory.Exists(referenceFolder))
        {
            foreach (var path in Directory.GetFiles(referenceFolder, "*", SearchOption.AllDirectories))
            {
                var relative = "reference/" + Path.GetRelativePath(referenceFolder, path).Replace('\\', '/');
                if (!stated2.Contains(relative))
                {
                    finding($"{relative} is the reference of no item");
                }
            }
        }

        if (database is null || !scripts.ContainsKey("schema") || !scripts.ContainsKey("fixture"))
        {
            return 0;
        }

        // Over the database: the schema and the fixture create the same tables, and every reference runs over the fixture
        // and returns as many columns as the item has fields, under their names.
        var ran = 0;
        var bare = database.Load(scripts["schema"]);
        var loaded = database.Load(scripts["fixture"]);
        try
        {
            // The fixture of a benchmark input creates no table: it names the tables of a loaded data set.
            if (String(input, "population") != BenchmarkImport.Population && !database.Columns(bare).SequenceEqual(database.Columns(loaded), StringComparer.Ordinal))
            {
                finding("the schema and the fixture do not create the same tables and columns");
            }

            foreach (var item in items)
            {
                var name = String(item, "name");
                var path = Path.Combine(folder, String(item, "reference").Replace('/', Path.DirectorySeparatorChar));
                if (!File.Exists(path))
                {
                    continue;
                }

                try
                {
                    var fields = item["fields"]!.AsArray().Select(node => node!.GetValue<string>()).ToList();
                    var (columns, _) = database.Run(loaded, Text.Read(path), item["args"] as JsonObject);
                    ran++;

                    if (columns.Count != fields.Count)
                    {
                        finding($"the reference of {name} returns {columns.Count} columns and the item has {fields.Count} fields");
                    }
                    else if (!columns.SequenceEqual(fields, StringComparer.OrdinalIgnoreCase))
                    {
                        finding($"the reference of {name} returns the columns {string.Join(", ", columns)} and the item has the fields {string.Join(", ", fields)}");
                    }
                }
                catch (Exception exception) when (exception is ImportException or Microsoft.Data.SqlClient.SqlException)
                {
                    finding($"the reference of {name} does not run: {exception.Message}");
                }
            }
        }
        finally
        {
            database.Drop(bare);
            database.Drop(loaded);
        }

        return ran;
    }

    /// <summary>
    /// No file under the root, outside the folders whose name starts with an underscore at the root, names what the list
    /// above forbids. The field <c>origin.from</c> of an input.json is the one place that names repository paths, so it is
    /// read apart. The shared scripts of the matrix carry no comment.
    /// </summary>
    private static void Leaks(string root, List<string> findings)
    {
        var files = Directory.GetFiles(root, "*", SearchOption.TopDirectoryOnly)
            .Concat(Directory.GetDirectories(root)
                .Where(path => !Path.GetFileName(path).StartsWith('_'))
                .SelectMany(path => Directory.GetFiles(path, "*", SearchOption.AllDirectories)));

        foreach (var path in files.Order(StringComparer.Ordinal))
        {
            var relative = Path.GetRelativePath(root, path).Replace('\\', '/');
            string text;
            try
            {
                text = Text.Read(path);
            }
            catch (Exception exception) when (exception is ImportException or ArgumentException)
            {
                findings.Add($"{relative}: not a text file in UTF-8 with CRLF: {exception.Message}");
                continue;
            }

            if (Path.GetFileName(path) == "input.json")
            {
                var input = JsonNode.Parse(text)!.AsObject();
                (input["origin"] as JsonObject)?.Remove("from");
                text = input.ToJsonString();
            }

            foreach (var (what, pattern) in Forbidden)
            {
                if (pattern.Match(text) is { Success: true } match)
                {
                    findings.Add($"{relative}: names {what}: \"{match.Value}\"");
                }
            }

            if (relative.Contains("/_shared/", StringComparison.Ordinal) && Text.Comment(path, text) is { } comment)
            {
                findings.Add($"{relative}: carries a comment: {comment}");
            }
        }
    }

    private static bool Argument(JsonNode? value) => value switch
    {
        null => true,
        JsonArray array => array.All(element => element is null or JsonValue),
        JsonValue => true,
        _ => false,
    };

    private static string String(JsonObject node, string key)
        => node.TryGetPropertyValue(key, out var value) && value is JsonValue text && text.GetValueKind() == JsonValueKind.String
            ? text.GetValue<string>()
            : string.Empty;
}

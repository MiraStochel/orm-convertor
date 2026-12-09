using System.Globalization;
using System.Text.Json.Nodes;

namespace Experiments.Inputs.Import;

/// <summary>What an import did, for the closing lines of its output.</summary>
internal sealed class Summary
{
    public Dictionary<string, int> Inputs { get; } = new(StringComparer.Ordinal);

    public Dictionary<string, int> Items { get; } = new(StringComparer.Ordinal);

    /// <summary>Items per value of <c>referenceVerified</c>.</summary>
    public Dictionary<string, int> Verified { get; } = new(StringComparer.Ordinal);

    public List<string> LeftOut { get; } = [];

    public List<string> Mismatches { get; } = [];

    public List<string> Notes { get; } = [];

    /// <summary>What the import removed or rewrote, by kind, with the number of files.</summary>
    public SortedDictionary<string, int> Stripped { get; } = new(StringComparer.Ordinal);

    public void Count(Dictionary<string, int> counter, string key, int by = 1) => counter[key] = counter.GetValueOrDefault(key) + by;

    public void Strip(string kind, int by = 1) => Stripped[kind] = Stripped.GetValueOrDefault(kind) + by;
}

/// <summary>
/// The population <c>matrix</c>: one input per query category of <c>QueryShapes/categories.txt</c> and source framework that
/// states it. What a row looks like, which arguments the query is called with and whether it orders its rows come from the
/// category's section of <c>Differential/matrix.txt</c>; the rows come from <c>QueryShapes/FixtureData.sql</c>.
/// </summary>
internal static class MatrixImport
{
    public const string Population = "matrix";

    private const string Shapes = "ORMConvertor/Tests/Database/QueryShapes";

    private const string Differential = "ORMConvertor/Tests/Database/Differential";

    private const string SharedSchema = "shop-schema.sql";

    private const string SharedFixture = "shop-fixture.sql";

    public static readonly string[] SourcePaths = [Shapes, Differential];

    private static readonly string[] Frameworks = ["Dapper", "EFCore", "NHibernate", "Hibernate", "EclipseLink", "MyBatis"];

    /// <summary>The seven entities in the order the tool's suites send them (Tests/Combined/QueryShapeInputs.cs, JpaEntities).</summary>
    private static readonly string[] Entities = ["ShopCustomer", "ShopOrder", "ShopOrderLine", "ShopOrderLineAllocation", "ShopProduct", "ShopDepartment", "ShopProductLink"];

    /// <summary>The entity units of a source framework, as Tests/Combined/QueryShapeInputs.cs (MappingUnits) lists them.</summary>
    private static List<string> EntityUnits(string source) => source switch
    {
        "Dapper" => ["entities/dapper/Shop.cs"],
        "EFCore" => ["entities/efcore/Shop.cs"],
        "NHibernate" => ["entities/nhibernate/Shop.cs", "entities/nhibernate/Shop.hbm.xml"],
        "Hibernate" or "EclipseLink" => [.. Entities.Select(entity => $"entities/jpa/{entity}.java")],
        "MyBatis" => [.. Entities.Select(entity => $"entities/mybatis/{entity}.java"), "entities/mybatis/ShopMapper.xml"],
        _ => throw new ImportException($"{source} is no source framework."),
    };

    public static void Run(Repository repository, string commit, string output, string tables, Database? database, Summary summary)
    {
        var root = Path.Combine(output, Population);
        var fixture = WriteShared(repository, root, summary);

        var categories = Sections.Read(repository.PathOf($"{Shapes}/categories.txt"))
            .ToDictionary(section => section.Id, section => section.Values, StringComparer.Ordinal);
        var stated = new HashSet<string>(StringComparer.Ordinal);

        foreach (var (id, pairs) in Sections.Read(repository.PathOf($"{Differential}/matrix.txt")))
        {
            var values = pairs.ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);
            if (!values.TryGetValue("category", out var category))
            {
                summary.LeftOut.Add($"{id} ({values.GetValueOrDefault("source")}): one of the six queries of matrix.txt that are no category of categories.txt. An input is one category in one source framework, and these have no query named after a category.");
                continue;
            }

            if (category != id || !categories.TryGetValue(category, out var manifest))
            {
                throw new ImportException($"matrix.txt: [{id}] names the category {category}, which is not its own section or not in categories.txt.");
            }

            stated.Add(category);
            Category(repository, commit, root, tables, fixture, database, summary, category, values, manifest);
        }

        foreach (var missing in categories.Keys.Where(category => !stated.Contains(category)))
        {
            summary.LeftOut.Add($"{missing}: a category of categories.txt without a section in matrix.txt, so nothing states its row or its arguments.");
        }
    }

    /// <summary>The two shared scripts, from the one fixture script of the domain: its batches without their comments, and those of them that write no rows.</summary>
    private static string WriteShared(Repository repository, string root, Summary summary)
    {
        var script = Text.WithoutByteOrderMark(Text.Read(repository.PathOf($"{Shapes}/FixtureData.sql")));
        var lines = script.Split('\n');
        var kept = lines.Where(line => !line.TrimStart().StartsWith("--", StringComparison.Ordinal)).ToList();
        summary.Strip("comment lines of the fixture script (lines)", lines.Length - kept.Count);

        var batches = Text.Batches(string.Join('\n', kept));
        var fixture = Text.Script(batches);
        var schema = Text.Script(batches.Where(batch => !Text.DataStatement.IsMatch(batch)));

        foreach (var text in (string[])[fixture, schema])
        {
            if (Text.Comment(SharedFixture, text) is { } comment)
            {
                throw new ImportException($"{Shapes}/FixtureData.sql: a comment is left after its comment lines were removed: {comment}");
            }
        }

        Text.Write(Path.Combine(root, "_shared", SharedSchema), schema);
        Text.Write(Path.Combine(root, "_shared", SharedFixture), fixture);
        return fixture;
    }

    private static void Category(
        Repository repository,
        string commit,
        string root,
        string tables,
        string fixture,
        Database? database,
        Summary summary,
        string category,
        Dictionary<string, string> matrix,
        List<KeyValuePair<string, string>> manifest)
    {
        string Required(string key) => matrix.TryGetValue(key, out var value)
            ? value
            : throw new ImportException($"matrix.txt: [{category}] states no \"{key}\".");

        var fields = Sections.List(Required("fields"));
        var shape = Required("shape");
        if (shape is not ("entity" or "projection"))
        {
            throw new ImportException($"matrix.txt: [{category}] has the shape \"{shape}\".");
        }

        var orderingKey = Required("orderingKey") == "none" ? [] : Sections.List(Required("orderingKey"));
        var settings = new StoredResult.Settings(
            Number(matrix, "decimalScale", 6),
            Number(matrix, "floatDigits", 12),
            Number(matrix, "fractionalSeconds", 3));
        var arguments = Arguments(category, matrix.GetValueOrDefault("arguments"));

        var sources = manifest
            .Where(pair => Frameworks.Contains(pair.Key, StringComparer.Ordinal))
            .Select(pair => (Source: pair.Key, Units: Sections.List(pair.Value).Select(path => $"{category}/{path}").ToList()))
            .ToList();

        // The name of the query: every section names its query "find" plus the category, and every query unit carries it.
        var item = "Find" + category;
        foreach (var unit in sources.SelectMany(source => source.Units))
        {
            if (!Path.GetFileName(unit).StartsWith(item, StringComparison.Ordinal))
            {
                throw new ImportException($"{Shapes}/{unit}: the unit is not named after the query {item}.");
            }
        }

        var (reference, referenceFrom) = Reference(repository, tables, category, sources);
        if (reference is null)
        {
            summary.LeftOut.Add($"{category}: no source states it in T-SQL and no hand-written reference stands in items/{category}.json.");
            return;
        }

        var storedPath = $"{Differential}/results/{category}.txt";
        var verified = "unverified";
        if (database is not null)
        {
            var schema = database.Load(fixture);
            try
            {
                var (columns, rows) = database.Run(schema, reference, (JsonObject?)JsonNode.Parse(arguments.ToJsonString()));
                if (!columns.SequenceEqual(fields, StringComparer.OrdinalIgnoreCase))
                {
                    throw new ImportException($"the reference returns the columns {string.Join(", ", columns)} and the row is stated as {string.Join(", ", fields)}.");
                }

                var (lines, ties) = StoredResult.Render(rows, settings, fields, orderingKey);
                if (ties)
                {
                    summary.Notes.Add($"{category}: rows of the reference agree on the whole ordering key ({string.Join(", ", orderingKey)}), so their order is not fixed by the query and \"ordered\": true says more than the source material does.");
                }

                if (File.Exists(repository.PathOf(storedPath)))
                {
                    var stored = StoredResult.Lines(repository.PathOf(storedPath));
                    if (!stored.SequenceEqual(lines, StringComparer.Ordinal))
                    {
                        summary.Mismatches.Add(
                            $"{category}: the reference returns {lines.Count} rows and the stored result {storedPath} has {stored.Count}; "
                            + $"first difference at row {Enumerable.Range(0, Math.Max(lines.Count, stored.Count)).First(index => index >= lines.Count || index >= stored.Count || lines[index] != stored[index]) + 1}. "
                            + $"Reference: {string.Join(" | ", lines)}. Stored: {string.Join(" | ", stored)}.");
                        summary.LeftOut.Add($"{category}: its reference does not return the stored result (see the mismatches).");
                        return;
                    }

                    verified = "canonical";
                }
            }
            catch (Exception exception) when (exception is ImportException or Microsoft.Data.SqlClient.SqlException)
            {
                // A reference that does not run, or that returns other columns than the row has, is a finding like a
                // result that differs: the category is left out and listed.
                summary.Mismatches.Add($"{category}: the reference could not be compared: {exception.Message}");
                summary.LeftOut.Add($"{category}: its reference could not be compared with the stored result (see the mismatches).");
                return;
            }
            finally
            {
                database.Drop(schema);
            }
        }

        foreach (var (source, queryUnits) in sources)
        {
            var id = $"{category}-{source}";
            var folder = Path.Combine(root, id);
            var units = EntityUnits(source).Concat(queryUnits).ToList();

            var files = new JsonArray();
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var unit in units)
            {
                var name = Path.GetFileName(unit);
                if (!names.Add(name))
                {
                    throw new ImportException($"{id}: two units are named {name}.");
                }

                Text.Write(Path.Combine(folder, "files", name), SourceFile($"{Shapes}/{unit}", repository, summary));
                files.Add(new JsonObject { ["file"] = name, ["lang"] = Text.Language(name) });
            }

            Text.Write(Path.Combine(folder, "reference", item + ".sql"), Text.EndingInNewline(reference));

            // The paths are written once per folder, so that the field stays short.
            var shapes = new List<string> { $"categories.txt [{category}]" };
            shapes.AddRange(units);
            shapes.Add($"{(referenceFrom.StartsWith(Shapes + "/", StringComparison.Ordinal) ? referenceFrom[(Shapes.Length + 1)..] : referenceFrom)} (the reference)");
            shapes.Add("FixtureData.sql (the tables and rows)");

            var differential = new List<string> { $"matrix.txt [{category}]" };
            if (File.Exists(repository.PathOf(storedPath)))
            {
                differential.Add($"results/{category}.txt ({(verified == "canonical" ? "the stored result the reference returns" : "a stored result, not compared")})");
            }

            Text.WriteJson(Path.Combine(folder, "input.json"), new JsonObject
            {
                ["id"] = id,
                ["population"] = Population,
                ["source"] = source,
                ["stratum"] = new JsonObject { ["kind"] = "query category", ["category"] = category },
                ["origin"] = new JsonObject
                {
                    ["from"] = $"Repository at commit {commit}. Under {Shapes}: {string.Join("; ", shapes)}. Under {Differential}: {string.Join("; ", differential)}.",
                    ["firstPublic"] = repository.FirstAdded(queryUnits.Select(unit => $"{Shapes}/{unit}")),
                },
                ["schema"] = $"../_shared/{SharedSchema}",
                ["fixture"] = $"../_shared/{SharedFixture}",
                ["files"] = files,
                ["items"] = new JsonArray(new JsonObject
                {
                    ["name"] = item,
                    ["args"] = arguments.DeepClone(),
                    ["ordered"] = orderingKey.Count > 0,
                    ["fields"] = new JsonArray([.. fields.Select(field => JsonValue.Create(field))]),
                    ["returns"] = shape,
                    ["reference"] = $"reference/{item}.sql",
                    ["referenceVerified"] = verified,
                }),
            });

            summary.Count(summary.Inputs, Population);
            summary.Count(summary.Items, Population);
            summary.Count(summary.Verified, verified);
        }
    }

    /// <summary>
    /// The reference of a category and where it was taken from: the text of its Dapper source, which is T-SQL, or - where
    /// Dapper is no source of the category - the text of a hand-written table, held against the line of the source it cites.
    /// </summary>
    private static (string? Sql, string From) Reference(Repository repository, string tables, string category, List<(string Source, List<string> Units)> sources)
    {
        var dapper = sources.Where(source => source.Source == "Dapper").SelectMany(source => source.Units).ToList();
        if (dapper is [var unit] && unit.EndsWith(".sql", StringComparison.Ordinal))
        {
            var text = Text.WithoutByteOrderMark(Text.Read(repository.PathOf($"{Shapes}/{unit}")));
            if (Text.Comment(unit, text) is { } comment)
            {
                throw new ImportException($"{Shapes}/{unit}: the text carries a comment, which a reference would carry on: {comment}");
            }

            return (text, $"{Shapes}/{unit}");
        }

        var table = Path.Combine(tables, "items", category + ".json");
        if (!File.Exists(table))
        {
            return (null, string.Empty);
        }

        var entry = JsonNode.Parse(Text.Read(table))!.AsObject();
        var sql = entry["reference"]!.GetValue<string>();
        var from = entry["from"]!.AsObject();
        var file = from["file"]!.GetValue<string>();
        var line = from["line"]!.GetValue<int>();
        var prefix = from["parameterPrefix"]!.GetValue<string>();

        // The cited line has to hold the text still, with the parameters in the spelling of its source.
        var lines = Text.Read(repository.PathOf(file)).Split('\n');
        var expected = System.Text.RegularExpressions.Regex.Replace(sql, @"@(\w+)", match => prefix + match.Groups[1].Value);
        if (line < 1 || line > lines.Length || !lines[line - 1].Contains(expected, StringComparison.Ordinal))
        {
            throw new ImportException($"items/{category}.json cites line {line} of {file}, which does not hold its reference any more.");
        }

        return (sql, $"{file}, line {line}");
    }

    /// <summary>The arguments of a category as <c>args</c>: name:type=value entries, in the order the caller binds them.</summary>
    private static JsonObject Arguments(string category, string? value)
    {
        var arguments = new JsonObject();
        foreach (var entry in Sections.List(value ?? string.Empty))
        {
            var colon = entry.IndexOf(':');
            var equals = entry.IndexOf('=');
            if (colon < 0 || equals < colon)
            {
                throw new ImportException($"matrix.txt: [{category}] states the argument \"{entry}\", which is not written as name:type=value.");
            }

            var name = entry[..colon].Trim();
            var type = entry[(colon + 1)..equals].Trim();
            var text = entry[(equals + 1)..].Trim();

            arguments[name] = type switch
            {
                "int" or "long" => long.Parse(text, CultureInfo.InvariantCulture),
                "decimal" => decimal.Parse(text, CultureInfo.InvariantCulture),
                "string" => text,
                "int[]" => new JsonArray([.. text.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Select(element => JsonValue.Create(long.Parse(element, CultureInfo.InvariantCulture)))]),
                _ => throw new ImportException($"matrix.txt: [{category}] binds {name} to a value of type \"{type}\", which the import does not know."),
            };
        }

        return arguments;
    }

    private static int Number(Dictionary<string, string> values, string key, int fallback)
        => values.TryGetValue(key, out var value) ? int.Parse(value, CultureInfo.InvariantCulture) : fallback;

    /// <summary>A source file of the matrix as an input carries it: without a byte order mark, without the comment it opens with, ending in a newline.</summary>
    private static string SourceFile(string path, Repository repository, Summary summary)
    {
        var read = Text.Read(repository.PathOf(path));
        var text = Text.WithoutByteOrderMark(read);
        if (text.Length != read.Length)
        {
            summary.Strip("matrix: byte order mark removed (files written)");
        }

        (text, var stripped) = Text.WithoutLeadingComment(path, text);
        if (stripped)
        {
            summary.Strip("matrix: opening comment removed (files written)");
        }

        if (Text.Comment(path, text) is { } comment)
        {
            throw new ImportException($"{path}: a comment is left after the opening one was removed: {comment}");
        }

        if (!text.EndsWith('\n'))
        {
            summary.Strip("matrix: closing newline added (files written)");
        }

        return Text.EndingInNewline(text);
    }
}

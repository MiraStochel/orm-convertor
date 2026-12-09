using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Experiments.Inputs.Import;

/// <summary>
/// The population <c>external</c>: one input per excerpt of an open-source project under <c>SampleData/ThirdParty</c> and
/// source framework. An input has the excerpt's code files, the schema of its tables, the project's licence and a notice.
/// It has no items, so it is judged to level 3.
/// </summary>
internal static class ExternalImport
{
    public const string Population = "external";

    private const string ThirdParty = "ORMConvertor/SampleData/ThirdParty";

    private const string Examples = "ORMConvertor/ORMConvertorAPI/Data/Examples.cs";

    public static readonly string[] SourcePaths = [ThirdParty, Examples];

    /// <summary>The mark an excerpt puts on what it changed, and the word that stands for it in an input.</summary>
    private const string ExcerptMark = "ORMConvertor:";

    private const string NeutralMark = "Excerpt note:";

    /// <summary>A reference to a numbered decision of the origin's records, in parentheses, with the space before it.</summary>
    private static readonly Regex DecisionReference = new(@"\s*\(decisions? \d+(?:(?:, | and )\d+)*\)", RegexOptions.CultureInvariant);

    private static readonly string[] CodeExtensions = [".cs", ".java", ".xml"];

    public static void Run(Repository repository, string commit, string output, string tables, Database? database, Summary summary)
    {
        var table = JsonNode.Parse(Text.Read(Path.Combine(tables, "external.json")))!["inputs"]!.AsArray();

        foreach (var entry in table.Select(node => node!.AsObject()))
        {
            var project = entry["project"]!.GetValue<string>();
            var source = entry["source"]!.GetValue<string>();
            var folders = entry["folders"]!.AsArray().Select(folder => folder!.GetValue<string>()).ToList();

            Input(repository, commit, Path.Combine(output, Population), database, summary, project, source, folders);
        }
    }

    private static void Input(Repository repository, string commit, string root, Database? database, Summary summary, string project, string source, List<string> folders)
    {
        var id = $"{project}-{source}";
        var folder = Path.Combine(root, id);
        var origin = $"{ThirdParty}/{project}";
        var directory = repository.PathOf(origin);

        // The code files directly in each folder, folder by folder in the order given and by name within one.
        var paths = folders
            .SelectMany(name => Directory.GetFiles(name.Length == 0 ? directory : Path.Combine(directory, name))
                .Where(path => CodeExtensions.Contains(Path.GetExtension(path), StringComparer.Ordinal))
                .OrderBy(path => Path.GetFileName(path), StringComparer.Ordinal)
                .Select(path => (Relative: name.Length == 0 ? Path.GetFileName(path) : $"{name}/{Path.GetFileName(path)}", Path: path)))
            .ToList();

        if (paths.Count == 0)
        {
            throw new ImportException($"{origin}: no code file in {string.Join(", ", folders)}.");
        }

        var files = new JsonArray();
        var taken = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var (_, path) in paths)
        {
            var name = Unique(Path.GetFileName(path), taken);
            Text.Write(Path.Combine(folder, "files", name), Neutral(Text.Read(path), summary));
            files.Add(new JsonObject { ["file"] = name, ["lang"] = Text.Language(name) });
        }

        // The schema of the excerpt's tables has no rows, so the fixture is the same script.
        var schema = Neutral(Text.Read(Path.Combine(directory, "schema.sql")), summary);
        if (Text.DataStatement.IsMatch(schema))
        {
            throw new ImportException($"{origin}/schema.sql writes rows; the schema of an excerpt has none.");
        }

        if (!schema.Contains(Text.SchemaPlaceholder, StringComparison.Ordinal))
        {
            throw new ImportException($"{origin}/schema.sql does not write the schema as {Text.SchemaPlaceholder}.");
        }

        Text.Write(Path.Combine(folder, "schema.sql"), schema);
        Text.Write(Path.Combine(folder, "fixture.sql"), schema);

        if (database is not null)
        {
            database.Drop(database.Load(schema));
        }

        var licence = new[] { "LICENSE.txt", "LICENSE" }.Select(name => Path.Combine(directory, name)).FirstOrDefault(File.Exists)
            ?? throw new ImportException($"{origin}: no licence file.");
        Text.Write(Path.Combine(folder, "LICENSE.txt"), Text.Read(licence));

        var readme = Text.WithoutByteOrderMark(Text.Read(Path.Combine(directory, "README.md")));
        var upstreamNotice = new[] { "NOTICE.txt", "NOTICE" }.Select(name => Path.Combine(directory, name)).FirstOrDefault(File.Exists);
        Text.Write(Path.Combine(folder, "NOTICE.md"), Notice(readme, folders, upstreamNotice is null ? null : Text.Read(upstreamNotice), summary));

        var upstream = Regex.Match(readme, @"\*\*Project:\*\* \[([^\]]+)\]\(([^)]+)\)");
        var upstreamCommit = Regex.Match(readme, @"\*\*Commit:\*\* `([0-9a-f]{40})` \((\d{4}-\d{2}-\d{2})\)");
        if (!upstream.Success || !upstreamCommit.Success)
        {
            throw new ImportException($"{origin}/README.md names no project or no commit in the form the import reads.");
        }

        Text.WriteJson(Path.Combine(folder, "input.json"), new JsonObject
        {
            ["id"] = id,
            ["population"] = Population,
            ["source"] = source,
            ["stratum"] = new JsonObject { ["kind"] = "case study", ["category"] = project },
            ["origin"] = new JsonObject
            {
                ["from"] =
                    $"Repository path {origin} at commit {commit}: the code files of {string.Join(", ", folders.Select(name => name.Length == 0 ? "the folder itself" : name + "/"))}, "
                    + $"schema.sql, README.md and the licence. An excerpt of {upstream.Groups[1].Value} ({upstream.Groups[2].Value}) at its commit {upstreamCommit.Groups[1].Value} of {upstreamCommit.Groups[2].Value}. "
                    + "The upstream source is older than firstPublic, which is the date the excerpt was first committed to this repository.",
                ["firstPublic"] = repository.FirstAdded(paths.Select(path => $"{origin}/{path.Relative}")),
            },
            ["files"] = files,
        });

        summary.Count(summary.Inputs, Population);
    }

    /// <summary>The text of an excerpt's file as an input carries it: the mark that names the tool in its neutral word, and no reference to a numbered decision. Nothing else changes.</summary>
    private static string Neutral(string text, Summary summary)
    {
        var marks = Regex.Matches(text, Regex.Escape(ExcerptMark)).Count;
        if (marks > 0)
        {
            summary.Strip("external: excerpt mark rewritten to \"Excerpt note:\" (occurrences)", marks);
            text = text.Replace(ExcerptMark, NeutralMark, StringComparison.Ordinal);
        }

        var references = DecisionReference.Matches(text).Count;
        if (references > 0)
        {
            summary.Strip("external: decision reference in parentheses removed (occurrences)", references);
            text = DecisionReference.Replace(text, string.Empty);
        }

        return text;
    }

    /// <summary>
    /// The notice of an input: that the files are an excerpt, how a change is marked, and the description kept with the
    /// excerpt at its origin - the project, its commit, its licence, what was taken and what was changed - with the headings
    /// one level down, the links to the licence pointed at the files of the input, and the project's NOTICE file at the end.
    /// </summary>
    private static string Notice(string readme, List<string> folders, string? upstreamNotice, Summary summary)
    {
        var body = Neutral(readme, summary);
        body = Regex.Replace(body, @"\[`LICENSE(?:\.txt)?`\]\(LICENSE(?:\.txt)?\)", "[`LICENSE.txt`](LICENSE.txt)");
        body = Regex.Replace(body, @"\[`NOTICE(?:\.txt)?`\]\(NOTICE(?:\.txt)?\)", "the project's `NOTICE` file, reproduced at the end of this document");
        body = Regex.Replace(body, "^#", "##", RegexOptions.Multiline);

        if (Regex.Match(body, @"\]\((?!https?://)(?!LICENSE\.txt\))[^)]*\)") is { Success: true } link)
        {
            throw new ImportException($"The description of the excerpt links to a file the input does not have: {link.Value}");
        }

        var text = new StringBuilder();
        text.Append("# Notice\n\n");
        text.Append("The files under `files/` are an excerpt of a third-party project. They are not the whole project and not an unchanged copy of it. `LICENSE.txt` is the licence of the project.\n\n");
        text.Append("- Every file opens, after the project's own licence header where it has one, with a note that names the project, the commit and the path of the file, and says whether the file was changed. A changed place inside a file has a note of its own. A note begins with `Excerpt note:`.\n");
        text.Append("- `schema.sql` and `fixture.sql` are not files of the project. Their opening note says what they were made from. They hold tables and no rows.\n");
        text.Append($"- The description below was kept with the excerpt where this input was taken from. It covers the whole excerpt. This input holds the code files of {string.Join(" and ", folders.Where(name => name.Length > 0).Select(name => $"`{name}/`"))}, without their folders.\n");
        text.Append("- Where the description or a note says `README.md`, it means this document. \"The tool\" in them is the program the excerpt was first prepared for.\n");
        text.Append("- Changed for this input, in the files and in the description: the first word of a note, references to numbered records of the place of origin, and line endings.\n\n");
        text.Append("---\n\n");
        text.Append(body.Trim('\n')).Append('\n');

        if (upstreamNotice is not null)
        {
            var fence = new string('`', Math.Max(3, Regex.Matches(upstreamNotice, "`+").Select(match => match.Length).DefaultIfEmpty(0).Max() + 1));
            text.Append("\n---\n\n## The NOTICE file of the project\n\n");
            text.Append(fence).Append("text\n").Append(upstreamNotice.TrimEnd('\n')).Append('\n').Append(fence).Append('\n');
        }

        return text.ToString();
    }

    /// <summary>A file name no earlier file of the input has: the name, or the name with a number before its extension.</summary>
    private static string Unique(string name, HashSet<string> taken)
    {
        if (taken.Add(name))
        {
            return name;
        }

        var extension = Path.GetExtension(name);
        var stem = name[..^extension.Length];
        for (var number = 2; ; number++)
        {
            var candidate = $"{stem}-{number}{extension}";
            if (taken.Add(candidate))
            {
                return candidate;
            }
        }
    }
}

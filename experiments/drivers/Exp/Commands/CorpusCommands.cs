using System.Globalization;
using Experiments.Drivers.Shared;

namespace Experiments.Drivers;

/// <summary>
/// `exp corpus fetch`, `exp corpus check` and `exp corpus search`: the documentation of the targets
/// that the variant `docs` puts into its prompts and the tool `search_documentation` returns. The
/// manifest `prompts/corpus.json` is in git, the files under `corpus/` are not.
/// </summary>
internal static class CorpusCommands
{
    public static readonly Command Fetch = new(
        "corpus fetch",
        "corpus fetch [--frameworks <list>]",
        ["frameworks"],
        [],
        RunFetch);

    public static readonly Command CheckCommand = new(
        "corpus check",
        "corpus check [--frameworks <list>]",
        ["frameworks"],
        [],
        RunCheck);

    public static readonly Command Search = new(
        "corpus search",
        "corpus search <Framework> (<query…> | --input <set/input>) [--budget <characters>] [--inputs <root>]",
        ["budget", "input", "inputs"],
        [],
        RunSearch);

    /// <summary>Downloads every file of the manifest that is missing or differs, and checks its SHA-256 before it is written.</summary>
    private static int RunFetch(Arguments arguments, Context context)
    {
        arguments.NoMoreThan(0);
        var layout = Layout.Find(context);
        var manifest = layout.Corpus().Manifest;
        var problems = new List<string>();
        foreach (var framework in Selected(manifest, arguments))
        {
            if (!framework.HasDocuments)
            {
                context.Out.WriteLine($"{framework.Id}: no documentation. {framework.Excluded}");
                continue;
            }

            var (kept, written) = (0, 0);
            foreach (var source in framework.Sources)
            {
                if (CorpusManifest.Problem(layout.Root, source) is null)
                {
                    kept++;
                    continue;
                }

                byte[] bytes;
                try
                {
                    bytes = context.Download(source.Url);
                }
                catch (ExpException exception)
                {
                    problems.Add($"{framework.Id} {source.Path}: {exception.Message}");
                    continue;
                }

                var hash = CorpusText.Sha256(bytes);
                if (hash != source.Sha256)
                {
                    problems.Add($"{framework.Id} {source.Path}: the download has the SHA-256 {hash}, the manifest holds {source.Sha256}. Not written.");
                    continue;
                }

                var file = CorpusManifest.LocalPath(layout.Root, source);
                Directory.CreateDirectory(Path.GetDirectoryName(file)!);
                var temporary = file + ".download";
                File.WriteAllBytes(temporary, bytes);
                File.Move(temporary, file, overwrite: true);
                written++;
            }

            context.Out.WriteLine($"{framework.Id}: {framework.Sources.Count} files, {kept} were there, {written} downloaded.");
        }

        problems.AddRange(VersionProblems(layout, manifest));
        foreach (var problem in problems)
        {
            context.Out.WriteLine(problem);
        }

        return problems.Count > 0 ? 1 : 0;
    }

    /// <summary>Checks the files on disk against the manifest without the network, and cuts them into passages.</summary>
    private static int RunCheck(Arguments arguments, Context context)
    {
        arguments.NoMoreThan(0);
        var layout = Layout.Find(context);
        var library = layout.Corpus();
        var manifest = library.Manifest;
        var problems = new List<string>();
        foreach (var framework in Selected(manifest, arguments))
        {
            if (!framework.HasDocuments)
            {
                context.Out.WriteLine($"{framework.Id}: no documentation. {framework.Excluded}");
                continue;
            }

            var found = manifest.Verify(layout.Root, [framework.Id]);
            problems.AddRange(found);
            if (found.Count > 0)
            {
                context.Out.WriteLine($"{framework.Id}: {framework.Sources.Count} files, {found.Count} missing or changed.");
                continue;
            }

            var index = library.Index(framework.Id)!;
            var bytes = framework.Sources.Sum(source => new FileInfo(CorpusManifest.LocalPath(layout.Root, source)).Length);
            context.Out.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"{framework.Id}: {framework.Sources.Count} files, {bytes} bytes, {index.Passages.Count} passages of {framework.Sources.Count(source => source.Indexed)} documents."));
        }

        problems.AddRange(VersionProblems(layout, manifest));
        foreach (var problem in problems)
        {
            context.Out.WriteLine(problem);
        }

        context.Out.WriteLine($"prompts/corpus.json: SHA-256 {manifest.Sha256}.");
        return problems.Count > 0 ? 1 : 0;
    }

    /// <summary>
    /// The passages of a framework for a query, as the tool shows them (or with `--input`, as the
    /// prompt of `docs` for a cell of that input shows them), with the score of each.
    /// </summary>
    private static int RunSearch(Arguments arguments, Context context)
    {
        var framework = arguments.PositionalAt(0, "the framework");
        var layout = Layout.Find(context);
        CorpusQuery query;
        int budget;
        if (arguments.Option("input") is { } named)
        {
            arguments.NoMoreThan(1);
            var frameworks = Frameworks.Load(layout);
            query = Renderer.DocumentationQuery(Inputs.Load(arguments.Option("inputs") ?? layout.Inputs, named, frameworks), frameworks.Get(framework));
            budget = arguments.Integer("budget", CorpusIndex.PromptBudget);
        }
        else
        {
            query = CorpusQuery.Text(string.Join(' ', arguments.Positional.Skip(1)));
            if (query.Parts[0].Trim().Length == 0)
            {
                throw new ExpException("Name the words to search for after the framework, or an input with --input.");
            }

            budget = arguments.Integer("budget", CorpusIndex.ToolBudget);
        }

        var library = layout.Corpus();
        CorpusIndex? index;
        try
        {
            index = library.Index(framework);
        }
        catch (CorpusException exception)
        {
            throw new ExpException(exception.Message);
        }

        if (index is null)
        {
            context.Out.WriteLine($"No documentation of {framework}: {library.Absence(framework)}");
            return 1;
        }

        var retrieval = index.Retrieve(query, budget, layout.Forbidden());
        foreach (var (ranked, number) in retrieval.Taken.Select((ranked, index) => (ranked, index + 1)))
        {
            context.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{number}\t{ranked.Score:0.000000}\t{ranked.Passage.Source}\t{ranked.Passage.Heading}"));
        }

        context.Out.WriteLine($"{retrieval.Taken.Count} passages, {retrieval.Text.Length} characters, {retrieval.Skipped} skipped for a forbidden name.");
        context.Out.WriteLine();
        context.Out.WriteLine(retrieval.Text);
        return 0;
    }

    private static IEnumerable<CorpusFramework> Selected(CorpusManifest manifest, Arguments arguments)
    {
        var named = arguments.List("frameworks");
        foreach (var name in named.Where(name => manifest.For(name) is null))
        {
            throw new ExpException($"prompts/corpus.json has no framework '{name}'.");
        }

        return manifest.Frameworks.Where(framework => named.Length == 0 || named.Contains(framework.Id));
    }

    /// <summary>A framework of the manifest whose version is not the pinned version of `prompts/frameworks.json`.</summary>
    private static IEnumerable<string> VersionProblems(Layout layout, CorpusManifest manifest)
    {
        var frameworks = Frameworks.Load(layout);
        foreach (var framework in manifest.Frameworks)
        {
            if (!frameworks.Has(framework.Id))
            {
                yield return $"{framework.Id}: no framework of prompts/frameworks.json.";
            }
            else if (frameworks.Get(framework.Id).Version != framework.Version)
            {
                yield return $"{framework.Id}: the corpus is of the version {framework.Version}, prompts/frameworks.json pins {frameworks.Get(framework.Id).Version}.";
            }
        }

        foreach (var missing in frameworks.All.Where(framework => manifest.For(framework.Id) is null))
        {
            yield return $"{missing.Id}: prompts/corpus.json does not name it. A framework without documentation is named with the reason (\"excluded\").";
        }
    }
}

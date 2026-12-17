using System.Diagnostics;
using System.Text.Json.Nodes;
using Experiments.Drivers.Shared;

namespace Experiments.Drivers.Attempts.Channels;

/// <summary>A tool could not be run for a reason outside the model: the attempt fails and the call stops.</summary>
internal sealed class ToolFailure(string message) : Exception(message);

/// <summary>One call of a tool as the model made it: the identifier the protocol gave it, the name and the arguments as streamed.</summary>
internal sealed record ToolCall(string Id, string Name, string Arguments);

/// <summary>
/// A tool the driver defines for the variant <c>tools</c>: its name, what the model is told of it,
/// the JSON schema of its arguments, and a function from the arguments to the text of its result.
/// Adding a tool is one more entry of <see cref="ToolList.All"/>.
/// </summary>
internal sealed record ToolSpec(string Name, string Description, JsonObject Parameters, Func<ToolContext, JsonObject, CancellationToken, Task<string>> Run)
{
    /// <summary>The declaration without the function, as <c>turns.json</c> keeps it.</summary>
    public JsonObject Declaration() => new() { ["name"] = Name, ["description"] = Description, ["parameters"] = Parameters.DeepClone() };
}

/// <summary>The tools of the variant <c>tools</c>. Every attempt of the variant is offered all of them, and the template names them.</summary>
internal static class ToolList
{
    public static readonly IReadOnlyList<ToolSpec> All = [CheckTool.Spec, SearchDocumentationTool.Spec];
}

/// <summary>What a tool may use of the attempt it serves.</summary>
internal sealed class ToolContext(RunFolder run, string attempt, Cell cell, JudgeRunner judge, DocumentationCorpus corpus)
{
    private int checks;

    public RunFolder Run { get; } = run;

    public string Attempt { get; } = attempt;

    public Cell Cell { get; } = cell;

    public JudgeRunner Judge { get; } = judge;

    public DocumentationCorpus Corpus { get; } = corpus;

    public int NextCheck() => ++checks;
}

/// <summary>
/// The corpus of the documentation as the tool <c>search_documentation</c> uses it: found in the folder
/// of the experiments the judges are found in, its manifest checked against the SHA-256 the run
/// records, and the files of every target that waits checked before the first request.
/// </summary>
internal sealed class DocumentationCorpus
{
    private readonly CorpusLibrary library;

    public IReadOnlyList<string> Forbidden { get; }

    private DocumentationCorpus(CorpusLibrary library, IReadOnlyList<string> forbidden) => (this.library, Forbidden) = (library, forbidden);

    public static DocumentationCorpus Prepare(RunFolder run, string root, IEnumerable<string> targets)
    {
        try
        {
            var library = CorpusLibrary.Open(root);
            if (run.Manifest["corpus"] is System.Text.Json.Nodes.JsonObject recorded && Json.Str(recorded, "sha256") is { Length: > 0 } sha256 && sha256 != library.Manifest.Sha256)
            {
                throw new DriverException($"The tool search_documentation needs the corpus the run was initialized with: prompts/corpus.json has the SHA-256 {library.Manifest.Sha256}, run.json records {sha256}. Nothing was sent.");
            }

            foreach (var target in targets.Distinct(StringComparer.Ordinal))
            {
                library.Index(target);
            }

            return new DocumentationCorpus(library, CorpusLibrary.Forbidden(root));
        }
        catch (CorpusException e)
        {
            throw new DriverException($"The tool search_documentation needs the corpus of the documentation. {e.Message} Nothing was sent.");
        }
    }

    /// <summary>The index of a target, or null where the corpus holds no documentation of it.</summary>
    public CorpusIndex? Index(string target) => library.Index(target);

    public string Title(string target) => library.Manifest.For(target)?.Title ?? target;
}

/// <summary>
/// The tool <c>search_documentation</c>: its one argument is the text of a query. The driver ranks the
/// passages of the documentation of the target of the cell for it as <c>exp corpus search</c> does
/// (<c>drivers/Shared/CorpusIndex.cs</c>) and returns the best within <see cref="CorpusIndex.ToolBudget"/>
/// characters, each with its source and headings. A target without documentation is answered so.
/// </summary>
internal static class SearchDocumentationTool
{
    public static readonly ToolSpec Spec = new(
        "search_documentation",
        "Searches the documentation of the target framework of the task, at the version of the task, and returns the passages that match the query best, each with its source and section. The search is by words, without a model: name the annotations, methods, elements, keywords or concepts you want to read about.",
        new JsonObject
        {
            ["type"] = "object",
            ["properties"] = new JsonObject
            {
                ["query"] = new JsonObject
                {
                    ["type"] = "string",
                    ["description"] = "The words to search for, for example `composite key IdClass` or `group by having`.",
                },
            },
            ["required"] = new JsonArray("query"),
        },
        RunAsync);

    private static Task<string> RunAsync(ToolContext context, JsonObject arguments, CancellationToken cancellation)
    {
        if (arguments["query"] is not JsonValue value || !value.TryGetValue<string>(out var query) || query.Trim().Length == 0)
        {
            return Task.FromResult("The call carries no argument `query` with words to search for. Nothing was searched.");
        }

        var target = context.Cell.Target;
        CorpusIndex? index;
        try
        {
            index = context.Corpus.Index(target);
        }
        catch (CorpusException e)
        {
            throw new ToolFailure(e.Message);
        }

        if (index is null)
        {
            return Task.FromResult("No documentation of the target framework is available to this tool. Nothing was searched.");
        }

        var retrieval = index.Retrieve(CorpusQuery.Text(query), CorpusIndex.ToolBudget, context.Corpus.Forbidden);
        return Task.FromResult(retrieval.Taken.Count == 0
            ? $"No passage of the {context.Corpus.Title(target)} matches the query."
            : $"Passages of the {context.Corpus.Title(target)}, the best match first:\n\n{retrieval.Text}");
    }
}

/// <summary>
/// The tool <c>check</c>: its one argument is a whole reply document in the form of the answer. The
/// driver writes it as <c>reply.md</c> of a scratch attempt folder under <c>work/tools/</c>, starts the
/// judge of the target as <c>exp judge</c> does, with <c>--normalize</c>, and returns the feedback of
/// the verdict: what a user with the judge sees, and nothing of the reference.
/// </summary>
internal static class CheckTool
{
    public static readonly ToolSpec Spec = new(
        "check",
        "Checks a whole answer to the task: the caller compiles its files against the target framework, lets the framework accept the mapping, runs every query over test data and compares its rows with the rows the source query returns over the same data. The result names the level the answer reached, the errors of the compiler and the framework, and for every query whether it returned the same rows. It never shows the expected rows.",
        new JsonObject
        {
            ["type"] = "object",
            ["properties"] = new JsonObject
            {
                ["reply"] = new JsonObject
                {
                    ["type"] = "string",
                    ["description"] = "The whole answer in the form the task gives: every file as a line `FILE: <file name> | <role>` with one fenced block below it, then the line `REPORT:` and the report.",
                },
            },
            ["required"] = new JsonArray("reply"),
        },
        RunAsync);

    private static async Task<string> RunAsync(ToolContext context, JsonObject arguments, CancellationToken cancellation)
    {
        if (arguments["reply"] is not JsonValue value || !value.TryGetValue<string>(out var reply) || reply.Trim().Length == 0)
        {
            return "The call carries no argument `reply` with a whole answer. Nothing was checked.";
        }

        var name = $"{context.Attempt}-check-{context.NextCheck()}";
        var verdict = await context.Judge.JudgeAsync(context.Run, name, context.Cell.Input, context.Cell.Target, reply, cancellation);
        try
        {
            return Feedback.FromVerdict(verdict, InputItems(context.Run, context.Cell.Input)).Text;
        }
        catch (InvalidDataException e)
        {
            throw new ToolFailure($"the verdict of {name} could not be read: {e.Message}");
        }
    }

    /// <summary>The names of the items of the input, or null where its <c>input.json</c> cannot be read.</summary>
    private static List<string>? InputItems(RunFolder run, string input)
    {
        var file = Path.Combine(run.InputsDirectory, input.Replace('/', Path.DirectorySeparatorChar), "input.json");
        return File.Exists(file) && Json.TryParse(File.ReadAllText(file)) is JsonObject root && Json.Arr(root, "items") is { } items
            ? [.. items.Select(item => Json.Str(item, "name")).OfType<string>()]
            : null;
    }
}

/// <summary>
/// Starts the judge of a target for one scratch attempt, as <c>exp judge</c> starts it: found through
/// <c>judge/judges.json</c> of the folder of the experiments, started from that folder with the paths
/// under it relative to it, with <c>--normalize</c>. The start itself is a function, so that a test
/// stands in for the judge.
/// </summary>
internal sealed class JudgeRunner(Func<JudgeProcess, CancellationToken, Task<int>>? start = null)
{
    private readonly Func<JudgeProcess, CancellationToken, Task<int>> start = start ?? StartProcessAsync;

    private List<JudgeSettings> judges = [];

    /// <summary>The folder of the experiments: the working folder of the judge.</summary>
    public string Root { get; private set; } = string.Empty;

    /// <summary>
    /// Finds the folder of the experiments and checks that the judge of every target is there. The
    /// folder is the one <c>EXPERIMENTS_ROOT</c> names, or the first that holds <c>judge/judges.json</c>,
    /// searched upwards from the inputs of the run, from the run, from the current folder and from the program.
    /// </summary>
    public void Prepare(RunFolder run, IEnumerable<string> targets)
    {
        Root = FindRoot(run);
        try
        {
            judges = JudgeSettings.Read(Path.Combine(Root, JudgeSettings.RelativeFile));
            foreach (var target in targets.Distinct(StringComparer.Ordinal))
            {
                if (JudgeSettings.For(judges, target).Missing(Root) is { } missing)
                {
                    throw new DriverException($"The tool check needs the judge of {target}. {missing}");
                }
            }
        }
        catch (JudgeSettingsException e)
        {
            throw new DriverException(e.Message);
        }
    }

    private static string FindRoot(RunFolder run)
    {
        if (Environment.GetEnvironmentVariable("EXPERIMENTS_ROOT") is { Length: > 0 } named)
        {
            return File.Exists(Path.Combine(named, JudgeSettings.RelativeFile))
                ? Path.GetFullPath(named)
                : throw new DriverException($"EXPERIMENTS_ROOT names {named}, which holds no {JudgeSettings.RelativeFile}.");
        }

        foreach (var origin in new[] { run.InputsDirectory, run.Root, Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
        {
            for (var folder = new DirectoryInfo(Path.GetFullPath(origin)); folder is not null; folder = folder.Parent)
            {
                if (File.Exists(Path.Combine(folder.FullName, JudgeSettings.RelativeFile)))
                {
                    return folder.FullName;
                }
            }
        }

        throw new DriverException($"The tool check needs the judges: no {JudgeSettings.RelativeFile} was found above the inputs, the run, the current folder or the program. EXPERIMENTS_ROOT names the folder of the experiments.");
    }

    /// <summary>Judges one reply after normalization and returns the verdict as its text. Throws <see cref="ToolFailure"/> where the judge wrote none.</summary>
    public async Task<string> JudgeAsync(RunFolder run, string name, string input, string target, string reply, CancellationToken cancellation)
    {
        var tools = Path.Combine(run.WorkDirectory, "tools");
        var folder = Path.Combine(tools, name);
        var verdict = Path.Combine(tools, name + ".normalized.json");
        try
        {
            if (Directory.Exists(folder))
            {
                Directory.Delete(folder, recursive: true);
            }

            Directory.CreateDirectory(folder);
            File.Delete(verdict);
            File.WriteAllText(Path.Combine(folder, "reply.md"), Text.Lf(reply), Text.Utf8);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            throw new ToolFailure($"the scratch attempt {name} could not be written: {e.Message}");
        }

        JudgeSettings judge;
        try
        {
            judge = JudgeSettings.For(judges, target);
        }
        catch (JudgeSettingsException e)
        {
            throw new ToolFailure(e.Message);
        }

        var arguments = JudgeSettings.VerdictArguments(
            JudgeSettings.RelativeTo(Root, Path.Combine(run.InputsDirectory, input.Replace('/', Path.DirectorySeparatorChar))),
            JudgeSettings.RelativeTo(Root, folder),
            target,
            JudgeSettings.RelativeTo(Root, verdict),
            normalize: true,
            JudgeSettings.RelativeTo(Root, Path.Combine(tools, "judge")));
        JudgeProcess process;
        if (judge.Batch)
        {
            var batch = Path.Combine(tools, name + ".batch.tsv");
            File.WriteAllText(batch, JudgeSettings.BatchLine(arguments), Text.Utf8);
            process = judge.BatchOf(batch, Root);
        }
        else
        {
            process = judge.Single(arguments, Root);
        }

        var code = await start(process, cancellation);
        if (code != 0)
        {
            throw new ToolFailure($"the judge '{judge.Name}' ended with the exit code {code}");
        }

        return File.Exists(verdict)
            ? File.ReadAllText(verdict, Text.Utf8)
            : throw new ToolFailure($"the judge '{judge.Name}' wrote no verdict");
    }

    /// <summary>Starts the judge as a process. Its output goes to a file beside the verdict under <c>work/tools/</c>, not to the output of the driver.</summary>
    public static async Task<int> StartProcessAsync(JudgeProcess request, CancellationToken cancellation)
    {
        var info = new ProcessStartInfo(JudgeSettings.OnPath(request.FileName))
        {
            WorkingDirectory = request.WorkingDirectory,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true,
        };
        foreach (var argument in request.Arguments)
        {
            info.ArgumentList.Add(argument);
        }

        Process process;
        try
        {
            process = Process.Start(info) ?? throw new ToolFailure($"'{request.FileName}' did not start");
        }
        catch (System.ComponentModel.Win32Exception e)
        {
            throw new ToolFailure($"'{request.FileName}' did not start: {e.Message}");
        }

        using (process)
        {
            var output = process.StandardOutput.ReadToEndAsync(cancellation);
            var error = process.StandardError.ReadToEndAsync(cancellation);
            try
            {
                await process.WaitForExitAsync(cancellation);
            }
            catch (OperationCanceledException)
            {
                process.Kill(entireProcessTree: true);
                throw;
            }

            var log = request.Arguments.SkipWhile(argument => argument != "--out").Skip(1).FirstOrDefault()
                ?? request.Arguments.SkipWhile(argument => argument != "--batch").Skip(1).FirstOrDefault();
            if (log is not null)
            {
                var path = Path.Combine(request.WorkingDirectory, log) + ".log";
                File.WriteAllText(path, await output + await error, Text.Utf8);
            }

            return process.ExitCode;
        }
    }
}

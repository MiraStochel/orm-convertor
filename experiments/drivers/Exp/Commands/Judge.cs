using System.Text.Json;
using System.Text.RegularExpressions;

namespace Experiments.Drivers;

/// <summary>
/// `exp judge`: calls the judge of the target for every attempt that has a reply and lacks a
/// verdict, as received and after normalization, and writes `items.tsv` again. How a judge is
/// started is read from `judge/judges.json`. The judge itself is another program.
/// </summary>
internal static class Judge
{
    public static readonly Command Command = new(
        "judge",
        "judge <run folder> [--attempts <glob or list>] [--normalize both|no|only] [--inputs <root>] [--settings <judges.json>]",
        ["attempts", "normalize", "inputs", "settings"],
        [],
        Run);

    private sealed record Settings(string Name, string[] Targets, string Command, string[] Arguments, string[] Requires, bool Batch, string Hint);

    /// <summary>One verdict to write, and the arguments of the judge that writes it.</summary>
    private sealed record Job(string Attempt, string Input, string AttemptFolder, string Target, string Out, bool Normalize, string Work)
    {
        public List<string> Arguments()
        {
            var arguments = new List<string> { Input, AttemptFolder, "--target", Target, "--out", Out };
            if (Normalize)
            {
                arguments.Add("--normalize");
            }

            arguments.AddRange(["--work", Work]);
            return arguments;
        }
    }

    private static int Run(Arguments arguments, Context context)
    {
        arguments.NoMoreThan(1);
        var run = new RunFolder(arguments.PositionalAt(0, "the run folder"));
        var layout = Layout.Find(context, run.Folder);
        var mode = arguments.Option("normalize") ?? "both";
        if (mode is not ("both" or "no" or "only"))
        {
            throw new ExpException("--normalize takes both, no or only.");
        }

        var inputsRoot = PromptsRender.InputsRoot(layout, run.ReadManifest(), arguments.Option("inputs"));
        var judges = ReadSettings(arguments.Option("settings") ?? layout.JudgeSettings);
        var cells = run.Cells().ToDictionary(cell => cell.Id, StringComparer.Ordinal);
        var filters = arguments.List("attempts").Select(Glob).ToList();

        // One work folder serves the run: the judge writes the files of a reply into a folder of its own under it.
        var work = Text.RelativeTo(layout.Root, Path.Combine(run.Work, "judge"));
        var tasks = new List<(Settings Judge, Job Job)>();
        foreach (var row in run.ReadLedger().Rows)
        {
            var attempt = row["attempt"];
            if (!File.Exists(run.Reply(attempt)) || !cells.TryGetValue(row["cell"], out var cell)
                || (filters.Count > 0 && !filters.Any(filter => filter.IsMatch(attempt))))
            {
                continue;
            }

            var judge = judges.FirstOrDefault(candidate => candidate.Targets.Contains(cell.Target))
                ?? throw new ExpException($"No judge of the settings names the target {cell.Target}.");
            foreach (var normalize in new[] { false, true })
            {
                if ((normalize ? mode == "no" : mode == "only") || File.Exists(run.Verdict(attempt, normalize)))
                {
                    continue;
                }

                tasks.Add((judge, new Job(
                    attempt,
                    Text.RelativeTo(layout.Root, Path.Combine(inputsRoot, cell.Input)),
                    Text.RelativeTo(layout.Root, run.Attempt(attempt)),
                    cell.Target,
                    Text.RelativeTo(layout.Root, run.Verdict(attempt, normalize)),
                    normalize,
                    work)));
            }
        }

        var failures = 0;
        if (tasks.Count > 0)
        {
            Directory.CreateDirectory(run.Verdicts);
            Directory.CreateDirectory(run.Work);
        }

        foreach (var group in tasks.GroupBy(task => task.Judge))
        {
            var judge = group.Key;
            foreach (var required in judge.Requires.Where(required => !File.Exists(Path.Combine(layout.Root, required))))
            {
                throw new ExpException($"The judge '{judge.Name}' was not found: {required} is missing under the folder of the experiments. {(judge.Hint.Length > 0 ? judge.Hint : "Build it, or correct judge/judges.json.")}");
            }

            if (judge.Batch)
            {
                // One judging per line: the arguments of one call, separated by tabs.
                var file = Path.Combine(run.Work, $"judge-batch-{judge.Name}.tsv");
                Text.Write(file, string.Concat(group.Select(task => string.Join('\t', task.Job.Arguments()) + "\n")));
                var code = context.Start(new ProcessRequest(judge.Command, [.. judge.Arguments, "--batch", Text.RelativeTo(layout.Root, file)], layout.Root));
                if (code != 0)
                {
                    context.Out.WriteLine($"The judge '{judge.Name}' ended with the exit code {code}.");
                    failures++;
                }
            }
            else
            {
                foreach (var (_, task) in group)
                {
                    var code = context.Start(new ProcessRequest(judge.Command, [.. judge.Arguments, .. task.Arguments()], layout.Root));
                    if (code != 0)
                    {
                        context.Out.WriteLine($"{task.Attempt}: the judge '{judge.Name}' ended with the exit code {code}.");
                        failures++;
                    }
                }
            }
        }

        var written = 0;
        foreach (var (_, task) in tasks)
        {
            if (File.Exists(Path.Combine(layout.Root, task.Out)))
            {
                written++;
            }
            else
            {
                context.Out.WriteLine($"{task.Attempt}: no verdict{(task.Normalize ? " after normalization" : string.Empty)} was written.");
                failures++;
            }
        }

        var items = Items.Rewrite(run, Items.FromInputs(layout, inputsRoot));
        context.Out.WriteLine($"{run.Name}: {written} of {tasks.Count} verdicts written, items.tsv has {items.Rows.Count} rows.");
        return failures > 0 ? 1 : 0;
    }

    private static Regex Glob(string pattern) =>
        new("^" + Regex.Escape(pattern).Replace(@"\*", ".*").Replace(@"\?", ".") + "$", RegexOptions.CultureInvariant);

    private static List<Settings> ReadSettings(string file)
    {
        if (!File.Exists(file))
        {
            throw new ExpException($"{file}: the settings of the judges were not found.");
        }

        try
        {
            using var document = JsonDocument.Parse(Text.Read(file), Text.TolerantJson);
            return [.. document.RootElement.GetProperty("judges").EnumerateArray().Select(judge => new Settings(
                judge.GetProperty("name").GetString()!,
                Strings(judge, "targets"),
                judge.GetProperty("command").GetString()!,
                Strings(judge, "arguments"),
                Strings(judge, "requires"),
                judge.TryGetProperty("batch", out var batch) && batch.ValueKind == JsonValueKind.True,
                judge.TryGetProperty("hint", out var hint) && hint.ValueKind == JsonValueKind.String ? hint.GetString()! : string.Empty))];
        }
        catch (Exception exception) when (exception is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            throw new ExpException($"{file}: {exception.Message}");
        }

        static string[] Strings(JsonElement parent, string name) =>
            parent.TryGetProperty(name, out var list) && list.ValueKind == JsonValueKind.Array ? [.. list.EnumerateArray().Select(entry => entry.GetString()!)] : [];
    }
}

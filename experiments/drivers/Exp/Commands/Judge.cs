using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Experiments.Drivers.Shared;

namespace Experiments.Drivers;

/// <summary>
/// `exp judge`: calls the judge of the target for every attempt that has a reply and lacks a
/// verdict, as received and after normalization, and writes `items.tsv` again. How a judge is
/// started is read from `judge/judges.json`. The judge itself is another program. Every judging
/// is recorded in `judgings` of `run.json` with the git tree of `judge/` it was made with, and a
/// run whose verdicts were made by another tree gets no further verdict, unless `--rejudge`
/// removes them all and judges the run again.
/// </summary>
internal static class Judge
{
    public static readonly Command Command = new(
        "judge",
        "judge <run folder> [--attempts <glob or list>] [--normalize both|no|only] [--inputs <root>] [--settings <judges.json>] [--rejudge] [--dry-run]",
        ["attempts", "normalize", "inputs", "settings"],
        ["rejudge", "dry-run"],
        Run);

    /// <summary>The tree of `judge/` at HEAD and whether `judge/` has changes not committed: null where git or a repository is missing.</summary>
    internal static (string? Tree, bool? Uncommitted) JudgeTree(string experimentsRoot)
    {
        var tree = RunInit.GitOutput(experimentsRoot, "rev-parse", "HEAD:./judge");
        if (tree is not { Length: > 0 })
        {
            return (null, null);
        }

        var status = RunInit.GitOutput(experimentsRoot, "status", "--porcelain", "--", "judge");
        return (tree, status is null ? null : status.Length > 0);
    }

    /// <summary>One verdict to write, and the arguments of the judge that writes it.</summary>
    private sealed record Job(string Attempt, string Out, bool Normalize, List<string> Arguments);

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

        var manifest = run.ReadManifest();
        var (tree, uncommitted) = JudgeTree(layout.Root);
        var rejudge = arguments.Flag("rejudge");
        var dryRun = arguments.Flag("dry-run");
        if (rejudge && arguments.List("attempts").Length > 0)
        {
            throw new ExpException("--rejudge judges the whole run again: it takes no --attempts.");
        }

        if (rejudge && dryRun)
        {
            // A dry run removes nothing: it lists what --rejudge would judge.
        }
        else if (rejudge)
        {
            // Every verdict of the run goes, and with it the record of the judgings that made them.
            if (Directory.Exists(run.Verdicts))
            {
                foreach (var file in Directory.GetFiles(run.Verdicts, "*.json"))
                {
                    File.Delete(file);
                }
            }

            manifest.Remove("judgings");
            run.WriteManifest(manifest);
        }
        else
        {
            var others = (manifest["judgings"] as JsonArray ?? []).OfType<JsonObject>()
                .Select(judging => judging["judgeTree"]?.ToString()).Where(recorded => recorded != tree).Distinct().ToList();
            if (others.Count > 0 && dryRun)
            {
                context.Out.WriteLine($"{run.Name}: its verdicts were made by the judge tree {string.Join(", ", others.Select(other => other ?? "(not recorded)"))}, and judge/ at HEAD is {tree ?? "(no git)"}: a judging would be refused without --rejudge.");
            }
            else if (others.Count > 0)
            {
                throw new ExpException($"{run.Name}: its verdicts were made by the judge tree {string.Join(", ", others.Select(other => other ?? "(not recorded)"))}, and judge/ at HEAD is {tree ?? "(no git)"}. Verdicts of two judges are not mixed in one run: --rejudge removes the verdicts and judges the run again.");
            }

            if (!dryRun && manifest["judgings"] is null && Directory.Exists(run.Verdicts) && Directory.EnumerateFiles(run.Verdicts, "*.json").Any())
            {
                throw new ExpException($"{run.Name}: it has verdicts and no record of the judge that made them (judgings in run.json). Record the judgings, or --rejudge removes the verdicts and judges the run again.");
            }
        }

        var inputsRoot = PromptsRender.RunInputsRoot(layout, run, manifest, arguments.Option("inputs"), context.Error);
        var judges = ReadSettings(arguments.Option("settings") ?? layout.JudgeSettings);
        var cells = run.Cells().ToDictionary(cell => cell.Id, StringComparer.Ordinal);
        var filters = arguments.List("attempts").Select(Glob).ToList();

        // One work folder serves the run: the judge writes the files of a reply into a folder of its own under it.
        var work = Text.RelativeTo(layout.Root, Path.Combine(run.Work, "judge"));
        var tasks = new List<(JudgeSettings Judge, Job Job)>();
        foreach (var row in run.ReadLedger().Rows)
        {
            var attempt = row["attempt"];
            if (!File.Exists(run.Reply(attempt)) || !cells.TryGetValue(row["cell"], out var cell)
                || (filters.Count > 0 && !filters.Any(filter => filter.IsMatch(attempt))))
            {
                continue;
            }

            JudgeSettings judge;
            try
            {
                judge = JudgeSettings.For(judges, cell.Target);
            }
            catch (JudgeSettingsException exception)
            {
                throw new ExpException(exception.Message);
            }

            foreach (var normalize in new[] { false, true })
            {
                if ((normalize ? mode == "no" : mode == "only") || (File.Exists(run.Verdict(attempt, normalize)) && !(rejudge && dryRun)))
                {
                    continue;
                }

                var output = Text.RelativeTo(layout.Root, run.Verdict(attempt, normalize));
                tasks.Add((judge, new Job(attempt, output, normalize, JudgeSettings.VerdictArguments(
                    Text.RelativeTo(layout.Root, Path.Combine(inputsRoot, cell.Input)),
                    Text.RelativeTo(layout.Root, run.Attempt(attempt)),
                    cell.Target,
                    output,
                    normalize,
                    work))));
            }
        }

        if (dryRun)
        {
            // What would be judged, against which input and which items: nothing is started or written.
            var itemsOf = Items.FromInputs(layout, inputsRoot);
            var cellOf = run.ReadLedger().Rows.ToDictionary(row => row["attempt"], row => row["cell"], StringComparer.Ordinal);
            foreach (var (judge, job) in tasks)
            {
                var input = job.Arguments[0];
                var key = cells[cellOf[job.Attempt]].Input;
                context.Out.WriteLine($"would judge {job.Attempt}{(job.Normalize ? " normalized" : string.Empty)} with {judge.Name} against {input}, items: {string.Join(", ", itemsOf(key) ?? ["(the input cannot be read)"])}");
            }

            context.Out.WriteLine($"{run.Name}: {tasks.Count} verdicts would be written. Nothing was started or written.");
            return 0;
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
            if (judge.Missing(layout.Root) is { } missing)
            {
                throw new ExpException(missing);
            }

            if (judge.Batch)
            {
                // One judging per line: the arguments of one call, separated by tabs.
                var file = Path.Combine(run.Work, $"judge-batch-{judge.Name}.tsv");
                Text.Write(file, string.Concat(group.Select(task => JudgeSettings.BatchLine(task.Job.Arguments))));
                var process = judge.BatchOf(file, layout.Root);
                var code = context.Start(new ProcessRequest(process.FileName, process.Arguments, process.WorkingDirectory));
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
                    var process = judge.Single(task.Arguments, layout.Root);
                    var code = context.Start(new ProcessRequest(process.FileName, process.Arguments, process.WorkingDirectory));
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

        if (tasks.Count > 0)
        {
            // The record of this judging: its date, the tree of judge/ at HEAD, whether judge/ had changes not committed, and the verdicts written.
            manifest = run.ReadManifest();
            if (manifest["judgings"] is not JsonArray judgings)
            {
                manifest["judgings"] = judgings = [];
            }

            judgings.Add(new JsonObject
            {
                ["date"] = context.Date,
                ["judgeTree"] = tree,
                ["judgeUncommitted"] = uncommitted,
                ["verdicts"] = written,
            });
            run.WriteManifest(manifest);
        }

        var items = Items.Rewrite(run, Items.FromInputs(layout, inputsRoot));
        context.Out.WriteLine($"{run.Name}: {written} of {tasks.Count} verdicts written, items.tsv has {items.Rows.Count} rows.");
        return failures > 0 ? 1 : 0;
    }

    private static Regex Glob(string pattern) =>
        new("^" + Regex.Escape(pattern).Replace(@"\*", ".*").Replace(@"\?", ".") + "$", RegexOptions.CultureInvariant);

    private static List<JudgeSettings> ReadSettings(string file)
    {
        try
        {
            return JudgeSettings.Read(file);
        }
        catch (JudgeSettingsException exception)
        {
            throw new ExpException(exception.Message);
        }
    }
}

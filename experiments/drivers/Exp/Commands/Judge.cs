using System.Text.RegularExpressions;
using Experiments.Drivers.Shared;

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

        var inputsRoot = PromptsRender.InputsRoot(layout, run.ReadManifest(), arguments.Option("inputs"));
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
                if ((normalize ? mode == "no" : mode == "only") || File.Exists(run.Verdict(attempt, normalize)))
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

using System.Collections.Concurrent;
using System.Diagnostics;
using System.Reflection;
using System.Text;

namespace Experiments.Judge;

/// <summary>One judging: the arguments of one command line.</summary>
internal sealed record Job(string Input, string Attempt, string Target, string Out, bool Normalize, string? Work)
{
    public const string Usage = "usage: judge <input folder> <attempt folder> --target <Dapper|EFCore|NHibernate> --out <verdict file> [--normalize] [--work <folder>]\n"
        + "       judge --batch <file>   one judging per line, the same arguments separated by tabs";

    /// <summary>
    /// The schema of the judging, made from the name of the attempt folder and the kind of
    /// verdict. Two jobs of one key share a schema and a work folder (attempt folders of one name
    /// under different inputs, as the `check/` replies of the inputs are), so a batch never runs
    /// them at the same time.
    /// </summary>
    public string Key => Db.SchemaOf(Path.GetFileName(Path.TrimEndingDirectorySeparator(Path.GetFullPath(Attempt))), Normalize).ToUpperInvariant();

    /// <summary>The job of a command line; an <see cref="ArgumentException"/> says what is wrong with it.</summary>
    public static Job Parse(IReadOnlyList<string> args)
    {
        var positional = new List<string>();
        string? target = null, output = null, work = null;
        var normalize = false;
        for (var index = 0; index < args.Count; index++)
        {
            var arg = args[index];
            switch (arg)
            {
                case "--normalize":
                    normalize = true;
                    break;
                case "--target" or "--out" or "--work":
                    if (index + 1 >= args.Count)
                    {
                        throw new ArgumentException($"{arg} needs a value");
                    }

                    var value = args[++index];
                    if (arg == "--target")
                    {
                        target = value;
                    }
                    else if (arg == "--out")
                    {
                        output = value;
                    }
                    else
                    {
                        work = value;
                    }

                    break;
                case var option when option.StartsWith("--", StringComparison.Ordinal):
                    throw new ArgumentException($"unknown option {option}");
                default:
                    positional.Add(arg);
                    break;
            }
        }

        if (positional.Count != 2 || target is null || output is null)
        {
            throw new ArgumentException("a judging needs an input folder, an attempt folder, --target and --out; it got: " + string.Join(" ", args));
        }

        if (!Judging.Targets.Contains(target, StringComparer.Ordinal))
        {
            throw new ArgumentException($"the .NET judge has no target {target}; its targets are {string.Join(", ", Judging.Targets)}");
        }

        return new Job(positional[0], positional[1], target, output, normalize, work);
    }
}

/// <summary>
/// <c>judge --batch &lt;file&gt;</c>: many judgings with one start of the runtime and of the
/// compiler. The process that reads the file supervises a worker process, which judges the lines,
/// several at once, and reports each judging that begins and ends. A reply that ends the worker
/// (a stack overflow, a call of <c>Environment.Exit</c>) costs the judgings it was running: each
/// of them is judged again alone in a new worker, the one that ends that worker as well gets a
/// verdict at level 0, and the others go on. The single judging of the command line runs in a
/// worker too. A line that cannot be judged does not stop the batch.
/// </summary>
internal static class Batch
{
    /// <summary>The internal command line of the worker. It reads <c>&lt;id&gt; TAB &lt;arguments separated by tabs&gt;</c> lines from its standard input.</summary>
    public const string WorkerFlag = "--batch-worker";

    /// <summary>How many judgings a worker runs at once: <c>EXPERIMENTS_JUDGE_PARALLEL</c>, 1 to 16.</summary>
    public const int DefaultParallel = 2;

    public static int Parallel()
        => int.TryParse(Environment.GetEnvironmentVariable("EXPERIMENTS_JUDGE_PARALLEL"), out var value) && value is >= 1 and <= 16 ? value : DefaultParallel;

    // ---- the batch file ---------------------------------------------------------------------------

    /// <summary>
    /// The judgings of a batch file, each as the arguments of one command line. Empty lines and
    /// lines that open with # are left out. The file has one of two forms: a table with the header
    /// input, attempt, target, out, normalize, work (tab-separated, normalize being yes or empty,
    /// work possibly empty), or one command line per line, its arguments separated by tabs, or by
    /// spaces where the line holds no tab. The same reading as the Java judge's.
    /// </summary>
    public static List<string[]> Lines(string file)
    {
        var lines = new List<string[]>();
        string[]? header = null;
        var first = true;
        var text = File.ReadAllText(file, Encoding.UTF8);
        foreach (var raw in text.TrimStart('﻿').Split('\n'))
        {
            var line = raw.Replace("\r", string.Empty, StringComparison.Ordinal);
            if (line.Trim().Length == 0 || line.Trim().StartsWith('#'))
            {
                continue;
            }

            if (first)
            {
                first = false;
                var names = line.Split('\t').Select(name => name.Trim()).ToArray();
                if (names.Length >= 4 && names[0] == "input" && names.Contains("attempt"))
                {
                    header = names;
                    continue;
                }
            }

            if (header is not null)
            {
                lines.Add(Row(header, line.Split('\t')));
                continue;
            }

            var parts = line.Contains('\t')
                ? line.Trim().Split('\t', StringSplitOptions.RemoveEmptyEntries)
                : line.Trim().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            lines.Add([.. parts.Select(part => part.Trim())]);
        }

        return lines;
    }

    private static string[] Row(string[] header, string[] fields)
    {
        var values = new Dictionary<string, string>(StringComparer.Ordinal);
        for (var index = 0; index < header.Length; index++)
        {
            values[header[index]] = index < fields.Length ? fields[index].Trim() : string.Empty;
        }

        string Get(string name) => values.GetValueOrDefault(name) ?? string.Empty;
        var args = new List<string> { Get("input"), Get("attempt") };
        if (Get("target").Length > 0)
        {
            args.AddRange(["--target", Get("target")]);
        }

        if (Get("out").Length > 0)
        {
            args.AddRange(["--out", Get("out")]);
        }

        if (Get("normalize").Equals("yes", StringComparison.OrdinalIgnoreCase))
        {
            args.Add("--normalize");
        }

        if (Get("work").Length > 0)
        {
            args.AddRange(["--work", Get("work")]);
        }

        return [.. args];
    }

    // ---- the supervisor ---------------------------------------------------------------------------

    public static int Supervise(string file)
    {
        List<string[]> lines;
        try
        {
            lines = Lines(file);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException)
        {
            Console.Error.WriteLine($"the batch file {file} cannot be read: {exception.Message}");
            return 2;
        }

        var wrong = false;
        var jobs = new List<(int Id, string[] Args, Job Job)>();
        foreach (var line in lines)
        {
            try
            {
                jobs.Add((jobs.Count + 1, line, Job.Parse(line)));
            }
            catch (ArgumentException exception)
            {
                Console.Error.WriteLine(exception.Message);
                Console.Error.WriteLine(Job.Usage);
                wrong = true;
            }
        }

        // Even a batch of one judging runs in a worker, so that a reply that ends the process still
        // gets its verdict.
        var failed = jobs.Count > 0 ? SuperviseWorkers(jobs) : 0;

        Console.Out.Flush();
        Console.Error.Flush();

        // An item past its time limit may still hold a thread; the process ends here regardless.
        var code = wrong ? 2 : failed > 0 ? 1 : 0;
        Environment.Exit(code);
        return code;
    }

    /// <summary>One judging of the command line, in a worker: 0 when its verdict was written, 1 when not.</summary>
    public static int SuperviseOne(Job job)
    {
        var failed = SuperviseWorkers([(1, Arguments(job), job)]);
        Console.Out.Flush();
        Console.Error.Flush();
        var code = failed > 0 ? 1 : 0;
        Environment.Exit(code);
        return code;
    }

    /// <summary>The command line of a job, as a worker reads it.</summary>
    private static string[] Arguments(Job job)
    {
        var args = new List<string> { job.Input, job.Attempt, "--target", job.Target, "--out", job.Out };
        if (job.Normalize)
        {
            args.Add("--normalize");
        }

        if (job.Work is not null)
        {
            args.AddRange(["--work", job.Work]);
        }

        return [.. args];
    }

    /// <summary>Runs the jobs in workers and returns how many got no verdict.</summary>
    private static int SuperviseWorkers(List<(int Id, string[] Args, Job Job)> jobs)
    {
        var failed = 0;
        var byId = jobs.ToDictionary(job => job.Id);
        var waiting = new Queue<int>(jobs.Select(job => job.Id));
        var suspects = new Queue<int>();
        while (waiting.Count > 0 || suspects.Count > 0)
        {
            // A job that was running when a worker ended is judged alone, so that only the job
            // that ends a worker alone is blamed for it: it gets a verdict at level 0.
            var suspect = suspects.Count > 0;
            var batch = suspect ? [suspects.Dequeue()] : waiting.ToList();
            if (!suspect)
            {
                waiting.Clear();
            }

            // A worker of one judging judges it alone already, a suspect or the last line.
            var alone = batch.Count == 1;

            var (begun, ended, exitCode) = RunWorker([.. batch.Select(id => byId[id])], alone ? 1 : Parallel());
            failed += ended.Count(pair => pair.Value != 0);
            var running = batch.Where(id => begun.Contains(id) && !ended.ContainsKey(id)).ToList();
            var notBegun = batch.Where(id => !begun.Contains(id)).ToList();

            if (alone)
            {
                foreach (var id in running)
                {
                    var job = byId[id].Job;
                    var reason = $"the judge ended on this reply: its process ended (exit code {exitCode}) while judging it alone";
                    Console.Error.WriteLine($"{job.Attempt}: {reason}; it gets a verdict at level 0");
                    failed += Judging.Crashed(job, reason, null, Console.Out, Console.Error, $"no verdict for {job.Attempt}: ");
                }

                // A worker that ended before it began its one judging says nothing of the reply.
                foreach (var id in notBegun)
                {
                    Console.Error.WriteLine($"no verdict for {byId[id].Job.Attempt}: the worker of the judge ended (exit code {exitCode}) before it began the judging");
                    failed++;
                }

                continue;
            }

            if (begun.Count == 0)
            {
                // A worker that began nothing ends for a reason of its own; trying again would not end.
                foreach (var id in notBegun)
                {
                    Console.Error.WriteLine($"no verdict for {byId[id].Job.Attempt}: the worker of the judge ended (exit code {exitCode}) before it began any judging");
                    failed++;
                }

                continue;
            }

            if (running.Count > 0 || notBegun.Count > 0)
            {
                Console.Error.WriteLine($"the worker of the judge ended (exit code {exitCode}) while judging {string.Join(", ", running.Select(id => byId[id].Job.Attempt))}; each is judged again alone");
            }

            foreach (var id in running)
            {
                suspects.Enqueue(id);
            }

            foreach (var id in notBegun)
            {
                waiting.Enqueue(id);
            }
        }

        return failed;
    }

    /// <summary>One worker over the given jobs: which began, which ended with which code, and the exit code of the worker.</summary>
    private static (HashSet<int> Begun, Dictionary<int, int> Ended, int ExitCode) RunWorker(List<(int Id, string[] Args, Job Job)> jobs, int parallel)
    {
        var self = typeof(Batch).Assembly.Location;
        var host = Environment.ProcessPath ?? "dotnet";
        var info = new ProcessStartInfo(host)
        {
            UseShellExecute = false,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardInputEncoding = new UTF8Encoding(false),
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
            CreateNoWindow = true,
        };
        if (string.Equals(Path.GetFileNameWithoutExtension(host), "dotnet", StringComparison.OrdinalIgnoreCase))
        {
            info.ArgumentList.Add(self);
        }

        info.ArgumentList.Add(WorkerFlag);
        info.Environment["EXPERIMENTS_JUDGE_PARALLEL"] = parallel.ToString(System.Globalization.CultureInfo.InvariantCulture);

        var begun = new HashSet<int>();
        var ended = new Dictionary<int, int>();
        using var process = Process.Start(info) ?? throw new InvalidOperationException("the worker of the judge did not start");
        var errors = Task.Run(() =>
        {
            for (var line = process.StandardError.ReadLine(); line is not null; line = process.StandardError.ReadLine())
            {
                Console.Error.WriteLine(line);
            }
        });

        var feeding = Task.Run(() =>
        {
            try
            {
                foreach (var (id, args, _) in jobs)
                {
                    process.StandardInput.Write(id.ToString(System.Globalization.CultureInfo.InvariantCulture) + "\t" + string.Join('\t', args) + "\n");
                }

                process.StandardInput.Close();
            }
            catch (IOException)
            {
                // The worker ended before it read every line; what it began is read below.
            }
        });

        for (var line = process.StandardOutput.ReadLine(); line is not null; line = process.StandardOutput.ReadLine())
        {
            var parts = line.Split('\t', 3);
            if (parts.Length >= 2 && int.TryParse(parts[1], out var id))
            {
                switch (parts[0])
                {
                    case "begin":
                        begun.Add(id);
                        continue;
                    case "out" when parts.Length == 3:
                        Console.Out.WriteLine(parts[2]);
                        continue;
                    case "end" when parts.Length == 3 && int.TryParse(parts[2], out var code):
                        ended[id] = code;
                        continue;
                }
            }

            // Something a reply wrote to the standard output of the worker.
            Console.Error.WriteLine(line);
        }

        process.WaitForExit();
        errors.Wait();
        feeding.Wait();
        Console.Out.Flush();
        return (begun, ended, process.ExitCode);
    }

    // ---- the worker -------------------------------------------------------------------------------

    /// <summary>
    /// The worker: reads jobs from the standard input and judges up to <see cref="Parallel"/> of
    /// them at once, never two of one key and never two of the target Dapper, whose settings are
    /// static. Each job is reported by <c>begin</c>, its output lines as <c>out</c> and <c>end</c>
    /// with 0 (a verdict) or 1 (none) on the standard output. What a reply writes to the console
    /// goes to the standard error.
    /// </summary>
    public static int Work()
    {
        var protocol = new StreamWriter(Console.OpenStandardOutput(), new UTF8Encoding(false)) { AutoFlush = false, NewLine = "\n" };
        Console.SetOut(Console.Error);
        DapperState.Snapshot();

        var gate = new object();
        var pending = new List<(int Id, Job Job)>();
        var keys = new HashSet<string>(StringComparer.Ordinal);
        var dapper = false;
        var reading = true;

        void Report(IEnumerable<string> lines)
        {
            lock (protocol)
            {
                foreach (var line in lines)
                {
                    protocol.WriteLine(line);
                }

                protocol.Flush();
            }
        }

        var reader = new Thread(() =>
        {
            var input = new StreamReader(Console.OpenStandardInput(), Encoding.UTF8);
            for (var line = input.ReadLine(); line is not null; line = input.ReadLine())
            {
                var parts = line.Split('\t');
                if (parts.Length < 2 || !int.TryParse(parts[0], out var id))
                {
                    continue;
                }

                Job job;
                try
                {
                    job = Job.Parse(parts[1..]);
                }
                catch (ArgumentException exception)
                {
                    Report([$"begin\t{id}", $"end\t{id}\t1"]);
                    Console.Error.WriteLine(exception.Message);
                    continue;
                }

                lock (gate)
                {
                    pending.Add((id, job));
                    Monitor.PulseAll(gate);
                }
            }

            lock (gate)
            {
                reading = false;
                Monitor.PulseAll(gate);
            }
        }) { IsBackground = true, Name = "batch reader" };
        reader.Start();

        var workers = Enumerable.Range(0, Parallel()).Select(index => new Thread(() =>
        {
            while (true)
            {
                (int Id, Job Job) next;
                lock (gate)
                {
                    while (true)
                    {
                        var found = pending.FindIndex(candidate => !keys.Contains(candidate.Job.Key) && !(dapper && candidate.Job.Target == "Dapper"));
                        if (found >= 0)
                        {
                            next = pending[found];
                            pending.RemoveAt(found);
                            keys.Add(next.Job.Key);
                            dapper |= next.Job.Target == "Dapper";
                            break;
                        }

                        if (!reading && pending.Count == 0)
                        {
                            return;
                        }

                        Monitor.Wait(gate);
                    }
                }

                Report([$"begin\t{next.Id}"]);
                var output = new StringWriter { NewLine = "\n" };
                var error = new StringWriter { NewLine = "\n" };
                var code = Judging.Judge(next.Job, output, error, $"no verdict for {next.Job.Attempt}: ");
                lock (Console.Error)
                {
                    Console.Error.Write(error.ToString());
                    Console.Error.Flush();
                }

                Report([.. output.ToString().Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(line => $"out\t{next.Id}\t{line}"), $"end\t{next.Id}\t{code}"]);

                lock (gate)
                {
                    keys.Remove(next.Job.Key);
                    if (next.Job.Target == "Dapper")
                    {
                        dapper = false;
                    }

                    Monitor.PulseAll(gate);
                }
            }
        }) { IsBackground = true, Name = $"judging {index + 1}" }).ToList();

        foreach (var worker in workers)
        {
            worker.Start();
        }

        foreach (var worker in workers)
        {
            worker.Join();
        }

        Console.Error.Flush();

        // An item past its time limit may still hold a thread; the process ends here regardless.
        Environment.Exit(0);
        return 0;
    }
}

/// <summary>
/// The static settings of Dapper - its type maps, type handlers, the provider of type maps and
/// <c>SqlMapper.Settings</c> - that a reply can change for the whole process. Before every
/// judging of a Dapper reply they are set back to their values at the start of the process, and
/// the query cache is emptied, so that one reply of a batch does not change what the next one
/// gets.
/// </summary>
internal static class DapperState
{
    private static readonly object Gate = new();
    private static List<(FieldInfo Field, object? Value)>? snapshot;

    private static IEnumerable<FieldInfo> Fields()
        => new[] { typeof(Dapper.SqlMapper), typeof(Dapper.SqlMapper.Settings), typeof(Dapper.DefaultTypeMap) }
            .SelectMany(type => type.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
            .Where(field => !field.IsInitOnly && !field.IsLiteral);

    public static void Snapshot()
    {
        lock (Gate)
        {
            snapshot ??= [.. Fields().Select(field => (field, field.GetValue(null)))];
        }
    }

    public static void Restore()
    {
        Snapshot();
        lock (Gate)
        {
            foreach (var (field, value) in snapshot!)
            {
                if (!Equals(field.GetValue(null), value))
                {
                    field.SetValue(null, value);
                }
            }
        }

        Dapper.SqlMapper.PurgeQueryCache();
    }
}

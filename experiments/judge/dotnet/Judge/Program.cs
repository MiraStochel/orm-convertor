// The judge of the .NET targets Dapper, EFCore and NHibernate.
//
//   judge <input folder> <attempt folder> --target <Framework> --out <verdict file> [--normalize] [--work <folder>]
//   judge --batch <file>
//
// Reads reply.md of the attempt folder and the input, compiles the C# files of the reply, runs
// every item of the input through the target framework against the schema of the attempt in the
// database Experiments, compares the rows with the rows of the reference SQL and writes the
// verdict. A batch file holds one judging per line (Batch.cs). Exit code 0 when every verdict
// was written (a reply the judge ends on gets one at level 0), 1 when an input, the database or
// the judge's own infrastructure failed, 2 when the command line is wrong. See ../README.md.
using System.Diagnostics;
using System.Reflection;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Experiments.Judge;
using Microsoft.Data.SqlClient;

Console.OutputEncoding = new System.Text.UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

if (args is [Batch.WorkerFlag])
{
    return Batch.Work();
}

if (args is ["--check-values", var parityFile])
{
    return ValuesParity.Check(parityFile);
}

if (args.Length > 0 && args[0] == "--batch")
{
    if (args.Length != 2)
    {
        Console.Error.WriteLine(Job.Usage);
        return 2;
    }

    return Batch.Supervise(args[1]);
}

Job job;
try
{
    job = Job.Parse(args);
}
catch (ArgumentException exception)
{
    Console.Error.WriteLine(exception.Message);
    Console.Error.WriteLine(Job.Usage);
    return 2;
}

// One judging runs in a worker too, so that a reply that ends the process still gets its verdict.
return Batch.SuperviseOne(job);

/// <summary>The judging of one attempt for one target, as received or normalized.</summary>
internal sealed class Judging
{
    /// <summary>
    /// Judges one job: writes its verdict file, its lines to <paramref name="output"/> and what
    /// went wrong to <paramref name="error"/>. 0 when the verdict was written, 1 when none was.
    /// </summary>
    public static int Judge(Job job, TextWriter output, TextWriter error, string noVerdict)
    {
        Judging? judging = null;
        try
        {
            judging = new Judging(Input.Load(job.Input), Path.TrimEndingDirectorySeparator(Path.GetFullPath(job.Attempt)), job.Target, job.Normalize, Path.GetFullPath(job.Out), job.Work, error);
            if (job.Target == "Dapper")
            {
                DapperState.Restore();
            }

            try
            {
                judging.Run();
                judging.Finish(output);
            }
            finally
            {
                judging.Cleanup();
            }

            return 0;
        }
        catch (JudgeException exception)
        {
            // The judge's own infrastructure or a defective input: no verdict.
            error.WriteLine(noVerdict + exception.Message);
            return 1;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            error.WriteLine(noVerdict + "the judge cannot read or write a file: " + Describe(exception));
            return 1;
        }
        catch (Exception exception)
        {
            // An exception outside an item that the judge does not expect, such as the
            // ReflectionTypeLoadException of a reply whose types do not load: the reply gets a
            // verdict at level 0, unless the database stopped answering.
            if (Db.Unreachable() is { } down)
            {
                error.WriteLine(noVerdict + "the judge failed (" + Describe(exception) + ") and the database does not answer: " + down);
                return 1;
            }

            error.WriteLine($"{job.Attempt}: the judge ended on this reply, which gets a verdict at level 0: {Describe(exception)}");
            return Crashed(job, "the judge ended on this reply: " + Describe(exception), judging?.server, output, error, noVerdict);
        }
    }

    /// <summary>
    /// The verdict of a reply the judge ended on - an exception outside every item, or a process
    /// that ended while judging it alone: level 0, verdict unreadable, every item failed with the
    /// reason. 0 when it was written, 1 when not even it can be (a defective input).
    /// </summary>
    public static int Crashed(Job job, string reason, string? server, TextWriter output, TextWriter error, string noVerdict)
    {
        try
        {
            var judging = new Judging(Input.Load(job.Input), Path.TrimEndingDirectorySeparator(Path.GetFullPath(job.Attempt)), job.Target, job.Normalize, Path.GetFullPath(job.Out), job.Work, error)
            {
                server = server,
            };
            try
            {
                var replyPath = Path.Combine(judging.attemptFolder, "reply.md");
                judging.files = [.. judging.Artifact(Reply.Parse(File.ReadAllText(replyPath))).Select(file => (JsonNode)new JsonObject { ["name"] = file.Name, ["role"] = file.Role })];
            }
            catch (Exception)
            {
                // The files are listed where the reply can be read; the verdict does not depend on it.
            }

            judging.errors.Add(reason);
            judging.notes.Add("the judge ended on this reply; the verdict is set to level 0 and every item to failed");
            judging.AllItems("failed", reason);
            judging.Finish(output);
            return 0;
        }
        catch (Exception exception)
        {
            error.WriteLine(noVerdict + (exception is JudgeException ? exception.Message : "the verdict of a reply the judge ended on cannot be written: " + Describe(exception)));
            return 1;
        }
    }

    public static readonly string[] Targets = ["Dapper", "EFCore", "NHibernate"];

    private static readonly int LimitSeconds =
        int.TryParse(Environment.GetEnvironmentVariable("EXPERIMENTS_QUERY_TIMEOUT"), out var seconds) && seconds > 0 ? seconds : 120;

    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(LimitSeconds);

    private readonly Input input;
    private readonly string attemptFolder;
    private readonly string attempt;
    private readonly string target;
    private readonly bool normalize;
    private readonly string output;
    private readonly string workFolder;
    private readonly bool workIsTemporary;
    private readonly string schema;

    private readonly JsonArray errors = [];
    private readonly JsonArray notes = [];
    private readonly JsonArray repairs = [];
    private readonly JsonArray items = [];
    private JsonArray files = [];
    private int reached;
    private string verdict = "unreadable";
    private bool schemaCreated;
    private readonly TextWriter error;

    /// <summary>The product version of the SQL Server the judging ran its items on, null where it touched no database.</summary>
    private string? server;

    /// <summary>The names of the assemblies this process has loaded, so that a batch that judges one attempt twice loads two names.</summary>
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, int> AssemblyNames = new(StringComparer.Ordinal);

    public Judging(Input input, string attemptFolder, string target, bool normalize, string output, string? work, TextWriter error)
    {
        this.input = input;
        this.attemptFolder = attemptFolder;
        this.target = target;
        this.normalize = normalize;
        this.output = output;
        this.error = error;
        attempt = Path.GetFileName(attemptFolder);
        schema = Db.SchemaOf(attempt, normalize);

        // The extracted files have a folder of their own per attempt and kind of verdict, so one
        // work folder serves a whole run and two judges never write into the same place.
        var leaf = Reply.SafeName(attempt) + (normalize ? ".normalized" : string.Empty);
        workIsTemporary = work is null;
        workFolder = Path.Combine(work is null ? Path.Combine(Path.GetTempPath(), "experiments-judge") : Path.GetFullPath(work), leaf);
    }

    private string Substitute(string text) => text.Replace("{{schema}}", schema, StringComparison.Ordinal);

    public void Run()
    {
        var replyPath = Path.Combine(attemptFolder, "reply.md");
        if (!File.Exists(replyPath))
        {
            throw new JudgeException($"{attemptFolder} holds no reply.md");
        }

        // ---- the files of the reply ----------------------------------------------------------
        var reply = Reply.Parse(File.ReadAllText(replyPath));
        var artifact = Artifact(reply);
        files = [.. artifact.Select(file => (JsonNode)new JsonObject { ["name"] = file.Name, ["role"] = file.Role })];

        if (normalize)
        {
            artifact = Envelope(artifact);
        }

        foreach (var file in artifact)
        {
            if (ArtifactFile.KindOf(file.Name, file.Role, target).Note is { } note)
            {
                notes.Add(note);
            }
        }

        Write(artifact);

        if (artifact.Count == 0)
        {
            foreach (var problem in reply.Problems)
            {
                errors.Add(problem);
            }

            if (errors.Count == 0)
            {
                errors.Add("the reply holds no file");
            }

            AllItems("failed", "the reply holds no file");
            return;
        }

        foreach (var problem in reply.Problems)
        {
            notes.Add(problem);
        }

        // ---- level 1: every file parses in its language -------------------------------------
        var unread = new HashSet<string>(StringComparer.Ordinal);
        foreach (var file in artifact)
        {
            var problems = file.Kind switch
            {
                FileKind.Source => Compiler.SyntaxErrors(file.Name, file.Content),
                FileKind.Mapping => XmlErrors(file),
                _ => [],
            };
            foreach (var problem in problems)
            {
                errors.Add(problem);
                unread.Add(file.Name);
            }
        }

        var read = unread.Count == 0;
        if (read)
        {
            reached = 1;
            verdict = "not compiled";
        }

        // ---- level 2: the C# files compile against the pinned target ------------------------
        var sources = artifact.Where(file => file.Kind == FileKind.Source).ToList();

        // The name of the compiled assembly. NHibernate finds the classes of a mapping by it, so a
        // second judging of the same attempt in one process gets a name of its own.
        var assemblyName = "Attempt_" + schema;
        var use = AssemblyNames.AddOrUpdate(assemblyName, 1, (_, count) => count + 1);
        if (use > 1)
        {
            assemblyName += "_" + use;
        }
        var compiled = Compiler.Compile(assemblyName, sources, target);

        if (!compiled.Success && normalize)
        {
            // The last repair of the list: a file with an error gets the using directives of the
            // target's standard list it lacks. The repair stays only where it leaves the file
            // without an error.
            var tried = new List<(int Index, ArtifactFile Before, string Sentence)>();
            for (var index = 0; index < artifact.Count; index++)
            {
                var file = artifact[index];
                if (file.Kind == FileKind.Source && compiled.FilesWithErrors.Contains(file.Name)
                    && Normalizer.AddUsings(file.Name, file.Content, target) is { } repair)
                {
                    tried.Add((index, file, repair.Sentence));
                    artifact[index] = file with { Content = repair.Content };
                }
            }

            if (tried.Count > 0)
            {
                var repaired = Compiler.Compile(assemblyName, [.. artifact.Where(file => file.Kind == FileKind.Source)], target);
                var reverted = false;
                foreach (var (index, before, sentence) in tried)
                {
                    if (repaired.FilesWithErrors.Contains(before.Name))
                    {
                        artifact[index] = before;
                        reverted = true;
                    }
                    else
                    {
                        repairs.Add(sentence);
                    }
                }

                Write(artifact);
                sources = [.. artifact.Where(file => file.Kind == FileKind.Source)];
                compiled = reverted ? Compiler.Compile(assemblyName, sources, target) : repaired;
            }
        }

        var whole = compiled.Success && read;
        var leftOut = new List<ArtifactFile>();
        if (whole)
        {
            reached = 2;
            verdict = "not accepted";
        }
        else
        {
            foreach (var error in compiled.Errors.Where(error => !errors.Any(known => known?.ToString() == error)))
            {
                errors.Add(error);
            }

            // A query file that does not compile is left out, and the items of the other query
            // files are judged. An entity file that does not compile fails every item.
            (compiled, leftOut) = Salvage(assemblyName, sources);
            if (!compiled.Success || unread.Any(name => artifact.Any(file => file.Name == name && file.Kind == FileKind.Mapping)))
            {
                AllItems("failed", read ? "the reply does not compile" : "a file of the reply is not read: " + string.Join(", ", unread));
                return;
            }

            notes.Add($"{string.Join(", ", leftOut.Select(file => file.Name))} {(leftOut.Count == 1 ? "does" : "do")} not compile and {(leftOut.Count == 1 ? "is" : "are")} left out; the items that do not depend on {(leftOut.Count == 1 ? "it" : "them")} are judged");
        }

        var assembly = Assembly.Load(compiled.Image!);

        // ---- the database --------------------------------------------------------------------
        var fixture = input.Items.Count > 0 ? File.ReadAllText(input.FixturePath) : null;
        if (fixture is not null)
        {
            Db.ResetSchema(schema, fixture);
            schemaCreated = true;
            server = Db.ServerVersion();
        }

        // ---- level 3: the target framework accepts the mapping ------------------------------
        Host host;
        var hostNotes = new List<string>();
        try
        {
            host = target switch
            {
                "Dapper" => new DapperHost(Db.ConnectionString),
                "EFCore" => EfHostOf(assembly, compiled, hostNotes),
                _ => new NhHost(assembly, [.. artifact.Where(file => file.Kind == FileKind.Mapping).Select(file => (file.Name, file.Content))], Db.ConnectionString, LimitSeconds, hostNotes),
            };
        }
        catch (Exception exception)
        {
            foreach (var note in hostNotes)
            {
                notes.Add(note);
            }

            // The verdict states the reason itself: an input without items has no item to carry it.
            var refusal = (target == "EFCore" ? "building the EF Core model: " : "building the session factory: ") + Describe(exception);
            errors.Add(refusal);
            AllItems("failed", refusal);
            return;
        }

        foreach (var note in hostNotes)
        {
            notes.Add(note);
        }

        if (whole)
        {
            reached = 3;
            verdict = "ran";
        }

        // ---- level 4: every item returns the reference rows ---------------------------------
        // The reference rows of every item are read first, over the fixture as it was loaded.
        var expected = input.Items.Select(item => Reference(item)).ToList();

        var methods = assembly.GetTypes()
            .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
            .Where(host.TakesHandle)
            .ToList();
        var declaredInLeftOut = leftOut.ToDictionary(file => file.Name, file => Compiler.DeclaredNames(file.Name, file.Content));

        // The fingerprint of the tables of the schema: an item that changes them (DML in a reply,
        // a SaveChanges, a flush) is noted, and the fixture is loaded again before the next item.
        var baseline = schemaCreated ? Db.Fingerprint(schema) : new Dictionary<string, string>();
        using (host)
        {
            for (var index = 0; index < input.Items.Count; index++)
            {
                var result = Judge(input.Items[index], expected[index], host, methods, compiled, declaredInLeftOut);
                items.Add(result);
                var after = Db.Fingerprint(schema);
                if (Db.Changes(baseline, after) is not { } changed)
                {
                    continue;
                }

                var itemNotes = (JsonArray)result["notes"]!;
                if (index + 1 == input.Items.Count)
                {
                    itemNotes.Add($"the fixture changed during this item ({changed})");
                    continue;
                }

                try
                {
                    Db.ResetSchema(schema, fixture!, lockTimeoutSeconds: 10);
                    itemNotes.Add($"the fixture changed during this item ({changed}); it was loaded again before the next item");
                }
                catch (JudgeException exception)
                {
                    itemNotes.Add($"the fixture changed during this item ({changed}) and could not be loaded again, so the later items read it as this item left it: {exception.Message}");
                }
            }
        }
    }

    /// <summary>Writes the verdict, prints its summary and removes what the judging left behind.</summary>
    public void Finish(TextWriter console)
    {
        var document = new JsonObject
        {
            ["attempt"] = attempt,
            ["cell"] = Regex.Match(attempt, "^(c[0-9a-f]{10})-") is { Success: true } match ? match.Groups[1].Value : string.Empty,
            ["input"] = input.Id,
            ["target"] = target,
            ["normalized"] = normalize,
            ["server"] = server,
            ["files"] = files,
            ["reached"] = reached,
            ["verdict"] = verdict,
            ["errors"] = errors,
            ["notes"] = notes,
            ["repairs"] = repairs,
            ["items"] = items,
        };

        var text = document.ToJsonString(new JsonSerializerOptions { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping });

        // An array of scalars short enough for one line - a row - is written on one line. A JSON
        // string holds no raw line break, so only whitespace between tokens is joined.
        text = Regex.Replace(text, @"\[[^\[\]{}]*\]", match =>
        {
            var line = Regex.Replace(match.Value, @"\s*\n\s*", " ").Replace("[ ", "[", StringComparison.Ordinal).Replace(" ]", "]", StringComparison.Ordinal);
            return line.Length <= 160 ? line : match.Value;
        });

        Directory.CreateDirectory(Path.GetDirectoryName(output)!);
        File.WriteAllText(output, text.ReplaceLineEndings("\n") + "\n");

        // One line for the verdict - attempt, target, kind, level reached, verdict, number of
        // repairs - and one per item, tab-separated.
        console.WriteLine($"verdict\t{attempt}\t{target}\t{(normalize ? "normalized" : "as received")}\t{reached}\t{verdict}\t{repairs.Count}");
        foreach (var item in items.OfType<JsonObject>())
        {
            var counts = item["expected"] is not null || item["actual"] is not null ? $"expected {item["expected"]?.ToString() ?? "-"}, actual {item["actual"]?.ToString() ?? "-"}" : string.Empty;
            var missing = item["missingRows"] is JsonArray m && m.Count > 0 ? $", {m.Count} missing" : string.Empty;
            var extra = item["extraRows"] is JsonArray x && x.Count > 0 ? $", {x.Count} extra" : string.Empty;
            var error = item["error"] is { } e ? (counts.Length > 0 ? " - " : string.Empty) + Shorten(e.ToString()) : string.Empty;
            console.WriteLine($"item\t{item["name"]}\t{item["status"]}\t{counts}{missing}{extra}{error}");
        }
    }

    /// <summary>Removes what the judging left behind: its schema and a temporary work folder. Runs whether a verdict was written or not.</summary>
    public void Cleanup()
    {
        if (schemaCreated && Environment.GetEnvironmentVariable("EXPERIMENTS_KEEP_SCHEMA") != "1")
        {
            try
            {
                Db.DropSchema(schema);
            }
            catch (SqlException exception)
            {
                error.WriteLine($"the schema {schema} was not dropped: {exception.Message}");
            }
        }

        if (workIsTemporary && Directory.Exists(workFolder))
        {
            try
            {
                Directory.Delete(workFolder, recursive: true);
            }
            catch (IOException)
            {
            }
        }
    }

    // ---- the files -------------------------------------------------------------------------------

    /// <summary>The files of the reply under names that stay in the work folder and do not repeat, the schema substituted.</summary>
    private List<ArtifactFile> Artifact(Reply reply)
    {
        var artifact = new List<ArtifactFile>();
        var taken = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var file in reply.Files)
        {
            var name = Unique(Reply.SafeName(file.Name), taken);
            artifact.Add(new ArtifactFile(name, file.Role, Substitute(file.Content), ArtifactFile.KindOf(name, file.Role, target).Kind));
        }

        return artifact;
    }

    private static string Unique(string name, HashSet<string> taken)
    {
        if (taken.Add(name))
        {
            return name;
        }

        var extension = name.EndsWith(".hbm.xml", StringComparison.OrdinalIgnoreCase) ? name[^8..] : Path.GetExtension(name);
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

    /// <summary>The repairs of the envelope that need no compilation: the extension of a role, the wrapper class of a bare method.</summary>
    private List<ArtifactFile> Envelope(List<ArtifactFile> artifact)
    {
        var taken = new HashSet<string>(artifact.Select(file => file.Name), StringComparer.OrdinalIgnoreCase);
        var renamed = new List<ArtifactFile>();
        foreach (var file in artifact)
        {
            if (Normalizer.Rename(file.Name, file.Role, target) is { } stated)
            {
                var name = Unique(stated, taken);
                repairs.Add($"{file.Name}: renamed to {name}, the extension of the role {file.Role}.");
                renamed.Add(file with { Name = name, Kind = ArtifactFile.KindOf(name, file.Role, target).Kind });
            }
            else
            {
                renamed.Add(file);
            }
        }

        var entityNamespace = Normalizer.EntityNamespace(renamed);
        var wrapped = new List<ArtifactFile>();
        var wrapperNames = new HashSet<string>(StringComparer.Ordinal);
        foreach (var file in renamed)
        {
            if (file.Kind == FileKind.Source && Normalizer.Wrap(file.Name, file.Content, entityNamespace, wrapperNames) is { } repair)
            {
                repairs.Add(repair.Sentence);
                wrapped.Add(file with { Content = repair.Content });
            }
            else
            {
                wrapped.Add(file);
            }
        }

        return wrapped;
    }

    private void Write(List<ArtifactFile> artifact)
    {
        if (Directory.Exists(workFolder))
        {
            Directory.Delete(workFolder, recursive: true);
        }

        Directory.CreateDirectory(workFolder);
        foreach (var file in artifact)
        {
            var path = Path.Combine(workFolder, file.Name.Replace('/', Path.DirectorySeparatorChar));
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, file.Content);
        }
    }

    private static List<string> XmlErrors(ArtifactFile file)
    {
        try
        {
            _ = XDocument.Parse(file.Content);
            return [];
        }
        catch (System.Xml.XmlException exception)
        {
            return [$"{file.Name}: {exception.Message}"];
        }
    }

    // ---- compilation of a part -------------------------------------------------------------------

    /// <summary>
    /// What still compiles of a reply that does not compile as a whole: the files that are no
    /// query files, and with them every query file that compiles beside them alone.
    /// </summary>
    private (Compiled Compiled, List<ArtifactFile> LeftOut) Salvage(string assemblyName, List<ArtifactFile> sources)
    {
        var common = sources.Where(file => !file.IsQuery).ToList();
        var queries = sources.Where(file => file.IsQuery).ToList();
        var failed = Compiler.Compile(assemblyName, common, target);
        if (!failed.Success || queries.Count == 0)
        {
            return (Failed(failed), []);
        }

        var kept = queries.Where(query => Compiler.Compile(assemblyName, [.. common, query], target).Success).ToList();
        if (kept.Count == 0 || kept.Count == queries.Count)
        {
            // No query file compiles, or each compiles alone and they do not compile together.
            return (Failed(failed), []);
        }

        var compiled = Compiler.Compile(assemblyName, [.. common, .. kept], target);
        return (compiled, [.. queries.Except(kept)]);
    }

    private static Compiled Failed(Compiled compiled)
        => new() { Success = false, Errors = compiled.Errors, FilesWithErrors = compiled.FilesWithErrors, RolesOfType = compiled.RolesOfType };

    // ---- one item --------------------------------------------------------------------------------

    private JsonObject Judge(Item item, List<object?[]> expected, Host host, List<MethodInfo> methods, Compiled compiled, Dictionary<string, HashSet<string>> declaredInLeftOut)
    {
        var result = NewItem(item.Name);
        var itemNotes = (JsonArray)result["notes"]!;
        var clock = Stopwatch.StartNew();
        result["expected"] = expected.Count;

        // The method of the reply, by name.
        var named = methods.Where(method => method.Name == item.Query).ToList();
        if (named.Count == 0)
        {
            named = [.. methods.Where(method => method.Name.Equals(item.Query, StringComparison.OrdinalIgnoreCase))];
            if (named.Count > 0)
            {
                itemNotes.Add($"the method is spelled {named[0].Name}");
            }
        }

        if (named.Count == 0)
        {
            // The class is named after the item and the method otherwise.
            named = [.. methods.Where(method => string.Equals(method.DeclaringType?.Name, item.Query, StringComparison.OrdinalIgnoreCase)
                || string.Equals(method.DeclaringType?.Name, item.Query + "Query", StringComparison.OrdinalIgnoreCase)
                || string.Equals(method.Name, item.Query + "Query", StringComparison.OrdinalIgnoreCase))];
            if (named.Count > 1)
            {
                named = [named[0]];
            }

            if (named.Count > 0)
            {
                itemNotes.Add($"the method is {named[0].DeclaringType?.Name}.{named[0].Name}");
            }
        }

        if (named.Count == 0 && input.Items.Select(other => other.Query).Distinct().Count() == 1 && methods.Count > 0 && methods.Select(method => method.Name).Distinct().Count() == 1)
        {
            // The input has one item and the reply one query: a producer that was given no name
            // for the query (the source states none) cannot have written the item's.
            named = [.. methods];
            itemNotes.Add($"the method is {named[0].DeclaringType?.Name}.{named[0].Name}, the only query of the reply for the only item of the input");
        }

        if (named.Count == 0)
        {
            var declaring = declaredInLeftOut.Where(pair => pair.Value.Contains(item.Query) || pair.Value.Contains(item.Query + "Query")).Select(pair => pair.Key).ToList();
            if (declaring.Count > 0)
            {
                result["status"] = "failed";
                result["error"] = $"{string.Join(", ", declaring)} does not compile";
                return result;
            }

            result["status"] = "missing";
            itemNotes.Add(methods.Count == 0
                ? $"the reply declares no public static method that takes the {target} handle first"
                : "the query methods of the reply: " + string.Join(", ", methods.Select(method => $"{method.DeclaringType?.Name}.{method.Name}")));
            return result;
        }

        var method = named.Count == 1 ? named[0] : Preferred(named, compiled, itemNotes);

        // The arguments, by name; parameters left over are bound by position to arguments left over.
        object?[] arguments;
        try
        {
            arguments = Bind(method, item, itemNotes);
        }
        catch (Exception exception)
        {
            result["status"] = "failed";
            result["error"] = "binding the arguments: " + Describe(exception);
            return result;
        }

        // The call, under the time limit.
        Executed executed;
        var call = Task.Run(() => host.Execute(method, arguments, item.Fields));
        try
        {
            if (!call.Wait(Limit))
            {
                result["status"] = "failed";
                result["error"] = $"the item did not finish within {Limit.TotalSeconds:0} s";
                result["seconds"] = Math.Round(clock.Elapsed.TotalSeconds, 2);
                return result;
            }

            executed = call.Result;
        }
        catch (AggregateException exception)
        {
            result["status"] = "failed";
            result["error"] = Describe(exception.InnerExceptions.Count == 1 ? exception.InnerException! : exception);
            result["seconds"] = Math.Round(clock.Elapsed.TotalSeconds, 2);
            return result;
        }

        foreach (var note in executed.Notes)
        {
            itemNotes.Add(note);
        }

        result["actual"] = executed.Count;
        result["sql"] = executed.Sql;
        result["seconds"] = Math.Round(clock.Elapsed.TotalSeconds, 2);

        if (executed.Problem is not null)
        {
            result["status"] = "differs";
            itemNotes.Add(executed.Problem);
            return result;
        }

        Compare(item, expected, executed.Rows, result, itemNotes);
        return result;
    }

    private static void Compare(Item item, List<object?[]> expectedRaw, List<object?[]> actualRaw, JsonObject result, JsonArray notes)
    {
        var expected = expectedRaw.Select(row => row.Select(Values.Normalize).ToArray()).ToList();
        var actual = actualRaw.Select(row => row.Select(Values.Normalize).ToArray()).ToList();

        // The CLR type family of each field, where the two sides differ.
        for (var index = 0; index < item.Fields.Count; index++)
        {
            var left = expected.Select(row => row[index]).FirstOrDefault(value => value.Kind != NormKind.Null);
            var right = actual.Select(row => row[index]).FirstOrDefault(value => value.Kind != NormKind.Null);
            if (left is not null && right is not null && left.Family != right.Family)
            {
                notes.Add($"{item.Fields[index]}: the reference gives {left.Family} ({left.Clr}), the query {right.Family} ({right.Clr})");
            }
        }

        // A multiset match: every expected row takes the first equal actual row not yet taken.
        var taken = new bool[actual.Count];
        var missing = new List<Norm[]>();
        foreach (var row in expected)
        {
            var match = -1;
            for (var index = 0; index < actual.Count; index++)
            {
                if (!taken[index] && Values.SameRow(row, actual[index]))
                {
                    match = index;
                    break;
                }
            }

            if (match < 0)
            {
                missing.Add(row);
            }
            else
            {
                taken[match] = true;
            }
        }

        var extra = actual.Where((_, index) => !taken[index]).ToList();
        result["missingRows"] = new JsonArray([.. missing.Take(10).Select(row => (JsonNode)Values.JsonRow(row))]);
        result["extraRows"] = new JsonArray([.. extra.Take(10).Select(row => (JsonNode)Values.JsonRow(row))]);
        if (missing.Count > 10 || extra.Count > 10)
        {
            notes.Add($"{missing.Count} rows missing and {extra.Count} extra in all; the first ten of each are listed");
        }

        if (missing.Count > 0 || extra.Count > 0)
        {
            result["status"] = "differs";
            return;
        }

        if (item.Ordered)
        {
            for (var index = 0; index < expected.Count; index++)
            {
                if (!Values.SameRow(expected[index], actual[index]))
                {
                    result["status"] = "differs";
                    notes.Add($"the same rows in another order; the first difference is at position {index + 1}: expected {Values.JsonRow(expected[index]).ToJsonString()}, got {Values.JsonRow(actual[index]).ToJsonString()}");
                    return;
                }
            }
        }

        result["status"] = "agrees";
    }

    /// <summary>
    /// The reference rows of an item: its SQL through ADO.NET, the arguments as parameters, read
    /// by position. An array argument @name is written into the text as a list of parameters in
    /// parentheses, so both IN @name and IN (@name) take it. A failure is a defect of the input.
    /// </summary>
    private List<object?[]> Reference(Item item)
    {
        try
        {
            var sql = Substitute(File.ReadAllText(Path.Combine(input.Directory, item.Reference)));
            using var connection = new SqlConnection(Db.ConnectionString);
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandTimeout = LimitSeconds;

            foreach (var (name, json) in item.Args)
            {
                var value = Values.Natural(json);
                if (value is Array array)
                {
                    var names = new List<string>();
                    for (var index = 0; index < array.Length; index++)
                    {
                        names.Add($"@{name}_{index}");
                        Add(command, names[^1], array.GetValue(index));
                    }

                    var list = names.Count == 0 ? "(SELECT NULL WHERE 1 = 0)" : "(" + string.Join(", ", names) + ")";
                    var parameter = "@" + Regex.Escape(name) + "(?![A-Za-z0-9_@#$])";
                    sql = Regex.Replace(sql, @"\(\s*" + parameter + @"\s*\)", _ => list, RegexOptions.IgnoreCase);
                    sql = Regex.Replace(sql, parameter, _ => list, RegexOptions.IgnoreCase);
                }
                else
                {
                    Add(command, "@" + name, value);
                }
            }

            command.CommandText = sql;
            using var reader = command.ExecuteReader();
            while (reader.FieldCount == 0 && reader.NextResult())
            {
            }

            if (reader.FieldCount != item.Fields.Count)
            {
                throw new JudgeException($"{item.Reference} returns {reader.FieldCount} columns and the item {item.Name} states {item.Fields.Count} fields");
            }

            var rows = new List<object?[]>();
            while (reader.Read())
            {
                var row = new object?[reader.FieldCount];
                for (var index = 0; index < reader.FieldCount; index++)
                {
                    row[index] = reader.IsDBNull(index) ? null : reader.GetValue(index);
                }

                rows.Add(row);
            }

            return rows;
        }
        catch (Exception exception) when (exception is not JudgeException)
        {
            throw new JudgeException($"the reference of the item {item.Name} ({item.Reference}) failed: {exception.Message}", exception);
        }
    }

    private static void Add(SqlCommand command, string name, object? value)
    {
        var parameter = command.CreateParameter();
        parameter.ParameterName = name;
        switch (value)
        {
            case null:
                parameter.Value = DBNull.Value;
                break;
            case DateTime:
                parameter.SqlDbType = System.Data.SqlDbType.DateTime2;
                parameter.Value = value;
                break;
            case string text:
                parameter.SqlDbType = System.Data.SqlDbType.NVarChar;
                parameter.Size = text.Length <= 4000 ? 4000 : -1;
                parameter.Value = text;
                break;
            default:
                parameter.Value = value;
                break;
        }

        command.Parameters.Add(parameter);
    }

    private static object?[] Bind(MethodInfo method, Item item, JsonArray notes)
    {
        var parameters = method.GetParameters()[1..];
        var values = new object?[parameters.Length];
        var bound = new bool[parameters.Length];
        var used = new HashSet<string>(StringComparer.Ordinal);

        for (var index = 0; index < parameters.Length; index++)
        {
            var name = parameters[index].Name ?? string.Empty;
            var arg = item.Args.FirstOrDefault(pair => pair.Key == name);
            if (arg.Key is null)
            {
                arg = item.Args.FirstOrDefault(pair => pair.Key.Equals(name, StringComparison.OrdinalIgnoreCase));
            }

            if (arg.Key is not null && !used.Contains(arg.Key))
            {
                values[index] = Values.Bind(arg.Value, parameters[index].ParameterType);
                bound[index] = true;
                used.Add(arg.Key);
            }
        }

        var leftParameters = Enumerable.Range(0, parameters.Length).Where(index => !bound[index]).ToList();
        var leftArgs = item.Args.Where(pair => !used.Contains(pair.Key)).ToList();

        if (leftParameters.Count > 0 && leftParameters.Count == leftArgs.Count)
        {
            for (var position = 0; position < leftParameters.Count; position++)
            {
                var index = leftParameters[position];
                values[index] = Values.Bind(leftArgs[position].Value, parameters[index].ParameterType);
                notes.Add($"the parameter {parameters[index].Name} takes the argument {leftArgs[position].Key} by position: the names differ");
            }

            return values;
        }

        foreach (var index in leftParameters)
        {
            if (parameters[index].HasDefaultValue)
            {
                values[index] = parameters[index].DefaultValue;
                notes.Add($"the parameter {parameters[index].Name} keeps its default value: the item gives no argument for it");
            }
            else
            {
                throw new ArgumentException($"the method takes the parameter {parameters[index].Name} ({parameters[index].ParameterType.Name}) and the item gives no argument for it; it gives {string.Join(", ", item.Args.Select(pair => pair.Key))}");
            }
        }

        foreach (var arg in leftArgs)
        {
            notes.Add($"the argument {arg.Key} of the item is taken by no parameter of the method");
        }

        return values;
    }

    /// <summary>Of several methods with the name, the one of a file of role CSharpQuery, then CSharpLinqQuery.</summary>
    private static MethodInfo Preferred(List<MethodInfo> named, Compiled compiled, JsonArray notes)
    {
        string[] order = ["CSharpQuery", "CSharpLinqQuery"];
        foreach (var role in order)
        {
            var match = named.FirstOrDefault(method => method.DeclaringType?.FullName is { } type
                && compiled.RolesOfType.TryGetValue(type, out var roles) && roles.Contains(role));
            if (match is not null)
            {
                notes.Add($"{named.Count} methods are named {match.Name}; the one in a file of role {role} ({match.DeclaringType!.Name}) is run");
                return match;
            }
        }

        notes.Add($"{named.Count} methods are named {named[0].Name}; the first ({named[0].DeclaringType!.Name}) is run");
        return named[0];
    }

    /// <summary>
    /// The EF Core host of a reply, as an application would make its context. Where the reply
    /// declares a context class, that class is the context. Otherwise the judge's own context
    /// registers the entity types of <see cref="EntityTypes"/>.
    /// </summary>
    private static EfHost EfHostOf(Assembly assembly, Compiled compiled, List<string> notes)
    {
        var contexts = assembly.GetTypes()
            .Where(type => type.IsClass && !type.IsAbstract && !type.IsGenericTypeDefinition && typeof(Microsoft.EntityFrameworkCore.DbContext).IsAssignableFrom(type))
            .OrderBy(type => type.FullName, StringComparer.Ordinal)
            .ToList();
        if (contexts.Count > 1)
        {
            throw new InvalidOperationException($"the reply declares several contexts ({string.Join(", ", contexts.Select(type => type.FullName))}); the caller cannot tell which one the queries run on");
        }

        if (contexts is [var context])
        {
            notes.Add($"{context.FullName} of the reply is the context: every query gets an instance of it, and its model is the one it builds");
            return new EfHost(context, Db.ConnectionString, LimitSeconds);
        }

        return new EfHost(EntityTypes(assembly, compiled, notes), Db.ConnectionString, LimitSeconds);
    }

    /// <summary>
    /// The entity types of an EF Core model when the reply declares no context: every public,
    /// non-abstract, non-static, non-generic class declared in a file of role CSharpEntity, nested
    /// classes included, and such a class of a file of another role that is no query file and holds
    /// no query method. Left out is a class that says itself that it is no entity type: one marked
    /// [Owned], [ComplexType] or [NotMapped], and one that derives from a class or implements an
    /// interface of EF Core (a configuration, a value converter). EF Core's conventions then reach
    /// an owned or complex type through the navigations of the entity types.
    /// </summary>
    private static List<Type> EntityTypes(Assembly assembly, Compiled compiled, List<string> notes)
    {
        var types = new List<Type>();
        foreach (var type in assembly.GetTypes().Where(type => type.IsClass && type.IsVisible && !type.IsAbstract && !type.IsGenericTypeDefinition && !type.Name.Contains('<')))
        {
            var roles = compiled.RolesOfType.GetValueOrDefault(type.FullName!) ?? [];
            var inEntityFile = roles.Contains("CSharpEntity");
            if (!inEntityFile && (roles.Overlaps(["CSharpQuery", "CSharpLinqQuery"]) || HoldsAQuery(type)))
            {
                continue;
            }

            if (NoEntityType(type) is { } reason)
            {
                notes.Add($"{type.FullName} is not registered as an entity type: {reason}");
                continue;
            }

            types.Add(type);
            if (!inEntityFile)
            {
                notes.Add($"{type.FullName} is declared in a file of role {(roles.All(role => role.Length == 0) ? "none" : string.Join("/", roles))} and registered as an entity type");
            }
        }

        return types;
    }

    /// <summary>Why a class is no entity type by its own declaration, or null.</summary>
    private static string? NoEntityType(Type type)
    {
        if (type.IsDefined(typeof(Microsoft.EntityFrameworkCore.OwnedAttribute), inherit: true))
        {
            return "it is marked [Owned]";
        }

        if (type.IsDefined(typeof(System.ComponentModel.DataAnnotations.Schema.ComplexTypeAttribute), inherit: true))
        {
            return "it is marked [ComplexType]";
        }

        if (type.IsDefined(typeof(System.ComponentModel.DataAnnotations.Schema.NotMappedAttribute), inherit: true))
        {
            return "it is marked [NotMapped]";
        }

        static bool OfEfCore(Type candidate) => candidate.Assembly.GetName().Name?.StartsWith("Microsoft.EntityFrameworkCore", StringComparison.Ordinal) == true;
        for (var baseType = type.BaseType; baseType is not null; baseType = baseType.BaseType)
        {
            if (OfEfCore(baseType))
            {
                return $"it derives from {baseType.Name.Split('`')[0]} of EF Core";
            }
        }

        return type.GetInterfaces().FirstOrDefault(OfEfCore) is { } contract ? $"it implements {contract.Name.Split('`')[0]} of EF Core" : null;
    }

    private static bool HoldsAQuery(Type type)
        => type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
            .Any(method => method.GetParameters() is [var first, ..] && first.ParameterType.IsAssignableFrom(typeof(Microsoft.EntityFrameworkCore.DbContext)));

    // ---- the verdict -----------------------------------------------------------------------------

    private static JsonObject NewItem(string name) => new()
    {
        ["name"] = name,
        ["status"] = "failed",
        ["expected"] = null,
        ["actual"] = null,
        ["missingRows"] = new JsonArray(),
        ["extraRows"] = new JsonArray(),
        ["error"] = null,
        ["sql"] = null,
        ["seconds"] = null,
        ["notes"] = new JsonArray(),
    };

    private void AllItems(string status, string error)
    {
        foreach (var item in input.Items)
        {
            var result = NewItem(item.Name);
            result["status"] = status;
            result["error"] = error;
            items.Add(result);
        }
    }

    private static string Describe(Exception exception)
    {
        var parts = new List<string>();
        for (var current = exception; current is not null; current = current.InnerException)
        {
            if (current is TargetInvocationException && current.InnerException is not null)
            {
                continue;
            }

            parts.Add($"{current.GetType().Name}: {current.Message}");
            if (current is ReflectionTypeLoadException load)
            {
                // Its reasons stand in no inner exception.
                parts.AddRange(load.LoaderExceptions.OfType<Exception>().Select(Describe).Distinct(StringComparer.Ordinal));
            }

            if (current is AggregateException aggregate && aggregate.InnerExceptions.Count > 1)
            {
                parts.AddRange(aggregate.InnerExceptions.Select(inner => "  " + Describe(inner)));
                break;
            }
        }

        return string.Join(" ---> ", parts);
    }

    private static string Shorten(string text) => text.Length <= 200 ? text.ReplaceLineEndings(" ") : text[..200].ReplaceLineEndings(" ") + " ...";
}

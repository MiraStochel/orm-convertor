using System.Text.Json.Nodes;
using Experiments.Drivers;

namespace Experiments.Drivers.Tests;

/// <summary>
/// The rules of 2026-12-20: what a summary shows (partial producers, first attempts by their start,
/// tokens apart, time per item and derived, references, normalization, deviations, settings copied
/// into the run), the record of the judge build, unknown tokens, the privacy check and the inputs check.
/// </summary>
public class AuditRulesTests
{
    /// <summary>
    /// One cell of the fixture input shop/Filtering-Dapper (items FindCheapProducts with a reference
    /// of `source-run`, CountProducts of `unverified`) and a second cell. Producer `full` has every
    /// attempt; producer `part` has one of its two attempts of the first cell and its second waiting.
    /// </summary>
    private static (Workspace Workspace, RunFolder Run, Cell A, Cell B) HandRun()
    {
        var workspace = new Workspace();
        var folder = workspace.PathOf("runs", "2026-12-20-hand");
        Directory.CreateDirectory(folder);
        var manifest = new JsonObject
        {
            ["protocol"] = "test",
            ["commit"] = "0123abc",
            ["treeClean"] = true,
            ["templates"] = new JsonObject { ["schema"] = "schema-1" },
            ["seed"] = 5,
            ["producers"] = new JsonArray("full", "part"),
            ["producerSettings"] = new JsonObject
            {
                ["full"] = new JsonObject { ["key"] = "full", ["kind"] = "model", ["channel"] = "subscription", ["protocol"] = "client", ["model"] = "model-full", ["prices"] = new JsonObject { ["date"] = "2026-12-17", ["usdPerMillionIn"] = 4, ["usdPerMillionOut"] = 20 } },
                ["part"] = new JsonObject { ["key"] = "part", ["kind"] = "model", ["channel"] = "api", ["protocol"] = "anthropic", ["model"] = "model-part", ["prices"] = new JsonObject { ["date"] = "2026-12-01", ["usdPerMillionIn"] = 1, ["usdPerMillionOut"] = 5 } },
            },
            ["assistance"] = new JsonArray("Written with the help of a measured vendor."),
            ["deviations"] = new JsonArray("A deviation of the hand-made run."),
        };
        File.WriteAllText(Path.Combine(folder, "run.json"), manifest.ToJsonString());
        var run = new RunFolder(folder);
        var a = new Cell(Cell.IdOf("shop/Filtering-Dapper", "EFCore", "schema"), "shop/Filtering-Dapper", "EFCore", "schema", "matrix", "k|dotnet>dotnet|c");
        var b = new Cell(Cell.IdOf("shop/Filtering-Dapper", "NHibernate", "schema"), "shop/Filtering-Dapper", "NHibernate", "schema", "matrix", "k|dotnet>dotnet|d");
        Cell.Table([a, b]).Write(run.CellsFile);
        return (workspace, run, a, b);
    }

    private static Tsv.Row Row(Tsv ledger, Cell cell, string producer, int n, string status, string started, string seconds, string tokensIn = "", string cacheRead = "")
    {
        var row = ledger.Add();
        row["attempt"] = Ledger.AttemptId(cell.Id, producer, n);
        (row["cell"], row["n"], row["producer"], row["status"]) = (cell.Id, n.ToString(), producer, status);
        (row["channel"], row["startedUtc"], row["seconds"]) = (status.Length == 0 ? string.Empty : producer == "full" ? "subscription" : "api", started, seconds);
        (row["tokensIn"], row["tokensOut"], row["tokensCacheRead"]) = (tokensIn, tokensIn.Length == 0 ? string.Empty : "10", cacheRead);
        (row["costUsd"], row["costBasis"]) = status.Length == 0 ? (string.Empty, string.Empty) : ("0.01", "list price");
        return row;
    }

    private static void Items(Tsv items, Cell cell, string producer, int n, string cheap, string count, int reached = 3)
    {
        foreach (var (item, status) in new[] { ("FindCheapProducts", cheap), ("CountProducts", count) })
        {
            var row = items.Add();
            (row["attempt"], row["cell"], row["producer"], row["input"], row["target"], row["variant"], row["population"]) =
                (Ledger.AttemptId(cell.Id, producer, n), cell.Id, producer, cell.Input, cell.Target, cell.Variant, cell.Population);
            (row["item"], row["reached"], row["status"], row["reachedNormalized"], row["statusNormalized"]) = (item, (reached - 1).ToString(), "failed", reached.ToString(), status);
        }
    }

    [Fact]
    public void TheSummaryMarksAPartialProducerAndTakesBestOfNOverItsCompleteCellsOnly()
    {
        var (workspace, run, a, b) = HandRun();
        using var _ = workspace;
        var ledger = new Tsv(Ledger.Columns);

        // The attempt numbered 2 of `full` in cell A started first: it is the first of the cell, and its cache was cold.
        Row(ledger, a, "full", 1, "ok", "2026-12-20T10:05:00.000Z", "40", "1000", "1000");
        Row(ledger, a, "full", 2, "ok", "2026-12-20T10:00:00.000Z", "100", "1000", "0");
        Row(ledger, b, "full", 1, "ok", "2026-12-20T11:00:00.000Z", "60", "1000", "0");
        Row(ledger, b, "full", 2, "ok", "2026-12-20T11:05:00.000Z", "20", "1000", "1000");
        Row(ledger, a, "part", 1, "ok", "2026-12-20T12:00:00.000Z", "10", "500");
        Row(ledger, a, "part", 2, string.Empty, string.Empty, string.Empty);
        Row(ledger, b, "part", 1, "ok", "2026-12-20T12:05:00.000Z", "10", "500");
        Row(ledger, b, "part", 2, "ok", "2026-12-20T12:10:00.000Z", "10", "500");
        ledger.Write(run.LedgerFile);

        var items = new Tsv(Experiments.Drivers.Items.Columns);
        Items(items, a, "full", 1, "agrees", "agrees");
        Items(items, a, "full", 2, "agrees", "differs");
        Items(items, b, "full", 1, "differs", "differs");
        Items(items, b, "full", 2, "differs", "differs");
        Items(items, a, "part", 1, "agrees", "agrees");
        Items(items, b, "part", 1, "differs", "differs");
        Items(items, b, "part", 2, "agrees", "differs");
        items.Write(run.ItemsFile);

        // One verdict after normalization records a repair of the envelope.
        Directory.CreateDirectory(run.Verdicts);
        foreach (var row in ledger.Rows.Where(row => row["status"] == "ok"))
        {
            var repairs = row["attempt"] == Ledger.AttemptId(a.Id, "full", 1) ? new JsonArray("a using directive was added to A.cs") : new JsonArray();
            File.WriteAllText(run.Verdict(row["attempt"], normalized: true), new JsonObject { ["attempt"] = row["attempt"], ["reached"] = 3, ["repairs"] = repairs, ["items"] = new JsonArray() }.ToJsonString());
        }

        Assert.Equal(0, workspace.Exp("summary", run.Folder));
        var summary = File.ReadAllText(run.SummaryFile);

        // Deviations and the help of a model stand at the top, before the sections.
        var top = summary[..summary.IndexOf("## Population", StringComparison.Ordinal)];
        Assert.Contains("## Deviations from the method\n\nAs `deviations` of `run.json` lists them.\n\n- A deviation of the hand-made run.\n", top);
        Assert.Contains("- Written with the help of a measured vendor.\n", top);
        Assert.Contains("| Settings of the producers | the copies in `run.json` (`producerSettings`) |", top);

        // The producers: channel and model from the copy in the run, the state, the dates of the attempts beside the date of the price list.
        Assert.Contains("| `full` | subscription | model-full | 4 | 4 | 0 | 0 | 0 | complete | 2026-12-20T10:00Z to 2026-12-20T11:05Z | 2026-12-17: 4 in, 20 out USD per million tokens | `run.json` |", top);
        Assert.Contains("| `part` | api | model-part | 4 | 3 | 1 | 0 | 0 | partial: 3 of 4 attempts have a reply; best of n over the 1 of its 2 cells where it has every attempt judged |", top);

        // Normalization: one verdict of four with a repair; level 3 best of n under both verdicts.
        Assert.Contains("| `full` | `matrix` | `schema` | 1/4 (25.0 %) | 0/2 (0.0 %) | 2/2 (100.0 %) |", top);

        // Best of n of `part` over cell B alone, where it has both attempts; per attempt over all three.
        var normalized = summary[summary.IndexOf("### Correctness, verdict normalized", StringComparison.Ordinal)..];
        Assert.Contains("| `part` | cells whose every item agrees, best of n | 0/1 (0.0 %) | none | 1 of 2, with every attempt | 1 |", normalized);
        Assert.Contains("| `part` | items that agree, per attempt | 3/6 (50.0 %) |", normalized);
        Assert.Contains("| `full` minus `part` | normalized | cells whose every item agrees, best of n | 1 | 1 | 0/1 (0.0 %) | 0/1 (0.0 %) |", summary);
        Assert.Contains("| `full` minus `part` | normalized | items that agree, per attempt | 2 | 2 | 3/8 (37.5 %) | 3/6 (50.0 %) |", summary);

        // Level 4 apart by the kind of reference: FindCheapProducts is source-run, CountProducts unverified.
        Assert.Contains("| `full` | 2/4 (50.0 %) |  | 1/4 (25.0 %) |  |", summary);

        // First of a cell by the start: in cell A the attempt numbered 2 (100 s), in cell B the one numbered 1 (60 s).
        Assert.Contains("| `full` | subscription | first of a cell | 2 | 2 | 80.0 | 70.0 | 90.0 | 160.0 | |", summary);
        Assert.Contains("| `full` | subscription | later of a cell | 2 | 2 | 30.0 |", summary);
        Assert.Contains("| `full` | subscription | 2 | first | 1000 | 2000 | 10 | 20 | 0 | 0 | 0 |", summary);
        Assert.Contains("| `full` | subscription | 2 | later | 1000 | 2000 | 10 | 20 | 1000 | 2000 | 2 |", summary);

        // Per item: 220 s over 8 items. Derived: cell A 70 s / 1/2 correct = 140 s; cell B has no correct attempt.
        Assert.Contains("| `full` | subscription | 4 | 8 | 27.5 | 2 | 140.0 | 140.0 | 140.0 | 1 |", summary);

        // The list price of a subscription is a list-price equivalent.
        Assert.Contains("| `full` | subscription | list-price equivalent | 4 | 0 |", summary);
        Assert.DoesNotContain("batch list price", summary);
    }

    /// <summary>A row of the channel <c>api-batch</c> has no time: the table of times says that none of its attempts has one, and its cost is the vendor's price for batches.</summary>
    [Fact]
    public void ARowOfABatchHasACostAndNoTime()
    {
        var (workspace, run, a, b) = HandRun();
        using var _ = workspace;
        var ledger = new Tsv(Ledger.Columns);
        foreach (var cell in new[] { a, b })
        {
            Row(ledger, cell, "full", 1, "ok", "2026-12-20T10:05:00.000Z", "40", "1000", "0");
            Row(ledger, cell, "part", 1, "ok", "2026-12-20T12:00:00.000Z", string.Empty, "500")["channel"] = "api-batch";
        }

        ledger.Write(run.LedgerFile);
        var items = new Tsv(Experiments.Drivers.Items.Columns);
        foreach (var producer in new[] { "full", "part" })
        {
            Items(items, a, producer, 1, "agrees", "agrees");
            Items(items, b, producer, 1, "agrees", "differs");
        }

        items.Write(run.ItemsFile);
        Directory.CreateDirectory(run.Verdicts);
        foreach (var row in ledger.Rows)
        {
            File.WriteAllText(run.Verdict(row["attempt"], normalized: true), new JsonObject { ["attempt"] = row["attempt"], ["reached"] = 3, ["repairs"] = new JsonArray(), ["items"] = new JsonArray() }.ToJsonString());
        }

        Assert.Equal(0, workspace.Exp("summary", run.Folder));
        var summary = File.ReadAllText(run.SummaryFile);

        Assert.Contains("| `part` | api-batch | batch list price | 2 | 0 | 1000 (of 2) |", summary);
        Assert.Contains("| `part` | api-batch | all | 2 | 0 | | | | | |\n", summary);
        Assert.Contains("| `full` | subscription | all | 2 | 2 | 40.0 |", summary);
        Assert.DoesNotContain("NaN", summary);
    }

    [Fact]
    public void JudgingIsRecordedAndARunJudgedByAnotherJudgeTreeGetsNoFurtherVerdictWithoutRejudge()
    {
        using var workspace = new Workspace();
        var run = new RunFolder(workspace.Run(producers: "model-a", attempts: 1));
        var ledger = run.ReadLedger();
        var first = ledger.Rows[0];
        first["status"] = "ok";
        ledger.Write(run.LedgerFile);
        Directory.CreateDirectory(run.Attempt(first["attempt"]));
        File.WriteAllText(run.Reply(first["attempt"]), "FILE: A.cs | CSharpEntity\n```csharp\nclass A {}\n```\n");

        // A stand-in for both judges: it writes a verdict for every judging it is given, alone or in a batch.
        foreach (var required in new[] { "judge/dotnet/Judge.dll", "judge/java/judge.sh" })
        {
            Directory.CreateDirectory(Path.GetDirectoryName(workspace.PathOf(required))!);
            File.WriteAllText(workspace.PathOf(required), "stand-in");
        }

        workspace.Start = request =>
        {
            var arguments = request.Arguments.ToList();
            var judgings = arguments.Contains("--batch")
                ? File.ReadAllLines(Path.Combine(workspace.Root, arguments[arguments.IndexOf("--batch") + 1])).Where(line => line.Length > 0).Select(line => line.Split('\t').ToList()).ToList()
                : [arguments];
            foreach (var parts in judgings)
            {
                File.WriteAllText(Path.Combine(workspace.Root, parts[parts.IndexOf("--out") + 1]), """{ "reached": 1, "verdict": "ran", "items": [] }""");
            }

            return 0;
        };

        Assert.Equal(0, workspace.Exp("judge", run.Folder));
        var judgings = run.ReadManifest()["judgings"]!.AsArray();
        var judging = Assert.Single(judgings)!.AsObject();
        Assert.Equal((Workspace.Date, 2), (judging["date"]!.ToString(), judging["verdicts"]!.GetValue<int>()));
        Assert.True(judging.ContainsKey("judgeTree") && judging.ContainsKey("judgeUncommitted"));

        // A run whose verdicts another judge tree made: refused, nothing written. --rejudge judges it again.
        var manifest = run.ReadManifest();
        manifest["judgings"]![0]!["judgeTree"] = "0000000000000000000000000000000000000000";
        run.WriteManifest(manifest);
        File.Delete(run.Verdict(first["attempt"], normalized: true));
        Assert.Equal(2, workspace.Exp("judge", run.Folder));
        Assert.Contains("Verdicts of two judges are not mixed in one run", workspace.Error.ToString());
        Assert.False(File.Exists(run.Verdict(first["attempt"], normalized: true)));

        Assert.Equal(0, workspace.Exp("judge", run.Folder, "--rejudge"));
        judging = Assert.Single(run.ReadManifest()["judgings"]!.AsArray())!.AsObject();
        Assert.Equal(2, judging["verdicts"]!.GetValue<int>());
        Assert.True(File.Exists(run.Verdict(first["attempt"], normalized: true)));
        Assert.Equal(2, workspace.Exp("judge", run.Folder, "--rejudge", "--attempts", "c*"));
    }

    [Fact]
    public void AnEarlierRequestWithoutTokensIsUnknownInTheNoteAndInTheSummary()
    {
        var row = new Tsv(Ledger.Columns).Add();
        row["note"] = "earlier requests: 0 failed, 0 refused, 1 interrupted, tokensIn , tokensOut , costUsd , unknown 1; the rest";
        var (earlier, remainder) = Earlier.Read(row["note"]);
        Assert.Equal((1, 1, false, "the rest"), (earlier.Interrupted, earlier.Unknown, earlier.Known, remainder));
        Assert.Equal("earlier requests: 0 failed, 0 refused, 1 interrupted, tokensIn , tokensOut , costUsd , unknown 1", earlier.ToString());

        // The form written before the count: an interrupted request had tokens 0, which are read as unknown.
        var old = Earlier.Read("earlier requests: 0 failed, 0 refused, 1 interrupted, tokensIn 0, tokensOut 0, costUsd 0").Earlier;
        Assert.Equal(1, old.Unknown);

        // A refused row without tokens adds an unknown request; one with tokens adds them to the sums.
        row["status"] = "refused";
        Assert.Equal("earlier requests: 0 failed, 1 refused, 1 interrupted, tokensIn , tokensOut , costUsd , unknown 2", Earlier.WithRefused(row).ToString());
        row["tokensIn"] = "100";
        row["costUsd"] = "0.5";
        Assert.Equal("earlier requests: 0 failed, 1 refused, 1 interrupted, tokensIn 100, tokensOut 0, costUsd 0.5, unknown 1", Earlier.WithRefused(row).ToString());
    }

    [Fact]
    public void ThePrivacyCheckFindsGitBashAndUnixProfilePathsAndThePrivateNamesOfTheEnvironment()
    {
        var names = new List<(string Kind, System.Text.RegularExpressions.Regex Pattern)>();
        Assert.Contains("absolute path of a user profile", Check.Kinds("cd /c/" + "Users/J" + "ána Nová/project", [], names));
        Assert.Contains("absolute path of a user profile", Check.Kinds("at /mnt/d/" + "Users/jane/x", [], names));
        Assert.Contains("absolute path of a user profile", Check.Kinds("cwd /" + "home/jane", [], names));
        Assert.DoesNotContain("absolute path of a user profile", Check.Kinds("https://example.com/Users and home/jane", [], names));

        // The name of a unique key in a mapping is no key; a long value after "apiKey" is.
        Assert.Empty(Check.Kinds("unique-key=\"UQ_UserConsent_user_clientId,UK_JKUWUVD56RLDQVX1Q9JRWTYQTXQ\"", [], names));
        Assert.Contains("string that looks like a key", Check.Kinds("\"apiKey\": \"" + new string('Q', 40) + "\"", [], names));
        // The key of a producer is a name of lowercase words joined by hyphens; a hexadecimal identifier of the same shape is still a finding.
        Assert.Empty(Check.Kinds("  \"key\": \"claude-opus-5-6-subscription-medium\",", [], names));
        Assert.Contains("string that looks like a key", Check.Kinds("\"key\": \"0a1b2c3d-4e5f-4a6b-8c7d-9e0f1a2b3c4d\"", [], names));
        Assert.Contains("string that looks like a key", Check.Kinds("token=claude-opus-5-6-subscription-" + new string('q', 20), [], names));

        var variable = Check.PrivateNamesVariable;
        var before = Environment.GetEnvironmentVariable(variable);
        Environment.SetEnvironmentVariable(variable, " OTHERBOX , jdoe2,x ");
        try
        {
            var host = Check.HostNames();
            Assert.Contains("private name", Check.Kinds("measured on otherbox today", [], host));
            Assert.Contains("private name", Check.Kinds("by JDOE2.", [], host));
            Assert.DoesNotContain("private name", Check.Kinds("an x and a jdoe23", [], host));
        }
        finally
        {
            Environment.SetEnvironmentVariable(variable, before);
        }
    }

    [Fact]
    public void TheInputsCheckReportsASourceFileWithANoteOfTheExcerptOrTheWordsTheTool()
    {
        using var workspace = new Workspace();
        Assert.Equal(0, workspace.Exp("inputs", "check", workspace.PathOf("inputs")));
        var file = Directory.GetFiles(workspace.PathOf("inputs", "shop", "Filtering-Dapper", "files"))[0];
        var text = File.ReadAllText(file);
        File.WriteAllText(file, "// Excerpt note: shortened\n" + text);
        Assert.NotEqual(0, workspace.Exp("inputs", "check", workspace.PathOf("inputs")));
        Assert.Contains("holds the text 'Excerpt note'", workspace.Out.ToString() + workspace.Error.ToString());

        // The note is a problem of the check, not of reading: an input frozen with one is still read and judged.
        Assert.Equal(2, Inputs.Load(workspace.PathOf("inputs"), "shop/Filtering-Dapper", Frameworks.Load(Layout.Find(new Context(TextWriter.Null, TextWriter.Null) { Root = workspace.Root }))).Items.Count);
        File.WriteAllText(file, "// what The  Tool would emit\n" + text);
        Assert.NotEqual(0, workspace.Exp("inputs", "check", workspace.PathOf("inputs")));
        Assert.Contains("holds the text 'The  Tool'", workspace.Out.ToString() + workspace.Error.ToString());
        File.WriteAllText(file, "// the tools of the build\n" + text);
        Assert.Equal(0, workspace.Exp("inputs", "check", workspace.PathOf("inputs")));
    }
    /// <summary>Runs git in a folder and returns what it printed. A test repository: no signing, a local identity.</summary>
    internal static string Git(string folder, params string[] arguments)
    {
        var start = new System.Diagnostics.ProcessStartInfo("git") { WorkingDirectory = folder, UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true };
        foreach (var argument in new[] { "-c", "user.name=test", "-c", "user.email=test@example.org", "-c", "commit.gpgsign=false", "-c", "core.autocrlf=false" }.Concat(arguments))
        {
            start.ArgumentList.Add(argument);
        }

        using var process = System.Diagnostics.Process.Start(start)!;
        var output = process.StandardOutput.ReadToEnd();
        var error = process.StandardError.ReadToEnd();
        process.WaitForExit();
        Assert.True(process.ExitCode == 0, $"git {string.Join(' ', arguments)}: {error}");
        return output.Trim();
    }

    /// <summary>
    /// A run is judged against the inputs of its commit, taken out of git into its work folder once:
    /// an item renamed in the working tree after the run does not reach its judging.
    /// </summary>
    [Fact]
    public void ARunIsJudgedAgainstTheInputsOfItsCommit()
    {
        using var workspace = new Workspace();
        var run = new RunFolder(workspace.Run(producers: "model-a", attempts: 1));
        var ledger = run.ReadLedger();
        var cell = run.Cells().First(candidate => candidate.Input == "shop/Filtering-Dapper");
        var row = ledger.Rows.First(candidate => candidate["cell"] == cell.Id);
        row["status"] = "ok";
        ledger.Write(run.LedgerFile);
        Directory.CreateDirectory(run.Attempt(row["attempt"]));
        File.WriteAllText(run.Reply(row["attempt"]), "FILE: A.cs | CSharpEntity\n```csharp\nclass A {}\n```\n");

        // Without a commit the working tree serves, and the console says so.
        Assert.Equal(0, workspace.Exp("judge", run.Folder, "--dry-run", "--attempts", row["attempt"]));
        Assert.Contains("the run names no commit; its task is read from the inputs of the working tree (inputs/)", workspace.Error.ToString());
        Assert.Contains("items: FindCheapProducts, CountProducts", workspace.Out.ToString());

        // The run at a commit; after it an item of the input is renamed in the working tree.
        Git(workspace.Root, "init", "-q");
        Git(workspace.Root, "add", "-A");
        Git(workspace.Root, "commit", "-q", "-m", "run");
        var commit = Git(workspace.Root, "rev-parse", "HEAD");
        var manifest = run.ReadManifest();
        manifest["commit"] = commit;
        run.WriteManifest(manifest);
        var input = workspace.PathOf("inputs", "shop", "Filtering-Dapper", "input.json");
        File.WriteAllText(input, File.ReadAllText(input).Replace("\"FindCheapProducts\"", "\"FindResult\""));

        Assert.Equal(0, workspace.Exp("judge", run.Folder, "--dry-run", "--attempts", row["attempt"]));
        var output = workspace.Out.ToString() + workspace.Error.ToString();
        var folder = $"runs/2026-12-08-test/work/inputs-{commit[..12]}";
        Assert.Contains($"the inputs of its commit {commit[..12]} were taken out of git into {folder}/.", output);
        Assert.Contains($"against {folder}/shop/Filtering-Dapper, items: FindCheapProducts, CountProducts", output);
        Assert.DoesNotContain("FindResult", output);
        Assert.True(File.Exists(Path.Combine(run.Work, $"inputs-{commit[..12]}", "shop", "Filtering-Dapper", "input.json")));
        Assert.False(File.Exists(run.Verdict(row["attempt"], normalized: false)));

        // Taken out once: the next call reuses the folder and says nothing of it. --inputs still overrides.
        Assert.Equal(0, workspace.Exp("judge", run.Folder, "--dry-run", "--attempts", row["attempt"]));
        Assert.DoesNotContain("taken out of git", workspace.Error.ToString());
        Assert.Equal(0, workspace.Exp("judge", run.Folder, "--dry-run", "--attempts", row["attempt"], "--inputs", workspace.PathOf("inputs")));
        Assert.Contains("items: FindResult, CountProducts", workspace.Out.ToString());

        // A commit git does not know: the working tree serves, and the console says why.
        manifest["commit"] = new string('f', 40);
        run.WriteManifest(manifest);
        Assert.Equal(0, workspace.Exp("judge", run.Folder, "--dry-run", "--attempts", row["attempt"]));
        Assert.Contains("git cannot give the inputs of the commit ffffffffffff", workspace.Error.ToString());

        // git keeps its objects read-only, which the removal of the workspace does not expect.
        foreach (var path in Directory.EnumerateFiles(workspace.PathOf(".git"), "*", SearchOption.AllDirectories))
        {
            File.SetAttributes(path, FileAttributes.Normal);
        }
    }
    /// <summary>The folder of the experiments is a subfolder of the repository, as in the project: the inputs of the commit are taken from the path below the top.</summary>
    [Fact]
    public void TheInputsOfACommitAreTakenOutWhereTheExperimentsAreASubfolderOfTheRepository()
    {
        var top = Path.Combine(Path.GetTempPath(), "run-inputs-" + Guid.NewGuid().ToString("N")[..10]);
        var experiments = Path.Combine(top, "experiments");
        var run = Path.Combine(experiments, "runs", "2026-01-01-r");
        try
        {
            Directory.CreateDirectory(Path.Combine(experiments, "inputs", "set", "In"));
            Directory.CreateDirectory(run);
            File.WriteAllText(Path.Combine(experiments, "inputs", "set", "In", "input.json"), "old");
            File.WriteAllText(Path.Combine(top, "other.txt"), "beside the experiments");
            Git(top, "init", "-q");
            Git(top, "add", "-A");
            Git(top, "commit", "-q", "-m", "run");
            var commit = Git(top, "rev-parse", "HEAD");
            File.WriteAllText(Path.Combine(experiments, "inputs", "set", "In", "input.json"), "new");

            var resolved = Experiments.Drivers.Shared.RunInputs.Of(experiments, run, commit, "inputs");
            Assert.Equal(Path.Combine(run, "work", "inputs-" + commit[..12]), resolved.Folder);
            Assert.Equal("old", File.ReadAllText(Path.Combine(resolved.Folder, "set", "In", "input.json")));
            Assert.False(File.Exists(Path.Combine(resolved.Folder, "other.txt")));
            Assert.Contains("were taken out of git", resolved.Note);
            Assert.Null(Experiments.Drivers.Shared.RunInputs.Of(experiments, run, commit, "inputs").Note);

            // A path the commit does not hold: the working tree, and a note.
            var missing = Experiments.Drivers.Shared.RunInputs.Of(experiments, Path.Combine(experiments, "runs", "2026-01-02-r"), commit, "elsewhere");
            Assert.Equal(Path.Combine(experiments, "elsewhere"), missing.Folder);
            Assert.Contains("git cannot give the inputs", missing.Note);
        }
        finally
        {
            foreach (var path in Directory.EnumerateFiles(top, "*", SearchOption.AllDirectories))
            {
                File.SetAttributes(path, FileAttributes.Normal);
            }

            Directory.Delete(top, recursive: true);
        }
    }
}

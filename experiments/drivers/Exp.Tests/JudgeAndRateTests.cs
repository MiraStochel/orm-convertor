using Experiments.Drivers;

namespace Experiments.Drivers.Tests;

public class JudgeAndRateTests
{
    private const string Reply = "FILE: A.cs | CSharpEntity\n```csharp\nclass A { }\n```\nREPORT:\n```json\n{ \"model\": \"m\", \"toolsUsed\": [], \"sourcesConsulted\": [], \"contextUsed\": [], \"assumptions\": [\"The price is compared without tax.\", \"Names are trimmed.\"] }\n```\n";

    /// <summary>A run of the fixture with replies in place for the given attempts, as an attempt driver leaves it.</summary>
    private static RunFolder RunWithReplies(Workspace workspace, params string[] attempts)
    {
        var run = new RunFolder(workspace.Run());
        var ledger = run.ReadLedger();
        foreach (var attempt in attempts)
        {
            Directory.CreateDirectory(run.Attempt(attempt));
            File.WriteAllText(run.Reply(attempt), Reply);
            ledger.Rows.Single(row => row["attempt"] == attempt)["status"] = "ok";
        }

        ledger.Write(run.LedgerFile);
        return run;
    }

    private static string Verdict(int reached, params (string Name, string Status)[] items) =>
        $$"""{ "reached": {{reached}}, "verdict": "ran", "items": [ {{string.Join(", ", items.Select(item => $$"""{ "name": "{{item.Name}}", "status": "{{item.Status}}" }"""))}} ] }""";

    /// <summary>A run reads the outcome from the verdict after normalization; the verdict as received is a stated deviation.</summary>
    [Fact]
    public void RunInitWritesTheOutcomeBasisAndAReceivedBasisIsADeviation()
    {
        using var workspace = new Workspace();
        var run = new RunFolder(workspace.Run());
        Assert.Equal("normalized", run.ReadManifest()["outcomeBasis"]?.ToString());
        Assert.Empty(run.ReadManifest()["deviations"]!.AsArray());

        var cells = workspace.PathOf("cells.tsv");
        var received = workspace.PathOf("runs", "received");
        Assert.Equal(0, workspace.Exp("run", "init", received, "--cells", cells, "--producers", "model-a", "--attempts", "1", "--protocol", "test", "--as-rehearsal", "--outcome-basis", "received"));
        var manifest = new RunFolder(received).ReadManifest();
        Assert.Equal("received", manifest["outcomeBasis"]?.ToString());
        Assert.Contains("verdict as received", Assert.Single(manifest["deviations"]!.AsArray())!.ToString());

        Assert.Equal(2, workspace.Exp("run", "init", workspace.PathOf("runs", "both"), "--cells", cells, "--producers", "model-a", "--attempts", "1", "--protocol", "test", "--as-rehearsal", "--outcome-basis", "both"));
    }

    [Fact]
    public void MissingJudgeIsAnErrorThatNamesThePath()
    {
        using var workspace = new Workspace();
        var run = RunWithReplies(workspace, "c8dca64efe7-model-a-1");
        Assert.Equal(2, workspace.Exp("judge", run.Folder));
        Assert.Contains("The judge 'dotnet' was not found: judge/dotnet/Judge.dll is missing", workspace.Error.ToString());
        Assert.False(File.Exists(run.ItemsFile));
    }

    [Fact]
    public void JudgeIsCalledPerVerdictOrPerBatchAndItemsAreCollected()
    {
        using var workspace = new Workspace();
        var dotnet = "c8dca64efe7-model-a-1";   // Filtering-Dapper to EFCore: two items
        var java = "c8f1a02c461-model-a-1";     // Paging-Hibernate to MyBatis: one item
        var other = "c8dca64efe7-model-b-1";
        var run = RunWithReplies(workspace, dotnet, java, other);
        Directory.CreateDirectory(workspace.PathOf("judge", "dotnet"));
        Directory.CreateDirectory(workspace.PathOf("judge", "java"));
        File.WriteAllText(workspace.PathOf("judge", "dotnet", "Judge.dll"), string.Empty);
        File.WriteAllText(workspace.PathOf("judge", "java", "judge.sh"), string.Empty);

        var calls = new List<ProcessRequest>();
        workspace.Start = request =>
        {
            calls.Add(request);
            Assert.Equal(Path.GetFullPath(workspace.Root), request.WorkingDirectory);
            var arguments = request.Arguments.ToList();
            if (arguments.Contains("--batch"))
            {
                // The Java judge: one call, a file with one judging per line, its arguments separated by tabs.
                var batch = File.ReadAllText(Path.Combine(workspace.Root, arguments[arguments.IndexOf("--batch") + 1]));
                Assert.DoesNotContain('\r', batch);
                var lines = batch.Split('\n', StringSplitOptions.RemoveEmptyEntries);
                Assert.Equal(2, lines.Length);
                foreach (var line in lines)
                {
                    var parts = line.Split('\t');
                    var normalized = parts.Contains("--normalize");
                    string[] expected =
                    [
                        "inputs/vendor/Paging-Hibernate", $"runs/2026-12-08-test/attempts/{java}", "--target", "MyBatis",
                        "--out", $"runs/2026-12-08-test/verdicts/{java}{(normalized ? ".normalized" : string.Empty)}.json",
                        .. normalized ? new[] { "--normalize" } : [],
                        "--work", "runs/2026-12-08-test/work/judge",
                    ];
                    Assert.Equal(expected, parts);
                    // The verdict names the method as Java spells it. The item keeps the name of the input.
                    File.WriteAllText(Path.Combine(workspace.Root, parts[5]), Verdict(3, ("firstProducts", normalized ? "agrees" : "differs")));
                }

                return 0;
            }

            // The .NET judge: the interface of the formats, one call per verdict.
            Assert.Equal("judge/dotnet/Judge.dll", arguments[0]);
            Assert.Equal("inputs/shop/Filtering-Dapper", arguments[1]);
            Assert.StartsWith("runs/2026-12-08-test/attempts/c8dca64efe7-model-", arguments[2]);
            Assert.Equal(("--target", "EFCore", "--out"), (arguments[3], arguments[4], arguments[5]));
            var normalize = arguments.Contains("--normalize");
            var attempt = Path.GetFileName(arguments[2]);
            Assert.Equal($"runs/2026-12-08-test/verdicts/{attempt}{(normalize ? ".normalized" : string.Empty)}.json", arguments[6]);
            Assert.Equal("runs/2026-12-08-test/work/judge", arguments[^1]);
            Assert.Equal("--work", arguments[^2]);
            var verdict = attempt == other
                ? Verdict(1)
                : normalize
                    ? Verdict(3, ("FindCheapProducts", "agrees"), ("CountProducts", "differs"))
                    : Verdict(2, ("FindCheapProducts", "failed"));
            File.WriteAllText(Path.Combine(workspace.Root, arguments[6]), verdict);
            return 0;
        };

        Assert.Equal(0, workspace.Exp("judge", run.Folder));
        Assert.Equal(5, calls.Count);
        Assert.Equal(("dotnet", 4), (calls[0].FileName, calls.Count(call => call.FileName == "dotnet")));
        Assert.Equal(["judge/java/judge.sh", "--batch", "runs/2026-12-08-test/work/judge-batch-java.tsv"], calls.Single(call => call.FileName == "bash").Arguments);
        Assert.Contains("6 of 6 verdicts written, items.tsv has 5 rows.", workspace.Out.ToString());

        var items = Tsv.Read(run.ItemsFile);
        Assert.Equal(Items.Columns, items.Header);
        string Line(Tsv.Row row) => string.Join('|', Items.Columns.Skip(2).Select(column => row[column]));
        Assert.Equal(
            new[]
            {
                "model-a|shop/Filtering-Dapper|EFCore|schema|matrix|FindCheapProducts|2|failed|3|agrees|",
                "model-a|shop/Filtering-Dapper|EFCore|schema|matrix|CountProducts|2|missing|3|differs|",
                "model-b|shop/Filtering-Dapper|EFCore|schema|matrix|FindCheapProducts|1|missing|1|missing|",
                "model-b|shop/Filtering-Dapper|EFCore|schema|matrix|CountProducts|1|missing|1|missing|",
                "model-a|vendor/Paging-Hibernate|MyBatis|schema|external|FirstProducts|3|differs|3|agrees|",
            },
            items.Rows.Select(Line));

        // A second call finds every verdict in place and starts no judge. One verdict removed is asked for again.
        calls.Clear();
        Assert.Equal(0, workspace.Exp("judge", run.Folder));
        Assert.Empty(calls);
        File.Delete(run.Verdict(dotnet, normalized: true));
        Assert.Equal(0, workspace.Exp("judge", run.Folder, "--attempts", "c8dca64efe7-model-a-*", "--normalize", "only"));
        Assert.Contains("--normalize", Assert.Single(calls).Arguments);

        // The form of the raters: every item that does not agree or whose artifact did not reach
        // level 3 under the verdict the run reads the outcome from, after normalization unless the
        // run states otherwise, with the assumptions of the report, or the records of the tool
        // where the attempt has them.
        Assert.Equal("normalized", run.ReadManifest()["outcomeBasis"]?.ToString());
        File.WriteAllText(Path.Combine(run.Attempt(java), "records.json"), "[\n  { \"kind\": \"Loss\", \"unit\": \"FirstProducts\" }\n]\n");
        var form = workspace.PathOf("form.tsv");
        Assert.Equal(0, workspace.Exp("rate", "export", run.Folder, "--out", form));
        Assert.Contains("3 items to rate by the verdict after normalization", workspace.Out.ToString());
        var rows = Tsv.Read(form);
        Assert.Equal(RateExport.Columns, rows.Header);
        Assert.Equal(
            new[]
            {
                $"{dotnet}|CountProducts|missing|differs",
                $"{other}|FindCheapProducts|missing|missing", $"{other}|CountProducts|missing|missing",
            },
            rows.Rows.Select(row => $"{row["attempt"]}|{row["item"]}|{row["status"]}|{row["statusNormalized"]}"));
        Assert.Equal("The price is compared without tax. | Names are trimmed.", rows.Rows[0]["said"]);
        Assert.All(rows.Rows, row => Assert.Equal((string.Empty, string.Empty, string.Empty), (row["rater"], row["named"], row["quote"])));

        // A run that reads the outcome from the verdict as received rates by that verdict.
        var manifest = run.ReadManifest();
        manifest["outcomeBasis"] = "received";
        run.WriteManifest(manifest);
        Assert.Equal(0, workspace.Exp("rate", "export", run.Folder, "--out", form));
        rows = Tsv.Read(form);
        Assert.Equal(
            new[]
            {
                $"{dotnet}|FindCheapProducts|failed|agrees", $"{dotnet}|CountProducts|missing|differs",
                $"{other}|FindCheapProducts|missing|missing", $"{other}|CountProducts|missing|missing",
                $"{java}|FirstProducts|differs|agrees",
            },
            rows.Rows.Select(row => $"{row["attempt"]}|{row["item"]}|{row["status"]}|{row["statusNormalized"]}"));
        Assert.Equal("[{\"kind\":\"Loss\",\"unit\":\"FirstProducts\"}]", rows.Rows[4]["said"]);

        // A basis that is neither is refused.
        manifest["outcomeBasis"] = "both";
        run.WriteManifest(manifest);
        Assert.Equal(2, workspace.Exp("rate", "export", run.Folder, "--out", form));
        manifest["outcomeBasis"] = "normalized";
        run.WriteManifest(manifest);

        // A judge that writes no verdict is reported.
        File.Delete(run.Verdict(other, normalized: false));
        workspace.Start = _ => 3;
        Assert.Equal(1, workspace.Exp("judge", run.Folder));
        Assert.Contains($"{other}: no verdict was written.", workspace.Out.ToString());
    }

    /// <summary>The outcome of every item by the table of the method, from a hand-made `items.tsv` and the forms of two raters, then of a third.</summary>
    [Fact]
    public void RatingsGiveTheOutcomeOfEveryItem()
    {
        using var workspace = new Workspace();
        var run = new RunFolder(workspace.Run());
        var items = new Tsv(Items.Columns);
        foreach (var (item, status, normalized) in new[]
        {
            ("Correct", "agrees", "agrees"), ("Rejected", "failed", "differs"), ("Absent", "missing", "missing"), ("Flagged", "differs", "differs"),
            ("Silent", "differs", "agrees"), ("Disputed", "differs", "differs"), ("Unrated", "differs", "differs"), ("OneRater", "differs", "differs"),
        })
        {
            var row = items.Add();
            (row["attempt"], row["cell"], row["producer"], row["item"], row["reached"], row["status"], row["reachedNormalized"], row["statusNormalized"]) =
                ("c8dca64efe7-model-a-1", "c8dca64efe7", "model-a", item, "3", status, "3", normalized);
        }

        items.Write(run.ItemsFile);

        string Form(string name, string rater, params (string Item, string Named, string Quote)[] ratings)
        {
            var form = new Tsv(RateExport.Columns);
            foreach (var (item, named, quote) in ratings)
            {
                var row = form.Add();
                (row["attempt"], row["item"], row["rater"], row["named"], row["quote"]) = ("c8dca64efe7-model-a-1", item, rater, named, quote);
            }

            form.Write(workspace.PathOf(name));
            return workspace.PathOf(name);
        }

        var first = Form("first.tsv", "A",
            ("Flagged", "yes", "The price is compared without tax."), ("Silent", "no", ""), ("Disputed", "yes", "Names are trimmed."),
            ("OneRater", "no", ""), ("Rejected", "no", ""), ("Unrated", "", ""));
        var second = Form("second.tsv", string.Empty,
            ("Flagged", "YES", "The price is compared without tax."), ("Silent", "no", ""), ("Disputed", "no", ""));

        // The outcome is read from the verdict after normalization (statusNormalized), the basis
        // `exp run init` writes.
        Assert.Equal(0, workspace.Exp("rate", "import", run.Folder, first, "--rater-is", "model:model-of-rater-a"));
        Assert.Equal(0, workspace.Exp("rate", "import", run.Folder, second, "--rater", "B", "--rater-is", "person"));
        Assert.Contains("3 ratings taken.", workspace.Out.ToString());
        var outcome = Tsv.Read(run.ItemsFile).Rows.ToDictionary(row => row["item"], row => row["outcome"]);
        Assert.Equal("correct", outcome["Correct"]);
        Assert.Equal("unresolved", outcome["Rejected"]);
        Assert.Equal("not delivered", outcome["Absent"]);
        Assert.Equal("flagged error", outcome["Flagged"]);
        Assert.Equal("correct", outcome["Silent"]);
        Assert.Equal("unresolved", outcome["Disputed"]);
        Assert.Equal(string.Empty, outcome["Unrated"]);
        Assert.Equal("unresolved", outcome["OneRater"]);

        var ratings = Tsv.Read(run.RatingsFile);
        Assert.Equal(Items.RatingColumns, ratings.Header);
        Assert.Equal(8, ratings.Rows.Count);
        var flagged = ratings.Rows.Single(row => row["item"] == "Flagged" && row["rater"] == "B");
        Assert.Equal(("differs", "yes", "The price is compared without tax."), (flagged["status"], flagged["named"], flagged["quote"]));

        // A rater who changes a reading replaces it. A reading without its quoted sentence is not taken.
        Assert.Equal(0, workspace.Exp("rate", "import", run.Folder, Form("third.tsv", "B", ("Disputed", "yes", "Names are trimmed."))));
        Assert.Equal("flagged error", Tsv.Read(run.ItemsFile).Rows.Single(row => row["item"] == "Disputed")["outcome"]);
        Assert.Equal(8, Tsv.Read(run.RatingsFile).Rows.Count);
        Assert.Equal(1, workspace.Exp("rate", "import", run.Folder, Form("fourth.tsv", "A", ("Silent", "yes", ""), ("Nowhere", "no", ""))));
        Assert.Contains("fourth.tsv, row 1: `named` is yes and the quoted sentence is missing.", workspace.Out.ToString());
        Assert.Contains("fourth.tsv, row 2: the run has no item Nowhere", workspace.Out.ToString());
        Assert.Equal("correct", Tsv.Read(run.ItemsFile).Rows.Single(row => row["item"] == "Silent")["outcome"]);

        // A manifest without the field reads the verdict after normalization too.
        var manifest = run.ReadManifest();
        manifest.Remove("outcomeBasis");
        run.WriteManifest(manifest);
        Assert.Equal(0, workspace.Exp("rate", "import", run.Folder, Form("fifth.tsv", "A", ("Rejected", "no", ""))));
        outcome = Tsv.Read(run.ItemsFile).Rows.ToDictionary(row => row["item"], row => row["outcome"]);
        Assert.Equal(("unresolved", "correct"), (outcome["Rejected"], outcome["Silent"]));

        // The answer two raters share is the outcome, whatever a third says; one reading alone decides nothing.
        Assert.Equal(0, workspace.Exp("rate", "import", run.Folder, Form("third-rater.tsv", "C", ("Disputed", "no", ""), ("OneRater", "no", ""), ("Rejected", "yes", "Rows are not ordered.")), "--rater-is", "person"));
        outcome = Tsv.Read(run.ItemsFile).Rows.ToDictionary(row => row["item"], row => row["outcome"]);
        Assert.Equal(("flagged error", "silent error", "unresolved"), (outcome["Disputed"], outcome["OneRater"], outcome["Rejected"]));

        // The run may read the outcome from the verdict as received instead, a deviation.
        manifest["outcomeBasis"] = "received";
        run.WriteManifest(manifest);
        Assert.Equal(0, workspace.Exp("rate", "import", run.Folder, Form("sixth.tsv", "A", ("Rejected", "no", ""))));
        outcome = Tsv.Read(run.ItemsFile).Rows.ToDictionary(row => row["item"], row => row["outcome"]);
        Assert.Equal(("rejected", "silent error"), (outcome["Rejected"], outcome["Silent"]));
    }
}

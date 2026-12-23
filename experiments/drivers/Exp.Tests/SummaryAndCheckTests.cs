using Experiments.Drivers;

namespace Experiments.Drivers.Tests;

public class SummaryAndCheckTests
{
    /// <summary>
    /// A hand-made run: two cells of `matrix` under `schema` (A, B), the first also under
    /// `no-schema` (A2), one cell of `external` (C). Two producers, two attempts per cell.
    /// Every number asserted below was worked out by hand from these rows.
    /// </summary>
    [Fact]
    public void SummaryCountsWhatTheLedgerAndTheItemsHold()
    {
        using var workspace = new Workspace();
        var folder = workspace.PathOf("runs", "2026-12-08-hand");
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "run.json"),
            """{ "protocol": "test", "commit": "0123abc", "treeClean": true, "templates": { "schema": "schema-1", "no-schema": "no-schema-1" }, "seed": 5, "producers": ["model-a", "model-b"], "sites": [], "environment": [], "deviations": [] }""");
        var run = new RunFolder(folder);

        var a = new Cell(Cell.IdOf("s/I1", "EFCore", "schema"), "s/I1", "EFCore", "schema", "matrix", "k|dotnet>dotnet|c");
        var b = new Cell(Cell.IdOf("s/I2", "Hibernate", "schema"), "s/I2", "Hibernate", "schema", "matrix", "k|dotnet>java|d");
        var a2 = new Cell(Cell.IdOf("s/I1", "EFCore", "no-schema"), "s/I1", "EFCore", "no-schema", "matrix", "k|dotnet>dotnet|c");
        var c = new Cell(Cell.IdOf("v/J1", "MyBatis", "schema"), "v/J1", "MyBatis", "schema", "external", "k|java>java|c");
        Cell.Table([a, b, a2, c]).Write(run.CellsFile);

        var ledger = new Tsv(Ledger.Columns);
        void Attempt(Cell cell, string producer, int n, string status, string seconds = "", string cost = "", string basis = "", string tokensIn = "", string tokensOut = "", string first = "")
        {
            var row = ledger.Add();
            row["attempt"] = Ledger.AttemptId(cell.Id, producer, n);
            (row["cell"], row["n"], row["producer"], row["status"]) = (cell.Id, n.ToString(), producer, status);
            row["channel"] = status.Length == 0 ? string.Empty : producer == "model-a" ? "api" : "local";
            (row["seconds"], row["costUsd"], row["costBasis"], row["tokensIn"], row["tokensOut"], row["secondsToFirstToken"]) = (seconds, cost, basis, tokensIn, tokensOut, first);
        }

        Attempt(a, "model-a", 1, "ok", "10", "0.10", "list price", "1000", "200", "1.5");
        Attempt(a, "model-a", 2, "ok", "20", "0.10", "list price", "1000", "300");
        Attempt(a, "model-b", 1, "ok", "5", "0.01", "machine");
        Attempt(a, "model-b", 2, "truncated", "7", "0.01", "machine");
        Attempt(b, "model-a", 1, "ok", "30", "0.10", "list price");
        Attempt(b, "model-a", 2, "refused", "40", "0.10", "list price");
        Attempt(b, "model-b", 1, "failed");
        Attempt(b, "model-b", 2, string.Empty);
        Attempt(a2, "model-a", 1, "ok", "12", "0.10", "list price");
        Attempt(c, "model-a", 1, "ok", "50", "0.20", "list price");
        // One attempt was made again after a failed request. What that request cost stands at the head of its note.
        ledger.Rows[4]["note"] = "earlier requests: 1 failed, 0 refused, 0 interrupted, tokensIn 500, tokensOut 0, costUsd 0.05; repeated";
        ledger.Write(run.LedgerFile);

        var items = new Tsv(Items.Columns);
        void Item(Cell cell, string producer, int n, string item, int reached, string status, int reachedNormalized, string statusNormalized, string outcome = "")
        {
            var row = items.Add();
            (row["attempt"], row["cell"], row["producer"], row["input"], row["target"], row["variant"], row["population"]) =
                (Ledger.AttemptId(cell.Id, producer, n), cell.Id, producer, cell.Input, cell.Target, cell.Variant, cell.Population);
            (row["item"], row["reached"], row["status"], row["reachedNormalized"], row["statusNormalized"], row["outcome"]) =
                (item, reached.ToString(), status, reachedNormalized.ToString(), statusNormalized, outcome);
        }

        Item(a, "model-a", 1, "X", 3, "agrees", 3, "agrees", "correct");
        Item(a, "model-a", 1, "Y", 3, "differs", 3, "differs", "silent error");
        Item(a, "model-a", 2, "X", 3, "agrees", 3, "agrees", "correct");
        Item(a, "model-a", 2, "Y", 3, "agrees", 3, "agrees", "correct");
        Item(a, "model-b", 1, "X", 2, "failed", 3, "agrees", "correct");
        Item(a, "model-b", 1, "Y", 2, "failed", 3, "differs", "rejected");
        Item(a, "model-b", 2, "X", 0, "missing", 0, "missing", "not delivered");
        Item(a, "model-b", 2, "Y", 0, "missing", 0, "missing", "not delivered");
        Item(b, "model-a", 1, "X", 3, "agrees", 3, "agrees", "correct");
        Item(b, "model-a", 1, "Y", 3, "agrees", 3, "agrees", "correct");
        Item(a2, "model-a", 1, "X", 3, "differs", 3, "differs");
        Item(a2, "model-a", 1, "Y", 3, "differs", 3, "differs");
        Item(c, "model-a", 1, string.Empty, 1, string.Empty, 1, string.Empty);
        items.Write(run.ItemsFile);

        File.WriteAllText(run.TimingsFile, $"cell\tcoldSeconds\twarmSeconds\tnote\n{a.Id}\t1.0\t0.2\tx\n{b.Id}\t3.0\t0.4\t\n{c.Id}\t9\t0.9\t\n");

        Assert.Equal(0, workspace.Exp("summary", run.Folder));
        var summary = File.ReadAllText(run.SummaryFile);
        var matrixSchema = Section(summary, "## Population `matrix`, variant `schema`");
        var external = Section(summary, "## Population `external`, variant `schema`");
        Assert.Contains("## Population `matrix`, variant `no-schema`", summary);

        // Attempts: what was made, what was judged, and the cells a producer has no reply for.
        Assert.Contains("| `model-a` | 4 | 3 | 0 | 1 | 0 | 0 | 3 | 3 | none |", matrixSchema);
        Assert.Contains($"| `model-b` | 4 | 1 | 1 | 0 | 1 | 1 | 2 | 2 | 1: {b.Id} |", matrixSchema);

        // Correctness as received, per attempt and best of n, each share with its count and denominator.
        var received = Section(matrixSchema, "### Correctness, verdict as received");
        Assert.Contains("| `model-a` | attempts whose highest level is 0 (unreadable) | 0/3 (0.0 %) | 0.0 to 0.0 % | 2 | 2 |", received);
        Assert.Contains("| `model-a` | attempts whose highest level is 3 (accepted) | 3/3 (100.0 %) |", received);
        Assert.Contains("| `model-a` | attempts whose every item agrees | 2/3 (66.7 %) |", received);
        Assert.Contains("| `model-a` | items that agree, per attempt | 5/6 (83.3 %) | 75.0 to 100.0 % | 2 | 2 |", received);
        // Best of n stands over the cells where the producer has every attempt judged: cell B has a refused attempt of model-a.
        Assert.Contains("| `model-a` | cells that reached level 3, best of n | 1/1 (100.0 %) | none | 1 of 2, with every attempt | 1 |", received);
        Assert.Contains("| `model-a` | cells whose every item agrees, best of n | 1/1 (100.0 %) |", received);
        Assert.Contains("| `model-a` | items that agree, best of n | 2/2 (100.0 %) |", received);
        Assert.Contains("| `model-b` | attempts whose highest level is 0 (unreadable) | 1/2 (50.0 %) |", received);
        Assert.Contains("| `model-b` | attempts whose highest level is 2 (compiled) | 1/2 (50.0 %) |", received);
        Assert.Contains("| `model-b` | items that agree, per attempt | 0/4 (0.0 %) | none | 1 | 1 |", received);
        Assert.Contains("Over the 1 cells every producer has a verdict for (as received); a figure best of n over those of them where the producer has every attempt:", received);
        Assert.Contains("| `model-a` | items that agree, per attempt | 3/4 (75.0 %) | none | 1 | 1 |", received);

        // The second verdict of the same artifacts, after normalization.
        var normalized = Section(matrixSchema, "### Correctness, verdict normalized");
        Assert.Contains("| `model-b` | attempts whose highest level is 3 (accepted) | 1/2 (50.0 %) |", normalized);
        Assert.Contains("| `model-b` | items that agree, per attempt | 1/4 (25.0 %) |", normalized);
        Assert.Contains("| `model-b` | items that agree, best of n | 1/2 (50.0 %) |", normalized);

        // The difference between the producers over the cell both have, and between the variants of one producer.
        Assert.Contains("| `model-a` minus `model-b` | as received | items that agree, per attempt | 1 | 1 | 3/4 (75.0 %) | 0/4 (0.0 %) | +75.0 pp | none |", matrixSchema);
        Assert.Contains("| `model-a` minus `model-b` | normalized | items that agree, per attempt | 1 | 1 | 3/4 (75.0 %) | 1/4 (25.0 %) | +50.0 pp |", matrixSchema);
        Assert.Contains("| `model-a`, `schema` minus `no-schema` | as received | items that agree, per attempt | 1 | 1 | 3/4 (75.0 %) | 0/2 (0.0 %) | +75.0 pp |", summary);

        // Outcomes, time and cost.
        Assert.Contains("| `model-a` | 5/6 (83.3 %) | 0/6 (0.0 %) | 0/6 (0.0 %) | 0/6 (0.0 %) | 1/6 (16.7 %) | 0/6 (0.0 %) | 0/6 (0.0 %) |", matrixSchema);
        Assert.Contains("| `model-b` | 1/4 (25.0 %) | 2/4 (50.0 %) | 1/4 (25.0 %) |", matrixSchema);
        Assert.Contains("| `model-a` | api | all | 3 | 3 | 20.0 | 15.0 | 25.0 | 60.0 | 1.5 (of 1) |", matrixSchema);
        Assert.Contains("| `model-a` | api | first of a cell | 2 | 2 | 20.0 | 15.0 | 25.0 | 40.0 | 1.5 (of 1) |", matrixSchema);
        Assert.Contains("| `model-a` | api | later of a cell | 1 | 1 | 20.0 | 20.0 | 20.0 | 20.0 | |", matrixSchema);
        Assert.Contains("| `model-b` | local | all | 2 | 2 | 6.0 | 5.5 | 6.5 | 12.0 | |", matrixSchema);
        // Two rows of model-a record no tokens: they are counted as unknown, beside the sums.
        Assert.Contains("| `model-a` | api | list price | 5 | 2 | 2500 (of 3) | 500 (of 2) | | | | 0.4500 (of 4) | 0.2250 (0.4500/2 cells) | 0.0750 (0.4500/6 items) | 0.0900 (0.4500/5 correct items as received) | 0.0900 (0.4500/5 correct items normalized) |", matrixSchema);
        Assert.Contains("| `model-b` | local | machine | 2 | 2 | | | | | | 0.0200 (of 2) | 0.0200 (0.0200/1 cells) | 0.0050 (0.0200/4 items) | none (0 correct items as received) | 0.0200 (0.0200/1 correct items normalized) |", matrixSchema);
        Assert.Contains("| `model-b` | local | none | 1 | 1 | | | | | | | | | | |", matrixSchema);
        Assert.Contains("| `coldSeconds` | 2 | 2 | 2 | 1.5 | 2.5 | 4 |", matrixSchema);
        Assert.DoesNotContain("`note`", matrixSchema);

        // Populations are never pooled: the cell of `external` has a section and numbers of its own.
        Assert.Contains("| `model-a` | attempts whose highest level is 1 (read) | 1/1 (100.0 %) |", external);
        Assert.Contains("| `model-a` | items that agree, per attempt | 0/0 | none | 1 | 1 |", external);
        Assert.Contains("| `model-a` | api | list price | 1 | 1 | | | | | | 0.2000 (of 1) | 0.2000 (0.2000/1 cells) | none (0 items) | none (0 correct items as received) | none (0 correct items normalized) |", external);
        Assert.Contains("| `coldSeconds` | 1 | 1 | 9 | 9 | 9 | 9 |", external);
        Assert.DoesNotContain("model-b` | items", external);

        // The header names the run, not the machine it was written on.
        var header = summary[..summary.IndexOf("\n## ", StringComparison.Ordinal)];
        Assert.StartsWith("# Summary of 2026-12-08-hand\n", header);
        Assert.Contains("| Commit | 0123abc, clean tree |", header);
        Assert.Contains("2000 resamples of clusters of cells, seed `5`", header);
        Assert.DoesNotContain(workspace.Root, summary);
        Assert.DoesNotContain(Path.GetTempPath().TrimEnd('\\', '/'), summary);
        Assert.DoesNotContain(Environment.MachineName, header, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(Environment.UserName, header, StringComparison.OrdinalIgnoreCase);

        // The same run gives the same summary.
        Assert.Equal(0, workspace.Exp("summary", run.Folder));
        Assert.Equal(summary, File.ReadAllText(run.SummaryFile));
    }

    /// <summary>
    /// The cost of a conversion by the tool is a few millionths of a dollar, and its query methods
    /// are bare as received: the cost keeps three significant digits, and the cost per correct
    /// item is given after normalization too.
    /// </summary>
    [Fact]
    public void SummaryWritesTheSmallCostOfTheToolAndItsCostPerCorrectItemNormalized()
    {
        using var workspace = new Workspace();
        var folder = workspace.PathOf("runs", "2026-12-16-tool");
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "run.json"),
            """{ "protocol": "test", "commit": "0123abc", "treeClean": true, "templates": { "schema": "schema-1" }, "seed": 5, "producers": ["tool"], "sites": [], "environment": [], "deviations": [] }""");
        var run = new RunFolder(folder);
        var cell = new Cell(Cell.IdOf("s/I1", "EFCore", "schema"), "s/I1", "EFCore", "schema", "matrix", "k|dotnet>dotnet|c");
        Cell.Table([cell]).Write(run.CellsFile);

        var ledger = new Tsv(Ledger.Columns);
        var row = ledger.Add();
        row["attempt"] = Ledger.AttemptId(cell.Id, "tool", 1);
        (row["cell"], row["n"], row["producer"], row["status"], row["channel"]) = (cell.Id, "1", "tool", "ok", "tool");
        (row["seconds"], row["costUsd"], row["costBasis"]) = ("1.958", "0.000015233783", "machine");
        ledger.Write(run.LedgerFile);

        var items = new Tsv(Items.Columns);
        foreach (var (item, statusNormalized) in new[] { ("X", "agrees"), ("Y", "differs") })
        {
            var line = items.Add();
            (line["attempt"], line["cell"], line["producer"], line["input"], line["target"], line["variant"], line["population"]) =
                (row["attempt"], cell.Id, "tool", cell.Input, cell.Target, cell.Variant, cell.Population);
            (line["item"], line["reached"], line["status"], line["reachedNormalized"], line["statusNormalized"]) = (item, "0", "failed", "3", statusNormalized);
        }

        items.Write(run.ItemsFile);

        Assert.Equal(0, workspace.Exp("summary", run.Folder));
        Assert.Contains(
            "| `tool` | tool | machine | 1 | n/a | | | | | | 0.0000152 (of 1) | 0.0000152 (0.0000152/1 cells) | 0.00000762 (0.0000152/2 items) | none (0 correct items as received) | 0.0000152 (0.0000152/1 correct items normalized) |",
            File.ReadAllText(run.SummaryFile));
    }

    /// <summary>The text from a heading to the next heading of the same or a higher level.</summary>
    private static string Section(string text, string heading)
    {
        var start = text.IndexOf(heading + "\n", StringComparison.Ordinal);
        Assert.True(start >= 0, $"The summary has no section '{heading}'.");
        var level = heading.TakeWhile(character => character == '#').Count();
        var end = text.Length;
        for (var depth = level; depth >= 2; depth--)
        {
            var next = text.IndexOf("\n" + new string('#', depth) + " ", start + heading.Length, StringComparison.Ordinal);
            if (next >= 0)
            {
                end = Math.Min(end, next);
            }
        }

        return text[start..end];
    }

    [Fact]
    public void PrivacyCheckNamesFileLineAndKindAndNeverTheValue()
    {
        using var workspace = new Workspace();
        var folder = workspace.PathOf("checked");
        Directory.CreateDirectory(Path.Combine(folder, "sub"));
        Directory.CreateDirectory(Path.Combine(folder, "bin"));
        var address = "jane.roe" + "@" + "mail.somewhere.net";
        var key = "sk-" + new string('a', 12) + "B3" + new string('z', 12);
        var bearer = "Bearer " + "eyJhbGciOiJIUzI1NiJ9.e30.abcdefghijk";
        var windows = "C:" + @"\Users\" + @"jane\project\run.json";
        var unix = "/" + "home/" + "jane/project";
        var mac = "/" + "Users/" + "jane/project";
        File.WriteAllText(Path.Combine(folder, "clean.md"),
            "A reply.\nContact: sample@example.com and a@b.example.org.\nThe `@Entity` annotation, the parameter @name, a version 1.2@3.\nA hash: " + new string('a', 64) + "\nhttps://example.com/Users and home/jane are no paths of a profile.\n");
        File.WriteAllText(Path.Combine(folder, "sub", "reply.md"),
            $"line one\r\nwritten by {address}\r\n\r\nkey {key}\r\nAuthorization: {bearer}\r\n\"apiKey\": \"{new string('Q', 40)}\"\r\n{windows}\r\ncd {unix}\r\nopen {mac}\r\n");
        File.WriteAllText(Path.Combine(folder, "host.txt"), $"measured on {Environment.MachineName.ToLowerInvariant()}\n");
        File.WriteAllBytes(Path.Combine(folder, "binary.dat"), [0, 1, 2, .. System.Text.Encoding.UTF8.GetBytes(address)]);
        File.WriteAllText(Path.Combine(folder, "bin", "skipped.txt"), address);

        // The work folder of a run and a folder a .gitignore names are not in git: they are not
        // read, and the check says so.
        Directory.CreateDirectory(Path.Combine(folder, "run", "work"));
        File.WriteAllText(Path.Combine(folder, "run", "work", "judge-batch-java.tsv"), windows + "\n");
        Directory.CreateDirectory(Path.Combine(folder, "selftest", "out"));
        File.WriteAllText(Path.Combine(folder, "selftest", ".gitignore"), "# output\nout/\n*.log\n");
        File.WriteAllText(Path.Combine(folder, "selftest", "out", "batch.err"), windows + "\n");

        Assert.Equal(1, workspace.Exp("check", folder));
        var output = workspace.Out.ToString();
        var lines = output.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
        Assert.Equal("Not read, because git does not hold them: run/work/, selftest/out/.", lines[^2]);
        lines.RemoveAt(lines.Count - 2);
        var expected = new List<string>
        {
            "sub/reply.md:2: e-mail address",
            "sub/reply.md:4: string that looks like a key",
            "sub/reply.md:5: string that looks like a key",
            "sub/reply.md:6: string that looks like a key",
            "sub/reply.md:7: absolute path of a user profile",
            "sub/reply.md:8: absolute path of a user profile",
            "sub/reply.md:9: absolute path of a user profile",
        };
        if (Environment.MachineName.Length >= 3)
        {
            expected.Insert(0, "host.txt:1: machine name");
        }

        Assert.Equal(expected, lines.Take(lines.Count - 1));
        Assert.Equal($"4 text files, {expected.Count} findings.", lines[^1]);
        foreach (var value in new[] { address, key, "eyJhbGci", windows, unix, mac, "jane" })
        {
            Assert.DoesNotContain(value, output);
        }

        // Without the findings the folder passes, and the allow-list can be another file.
        File.Delete(Path.Combine(folder, "sub", "reply.md"));
        File.Delete(Path.Combine(folder, "host.txt"));
        Directory.Delete(Path.Combine(folder, "run"), recursive: true);
        Directory.Delete(Path.Combine(folder, "selftest"), recursive: true);
        Assert.Equal(0, workspace.Exp("check", folder));
        Assert.Equal("1 text files, no finding.", workspace.Out.ToString().Trim());
        var allowed = workspace.PathOf("allowed.txt");
        File.WriteAllText(allowed, "# nothing but one address\nsample@example.com\n");
        Assert.Equal(1, workspace.Exp("check", folder, "--allowed-emails", allowed));
        Assert.Equal("clean.md:2: e-mail address", workspace.Out.ToString().Split('\n')[0].Trim());
    }
}

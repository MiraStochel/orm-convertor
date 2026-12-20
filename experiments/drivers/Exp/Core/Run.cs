using System.Text.Json.Nodes;

namespace Experiments.Drivers;

/// <summary>A cell: one input, one target, one variant.</summary>
internal sealed record Cell(string Id, string Input, string Target, string Variant, string Population, string Stratum)
{
    public static readonly string[] Columns = ["cell", "input", "target", "variant", "population", "stratum"];

    /// <summary>`c` and the first ten hexadecimal digits of the SHA-256 of `&lt;set&gt;/&lt;input&gt;|&lt;target&gt;|&lt;variant&gt;`.</summary>
    public static string IdOf(string input, string target, string variant) =>
        "c" + Text.Sha256(Text.Bytes($"{input}|{target}|{variant}"))[..10];

    public static List<Cell> Read(string path)
    {
        var table = Tsv.Read(path);
        foreach (var column in Columns.Where(column => !table.Has(column)))
        {
            throw new ExpException($"{path}: the column `{column}` is missing.");
        }

        var cells = new List<Cell>();
        foreach (var row in table.Rows)
        {
            var cell = new Cell(row["cell"], row["input"], row["target"], row["variant"], row["population"], row["stratum"]);
            if (cell.Id != IdOf(cell.Input, cell.Target, cell.Variant))
            {
                throw new ExpException($"{path}: the cell {cell.Id} is not the identifier of {cell.Input}|{cell.Target}|{cell.Variant}.");
            }

            if (cells.Any(known => known.Id == cell.Id))
            {
                throw new ExpException($"{path}: the cell {cell.Id} is listed twice.");
            }

            cells.Add(cell);
        }

        return cells;
    }

    public static Tsv Table(IEnumerable<Cell> cells)
    {
        var table = new Tsv(Columns);
        foreach (var cell in cells)
        {
            var row = table.Add();
            (row["cell"], row["input"], row["target"], row["variant"], row["population"], row["stratum"]) =
                (cell.Id, cell.Input, cell.Target, cell.Variant, cell.Population, cell.Stratum);
        }

        return table;
    }
}

/// <summary>The columns of the ledger and the values of `status`.</summary>
internal static class Ledger
{
    public static readonly string[] Columns =
    [
        "attempt", "cell", "prompt", "promptSha256", "n", "producer", "model", "version", "channel", "frontend", "site",
        "startedUtc", "seconds", "secondsToFirstToken", "tokensIn", "tokensOut", "tokensReasoning", "tokensCacheRead",
        "tokensCacheWrite", "costUsd", "costBasis", "status", "note",
    ];

    /// <summary>The columns filled when the ledger is written, before any attempt.</summary>
    public static readonly string[] PackageSide = ["attempt", "cell", "prompt", "promptSha256", "n", "producer"];

    /// <summary>The columns an operator or a driver fills and an import takes over.</summary>
    public static readonly string[] OperatorSide =
    [
        "model", "version", "channel", "frontend", "startedUtc", "seconds", "secondsToFirstToken", "tokensIn", "tokensOut",
        "tokensReasoning", "tokensCacheRead", "tokensCacheWrite", "costUsd", "costBasis", "note",
    ];

    public static readonly string[] Numeric =
    [
        "seconds", "secondsToFirstToken", "tokensIn", "tokensOut", "tokensReasoning", "tokensCacheRead", "tokensCacheWrite", "costUsd",
    ];

    public const string Ok = "ok";
    public const string Truncated = "truncated";
    public const string Refused = "refused";
    public const string Failed = "failed";

    public static string AttemptId(string cell, string producer, int n) => $"{cell}-{producer}-{n}";

    /// <summary>The value of `prompt`: the name of the file in `prompts/`. A value written with the folder is read too.</summary>
    public static string PromptFile(string value) =>
        value.StartsWith("prompts/", StringComparison.Ordinal) || value.StartsWith("prompts\\", StringComparison.Ordinal) ? value[8..] : value;

    /// <summary>A reply exists and is judged.</summary>
    public static bool HasReply(string status) => status is Ok or Truncated;

    /// <summary>The head of the note of a row that `exp repair` carried over from a first attempt: no request was made for it.</summary>
    public const string CarriedPrefix = "carried from ";

    public static bool Carried(Tsv.Row row) => row["note"].StartsWith(CarriedPrefix, StringComparison.Ordinal);

    /// <summary>
    /// The requests a row stands for: none for a row not made or carried, the number the note
    /// names for an attempt of the variant `tools` (`requests &lt;n&gt;`), one otherwise. The
    /// earlier requests at the head of the note are counted apart.
    /// </summary>
    public static int Requests(Tsv.Row row)
    {
        if (row["status"].Length == 0 || Carried(row))
        {
            return 0;
        }

        var match = System.Text.RegularExpressions.Regex.Match(row["note"], @"(?:^|; )requests (\d+)");
        return match.Success && int.TryParse(match.Groups[1].Value, out var requests) ? requests : 1;
    }
}

/// <summary>The folder of one run.</summary>
internal sealed class RunFolder
{
    public string Folder { get; }

    public RunFolder(string folder, bool mustExist = true)
    {
        Folder = Path.GetFullPath(folder);
        if (mustExist && !File.Exists(Manifest))
        {
            throw new ExpException($"{folder}: not the folder of a run, it holds no run.json.");
        }
    }

    public string Name => Path.GetFileName(Folder.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));

    public string Manifest => Path.Combine(Folder, "run.json");

    public string CellsFile => Path.Combine(Folder, "cells.tsv");

    public string LedgerFile => Path.Combine(Folder, "attempts.tsv");

    public string ItemsFile => Path.Combine(Folder, "items.tsv");

    public string RatingsFile => Path.Combine(Folder, "ratings.tsv");

    public string TimingsFile => Path.Combine(Folder, "timings.tsv");

    public string SummaryFile => Path.Combine(Folder, "summary.md");

    public string Prompts => Path.Combine(Folder, "prompts");

    public string Verdicts => Path.Combine(Folder, "verdicts");

    public string Work => Path.Combine(Folder, "work");

    public string Prompt(string cell) => Path.Combine(Prompts, cell + ".md");

    /// <summary>The prompt file a row of the ledger names: one per cell, or one per attempt for a repair round.</summary>
    public string PromptOf(Tsv.Row row) =>
        Path.Combine(Prompts, row["prompt"].Length > 0 ? Ledger.PromptFile(row["prompt"]) : row["cell"] + ".md");

    public string Attempt(string attempt) => Path.Combine(Folder, "attempts", attempt);

    public string Reply(string attempt) => Path.Combine(Attempt(attempt), "reply.md");

    public string Verdict(string attempt, bool normalized) =>
        Path.Combine(Verdicts, attempt + (normalized ? ".normalized.json" : ".json"));

    public JsonObject ReadManifest() => Text.ReadJsonObject(Manifest);

    public void WriteManifest(JsonObject manifest) => Text.WriteJson(Manifest, manifest);

    public List<Cell> Cells() => Cell.Read(CellsFile);

    public Tsv ReadLedger()
    {
        var ledger = Tsv.Read(LedgerFile);
        ledger.Ensure(Ledger.Columns);
        return ledger;
    }

    /// <summary>The template of each variant, as the manifest names it.</summary>
    public Dictionary<string, string> Templates(JsonObject manifest)
    {
        var templates = new Dictionary<string, string>(StringComparer.Ordinal);
        if (manifest["templates"] is JsonObject named)
        {
            foreach (var (variant, template) in named)
            {
                templates[variant] = template?.GetValue<string>() ?? string.Empty;
            }
        }

        return templates;
    }

    /// <summary>The first free number k of `refused-&lt;k&gt;.md` in the folder of an attempt.</summary>
    public int NextRefused(string attempt)
    {
        var number = 1;
        while (File.Exists(Path.Combine(Attempt(attempt), $"refused-{number}.md")))
        {
            number++;
        }

        return number;
    }
}

/// <summary>
/// The requests an attempt cost before the one its row records. A row that is made again keeps
/// them at the head of `note`, in one fixed form, so that a sum of tokens and cost loses none.
/// <see cref="Unknown"/> of them have no tokens and no cost on record (an interrupted request, a
/// failed one that reported no usage): the sums leave them out and are written empty where no
/// earlier request has a value, never as zero.
/// </summary>
internal sealed partial record Earlier(int Failed, int Refused, int Interrupted, long TokensIn, long TokensOut, decimal CostUsd, int Unknown = 0)
{
    [System.Text.RegularExpressions.GeneratedRegex(@"^earlier requests: (\d+) failed, (\d+) refused, (\d+) interrupted, tokensIn (\d*), tokensOut (\d*), costUsd ([0-9.]*)(?:, unknown (\d+))?(?:; )?")]
    private static partial System.Text.RegularExpressions.Regex Form();

    public int Requests => Failed + Refused + Interrupted;

    /// <summary>Whether any earlier request has tokens on record.</summary>
    public bool Known => Requests > Unknown;

    public override string ToString() =>
        $"earlier requests: {Failed} failed, {Refused} refused, {Interrupted} interrupted, "
        + (Known ? $"tokensIn {TokensIn}, tokensOut {TokensOut}, costUsd {CostUsd.ToString("0.############", System.Globalization.CultureInfo.InvariantCulture)}" : "tokensIn , tokensOut , costUsd ")
        + (Unknown > 0 ? $", unknown {Unknown}" : string.Empty);

    /// <summary>What the head of a note records, and the rest of the note.</summary>
    public static (Earlier Earlier, string Remainder) Read(string note)
    {
        var match = Form().Match(note);
        if (!match.Success)
        {
            return (new Earlier(0, 0, 0, 0, 0, 0m), note);
        }

        var invariant = System.Globalization.CultureInfo.InvariantCulture;
        var interrupted = int.Parse(match.Groups[3].Value, invariant);
        return (new Earlier(
            int.Parse(match.Groups[1].Value, invariant), int.Parse(match.Groups[2].Value, invariant), interrupted,
            match.Groups[4].Value.Length > 0 ? long.Parse(match.Groups[4].Value, invariant) : 0,
            match.Groups[5].Value.Length > 0 ? long.Parse(match.Groups[5].Value, invariant) : 0,
            match.Groups[6].Value.Length > 0 ? decimal.Parse(match.Groups[6].Value, invariant) : 0m,
            // A note written before the count was kept: an interrupted request never has tokens.
            match.Groups[7].Success ? int.Parse(match.Groups[7].Value, invariant) : interrupted),
            note[match.Length..]);
    }

    /// <summary>The earlier requests of a row with the refused request the row itself records added to them.</summary>
    public static Earlier WithRefused(Tsv.Row row)
    {
        var earlier = Read(row["note"]).Earlier with { Refused = Read(row["note"]).Earlier.Refused + 1 };
        return row["tokensIn"].Trim().Length == 0
            ? earlier with { Unknown = earlier.Unknown + 1 }
            : earlier with
            {
                TokensIn = earlier.TokensIn + (long)(Text.Number(row["tokensIn"]) ?? 0),
                TokensOut = earlier.TokensOut + (long)(Text.Number(row["tokensOut"]) ?? 0),
                CostUsd = earlier.CostUsd + (decimal)(Text.Number(row["costUsd"]) ?? 0),
            };
    }
}

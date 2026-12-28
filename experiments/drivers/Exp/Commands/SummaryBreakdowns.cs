using System.Text;
using System.Text.Json.Nodes;

namespace Experiments.Drivers;

/// <summary>The tables of `summary.md` that set the two verdicts side by side and take a result apart: by target, by role of an item, by cause; and the raters.</summary>
internal static partial class Summary
{
    /// <summary>What `input.json` says of an item: how its reference was obtained and whether it is a trap or a control.</summary>
    private sealed record ItemFacts(string Verified, string Role);

    private static readonly Measure CorrectAttempts = new("correct attempts", unit => (unit.Attempts.Count(attempt => attempt.Correct), unit.Attempts.Count));

    private const int MostCauses = 30;

    /// <summary>The first table of results: per producer, population and variant the figures of both verdicts beside each other.</summary>
    private static void Overview(StringBuilder md, string seed, List<Cell> cells, Tsv ledger, List<string> producers, Dictionary<string, Judged> judged, List<string> populations)
    {
        var lines = new StringBuilder();
        foreach (var population in populations)
        {
            foreach (var variant in cells.Where(cell => cell.Population == population).Select(cell => cell.Variant).Distinct(StringComparer.Ordinal))
            {
                var group = cells.Where(cell => cell.Population == population && cell.Variant == variant).ToList();
                var ids = group.Select(cell => cell.Id).ToHashSet(StringComparer.Ordinal);
                var rows = ledger.Rows.Where(row => ids.Contains(row["cell"])).ToList();
                foreach (var producer in producers)
                {
                    var received = Units(group, rows, producer, Received, judged);
                    var normalized = Units(group, rows, producer, Normalized, judged);
                    if (received.Count + normalized.Count == 0)
                    {
                        continue;
                    }

                    string Figure(List<Unit> units, Measure measure, string kind, bool interval)
                    {
                        var (count, of) = Total(units, measure);
                        return Share(count, of) + (interval ? $" [{Percent(Interval(units, measure, $"{seed}|{population}|{variant}|{producer}|{kind}"))}]" : string.Empty);
                    }

                    var known = normalized.Count >= received.Count ? normalized : received;
                    lines.Append($"| `{population}` | `{variant}` | `{producer}` | {known.Count} | {Clusters(known)} ");
                    lines.Append($"| {Figure(received, CorrectAttempts, Received, interval: true)} | {Figure(normalized, CorrectAttempts, Normalized, interval: true)} ");
                    lines.Append($"| {Figure(received, ItemsPerAttempt, Received, interval: false)} | {Figure(normalized, ItemsPerAttempt, Normalized, interval: false)} |\n");
                }
            }
        }

        if (lines.Length == 0)
        {
            return;
        }

        md.Append("## Results at a glance\n\nPer attempt, as received and after normalization beside each other. An attempt is correct when every item agrees with its reference rows (for an input without items, when the framework accepted the mapping). In brackets the 95 % interval over clusters. Populations are never pooled.\n\n");
        md.Append("| Population | Variant | Producer | Cells | Clusters | Correct attempts, as received | Correct attempts, normalized | Items that agree, as received | Items that agree, normalized |\n|---|---|---|---|---|---|---|---|---|\n");
        md.Append(lines).Append('\n');
    }

    /// <summary>
    /// Per producer, population and variant: the classes and queries of the source the replies deliver,
    /// and the correct attempts that deliver all of them, after normalization (METHODOLOGY 6.6).
    /// </summary>
    private static void DeliveredTable(StringBuilder md, RunFolder run, List<Cell> cells, Tsv ledger, List<string> producers, Dictionary<string, Judged> judged, List<string> populations, string? inputsRoot)
    {
        if (inputsRoot is null)
        {
            return;
        }

        var sources = cells.Select(cell => cell.Input).Distinct(StringComparer.Ordinal)
            .ToDictionary(input => input, input => SourceUnits.Of(Path.Combine(inputsRoot, input)), StringComparer.Ordinal);
        var lines = new StringBuilder();
        foreach (var producer in producers)
        {
            foreach (var population in populations)
            {
                foreach (var variant in cells.Where(cell => cell.Population == population).Select(cell => cell.Variant).Distinct(StringComparer.Ordinal))
                {
                    var group = cells.Where(cell => cell.Population == population && cell.Variant == variant).ToDictionary(cell => cell.Id, StringComparer.Ordinal);
                    var attempts = new List<(Delivered Delivered, bool Correct)>();
                    foreach (var row in ledger.Rows.Where(row => row["producer"] == producer && group.ContainsKey(row["cell"])))
                    {
                        if (judged.TryGetValue(row["attempt"], out var entry) && entry.ReachedNormalized is { } reached
                            && sources[group[row["cell"]].Input] is { } source && File.Exists(run.Reply(row["attempt"])))
                        {
                            var delivered = Delivered.Of(source, Reply.Parse(Text.Read(run.Reply(row["attempt"]))), [.. entry.Items.Select(item => (item.Item, item.StatusNormalized))]);
                            attempts.Add((delivered, new View(reached, [.. entry.Items.Select(item => (item.Item, item.StatusNormalized == Items.Agrees))]).Correct));
                        }
                    }

                    if (attempts.Count == 0)
                    {
                        continue;
                    }

                    lines.Append($"| `{producer}` | `{population}` | `{variant}` ");
                    lines.Append($"| {Share(attempts.Sum(attempt => attempt.Delivered.Classes), attempts.Sum(attempt => attempt.Delivered.ClassesOf))} ");
                    lines.Append($"| {Share(attempts.Sum(attempt => attempt.Delivered.Queries), attempts.Sum(attempt => attempt.Delivered.QueriesOf))} ");
                    lines.Append($"| {Share(attempts.Count(attempt => attempt.Correct), attempts.Count)} | {Share(attempts.Count(attempt => attempt.Correct && attempt.Delivered.Complete), attempts.Count)} |\n");
                }
            }
        }

        if (lines.Length == 0)
        {
            return;
        }

        md.Append("## Correct and complete\n\nHow much of the source the replies deliver (METHODOLOGY 6.6), after normalization. An attempt is complete when no mapped class and no query of the source is missing. More is better in every column. Delivered is not right: the count reads names and files.\n\n");
        md.Append("| Producer | Population | Variant | Classes delivered | Queries delivered | Correct attempts | Correct and complete attempts |\n|---|---|---|---|---|---|---|\n");
        md.Append(lines).Append('\n');
    }

    /// <summary>Level 4 apart by the target framework, under both verdicts.</summary>
    private static void ByTarget(StringBuilder md, List<Cell> group, List<Tsv.Row> rows, List<string> producers, Dictionary<string, Judged> judged)
    {
        var lines = new StringBuilder();
        foreach (var producer in producers)
        {
            foreach (var target in group.GroupBy(cell => cell.Target, StringComparer.Ordinal).OrderBy(byTarget => byTarget.Key, StringComparer.Ordinal))
            {
                var received = Units(target, rows, producer, Received, judged);
                var normalized = Units(target, rows, producer, Normalized, judged);
                if (received.Count + normalized.Count == 0)
                {
                    continue;
                }

                string Figure(List<Unit> units, Measure measure) => Total(units, measure) is var (count, of) ? Share(count, of) : string.Empty;
                lines.Append($"| `{producer}` | {target.Key} | {Math.Max(received.Count, normalized.Count)} | {Figure(received, CorrectAttempts)} | {Figure(normalized, CorrectAttempts)} | {Figure(received, ItemsPerAttempt)} | {Figure(normalized, ItemsPerAttempt)} |\n");
            }
        }

        if (lines.Length == 0)
        {
            return;
        }

        md.Append("\n### Level 4 by target\n\nPer attempt. The cells of two targets are of different inputs where the draw or the input leaves one out, so a row describes a target and does not rank targets.\n\n");
        md.Append("| Producer | Target | Cells | Correct attempts, as received | Correct attempts, normalized | Items that agree, as received | Items that agree, normalized |\n|---|---|---|---|---|---|---|\n");
        md.Append(lines);
    }

    /// <summary>In a population with roles, the items made to fail and those made to succeed, apart.</summary>
    private static void ByRole(StringBuilder md, string population, List<Cell> group, List<Tsv.Row> rows, List<string> producers, Dictionary<string, Judged> judged, Dictionary<string, Dictionary<string, ItemFacts>> facts)
    {
        if (!Inputs.WithRoles.Contains(population))
        {
            return;
        }

        var input = group.ToDictionary(cell => cell.Id, cell => cell.Input, StringComparer.Ordinal);
        var lines = new StringBuilder();
        foreach (var producer in producers)
        {
            var results = rows.Where(row => row["producer"] == producer)
                .SelectMany(row => (judged.GetValueOrDefault(row["attempt"])?.Items ?? []).Select(item => (item.Status, item.StatusNormalized, Role: facts.GetValueOrDefault(input[row["cell"]])?.GetValueOrDefault(item.Item)?.Role ?? string.Empty)))
                .ToList();
            foreach (var role in Inputs.Roles.Append(string.Empty))
            {
                var own = results.Where(result => result.Role == role).ToList();
                if (own.Count > 0)
                {
                    lines.Append($"| `{producer}` | {(role.Length > 0 ? $"`{role}`" : "not stated")} | {Share(own.Count(result => result.Status == Items.Agrees), own.Count)} | {Share(own.Count(result => result.StatusNormalized == Items.Agrees), own.Count)} |\n");
                }
            }
        }

        if (lines.Length == 0)
        {
            return;
        }

        md.Append("\n### Traps and controls\n\nItems that agree, per attempt, apart by the `role` of the item: a `trap` was made or chosen because a translation of it tends to fail, a `control` stands beside it in the same input and is plain. The share over both says nothing by itself.\n\n");
        md.Append("| Producer | Role | Items that agree, as received | Items that agree, normalized |\n|---|---|---|---|\n");
        md.Append(lines);
    }

    /// <summary>The wrong attempts under the verdict the outcome is read from, grouped by the signature of their error.</summary>
    private static void CausesTable(StringBuilder md, RunFolder run, bool normalized, List<Cell> group, List<Tsv.Row> rows, List<string> producers)
    {
        var target = group.ToDictionary(cell => cell.Id, cell => cell.Target, StringComparer.Ordinal);
        var found = new List<(string Cause, int Level, string Producer, string Cell, string Attempt)>();
        foreach (var row in rows)
        {
            if (Causes.Of(run.Verdict(row["attempt"], normalized)) is { } wrong)
            {
                found.AddRange(wrong.Signatures.Select(signature => (signature, wrong.Level, row["producer"], row["cell"], row["attempt"])));
            }
        }

        if (found.Count == 0)
        {
            return;
        }

        var causes = found.GroupBy(entry => (entry.Cause, entry.Level))
            .OrderByDescending(cause => cause.Count()).ThenBy(cause => cause.Key.Cause, StringComparer.Ordinal).ToList();
        md.Append($"\n### Causes of the wrong attempts\n\nVerdict {(normalized ? Normalized : Received)}. A cause is the message of the error without the names, numbers, positions and quoted parts of the input. Below level 3 an attempt has one cause, its first error; at level 3 it counts under every distinct cause of its items. {found.Select(entry => entry.Attempt).Distinct(StringComparer.Ordinal).Count()} wrong attempts, {causes.Count} causes{(causes.Count > MostCauses ? $", the {MostCauses} most frequent below" : string.Empty)}.\n\n");
        md.Append("| Cause | Level reached | Attempts | Cells | Targets | Attempts by producer | An attempt |\n|---|---|---|---|---|---|---|\n");
        foreach (var cause in causes.Take(MostCauses))
        {
            var byProducer = producers.Select(producer => (Producer: producer, Count: cause.Count(entry => entry.Producer == producer))).Where(part => part.Count > 0);
            var targets = cause.GroupBy(entry => target[entry.Cell], StringComparer.Ordinal).OrderByDescending(part => part.Count()).ThenBy(part => part.Key, StringComparer.Ordinal);
            md.Append($"| {cause.Key.Cause.Replace("|", "\\|", StringComparison.Ordinal)} | {cause.Key.Level} | {cause.Count()} | {cause.Select(entry => entry.Cell).Distinct(StringComparer.Ordinal).Count()} ");
            md.Append($"| {string.Join(", ", targets.Select(part => $"{part.Key} {part.Count()}"))} | {string.Join(", ", byProducer.Select(part => $"`{part.Producer}` {part.Count}"))} | `{cause.Select(entry => entry.Attempt).Order(StringComparer.Ordinal).First()}` |\n");
        }
    }

    /// <summary>Who rated the items with other rows, how many each read, and how far every two agree: counts, observed agreement and Cohen's kappa.</summary>
    private static void RatersTable(StringBuilder md, RunFolder run, JsonObject manifest)
    {
        if (!File.Exists(run.RatingsFile))
        {
            return;
        }

        // Rows with a status that is not `differs` need no reading: their outcome is the verdict's.
        var ratings = Tsv.Read(run.RatingsFile).Rows.Where(row => row["status"] == Items.Differs)
            .GroupBy(row => row["rater"], StringComparer.Ordinal)
            .OrderBy(rater => rater.Key, StringComparer.Ordinal)
            .ToDictionary(rater => rater.Key, rater => rater.GroupBy(row => (row["attempt"], row["item"])).ToDictionary(same => same.Key, same => same.Last()["named"] == "yes"), StringComparer.Ordinal);
        if (ratings.Count == 0)
        {
            return;
        }

        md.Append("## Raters\n\nThe readings of the items that returned other rows: whether the report of the attempt names the cause (METHODOLOGY 6.3).\n\n");
        md.Append("| Rater | Who | Items read | `yes` | `no` | Sample |\n|---|---|---|---|---|---|\n");
        var samples = (manifest["ratingSamples"] as JsonArray ?? []).OfType<JsonObject>().ToList();
        var people = 0;
        foreach (var (rater, readings) in ratings)
        {
            var who = Raters.Describe(manifest, rater);
            people += Raters.IsPerson(manifest, rater) ? 1 : 0;
            var sample = samples.LastOrDefault(entry => entry["rater"]?.ToString() == rater) is { } drawn ? $"{drawn["drawn"]} of {drawn["of"]} items, seed {drawn["seed"]}" : "not recorded as a sample";
            md.Append($"| `{rater}` | {who} | {readings.Count} | {readings.Values.Count(named => named)} | {readings.Values.Count(named => !named)} | {sample} |\n");
        }

        md.Append(people > 0 ? "\n" : "\nNo rater is recorded as a person: a deviation from METHODOLOGY 6.3.\n\n");
        var names = ratings.Keys.ToList();
        if (names.Count < 2)
        {
            return;
        }

        md.Append("| Raters | Items both read | Both `yes` | Both `no` | Only the first `yes` | Only the second `yes` | Same reading | Cohen's kappa |\n|---|---|---|---|---|---|---|---|\n");
        for (var first = 0; first < names.Count; first++)
        {
            for (var second = first + 1; second < names.Count; second++)
            {
                var (left, right) = (ratings[names[first]], ratings[names[second]]);
                var both = left.Keys.Where(right.ContainsKey).ToList();
                int Count(bool a, bool b) => both.Count(key => left[key] == a && right[key] == b);
                var (yes, no, onlyLeft, onlyRight) = (Count(true, true), Count(false, false), Count(true, false), Count(false, true));
                md.Append($"| `{names[first]}`, `{names[second]}` | {both.Count} | {yes} | {no} | {onlyLeft} | {onlyRight} | {Share(yes + no, both.Count)} | {(Stats.Kappa(yes, no, onlyLeft, onlyRight) is { } kappa ? Text.Invariant(kappa, "0.00") : "undefined")} |\n");
            }
        }

        md.Append("\nKappa is the agreement beyond what the shares of `yes` of the two raters give by chance; it is undefined where chance alone gives full agreement.\n\n");
    }
}

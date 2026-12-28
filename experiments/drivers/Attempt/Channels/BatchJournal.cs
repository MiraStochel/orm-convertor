using System.Globalization;
using System.Text.Json.Nodes;

namespace Experiments.Drivers.Attempts.Channels;

/// <summary>One request of a batch: the attempt it belongs to, its number within the attempt, its <c>custom_id</c> and the hash of its body.</summary>
internal sealed record BatchRequest(string Attempt, int Number, string CustomId, string Sha256);

/// <summary>
/// A batch on record. <see cref="Id"/> is null from just before the batch is sent until the vendor has
/// named it: where it stays null, the call ended in between and nobody knows yet whether the batch exists.
/// </summary>
internal sealed class SentBatch
{
    public string? Id { get; set; }

    public required DateTime SubmittedUtc { get; init; }

    /// <summary>The requests the batch was sent with. <see cref="Requests"/> loses those whose attempt is in the ledger, this number stays.</summary>
    public required int Count { get; init; }

    public required List<BatchRequest> Requests { get; init; }
}

/// <summary>
/// What a producer has sent in batches and has not in the ledger yet, <c>work/batches/&lt;producer&gt;.json</c>.
/// It is written before a batch goes out, so a call that ends at any moment leaves a record of what was
/// sent, and the next call collects it instead of paying for it again. The results of a batch lie beside
/// it as the vendor gave them (<c>&lt;batch&gt;.jsonl</c>), and the results of tool calls in <c>tools/</c>, so that
/// an attempt of several requests goes on from the turn it had reached. One call at a time holds the journal.
/// </summary>
internal sealed class BatchJournal : IDisposable
{
    private readonly Lock gate = new();
    private readonly string folder;
    private readonly string file;
    private readonly FileStream held;
    private readonly List<SentBatch> batches = [];

    private BatchJournal(string folder, string producer, FileStream held) => (this.folder, file, this.held) = (folder, Path.Combine(folder, producer + ".json"), held);

    public static BatchJournal Open(RunFolder run, string producer)
    {
        var folder = Path.Combine(run.WorkDirectory, "batches");
        Directory.CreateDirectory(folder);
        FileStream held;
        try
        {
            held = new FileStream(Path.Combine(folder, producer + ".lock"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None, 1, FileOptions.DeleteOnClose);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            throw new DriverException($"Another call of the driver makes the attempts of {producer} in this run (work/batches/{producer}.lock). Nothing was sent.");
        }

        var journal = new BatchJournal(folder, producer, held);
        try
        {
            journal.Read();
        }
        catch
        {
            journal.Dispose();
            throw;
        }

        return journal;
    }

    private void Read()
    {
        if (!File.Exists(file))
        {
            return;
        }

        // A journal that cannot be read may hide batches that were paid for: the call stops.
        DriverException Unreadable() => new($"{file} is not a journal of batches this program can read. It says what was sent and not collected yet. Nothing was sent.");
        var listed = Json.Arr(Json.TryParse(File.ReadAllText(file)), "batches") ?? throw Unreadable();
        foreach (var item in listed)
        {
            if (Json.Arr(item, "requests") is not { } requests
                || !DateTime.TryParse(Json.Str(item, "submittedUtc"), CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var submitted))
            {
                throw Unreadable();
            }

            batches.Add(new SentBatch
            {
                Id = Json.Str(item, "id"),
                SubmittedUtc = submitted,
                Count = (int)(Json.Long(item, "count") ?? throw Unreadable()),
                Requests = [.. requests.Select(request => new BatchRequest(
                    Json.Str(request, "attempt") ?? throw Unreadable(),
                    (int)(Json.Long(request, "request") ?? throw Unreadable()),
                    Json.Str(request, "customId") ?? throw Unreadable(),
                    Json.Str(request, "sha256") ?? throw Unreadable()))],
            });
        }
    }

    private void Write() => Text.WriteAtomic(file, new JsonObject
    {
        ["batches"] = new JsonArray([.. batches.Select(batch => (JsonNode)new JsonObject
        {
            ["id"] = batch.Id,
            ["submittedUtc"] = Text.Utc(batch.SubmittedUtc),
            ["count"] = batch.Count,
            ["requests"] = new JsonArray([.. batch.Requests.Select(request => (JsonNode)new JsonObject
            {
                ["attempt"] = request.Attempt,
                ["request"] = request.Number,
                ["customId"] = request.CustomId,
                ["sha256"] = request.Sha256,
            })]),
        })]),
    }.ToJsonString(Json.Indented) + "\n");

    /// <summary>The batches whose identifier the vendor has not given.</summary>
    public List<SentBatch> Unnamed()
    {
        lock (gate)
        {
            return [.. batches.Where(batch => batch.Id is null)];
        }
    }

    public bool Knows(string id)
    {
        lock (gate)
        {
            return batches.Any(batch => batch.Id == id);
        }
    }

    /// <summary>Whether a request of the attempt is on record.</summary>
    public bool Holds(string attempt)
    {
        lock (gate)
        {
            return batches.Any(batch => batch.Requests.Any(request => request.Attempt == attempt));
        }
    }

    public (SentBatch Batch, BatchRequest Request)? Find(string attempt, int number)
    {
        lock (gate)
        {
            foreach (var batch in batches)
            {
                if (batch.Requests.FirstOrDefault(request => request.Attempt == attempt && request.Number == number) is { } found)
                {
                    return (batch, found);
                }
            }

            return null;
        }
    }

    /// <summary>Records a batch that is about to be sent.</summary>
    public SentBatch Add(IEnumerable<BatchRequest> requests)
    {
        lock (gate)
        {
            List<BatchRequest> all = [.. requests];
            var batch = new SentBatch { SubmittedUtc = DateTime.UtcNow, Count = all.Count, Requests = all };
            batches.Add(batch);
            Write();
            return batch;
        }
    }

    public void Name(SentBatch batch, string id)
    {
        lock (gate)
        {
            batch.Id = id;
            Write();
        }
    }

    /// <summary>Takes back a batch the vendor did not create.</summary>
    public void Remove(SentBatch batch)
    {
        lock (gate)
        {
            batches.Remove(batch);
            Write();
        }
    }

    /// <summary>Takes attempts off the record: they are in the ledger. The record of the batch itself stays, so that it is never taken for a lost one.</summary>
    public void Forget(IReadOnlyCollection<string> attempts)
    {
        lock (gate)
        {
            var gone = attempts.ToHashSet(StringComparer.Ordinal);
            var removed = 0;
            foreach (var batch in batches)
            {
                removed += batch.Requests.RemoveAll(request => gone.Contains(request.Attempt));
            }

            if (removed == 0)
            {
                return;
            }

            Write();
            foreach (var attempt in gone)
            {
                if (Directory.Exists(ToolFolder(attempt)))
                {
                    Directory.Delete(ToolFolder(attempt), recursive: true);
                }
            }
        }
    }

    /// <summary>The file with the results of a batch, one JSON object a line, as the vendor gave them.</summary>
    public string ResultsFile(string batch) => Path.Combine(folder, batch + ".jsonl");

    private string ToolFolder(string attempt) => Path.Combine(folder, "tools", attempt);

    private string ToolFile(string attempt, int request, int index) => Path.Combine(ToolFolder(attempt), $"{request}-{index}.json");

    /// <summary>The result of a tool call an earlier call of the driver ran, or null.</summary>
    public (string Result, double Seconds)? ToolResult(string attempt, int request, int index)
    {
        var path = ToolFile(attempt, request, index);
        return File.Exists(path) && Json.TryParse(File.ReadAllText(path)) is { } kept && Json.Str(kept, "content") is { } content
            ? (content, (double)(Json.Decimal(kept, "seconds") ?? 0m))
            : null;
    }

    public void KeepToolResult(string attempt, int request, int index, string result, double seconds)
        => Text.WriteAtomic(ToolFile(attempt, request, index), new JsonObject { ["seconds"] = Math.Round(seconds, 3), ["content"] = result }.ToJsonString(Json.Indented) + "\n");

    public void Dispose() => held.Dispose();
}

namespace Experiments.Drivers.Attempts.Channels;

/// <summary>What <c>attempt make</c> was asked to do.</summary>
internal sealed class MakeOptions
{
    public required string RunFolder { get; init; }

    public required string Producer { get; init; }

    public string? Site { get; init; }

    public int? Limit { get; init; }

    public bool RandomOrder { get; init; } = true;

    public ulong? Seed { get; init; }

    public bool DryRun { get; init; }

    public bool RetryFailed { get; init; }

    public bool RetryRefused { get; init; }

    public bool MeasureContext { get; init; }

    public bool Cold { get; init; }

    public string? ProducersDirectory { get; init; }

    public string? InputsDirectory { get; init; }

    public int MaxConsecutiveFailures { get; init; } = 3;

    /// <summary>How the tool <c>check</c> starts a judge. Null: as a process. A test stands in for the judge here.</summary>
    public Func<Shared.JudgeProcess, CancellationToken, Task<int>>? StartJudge { get; init; }
}

/// <summary>One attempt to make: a row of the ledger with what the channel needs of the run.</summary>
internal sealed class AttemptRequest
{
    public required string Attempt { get; init; }

    public required string CellId { get; init; }

    public required RunFolder Run { get; init; }

    public required MakeOptions Options { get; init; }

    /// <summary>The bytes of the prompt whose SHA-256 the ledger carries. Null for the tool, which gets the input and no prompt.</summary>
    public byte[]? PromptBytes { get; init; }

    /// <summary>The cell of the attempt. Null where the run was not asked for its cells.</summary>
    public Cell? Cell { get; init; }

    /// <summary>The earlier attempts of the same cell and producer that have a reply, by attempt identifier.</summary>
    public IReadOnlyList<string> Siblings { get; init; } = [];

    /// <summary>The tools of an attempt of the variant <c>tools</c>. Null for every other variant: its request carries no tool.</summary>
    public ToolContext? Tools { get; init; }

    public string PromptText => Text.StrictUtf8.GetString(PromptBytes ?? throw new InvalidOperationException("The attempt has no prompt."));

    public void Transcript(string suffix, string content) => Run.WriteWork("transcripts", $"{Attempt}.{suffix}", content);
}

/// <summary>What one attempt gave: the reply and everything the ledger records of it.</summary>
internal sealed class AttemptOutcome
{
    public const string Ok = "ok";
    public const string Truncated = "truncated";
    public const string Refused = "refused";
    public const string Failed = "failed";

    public string Status { get; set; } = Ok;

    /// <summary>The reply as received. Written as <c>reply.md</c> for <c>ok</c> and <c>truncated</c>, beside the reason for <c>refused</c>.</summary>
    public string? Reply { get; set; }

    /// <summary>Why the driver did not accept the attempt (<c>refused</c>) or why the request failed (<c>failed</c>).</summary>
    public string? Reason { get; set; }

    public string? Model { get; set; }

    public string? Version { get; set; }

    public string? Frontend { get; set; }

    public DateTime StartedUtc { get; set; } = DateTime.UtcNow;

    public double? Seconds { get; set; }

    public double? SecondsToFirstToken { get; set; }

    public long? TokensIn { get; set; }

    public long? TokensOut { get; set; }

    public long? TokensReasoning { get; set; }

    public long? TokensCacheRead { get; set; }

    public long? TokensCacheWrite { get; set; }

    public decimal? CostUsd { get; set; }

    public string? CostBasis { get; set; }

    public List<string> Notes { get; } = [];

    /// <summary>Further files of the attempt folder, by name: <c>records.json</c> of the tool.</summary>
    public Dictionary<string, string> Files { get; } = new(StringComparer.Ordinal);

    /// <summary>Set where no further attempt should follow in this call: a usage window at its bound.</summary>
    public string? StopRun { get; set; }

    public AttemptOutcome Fail(string reason)
    {
        Status = Failed;
        Reason = reason;
        return this;
    }

    public AttemptOutcome Refuse(string reason)
    {
        Status = Refused;
        Reason = reason;
        return this;
    }
}

/// <summary>One way of reaching a producer. A channel makes one attempt at a time.</summary>
internal interface IChannel : IAsyncDisposable
{
    /// <summary>Checks the settings and the environment before anything is sent. Throws <see cref="DriverException"/>.</summary>
    Task PrepareAsync(RunFolder run, MakeOptions options, TextWriter output, CancellationToken cancellation);

    Task<AttemptOutcome> MakeAsync(AttemptRequest request, CancellationToken cancellation);

    /// <summary>
    /// Checks the producer file alone, without the environment and without the network: what a request
    /// would carry and the settings of the driver. The dry run and the start of a call make it. Throws <see cref="DriverException"/>.
    /// </summary>
    void CheckSettings()
    {
    }

    /// <summary>The dry run of one attempt: reads what the attempt would send and sends nothing. Throws <see cref="DriverException"/>.</summary>
    void Check(AttemptRequest request)
    {
    }

    /// <summary>Whether the channel sends the prompt file. False for the tool.</summary>
    bool SendsPrompt { get; }

    /// <summary>
    /// Whether the channel takes attempts of the variant <c>tools</c>: a model over an API runs the
    /// tool loop, the tool treats the cell as one of <c>schema</c>. A client and a person do not.
    /// </summary>
    bool ServesTools => false;

    /// <summary>Whether an attempt of the variant <c>tools</c> runs the loop of tool calls, and so needs the judges.</summary>
    bool RunsToolLoop => false;

    /// <summary>Seconds to wait between two attempts.</summary>
    double PauseSeconds => 0;

    /// <summary>The most attempts of one call, or null.</summary>
    int? StopAfterAttempts => null;
}

using System.Diagnostics;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Experiments.Drivers.Attempts.Channels;
using Microsoft.AspNetCore.Http;

namespace Experiments.Drivers.Attempts.Tests;

/// <summary>The protocol <c>client</c> with a stub executable in place of the vendor's client and a stub server in place of the vendor's API.</summary>
public sealed class ClientTests : IDisposable
{
    private const string Prompt = "Translate this.\nSchema {{schema}}.\n";

    private readonly TestRun run = new();
    private readonly string working;
    private readonly string log;

    public ClientTests()
    {
        working = Path.Combine(run.Root, "empty");
        Directory.CreateDirectory(working);
        log = Path.Combine(run.Root, "stub-log.json");
    }

    public void Dispose() => run.Dispose();

    private static string Stub => Path.Combine(AppContext.BaseDirectory, "StubClient.dll");

    /// <summary>A stand-in for the vendor's API: it answers a Messages request with one text block.</summary>
    private static Task<StubServer> UpstreamAsync() => StubServer.StartAsync(async (_, response) =>
    {
        response.ContentType = "application/json";
        await response.WriteAsync("""{"type":"message","content":[{"type":"text","text":"FILE: A.cs | CSharpEntity\n```csharp\nclass A {}\n```\n"}]}""");
    });

    private JsonObject Settings(string? upstream, string mode = "ok", JsonArray? measured = null) => new()
    {
        ["kind"] = "model",
        ["channel"] = "subscription",
        ["protocol"] = "client",
        ["model"] = "stub-model-1",
        ["effort"] = "high",
        ["maxTokens"] = 32000,
        ["prices"] = new JsonObject { ["date"] = "2026-01-01", ["source"] = "test", ["usdPerMillionIn"] = 2, ["usdPerMillionOut"] = 10 },
        ["extra"] = new JsonObject
        {
            ["command"] = "dotnet",
            ["args"] = new JsonArray(Stub, "-p", "--output-format", "json", "--model", "{model}", "--effort", "{effort}", "--system-prompt", ""),
            ["versionArgs"] = new JsonArray(Stub, "--version"),
            ["workingDirectory"] = working,
            ["environment"] = new JsonObject { ["STUB_MODE"] = mode, ["STUB_LOG"] = log, ["STUB_MAX_OUTPUT"] = "{maxTokens}" },
            ["unsetEnvironment"] = new JsonArray("ANTHROPIC_*", "SECRET_*"),
            ["timeoutSeconds"] = 60,
            ["capture"] = upstream is not null,
            ["upstream"] = upstream,
            ["measuredContext"] = measured ?? [],
        },
    };

    [Fact]
    public async Task The_context_is_measured_first_and_an_attempt_with_that_context_is_accepted()
    {
        Assert.True(File.Exists(Stub), $"{Stub} is missing: the stub client is built with the tests.");
        Environment.SetEnvironmentVariable("SECRET_OF_THE_SHELL", "must not reach the client");
        Environment.SetEnvironmentVariable("ANTHROPIC_API_KEY_FOR_ATTEMPT_TESTS", "must not reach the client");
        await using var upstream = await UpstreamAsync();
        run.Producer("sub", Settings(upstream.Url));
        var attempts = run.Cell("c0000000201", "sub", Prompt, attempts: 2);

        // 1. Without a measured context nothing is accepted. --measure-context makes one attempt and prints the blocks.
        var (exit, output, error) = await run.MakeAsync("sub", "--measure-context", "--order", "ledger");
        Assert.True(exit == 3, output + error);
        var measuredRow = run.Row(attempts[0]);
        Assert.Equal("refused", measuredRow["status"]);
        Assert.Contains("control request", measuredRow["note"]);
        Assert.Equal(string.Empty, run.Row(attempts[1])["status"]);
        Assert.False(run.HasReply(attempts[0]));
        Assert.True(File.Exists(run.AttemptFile(attempts[0], "refused-1.md")));

        // The printed blocks have the volatile parts replaced, so the hashes hold on another day, in another folder, for another account.
        Assert.Contains("Working directory: <cwd>", output);
        Assert.Contains("Today's date: <date>", output);
        Assert.Contains("userEmail: <email>", output);
        Assert.DoesNotContain("someone@example.org", output);
        Assert.DoesNotContain(Prompt.Trim(), output);
        var hashes = Regex.Match(output, "\"measuredContext\": (\\[.*\\])").Groups[1].Value;
        var measured = JsonNode.Parse(hashes)!.AsArray();
        Assert.Equal(3, measured.Count);

        // 2. With the measured context in the producer file, the refused attempt is made again and both count.
        run.Producer("sub", Settings(upstream.Url, measured: measured.DeepClone().AsArray()));
        (exit, output, error) = await run.MakeAsync("sub", "--retry-refused");
        Assert.True(exit == 0, output + error);

        foreach (var attempt in attempts)
        {
            var row = run.Row(attempt);
            Assert.Equal("ok", row["status"]);
            Assert.Equal("FILE: A.cs | CSharpEntity\n```csharp\nclass A {}\n```\n", run.Reply(attempt));
            Assert.Equal("subscription", row["channel"]);
            Assert.Equal("dotnet 9.9.9 (Stub Client)", row["frontend"]);
            Assert.Equal("stub-model-1", row["model"]);

            // Tokens as the client reported them: 10 plain, 20 written to the cache, 30 read from it.
            Assert.Equal("60", row["tokensIn"]);
            Assert.Equal("30", row["tokensCacheRead"]);
            Assert.Equal("20", row["tokensCacheWrite"]);
            Assert.Equal("40", row["tokensOut"]);
            Assert.Equal("5", row["tokensReasoning"]);

            // The list-price equivalent, computed from the tokens as for the channel api: 60 input tokens, the
            // cache included, at 2 USD and 40 output tokens at 10 USD per million. The client's own figure is in the note.
            Assert.Equal("0.00052", row["costUsd"]);
            Assert.Equal("list price", row["costBasis"]);
            Assert.Contains("client cost 0.0125", row["note"]);
            Assert.Contains("capture accepted: 1 request, 3 context blocks", row["note"]);
            Assert.Contains("1 other requests (HEAD /api/hello, no body; none to the model)", row["note"]);
            Assert.NotEqual(string.Empty, row["seconds"]);
            Assert.Equal(string.Empty, row["secondsToFirstToken"]);
        }

        Assert.StartsWith("earlier requests: 0 failed, 1 refused, 0 interrupted, tokensIn 60, tokensOut 40, costUsd 0.00052", run.Row(attempts[0])["note"]);

        // The client got the prompt on its standard input byte for byte, its arguments filled from the producer file,
        // and an environment without the names the producer file removes.
        var seen = JsonNode.Parse(File.ReadAllText(log))!;
        Assert.Equal(TestRun.Sha(Prompt), seen["stdinSha256"]!.GetValue<string>());
        var arguments = seen["args"]!.AsArray().Select(argument => argument!.GetValue<string>()).ToList();
        Assert.Equal(["-p", "--output-format", "json", "--model", "stub-model-1", "--effort", "high", "--system-prompt", ""], arguments);
        Assert.Equal(Path.GetFullPath(working), Path.GetFullPath(seen["workingDirectory"]!.GetValue<string>()), ignoreCase: true);
        var environment = seen["environment"]!.AsObject();
        Assert.Equal("32000", environment["STUB_MAX_OUTPUT"]!.GetValue<string>());
        Assert.DoesNotContain(environment, pair => pair.Key.StartsWith("SECRET_", StringComparison.OrdinalIgnoreCase));
        Assert.Equal(["ANTHROPIC_BASE_URL"], environment.Select(pair => pair.Key).Where(name => name.StartsWith("ANTHROPIC_", StringComparison.OrdinalIgnoreCase)));
        Assert.StartsWith("http://127.0.0.1:", environment["ANTHROPIC_BASE_URL"]!.GetValue<string>());

        // The capture is under work/ and nowhere else, and it keeps the body, not the credentials.
        var capture = File.ReadAllText(Path.Combine(run.Folder, "work", "captures", attempts[1] + ".json"));
        Assert.Contains("account-of-the-stub", capture);
        Assert.DoesNotContain("stub-credential", capture);
        Assert.Empty(Directory.GetFiles(Path.Combine(run.Folder, "attempts"), "*.json", SearchOption.AllDirectories));
        Assert.Empty(Directory.EnumerateFileSystemEntries(working));

        // The upstream got what the client sent, credentials included: the proxy passes the request on unchanged.
        Assert.All(upstream.Requests, request => Assert.Equal("Bearer stub-credential", request.Headers["authorization"]));
    }

    [Theory]
    [InlineData("extra-context", "was not measured")]
    [InlineData("tools", "carries 1 tools")]
    [InlineData("two-requests", "2 requests to the model")]
    [InlineData("altered-prompt", "no user message carries the prompt unchanged")]
    [InlineData("two-turns", "took 2 turns")]
    [InlineData("other-model", "asks for the model stub-model-fallback, the producer file for stub-model-1")]
    public async Task The_capture_check_refuses_an_attempt_that_breaks_the_protocol(string mode, string reason)
    {
        await using var upstream = await UpstreamAsync();
        var check = new CaptureCheck(working, [], []);
        var measured = new JsonArray(
            Text.Sha256(check.Normalize("You are a stub client.")),
            new JsonObject { ["sha256"] = Text.Sha256("# Environment\nWorking directory: <cwd>\nToday's date: <date>\nAccount: <email>"), ["note"] = "the environment section" },
            Text.Sha256("<system-reminder>\nuserEmail: <email>\n</system-reminder>"));
        run.Producer("sub", Settings(upstream.Url, mode, measured));
        var attempt = run.Cell("c0000000202", "sub", Prompt)[0];

        var (exit, output, error) = await run.MakeAsync("sub");

        Assert.True(exit == 3, output + error);
        var row = run.Row(attempt);
        Assert.Equal("refused", row["status"]);
        Assert.Contains(reason, row["note"]);
        Assert.False(run.HasReply(attempt));
        Assert.Contains(reason, File.ReadAllText(run.AttemptFile(attempt, "refused-1.txt")));

        // The request was sent, so its tokens and its cost stay in the ledger.
        Assert.Equal("60", row["tokensIn"]);
        Assert.Equal("0.00052", row["costUsd"]);
    }

    /// <summary>
    /// A client that asks the model to go on by itself after the output cap: the reply is the text up
    /// to the cap, truncated, as over an API. A request beyond the announced ones is still refused.
    /// </summary>
    [Theory]
    [InlineData("resumed", "truncated", "cut at the output cap")]
    [InlineData("resumed-then-exit", "truncated", "its tokens are not complete")]
    [InlineData("resumed-and-more", "refused", "3 requests to the model, not one and 1 after the output cap")]
    public async Task A_reply_the_client_resumed_after_the_output_cap_is_truncated_at_the_cap(string mode, string status, string note)
    {
        await using var upstream = await UpstreamAsync();
        var check = new CaptureCheck(working, [], []);
        var measured = new JsonArray(
            Text.Sha256(check.Normalize("You are a stub client.")),
            Text.Sha256("# Environment\nWorking directory: <cwd>\nToday's date: <date>\nAccount: <email>"),
            Text.Sha256("<system-reminder>\nuserEmail: <email>\n</system-reminder>"));
        run.Producer("sub", Settings(upstream.Url, mode, measured));
        var attempt = run.Cell("c0000000209", "sub", Prompt)[0];

        var (exit, output, error) = await run.MakeAsync("sub");

        Assert.True(exit == (status == "truncated" ? 0 : 3), output + error);
        var row = run.Row(attempt);
        Assert.Equal(status, row["status"]);
        Assert.Contains(note, row["note"]);
        Assert.Equal(status == "truncated", run.HasReply(attempt));
        if (status == "truncated")
        {
            Assert.Equal("FILE: A.cs | CSharpEntity\n```csharp\nclass A", run.Reply(attempt).TrimEnd());
            Assert.Contains("capture accepted: the first of 2 requests", row["note"]);
        }
    }

    /// <summary>A request with another output cap or effort than the producer file sets does not stand for the producer.</summary>
    [Theory]
    [InlineData("max", "the request has max_tokens 1000, the producer file 32000")]
    [InlineData("effort", "the request has the effort low, the producer file high")]
    public async Task A_captured_request_with_other_settings_than_the_producer_file_is_refused(string what, string reason)
    {
        await using var upstream = await UpstreamAsync();
        var check = new CaptureCheck(working, [], []);
        var measured = new JsonArray(
            Text.Sha256(check.Normalize("You are a stub client.")),
            Text.Sha256("# Environment\nWorking directory: <cwd>\nToday's date: <date>\nAccount: <email>"),
            Text.Sha256("<system-reminder>\nuserEmail: <email>\n</system-reminder>"));
        var settings = Settings(upstream.Url, measured: measured);
        if (what == "max")
        {
            settings["extra"]!["environment"]!["STUB_MAX_OUTPUT"] = "1000";
        }
        else
        {
            var arguments = settings["extra"]!["args"]!.AsArray();
            arguments[arguments.Select(node => node!.GetValue<string>()).ToList().IndexOf("{effort}")] = "low";
        }

        run.Producer("sub", settings);
        var attempt = run.Cell("c0000000208", "sub", Prompt)[0];

        var (exit, output, error) = await run.MakeAsync("sub");

        Assert.True(exit == 3, output + error);
        var row = run.Row(attempt);
        Assert.Equal("refused", row["status"]);
        Assert.Contains(reason, row["note"]);
        Assert.DoesNotContain("was not measured", row["note"]);
    }

    /// <summary>The time bound stops a client after the model began: the attempt is truncated with the text received, not failed.</summary>
    [Fact]
    public async Task A_client_stopped_after_its_output_began_is_truncated_with_the_text_received()
    {
        var settings = Settings(null, "hang-after-output");
        settings["extra"]!["timeoutSeconds"] = 5;
        run.Producer("sub", settings);
        var attempt = run.Cell("c0000000209", "sub", Prompt)[0];

        var (exit, output, error) = await run.MakeAsync("sub");

        Assert.True(exit == 0, output + error);
        var row = run.Row(attempt);
        Assert.Equal("truncated", row["status"]);
        Assert.Contains("cut by the time bound of 5 s after the output began", row["note"]);
        Assert.Equal("FILE: A.cs | CSharpEntity\n```csharp\nclass A", run.Reply(attempt));
        Assert.Equal("10", row["tokensIn"]);
    }

    [Fact]
    public async Task A_window_the_call_did_not_draw_on_does_not_stop_it()
    {
        var settings = Settings(null);
        settings["extra"]!["environment"]!["STUB_UTILIZATION"] = "0.12";
        settings["extra"]!["environment"]!["STUB_OTHER_UTILIZATION"] = "0.93";
        settings["extra"]!["stopAtUtilization"] = 0.9;
        run.Producer("sub", settings);
        var attempts = run.Cell("c0000000204", "sub", Prompt, attempts: 2);

        var (exit, output, _) = await run.MakeAsync("sub", "--order", "ledger");

        // The window above the bound is one of another scope: both attempts are made, and the row names it.
        Assert.Equal(0, exit);
        Assert.DoesNotContain("usage window", output);
        Assert.Contains("window stubscope (not of this call): 93 % used", run.Row(attempts[0])["note"]);
        Assert.Contains("window five_hour: 12 % used", run.Row(attempts[0])["note"]);
        Assert.NotEqual(string.Empty, run.Row(attempts[1])["status"]);
    }

    [Theory]
    [InlineData("five_hour", 3)]
    [InlineData("seven_day", 0)]
    public async Task A_window_named_in_the_file_has_its_own_bound(string window, int expectedExit)
    {
        var settings = Settings(null);
        settings["extra"]!["environment"]!["STUB_UTILIZATION"] = "0.92";
        settings["extra"]!["environment"]!["STUB_WINDOW"] = window;
        settings["extra"]!["stopAtUtilization"] = 0.95;
        settings["extra"]!["stopAtUtilizationOf"] = new JsonObject { ["five_hour"] = 0.9 };
        run.Producer("sub", settings);
        var attempts = run.Cell("c0000000205", "sub", Prompt, attempts: 2);

        var (exit, output, _) = await run.MakeAsync("sub", "--order", "ledger");

        // 92 % is above the bound of the five-hour window and below the bound of every other window.
        Assert.Equal(expectedExit, exit);
        Assert.Contains($"window {window}: 92 % used", run.Row(attempts[0])["note"]);
        Assert.DoesNotContain("rate_limit_info", run.Row(attempts[0])["note"]);
        if (expectedExit == 3)
        {
            Assert.Contains("usage window five_hour is at 92 %, the bound is 90 %", output);
            Assert.Equal(string.Empty, run.Row(attempts[1])["status"]);
        }
        else
        {
            Assert.NotEqual(string.Empty, run.Row(attempts[1])["status"]);
        }
    }

    [Fact]
    public async Task Without_the_capture_the_row_says_that_the_context_is_unverified()
    {
        var settings = Settings(null, "truncated");
        settings["extra"]!["environment"]!["STUB_UTILIZATION"] = "0.85";
        settings["extra"]!["stopAtUtilization"] = 0.8;
        run.Producer("sub", settings);
        var attempts = run.Cell("c0000000203", "sub", Prompt, attempts: 2);

        var (exit, output, _) = await run.MakeAsync("sub", "--order", "ledger");

        // The window is above its bound after the first attempt: the driver stops and the second attempt waits.
        Assert.Equal(3, exit);
        Assert.Contains("usage window five_hour is at 85 %", output);
        var row = run.Row(attempts[0]);
        Assert.Equal("truncated", row["status"]);
        Assert.Contains("unverified context", row["note"]);
        Assert.Contains("window five_hour: 85 % used", row["note"]);
        Assert.Equal("stub reply without a request", run.Reply(attempts[0]));
        Assert.Equal(string.Empty, run.Row(attempts[1])["status"]);
    }

    [Theory]
    [InlineData("exit", "cause: the client process; it ended with exit code 7")]
    [InlineData("error", "cause: the client reported an error")]
    public async Task A_client_that_fails_leaves_a_failed_row(string mode, string reason)
    {
        run.Producer("sub", Settings(null, mode));
        var attempt = run.Cell("c0000000204", "sub", Prompt)[0];

        var (exit, _, _) = await run.MakeAsync("sub");

        Assert.Equal(3, exit);
        Assert.Equal("failed", run.Row(attempt)["status"]);
        Assert.Contains(reason, run.Row(attempt)["note"]);
        Assert.False(run.HasReply(attempt));
    }

    [Fact]
    public async Task A_client_that_does_not_finish_is_stopped_at_the_timeout()
    {
        var settings = Settings(null, "hang");
        settings["extra"]!["timeoutSeconds"] = 3;
        run.Producer("sub", settings);
        var attempt = run.Cell("c0000000205", "sub", Prompt)[0];

        var watch = Stopwatch.StartNew();
        var (exit, _, _) = await run.MakeAsync("sub");

        Assert.Equal(3, exit);
        Assert.True(watch.Elapsed < TimeSpan.FromSeconds(40));
        Assert.Equal("failed", run.Row(attempt)["status"]);
        Assert.Contains("cause: no output within the time bound", run.Row(attempt)["note"]);
        Assert.Contains("within 3 s", run.Row(attempt)["note"]);
    }

    [Fact]
    public async Task The_working_directory_can_be_named_by_an_environment_variable()
    {
        var variable = "EXPERIMENTS_TEST_CLIENT_FOLDER_" + Guid.NewGuid().ToString("N");
        var settings = Settings(null);
        settings["extra"]!.AsObject().Remove("workingDirectory");
        settings["extra"]!["workingDirectoryVariable"] = variable;
        run.Producer("sub", settings);
        var attempt = run.Cell("c0000000207", "sub", Prompt)[0];

        // Not set: nothing runs.
        var (exit, _, error) = await run.MakeAsync("sub");
        Assert.Equal(2, exit);
        Assert.Contains($"The environment variable {variable}", error);
        Assert.False(File.Exists(log));

        // Both names: refused.
        settings["extra"]!["workingDirectory"] = working;
        run.Producer("sub", settings);
        (exit, _, error) = await run.MakeAsync("sub");
        Assert.Equal(2, exit);
        Assert.Contains("names one of \"workingDirectory\" and \"workingDirectoryVariable\"", error);

        // Set: the client runs in that folder.
        settings["extra"]!.AsObject().Remove("workingDirectory");
        run.Producer("sub", settings);
        Environment.SetEnvironmentVariable(variable, working);
        try
        {
            (exit, _, _) = await run.MakeAsync("sub");
        }
        finally
        {
            Environment.SetEnvironmentVariable(variable, null);
        }

        Assert.Equal(0, exit);
        Assert.Equal("ok", run.Row(attempt)["status"]);
        var seen = JsonNode.Parse(File.ReadAllText(log))!;
        Assert.Equal(Path.GetFullPath(working), Path.GetFullPath(seen["workingDirectory"]!.GetValue<string>()), ignoreCase: true);
    }

    [Theory]
    [InlineData("not-empty")]
    [InlineData("git-above")]
    [InlineData("instruction-file-above")]
    [InlineData("missing")]
    public async Task A_working_directory_that_is_not_clean_is_refused_before_the_client_runs(string what)
    {
        var parent = Path.Combine(run.Root, "site-" + what);
        var directory = Path.Combine(parent, "nested", "empty");
        Directory.CreateDirectory(directory);
        switch (what)
        {
            case "not-empty":
                File.WriteAllText(Path.Combine(directory, "notes.txt"), "left over");
                break;
            case "git-above":
                Directory.CreateDirectory(Path.Combine(parent, ".git"));
                break;
            case "instruction-file-above":
                // The instruction file of a client is named after it, in capitals: here the client is the command "dotnet".
                File.WriteAllText(Path.Combine(parent, "DOTNET.md"), "Always answer in verse.");
                break;
            case "missing":
                Directory.Delete(directory);
                break;
        }

        var settings = Settings(null);
        settings["extra"]!["workingDirectory"] = directory;
        run.Producer("sub", settings);
        var attempt = run.Cell("c0000000206", "sub", Prompt)[0];

        var (exit, _, error) = await run.MakeAsync("sub");

        Assert.Equal(2, exit);
        Assert.Contains("working directory", error);
        Assert.False(File.Exists(log));
        Assert.Equal(string.Empty, run.Row(attempt)["status"]);
        Assert.Equal(string.Empty, run.Row(attempt)["startedUtc"]);
    }

    [Fact]
    public async Task The_proxy_passes_a_streamed_answer_on_as_it_arrives()
    {
        var release = new TaskCompletionSource();
        await using var upstream = await StubServer.StartAsync(async (_, response) =>
        {
            response.ContentType = "text/event-stream";
            await response.WriteAsync("data: first\n\n");
            await response.Body.FlushAsync();
            await release.Task.WaitAsync(TimeSpan.FromSeconds(20));
            await response.WriteAsync("data: second\n\n");
        });
        await using var proxy = await CaptureProxy.StartAsync(new Uri(upstream.Url));
        using var http = new HttpClient();
        using var request = new HttpRequestMessage(HttpMethod.Post, proxy.Address + "/v1/messages?beta=true") { Content = new StringContent("""{"model":"m"}""") };
        using var response = await http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, TestContext.Current.CancellationToken);
        using var reader = new StreamReader(await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken));

        // The first event is readable while the upstream still holds the second one back.
        Assert.Equal("data: first", await reader.ReadLineAsync(TestContext.Current.CancellationToken).AsTask().WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken));
        release.SetResult();
        Assert.Contains("data: second", await reader.ReadToEndAsync(TestContext.Current.CancellationToken));

        var captured = Assert.Single(proxy.Requests);
        Assert.True(captured.IsModelRequest);
        Assert.Equal("/v1/messages?beta=true", captured.Target);
        Assert.Equal("""{"model":"m"}""", captured.Body);
        Assert.Equal("/v1/messages", Assert.Single(upstream.Requests).Path);
    }
}

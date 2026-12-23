using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Http;

namespace Experiments.Drivers.Attempts.Tests;

/// <summary>The protocol <c>openai</c> against a stub endpoint, and with it everything that is the same for every protocol: the ledger, the order, resuming, the prompt.</summary>
public sealed class OpenAiTests : IDisposable
{
    private const string KeyVariable = "ATTEMPT_TESTS_OPENAI_KEY";

    private readonly TestRun run = new();

    public OpenAiTests() => Environment.SetEnvironmentVariable(KeyVariable, "key-of-the-test");

    public void Dispose() => run.Dispose();

    private static string Chunk(string? content = null, string? finish = null, string? reasoning = null)
    {
        var delta = new JsonObject();
        if (content is not null)
        {
            delta["content"] = content;
        }

        if (reasoning is not null)
        {
            delta["reasoning_content"] = reasoning;
        }

        return new JsonObject
        {
            ["model"] = "served-model-7",
            ["choices"] = new JsonArray(new JsonObject { ["index"] = 0, ["delta"] = delta, ["finish_reason"] = finish }),
        }.ToJsonString();
    }

    private const string UsageChunk = """{"model":"served-model-7","choices":[],"usage":{"prompt_tokens":1000,"completion_tokens":500,"completion_tokens_details":{"reasoning_tokens":120},"prompt_tokens_details":{"cached_tokens":200}}}""";

    private JsonObject Settings(string url) => new()
    {
        ["kind"] = "model",
        ["channel"] = "api",
        ["protocol"] = "openai",
        ["url"] = url,
        ["model"] = "asked-model",
        ["version"] = "2026-01",
        ["temperature"] = 0,
        ["maxTokens"] = 4096,
        ["seed"] = 7,
        ["apiKeyVariable"] = KeyVariable,
        ["prices"] = new JsonObject { ["date"] = "2026-01-01", ["source"] = "test", ["usdPerMillionIn"] = 2, ["usdPerMillionOut"] = 10 },
        ["extra"] = new JsonObject { ["cache_prompt"] = false },
    };

    /// <summary>The file of a reasoning model of the vendor: the cap goes out as max_completion_tokens, no temperature, the cache option as it stands, and no cell of tools.</summary>
    [Fact]
    public async Task The_output_cap_goes_out_under_the_field_the_file_names()
    {
        await using var server = await StubServer.StartAsync(async (_, response) => await StubServer.EventsAsync(response, Chunk("reply"), Chunk(finish: "stop"), UsageChunk, "[DONE]"));
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder is not null && !File.Exists(Path.Combine(folder.FullName, "producers", "gpt-6-2-sol-api.json")))
        {
            folder = folder.Parent;
        }

        Assert.SkipWhen(folder is null, "producers/gpt-6-2-sol-api.json was not found above the test program.");
        var settings = JsonNode.Parse(File.ReadAllText(Path.Combine(folder!.FullName, "producers", "gpt-6-2-sol-api.json")))!.AsObject();
        settings["url"] = server.Url + "/v1";
        settings["apiKeyVariable"] = KeyVariable;
        run.Producer("gpt-6-2-sol-api", settings);
        run.Cell("c0000000021", "gpt-6-2-sol-api", "prompt\n");

        var (exit, output, error) = await run.MakeAsync("gpt-6-2-sol-api");

        Assert.True(exit == 0, output + error);
        var body = Assert.Single(server.Requests).Json;
        Assert.Equal(["max_completion_tokens", "messages", "model", "prompt_cache_options", "reasoning_effort", "stream", "stream_options"], body.AsObject().Select(pair => pair.Key).Order(StringComparer.Ordinal));
        Assert.Equal(128000, body["max_completion_tokens"]!.GetValue<int>());
        Assert.Equal("explicit", body["prompt_cache_options"]!["mode"]!.GetValue<string>());

        run.Cell("c0000000022", "gpt-6-2-sol-api", "prompt\n", variant: "tools");
        (exit, _, error) = await run.MakeAsync("gpt-6-2-sol-api");
        Assert.Equal(2, exit);
        Assert.Contains("takes no tools over its protocol (servesTools)", error);
        Assert.Single(server.Requests);

        settings["extra"]!["outputCapField"] = "max";
        Assert.Throws<DriverException>(() => new Channels.OpenAiChannel(Producer.Parse(settings, "file", "gpt-6-2-sol-api")).CheckSettings());
    }

    [Fact]
    public async Task A_streamed_reply_fills_the_row_and_the_reply_file()
    {
        await using var server = await StubServer.StartAsync(async (_, response) =>
            await StubServer.EventsAsync(response, Chunk(reasoning: "thinking it over"), Chunk("FILE: A.cs | CSharpEntity\r\n"), Chunk("```csharp\nclass A {}\n```\n"), Chunk(finish: "stop"), UsageChunk, "[DONE]"));
        run.Producer("m1", Settings(server.Url + "/v1"));
        const string Prompt = "Translate this.\nSchema {{schema}}, naïve café, Straße, Ελλάδα.\n";
        var attempt = run.Cell("c0000000001", "m1", Prompt)[0];

        var (exit, output, error) = await run.MakeAsync("m1");

        Assert.True(exit == 0, output + error);
        var request = Assert.Single(server.Requests);
        Assert.Equal("/v1/chat/completions", request.Path);
        Assert.Equal("Bearer key-of-the-test", request.Headers["Authorization"]);
        var body = request.Json;
        var message = Assert.Single(body["messages"]!.AsArray())!;
        Assert.Equal("user", message["role"]!.GetValue<string>());
        Assert.Equal(Prompt, message["content"]!.GetValue<string>());
        Assert.Null(body["tools"]);
        Assert.Equal("asked-model", body["model"]!.GetValue<string>());
        Assert.Equal(0, body["temperature"]!.GetValue<double>());
        Assert.Equal(4096, body["max_tokens"]!.GetValue<int>());
        Assert.Equal(7, body["seed"]!.GetValue<int>());
        Assert.True(body["stream"]!.GetValue<bool>());
        Assert.True(body["stream_options"]!["include_usage"]!.GetValue<bool>());
        Assert.False(body["cache_prompt"]!.GetValue<bool>());

        // The reply as received, with LF, and without the reasoning the endpoint streamed.
        Assert.Equal("FILE: A.cs | CSharpEntity\n```csharp\nclass A {}\n```\n", run.Reply(attempt));

        var row = run.Row(attempt);
        Assert.Equal("ok", row["status"]);
        Assert.Equal("served-model-7", row["model"]);
        Assert.Equal("2026-01", row["version"]);
        Assert.Equal("api", row["channel"]);
        Assert.Equal("test-site", row["site"]);
        Assert.StartsWith("attempt ", row["frontend"]);
        Assert.Equal("1000", row["tokensIn"]);
        Assert.Equal("500", row["tokensOut"]);
        Assert.Equal("120", row["tokensReasoning"]);
        Assert.Equal("200", row["tokensCacheRead"]);

        // 1000 input tokens at 2 USD and 500 output tokens at 10 USD per million. The cached part gets no discount,
        // and the reasoning tokens are inside the output count already.
        Assert.Equal("0.007", row["costUsd"]);
        Assert.Equal("list price", row["costBasis"]);
        Assert.True(double.Parse(row["seconds"], CultureInfo.InvariantCulture) > 0);
        Assert.True(double.Parse(row["secondsToFirstToken"], CultureInfo.InvariantCulture) <= double.Parse(row["seconds"], CultureInfo.InvariantCulture));
        Assert.Matches(@"^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d{3}Z$", row["startedUtc"]);

        // A column the driver does not know stays, and the line ends of the file stay CRLF.
        Assert.Equal("kept-1", row["extra"]);
        Assert.Contains("\r\n", File.ReadAllText(run.LedgerPath));
        Assert.False(File.Exists(run.LedgerPath + ".lock"));

        // The reasoning is kept under work/, outside the attempt folder.
        Assert.Contains("thinking it over", File.ReadAllText(Path.Combine(run.Folder, "work", "transcripts", attempt + ".reasoning.md")));
    }

    [Fact]
    public async Task A_reply_cut_at_the_output_cap_is_truncated()
    {
        await using var server = await StubServer.StartAsync(async (_, response) =>
            await StubServer.EventsAsync(response, Chunk("half a rep"), Chunk(finish: "length"), UsageChunk, "[DONE]"));
        run.Producer("m1", Settings(server.Url));
        var attempt = run.Cell("c0000000002", "m1", "prompt\n")[0];

        var (exit, _, _) = await run.MakeAsync("m1");

        Assert.Equal(0, exit);
        Assert.Equal("truncated", run.Row(attempt)["status"]);
        Assert.Equal("half a rep", run.Reply(attempt));
    }

    [Fact]
    public async Task A_failed_request_stays_in_the_ledger_and_is_sent_again_only_when_asked()
    {
        var fail = true;
        await using var server = await StubServer.StartAsync(async (_, response) =>
        {
            if (fail)
            {
                response.StatusCode = 503;
                await response.WriteAsync("""{"error":{"message":"overloaded, try later"}}""");
                return;
            }

            await StubServer.EventsAsync(response, Chunk("fine"), Chunk(finish: "stop"), UsageChunk, "[DONE]");
        });
        run.Producer("m1", Settings(server.Url));
        var attempt = run.Cell("c0000000003", "m1", "prompt\n")[0];

        var (exit, _, _) = await run.MakeAsync("m1");

        Assert.Equal(3, exit);
        var row = run.Row(attempt);
        Assert.Equal("failed", row["status"]);
        Assert.Contains("cause: HTTP error before any output; HTTP 503", row["note"]);
        Assert.Contains("overloaded", row["note"]);
        Assert.NotEqual(string.Empty, row["startedUtc"]);
        Assert.NotEqual(string.Empty, row["seconds"]);
        Assert.False(run.HasReply(attempt));

        // A row with a status is not sent again.
        fail = false;
        (exit, _, _) = await run.MakeAsync("m1");
        Assert.Equal(0, exit);
        Assert.Single(server.Requests);
        Assert.Equal("failed", run.Row(attempt)["status"]);

        // --retry-failed sends it again and keeps the count of what it cost before.
        (exit, _, _) = await run.MakeAsync("m1", "--retry-failed");
        Assert.Equal(0, exit);
        Assert.Equal(2, server.Requests.Count);
        row = run.Row(attempt);
        Assert.Equal("ok", row["status"]);
        Assert.StartsWith("earlier requests: 1 failed, 0 refused, 0 interrupted", row["note"]);
        Assert.Equal("fine", run.Reply(attempt));
    }

    /// <summary>The time bound cuts a request whose output began: truncated with the text received. Before any output it is a failed request.</summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task The_time_bound_after_the_output_began_truncates_and_before_it_fails(bool began)
    {
        await using var server = await StubServer.StartAsync(async (_, response) =>
        {
            response.ContentType = "text/event-stream";
            if (began)
            {
                await response.WriteAsync($"data: {Chunk("FILE: A.cs | CSharpEntity\n")}\n\n");
            }

            await response.Body.FlushAsync();
            try
            {
                await Task.Delay(TimeSpan.FromSeconds(30), response.HttpContext.RequestAborted);
            }
            catch (OperationCanceledException)
            {
            }
        });
        var settings = Settings(server.Url);
        settings["extra"]!["timeoutSeconds"] = 2;
        run.Producer("m1", settings);
        var attempt = run.Cell("c0000000010", "m1", "prompt\n")[0];

        var (exit, output, error) = await run.MakeAsync("m1");

        var row = run.Row(attempt);
        if (began)
        {
            Assert.True(exit == 0, output + error);
            Assert.Equal("truncated", row["status"]);
            Assert.Contains("cut by the time bound of 2 s after the output began", row["note"]);
            Assert.Equal("FILE: A.cs | CSharpEntity\n", run.Reply(attempt));
        }
        else
        {
            Assert.Equal(3, exit);
            Assert.Equal("failed", row["status"]);
            Assert.Contains("cause: no output within the time bound", row["note"]);
            Assert.False(run.HasReply(attempt));
        }
    }

    /// <summary>A reply that holds a name of prompts/forbidden.txt is refused, with the reason in the note and the reply kept beside it.</summary>
    [Fact]
    public async Task A_reply_that_holds_a_forbidden_name_is_refused()
    {
        await using var server = await StubServer.StartAsync(async (_, response) =>
            await StubServer.EventsAsync(response, Chunk("As the orm-CONVERTOR would write it: class A {}"), Chunk(finish: "stop"), UsageChunk, "[DONE]"));
        Directory.CreateDirectory(Path.Combine(run.Root, "prompts"));
        File.WriteAllText(Path.Combine(run.Root, "prompts", "forbidden.txt"), "# names\nORMConvertor\norm-convertor\n");
        run.Producer("m1", Settings(server.Url));
        var attempt = run.Cell("c0000000011", "m1", "prompt\n")[0];

        var (exit, _, _) = await run.MakeAsync("m1");

        Assert.Equal(3, exit);
        var row = run.Row(attempt);
        Assert.Equal("refused", row["status"]);
        Assert.Contains("the reply holds the forbidden name 'orm-convertor'", row["note"]);
        Assert.False(run.HasReply(attempt));
        Assert.Contains("orm-CONVERTOR", File.ReadAllText(run.AttemptFile(attempt, "refused-1.md")));
        Assert.Equal("1000", row["tokensIn"]);
    }

    /// <summary>
    /// The run's copy of the producer settings prices the attempt, and a producer file that defines
    /// another request than that copy stops the call before anything is sent.
    /// </summary>
    [Fact]
    public async Task The_settings_the_run_recorded_price_the_attempt_and_a_changed_request_sends_nothing()
    {
        await using var server = await StubServer.StartAsync(async (_, response) =>
            await StubServer.EventsAsync(response, Chunk("fine"), Chunk(finish: "stop"), UsageChunk, "[DONE]"));
        var recorded = Settings(server.Url);
        recorded["key"] = "m1";
        recorded["prices"]!["usdPerMillionIn"] = 4;
        File.WriteAllText(Path.Combine(run.Folder, "run.json"), new JsonObject
        {
            ["protocol"] = "draft",
            ["seed"] = 20261208,
            ["producers"] = new JsonArray("m1"),
            ["producerSettings"] = new JsonObject { ["m1"] = recorded.DeepClone() },
        }.ToJsonString());

        // The file has the prices of a later day and an operational field more: the request is the same.
        var file = Settings(server.Url);
        file["extra"]!["timeoutSeconds"] = 120;
        run.Producer("m1", file);
        var attempt = run.Cell("c0000000012", "m1", "prompt\n")[0];

        var (exit, output, error) = await run.MakeAsync("m1");

        Assert.True(exit == 0, output + error);

        // 1000 input tokens at the recorded 4 USD and 500 output tokens at 10 USD per million.
        Assert.Equal("0.009", run.Row(attempt)["costUsd"]);

        // Another output cap in the file: nothing is sent.
        file["maxTokens"] = 8192;
        run.Producer("m1", file);
        var second = run.Cell("c0000000013", "m1", "prompt\n")[0];
        (exit, _, error) = await run.MakeAsync("m1");
        Assert.Equal(2, exit);
        Assert.Contains("maxTokens", error);
        Assert.Single(server.Requests);
        Assert.Equal(string.Empty, run.Row(second)["status"]);
    }

    [Fact]
    public async Task A_stream_that_breaks_is_a_failed_request_with_the_tokens_it_reported()
    {
        await using var server = await StubServer.StartAsync(async (_, response) =>
            await StubServer.EventsAsync(response, Chunk("partial"), UsageChunk));
        run.Producer("m1", Settings(server.Url));
        var attempt = run.Cell("c0000000004", "m1", "prompt\n")[0];

        var (exit, _, _) = await run.MakeAsync("m1");

        Assert.Equal(3, exit);
        var row = run.Row(attempt);
        Assert.Equal("failed", row["status"]);
        Assert.Contains("cause: the stream ended before the reply was complete, after the output began", row["note"]);
        Assert.Equal("1000", row["tokensIn"]);
        Assert.Equal("0.007", row["costUsd"]);
        Assert.False(run.HasReply(attempt));
    }

    [Fact]
    public async Task A_run_resumes_where_it_stopped()
    {
        await using var server = await StubServer.StartAsync(async (_, response) =>
            await StubServer.EventsAsync(response, Chunk("reply"), Chunk(finish: "stop"), UsageChunk, "[DONE]"));
        run.Producer("m1", Settings(server.Url));
        run.Producer("other", Settings(server.Url));
        var attempts = run.Cell("c0000000005", "m1", "first prompt\n", attempts: 2);
        attempts.AddRange(run.Cell("c0000000006", "m1", "second prompt\n", attempts: 2));
        var foreign = run.Cell("c0000000007", "other", "third prompt\n")[0];

        var (exit, _, _) = await run.MakeAsync("m1", "--limit", "1");
        Assert.Equal(3, exit);
        Assert.Single(server.Requests);

        (exit, _, _) = await run.MakeAsync("m1", "--limit", "2");
        Assert.Equal(3, exit);
        Assert.Equal(3, server.Requests.Count);

        (exit, _, _) = await run.MakeAsync("m1");
        Assert.Equal(0, exit);
        Assert.Equal(4, server.Requests.Count);
        Assert.All(attempts, attempt => Assert.Equal("ok", run.Row(attempt)["status"]));

        // Every attempt was made once, with the prompt of its own cell, and the row of another producer was left alone.
        Assert.Equal(2, server.Requests.Count(request => request.Json["messages"]![0]!["content"]!.GetValue<string>() == "first prompt\n"));
        Assert.Equal(string.Empty, run.Row(foreign)["status"]);

        (exit, _, _) = await run.MakeAsync("m1");
        Assert.Equal(0, exit);
        Assert.Equal(4, server.Requests.Count);
    }

    [Fact]
    public async Task A_changed_prompt_stops_the_call_before_anything_is_sent()
    {
        await using var server = await StubServer.StartAsync(async (_, response) =>
            await StubServer.EventsAsync(response, Chunk("reply"), Chunk(finish: "stop"), "[DONE]"));
        run.Producer("m1", Settings(server.Url));
        run.Cell("c0000000008", "m1", "good prompt\n");
        var changed = run.Cell("c0000000009", "m1", "prompt as hashed\n")[0];
        File.WriteAllText(Path.Combine(run.Folder, "prompts", "c0000000009.md"), "prompt as edited later\n");

        var (exit, _, error) = await run.MakeAsync("m1");

        Assert.Equal(2, exit);
        Assert.Contains("c0000000009", error);
        Assert.Contains("SHA-256", error);
        Assert.Empty(server.Requests);
        Assert.Equal(string.Empty, run.Row(changed)["status"]);
    }

    [Fact]
    public async Task A_prompt_checked_out_with_crlf_is_sent_in_the_form_its_hash_names()
    {
        await using var server = await StubServer.StartAsync(async (_, response) =>
            await StubServer.EventsAsync(response, Chunk("reply"), Chunk(finish: "stop"), "[DONE]"));
        run.Producer("m1", Settings(server.Url));
        run.Cell("c0000000010", "m1", "line one\nline two\n", crlfOnDisk: true);

        var (exit, _, _) = await run.MakeAsync("m1");

        Assert.Equal(0, exit);
        Assert.Equal("line one\nline two\n", Assert.Single(server.Requests).Json["messages"]![0]!["content"]!.GetValue<string>());
    }

    [Fact]
    public async Task The_order_is_random_by_the_seed_and_the_same_for_the_same_seed()
    {
        run.Producer("m1", Settings("http://127.0.0.1:9"));
        for (var i = 0; i < 12; i++)
        {
            run.Cell($"c00000001{i:00}", "m1", $"prompt {i}\n");
        }

        static List<string> Order(string output) => [.. output.Split('\n').Where(line => line.StartsWith("would make ", StringComparison.Ordinal)).Select(line => line.Trim())];

        var ledger = Order((await run.MakeAsync("m1", "--dry-run", "--order", "ledger")).Output);
        var first = Order((await run.MakeAsync("m1", "--dry-run", "--seed", "42")).Output);
        var second = Order((await run.MakeAsync("m1", "--dry-run", "--seed", "42")).Output);
        var other = Order((await run.MakeAsync("m1", "--dry-run", "--seed", "43")).Output);

        Assert.Equal(12, ledger.Count);
        Assert.Equal(first, second);
        Assert.NotEqual(ledger, first);
        Assert.NotEqual(first, other);
        Assert.Equal(ledger.Order(), first.Order());

        // Without --seed the seed of the manifest is used, and it is printed.
        Assert.Contains("seed 20261208", (await run.MakeAsync("m1", "--dry-run")).Output);
        Assert.False(Directory.Exists(Path.Combine(run.Folder, "attempts")));
    }

    [Fact]
    public async Task The_local_model_of_the_folder_sends_every_setting_of_its_file_as_the_server_reads_it()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder is not null && !File.Exists(Path.Combine(folder.FullName, "producers", "qwen3-5-9b-local.json")))
        {
            folder = folder.Parent;
        }

        if (folder is null)
        {
            Assert.Skip("producers/qwen3-5-9b-local.json was not found above the test program.");
        }

        await using var server = await StubServer.StartAsync(async (_, response) =>
            await StubServer.EventsAsync(response, Chunk("reply"), Chunk(finish: "stop"), UsageChunk, "[DONE]"));
        var settings = JsonNode.Parse(File.ReadAllText(Path.Combine(folder.FullName, "producers", "qwen3-5-9b-local.json")))!.AsObject();
        settings["url"] = server.Url + "/v1";
        settings.Remove("maxPromptCharacters");
        run.Producer("qwen3-5-9b-local", settings);
        run.Cell("c0000000014", "qwen3-5-9b-local", "prompt\n");

        var (exit, output, error) = await run.MakeAsync("qwen3-5-9b-local");

        Assert.True(exit == 0, output + error);
        var body = Assert.Single(server.Requests).Json;
        if (Environment.GetEnvironmentVariable("ATTEMPT_TESTS_BODY_OUT") is { Length: > 0 } dump)
        {
            File.WriteAllText(dump, body.ToJsonString(new System.Text.Json.JsonSerializerOptions { WriteIndented = true }));
        }

        // The fields of the file, in the names of the request body: maxTokens as max_tokens, the fields of extra as they stand, the driver's own settings left out.
        Assert.Equal(settings["model"]!.GetValue<string>(), body["model"]!.GetValue<string>());
        Assert.Equal(settings["temperature"]!.GetValue<double>(), body["temperature"]!.GetValue<double>());
        Assert.Equal(settings["seed"]!.GetValue<long>(), body["seed"]!.GetValue<long>());
        Assert.Equal(settings["maxTokens"]!.GetValue<int>(), body["max_tokens"]!.GetValue<int>());
        Assert.Null(body["maxTokens"]);
        foreach (var (name, value) in settings["extra"]!.AsObject().Where(pair => pair.Key is not ("timeoutSeconds" or "maxToolCalls" or "reasoningTokensInOutput" or "headers")))
        {
            Assert.True(JsonNode.DeepEquals(value, body[name]), name);
        }

        Assert.Null(body["timeoutSeconds"]);
        Assert.Null(body["maxToolCalls"]);
        Assert.Null(body["tools"]);
        Assert.True(body["stream"]!.GetValue<bool>());
    }

    [Fact]
    public async Task A_local_server_is_costed_by_machine_time()
    {
        await using var server = await StubServer.StartAsync(async (_, response) =>
            await StubServer.EventsAsync(response, Chunk("reply"), Chunk(finish: "stop"), UsageChunk, "[DONE]"));
        var settings = Settings(server.Url);
        settings["channel"] = "local";
        settings.Remove("apiKeyVariable");
        settings.Remove("prices");
        settings["machine"] = new JsonObject { ["watts"] = 3_600_000, ["usdPerKwh"] = 1 };
        run.Producer("m1", settings);
        var attempt = run.Cell("c0000000011", "m1", "prompt\n")[0];

        var (exit, _, _) = await run.MakeAsync("m1");

        Assert.Equal(0, exit);
        Assert.False(Assert.Single(server.Requests).Headers.ContainsKey("Authorization"));
        var row = run.Row(attempt);
        Assert.Equal("machine", row["costBasis"]);

        // 3.6 MW at 1 USD per kWh is one USD per second: the cost equals the seconds.
        Assert.InRange(Math.Abs(double.Parse(row["seconds"], CultureInfo.InvariantCulture) - double.Parse(row["costUsd"], CultureInfo.InvariantCulture)), 0, 0.001);
    }

    [Fact]
    public async Task A_producer_file_with_a_key_or_without_its_variable_is_refused()
    {
        var settings = Settings("http://127.0.0.1:9");
        settings["apiKeyVariable"] = "ATTEMPT_TESTS_UNSET_VARIABLE";
        run.Producer("m1", settings);
        run.Cell("c0000000012", "m1", "prompt\n");
        var (exit, _, error) = await run.MakeAsync("m1");
        Assert.Equal(2, exit);
        Assert.Contains("ATTEMPT_TESTS_UNSET_VARIABLE", error);

        settings = Settings("http://127.0.0.1:9");
        settings["extra"] = new JsonObject { ["headers"] = new JsonObject { ["x-test"] = "sk-not-a-real-key" } };
        run.Producer("m1", settings);
        (exit, _, error) = await run.MakeAsync("m1");
        Assert.Equal(2, exit);
        Assert.Contains("key is never in a producer file", error);
    }
}

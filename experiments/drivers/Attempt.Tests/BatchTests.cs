using System.Text.Json.Nodes;
using Experiments.Drivers.Attempts.Channels;
using Microsoft.AspNetCore.Http;

namespace Experiments.Drivers.Attempts.Tests;

/// <summary>
/// The protocol <c>anthropic-batch</c> against a stub of the Message Batches API: the rounds, the row of
/// an attempt, the loop of <c>tools</c>, and what is left of a call that ended before its batch did.
/// </summary>
public sealed class BatchTests : IDisposable
{
    private const string KeyVariable = "ATTEMPT_TESTS_BATCH_KEY";

    private readonly TestRun run = new();

    public BatchTests()
    {
        Environment.SetEnvironmentVariable(KeyVariable, "key-of-the-test");
        ToolLoopTests.JudgeAndCorpus(run);
    }

    public void Dispose() => run.Dispose();

    /// <summary>The vendor: batches in the order they were created, each ended after a number of questions, and the result of every request by the test.</summary>
    private sealed class Vendor(Func<string, JsonObject, JsonObject> resultOf) : IAsyncDisposable
    {
        private StubServer? server;

        public List<(string Id, List<(string CustomId, JsonObject Params)> Requests)> Batches { get; } = [];

        /// <summary>Answers a POST in place of the vendor where it returns true. The batch exists already.</summary>
        public Func<HttpResponse, Task<bool>>? OnCreate { get; set; }

        /// <summary>Whether a batch has ended when it is asked for.</summary>
        public Func<string, bool> Ended { get; set; } = _ => true;

        public string Url => server!.Url;

        public IReadOnlyList<Received> Requests => server!.Requests;

        public int Posts => Requests.Count(request => request.Method == "POST");

        public static async Task<Vendor> StartAsync(Func<string, JsonObject, JsonObject> resultOf)
        {
            var vendor = new Vendor(resultOf);
            vendor.server = await StubServer.StartAsync(vendor.AnswerAsync);
            return vendor;
        }

        public void Create(IEnumerable<(string, JsonObject)> requests)
        {
            lock (Batches)
            {
                Batches.Add(($"msgbatch_{Batches.Count + 1}", [.. requests]));
            }
        }

        private JsonObject State(string id)
        {
            var ended = Ended(id);
            var count = Batches.Single(batch => batch.Id == id).Requests.Count;
            return new JsonObject
            {
                ["id"] = id,
                ["type"] = "message_batch",
                ["processing_status"] = ended ? "ended" : "in_progress",
                ["request_counts"] = new JsonObject { ["processing"] = ended ? 0 : count, ["succeeded"] = ended ? count : 0, ["errored"] = 0, ["canceled"] = 0, ["expired"] = 0 },
                ["created_at"] = DateTime.UtcNow.ToString("O"),
            };
        }

        private async Task AnswerAsync(Received received, HttpResponse response)
        {
            Assert.Equal("key-of-the-test", received.Headers["x-api-key"]);
            Assert.Equal("2026-10-21", received.Headers["anthropic-version"]);
            const string Root = "/v1/messages/batches";
            if (received.Method == "POST")
            {
                Assert.Equal(Root, received.Path);
                Create(received.Json["requests"]!.AsArray().Select(item => (item!["custom_id"]!.GetValue<string>(), item["params"]!.AsObject())));
                if (OnCreate is null || !await OnCreate(response))
                {
                    await response.WriteAsync(State(Batches[^1].Id).ToJsonString());
                }
            }
            else if (received.Path == Root)
            {
                await response.WriteAsync(new JsonObject { ["data"] = new JsonArray([.. Batches.AsEnumerable().Reverse().Select(batch => (JsonNode)State(batch.Id))]), ["has_more"] = false }.ToJsonString());
            }
            else if (received.Path.EndsWith("/results", StringComparison.Ordinal))
            {
                // The vendor gives the results in any order: here the last first.
                var id = received.Path.Split('/')[^2];
                foreach (var (name, parameters) in Batches.Single(batch => batch.Id == id).Requests.AsEnumerable().Reverse())
                {
                    await response.WriteAsync(new JsonObject { ["custom_id"] = name, ["result"] = resultOf(name, parameters) }.ToJsonString() + "\n");
                }
            }
            else
            {
                await response.WriteAsync(State(received.Path.Split('/')[^1]).ToJsonString());
            }
        }

        public ValueTask DisposeAsync() => server!.DisposeAsync();
    }

    private static JsonObject Settings(string url, JsonObject? extra = null)
    {
        extra ??= [];
        extra["pollSeconds"] = 0.01;
        extra["thinking"] = new JsonObject { ["type"] = "adaptive" };
        return new JsonObject
        {
            ["kind"] = "model",
            ["channel"] = "api-batch",
            ["protocol"] = "anthropic-batch",
            ["url"] = url,
            ["model"] = "vendor-model-1",
            ["maxTokens"] = 64000,
            ["effort"] = "high",
            ["apiKeyVariable"] = KeyVariable,
            ["prices"] = new JsonObject { ["date"] = "2026-01-01", ["source"] = "test", ["usdPerMillionIn"] = 2, ["usdPerMillionOut"] = 10 },
            ["extra"] = extra,
        };
    }

    private static JsonObject Succeeded(string stopReason, params JsonObject[] content) => new()
    {
        ["type"] = "succeeded",
        ["message"] = new JsonObject
        {
            ["id"] = "msg_1",
            ["type"] = "message",
            ["role"] = "assistant",
            ["model"] = "vendor-model-1",
            ["content"] = new JsonArray([.. content]),
            ["stop_reason"] = stopReason,
            ["usage"] = new JsonObject { ["input_tokens"] = 1000, ["output_tokens"] = 200, ["output_tokens_details"] = new JsonObject { ["thinking_tokens"] = 90 } },
        },
    };

    private static JsonObject Thinking() => new() { ["type"] = "thinking", ["thinking"] = "a summary", ["signature"] = "c2ln" };

    private static JsonObject Says(string text) => new() { ["type"] = "text", ["text"] = text };

    private static JsonObject Check(string id, string reply) => new() { ["type"] = "tool_use", ["id"] = id, ["name"] = "check", ["input"] = new JsonObject { ["reply"] = reply } };

    private static string PromptOf(JsonObject parameters) => parameters["messages"]![0]!["content"]!.GetValue<string>();

    private static int Turn(JsonObject parameters) => (parameters["messages"]!.AsArray().Count + 1) / 2;

    private string JournalText(string producer) => File.ReadAllText(Path.Combine(run.Folder, "work", "batches", producer + ".json"));

    private async Task<(int Exit, string Output, string Error)> MakeUntilAsync(CancellationToken cancellation, string producer, ToolLoopTests.StubJudge? judge = null)
    {
        var output = new StringWriter();
        var error = new StringWriter();
        var exit = await Cli.RunAsync(["make", run.Folder, "--producer", producer], output, error, cancellation, judge is null ? null : judge.StartAsync);
        return (exit, output.ToString(), error.ToString());
    }

    [Fact]
    public async Task The_attempts_of_a_call_go_out_as_one_batch_and_fill_their_rows_without_a_time()
    {
        await using var vendor = await Vendor.StartAsync((_, parameters) => Succeeded("end_turn", Thinking(), Says("reply to " + PromptOf(parameters))));
        var questions = 0;
        vendor.Ended = _ => ++questions > 3;
        run.Producer("b1", Settings(vendor.Url));
        var first = run.Cell("c0000001001", "b1", "first\n", attempts: 2);
        var second = run.Cell("c0000001002", "b1", "second\n")[0];

        var (exit, output, error) = await run.MakeAsync("b1");

        Assert.True(exit == 0, output + error);
        var batch = Assert.Single(vendor.Batches);
        Assert.Equal([.. first.Append(second).Select(attempt => attempt + "-r1").Order()], batch.Requests.Select(request => request.CustomId).Order());

        // The request of the protocol anthropic, but for the stream.
        var body = batch.Requests[0].Params;
        Assert.Equal(["max_tokens", "messages", "model", "output_config", "thinking"], body.Select(pair => pair.Key).Order());
        Assert.Equal("high", body["output_config"]!["effort"]!.GetValue<string>());

        Assert.Equal("reply to first\n", run.Reply(first[1]));
        Assert.Equal("reply to second\n", run.Reply(second));
        var row = run.Row(second);
        Assert.Equal(("ok", "api-batch", "vendor-model-1"), (row["status"], row["channel"], row["model"]));
        Assert.Equal((string.Empty, string.Empty), (row["seconds"], row["secondsToFirstToken"]));
        Assert.NotEqual(string.Empty, row["startedUtc"]);
        Assert.Equal(("1000", "200", "90"), (row["tokensIn"], row["tokensOut"], row["tokensReasoning"]));
        Assert.Equal(("0.004", "list price"), (row["costUsd"], row["costBasis"]));
        Assert.Equal("batch msgbatch_1", row["note"]);
        Assert.DoesNotContain("-r1", JournalText("b1"));
    }

    [Fact]
    public async Task The_loop_of_tools_takes_as_many_rounds_as_its_longest_attempt()
    {
        await using var vendor = await Vendor.StartAsync((_, parameters) => (PromptOf(parameters), Turn(parameters)) switch
        {
            ("long\n", 1) => Succeeded("tool_use", Thinking(), Says("Checking."), Check("toolu_1", ToolLoopTests.Answer)),
            ("long\n", 2) => Succeeded("tool_use", Check("toolu_2", ToolLoopTests.Answer + "fixed")),
            _ => Succeeded("end_turn", Says(ToolLoopTests.Answer)),
        });
        run.Producer("b1", Settings(vendor.Url));
        var longer = run.Cell("c0000001011", "b1", "long\n", variant: "tools")[0];
        var shorter = run.Cell("c0000001012", "b1", "short\n", variant: "tools")[0];
        var plain = run.Cell("c0000001013", "b1", "plain\n")[0];
        var judge = new ToolLoopTests.StubJudge();

        var (exit, output, error) = await run.MakeAsync(judge.StartAsync, "b1");

        Assert.True(exit == 0, output + error);
        Assert.Equal([3, 1, 1], vendor.Batches.Select(batch => batch.Requests.Count));
        Assert.Null(vendor.Batches[0].Requests.Single(request => request.CustomId == plain + "-r1").Params["tools"]);
        Assert.Equal(2, judge.Calls.Count);

        // The turn goes back as it came, thinking and its signature included.
        var messages = vendor.Batches[1].Requests[0].Params["messages"]!.AsArray();
        Assert.Equal(new JsonArray(Thinking(), Says("Checking."), Check("toolu_1", ToolLoopTests.Answer)).ToJsonString(), messages[1]!["content"]!.ToJsonString());
        Assert.Contains("- `FindB`: failed.", messages[2]!["content"]![0]!["content"]!.GetValue<string>());

        var row = run.Row(longer);
        Assert.Equal(("ok", "3000", "600", "0.012", string.Empty), (row["status"], row["tokensIn"], row["tokensOut"], row["costUsd"], row["seconds"]));
        Assert.StartsWith("requests 3, check 2, search_documentation 0, tool seconds ", row["note"]);
        Assert.EndsWith("batch msgbatch_1; batch msgbatch_2; batch msgbatch_3", row["note"]);
        Assert.StartsWith("requests 1, check 0", run.Row(shorter)["note"]);
        Assert.False(Directory.Exists(Path.Combine(run.Folder, "work", "batches", "tools", longer)));
    }

    [Fact]
    public async Task A_call_that_ended_before_its_batch_is_taken_up_without_a_second_request()
    {
        await using var vendor = await Vendor.StartAsync((_, parameters) => Turn(parameters) == 1 && PromptOf(parameters) == "checks\n"
            ? Succeeded("tool_use", Check("toolu_1", ToolLoopTests.Answer))
            : Succeeded("end_turn", Says(ToolLoopTests.Answer)));
        run.Producer("b1", Settings(vendor.Url));
        var checks = run.Cell("c0000001021", "b1", "checks\n", variant: "tools")[0];
        var plain = run.Cell("c0000001022", "b1", "plain\n")[0];
        var judge = new ToolLoopTests.StubJudge();

        // The second batch does not end while the first call runs.
        using var interrupt = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        var resumed = false;
        vendor.Ended = id =>
        {
            if (id == "msgbatch_2" && !resumed)
            {
                interrupt.CancelAfter(20);
                return false;
            }

            return true;
        };
        var (exit, output, _) = await MakeUntilAsync(interrupt.Token, "b1", judge);

        Assert.Equal(3, exit);
        Assert.Contains("stopped: the call was interrupted", output);
        Assert.Contains("1 of them have requests in batches on record", output);
        Assert.Equal("ok", run.Row(plain)["status"]);
        Assert.Equal(string.Empty, run.Row(checks)["status"]);
        Assert.NotEqual(string.Empty, run.Row(checks)["startedUtc"]);

        resumed = true;
        (exit, output, var error) = await run.MakeAsync(judge.StartAsync, "b1");

        Assert.True(exit == 0, output + error);
        Assert.Equal(2, vendor.Posts);
        Assert.Single(judge.Calls);
        Assert.Contains("1 attempts are in batches an earlier call sent", output);
        var row = run.Row(checks);
        Assert.Equal(("ok", "2000"), (row["status"], row["tokensIn"]));
        Assert.StartsWith("requests 2, check 1", row["note"]);
    }

    [Fact]
    public async Task A_request_without_a_reply_is_failed_with_no_cost_and_is_made_again_on_demand()
    {
        var again = false;
        await using var vendor = await Vendor.StartAsync((_, parameters) => again ? Succeeded("end_turn", Says("now")) : PromptOf(parameters) switch
        {
            "errored\n" => new JsonObject { ["type"] = "errored", ["error"] = new JsonObject { ["type"] = "error", ["error"] = new JsonObject { ["type"] = "invalid_request_error", ["message"] = "no such field" } } },
            "expired\n" => new JsonObject { ["type"] = "expired" },
            "cut\n" => Succeeded("max_tokens", Says("half")),
            _ => Succeeded("refusal"),
        });
        run.Producer("b1", Settings(vendor.Url));
        var errored = run.Cell("c0000001031", "b1", "errored\n")[0];
        var expired = run.Cell("c0000001032", "b1", "expired\n")[0];
        var cut = run.Cell("c0000001033", "b1", "cut\n")[0];
        var refusal = run.Cell("c0000001034", "b1", "refusal\n")[0];

        var (exit, _, _) = await run.MakeAsync("b1");

        Assert.Equal(3, exit);
        Assert.Equal(("failed", "0", "0", "0"), (run.Row(errored)["status"], run.Row(errored)["tokensIn"], run.Row(errored)["tokensOut"], run.Row(errored)["costUsd"]));
        Assert.StartsWith("cause: the API reported invalid_request_error: no such field; not billed; batch msgbatch_1", run.Row(errored)["note"]);
        Assert.StartsWith("cause: the batch reached its 24 hours", run.Row(expired)["note"]);
        Assert.Equal(("truncated", "half"), (run.Row(cut)["status"], run.Reply(cut)));
        Assert.Equal(("ok", "batch msgbatch_1; stop_reason=refusal"), (run.Row(refusal)["status"], run.Row(refusal)["note"]));

        again = true;
        (exit, var output, var error) = await run.MakeAsync("b1", "--retry-failed");

        Assert.True(exit == 0, output + error);
        Assert.Equal([4, 2], vendor.Batches.Select(batch => batch.Requests.Count));
        Assert.Equal("ok", run.Row(errored)["status"]);
        Assert.StartsWith("earlier requests: 1 failed, 0 refused, 0 interrupted, tokensIn 0, tokensOut 0, costUsd 0; batch msgbatch_2", run.Row(errored)["note"]);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task A_batch_whose_creation_got_no_answer_is_looked_for_before_anything_is_sent(bool created)
    {
        await using var vendor = await Vendor.StartAsync((_, _) => Succeeded("end_turn", Says("reply")));
        vendor.OnCreate = async response =>
        {
            if (!created)
            {
                vendor.Batches.Clear();
            }

            // Another program of the same workspace sent a batch of the same size.
            vendor.Create([("another-r1", new JsonObject())]);
            response.StatusCode = 502;
            await response.WriteAsync("bad gateway");
            return true;
        };
        run.Producer("b1", Settings(vendor.Url));
        var attempt = run.Cell("c0000001041", "b1", "prompt\n")[0];

        var (exit, output, error) = await run.MakeAsync("b1");

        Assert.True(exit == 3, output + error);
        Assert.Contains("Whether it was created is not known", output);
        Assert.NotEqual(string.Empty, run.Row(attempt)["startedUtc"]);

        vendor.OnCreate = null;
        (exit, output, error) = await run.MakeAsync("b1");

        Assert.True(exit == 0, output + error);
        Assert.Equal(created ? 1 : 2, vendor.Posts);
        Assert.Contains(created ? "it is the batch msgbatch_1" : "it was not created", output);
        Assert.Equal("ok", run.Row(attempt)["status"]);
        Assert.DoesNotContain("interrupted", run.Row(attempt)["note"]);
    }

    [Fact]
    public async Task A_batch_the_vendor_does_not_take_leaves_the_rows_as_they_were()
    {
        await using var vendor = await Vendor.StartAsync((_, _) => Succeeded("end_turn", Says("reply")));
        vendor.OnCreate = async response =>
        {
            response.StatusCode = 401;
            await response.WriteAsync("""{"type":"error","error":{"type":"authentication_error","message":"invalid x-api-key"}}""");
            return true;
        };
        run.Producer("b1", Settings(vendor.Url));
        var attempt = run.Cell("c0000001051", "b1", "prompt\n")[0];

        var (exit, _, error) = await run.MakeAsync("b1");

        Assert.Equal(2, exit);
        Assert.Contains("HTTP 401", error);
        Assert.Equal((string.Empty, string.Empty), (run.Row(attempt)["status"], run.Row(attempt)["startedUtc"]));
        Assert.DoesNotContain("customId", JournalText("b1"));
    }

    [Fact]
    public async Task A_judge_that_fails_costs_one_attempt_and_the_others_go_on_in_the_next_call()
    {
        await using var vendor = await Vendor.StartAsync((_, parameters) => Turn(parameters) == 1
            ? Succeeded("tool_use", Check("toolu_1", ToolLoopTests.Answer))
            : Succeeded("end_turn", Says(ToolLoopTests.Answer)));
        run.Producer("b1", Settings(vendor.Url));
        var attempts = run.Cell("c0000001061", "b1", "prompt\n", attempts: 3, variant: "tools");

        var (exit, output, _) = await run.MakeAsync(new ToolLoopTests.StubJudge(exitCode: 1).StartAsync, "b1");

        Assert.Equal(3, exit);
        Assert.Contains("stopped: a tool could not be run", output);
        Assert.Single(attempts, attempt => run.Row(attempt)["status"] == "failed");
        Assert.Equal(2, attempts.Count(attempt => run.Row(attempt)["status"].Length == 0 && run.Row(attempt)["startedUtc"].Length > 0));

        (exit, output, var error) = await run.MakeAsync(new ToolLoopTests.StubJudge().StartAsync, "b1");

        Assert.True(exit == 0, output + error);
        Assert.Equal([3, 2], vendor.Batches.Select(batch => batch.Requests.Count));
        Assert.Equal(2, attempts.Count(attempt => run.Row(attempt)["status"] == "ok"));
    }

    [Fact]
    public async Task Settings_a_batch_does_not_take_and_a_second_call_send_nothing()
    {
        await using var vendor = await Vendor.StartAsync((_, _) => Succeeded("end_turn", Says("reply")));
        run.Cell("c0000001071", "b1", "prompt\n");
        foreach (var (name, value) in new (string, JsonNode)[] { ("timeoutSeconds", 60), ("speed", "fast"), ("fallbacks", "default") })
        {
            run.Producer("b1", Settings(vendor.Url, new JsonObject { [name] = value }));
            var (exit, _, error) = await run.MakeAsync("b1", "--dry-run");
            Assert.Equal(2, exit);
            Assert.Contains(name == "fallbacks" ? "fallback" : name, error);
        }

        run.Producer("b1", Settings(vendor.Url));
        using (BatchJournal.Open(RunFolder.Open(run.Folder, null, null), "b1"))
        {
            var (exit, _, error) = await run.MakeAsync("b1");
            Assert.Equal(2, exit);
            Assert.Contains("Another call of the driver", error);
        }

        Assert.Empty(vendor.Requests);
    }

    [Fact]
    public void A_round_is_cut_at_the_bounds_of_the_vendor_and_every_request_has_a_name_the_vendor_takes()
    {
        Assert.Equal([[1, 2], [3], [90], [4, 5]], AnthropicBatchChannel.Cut([1, 2, 3, 90, 4, 5], item => item * 10L, maxCount: 2, maxBytes: 100));
        Assert.Equal("c27ac0948e8-claude-fable-5-2-api-batch-1-r11", AnthropicBatchChannel.CustomId("c27ac0948e8-claude-fable-5-2-api-batch-1", 11));
        var hashed = AnthropicBatchChannel.CustomId("c27ac0948e8-model.with.dots-1", 1);
        Assert.Matches("^[a-zA-Z0-9_-]{1,64}$", hashed);
        Assert.NotEqual(hashed, AnthropicBatchChannel.CustomId("c27ac0948e8-model.with.dots-1", 2));
    }
}

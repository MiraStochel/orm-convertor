using System.Globalization;
using System.Text.Json.Nodes;
using Experiments.Drivers.Attempts.Channels;
using Experiments.Drivers.Shared;
using Microsoft.AspNetCore.Http;

namespace Experiments.Drivers.Attempts.Tests;

/// <summary>
/// The variant <c>tools</c>: the loop of tool calls over both protocols against stub servers, with a
/// stub standing in for the judge that the tool <c>check</c> starts, and the refusals of the channels
/// that do not serve the variant.
/// </summary>
public sealed class ToolLoopTests : IDisposable
{
    private const string KeyVariable = "ATTEMPT_TESTS_TOOLS_KEY";

    private readonly TestRun run = new();

    public ToolLoopTests()
    {
        Environment.SetEnvironmentVariable(KeyVariable, "key-of-the-test");
        JudgeAndCorpus(run);
    }

    /// <summary>The folder of the experiments, as the tool check finds it above the inputs: the settings of the judges, the program they require, an input with two items, and the corpus.</summary>
    internal static void JudgeAndCorpus(TestRun run)
    {
        Directory.CreateDirectory(Path.Combine(run.Root, "judge", "dotnet"));
        File.WriteAllText(Path.Combine(run.Root, "judge", "dotnet", "Judge.dll"), string.Empty);
        File.WriteAllText(Path.Combine(run.Root, "judge", "judges.json"), """
            { "judges": [
              { "name": "dotnet", "targets": [ "Dapper", "EFCore", "NHibernate" ], "command": "dotnet", "arguments": [ "judge/dotnet/Judge.dll" ], "requires": [ "judge/dotnet/Judge.dll" ], "batch": false },
              { "name": "java", "targets": [ "Hibernate", "EclipseLink", "MyBatis" ], "command": "bash", "arguments": [ "judge/java/judge.sh" ], "requires": [ "judge/dotnet/Judge.dll" ], "batch": true }
            ] }
            """);
        var input = Path.Combine(run.Root, "inputs", "set", "In");
        Directory.CreateDirectory(input);
        File.WriteAllText(Path.Combine(input, "input.json"), """{ "id": "In", "source": "Dapper", "items": [ { "name": "FindA" }, { "name": "FindB" } ] }""");

        // The corpus of the documentation the tool search_documentation reads, as exp corpus fetch leaves it.
        run.Corpus();
    }

    public void Dispose() => run.Dispose();

    /// <summary>A streamed turn of the OpenAI form that calls one tool with the given arguments.</summary>
    private static string[] OpenAiToolCall(string id, string name, JsonObject arguments, int promptTokens, int completionTokens) =>
    [
        new JsonObject { ["model"] = "served-model", ["choices"] = new JsonArray(new JsonObject { ["index"] = 0, ["delta"] = new JsonObject { ["role"] = "assistant", ["content"] = "Searching." } }) }.ToJsonString(),
        new JsonObject { ["choices"] = new JsonArray(new JsonObject { ["index"] = 0, ["delta"] = new JsonObject { ["tool_calls"] = new JsonArray(new JsonObject { ["index"] = 0, ["id"] = id, ["type"] = "function", ["function"] = new JsonObject { ["name"] = name, ["arguments"] = arguments.ToJsonString() } }) } }) }.ToJsonString(),
        """{"choices":[{"index":0,"delta":{},"finish_reason":"tool_calls"}]}""",
        Usage(promptTokens, completionTokens),
        "[DONE]",
    ];

    [Fact]
    public async Task OpenAi_search_documentation_returns_passages_of_the_documentation_of_the_target()
    {
        await using var server = await StubServer.StartAsync(async (received, response) =>
            await StubServer.EventsAsync(response, received.Json["messages"]!.AsArray().Count == 1
                ? OpenAiToolCall("call_s", "search_documentation", new JsonObject { ["query"] = "like wildcard" }, 1000, 50)
                : OpenAiFinal(Answer, 2000, 300)));
        run.Producer("m1", OpenAiSettings(server.Url));
        var attempt = run.Cell("c0000000901", "m1", "Translate this.\n", variant: "tools")[0];
        var judge = new StubJudge();

        var (exit, output, error) = await run.MakeAsync(judge.StartAsync, "m1");

        Assert.True(exit == 0, output + error);
        Assert.Empty(judge.Calls);
        var result = server.Requests[1].Json["messages"]![2]!["content"]!.GetValue<string>();
        Assert.StartsWith("Passages of the EF Core test documentation, the best match first:\n\n### Excerpt 1: docs/guide.md - Querying", result);
        Assert.Contains("EF.Functions.Like(p.Name, \"a%\")", result);
        Assert.Contains("```csharp\n", result);
        Assert.DoesNotContain("ORMConvertor", result);
        Assert.StartsWith("requests 2, check 0, search_documentation 1, tool seconds ", run.Row(attempt)["note"]);
        var turns = JsonNode.Parse(File.ReadAllText(run.AttemptFile(attempt, "turns.json")))!;
        Assert.Equal(["check", "search_documentation"], turns["tools"]!.AsArray().Select(tool => tool!["name"]!.GetValue<string>()));
        Assert.Equal(result, turns["turns"]![0]!["results"]![0]!["content"]!.GetValue<string>());
    }

    [Fact]
    public async Task Anthropic_search_documentation_of_a_target_without_documentation_says_so_and_an_empty_query_is_answered()
    {
        static string[] Calls(params (string Id, string Query)[] calls)
        {
            var events = new List<string>
            {
                """message_start|{"type":"message_start","message":{"model":"vendor-model-1","usage":{"input_tokens":300,"output_tokens":1}}}""",
            };
            for (var i = 0; i < calls.Length; i++)
            {
                events.Add("content_block_start|" + new JsonObject { ["type"] = "content_block_start", ["index"] = i, ["content_block"] = new JsonObject { ["type"] = "tool_use", ["id"] = calls[i].Id, ["name"] = "search_documentation", ["input"] = new JsonObject() } }.ToJsonString());
                events.Add("content_block_delta|" + new JsonObject { ["type"] = "content_block_delta", ["index"] = i, ["delta"] = new JsonObject { ["type"] = "input_json_delta", ["partial_json"] = new JsonObject { ["query"] = calls[i].Query }.ToJsonString() } }.ToJsonString());
                events.Add("content_block_stop|" + new JsonObject { ["type"] = "content_block_stop", ["index"] = i }.ToJsonString());
            }

            events.Add("""message_delta|{"type":"message_delta","delta":{"stop_reason":"tool_use"},"usage":{"output_tokens":40}}""");
            events.Add("""message_stop|{"type":"message_stop"}""");
            return [.. events];
        }

        await using var server = await StubServer.StartAsync(async (received, response) =>
            await StubServer.EventsAsync(response, received.Json["messages"]!.AsArray().Count == 1
                ? Calls(("toolu_1", "resultType map"), ("toolu_2", "  "))
                : AnthropicFinal(Answer)));
        run.Producer("a1", AnthropicSettings(server.Url));
        var attempt = run.Cell("c0000000902", "a1", "Translate this.\n", target: "MyBatis", variant: "tools")[0];

        var (exit, output, error) = await run.MakeAsync(new StubJudge().StartAsync, "a1");

        Assert.True(exit == 0, output + error);
        var results = server.Requests[1].Json["messages"]![2]!["content"]!.AsArray();
        Assert.Equal("No documentation of the target framework is available to this tool. Nothing was searched.", results[0]!["content"]!.GetValue<string>());
        Assert.Equal("The call carries no argument `query` with words to search for. Nothing was searched.", results[1]!["content"]!.GetValue<string>());
        Assert.StartsWith("requests 2, check 0, search_documentation 2, tool seconds ", run.Row(attempt)["note"]);
    }

    [Fact]
    public async Task A_corpus_that_is_not_on_disk_stops_the_call_before_any_request()
    {
        await using var server = await StubServer.StartAsync(async (_, response) => await StubServer.EventsAsync(response, OpenAiFinal(Answer, 1, 1)));
        File.Delete(Path.Combine(run.Root, "corpus", "EFCore", "samples", "Like.cs"));
        run.Producer("m1", OpenAiSettings(server.Url));
        run.Cell("c0000000903", "m1", "prompt\n", variant: "tools");

        var (exit, _, error) = await run.MakeAsync(new StubJudge().StartAsync, "m1");

        Assert.Equal(2, exit);
        Assert.Contains("The tool search_documentation needs the corpus of the documentation. The corpus of EFCore is not complete on disk (1 files): corpus/EFCore/samples/Like.cs: missing.", error);
        Assert.Contains("exp corpus fetch", error);
        Assert.Empty(server.Requests);

        // A manifest that is not the one the run records stops the call the same way.
        run.Corpus();
        var manifest = JsonNode.Parse(File.ReadAllText(Path.Combine(run.Folder, "run.json")))!.AsObject();
        manifest["corpus"] = new JsonObject { ["manifest"] = "prompts/corpus.json", ["sha256"] = new string('0', 64) };
        File.WriteAllText(Path.Combine(run.Folder, "run.json"), manifest.ToJsonString());
        (exit, _, error) = await run.MakeAsync(new StubJudge().StartAsync, "m1");
        Assert.Equal(2, exit);
        Assert.Contains("run.json records " + new string('0', 64), error);
        Assert.Empty(server.Requests);

        // Without any manifest the call stops too.
        File.Delete(Path.Combine(run.Root, "prompts", "corpus.json"));
        (exit, _, error) = await run.MakeAsync(new StubJudge().StartAsync, "m1");
        Assert.Equal(2, exit);
        Assert.Contains("prompts/corpus.json was not found", error.Replace('\\', '/'));
        Assert.Empty(server.Requests);
    }

    internal const string Answer = "FILE: A.cs | CSharpEntity\n```csharp\nclass A { }\n```\nREPORT:\n```json\n{ \"model\": \"m\" }\n```\n";

    /// <summary>
    /// What stands in for the judge: it reads the reply of the scratch attempt and writes a verdict
    /// whose fields of the reference hold values no result may show. A reply that says "fixed" agrees.
    /// </summary>
    internal sealed class StubJudge(int exitCode = 0)
    {
        public List<JudgeProcess> Calls { get; } = [];

        public List<string> Replies { get; } = [];

        public Task<int> StartAsync(JudgeProcess process, CancellationToken cancellation)
        {
            Calls.Add(process);
            var arguments = process.Arguments.ToList();
            if (arguments.Contains("--batch"))
            {
                arguments = [.. File.ReadAllText(Path.Combine(process.WorkingDirectory, arguments[^1])).TrimEnd('\n').Split('\t')];
                arguments.Insert(0, "judge/java/judge.sh");
            }

            var attempt = Path.GetFileName(arguments[2]);
            var reply = File.ReadAllText(Path.Combine(process.WorkingDirectory, arguments[2], "reply.md"));
            Replies.Add(reply);
            if (exitCode != 0)
            {
                return Task.FromResult(exitCode);
            }

            var schema = Feedback.SchemaOf(attempt, normalized: true);
            var fixedReply = reply.Contains("fixed", StringComparison.Ordinal);
            var verdict = new JsonObject
            {
                ["attempt"] = attempt,
                ["reached"] = 3,
                ["verdict"] = "ran",
                ["errors"] = new JsonArray(),
                ["notes"] = new JsonArray("the reference gives integer"),
                ["items"] = new JsonArray(
                    new JsonObject { ["name"] = "FindA", ["status"] = "agrees", ["expected"] = 4711, ["actual"] = 4711, ["missingRows"] = new JsonArray(), ["extraRows"] = new JsonArray(), ["error"] = null, ["sql"] = $"SELECT * FROM [{schema}].[A]" },
                    new JsonObject
                    {
                        ["name"] = "FindB",
                        ["status"] = fixedReply ? "agrees" : "failed",
                        ["expected"] = 4712,
                        ["actual"] = null,
                        ["missingRows"] = new JsonArray(new JsonArray(98765, "secret row")),
                        ["extraRows"] = new JsonArray(),
                        ["error"] = fixedReply ? null : $"Invalid object name '{schema}.B'.",
                        ["sql"] = null,
                    }),
            };
            File.WriteAllText(Path.Combine(process.WorkingDirectory, arguments[arguments.IndexOf("--out") + 1]), verdict.ToJsonString());
            return Task.FromResult(0);
        }
    }

    private JsonObject OpenAiSettings(string url, JsonObject? extra = null) => new()
    {
        ["kind"] = "model",
        ["channel"] = "api",
        ["protocol"] = "openai",
        ["url"] = url,
        ["model"] = "asked-model",
        ["maxTokens"] = 4096,
        ["apiKeyVariable"] = KeyVariable,
        ["prices"] = new JsonObject { ["date"] = "2026-01-01", ["source"] = "test", ["usdPerMillionIn"] = 2, ["usdPerMillionOut"] = 10 },
        ["extra"] = extra ?? [],
    };

    private JsonObject AnthropicSettings(string url, JsonObject? extra = null) => new()
    {
        ["kind"] = "model",
        ["channel"] = "api",
        ["protocol"] = "anthropic",
        ["url"] = url,
        ["model"] = "vendor-model-1",
        ["maxTokens"] = 64000,
        ["apiKeyVariable"] = KeyVariable,
        ["prices"] = new JsonObject { ["date"] = "2026-01-01", ["source"] = "test", ["usdPerMillionIn"] = 4, ["usdPerMillionOut"] = 20 },
        ["extra"] = extra ?? new JsonObject { ["thinking"] = new JsonObject { ["type"] = "adaptive" } },
    };

    private static string Usage(int promptTokens, int completionTokens) =>
        new JsonObject { ["choices"] = new JsonArray(), ["usage"] = new JsonObject { ["prompt_tokens"] = promptTokens, ["completion_tokens"] = completionTokens } }.ToJsonString();

    /// <summary>A streamed turn of the OpenAI form that calls <c>check</c>, its arguments in two fragments.</summary>
    private static string[] OpenAiCall(string text, string id, string reply, int promptTokens, int completionTokens)
    {
        var arguments = new JsonObject { ["reply"] = reply }.ToJsonString();
        var half = arguments.Length / 2;
        return
        [
            new JsonObject { ["model"] = "served-model", ["choices"] = new JsonArray(new JsonObject { ["index"] = 0, ["delta"] = new JsonObject { ["role"] = "assistant", ["content"] = text } }) }.ToJsonString(),
            new JsonObject { ["choices"] = new JsonArray(new JsonObject { ["index"] = 0, ["delta"] = new JsonObject { ["tool_calls"] = new JsonArray(new JsonObject { ["index"] = 0, ["id"] = id, ["type"] = "function", ["function"] = new JsonObject { ["name"] = "check", ["arguments"] = arguments[..half] } }) } }) }.ToJsonString(),
            new JsonObject { ["choices"] = new JsonArray(new JsonObject { ["index"] = 0, ["delta"] = new JsonObject { ["tool_calls"] = new JsonArray(new JsonObject { ["index"] = 0, ["function"] = new JsonObject { ["arguments"] = arguments[half..] } }) } }) }.ToJsonString(),
            """{"choices":[{"index":0,"delta":{},"finish_reason":"tool_calls"}]}""",
            Usage(promptTokens, completionTokens),
            "[DONE]",
        ];
    }

    private static string[] OpenAiFinal(string text, int promptTokens, int completionTokens) =>
    [
        new JsonObject { ["model"] = "served-model", ["choices"] = new JsonArray(new JsonObject { ["index"] = 0, ["delta"] = new JsonObject { ["content"] = text } }) }.ToJsonString(),
        """{"choices":[{"index":0,"delta":{},"finish_reason":"stop"}]}""",
        Usage(promptTokens, completionTokens),
        "[DONE]",
    ];

    /// <summary>A tier of the price list applies to the input of one request: the second request of the loop is above it, the first and the sum are not what decides.</summary>
    [Fact]
    public async Task A_higher_price_tier_is_applied_per_request_of_the_loop()
    {
        await using var server = await StubServer.StartAsync(async (received, response) =>
            await StubServer.EventsAsync(response, received.Json["messages"]!.AsArray().Count == 1
                ? OpenAiCall("Let me check.", "call_a", Answer, 1000, 100)
                : OpenAiFinal(Answer, 2000, 300)));
        var settings = OpenAiSettings(server.Url);
        settings["prices"]!["above"] = new JsonObject { ["inputTokens"] = 1500, ["usdPerMillionIn"] = 20, ["usdPerMillionOut"] = 100 };
        run.Producer("tiered", settings);
        var attempt = run.Cell("c0000000509", "tiered", "Translate this.\n", variant: "tools")[0];

        var (exit, output, error) = await run.MakeAsync(new StubJudge().StartAsync, "tiered");

        // 1000 × 2 + 100 × 10 below the tier, 2000 × 20 + 300 × 100 above it: 0.003 + 0.07 USD. The sums would give 0.1.
        Assert.True(exit == 0, output + error);
        Assert.Equal(("3000", "400", "0.073"), (run.Row(attempt)["tokensIn"], run.Row(attempt)["tokensOut"], run.Row(attempt)["costUsd"]));
    }

    [Fact]
    public async Task OpenAi_one_call_of_check_then_the_final_answer()
    {
        await using var server = await StubServer.StartAsync(async (received, response) =>
            await StubServer.EventsAsync(response, received.Json["messages"]!.AsArray().Count == 1
                ? OpenAiCall("Let me check.", "call_a", Answer, 1000, 100)
                : OpenAiFinal(Answer.Replace("class A { }", "class A { } // fixed"), 2000, 300)));
        run.Producer("m1", OpenAiSettings(server.Url));
        var attempt = run.Cell("c0000000501", "m1", "Translate this.\n", variant: "tools")[0];
        var judge = new StubJudge();

        var (exit, output, error) = await run.MakeAsync(judge.StartAsync, "m1");

        Assert.True(exit == 0, output + error);
        Assert.Equal(2, server.Requests.Count);
        var first = server.Requests[0].Json;
        Assert.Equal(["check", "search_documentation"], first["tools"]!.AsArray().Select(declared => declared!["function"]!["name"]!.GetValue<string>()));
        var tool = first["tools"]![0]!;
        Assert.Equal(("function", "check"), (tool["type"]!.GetValue<string>(), tool["function"]!["name"]!.GetValue<string>()));
        Assert.Equal("reply", tool["function"]!["parameters"]!["required"]![0]!.GetValue<string>());
        Assert.Single(first["messages"]!.AsArray());

        // The second request carries the assistant turn with its call and the result as a tool message.
        var messages = server.Requests[1].Json["messages"]!.AsArray();
        Assert.Equal(3, messages.Count);
        Assert.Equal("Translate this.\n", messages[0]!["content"]!.GetValue<string>());
        Assert.Equal(("assistant", "Let me check."), (messages[1]!["role"]!.GetValue<string>(), messages[1]!["content"]!.GetValue<string>()));
        var call = Assert.Single(messages[1]!["tool_calls"]!.AsArray())!;
        Assert.Equal(("call_a", "check"), (call["id"]!.GetValue<string>(), call["function"]!["name"]!.GetValue<string>()));
        Assert.Equal(Answer, JsonNode.Parse(call["function"]!["arguments"]!.GetValue<string>())!["reply"]!.GetValue<string>());
        Assert.Equal(("tool", "call_a"), (messages[2]!["role"]!.GetValue<string>(), messages[2]!["tool_call_id"]!.GetValue<string>()));
        var result = messages[2]!["content"]!.GetValue<string>();
        Assert.Contains("- `FindA`: agrees.", result);
        Assert.Contains("- `FindB`: failed. Invalid object name '{{schema}}.B'.", result);
        foreach (var leak in new[] { "4711", "4712", "98765", "secret row", "SELECT", "the reference gives", "x_c0000000501" })
        {
            Assert.DoesNotContain(leak, result, StringComparison.OrdinalIgnoreCase);
        }

        // The judge was started as exp judge starts it: from the folder of the experiments, relative paths, normalized.
        var process = Assert.Single(judge.Calls);
        Assert.Equal(Path.GetFullPath(run.Root), process.WorkingDirectory);
        Assert.Equal("dotnet", process.FileName);
        Assert.Equal(
            ["judge/dotnet/Judge.dll", "inputs/set/In", $"runs/2026-01-01-test/work/tools/{attempt}-check-1", "--target", "EFCore",
             "--out", $"runs/2026-01-01-test/work/tools/{attempt}-check-1.normalized.json", "--normalize", "--work", "runs/2026-01-01-test/work/tools/judge"],
            process.Arguments);
        Assert.Equal(Answer, Assert.Single(judge.Replies));

        // One row for the attempt: the final text is the reply, the tokens are the sums over the requests.
        Assert.Contains("// fixed", run.Reply(attempt));
        var row = run.Row(attempt);
        Assert.Equal("ok", row["status"]);
        Assert.Equal(("3000", "400"), (row["tokensIn"], row["tokensOut"]));
        Assert.Equal("0.01", row["costUsd"]);
        Assert.StartsWith("requests 2, check 1, search_documentation 0, tool seconds ", row["note"]);
        Assert.NotEqual(string.Empty, row["secondsToFirstToken"]);
        Assert.True(double.Parse(row["seconds"], CultureInfo.InvariantCulture) >= double.Parse(row["secondsToFirstToken"], CultureInfo.InvariantCulture));

        // Every turn and every result is kept beside the reply.
        var turns = JsonNode.Parse(File.ReadAllText(run.AttemptFile(attempt, "turns.json")))!;
        Assert.Equal(10, turns["maxToolCalls"]!.GetValue<int>());
        Assert.Equal("check", turns["tools"]![0]!["name"]!.GetValue<string>());
        var recorded = turns["turns"]!.AsArray();
        Assert.Equal(2, recorded.Count);
        Assert.Equal("tool_calls", recorded[0]!["stopReason"]!.GetValue<string>());
        Assert.Equal("call_a", recorded[0]!["toolCalls"]![0]!["id"]!.GetValue<string>());
        Assert.Equal(result, recorded[0]!["results"]![0]!["content"]!.GetValue<string>());
        Assert.Null(recorded[1]!["results"]);
        Assert.DoesNotContain("key-of-the-test", File.ReadAllText(run.AttemptFile(attempt, "turns.json")));
    }

    /// <summary>A model that reasons between its tool calls gets the reasoning of a turn back in the field the producer file names, and not at all where it names none.</summary>
    [Fact]
    public async Task OpenAi_the_reasoning_of_a_turn_is_sent_back_in_the_field_the_producer_file_names()
    {
        static string Reasoning(string text) =>
            new JsonObject { ["choices"] = new JsonArray(new JsonObject { ["index"] = 0, ["delta"] = new JsonObject { ["reasoning"] = text } }) }.ToJsonString();

        await using var server = await StubServer.StartAsync(async (received, response) =>
            await StubServer.EventsAsync(response, received.Json["messages"]!.AsArray().Count == 1
                ? [Reasoning("The key is composite, "), Reasoning("so I check the mapping."), .. OpenAiCall("Let me check.", "call_a", Answer, 1000, 100)]
                : OpenAiFinal(Answer, 2000, 300)));
        run.Producer("back", OpenAiSettings(server.Url, new JsonObject { ["reasoningField"] = "reasoning" }));
        run.Producer("plain", OpenAiSettings(server.Url));
        var back = run.Cell("c0000000510", "back", "Translate this.\n", variant: "tools")[0];
        var plain = run.Cell("c0000000511", "plain", "Translate this.\n", variant: "tools")[0];

        var (exit, output, error) = await run.MakeAsync(new StubJudge().StartAsync, "back");
        Assert.True(exit == 0, output + error);
        (exit, output, error) = await run.MakeAsync(new StubJudge().StartAsync, "plain");
        Assert.True(exit == 0, output + error);

        Assert.Equal(4, server.Requests.Count);
        var sentBack = server.Requests[1].Json["messages"]![1]!;
        Assert.Equal("The key is composite, so I check the mapping.", sentBack["reasoning"]!.GetValue<string>());
        Assert.Equal("Let me check.", sentBack["content"]!.GetValue<string>());
        Assert.Null(server.Requests[0].Json["reasoningField"]);
        var notSentBack = server.Requests[3].Json["messages"]![1]!.AsObject();
        Assert.False(notSentBack.ContainsKey("reasoning") || notSentBack.ContainsKey("reasoning_content"));

        // The reasoning is kept in the transcript of both attempts and in neither reply.
        Assert.DoesNotContain("composite", run.Reply(back) + run.Reply(plain));
    }

    [Fact]
    public async Task An_unknown_field_for_the_reasoning_stops_the_call_before_any_request()
    {
        await using var server = await StubServer.StartAsync(async (_, response) => await StubServer.EventsAsync(response, OpenAiFinal(Answer, 10, 10)));
        run.Producer("m1", OpenAiSettings(server.Url, new JsonObject { ["reasoningField"] = "thoughts" }));
        run.Cell("c0000000512", "m1", "Translate this.\n", variant: "tools");

        var (exit, output, error) = await run.MakeAsync(new StubJudge().StartAsync, "m1");

        Assert.Equal(2, exit);
        Assert.Contains("\"extra.reasoningField\" is reasoning or reasoning_content", output + error);
        Assert.Empty(server.Requests);
    }

    [Fact]
    public async Task OpenAi_the_bound_of_tool_calls_ends_the_attempt_as_truncated()
    {
        await using var server = await StubServer.StartAsync(async (received, response) =>
        {
            var turn = received.Json["messages"]!.AsArray().Count(message => message!["role"]!.GetValue<string>() == "assistant") + 1;
            await StubServer.EventsAsync(response, OpenAiCall($"draft {turn}", $"call_{turn}", Answer, 100, 10));
        });
        run.Producer("m1", OpenAiSettings(server.Url, new JsonObject { ["maxToolCalls"] = 2 }));
        var attempt = run.Cell("c0000000502", "m1", "Translate this.\n", variant: "tools")[0];
        var judge = new StubJudge();

        var (exit, output, error) = await run.MakeAsync(judge.StartAsync, "m1");

        Assert.True(exit == 0, output + error);
        Assert.Equal(3, server.Requests.Count);
        Assert.Equal(2, judge.Calls.Count);
        Assert.Null(server.Requests[0].Json["maxToolCalls"]);

        // The result of the second call says that no call is left. The model calls again: the attempt ends.
        var messages = server.Requests[2].Json["messages"]!.AsArray();
        Assert.DoesNotContain("no call is left", messages[2]!["content"]!.GetValue<string>());
        Assert.Contains(StreamingChannel.LastCall, messages[4]!["content"]!.GetValue<string>());
        var row = run.Row(attempt);
        Assert.Equal("truncated", row["status"]);
        Assert.Equal("draft 3", run.Reply(attempt));
        Assert.StartsWith("requests 3, check 2, search_documentation 0, tool seconds ", row["note"]);
        Assert.Contains("the bound of 2 tool calls (extra.maxToolCalls) was reached and the model called a tool again", row["note"]);
        Assert.Equal(("300", "30"), (row["tokensIn"], row["tokensOut"]));
    }

    [Fact]
    public async Task A_judge_that_ends_with_an_error_fails_the_attempt_and_stops_the_call()
    {
        await using var server = await StubServer.StartAsync(async (_, response) => await StubServer.EventsAsync(response, OpenAiCall("checking", "call_1", Answer, 100, 10)));
        run.Producer("m1", OpenAiSettings(server.Url));
        var first = run.Cell("c0000000503", "m1", "first\n", variant: "tools")[0];
        var second = run.Cell("c0000000504", "m1", "second\n", variant: "tools")[0];
        var judge = new StubJudge(exitCode: 1);

        var (exit, output, _) = await run.MakeAsync(judge.StartAsync, "m1", "--order", "ledger");

        Assert.Equal(3, exit);
        Assert.Contains("stopped: a tool could not be run", output);
        var row = run.Row(first);
        Assert.Equal("failed", row["status"]);
        Assert.Contains("the tool check could not be run: the judge 'dotnet' ended with the exit code 1", row["note"]);
        Assert.Contains("requests 1, check 1, search_documentation 0, tool seconds ", row["note"]);
        Assert.Equal("100", row["tokensIn"]);
        Assert.False(run.HasReply(first));
        Assert.True(File.Exists(Path.Combine(run.Folder, "work", "transcripts", first + ".turns.json")));
        Assert.Equal((string.Empty, string.Empty), (run.Row(second)["status"], run.Row(second)["startedUtc"]));
        Assert.Single(server.Requests);
    }

    [Fact]
    public async Task A_judge_that_is_not_built_stops_the_call_before_any_request()
    {
        await using var server = await StubServer.StartAsync(async (_, response) => await StubServer.EventsAsync(response, OpenAiFinal(Answer, 1, 1)));
        File.Delete(Path.Combine(run.Root, "judge", "dotnet", "Judge.dll"));
        run.Producer("m1", OpenAiSettings(server.Url));
        run.Cell("c0000000505", "m1", "prompt\n", variant: "tools");

        var (exit, _, error) = await run.MakeAsync(new StubJudge().StartAsync, "m1");

        Assert.Equal(2, exit);
        Assert.Contains("The tool check needs the judge of EFCore. The judge 'dotnet' was not found: judge/dotnet/Judge.dll is missing", error);
        Assert.Empty(server.Requests);
    }

    /// <summary>A judge whose settings say <c>batch</c> (the Java judge) is started once with a batch file of one line, as <c>exp judge</c> starts it.</summary>
    [Fact]
    public async Task A_batch_judge_gets_a_batch_file_of_one_judging()
    {
        await using var server = await StubServer.StartAsync(async (received, response) =>
            await StubServer.EventsAsync(response, received.Json["messages"]!.AsArray().Count == 1 ? OpenAiCall("checking", "call_1", Answer, 100, 10) : OpenAiFinal(Answer, 100, 10)));
        run.Producer("m1", OpenAiSettings(server.Url));
        var attempt = run.Cell("c0000000506", "m1", "prompt\n", target: "MyBatis", variant: "tools")[0];
        var judge = new StubJudge();

        var (exit, output, error) = await run.MakeAsync(judge.StartAsync, "m1");

        Assert.True(exit == 0, output + error);
        var process = Assert.Single(judge.Calls);
        Assert.Equal("bash", process.FileName);
        Assert.Equal(["judge/java/judge.sh", "--batch", $"runs/2026-01-01-test/work/tools/{attempt}-check-1.batch.tsv"], process.Arguments);
        Assert.Equal(
            $"inputs/set/In\truns/2026-01-01-test/work/tools/{attempt}-check-1\t--target\tMyBatis\t--out\truns/2026-01-01-test/work/tools/{attempt}-check-1.normalized.json\t--normalize\t--work\truns/2026-01-01-test/work/tools/judge\n",
            File.ReadAllText(Path.Combine(run.Root, "runs", "2026-01-01-test", "work", "tools", $"{attempt}-check-1.batch.tsv")));
        Assert.Contains("- `FindB`: failed.", server.Requests[1].Json["messages"]![2]!["content"]!.GetValue<string>());
    }

    /// <summary>The events of an Anthropic turn: a thinking block with its signature, a text block, and tool_use blocks whose input streams in fragments.</summary>
    private static string[] AnthropicCalls(int inputTokens, params (string Id, string Reply)[] calls)
    {
        var events = new List<string>
        {
            "message_start|" + new JsonObject { ["type"] = "message_start", ["message"] = new JsonObject { ["model"] = "vendor-model-1", ["usage"] = new JsonObject { ["input_tokens"] = inputTokens, ["cache_read_input_tokens"] = 100, ["output_tokens"] = 1 } } }.ToJsonString(),
            """content_block_start|{"type":"content_block_start","index":0,"content_block":{"type":"thinking","thinking":""}}""",
            """content_block_delta|{"type":"content_block_delta","index":0,"delta":{"type":"thinking_delta","thinking":"I will check "}}""",
            """content_block_delta|{"type":"content_block_delta","index":0,"delta":{"type":"thinking_delta","thinking":"the answer."}}""",
            """content_block_delta|{"type":"content_block_delta","index":0,"delta":{"type":"signature_delta","signature":"c2lnbmF0dXJl"}}""",
            """content_block_stop|{"type":"content_block_stop","index":0}""",
            """content_block_start|{"type":"content_block_start","index":1,"content_block":{"type":"text","text":""}}""",
            """content_block_delta|{"type":"content_block_delta","index":1,"delta":{"type":"text_delta","text":"Checking."}}""",
            """content_block_stop|{"type":"content_block_stop","index":1}""",
        };
        for (var i = 0; i < calls.Length; i++)
        {
            var index = i + 2;
            var input = new JsonObject { ["reply"] = calls[i].Reply }.ToJsonString();
            events.Add("content_block_start|" + new JsonObject { ["type"] = "content_block_start", ["index"] = index, ["content_block"] = new JsonObject { ["type"] = "tool_use", ["id"] = calls[i].Id, ["name"] = "check", ["input"] = new JsonObject() } }.ToJsonString());
            events.Add("content_block_delta|" + new JsonObject { ["type"] = "content_block_delta", ["index"] = index, ["delta"] = new JsonObject { ["type"] = "input_json_delta", ["partial_json"] = input[..5] } }.ToJsonString());
            events.Add("content_block_delta|" + new JsonObject { ["type"] = "content_block_delta", ["index"] = index, ["delta"] = new JsonObject { ["type"] = "input_json_delta", ["partial_json"] = input[5..] } }.ToJsonString());
            events.Add("content_block_stop|" + new JsonObject { ["type"] = "content_block_stop", ["index"] = index }.ToJsonString());
        }

        events.Add("""message_delta|{"type":"message_delta","delta":{"stop_reason":"tool_use"},"usage":{"output_tokens":80}}""");
        events.Add("""message_stop|{"type":"message_stop"}""");
        return [.. events];
    }

    private static string[] AnthropicFinal(string text) =>
    [
        """message_start|{"type":"message_start","message":{"model":"vendor-model-1","usage":{"input_tokens":900,"output_tokens":1}}}""",
        """content_block_start|{"type":"content_block_start","index":0,"content_block":{"type":"text","text":""}}""",
        "content_block_delta|" + new JsonObject { ["type"] = "content_block_delta", ["index"] = 0, ["delta"] = new JsonObject { ["type"] = "text_delta", ["text"] = text } }.ToJsonString(),
        """content_block_stop|{"type":"content_block_stop","index":0}""",
        """message_delta|{"type":"message_delta","delta":{"stop_reason":"end_turn"},"usage":{"output_tokens":200}}""",
        """message_stop|{"type":"message_stop"}""",
    ];

    [Fact]
    public async Task Anthropic_one_call_with_thinking_sent_back_unchanged()
    {
        await using var server = await StubServer.StartAsync(async (received, response) =>
            await StubServer.EventsAsync(response, received.Json["messages"]!.AsArray().Count == 1
                ? AnthropicCalls(500, ("toolu_1", Answer))
                : AnthropicFinal(Answer + "fixed\n")));
        run.Producer("a1", AnthropicSettings(server.Url));
        var attempt = run.Cell("c0000000601", "a1", "Translate this.\n", variant: "tools")[0];
        var judge = new StubJudge();

        var (exit, output, error) = await run.MakeAsync(judge.StartAsync, "a1");

        Assert.True(exit == 0, output + error);
        Assert.Equal(2, server.Requests.Count);
        Assert.Equal(["check", "search_documentation"], server.Requests[0].Json["tools"]!.AsArray().Select(declared => declared!["name"]!.GetValue<string>()));
        var tool = server.Requests[0].Json["tools"]![0]!;
        Assert.Equal("check", tool["name"]!.GetValue<string>());
        Assert.Equal("object", tool["input_schema"]!["type"]!.GetValue<string>());
        Assert.Equal("adaptive", server.Requests[1].Json["thinking"]!["type"]!.GetValue<string>());
        Assert.Null(server.Requests[1].Json["maxToolCalls"]);

        var messages = server.Requests[1].Json["messages"]!.AsArray();
        Assert.Equal(3, messages.Count);
        var content = messages[1]!["content"]!.AsArray();
        Assert.Equal("assistant", messages[1]!["role"]!.GetValue<string>());
        Assert.Equal(
            """[{"type":"thinking","thinking":"I will check the answer.","signature":"c2lnbmF0dXJl"},{"type":"text","text":"Checking."},{"type":"tool_use","id":"toolu_1","name":"check","input":{"reply":""" + JsonValue.Create(Answer).ToJsonString() + "}}]",
            content.ToJsonString());
        var result = Assert.Single(messages[2]!["content"]!.AsArray())!;
        Assert.Equal(("user", "tool_result", "toolu_1"), (messages[2]!["role"]!.GetValue<string>(), result["type"]!.GetValue<string>(), result["tool_use_id"]!.GetValue<string>()));
        Assert.Contains("- `FindB`: failed. Invalid object name '{{schema}}.B'.", result["content"]!.GetValue<string>());

        var row = run.Row(attempt);
        Assert.Equal("ok", row["status"]);
        Assert.EndsWith("fixed\n", run.Reply(attempt));
        Assert.DoesNotContain("I will check", run.Reply(attempt));
        Assert.Equal(("1500", "280", "100"), (row["tokensIn"], row["tokensOut"], row["tokensCacheRead"]));
        Assert.StartsWith("requests 2, check 1, search_documentation 0, tool seconds ", row["note"]);
        Assert.DoesNotContain("I will check", File.ReadAllText(run.AttemptFile(attempt, "turns.json")));
        Assert.Contains("I will check the answer.", File.ReadAllText(Path.Combine(run.Folder, "work", "transcripts", attempt + ".reasoning.md")));
    }

    [Fact]
    public async Task Anthropic_a_call_beyond_the_bound_in_one_turn_is_not_run()
    {
        await using var server = await StubServer.StartAsync(async (received, response) =>
            await StubServer.EventsAsync(response, received.Json["messages"]!.AsArray().Count == 1
                ? AnthropicCalls(500, ("toolu_1", Answer), ("toolu_2", Answer + "fixed"))
                : AnthropicFinal(Answer)));
        run.Producer("a1", AnthropicSettings(server.Url, new JsonObject { ["maxToolCalls"] = 1 }));
        var attempt = run.Cell("c0000000602", "a1", "Translate this.\n", variant: "tools")[0];
        var judge = new StubJudge();

        var (exit, output, error) = await run.MakeAsync(judge.StartAsync, "a1");

        Assert.True(exit == 0, output + error);
        Assert.Single(judge.Calls);
        var results = server.Requests[1].Json["messages"]![2]!["content"]!.AsArray();
        Assert.Equal(["toolu_1", "toolu_2"], results.Select(result => result!["tool_use_id"]!.GetValue<string>()));
        Assert.EndsWith(StreamingChannel.LastCall, results[0]!["content"]!.GetValue<string>());
        Assert.Equal(StreamingChannel.NoCallLeft, results[1]!["content"]!.GetValue<string>());
        Assert.Equal("ok", run.Row(attempt)["status"]);
        Assert.StartsWith("requests 2, check 1, search_documentation 0, tool seconds ", run.Row(attempt)["note"]);
    }

    [Fact]
    public async Task A_client_does_not_serve_the_variant_tools()
    {
        run.Producer("c1", new JsonObject
        {
            ["kind"] = "model",
            ["channel"] = "subscription",
            ["protocol"] = "client",
            ["model"] = "m",
            ["extra"] = new JsonObject { ["command"] = "no-such-client" },
        });
        run.Cell("c0000000701", "c1", "prompt\n", variant: "tools");

        var (exit, _, error) = await run.MakeAsync("c1");

        Assert.Equal(2, exit);
        Assert.Contains("1 attempts of c1 are of the variant tools, which the protocol client does not serve", error);
    }

    [Fact]
    public async Task Another_variant_sends_no_tools()
    {
        await using var server = await StubServer.StartAsync(async (_, response) => await StubServer.EventsAsync(response, OpenAiFinal(Answer, 10, 10)));
        run.Producer("m1", OpenAiSettings(server.Url, new JsonObject { ["maxToolCalls"] = 3 }));
        var attempt = run.Cell("c0000000801", "m1", "prompt\n", variant: "schema")[0];

        var (exit, _, _) = await run.MakeAsync(new StubJudge().StartAsync, "m1");

        Assert.Equal(0, exit);
        var body = Assert.Single(server.Requests).Json;
        Assert.Null(body["tools"]);
        Assert.Null(body["maxToolCalls"]);
        Assert.False(File.Exists(run.AttemptFile(attempt, "turns.json")));
        Assert.DoesNotContain("requests", run.Row(attempt)["note"]);
    }
}

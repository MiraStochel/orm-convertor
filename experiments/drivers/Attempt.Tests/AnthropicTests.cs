using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Http;

namespace Experiments.Drivers.Attempts.Tests;

/// <summary>The protocol <c>anthropic</c> against a stub of the Messages API that streams the events of a message.</summary>
public sealed class AnthropicTests : IDisposable
{
    private const string KeyVariable = "ATTEMPT_TESTS_ANTHROPIC_KEY";

    private readonly TestRun run = new();

    public AnthropicTests() => Environment.SetEnvironmentVariable(KeyVariable, "key-of-the-test");

    public void Dispose() => run.Dispose();

    private JsonObject Settings(string url) => new()
    {
        ["kind"] = "model",
        ["channel"] = "api",
        ["protocol"] = "anthropic",
        ["url"] = url,
        ["model"] = "vendor-model-1",
        ["maxTokens"] = 64000,
        ["effort"] = "high",
        ["apiKeyVariable"] = KeyVariable,
        ["prices"] = new JsonObject { ["date"] = "2026-01-01", ["source"] = "test", ["usdPerMillionIn"] = 4, ["usdPerMillionOut"] = 20 },
        ["extra"] = new JsonObject { ["thinking"] = new JsonObject { ["type"] = "adaptive", ["display"] = "summarized" } },
    };

    private static string[] Message(string stopReason) =>
    [
        """message_start|{"type":"message_start","message":{"id":"msg_1","type":"message","role":"assistant","model":"vendor-model-1","content":[],"stop_reason":null,"usage":{"input_tokens":100,"cache_creation_input_tokens":300,"cache_read_input_tokens":600,"output_tokens":1}}}""",
        """content_block_start|{"type":"content_block_start","index":0,"content_block":{"type":"thinking","thinking":""}}""",
        """ping|{"type":"ping"}""",
        """content_block_delta|{"type":"content_block_delta","index":0,"delta":{"type":"thinking_delta","thinking":"a summary of the hidden reasoning"}}""",
        """content_block_delta|{"type":"content_block_delta","index":0,"delta":{"type":"signature_delta","signature":"c2ln"}}""",
        """content_block_stop|{"type":"content_block_stop","index":0}""",
        """content_block_start|{"type":"content_block_start","index":1,"content_block":{"type":"text","text":""}}""",
        """content_block_delta|{"type":"content_block_delta","index":1,"delta":{"type":"text_delta","text":"FILE: A.java | JavaEntity\n"}}""",
        """content_block_delta|{"type":"content_block_delta","index":1,"delta":{"type":"text_delta","text":"```java\nclass A {}\n```\n"}}""",
        """content_block_stop|{"type":"content_block_stop","index":1}""",
        "message_delta|{\"type\":\"message_delta\",\"delta\":{\"stop_reason\":\"" + stopReason + "\"},\"usage\":{\"output_tokens\":250,\"output_tokens_details\":{\"thinking_tokens\":90}}}",
        """message_stop|{"type":"message_stop"}""",
    ];

    [Fact]
    public async Task A_streamed_message_fills_the_row_with_the_usage_and_the_cache_tokens()
    {
        await using var server = await StubServer.StartAsync(async (_, response) => await StubServer.EventsAsync(response, Message("end_turn")));
        run.Producer("a1", Settings(server.Url));
        const string Prompt = "Translate this.\n";
        var attempt = run.Cell("c0000000101", "a1", Prompt)[0];

        var (exit, output, error) = await run.MakeAsync("a1");

        Assert.True(exit == 0, output + error);
        var request = Assert.Single(server.Requests);
        Assert.Equal("/v1/messages", request.Path);
        Assert.Equal("key-of-the-test", request.Headers["x-api-key"]);
        Assert.Equal("2026-10-21", request.Headers["anthropic-version"]);
        Assert.False(request.Headers.ContainsKey("anthropic-beta"));

        var body = request.Json;
        Assert.Equal("vendor-model-1", body["model"]!.GetValue<string>());
        Assert.Equal(64000, body["max_tokens"]!.GetValue<int>());
        Assert.True(body["stream"]!.GetValue<bool>());
        Assert.Equal("high", body["output_config"]!["effort"]!.GetValue<string>());
        Assert.Equal("adaptive", body["thinking"]!["type"]!.GetValue<string>());
        var message = Assert.Single(body["messages"]!.AsArray())!;
        Assert.Equal("user", message["role"]!.GetValue<string>());
        Assert.Equal(Prompt, message["content"]!.GetValue<string>());

        // No system prompt, no tool, no sampling parameter the file does not set, no cache marker, no fallback model.
        Assert.Null(body["system"]);
        Assert.Null(body["tools"]);
        Assert.Null(body["temperature"]);
        Assert.Null(body["fallbacks"]);
        Assert.DoesNotContain("cache_control", request.Body);

        Assert.Equal("FILE: A.java | JavaEntity\n```java\nclass A {}\n```\n", run.Reply(attempt));
        var row = run.Row(attempt);
        Assert.Equal("ok", row["status"]);
        Assert.Equal("vendor-model-1", row["model"]);

        // Every input token of the request, the cache-read and the cache-written ones included.
        Assert.Equal("1000", row["tokensIn"]);
        Assert.Equal("600", row["tokensCacheRead"]);
        Assert.Equal("300", row["tokensCacheWrite"]);
        Assert.Equal("250", row["tokensOut"]);
        Assert.Equal("90", row["tokensReasoning"]);

        // 1000 x 4 + 250 x 20 per million: the cache tokens at the plain input price.
        Assert.Equal("0.009", row["costUsd"]);
        Assert.Equal("list price", row["costBasis"]);
        Assert.NotEqual(string.Empty, row["secondsToFirstToken"]);

        Assert.DoesNotContain("hidden reasoning", run.Reply(attempt));
        Assert.Contains("hidden reasoning", File.ReadAllText(Path.Combine(run.Folder, "work", "transcripts", attempt + ".reasoning.md")));
    }

    [Fact]
    public async Task The_output_cap_as_the_stop_reason_is_truncated()
    {
        await using var server = await StubServer.StartAsync(async (_, response) => await StubServer.EventsAsync(response, Message("max_tokens")));
        run.Producer("a1", Settings(server.Url + "/v1"));
        var attempt = run.Cell("c0000000102", "a1", "prompt\n")[0];

        var (exit, _, _) = await run.MakeAsync("a1");

        Assert.Equal(0, exit);
        Assert.Equal("/v1/messages", Assert.Single(server.Requests).Path);
        Assert.Equal("truncated", run.Row(attempt)["status"]);
    }

    [Fact]
    public async Task An_error_of_the_api_is_a_failed_request()
    {
        await using var server = await StubServer.StartAsync(async (received, response) =>
        {
            if (received.Json["messages"]![0]!["content"]!.GetValue<string>().StartsWith("mid-stream", StringComparison.Ordinal))
            {
                await StubServer.EventsAsync(response, Message("end_turn")[0], """error|{"type":"error","error":{"type":"overloaded_error","message":"Overloaded"}}""");
                return;
            }

            response.StatusCode = 429;
            await response.WriteAsync("""{"type":"error","error":{"type":"rate_limit_error","message":"slow down"}}""");
        });
        run.Producer("a1", Settings(server.Url));
        var refused = run.Cell("c0000000103", "a1", "rate limited\n")[0];
        var broken = run.Cell("c0000000104", "a1", "mid-stream error\n")[0];

        var (exit, _, _) = await run.MakeAsync("a1", "--order", "ledger");

        Assert.Equal(3, exit);
        Assert.Equal("failed", run.Row(refused)["status"]);
        Assert.Contains("HTTP 429", run.Row(refused)["note"]);
        Assert.Contains("rate_limit_error", run.Row(refused)["note"]);

        // The stream had reported the input before it broke: the tokens and their cost stay in the row.
        var row = run.Row(broken);
        Assert.Equal("failed", row["status"]);
        Assert.Contains("overloaded_error", row["note"]);
        Assert.Equal("1000", row["tokensIn"]);
        Assert.NotEqual(string.Empty, row["costUsd"]);
    }

    [Fact]
    public async Task A_producer_file_that_adds_a_cache_marker_or_a_fallback_sends_nothing()
    {
        await using var server = await StubServer.StartAsync(async (_, response) => await StubServer.EventsAsync(response, Message("end_turn")));
        var settings = Settings(server.Url);
        settings["extra"] = new JsonObject { ["cache_control"] = new JsonObject { ["type"] = "ephemeral" } };
        run.Producer("a1", settings);
        run.Cell("c0000000105", "a1", "prompt\n");

        var (exit, _, error) = await run.MakeAsync("a1");
        Assert.Equal(2, exit);
        Assert.Contains("cache_control", error);

        settings = Settings(server.Url);
        settings["extra"] = new JsonObject { ["fallbacks"] = "default" };
        run.Producer("a1", settings);
        (exit, _, error) = await run.MakeAsync("a1");
        Assert.Equal(2, exit);
        Assert.Contains("fallback", error);
        Assert.Empty(server.Requests);
    }
}

using System.Net.Http.Headers;
using System.Text.Json.Nodes;

namespace Experiments.Drivers.Attempts.Channels;

/// <summary>
/// The protocol <c>anthropic</c>: the Messages API of the vendor, streamed. The request is one user
/// message with <c>max_tokens</c>, and <c>output_config.effort</c> where the producer file sets an
/// effort. It carries no system prompt, no tool, no cache marker and no fallback model: the model
/// that answers is the one the producer file names. In the variant <c>tools</c> the request declares
/// the driver's tools, a call streams as a <c>tool_use</c> block with <c>input_json_delta</c>
/// fragments, and the next request carries the assistant turn with every block as it came, thinking
/// blocks and their signatures included, and one <c>tool_result</c> block per result.
/// </summary>
internal sealed class AnthropicChannel(Producer producer) : StreamingChannel(producer)
{
    public const string DefaultUrl = "https://api.anthropic.com";

    public const string DefaultVersion = "2026-10-21";

    private static readonly HashSet<string> Settings = new(StringComparer.Ordinal)
    {
        "anthropicVersion", "anthropicBeta", "reasoningTokensInOutput", "timeoutSeconds", "headers", "maxToolCalls",
    };

    protected override ISet<string> DriverFields => Settings;

    protected override Uri Endpoint
    {
        get
        {
            var url = Producer.Url ?? DefaultUrl;
            return new Uri(url.EndsWith("/v1", StringComparison.Ordinal) ? url + "/messages" : url + "/v1/messages");
        }
    }

    public override Task PrepareAsync(RunFolder run, MakeOptions options, TextWriter output, CancellationToken cancellation)
    {
        if (Producer.Model is null)
        {
            throw new DriverException($"{Producer.File}: \"model\" is missing.");
        }

        if (Producer.MaxTokens is null)
        {
            throw new DriverException($"{Producer.File}: \"maxTokens\" is missing. The Messages API requires an output cap. The method sets it to the maximum of the model.");
        }

        if (Producer.ApiKeyVariable is null)
        {
            throw new DriverException($"{Producer.File}: \"apiKeyVariable\" is missing.");
        }

        if (Producer.Extra["fallbacks"] is not null)
        {
            throw new DriverException($"{Producer.File}: \"extra\" names fallback models. An attempt is answered by the model of the producer file or by none.");
        }

        return base.PrepareAsync(run, options, output, cancellation);
    }

    protected override JsonObject Body(JsonArray messages, JsonArray? tools)
    {
        var body = new JsonObject
        {
            ["model"] = Producer.Model,
            ["max_tokens"] = Producer.MaxTokens,
            ["messages"] = messages.DeepClone(),
        };

        if (tools is not null)
        {
            body["tools"] = tools.DeepClone();
        }

        if (Producer.Temperature is double temperature)
        {
            body["temperature"] = temperature;
        }

        if (Producer.Effort is not null)
        {
            body["output_config"] = new JsonObject { ["effort"] = Producer.Effort };
        }

        body["stream"] = true;
        return WithExtra(body);
    }

    protected override JsonArray Declare(IReadOnlyList<ToolSpec> tools) =>
        new([.. tools.Select(tool => (JsonNode)new JsonObject
        {
            ["name"] = tool.Name,
            ["description"] = tool.Description,
            ["input_schema"] = tool.Parameters.DeepClone(),
        })]);

    protected override IReadOnlyList<ToolCall> CallsOf(StreamState state, int request)
    {
        var calls = new List<ToolCall>();
        foreach (var (index, call) in state.Calls)
        {
            call.Id ??= $"toolu_{request}_{index}";
            if (state.Blocks.TryGetValue(index, out var block))
            {
                block["id"] = call.Id;
            }

            calls.Add(new ToolCall(call.Id, call.Name, call.Arguments.ToString()));
        }

        return calls;
    }

    protected override void AppendTurn(JsonArray messages, StreamState state, IReadOnlyList<(ToolCall Call, string Result)> results)
    {
        // The turn goes back as it came: every block in its order, thinking and redacted thinking
        // unchanged. Only a text block left empty is dropped, which the API does not take.
        var content = new JsonArray();
        foreach (var (_, block) in state.Blocks)
        {
            if (Json.Str(block, "type") == "text" && (Json.Str(block, "text") ?? string.Empty).Length == 0)
            {
                continue;
            }

            content.Add(block.DeepClone());
        }

        messages.Add(new JsonObject { ["role"] = "assistant", ["content"] = content });
        messages.Add(new JsonObject
        {
            ["role"] = "user",
            ["content"] = new JsonArray([.. results.Select(result => (JsonNode)new JsonObject
            {
                ["type"] = "tool_result",
                ["tool_use_id"] = result.Call.Id,
                ["content"] = result.Result,
            })]),
        });
    }

    protected override void Headers(HttpRequestHeaders headers)
    {
        headers.TryAddWithoutValidation("x-api-key", Producer.ApiKey());
        headers.TryAddWithoutValidation("anthropic-version", Producer.ExtraString("anthropicVersion") ?? DefaultVersion);
        var beta = Producer.ExtraString("anthropicBeta") ?? string.Join(",", Json.Strings(Producer.Extra, "anthropicBeta"));
        if (beta.Length > 0)
        {
            headers.TryAddWithoutValidation("anthropic-beta", beta);
        }
    }

    protected override void Handle(string? eventName, JsonObject data, StreamState state, Func<double> clock)
    {
        var index = (int)(Json.Long(data, "index") ?? 0);
        switch (Json.Str(data, "type") ?? eventName)
        {
            case "message_start":
                var message = Json.Obj(data, "message");
                state.Model = Json.Str(message, "model") ?? state.Model;
                if (Json.Obj(message, "usage") is { } first)
                {
                    Json.Merge(state.Usage, first);
                }

                break;

            case "content_block_start":
                // The block as it starts. The deltas below complete it, so that it can go back unchanged.
                if (Json.Obj(data, "content_block") is { } started)
                {
                    var block = started.DeepClone().AsObject();
                    state.Blocks[index] = block;
                    if (Json.Str(block, "type") == "tool_use")
                    {
                        var call = new StreamedCall { Id = Json.Str(block, "id"), Name = Json.Str(block, "name") ?? string.Empty };
                        if (Json.Obj(block, "input") is { Count: > 0 } whole)
                        {
                            call.Arguments.Append(whole.ToJsonString(Json.Compact));
                        }

                        state.Calls[index] = call;
                    }
                }

                break;

            case "content_block_delta":
                var delta = Json.Obj(data, "delta");
                var kind = Json.Str(delta, "type");
                state.Blocks.TryGetValue(index, out var current);

                // A signature closes a thinking block. It is no token of the reply.
                if (kind != "signature_delta" && state.FirstTokenSeconds is null)
                {
                    state.FirstTokenSeconds = clock();
                }

                switch (kind)
                {
                    case "text_delta":
                        var text = Json.Str(delta, "text");
                        state.Reply.Append(text);
                        Append(current, "text", text);
                        break;
                    case "thinking_delta":
                        var thinking = Json.Str(delta, "thinking");
                        state.Reasoning.Append(thinking);
                        Append(current, "thinking", thinking);
                        break;
                    case "signature_delta":
                        Append(current, "signature", Json.Str(delta, "signature"));
                        break;
                    case "input_json_delta":
                        if (state.Calls.TryGetValue(index, out var call))
                        {
                            call.Arguments.Append(Json.Str(delta, "partial_json"));
                        }

                        break;
                    case "citations_delta" when current is not null && Json.Obj(delta, "citation") is { } citation:
                        if (current["citations"] is not JsonArray citations)
                        {
                            current["citations"] = citations = [];
                        }

                        citations.Add(citation.DeepClone());
                        break;
                }

                break;

            case "content_block_stop":
                // The input of a tool call is whole now: the block that goes back carries it as an object.
                if (state.Blocks.TryGetValue(index, out var stopped) && state.Calls.TryGetValue(index, out var finished))
                {
                    var arguments = finished.Arguments.ToString();
                    stopped["input"] = Json.TryParse(arguments.Trim().Length == 0 ? "{}" : arguments) is JsonObject input ? input : new JsonObject();
                }

                break;

            case "message_delta":
                if (Json.Str(Json.Obj(data, "delta"), "stop_reason") is { } stop)
                {
                    state.StopReason = stop;
                }

                if (Json.Obj(Json.Obj(data, "delta"), "stop_details") is { } details && Json.Str(details, "category") is { } category)
                {
                    state.Notes.Add($"stop category {category}");
                }

                // The counts of this event are cumulative: a field given again replaces the earlier one.
                if (Json.Obj(data, "usage") is { } later)
                {
                    Json.Merge(state.Usage, later);
                }

                break;

            case "message_stop":
                state.Ended = true;
                break;

            case "error":
                var error = Json.Obj(data, "error");
                state.Error = $"the API reported {Json.Str(error, "type") ?? "an error"}: {Text.OneLine(Json.Str(error, "message"), 300)}";
                break;
        }

        static void Append(JsonObject? block, string field, string? piece)
        {
            if (block is not null && piece is not null)
            {
                block[field] = (Json.Str(block, field) ?? string.Empty) + piece;
            }
        }
    }

    protected override void Finish(StreamState state, AttemptOutcome outcome)
    {
        outcome.Version = Producer.Version;

        var plain = Json.Long(state.Usage, "input_tokens");
        var read = Json.Long(state.Usage, "cache_read_input_tokens");
        var written = Json.Long(state.Usage, "cache_creation_input_tokens");
        outcome.TokensIn = plain is null ? null : plain + (read ?? 0) + (written ?? 0);
        outcome.TokensCacheRead = read;
        outcome.TokensCacheWrite = written;
        outcome.TokensOut = Json.Long(state.Usage, "output_tokens");

        // Reported inside the output tokens, where the API reports the split at all.
        var split = Json.Obj(state.Usage, "output_tokens_details");
        outcome.TokensReasoning = Json.Long(split, "thinking_tokens") ?? Json.Long(split, "reasoning_tokens");

        if (state.Model is not null && Producer.Model is not null && state.Model != Producer.Model)
        {
            outcome.Notes.Add($"the API names the model {state.Model}, the producer file {Producer.Model}");
        }

        switch (state.StopReason)
        {
            case "max_tokens":
                outcome.Status = AttemptOutcome.Truncated;
                break;
            case "end_turn" or "stop_sequence" or "tool_use" or null:
                break;
            default:
                outcome.Notes.Add($"stop_reason={state.StopReason}");
                break;
        }
    }
}

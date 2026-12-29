using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json.Nodes;

namespace Experiments.Drivers.Attempts.Channels;

/// <summary>
/// The protocol <c>openai</c>: a chat completion of an OpenAI-compatible endpoint, streamed, with
/// the usage asked for in the last chunk. It serves a vendor's API (channel <c>api</c>) and a server
/// that runs open weights (channel <c>local</c>). In the variant <c>tools</c> the request declares
/// the tools as functions, a call streams as <c>delta.tool_calls</c>, and the next request carries
/// the assistant message with its calls and one <c>tool</c> message per result.
/// </summary>
internal sealed class OpenAiChannel(Producer producer) : StreamingChannel(producer)
{
    private static readonly HashSet<string> Settings = new(StringComparer.Ordinal) { "reasoningTokensInOutput", "timeoutSeconds", "headers", "maxToolCalls", "outputCapField", "reasoningField" };

    /// <summary>
    /// The field of an assistant message that takes the reasoning of its turn back in the next request
    /// of a loop of <c>tools</c>: <c>extra.reasoningField</c>, <c>reasoning</c> or <c>reasoning_content</c>.
    /// Null where the file names none: the reasoning is then not sent back. An endpoint of a model
    /// that reasons between its tool calls asks for it, and some reject a request without it.
    /// </summary>
    private string? ReasoningField => Producer.Extra["reasoningField"]?.ToString() switch
    {
        null => null,
        "reasoning" => "reasoning",
        "reasoning_content" => "reasoning_content",
        _ => throw new DriverException($"{Producer.File}: \"extra.reasoningField\" is reasoning or reasoning_content."),
    };

    /// <summary>The field of the request that carries the output cap: <c>max_tokens</c>, or the one <c>extra.outputCapField</c> names (<c>max_completion_tokens</c> for the reasoning models of the vendor of the protocol).</summary>
    private string OutputCapField => Producer.Extra["outputCapField"]?.ToString() switch
    {
        null or "max_tokens" => "max_tokens",
        "max_completion_tokens" => "max_completion_tokens",
        _ => throw new DriverException($"{Producer.File}: \"extra.outputCapField\" is max_tokens or max_completion_tokens."),
    };

    protected override ISet<string> DriverFields => Settings;

    protected override Uri Endpoint => new((Producer.Url ?? throw new DriverException($"{Producer.File}: \"url\" is missing.")) + "/chat/completions");

    public override void CheckSettings()
    {
        base.CheckSettings();
        _ = ReasoningField;
    }

    protected override JsonObject Body(JsonArray messages, JsonArray? tools)
    {
        var body = new JsonObject();
        if (Producer.Model is not null)
        {
            body["model"] = Producer.Model;
        }

        body["messages"] = messages.DeepClone();
        if (tools is not null)
        {
            body["tools"] = tools.DeepClone();
        }

        if (Producer.Temperature is double temperature)
        {
            body["temperature"] = temperature;
        }

        if (Producer.MaxTokens is int cap)
        {
            body[OutputCapField] = cap;
        }

        if (Producer.Seed is long seed)
        {
            body["seed"] = seed;
        }

        if (Producer.Effort is not null)
        {
            body["reasoning_effort"] = Producer.Effort;
        }

        body["stream"] = true;
        body["stream_options"] = new JsonObject { ["include_usage"] = true };
        return WithExtra(body);
    }

    protected override JsonArray Declare(IReadOnlyList<ToolSpec> tools) =>
        new([.. tools.Select(tool => (JsonNode)new JsonObject
        {
            ["type"] = "function",
            ["function"] = new JsonObject { ["name"] = tool.Name, ["description"] = tool.Description, ["parameters"] = tool.Parameters.DeepClone() },
        })]);

    protected override IReadOnlyList<ToolCall> CallsOf(StreamState state, int request)
    {
        var calls = new List<ToolCall>();
        foreach (var (index, call) in state.Calls)
        {
            call.Id ??= $"call_{request}_{index}";
            calls.Add(new ToolCall(call.Id, call.Name, call.Arguments.ToString()));
        }

        return calls;
    }

    protected override void AppendTurn(JsonArray messages, StreamState state, IReadOnlyList<(ToolCall Call, string Result)> results)
    {
        var text = state.Reply.ToString();
        var turn = new JsonObject
        {
            ["role"] = "assistant",
            ["content"] = text.Length > 0 ? text : null,
            ["tool_calls"] = new JsonArray([.. results.Select(result => (JsonNode)new JsonObject
            {
                ["id"] = result.Call.Id,
                ["type"] = "function",
                ["function"] = new JsonObject { ["name"] = result.Call.Name, ["arguments"] = result.Call.Arguments.Length > 0 ? result.Call.Arguments : "{}" },
            })]),
        };

        // The reasoning of the turn goes back as it streamed, where the producer file names the field that takes it.
        if (ReasoningField is { } field && state.Reasoning.Length > 0)
        {
            turn[field] = state.Reasoning.ToString();
        }

        messages.Add(turn);

        foreach (var (call, result) in results)
        {
            messages.Add(new JsonObject { ["role"] = "tool", ["tool_call_id"] = call.Id, ["content"] = result });
        }
    }

    protected override void Headers(HttpRequestHeaders headers)
    {
        if (Producer.ApiKey() is { } key)
        {
            headers.Authorization = new AuthenticationHeaderValue("Bearer", key);
        }
    }

    protected override void Handle(string? eventName, JsonObject data, StreamState state, Func<double> clock)
    {
        if (data["error"] is { } error)
        {
            state.Error = $"the endpoint reported an error: {Text.OneLine(Json.Str(error, "message") ?? error.ToJsonString(), 300)}";
            return;
        }

        if (Json.Str(data, "model") is { Length: > 0 } model)
        {
            state.Model = model;
        }

        if (Json.Str(data, "system_fingerprint") is { Length: > 0 } fingerprint)
        {
            state.Version = fingerprint;
        }

        if (data["usage"] is JsonObject usage)
        {
            Json.Merge(state.Usage, usage);
        }

        if (Json.Decimal(Json.Obj(data, "timings"), "predicted_per_second") is { } speed)
        {
            state.Notes.Add($"server: {speed.ToString("0.##", CultureInfo.InvariantCulture)} tokens/s");
        }

        if (Json.Arr(data, "choices") is not { Count: > 0 } choices || choices[0] is not JsonObject choice)
        {
            return;
        }

        var delta = Json.Obj(choice, "delta");
        var text = Json.Str(delta, "content");
        var reasoning = Json.Str(delta, "reasoning_content") ?? Json.Str(delta, "reasoning");
        var calls = Json.Arr(delta, "tool_calls");
        if ((text is { Length: > 0 } || reasoning is { Length: > 0 } || calls is { Count: > 0 }) && state.FirstTokenSeconds is null)
        {
            state.FirstTokenSeconds = clock();
        }

        state.Reply.Append(text);
        state.Reasoning.Append(reasoning);

        // A call streams in pieces under its index: the first piece carries the identifier and the
        // name, every piece a fragment of the arguments. A server that sends a call whole sends one piece.
        for (var position = 0; position < (calls?.Count ?? 0); position++)
        {
            if (calls![position] is not JsonObject piece)
            {
                continue;
            }

            var index = (int)(Json.Long(piece, "index") ?? position);
            if (!state.Calls.TryGetValue(index, out var call))
            {
                state.Calls[index] = call = new StreamedCall();
            }

            if (Json.Str(piece, "id") is { Length: > 0 } id)
            {
                call.Id = id;
            }

            var function = Json.Obj(piece, "function");
            if (Json.Str(function, "name") is { Length: > 0 } name && call.Name.Length == 0)
            {
                call.Name = name;
            }

            call.Arguments.Append(Json.Str(function, "arguments"));
        }

        if (Json.Str(choice, "finish_reason") is { Length: > 0 } finish)
        {
            state.StopReason = finish;
            state.Ended = true;
        }
    }

    protected override void Finish(StreamState state, AttemptOutcome outcome)
    {
        // The version the producer file names is the model's. The fingerprint of the server stands in only where the file names none.
        outcome.Version = Producer.Version ?? state.Version;
        outcome.TokensIn = Json.Long(state.Usage, "prompt_tokens");
        outcome.TokensOut = Json.Long(state.Usage, "completion_tokens");
        outcome.TokensReasoning = Json.Long(Json.Obj(state.Usage, "completion_tokens_details"), "reasoning_tokens");
        outcome.TokensCacheRead = Json.Long(Json.Obj(state.Usage, "prompt_tokens_details"), "cached_tokens");

        if (state.Ended && outcome.TokensOut is null)
        {
            outcome.Notes.Add("the endpoint reported no usage");
        }

        if (Producer.Channel == "local" && outcome.TokensOut is long made && outcome.Seconds is double total)
        {
            var generating = total - (outcome.SecondsToFirstToken ?? 0);
            if (generating > 0)
            {
                outcome.Notes.Add($"driver: {(made / generating).ToString("0.##", CultureInfo.InvariantCulture)} tokens/s after the first token");
            }
        }

        switch (state.StopReason)
        {
            case "length":
                outcome.Status = AttemptOutcome.Truncated;
                break;
            case "stop" or "tool_calls" or null:
                break;
            default:
                outcome.Notes.Add($"finish_reason={state.StopReason}");
                break;
        }
    }
}

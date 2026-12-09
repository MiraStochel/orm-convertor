using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json.Nodes;

namespace Experiments.Drivers.Attempts.Channels;

/// <summary>
/// The protocol <c>openai</c>: a chat completion of an OpenAI-compatible endpoint, streamed, with
/// the usage asked for in the last chunk. It serves a vendor's API (channel <c>api</c>) and a server
/// that runs open weights (channel <c>local</c>).
/// </summary>
internal sealed class OpenAiChannel(Producer producer) : StreamingChannel(producer)
{
    private static readonly HashSet<string> Settings = new(StringComparer.Ordinal) { "reasoningTokensInOutput", "timeoutSeconds", "headers" };

    protected override ISet<string> DriverFields => Settings;

    protected override Uri Endpoint => new((Producer.Url ?? throw new DriverException($"{Producer.File}: \"url\" is missing.")) + "/chat/completions");

    protected override JsonObject Body(string prompt)
    {
        var body = new JsonObject();
        if (Producer.Model is not null)
        {
            body["model"] = Producer.Model;
        }

        body["messages"] = new JsonArray(new JsonObject { ["role"] = "user", ["content"] = prompt });
        if (Producer.Temperature is double temperature)
        {
            body["temperature"] = temperature;
        }

        if (Producer.MaxTokens is int cap)
        {
            body["max_tokens"] = cap;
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
        if ((text is { Length: > 0 } || reasoning is { Length: > 0 }) && state.FirstTokenSeconds is null)
        {
            state.FirstTokenSeconds = clock();
        }

        state.Reply.Append(text);
        state.Reasoning.Append(reasoning);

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
            case "stop" or null:
                break;
            default:
                outcome.Notes.Add($"finish_reason={state.StopReason}");
                break;
        }
    }
}

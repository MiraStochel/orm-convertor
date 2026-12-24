using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

// A stand-in for a vendor's command-line client. It reads the prompt from its standard input,
// sends one Messages request to the address in ANTHROPIC_BASE_URL (or in the variable STUB_BASE_URL_VARIABLE
// names), with the context a real client adds around a prompt, and prints one JSON result.
// STUB_MODE changes what it sends or prints, so that a test can make the capture check refuse it.

var utf8 = new UTF8Encoding(false);
if (args.Contains("--version"))
{
    Console.WriteLine("9.9.9 (Stub Client)");
    return 0;
}

using var input = Console.OpenStandardInput();
using var buffer = new MemoryStream();
input.CopyTo(buffer);
var promptBytes = buffer.ToArray();
var prompt = utf8.GetString(promptBytes);
var mode = Environment.GetEnvironmentVariable("STUB_MODE") ?? "ok";

if (Environment.GetEnvironmentVariable("STUB_LOG") is { Length: > 0 } log)
{
    var seen = new JsonObject();
    foreach (var name in Environment.GetEnvironmentVariables().Keys.Cast<string>().Order(StringComparer.Ordinal))
    {
        if (name.StartsWith("ANTHROPIC_", StringComparison.OrdinalIgnoreCase) || name.StartsWith("SECRET_", StringComparison.OrdinalIgnoreCase) || name.StartsWith("STUB_", StringComparison.OrdinalIgnoreCase))
        {
            seen[name] = Environment.GetEnvironmentVariable(name);
        }
    }

    File.WriteAllText(log, new JsonObject
    {
        ["args"] = new JsonArray([.. args.Select(argument => (JsonNode)argument)]),
        ["workingDirectory"] = Environment.CurrentDirectory,
        ["stdinSha256"] = Convert.ToHexStringLower(SHA256.HashData(promptBytes)),
        ["environment"] = seen,
    }.ToJsonString(), utf8);
}

switch (mode)
{
    case "hang":
        Thread.Sleep(TimeSpan.FromSeconds(60));
        return 0;
    case "hang-after-output":
        // The model has begun: a message of the assistant is printed, then the client hangs until it is stopped.
        Console.OutputEncoding = utf8;
        Console.WriteLine(new JsonObject
        {
            ["type"] = "assistant",
            ["message"] = new JsonObject
            {
                ["model"] = "stub-model-1",
                ["content"] = new JsonArray { new JsonObject { ["type"] = "text", ["text"] = "FILE: A.cs | CSharpEntity\n```csharp\nclass A" } },
                ["usage"] = new JsonObject { ["input_tokens"] = 10, ["output_tokens"] = 4 },
            },
        }.ToJsonString());
        Console.Out.Flush();
        Thread.Sleep(TimeSpan.FromSeconds(60));
        return 0;
    case "exit":
        Console.Error.WriteLine("stub client: the usage window is used up");
        return 7;
    case "error":
        Console.WriteLine(new JsonObject { ["type"] = "result", ["subtype"] = "error_during_execution", ["is_error"] = true, ["result"] = "API Error: 529 overloaded" }.ToJsonString());
        return 0;
}

var variable = Environment.GetEnvironmentVariable("STUB_BASE_URL_VARIABLE") ?? "ANTHROPIC_BASE_URL";
var address = Environment.GetEnvironmentVariable(variable);
var reply = "stub reply without a request";

if (!string.IsNullOrEmpty(address))
{
    var content = new JsonArray
    {
        new JsonObject { ["type"] = "text", ["text"] = "<system-reminder>\nuserEmail: someone@example.org\n</system-reminder>" },
        new JsonObject { ["type"] = "text", ["text"] = mode == "altered-prompt" ? prompt + "\n(edited by the client)" : prompt },
    };
    if (mode == "extra-context")
    {
        content.Add(new JsonObject { ["type"] = "text", ["text"] = "Remember the notes of the project." });
    }

    // The settings the arguments and the environment ask for, as a real client sends them: STUB_MODE other-model falls back to another model.
    var effortIndex = Array.IndexOf(args, "--effort");
    var maxOutput = int.TryParse(Environment.GetEnvironmentVariable("STUB_MAX_OUTPUT"), out var cap) ? cap : 1000;
    var body = new JsonObject
    {
        ["model"] = mode == "other-model" ? "stub-model-fallback" : "stub-model-1",
        ["max_tokens"] = maxOutput,
        ["thinking"] = new JsonObject { ["type"] = "adaptive" },
        ["stream"] = false,
        ["system"] = new JsonArray
        {
            new JsonObject { ["type"] = "text", ["text"] = "You are a stub client." },
            new JsonObject
            {
                ["type"] = "text",
                ["text"] = $"# Environment\nWorking directory: {Environment.CurrentDirectory}\nToday's date: {DateTime.Now:yyyy-MM-dd}\nAccount: someone@example.org",
            },
        },
        ["messages"] = new JsonArray { new JsonObject { ["role"] = "user", ["content"] = content } },
        ["metadata"] = new JsonObject { ["user_id"] = "account-of-the-stub" },
    };
    if (effortIndex >= 0 && effortIndex + 1 < args.Length)
    {
        body["output_config"] = new JsonObject { ["effort"] = args[effortIndex + 1] };
    }

    if (mode == "tools")
    {
        body["tools"] = new JsonArray { new JsonObject { ["name"] = "bash", ["description"] = "runs a command" } };
    }

    using var http = new HttpClient();

    // The client checks that the address answers before it sends the request, as the vendor's client does: no body, no model.
    using (var hello = new HttpRequestMessage(HttpMethod.Head, address.TrimEnd('/') + "/api/hello"))
    {
        hello.Headers.TryAddWithoutValidation("authorization", "Bearer stub-credential");
        http.Send(hello).Dispose();
    }

    for (var i = 0; i < (mode is "two-requests" or "resumed" or "resumed-then-exit" ? 2 : mode == "resumed-and-more" ? 3 : 1); i++)
    {
        using var message = new HttpRequestMessage(HttpMethod.Post, address.TrimEnd('/') + "/v1/messages")
        {
            Content = new StringContent(body.ToJsonString(), utf8, "application/json"),
        };
        message.Headers.TryAddWithoutValidation("authorization", "Bearer stub-credential");
        using var response = http.Send(message);
        using var reader = new StreamReader(response.Content.ReadAsStream(), utf8);
        var answer = JsonNode.Parse(reader.ReadToEnd());
        reply = answer?["content"]?[0]?["text"]?.GetValue<string>() ?? "the upstream gave no text";
    }
}

if (mode.StartsWith("resumed", StringComparison.Ordinal))
{
    // The reply reached the output cap and the client asked the model to go on by itself, as Claude Code prints it: no stop reason anywhere.
    Console.OutputEncoding = utf8;
    static JsonObject Assistant(string text) => new()
    {
        ["type"] = "assistant",
        ["message"] = new JsonObject { ["stop_reason"] = null, ["content"] = new JsonArray { new JsonObject { ["type"] = "text", ["text"] = text } } },
    };
    Console.WriteLine(Assistant("FILE: A.cs | CSharpEntity\n```csharp\nclass A").ToJsonString());
    Console.WriteLine(new JsonObject
    {
        ["type"] = "user",
        ["isSynthetic"] = true,
        ["message"] = new JsonObject { ["role"] = "user", ["content"] = new JsonArray { new JsonObject { ["type"] = "text", ["text"] = "Output token limit hit. Resume directly." } } },
    }.ToJsonString());
    if (mode == "resumed-then-exit")
    {
        return 1;
    }

    Console.WriteLine(Assistant(" {}\n```\n").ToJsonString());
    reply = " {}\n```\n";
}

var result = new JsonObject
{
    ["type"] = "result",
    ["subtype"] = "success",
    ["is_error"] = false,
    ["num_turns"] = mode == "two-turns" || mode.StartsWith("resumed", StringComparison.Ordinal) ? 2 : 1,
    ["result"] = reply,
    ["stop_reason"] = mode == "truncated" ? "max_tokens" : "end_turn",
    ["total_cost_usd"] = 0.0125,
    ["usage"] = new JsonObject
    {
        ["input_tokens"] = 10,
        ["cache_creation_input_tokens"] = 20,
        ["cache_read_input_tokens"] = 30,
        ["output_tokens"] = 40,
        ["output_tokens_details"] = new JsonObject { ["thinking_tokens"] = 5 },
    },
    ["modelUsage"] = new JsonObject { ["stub-model-1"] = new JsonObject { ["inputTokens"] = 10 } },
};
if (Environment.GetEnvironmentVariable("STUB_UTILIZATION") is { Length: > 0 } utilization)
{
    // STUB_WINDOW names the window the share is of; the event states the same share for it by "rateLimitType".
    var window = Environment.GetEnvironmentVariable("STUB_WINDOW") is { Length: > 0 } named ? named : "five_hour";
    result["rate_limit_info"] = new JsonObject
    {
        ["rateLimitType"] = window,
        ["utilization"] = double.Parse(utilization, System.Globalization.CultureInfo.InvariantCulture),
        ["unifiedWindows"] = new JsonObject { [window] = new JsonObject { ["utilization"] = double.Parse(utilization, System.Globalization.CultureInfo.InvariantCulture) } },
    };
}

if (Environment.GetEnvironmentVariable("STUB_OTHER_UTILIZATION") is { Length: > 0 } otherUtilization)
{
    // The window of a scope the request did not draw on, as the client lists it under "others".
    var info = result["rate_limit_info"] as JsonObject ?? new JsonObject();
    info["usageScopes"] = new JsonObject
    {
        ["others"] = new JsonObject { ["stubscope"] = new JsonObject { ["utilization"] = double.Parse(otherUtilization, System.Globalization.CultureInfo.InvariantCulture) } },
    };
    result["rate_limit_info"] = info;
}

Console.OutputEncoding = utf8;
Console.WriteLine(result.ToJsonString(new JsonSerializerOptions { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));
return 0;

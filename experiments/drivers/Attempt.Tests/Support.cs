using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Experiments.Drivers.Attempts.Tests;

/// <summary>One request a stub server received.</summary>
internal sealed record Received(string Method, string Path, IReadOnlyDictionary<string, string> Headers, string Body)
{
    public JsonObject Json => JsonNode.Parse(Body)!.AsObject();
}

/// <summary>An HTTP server inside the test process, on a free port of 127.0.0.1. It keeps what it received and answers by the handler of the test.</summary>
internal sealed class StubServer : IAsyncDisposable
{
    private readonly WebApplication app;
    private readonly List<Received> requests = [];

    private StubServer(WebApplication app) => this.app = app;

    public string Url { get; private set; } = string.Empty;

    public IReadOnlyList<Received> Requests
    {
        get
        {
            lock (requests)
            {
                return [.. requests];
            }
        }
    }

    public static async Task<StubServer> StartAsync(Func<Received, HttpResponse, Task> handler)
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        var app = builder.Build();
        var server = new StubServer(app);
        app.Run(async context =>
        {
            using var reader = new StreamReader(context.Request.Body, Encoding.UTF8);
            var received = new Received(
                context.Request.Method,
                context.Request.Path.ToString(),
                context.Request.Headers.ToDictionary(header => header.Key, header => header.Value.ToString(), StringComparer.OrdinalIgnoreCase),
                await reader.ReadToEndAsync());
            lock (server.requests)
            {
                server.requests.Add(received);
            }

            await handler(received, context.Response);
        });
        await app.StartAsync();
        server.Url = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.First().TrimEnd('/');
        return server;
    }

    /// <summary>Writes server-sent events, flushed one by one. An entry is the data of an event, or <c>name|data</c>.</summary>
    public static async Task EventsAsync(HttpResponse response, params string[] events)
    {
        response.ContentType = "text/event-stream";
        foreach (var item in events)
        {
            var split = item.StartsWith('{') || item.StartsWith('[') ? -1 : item.IndexOf('|');
            if (split > 0)
            {
                await response.WriteAsync($"event: {item[..split]}\n");
            }

            await response.WriteAsync($"data: {item[(split + 1)..]}\n\n");
            await response.Body.FlushAsync();
        }
    }

    public async ValueTask DisposeAsync()
    {
        await app.StopAsync();
        await app.DisposeAsync();
    }
}

/// <summary>A run folder in a temporary place, laid out as the formats define it: runs/&lt;run&gt;/ beside producers/ and inputs/.</summary>
internal sealed class TestRun : IDisposable
{
    private readonly List<string> ledger = [];
    private readonly List<string> cells = [];

    public TestRun()
    {
        Root = Path.Combine(Path.GetTempPath(), "attempt-tests", Guid.NewGuid().ToString("N")[..12]);
        Directory.CreateDirectory(Path.Combine(Folder, "prompts"));
        Directory.CreateDirectory(Path.Combine(Root, "producers"));
        Directory.CreateDirectory(Path.Combine(Root, "inputs"));
        File.WriteAllText(Path.Combine(Folder, "run.json"), """{ "protocol": "draft", "seed": 20261208, "producers": [] }""");
    }

    public string Root { get; }

    public string Folder => Path.Combine(Root, "runs", "2026-01-01-test");

    public string LedgerPath => Path.Combine(Folder, "attempts.tsv");

    public static string Sha(string text) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text)));

    public void Producer(string key, JsonObject settings)
    {
        settings["key"] = key;
        File.WriteAllText(Path.Combine(Root, "producers", key + ".json"), settings.ToJsonString());
    }

    /// <summary>Adds a cell with its prompt and <paramref name="attempts"/> rows of the ledger. Returns the attempt identifiers.</summary>
    public List<string> Cell(string cell, string producer, string prompt, int attempts = 1, string input = "set/In", string target = "EFCore", string variant = "schema", bool crlfOnDisk = false)
    {
        cells.Add($"{cell}\t{input}\t{target}\t{variant}\tmatrix\tstratum");
        File.WriteAllText(Path.Combine(Folder, "prompts", cell + ".md"), crlfOnDisk ? prompt.Replace("\n", "\r\n") : prompt, new UTF8Encoding(false));
        var made = new List<string>();
        for (var n = 1; n <= attempts; n++)
        {
            var attempt = $"{cell}-{producer}-{n}";
            made.Add(attempt);
            // "extra" is a column the driver does not know: it has to survive every rewrite.
            ledger.Add($"{attempt}\t{cell}\t{cell}.md\t{Sha(prompt)}\t{n}\t{producer}\tkept-{n}");
        }

        Write();
        return made;
    }

    private void Write()
    {
        File.WriteAllText(Path.Combine(Folder, "cells.tsv"), "cell\tinput\ttarget\tvariant\tpopulation\tstratum\n" + string.Join("\n", cells) + "\n");

        // The ledger starts with the columns a package fills and with CRLF, as a checkout on Windows gives it.
        File.WriteAllText(LedgerPath, "attempt\tcell\tprompt\tpromptSha256\tn\tproducer\textra\r\n" + string.Join("\r\n", ledger) + "\r\n");
    }

    public Dictionary<string, string> Row(string attempt)
    {
        var lines = File.ReadAllText(LedgerPath).Replace("\r\n", "\n").Split('\n', StringSplitOptions.RemoveEmptyEntries);
        var header = lines[0].Split('\t');
        var line = lines.Skip(1).Select(text => text.Split('\t')).Single(cells => cells[0] == attempt);
        var row = header.Select((name, index) => (name, value: index < line.Length ? line[index] : string.Empty)).ToDictionary(pair => pair.name, pair => pair.value);

        // Before the driver wrote the file for the first time, the columns it fills are not there yet: they read as empty.
        foreach (var column in Ledger.Columns)
        {
            row.TryAdd(column, string.Empty);
        }

        return row;
    }

    /// <summary>The documentation of EF Core in a corpus of two files, as `exp corpus fetch` leaves it: its manifest in prompts/ and the files under corpus/. MyBatis is named without documentation.</summary>
    public const string CorpusGuide = "# Querying\n\n## Group by\n\nUse `GroupBy` with `Sum` and a filter on the groups after it, as a SQL `having` does.\n\n## Like\n\nUse `EF.Functions.Like` for a pattern with wildcards.\n\n[!code-csharp[Main](../samples/Like.cs?name=Like)]\n\n## Hidden\n\nThis passage names ORMConvertor and like and having, so it is never shown.\n";

    public const string CorpusSample = "namespace S;\n\n#region Like\nvar found = ctx.Products.Where(p => EF.Functions.Like(p.Name, \"a%\"));\n#endregion\n";

    public void Corpus()
    {
        var files = new (string Path, string Format, string Text)[] { ("docs/guide.md", "markdown", CorpusGuide), ("samples/Like.cs", "code", CorpusSample) };
        var sources = new JsonArray();
        foreach (var (path, format, text) in files)
        {
            var file = Path.Combine(Root, "corpus", "EFCore", path.Replace('/', Path.DirectorySeparatorChar));
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllText(file, text, new UTF8Encoding(false));
            sources.Add(new JsonObject { ["path"] = path, ["format"] = format, ["url"] = "https://example.org/" + path, ["sha256"] = Sha(text) });
        }

        Directory.CreateDirectory(Path.Combine(Root, "prompts"));
        File.WriteAllText(Path.Combine(Root, "prompts", "forbidden.txt"), "# names\nORMConvertor\n");
        File.WriteAllText(Path.Combine(Root, "prompts", "corpus.json"), new JsonObject
        {
            ["frameworks"] = new JsonObject
            {
                ["EFCore"] = new JsonObject { ["version"] = "10.0.10", ["title"] = "EF Core test documentation", ["licence"] = "CC-BY-4.0", ["sources"] = sources },
                ["MyBatis"] = new JsonObject { ["version"] = "3.5.19", ["excluded"] = "not in the test corpus", ["sources"] = new JsonArray() },
            },
        }.ToJsonString());
    }

    public string Reply(string attempt) => File.ReadAllText(Path.Combine(Folder, "attempts", attempt, "reply.md"));

    public bool HasReply(string attempt) => File.Exists(Path.Combine(Folder, "attempts", attempt, "reply.md"));

    public string AttemptFile(string attempt, string name) => Path.Combine(Folder, "attempts", attempt, name);

    public Task<(int Exit, string Output, string Error)> MakeAsync(string producer, params string[] more) => MakeAsync(null, producer, more);

    /// <summary>Makes the attempts with <paramref name="judge"/> standing in for the start of a judge.</summary>
    public async Task<(int Exit, string Output, string Error)> MakeAsync(Func<Shared.JudgeProcess, CancellationToken, Task<int>>? judge, string producer, params string[] more)
    {
        var output = new StringWriter();
        var error = new StringWriter();
        var exit = await Cli.RunAsync(["make", Folder, "--producer", producer, "--site", "test-site", .. more], output, error, TestContext.Current.CancellationToken, judge);
        return (exit, output.ToString(), error.ToString());
    }

    public void Dispose()
    {
        try
        {
            Directory.Delete(Root, recursive: true);
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
    }
}

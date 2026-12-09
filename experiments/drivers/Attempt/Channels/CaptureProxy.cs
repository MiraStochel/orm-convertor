using System.Net;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Experiments.Drivers.Attempts.Channels;

/// <summary>One request a client sent through the capture: its method, its path with the query, and its body as text. Headers are not kept: they carry the credentials of the account.</summary>
internal sealed record CapturedRequest(string Method, string Target, string Body)
{
    public string Path => Target.Split('?')[0];

    /// <summary>A request to a model: a POST whose path ends with <c>/messages</c>.</summary>
    public bool IsModelRequest => Method == "POST" && Path.TrimEnd('/').EndsWith("/messages", StringComparison.Ordinal);
}

/// <summary>
/// The capture of the protocol <c>client</c>: a reverse proxy on 127.0.0.1 inside the driver's
/// process. It keeps the body of every request, forwards the request unchanged to the upstream
/// and passes the answer back as it arrives, chunk by chunk.
/// </summary>
internal sealed class CaptureProxy : IAsyncDisposable
{
    private static readonly HashSet<string> HopByHop = new(StringComparer.OrdinalIgnoreCase)
    {
        "Host", "Connection", "Keep-Alive", "Transfer-Encoding", "Content-Length", "Proxy-Connection", "Upgrade", "TE", "Trailer",
    };

    private readonly WebApplication app;
    private readonly HttpClient http;
    private readonly Uri upstream;
    private readonly List<CapturedRequest> requests = [];

    private CaptureProxy(WebApplication app, HttpClient http, Uri upstream)
    {
        this.app = app;
        this.http = http;
        this.upstream = upstream;
    }

    /// <summary>The address the client is pointed at.</summary>
    public string Address { get; private set; } = string.Empty;

    public IReadOnlyList<CapturedRequest> Requests
    {
        get
        {
            lock (requests)
            {
                return [.. requests];
            }
        }
    }

    public static async Task<CaptureProxy> StartAsync(Uri upstream)
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.WebHost.ConfigureKestrel(kestrel => kestrel.Limits.MaxRequestBodySize = null);
        var app = builder.Build();

        // The bytes pass as they are: no decompression, no redirect followed on the client's behalf.
        var http = new HttpClient(new SocketsHttpHandler { AutomaticDecompression = DecompressionMethods.None, AllowAutoRedirect = false, UseCookies = false })
        {
            Timeout = Timeout.InfiniteTimeSpan,
        };

        var proxy = new CaptureProxy(app, http, upstream);
        app.Run(proxy.ForwardAsync);
        await app.StartAsync();
        proxy.Address = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.First().TrimEnd('/');
        return proxy;
    }

    private async Task ForwardAsync(HttpContext context)
    {
        var incoming = context.Request;
        using var buffer = new MemoryStream();
        await incoming.Body.CopyToAsync(buffer, context.RequestAborted);
        var bytes = buffer.ToArray();
        var target = incoming.Path.ToString() + incoming.QueryString.ToString();
        lock (requests)
        {
            requests.Add(new CapturedRequest(incoming.Method, target, Text.Utf8.GetString(bytes)));
        }

        using var outgoing = new HttpRequestMessage(new HttpMethod(incoming.Method), new Uri(upstream.ToString().TrimEnd('/') + target));
        if (bytes.Length > 0 || incoming.Method is "POST" or "PUT" or "PATCH")
        {
            outgoing.Content = new ByteArrayContent(bytes);
        }

        foreach (var (name, values) in incoming.Headers)
        {
            if (HopByHop.Contains(name))
            {
                continue;
            }

            if (!outgoing.Headers.TryAddWithoutValidation(name, (IEnumerable<string?>)values))
            {
                outgoing.Content?.Headers.TryAddWithoutValidation(name, (IEnumerable<string?>)values);
            }
        }

        try
        {
            using var answer = await http.SendAsync(outgoing, HttpCompletionOption.ResponseHeadersRead, context.RequestAborted);
            context.Response.StatusCode = (int)answer.StatusCode;
            foreach (var (name, values) in answer.Headers.Concat(answer.Content.Headers))
            {
                if (!HopByHop.Contains(name))
                {
                    context.Response.Headers[name] = values.ToArray();
                }
            }

            await using var stream = await answer.Content.ReadAsStreamAsync(context.RequestAborted);
            var chunk = new byte[16 * 1024];
            int read;
            while ((read = await stream.ReadAsync(chunk, context.RequestAborted)) > 0)
            {
                await context.Response.Body.WriteAsync(chunk.AsMemory(0, read), context.RequestAborted);
                await context.Response.Body.FlushAsync(context.RequestAborted);
            }
        }
        catch (HttpRequestException e) when (!context.Response.HasStarted)
        {
            context.Response.StatusCode = StatusCodes.Status502BadGateway;
            await context.Response.WriteAsync($"The capture could not reach the upstream: {e.Message}", context.RequestAborted);
        }
    }

    /// <summary>The requests as the capture file keeps them: a body that is JSON as JSON, anything else as text.</summary>
    public static JsonObject Document(string attempt, IReadOnlyList<CapturedRequest> requests) => new()
    {
        ["attempt"] = attempt,
        ["requests"] = new JsonArray([.. requests.Select(request => (JsonNode)new JsonObject
        {
            ["method"] = request.Method,
            ["path"] = request.Target,
            ["body"] = Json.TryParse(request.Body) ?? request.Body,
        })]),
    };

    public async ValueTask DisposeAsync()
    {
        await app.StopAsync();
        await app.DisposeAsync();
        http.Dispose();
    }
}

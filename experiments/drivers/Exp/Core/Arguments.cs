namespace Experiments.Drivers;

/// <summary>The positional arguments and the options of one command line.</summary>
internal sealed class Arguments
{
    private readonly Dictionary<string, string> options = new(StringComparer.Ordinal);
    private readonly HashSet<string> flags = new(StringComparer.Ordinal);

    public List<string> Positional { get; } = [];

    /// <param name="args">What follows the name of the command.</param>
    /// <param name="knownOptions">Options that take a value.</param>
    /// <param name="knownFlags">Options that take none.</param>
    public Arguments(IReadOnlyList<string> args, IReadOnlyCollection<string> knownOptions, IReadOnlyCollection<string> knownFlags)
    {
        for (var index = 0; index < args.Count; index++)
        {
            var argument = args[index];
            if (!argument.StartsWith("--", StringComparison.Ordinal))
            {
                Positional.Add(argument);
                continue;
            }

            var name = argument[2..];
            if (knownFlags.Contains(name))
            {
                flags.Add(name);
            }
            else if (knownOptions.Contains(name))
            {
                if (index + 1 >= args.Count)
                {
                    throw new ExpException($"The option --{name} needs a value.");
                }

                options[name] = args[++index];
            }
            else
            {
                throw new ExpException($"Unknown option --{name}.");
            }
        }
    }

    public bool Flag(string name) => flags.Contains(name);

    public string? Option(string name) => options.TryGetValue(name, out var value) ? value : null;

    public string Required(string name) => Option(name) ?? throw new ExpException($"The option --{name} is required.");

    public string[] List(string name) => Split(Option(name));

    public int Integer(string name, int? fallback = null)
    {
        var text = Option(name);
        if (text is null)
        {
            return fallback ?? throw new ExpException($"The option --{name} is required.");
        }

        return int.TryParse(text, out var value) ? value : throw new ExpException($"The option --{name} needs a whole number, not '{text}'.");
    }

    public string PositionalAt(int index, string what) =>
        index < Positional.Count ? Positional[index] : throw new ExpException($"Missing argument: {what}.");

    public void NoMoreThan(int count)
    {
        if (Positional.Count > count)
        {
            throw new ExpException($"Unexpected argument '{Positional[count]}'.");
        }
    }

    public static string[] Split(string? list) =>
        string.IsNullOrWhiteSpace(list) ? [] : [.. list.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)];
}

/// <summary>A command of the tool: its name, its usage line, what it accepts and what it does.</summary>
internal sealed record Command(string Name, string Usage, string[] Options, string[] Flags, Func<Arguments, Context, int> Run);

/// <summary>What a command writes to and what it may ask the surroundings.</summary>
internal sealed class Context(TextWriter output, TextWriter error)
{
    public TextWriter Out { get; } = output;

    public TextWriter Error { get; } = error;

    /// <summary>The folder `experiments/` named on the command line, or null.</summary>
    public string? Root { get; init; }

    /// <summary>The date written into a manifest: today in UTC, unless the command line gives another.</summary>
    public string Date { get; init; } = DateTime.UtcNow.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>Starts a program and returns its exit code. A test replaces it.</summary>
    public Func<ProcessRequest, int> Start { get; init; } = ProcessRequest.Run;

    /// <summary>Downloads the bytes of an address (`exp corpus fetch`). A test replaces it.</summary>
    public Func<string, byte[]> Download { get; init; } = Downloads.Get;
}

/// <summary>Downloads over HTTPS with a generic client name and nothing of the folder or its user in the request.</summary>
internal static class Downloads
{
    private static readonly Lazy<HttpClient> Client = new(() =>
    {
        var client = new HttpClient { Timeout = TimeSpan.FromMinutes(2) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("corpus-fetch/1.0");
        return client;
    });

    public static byte[] Get(string url)
    {
        try
        {
            using var response = Client.Value.GetAsync(url).GetAwaiter().GetResult();
            if (!response.IsSuccessStatusCode)
            {
                throw new ExpException($"{url}: the server answered {(int)response.StatusCode} {response.ReasonPhrase}.");
            }

            return response.Content.ReadAsByteArrayAsync().GetAwaiter().GetResult();
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            throw new ExpException($"{url}: {exception.Message}");
        }
    }
}

/// <summary>A program to start: its file, its arguments and its working folder.</summary>
internal sealed record ProcessRequest(string FileName, IReadOnlyList<string> Arguments, string WorkingDirectory)
{
    public static int Run(ProcessRequest request)
    {
        var start = new System.Diagnostics.ProcessStartInfo(Shared.JudgeSettings.OnPath(request.FileName))
        {
            WorkingDirectory = request.WorkingDirectory,
            UseShellExecute = false,
        };
        foreach (var argument in request.Arguments)
        {
            start.ArgumentList.Add(argument);
        }

        try
        {
            using var process = System.Diagnostics.Process.Start(start)
                ?? throw new ExpException($"'{request.FileName}' did not start.");
            process.WaitForExit();
            return process.ExitCode;
        }
        catch (System.ComponentModel.Win32Exception exception)
        {
            throw new ExpException($"'{request.FileName}' did not start: {exception.Message}");
        }
    }
}

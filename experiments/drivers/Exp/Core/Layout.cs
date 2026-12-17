using System.Text.Json;
using Experiments.Drivers.Shared;

namespace Experiments.Drivers;

/// <summary>Where the parts of the folder `experiments/` are.</summary>
internal sealed class Layout
{
    private const string Marker = "prompts/frameworks.json";

    public string Root { get; }

    private Layout(string root) => Root = Path.GetFullPath(root);

    public string Prompts => Path.Combine(Root, "prompts");

    public string Inputs => Path.Combine(Root, "inputs");

    public string Producers => Path.Combine(Root, "producers");

    public string Packages => Path.Combine(Root, "packages");

    public string JudgeSettings => Path.Combine(Root, "judge", "judges.json");

    /// <summary>
    /// The root is the folder that holds `prompts/frameworks.json`: the one named with --root,
    /// the one named in EXPERIMENTS_ROOT, or the first found upwards from the given folders,
    /// from the current folder and from the folder of the program.
    /// </summary>
    public static Layout Find(Context context, params string?[] starts)
    {
        var named = context.Root ?? Environment.GetEnvironmentVariable("EXPERIMENTS_ROOT");
        if (!string.IsNullOrWhiteSpace(named))
        {
            return File.Exists(Path.Combine(named, Marker))
                ? new Layout(named)
                : throw new ExpException($"{named}: not the folder of the experiments, it holds no {Marker}.");
        }

        foreach (var start in starts.Append(Directory.GetCurrentDirectory()).Append(AppContext.BaseDirectory))
        {
            for (var folder = start is null ? null : new DirectoryInfo(Path.GetFullPath(start)); folder is not null; folder = folder.Parent)
            {
                if (File.Exists(Path.Combine(folder.FullName, Marker)))
                {
                    return new Layout(folder.FullName);
                }
            }
        }

        throw new ExpException($"The folder of the experiments was not found (it holds {Marker}). Name it with --root.");
    }

    /// <summary>A file of `drivers/Exp/Templates`: from the source folder when it is there, from the folder of the program otherwise.</summary>
    public string Template(string name)
    {
        var source = Path.Combine(Root, "drivers", "Exp", "Templates", name);
        if (File.Exists(source))
        {
            return source;
        }

        var built = Path.Combine(AppContext.BaseDirectory, "Templates", name);
        return File.Exists(built) ? built : throw new ExpException($"The template file {name} was found neither in drivers/Exp/Templates nor beside the program.");
    }

    /// <summary>`prompts/corpus.json`, the manifest of the documentation of the targets.</summary>
    public string CorpusManifestFile => Path.Combine(Root, CorpusManifest.RelativeFile);

    /// <summary>The manifest of the corpus. Its files are read and checked when an index is asked for.</summary>
    public CorpusLibrary Corpus()
    {
        try
        {
            return CorpusLibrary.Open(Root);
        }
        catch (CorpusException exception)
        {
            throw new ExpException(exception.Message);
        }
    }

    /// <summary>The names of `prompts/forbidden.txt`: a prompt holds none of them, and a reply that holds one is refused.</summary>
    public IReadOnlyList<string> Forbidden()
    {
        var file = Path.Combine(Prompts, "forbidden.txt");
        return File.Exists(file) ? Lines(file) : [];
    }

    /// <summary>The lines of a list file, without notes and empty lines.</summary>
    public static List<string> Lines(string file) =>
        [.. Text.Read(file).Split('\n').Select(line => line.Trim()).Where(line => line.Length > 0 && !line.StartsWith('#'))];
}

/// <summary>One of the six frameworks, as `prompts/frameworks.json` describes it.</summary>
internal sealed record Framework(
    string Id,
    string Name,
    string Version,
    string Ecosystem,
    string Language,
    IReadOnlyList<string> Roles,
    string? FirstParameter,
    string Projection);

internal sealed class Frameworks
{
    public string Dialect { get; }

    public IReadOnlyList<Framework> All { get; }

    private Frameworks(string dialect, IReadOnlyList<Framework> all) => (Dialect, All) = (dialect, all);

    public bool Has(string id) => All.Any(framework => framework.Id == id);

    public Framework Get(string id) =>
        All.FirstOrDefault(framework => framework.Id == id) ?? throw new ExpException($"Unknown framework '{id}'. Known: {string.Join(", ", All.Select(framework => framework.Id))}.");

    public static Frameworks Load(Layout layout)
    {
        var file = Path.Combine(layout.Prompts, "frameworks.json");
        try
        {
            using var document = JsonDocument.Parse(Text.Read(file), Text.TolerantJson);
            var root = document.RootElement;
            var all = new List<Framework>();
            foreach (var property in root.GetProperty("frameworks").EnumerateObject())
            {
                var value = property.Value;
                all.Add(new Framework(
                    property.Name,
                    value.GetProperty("name").GetString()!,
                    value.GetProperty("version").GetString()!,
                    value.GetProperty("ecosystem").GetString()!,
                    value.GetProperty("language").GetString()!,
                    [.. value.GetProperty("roles").EnumerateArray().Select(role => role.GetString()!)],
                    value.TryGetProperty("firstParameter", out var first) && first.ValueKind == JsonValueKind.String ? first.GetString() : null,
                    value.GetProperty("projection").GetString()!));
            }

            return new Frameworks(root.GetProperty("dialect").GetString()!, all);
        }
        catch (Exception exception) when (exception is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            throw new ExpException($"{file}: {exception.Message}");
        }
    }
}

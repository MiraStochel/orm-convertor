using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Experiments.Drivers.Shared;

/// <summary>The corpus cannot be used: the manifest cannot be read, a file is missing or has another hash.</summary>
internal sealed class CorpusException(string message) : Exception(message);

/// <summary>
/// One file of the corpus, as <c>prompts/corpus.json</c> lists it: its path in the repository it comes
/// from, the address it is fetched from, its SHA-256, its format, and its licence with the attribution
/// the licence asks for. A file of the format <c>code</c> is not cut into passages: a document of the
/// same framework includes it.
/// </summary>
internal sealed record CorpusSource(string Framework, string Path, string Url, string Sha256, long Bytes, string Format, string Licence, string Attribution)
{
    public bool Indexed => Format is CorpusPassages.Markdown or CorpusPassages.AsciiDoc;
}

/// <summary>The documentation of one target framework at its pinned version, or the reason it has none.</summary>
internal sealed record CorpusFramework(string Id, string Version, string Title, string? Excluded, IReadOnlyList<CorpusSource> Sources)
{
    public bool HasDocuments => Sources.Any(source => source.Indexed);
}

/// <summary>
/// <c>prompts/corpus.json</c>: the documentation sources of every target framework. The files are not
/// in git: <c>exp corpus fetch</c> downloads them into <c>corpus/&lt;Framework&gt;/&lt;path&gt;</c> under
/// the folder of the experiments, and every reader checks their SHA-256 against the manifest.
/// </summary>
internal sealed class CorpusManifest
{
    /// <summary>The manifest under the folder of the experiments.</summary>
    public static readonly string RelativeFile = System.IO.Path.Combine("prompts", "corpus.json");

    /// <summary>The folder of the downloaded files under the folder of the experiments. Not in git.</summary>
    public const string FolderName = "corpus";

    public static readonly string[] Formats = [CorpusPassages.Markdown, CorpusPassages.AsciiDoc, CorpusPassages.Code];

    public string File { get; }

    /// <summary>SHA-256 of the manifest as UTF-8 with LF and without a byte order mark: the same in a checkout with CRLF.</summary>
    public string Sha256 { get; }

    public IReadOnlyList<CorpusFramework> Frameworks { get; }

    private CorpusManifest(string file, string sha256, IReadOnlyList<CorpusFramework> frameworks) => (File, Sha256, Frameworks) = (file, sha256, frameworks);

    public static bool Exists(string root) => System.IO.File.Exists(System.IO.Path.Combine(root, RelativeFile));

    public static CorpusManifest Load(string root)
    {
        var file = System.IO.Path.Combine(root, RelativeFile);
        if (!System.IO.File.Exists(file))
        {
            throw new CorpusException($"{RelativeFile.Replace('\\', '/')} was not found under the folder of the experiments.");
        }

        var text = CorpusText.Normalize(CorpusText.Utf8.GetString(System.IO.File.ReadAllBytes(file)));
        var frameworks = new List<CorpusFramework>();
        try
        {
            using var document = JsonDocument.Parse(text, new JsonDocumentOptions { AllowTrailingCommas = true, CommentHandling = JsonCommentHandling.Skip });
            foreach (var entry in document.RootElement.GetProperty("frameworks").EnumerateObject())
            {
                var value = entry.Value;
                var licence = Optional(value, "licence") ?? string.Empty;
                var attribution = Optional(value, "attribution") ?? string.Empty;
                var sources = new List<CorpusSource>();
                if (value.TryGetProperty("sources", out var list))
                {
                    foreach (var source in list.EnumerateArray())
                    {
                        var path = Required(source, "path");
                        var format = Required(source, "format");
                        if (!Formats.Contains(format))
                        {
                            throw new CorpusException($"{RelativeFile}: {entry.Name} {path}: the format '{format}' is none of {string.Join(", ", Formats)}.");
                        }

                        if (path.Contains("..", StringComparison.Ordinal) || path.StartsWith('/') || path.Contains('\\') || path.Contains(':'))
                        {
                            throw new CorpusException($"{RelativeFile}: {entry.Name} {path}: a path is relative, with forward slashes and without '..'.");
                        }

                        sources.Add(new CorpusSource(
                            entry.Name,
                            path,
                            Required(source, "url"),
                            Required(source, "sha256").ToLowerInvariant(),
                            source.TryGetProperty("bytes", out var bytes) && bytes.TryGetInt64(out var size) ? size : -1,
                            format,
                            Optional(source, "licence") ?? licence,
                            Optional(source, "attribution") ?? attribution));
                    }
                }

                frameworks.Add(new CorpusFramework(entry.Name, Required(value, "version"), Optional(value, "title") ?? entry.Name, Optional(value, "excluded"), sources));
            }
        }
        catch (Exception exception) when (exception is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            throw new CorpusException($"{RelativeFile}: {exception.Message}");
        }

        return new CorpusManifest(file, CorpusText.Sha256(CorpusText.Utf8.GetBytes(text)), frameworks);

        static string? Optional(JsonElement element, string name) =>
            element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

        static string Required(JsonElement element, string name) =>
            Optional(element, name) ?? throw new KeyNotFoundException($"the property \"{name}\" is missing.");
    }

    public CorpusFramework? For(string framework) => Frameworks.FirstOrDefault(entry => entry.Id == framework);

    /// <summary>Where a source is on disk: <c>corpus/&lt;Framework&gt;/&lt;path&gt;</c> under the folder of the experiments.</summary>
    public static string LocalPath(string root, CorpusSource source) =>
        System.IO.Path.Combine([root, FolderName, source.Framework, .. source.Path.Split('/')]);

    /// <summary>The problems of the files of the named frameworks on disk, one line each: missing, or another SHA-256. Empty where all are there.</summary>
    public List<string> Verify(string root, IEnumerable<string>? frameworks = null)
    {
        var named = frameworks?.ToHashSet(StringComparer.Ordinal);
        var problems = new List<string>();
        foreach (var source in Frameworks.Where(entry => named is null || named.Contains(entry.Id)).SelectMany(entry => entry.Sources))
        {
            if (Problem(root, source) is { } problem)
            {
                problems.Add(problem);
            }
        }

        return problems;
    }

    /// <summary>The problem of one file on disk, or null where it has the SHA-256 of the manifest.</summary>
    public static string? Problem(string root, CorpusSource source)
    {
        var file = LocalPath(root, source);
        var shown = $"{FolderName}/{source.Framework}/{source.Path}";
        if (!System.IO.File.Exists(file))
        {
            return $"{shown}: missing.";
        }

        var hash = CorpusText.Sha256(System.IO.File.ReadAllBytes(file));
        return hash == source.Sha256 ? null : $"{shown}: its SHA-256 is {hash}, the manifest holds {source.Sha256}.";
    }
}

/// <summary>
/// The corpus of a folder of the experiments, loaded on demand: one index per framework, built from
/// the files on disk after their hashes are checked.
/// </summary>
internal sealed class CorpusLibrary(string root, CorpusManifest manifest)
{
    private readonly Dictionary<string, CorpusIndex?> indexes = new(StringComparer.Ordinal);

    public string Root { get; } = Path.GetFullPath(root);

    public CorpusManifest Manifest { get; } = manifest;

    public static CorpusLibrary Open(string root) => new(root, CorpusManifest.Load(root));

    /// <summary>
    /// The index of a framework, or null where the manifest gives it no document (the reason is
    /// <see cref="CorpusFramework.Excluded"/>). Throws <see cref="CorpusException"/> where a file of the
    /// framework is missing or has another hash.
    /// </summary>
    public CorpusIndex? Index(string framework)
    {
        if (indexes.TryGetValue(framework, out var known))
        {
            return known;
        }

        var entry = Manifest.For(framework);
        if (entry is null || !entry.HasDocuments)
        {
            indexes[framework] = null;
            return null;
        }

        var problems = Manifest.Verify(Root, [framework]);
        if (problems.Count > 0)
        {
            throw new CorpusException($"The corpus of {framework} is not complete on disk ({problems.Count} files): {problems[0]} `exp corpus fetch` downloads it.");
        }

        var texts = entry.Sources.ToDictionary(
            source => source.Path,
            source => CorpusText.Normalize(CorpusText.Utf8.GetString(File.ReadAllBytes(CorpusManifest.LocalPath(Root, source)))),
            StringComparer.Ordinal);
        var passages = new List<Passage>();
        foreach (var source in entry.Sources.Where(source => source.Indexed))
        {
            passages.AddRange(CorpusPassages.Cut(source, texts[source.Path], included => texts.GetValueOrDefault(included), passages.Count));
        }

        var index = new CorpusIndex(entry, passages);
        indexes[framework] = index;
        return index;
    }

    /// <summary>The reason a framework has no documentation, for a message.</summary>
    public string Absence(string framework) =>
        Manifest.For(framework) is { Excluded: { Length: > 0 } reason } ? reason : $"{CorpusManifest.RelativeFile.Replace('\\', '/')} lists no document of {framework}.";

    /// <summary>The names of <c>prompts/forbidden.txt</c> under a folder of the experiments: no excerpt that holds one is shown.</summary>
    public static IReadOnlyList<string> Forbidden(string root)
    {
        var file = Path.Combine(root, "prompts", "forbidden.txt");
        return File.Exists(file)
            ? [.. CorpusText.Normalize(File.ReadAllText(file, CorpusText.Utf8)).Split('\n').Select(line => line.Trim()).Where(line => line.Length > 0 && !line.StartsWith('#'))]
            : [];
    }
}

/// <summary>Text helpers of the corpus, apart from those of either program.</summary>
internal static class CorpusText
{
    public static readonly UTF8Encoding Utf8 = new(encoderShouldEmitUTF8Identifier: false);

    /// <summary>Without a byte order mark, with LF.</summary>
    public static string Normalize(string text) => text.TrimStart('﻿').Replace("\r\n", "\n").Replace('\r', '\n');

    public static string Sha256(byte[] bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes));
}

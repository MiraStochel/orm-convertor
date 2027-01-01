using System.Text.RegularExpressions;

namespace Experiments.Drivers;

/// <summary>
/// `exp check`: the privacy check before a commit. Reads every text file under a folder and
/// reports e-mail addresses, strings that look like keys, absolute paths of a user profile and
/// the names of this machine and of its user. A finding is printed as file, line and kind, never
/// as the value found.
/// </summary>
internal static partial class Check
{
    public static readonly Command Command = new(
        "check",
        "check <folder> [--allowed-emails <file>]",
        ["allowed-emails"],
        [],
        Run);

    [GeneratedRegex(@"[A-Za-z0-9._%+-]+@([A-Za-z0-9-]+(?:\.[A-Za-z0-9-]+)*\.[A-Za-z]{2,})")]
    private static partial Regex Email();

    [GeneratedRegex(@"(?<![A-Za-z0-9])sk-[A-Za-z0-9_-]{20,}|\bBearer\s+[A-Za-z0-9._~+/=-]{20,}|\b(?:gh[pousr]_[A-Za-z0-9]{30,}|AKIA[0-9A-Z]{16})\b|(?<!-)(?i:key|token|secret|password)[""']?\s*[:=]\s*[""']?(?!(?=[a-z0-9-]*[g-z])[a-z0-9]{1,16}(?:-[a-z0-9]{1,16}){2,}(?![A-Za-z0-9+/_=-]))[A-Za-z0-9+/_-]{32,}={0,2}")]
    private static partial Regex Key();

    /// <summary>
    /// A path of a user profile: the folder Users of a Windows drive, with back or forward slashes; the same
    /// as Git Bash and WSL write it (a drive letter, or mnt and a drive letter, then Users); the folder home of
    /// Unix and Users of macOS; each followed by the name of a user. A name may hold letters of any script.
    /// </summary>
    [GeneratedRegex(@"[A-Za-z]:[\\/]+Users[\\/]+[^\\/\s""'<>|]+|(?<![\p{L}\p{N}_.~-])/(?:mnt/)?(?:[A-Za-z]/)?(?:home|Users)/[^\\/\s""'<>|:]+")]
    private static partial Regex ProfilePath();

    /// <summary>The environment variable with further private names, comma separated: the names of another machine and its user. It is never written into git.</summary>
    public const string PrivateNamesVariable = "EXPERIMENTS_PRIVATE_NAMES";

    private static readonly string[] SkippedFolders = [".git", "bin", "obj", "node_modules"];

    private static int Run(Arguments arguments, Context context)
    {
        arguments.NoMoreThan(1);
        var folder = Path.GetFullPath(arguments.PositionalAt(0, "the folder to check"));
        if (!Directory.Exists(folder))
        {
            throw new ExpException($"{folder}: the folder was not found.");
        }

        var allowedFile = arguments.Option("allowed-emails") ?? Layout.Find(context, folder).Template("allowed-emails.txt");
        var allowed = Layout.Lines(allowedFile).Select(line => line.ToLowerInvariant()).ToList();
        var names = HostNames();

        var findings = 0;
        var files = 0;
        var notRead = new List<string>();
        foreach (var file in Files(folder, notRead))
        {
            var bytes = File.ReadAllBytes(file);
            if (bytes.AsSpan(0, Math.Min(bytes.Length, 8000)).Contains((byte)0))
            {
                continue;
            }

            files++;
            var lines = Text.Normalize(System.Text.Encoding.UTF8.GetString(bytes)).Split('\n');
            for (var index = 0; index < lines.Length; index++)
            {
                foreach (var kind in Kinds(lines[index], allowed, names))
                {
                    context.Out.WriteLine($"{Text.RelativeTo(folder, file)}:{index + 1}: {kind}");
                    findings++;
                }
            }
        }

        if (notRead.Count > 0)
        {
            context.Out.WriteLine($"Not read, because git does not hold them: {string.Join(", ", notRead.Select(path => Text.RelativeTo(folder, path) + "/"))}.");
        }

        context.Out.WriteLine(findings == 0 ? $"{files} text files, no finding." : $"{files} text files, {findings} findings.");
        return findings == 0 ? 0 : 1;
    }

    /// <summary>
    /// The files to read. Build output and the folders git does not hold are left out: every
    /// `work/` (a run's files extracted from replies, transcripts, logs and batch files of the
    /// judges, the work folders of the judges), `corpus/` beside `prompts/corpus.json`, and a
    /// folder that a `.gitignore` of the folder or above it names by its name (`out/`). Those are
    /// listed in <paramref name="notRead"/>.
    /// </summary>
    private static IEnumerable<string> Files(string folder, List<string> notRead) => Files(folder, notRead, Ignored(Directory.GetParent(folder)?.FullName));

    private static IEnumerable<string> Files(string folder, List<string> notRead, IReadOnlySet<string> inherited)
    {
        foreach (var file in Directory.EnumerateFiles(folder).Order(StringComparer.Ordinal))
        {
            yield return file;
        }

        var (anywhere, here) = IgnoredNames(folder);
        var below = new HashSet<string>(inherited.Concat(anywhere), StringComparer.Ordinal);
        foreach (var directory in Directory.EnumerateDirectories(folder).Order(StringComparer.Ordinal))
        {
            var name = Path.GetFileName(directory);
            if (SkippedFolders.Contains(name))
            {
                continue;
            }

            if (name == "work" || below.Contains(name) || here.Contains(name)
                || (name == "corpus" && File.Exists(Path.Combine(folder, "prompts", "corpus.json"))))
            {
                notRead.Add(directory);
                continue;
            }

            foreach (var file in Files(directory, notRead, below))
            {
                yield return file;
            }
        }
    }

    /// <summary>The folder names the `.gitignore` files above a folder name for every folder below them.</summary>
    private static HashSet<string> Ignored(string? folder)
    {
        var names = new HashSet<string>(StringComparer.Ordinal);
        for (var current = folder; current is not null; current = Directory.GetParent(current)?.FullName)
        {
            names.UnionWith(IgnoredNames(current).Anywhere);
        }

        return names;
    }

    /// <summary>
    /// The plain names in the `.gitignore` of a folder: those that apply at any depth below it
    /// (`out/`, `work/`) and those anchored to it (`/corpus/`). A pattern with a wildcard, a
    /// negation or a path inside is not read.
    /// </summary>
    private static (List<string> Anywhere, List<string> Here) IgnoredNames(string folder)
    {
        var anywhere = new List<string>();
        var here = new List<string>();
        var file = Path.Combine(folder, ".gitignore");
        if (!File.Exists(file))
        {
            return (anywhere, here);
        }

        foreach (var raw in Text.Normalize(File.ReadAllText(file)).Split('\n'))
        {
            var line = raw.Trim();
            if (line.Length == 0 || line[0] is '#' or '!' || line.IndexOfAny(['*', '?', '[', '\\']) >= 0)
            {
                continue;
            }

            var anchored = line.StartsWith('/');
            var name = line.Trim('/');
            if (name.Length == 0 || name.Contains('/'))
            {
                continue;
            }

            (anchored ? here : anywhere).Add(name);
        }

        return (anywhere, here);
    }

    /// <summary>
    /// The names of this machine and of its user, and the private names of <see cref="PrivateNamesVariable"/>
    /// (those of the other machine), as they would stand in a file: at least three characters each.
    /// </summary>
    internal static List<(string Kind, Regex Pattern)> HostNames()
    {
        var names = new List<(string, string)>
        {
            ("machine name", Environment.MachineName),
            ("user name", Environment.UserName),
            ("user name", Path.GetFileName(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile))),
        };
        foreach (var name in (Environment.GetEnvironmentVariable(PrivateNamesVariable) ?? string.Empty).Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            names.Add(("private name", name));
        }
        return [.. names
            .Where(name => name.Item2.Length >= 3)
            .DistinctBy(name => name.Item2.ToLowerInvariant())
            .Select(name => (name.Item1, new Regex(@"(?<![\p{L}\p{N}])" + Regex.Escape(name.Item2) + @"(?![\p{L}\p{N}])", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)))];
    }

    /// <summary>The kinds of finding in one line, each once.</summary>
    internal static IEnumerable<string> Kinds(string line, IReadOnlyList<string> allowedEmails, IReadOnlyList<(string Kind, Regex Pattern)> names)
    {
        if (Email().Matches(line).Any(match => !Allowed(match, allowedEmails)))
        {
            yield return "e-mail address";
        }

        if (Key().IsMatch(line))
        {
            yield return "string that looks like a key";
        }

        if (ProfilePath().IsMatch(line))
        {
            yield return "absolute path of a user profile";
        }

        foreach (var kind in names.Where(name => name.Pattern.IsMatch(line)).Select(name => name.Kind).Distinct())
        {
            yield return kind;
        }
    }

    private static bool Allowed(Match match, IReadOnlyList<string> allowed)
    {
        var address = match.Value.ToLowerInvariant();
        var domain = match.Groups[1].Value.ToLowerInvariant();
        return allowed.Any(entry => entry.StartsWith('@')
            ? domain == entry[1..] || domain.EndsWith("." + entry[1..], StringComparison.Ordinal)
            : address == entry);
    }
}

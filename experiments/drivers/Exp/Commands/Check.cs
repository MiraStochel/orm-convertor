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

    [GeneratedRegex(@"(?<![A-Za-z0-9])sk-[A-Za-z0-9_-]{20,}|\bBearer\s+[A-Za-z0-9._~+/=-]{20,}|\b(?:gh[pousr]_[A-Za-z0-9]{30,}|AKIA[0-9A-Z]{16})\b|(?i:key|token|secret|password)[""']?\s*[:=]\s*[""']?[A-Za-z0-9+/_-]{32,}={0,2}")]
    private static partial Regex Key();

    [GeneratedRegex(@"[A-Za-z]:[\\/]+Users[\\/]+[^\\/\s""'<>|]+|(?<![A-Za-z0-9_.~-])/(?:home|Users)/[A-Za-z0-9._-]+")]
    private static partial Regex ProfilePath();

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
        foreach (var file in Files(folder))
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

        context.Out.WriteLine(findings == 0 ? $"{files} text files, no finding." : $"{files} text files, {findings} findings.");
        return findings == 0 ? 0 : 1;
    }

    private static IEnumerable<string> Files(string folder)
    {
        foreach (var file in Directory.EnumerateFiles(folder).Order(StringComparer.Ordinal))
        {
            yield return file;
        }

        foreach (var directory in Directory.EnumerateDirectories(folder).Order(StringComparer.Ordinal))
        {
            if (SkippedFolders.Contains(Path.GetFileName(directory)))
            {
                continue;
            }

            foreach (var file in Files(directory))
            {
                yield return file;
            }
        }
    }

    /// <summary>The names of this machine and of its user, as they would stand in a file: at least three characters each.</summary>
    internal static List<(string Kind, Regex Pattern)> HostNames()
    {
        var names = new List<(string, string)>
        {
            ("machine name", Environment.MachineName),
            ("user name", Environment.UserName),
            ("user name", Path.GetFileName(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile))),
        };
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

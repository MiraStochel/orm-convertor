using System.Text.Json;

namespace Experiments.Drivers.Shared;

/// <summary>The settings of the judges cannot be read, or name no judge for a target.</summary>
internal sealed class JudgeSettingsException(string message) : Exception(message);

/// <summary>A start of a judge: the program, its arguments and its working folder, the folder of the experiments.</summary>
internal sealed record JudgeProcess(string FileName, IReadOnlyList<string> Arguments, string WorkingDirectory);

/// <summary>
/// How a judge is started, one entry of <c>judge/judges.json</c>. <c>exp judge</c> and the tool
/// <c>check</c> of <c>attempt make</c> start a judge the same way: from the folder of the
/// experiments, with the paths under it relative to it and with forward slashes, once per verdict,
/// or once with <c>--batch &lt;file&gt;</c> where the entry says <c>batch</c>.
/// </summary>
internal sealed record JudgeSettings(string Name, IReadOnlyList<string> Targets, string Command, IReadOnlyList<string> Arguments, IReadOnlyList<string> Requires, bool Batch, string Hint)
{
    /// <summary>The file of the settings under the folder of the experiments.</summary>
    public static readonly string RelativeFile = Path.Combine("judge", "judges.json");

    public static List<JudgeSettings> Read(string file)
    {
        if (!File.Exists(file))
        {
            throw new JudgeSettingsException($"{file}: the settings of the judges were not found.");
        }

        try
        {
            using var document = JsonDocument.Parse(File.ReadAllText(file), new JsonDocumentOptions { AllowTrailingCommas = true, CommentHandling = JsonCommentHandling.Skip });
            return [.. document.RootElement.GetProperty("judges").EnumerateArray().Select(judge => new JudgeSettings(
                judge.GetProperty("name").GetString()!,
                Strings(judge, "targets"),
                judge.GetProperty("command").GetString()!,
                Strings(judge, "arguments"),
                Strings(judge, "requires"),
                judge.TryGetProperty("batch", out var batch) && batch.ValueKind == JsonValueKind.True,
                judge.TryGetProperty("hint", out var hint) && hint.ValueKind == JsonValueKind.String ? hint.GetString()! : string.Empty))];
        }
        catch (Exception exception) when (exception is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            throw new JudgeSettingsException($"{file}: {exception.Message}");
        }

        static string[] Strings(JsonElement parent, string name) =>
            parent.TryGetProperty(name, out var list) && list.ValueKind == JsonValueKind.Array ? [.. list.EnumerateArray().Select(entry => entry.GetString()!)] : [];
    }

    public static JudgeSettings For(IEnumerable<JudgeSettings> judges, string target) =>
        judges.FirstOrDefault(candidate => candidate.Targets.Contains(target))
        ?? throw new JudgeSettingsException($"No judge of the settings names the target {target}.");

    /// <summary>The first file the judge requires that is missing under the folder of the experiments, as a message that names it. Null where all are there.</summary>
    public string? Missing(string root) =>
        Requires.FirstOrDefault(required => !File.Exists(Path.Combine(root, required))) is { } missing
            ? $"The judge '{Name}' was not found: {missing} is missing under the folder of the experiments. {(Hint.Length > 0 ? Hint : "Build it, or correct judge/judges.json.")}"
            : null;

    /// <summary>The arguments of one verdict, as FORMATS 8 gives them.</summary>
    public static List<string> VerdictArguments(string input, string attempt, string target, string output, bool normalize, string work)
    {
        var arguments = new List<string> { input, attempt, "--target", target, "--out", output };
        if (normalize)
        {
            arguments.Add("--normalize");
        }

        arguments.AddRange(["--work", work]);
        return arguments;
    }

    /// <summary>The start of one verdict.</summary>
    public JudgeProcess Single(IReadOnlyList<string> verdictArguments, string root) => new(Command, [.. Arguments, .. verdictArguments], root);

    /// <summary>The start of a batch: the file holds one judging per line, the arguments of one verdict separated by tabs.</summary>
    public JudgeProcess BatchOf(string batchFile, string root) => new(Command, [.. Arguments, "--batch", RelativeTo(root, batchFile)], root);

    public static string BatchLine(IReadOnlyList<string> verdictArguments) => string.Join('\t', verdictArguments) + "\n";

    /// <summary>A path with forward slashes, relative to a folder when it lies under it.</summary>
    public static string RelativeTo(string folder, string path)
    {
        var relative = Path.GetRelativePath(Path.GetFullPath(folder), Path.GetFullPath(path));
        return (relative.StartsWith("..", StringComparison.Ordinal) || Path.IsPathRooted(relative) ? Path.GetFullPath(path) : relative).Replace('\\', '/');
    }

    /// <summary>
    /// A bare program name, found in the folders of PATH in their order. Windows itself looks into
    /// its system folder first, where <c>bash</c> is the launcher of another system and not the
    /// shell the caller runs in.
    /// </summary>
    public static string OnPath(string fileName)
    {
        if (!OperatingSystem.IsWindows() || fileName.Contains('/') || fileName.Contains('\\'))
        {
            return fileName;
        }

        string[] extensions = Path.HasExtension(fileName) ? [string.Empty] : [".exe", ".cmd", ".bat", string.Empty];
        foreach (var folder in (Environment.GetEnvironmentVariable("PATH") ?? string.Empty).Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            foreach (var extension in extensions)
            {
                try
                {
                    var candidate = Path.Combine(folder.Trim(), fileName + extension);
                    if (File.Exists(candidate))
                    {
                        return candidate;
                    }
                }
                catch (ArgumentException)
                {
                    // A folder of PATH that is no path.
                }
            }
        }

        return fileName;
    }
}

using System.Diagnostics;
using System.Formats.Tar;

namespace Experiments.Drivers.Shared;

/// <summary>
/// The inputs a run is attempted and judged against: those of the commit its manifest names, not
/// those of the working tree, which change in place after the run (a renamed item, a new item, a
/// changed fixture). The folder of inputs of that commit is taken out of git once, by
/// <c>git archive &lt;commit&gt;:./&lt;inputs&gt;</c>, into <c>runs/&lt;run&gt;/work/inputs-&lt;12 characters of the commit&gt;/</c>,
/// and reused while it exists. It lies inside the folder of the experiments, so a judge started
/// there (the Java judge mounts that folder) reads it. The working tree's folder of inputs serves
/// only a run without a commit, or where git cannot give the commit; the note says so.
/// </summary>
internal static class RunInputs
{
    /// <summary>The folder, and a line for the console where the folder was extracted now or is not the run's own; null where nothing is worth saying.</summary>
    public sealed record Resolved(string Folder, string? Note);

    /// <param name="experimentsRoot">The folder of the experiments.</param>
    /// <param name="runFolder">The folder of the run.</param>
    /// <param name="commit">`commit` of `run.json`, or null.</param>
    /// <param name="recorded">`inputs` of `run.json`: the folder of inputs relative to the folder of the experiments, `inputs` where it names none.</param>
    public static Resolved Of(string experimentsRoot, string runFolder, string? commit, string? recorded)
    {
        var relative = (recorded is { Length: > 0 } named ? named : "inputs").Replace('\\', '/').Trim('/');
        var working = Path.GetFullPath(Path.Combine(experimentsRoot, relative));
        var run = Path.GetFileName(Path.GetFullPath(runFolder).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
        if (commit is not { Length: >= 12 } || Path.IsPathRooted(relative))
        {
            return new Resolved(working, $"{run}: the run names no commit; its task is read from the inputs of the working tree ({relative}/), which may have changed since the run.");
        }

        var folder = Path.Combine(Path.GetFullPath(runFolder), "work", $"inputs-{commit[..12]}");
        if (Directory.Exists(folder))
        {
            return new Resolved(folder, null);
        }

        var partial = folder + ".partial-" + Guid.NewGuid().ToString("N")[..8];
        var archive = partial + ".tar";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(folder)!);

            // git archive of a tree run in a subfolder of the repository keeps only the part of the
            // tree under that subfolder's path: it is run at the top, with the path from the top.
            var top = Git(experimentsRoot, "rev-parse", "--show-toplevel");
            var prefix = Git(experimentsRoot, "rev-parse", "--show-prefix");
            if (top is not { Length: > 0 } || prefix is null)
            {
                return new Resolved(working, $"{run}: git cannot give the inputs of the commit {commit[..12]} (no repository); its task is read from the inputs of the working tree ({relative}/), which may have changed since the run.");
            }

            if (Archive(top, $"{commit}:{prefix}{relative}", archive) is { } failure)
            {
                return new Resolved(working, $"{run}: git cannot give the inputs of the commit {commit[..12]} ({failure}); its task is read from the inputs of the working tree ({relative}/), which may have changed since the run.");
            }

            Directory.CreateDirectory(partial);
            TarFile.ExtractToDirectory(archive, partial, overwriteFiles: false);
            if (!Directory.EnumerateFileSystemEntries(partial).Any())
            {
                return new Resolved(working, $"{run}: the commit {commit[..12]} holds no file under {relative}/; its task is read from the inputs of the working tree, which may have changed since the run.");
            }

            try
            {
                Directory.Move(partial, folder);
            }
            catch (IOException) when (Directory.Exists(folder))
            {
                // Another call extracted the same commit meanwhile: its folder serves.
                Directory.Delete(partial, recursive: true);
            }

            return new Resolved(folder, $"{run}: the inputs of its commit {commit[..12]} were taken out of git into {Path.GetRelativePath(experimentsRoot, folder).Replace('\\', '/')}/.");
        }
        finally
        {
            if (File.Exists(archive))
            {
                File.Delete(archive);
            }

            if (Directory.Exists(partial))
            {
                Directory.Delete(partial, recursive: true);
            }
        }
    }

    /// <summary>What a git command prints, trimmed; null where it fails.</summary>
    private static string? Git(string folder, params string[] arguments)
    {
        try
        {
            var start = new ProcessStartInfo("git")
            {
                WorkingDirectory = folder,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
            };
            foreach (var argument in arguments)
            {
                start.ArgumentList.Add(argument);
            }

            using var process = Process.Start(start);
            if (process is null)
            {
                return null;
            }

            var errors = process.StandardError.ReadToEndAsync();
            var output = process.StandardOutput.ReadToEnd();
            process.WaitForExit();
            _ = errors.Result;
            return process.ExitCode == 0 ? output.Trim() : null;
        }
        catch (Exception exception) when (exception is System.ComponentModel.Win32Exception or InvalidOperationException or IOException)
        {
            return null;
        }
    }

    /// <summary>Writes the tar archive of a tree into a file. Returns why it failed, or null.</summary>
    private static string? Archive(string folder, string tree, string file)
    {
        try
        {
            var start = new ProcessStartInfo("git")
            {
                WorkingDirectory = folder,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
            };
            foreach (var argument in new[] { "archive", "--format=tar", tree })
            {
                start.ArgumentList.Add(argument);
            }

            using var process = Process.Start(start);
            if (process is null)
            {
                return "git did not start";
            }

            var errors = process.StandardError.ReadToEndAsync();
            using (var output = File.Create(file))
            {
                process.StandardOutput.BaseStream.CopyTo(output);
            }

            process.WaitForExit();
            return process.ExitCode == 0 ? null : $"git archive ended with exit code {process.ExitCode}: {errors.Result.Trim().Split('\n')[0]}";
        }
        catch (Exception exception) when (exception is System.ComponentModel.Win32Exception or InvalidOperationException or IOException)
        {
            return exception.Message;
        }
    }
}

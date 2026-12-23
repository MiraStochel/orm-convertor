using Experiments.Drivers;

namespace Experiments.Drivers.Tests;

/// <summary>A copy of the fixture in a temporary folder, with the tool called over it as the command line calls it.</summary>
internal sealed class Workspace : IDisposable
{
    public const string Date = "2026-12-08";

    public string Root { get; }

    public StringWriter Out { get; private set; } = new();

    public StringWriter Error { get; private set; } = new();

    /// <summary>What stands in for a started program. The judge tests replace it.</summary>
    public Func<ProcessRequest, int> Start { get; set; } = _ => throw new InvalidOperationException("No program is started by this test.");

    /// <summary>What stands in for a download. No test reaches the network.</summary>
    public Func<string, byte[]> Download { get; set; } = url => throw new InvalidOperationException($"No download is made by this test ({url}).");

    public Workspace()
    {
        Root = Path.Combine(Path.GetTempPath(), "exp-tests-" + Guid.NewGuid().ToString("N"));
        Copy(Path.Combine(AppContext.BaseDirectory, "Fixture"), Root);
        TestCorpus.Write(Root);
    }

    public string PathOf(params string[] parts) => Path.Combine([Root, .. parts]);

    /// <summary>Runs `exp` with the workspace as the folder of the experiments. Returns the exit code.</summary>
    public int Exp(params string[] args)
    {
        Out = new StringWriter();
        Error = new StringWriter();
        return Program.Run([.. args, "--root", Root, "--date", Date], new Context(Out, Error) { Start = Start, Download = Download });
    }

    /// <summary>The cells of the fixture with one pair per stratum, and a run over them.</summary>
    public string Run(string name = "2026-12-08-test", string producers = "model-a,model-b", int attempts = 2)
    {
        var cells = PathOf("cells.tsv");
        Assert.Equal(0, Exp("sample", "--inputs", PathOf("inputs"), "--populations", "matrix,external", "--targets", "all",
            "--variants", "schema,no-schema", "--quota", "1", "--seed", "20261208", "--out", cells));
        var run = PathOf("runs", name);
        Assert.Equal(0, Exp("run", "init", run, "--cells", cells, "--producers", producers, "--attempts", attempts.ToString(), "--protocol", "test", "--as-rehearsal"));
        return run;
    }

    public static void Copy(string from, string to)
    {
        Directory.CreateDirectory(to);
        foreach (var file in Directory.GetFiles(from))
        {
            File.Copy(file, Path.Combine(to, Path.GetFileName(file)), overwrite: true);
        }

        foreach (var directory in Directory.GetDirectories(from))
        {
            Copy(directory, Path.Combine(to, Path.GetFileName(directory)));
        }
    }

    public void Dispose()
    {
        if (Directory.Exists(Root))
        {
            Directory.Delete(Root, recursive: true);
        }
    }
}

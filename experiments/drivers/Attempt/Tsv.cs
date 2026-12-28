using System.Text;

namespace Experiments.Drivers.Attempts;

/// <summary>One row of a tab-separated file, by column name. A column the row lacks reads as empty.</summary>
internal sealed class TsvRow
{
    private readonly Dictionary<string, string> cells = new(StringComparer.Ordinal);

    public string this[string column]
    {
        get => cells.GetValueOrDefault(column, string.Empty);
        set => cells[column] = Clean(value);
    }

    private static string Clean(string? value)
        => (value ?? string.Empty).Replace('\t', ' ').Replace("\r", string.Empty, StringComparison.Ordinal).Replace('\n', ' ');
}

/// <summary>
/// A tab-separated file with a header. The header drives everything: columns are found by name,
/// columns this program does not know are kept, and a column it needs and the file lacks is added
/// at the end. CRLF is tolerated on read and kept on write.
/// </summary>
internal sealed class TsvTable
{
    public List<string> Columns { get; } = [];

    public List<TsvRow> Rows { get; } = [];

    public string NewLine { get; private set; } = "\n";

    public static TsvTable Read(string path)
    {
        var text = Text.Utf8.GetString(File.ReadAllBytes(path));
        if (text.Length > 0 && text[0] == Text.ByteOrderMark)
        {
            text = text[1..];
        }

        var table = new TsvTable();
        var lines = text.Split('\n');
        if (lines.Length > 0 && lines[0].EndsWith('\r'))
        {
            table.NewLine = "\r\n";
        }

        var number = 0;
        foreach (var raw in lines)
        {
            number++;
            var line = raw.EndsWith('\r') ? raw[..^1] : raw;
            if (number == 1)
            {
                if (line.Trim().Length == 0)
                {
                    throw new DriverException($"{path} has no header.");
                }

                table.Columns.AddRange(line.Split('\t'));
                continue;
            }

            if (line.Length == 0)
            {
                continue;
            }

            var cells = line.Split('\t');
            if (cells.Length > table.Columns.Count)
            {
                throw new DriverException($"{path}, line {number}: {cells.Length} cells under a header of {table.Columns.Count} columns.");
            }

            var row = new TsvRow();
            for (var i = 0; i < cells.Length; i++)
            {
                row[table.Columns[i]] = cells[i];
            }

            table.Rows.Add(row);
        }

        return table;
    }

    public void EnsureColumns(IEnumerable<string> names)
    {
        foreach (var name in names)
        {
            if (!Columns.Contains(name, StringComparer.Ordinal))
            {
                Columns.Add(name);
            }
        }
    }

    public void Write(string path)
    {
        var builder = new StringBuilder();
        builder.Append(string.Join('\t', Columns)).Append(NewLine);
        foreach (var row in Rows)
        {
            builder.Append(string.Join('\t', Columns.Select(column => row[column]))).Append(NewLine);
        }

        Text.WriteAtomic(path, builder.ToString());
    }
}

/// <summary>
/// The ledger of a run, <c>attempts.tsv</c>. Every change is made under a lock file: the file is read
/// again, one row is changed, and the file is replaced by a rename. Two drivers that work on
/// different producers of one run therefore do not lose each other's rows.
/// </summary>
internal sealed class Ledger(string path)
{
    public static readonly string[] Columns =
    [
        "attempt", "cell", "prompt", "promptSha256", "n", "producer", "model", "version", "channel", "frontend", "site",
        "startedUtc", "seconds", "secondsToFirstToken",
        "tokensIn", "tokensOut", "tokensReasoning", "tokensCacheRead", "tokensCacheWrite",
        "costUsd", "costBasis", "status", "note",
    ];

    public string Path { get; } = path;

    public TsvTable Read()
    {
        if (!File.Exists(Path))
        {
            throw new DriverException($"{Path} does not exist: the ledger of the run is written before the attempts are made.");
        }

        var table = TsvTable.Read(Path);
        foreach (var required in (string[])["attempt", "cell", "producer"])
        {
            if (!table.Columns.Contains(required, StringComparer.Ordinal))
            {
                throw new DriverException($"{Path} has no column \"{required}\".");
            }
        }

        return table;
    }

    /// <summary>Sets cells of one row, found by its attempt identifier.</summary>
    public void Update(string attempt, IReadOnlyDictionary<string, string> values) => Update([(attempt, values)]);

    /// <summary>Sets cells of several rows in one change of the file.</summary>
    public void Update(IReadOnlyCollection<(string Attempt, IReadOnlyDictionary<string, string> Values)> changes)
    {
        using var guard = TsvLock.Acquire(Path);
        var table = Read();
        table.EnsureColumns(Columns);
        var rows = table.Rows.ToLookup(candidate => candidate["attempt"], StringComparer.Ordinal);
        foreach (var (attempt, values) in changes)
        {
            var row = rows[attempt].FirstOrDefault() ?? throw new DriverException($"{Path} no longer holds the attempt {attempt}.");
            foreach (var (column, value) in values)
            {
                table.EnsureColumns([column]);
                row[column] = value;
            }
        }

        table.Write(Path);
    }

}

/// <summary>A lock file beside a tab-separated file, held while the file is read, changed and replaced.</summary>
internal static class TsvLock
{
    public static FileStream Acquire(string path)
    {
        var file = path + ".lock";
        var deadline = DateTime.UtcNow.AddSeconds(60);
        while (true)
        {
            try
            {
                return new FileStream(file, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None, 1, FileOptions.DeleteOnClose);
            }
            catch (IOException) when (DateTime.UtcNow < deadline)
            {
                Thread.Sleep(50);
            }
            catch (UnauthorizedAccessException) when (DateTime.UtcNow < deadline)
            {
                Thread.Sleep(50);
            }
        }
    }
}

using System.Text;

namespace Experiments.Drivers;

/// <summary>
/// A tab-separated table with a header. Columns are found by name, columns the tool does not
/// know are kept, and a file is written with LF through a temporary file and a rename.
/// </summary>
internal sealed class Tsv
{
    public List<string> Header { get; } = [];

    public List<Row> Rows { get; } = [];

    public Tsv(IEnumerable<string> header) => Header.AddRange(header);

    public sealed class Row(Tsv table)
    {
        internal readonly Dictionary<string, string> Values = new(StringComparer.Ordinal);

        /// <summary>The value of a column, empty when the row or the table has none.</summary>
        public string this[string column]
        {
            get => Values.TryGetValue(column, out var value) ? value : string.Empty;
            set
            {
                table.Ensure(column);
                Values[column] = Clean(value);
            }
        }
    }

    /// <summary>A cell holds no tab and no line break: each becomes a space.</summary>
    public static string Clean(string? value) =>
        (value ?? string.Empty).Replace("\r\n", " ").Replace('\t', ' ').Replace('\r', ' ').Replace('\n', ' ').Trim();

    public void Ensure(params string[] columns)
    {
        foreach (var column in columns)
        {
            if (!Header.Contains(column))
            {
                Header.Add(column);
            }
        }
    }

    public bool Has(string column) => Header.Contains(column);

    public Row Add()
    {
        var row = new Row(this);
        Rows.Add(row);
        return row;
    }

    public static Tsv Read(string path)
    {
        if (!File.Exists(path))
        {
            throw new ExpException($"{path}: file not found.");
        }

        return Parse(Text.Read(path), path);
    }

    public static Tsv Parse(string text, string name)
    {
        var lines = Text.Normalize(text).Split('\n');
        var first = Array.FindIndex(lines, line => line.Length > 0);
        if (first < 0)
        {
            throw new ExpException($"{name}: the table has no header.");
        }

        var table = new Tsv(lines[first].Split('\t').Select(column => column.Trim()));
        if (table.Header.Distinct(StringComparer.Ordinal).Count() != table.Header.Count || table.Header.Any(column => column.Length == 0))
        {
            throw new ExpException($"{name}: the header repeats a column or holds an empty one.");
        }

        for (var index = first + 1; index < lines.Length; index++)
        {
            if (lines[index].Length == 0)
            {
                continue;
            }

            var cells = lines[index].Split('\t');
            if (cells.Length > table.Header.Count)
            {
                throw new ExpException($"{name}, line {index + 1}: {cells.Length} cells under a header of {table.Header.Count} columns.");
            }

            var row = table.Add();
            for (var column = 0; column < cells.Length; column++)
            {
                row.Values[table.Header[column]] = cells[column].Trim();
            }
        }

        return table;
    }

    public override string ToString()
    {
        var text = new StringBuilder();
        text.Append(string.Join('\t', Header)).Append('\n');
        foreach (var row in Rows)
        {
            text.Append(string.Join('\t', Header.Select(column => row[column]))).Append('\n');
        }

        return text.ToString();
    }

    public void Write(string path) => Text.Write(path, ToString());

    /// <summary>
    /// The lock file the attempt driver holds while it reads, changes and replaces the file
    /// (`attempts.tsv.lock`). A command that adds rows to a ledger a driver may be working on holds it too.
    /// </summary>
    public static FileStream Lock(string path)
    {
        var deadline = DateTime.UtcNow.AddSeconds(60);
        while (true)
        {
            try
            {
                return new FileStream(path + ".lock", FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None, 1, FileOptions.DeleteOnClose);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException && DateTime.UtcNow < deadline)
            {
                Thread.Sleep(50);
            }
        }
    }
}

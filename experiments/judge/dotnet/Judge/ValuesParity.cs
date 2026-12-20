using System.Globalization;

namespace Experiments.Judge;

/// <summary>
/// <c>judge --check-values &lt;file&gt;</c>: checks the comparison of values against the parity
/// table both judges read (<c>../values-parity.tsv</c>). Each row holds a left and a right value,
/// each with a type of the table's vocabulary, and whether the two are the same. The values are
/// made as the CLR types a framework would hand over, normalized and compared as rows are.
/// Exit code 0 when every row holds, 1 otherwise, 2 when the file cannot be read.
/// </summary>
internal static class ValuesParity
{
    /// <summary>The enumeration of the table: Red, Green, Blue with the underlying numbers 0, 1, 2 (the ordinals of the Java judge).</summary>
    public enum Color
    {
        Red,
        Green,
        Blue,
    }

    public static int Check(string file)
    {
        string[] lines;
        try
        {
            lines = File.ReadAllLines(file);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            Console.Error.WriteLine($"the parity file {file} cannot be read: {exception.Message}");
            return 2;
        }

        var failures = 0;
        var rows = 0;
        foreach (var raw in lines.Skip(1))
        {
            var line = raw.TrimEnd('\r');
            if (line.Length == 0 || line.StartsWith('#'))
            {
                continue;
            }

            var parts = line.Split('\t');
            if (parts.Length < 5)
            {
                Console.Error.WriteLine($"a row of the parity file has fewer than five fields: {line}");
                return 2;
            }

            rows++;
            string result;
            try
            {
                var same = Values.Same(Values.Normalize(Make(parts[0], parts[1])), Values.Normalize(Make(parts[2], parts[3])));
                var expected = parts[4] == "same";
                result = same == expected ? "ok" : $"FAILED: {(same ? "same" : "differs")}, expected {parts[4]}";
            }
            catch (Exception exception) when (exception is FormatException or ArgumentException or OverflowException)
            {
                result = "FAILED: " + exception.Message;
            }

            if (result != "ok")
            {
                failures++;
            }

            Console.WriteLine($"{parts[0]} {parts[1]} | {parts[2]} {parts[3]}: {result}");
        }

        Console.WriteLine(failures == 0 ? $"values parity: {rows} rows hold" : $"values parity FAILED: {failures} of {rows} rows");
        return failures == 0 ? 0 : 1;
    }

    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    /// <summary>The value of a cell of the table as the CLR type a framework hands over for its type.</summary>
    private static object? Make(string type, string value) => type switch
    {
        "null" => null,
        "bool" => bool.Parse(value),
        "byte" => byte.Parse(value, Invariant),
        "short" => short.Parse(value, Invariant),
        "int" => int.Parse(value, Invariant),
        "long" => long.Parse(value, Invariant),
        "decimal" => decimal.Parse(value, NumberStyles.Float, Invariant),
        "double" => double.Parse(value, NumberStyles.Float, Invariant),
        "float" => float.Parse(value, NumberStyles.Float, Invariant),
        "string" => value,
        "char" => value.Length == 1 ? value[0] : throw new FormatException($"{value} is no single character"),
        "enum" => Enum.Parse<Color>(value),
        "datetime" => DateTime.Parse(value, Invariant, DateTimeStyles.RoundtripKind),
        "date" => DateOnly.Parse(value, Invariant),
        "datetimeoffset" => DateTimeOffset.Parse(value, Invariant),
        "time" => TimeOnly.Parse(value, Invariant),
        "guid" => Guid.Parse(value),
        "bytes" => Convert.FromHexString(value.StartsWith("0x", StringComparison.OrdinalIgnoreCase) ? value[2..] : value),
        _ => throw new FormatException($"the parity file names an unknown type {type}"),
    };
}

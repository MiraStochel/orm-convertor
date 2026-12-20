using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace Experiments.Inputs.Import;

/// <summary>
/// The database the references are run in: <c>ExperimentsImport</c> on the server of the connection string, created when it
/// is missing. Every check gets a schema of its own, which is dropped after it.
/// </summary>
internal sealed class Database
{
    public const string Name = "ExperimentsImport";

    private const string SchemaPrefix = "import_";

    private const string DropSchemaSql =
        """
        DECLARE @sql NVARCHAR(MAX) = N'';

        SELECT @sql = @sql + N'ALTER TABLE ' + QUOTENAME(s.name) + N'.' + QUOTENAME(t.name)
                           + N' DROP CONSTRAINT ' + QUOTENAME(fk.name) + N';'
        FROM sys.foreign_keys fk
        JOIN sys.tables t ON t.object_id = fk.parent_object_id
        JOIN sys.schemas s ON s.schema_id = t.schema_id
        WHERE s.name = @schema;

        SELECT @sql = @sql + N'DROP TABLE ' + QUOTENAME(s.name) + N'.' + QUOTENAME(t.name) + N';'
        FROM sys.tables t
        JOIN sys.schemas s ON s.schema_id = t.schema_id
        WHERE s.name = @schema;

        SELECT @sql = @sql + N'DROP SYNONYM ' + QUOTENAME(s.name) + N'.' + QUOTENAME(y.name) + N';'
        FROM sys.synonyms y
        JOIN sys.schemas s ON s.schema_id = y.schema_id
        WHERE s.name = @schema;

        IF EXISTS (SELECT 1 FROM sys.schemas WHERE name = @schema)
            SET @sql = @sql + N'DROP SCHEMA ' + QUOTENAME(@schema) + N';';

        IF LEN(@sql) > 0
            EXEC sp_executesql @sql;
        """;

    private static readonly Regex Parameter = new(@"(?<!@)@([A-Za-z_][A-Za-z0-9_]*)", RegexOptions.CultureInvariant);

    private static readonly Regex Moment = new(@"^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(\.\d+)?$", RegexOptions.CultureInvariant);

    private readonly string connectionString;

    private int schemas;

    /// <param name="server">An ADO.NET connection string without a database.</param>
    public Database(string server)
    {
        using (var master = new SqlConnection(server))
        {
            master.Open();
            Execute(master, $"IF DB_ID(N'{Name}') IS NULL CREATE DATABASE [{Name}];");
        }

        connectionString = new SqlConnectionStringBuilder(server) { InitialCatalog = Name }.ConnectionString;
        DropLeftovers();
    }

    /// <summary>Creates a schema, runs the script in it with the placeholder filled, and returns the name of the schema.</summary>
    public string Load(string script)
    {
        var schema = $"{SchemaPrefix}{++schemas}";
        using var connection = Open();
        Drop(connection, schema);
        Execute(connection, $"CREATE SCHEMA [{schema}];");

        foreach (var batch in Text.Batches(script.Replace(Text.SchemaPlaceholder, schema, StringComparison.Ordinal)))
        {
            Execute(connection, batch);
        }

        return schema;
    }

    /// <summary>Writes the dirty pages and empties the buffer pool, so the next run reads its data from disk. Needs sysadmin.</summary>
    public void Cold()
    {
        using var connection = Open();
        Execute(connection, "CHECKPOINT;");
        Execute(connection, "DBCC DROPCLEANBUFFERS WITH NO_INFOMSGS;");
    }

    /// <summary>The first line of the version of the server.</summary>
    public string Version()
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT @@VERSION;";
        return ((string)command.ExecuteScalar()!).Split('\n')[0].Trim();
    }

    public void Drop(string schema)
    {
        using var connection = Open();
        Drop(connection, schema);
    }

    /// <summary>The tables of a schema with their columns, as one line per column: what two scripts of the same tables agree on.</summary>
    public List<string> Columns(string schema)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText =
            """
            SELECT c.TABLE_NAME + N'.' + c.COLUMN_NAME + N' ' + c.DATA_TYPE + N' ' + c.IS_NULLABLE
            FROM INFORMATION_SCHEMA.COLUMNS c
            WHERE c.TABLE_SCHEMA = @schema
            ORDER BY c.TABLE_NAME, c.ORDINAL_POSITION;
            """;
        command.Parameters.AddWithValue("@schema", schema);

        var lines = new List<string>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            lines.Add(reader.GetString(0));
        }

        return lines;
    }

    /// <summary>
    /// Runs a reference in the schema and returns the names of its columns and its rows. A parameter bound to an array is
    /// written as a parenthesized list of scalar parameters, so <c>IN @ids</c> runs as <c>IN (@ids_0, @ids_1)</c>. With a limit
    /// it reads at most one row more than the limit and cancels the rest.
    /// </summary>
    public (List<string> Columns, List<object?[]> Rows) Run(string schema, string reference, JsonObject? arguments, int timeout = 120, bool columnsOnly = false, int? limit = null)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandTimeout = timeout;

        var used = new HashSet<string>(StringComparer.Ordinal);
        command.CommandText = Parameter.Replace(reference.Replace(Text.SchemaPlaceholder, schema, StringComparison.Ordinal), match =>
        {
            var name = match.Groups[1].Value;
            if (arguments is null || !arguments.TryGetPropertyValue(name, out var value))
            {
                throw new ImportException($"the reference names @{name}, which is no argument of the item");
            }

            var first = used.Add(name);
            if (value is JsonArray array)
            {
                if (array.Count == 0)
                {
                    return "(SELECT NULL WHERE 1 = 0)";
                }

                var names = array.Select((_, index) => $"@{name}_{index}").ToList();
                if (first)
                {
                    for (var index = 0; index < array.Count; index++)
                    {
                        command.Parameters.Add(Bound(names[index], Scalar(name, array[index])));
                    }
                }

                return "(" + string.Join(", ", names) + ")";
            }

            if (first)
            {
                command.Parameters.Add(Bound("@" + name, Scalar(name, value)));
            }

            return match.Value;
        });

        var unused = (arguments?.Select(pair => pair.Key) ?? []).Where(name => !used.Contains(name)).ToList();
        if (unused.Count > 0)
        {
            throw new ImportException($"the reference binds no @{string.Join(", @", unused)}, which the item states as an argument");
        }

        // With columnsOnly the server describes the result and reads no row.
        using var reader = command.ExecuteReader(columnsOnly ? System.Data.CommandBehavior.SchemaOnly : System.Data.CommandBehavior.Default);
        var columns = Enumerable.Range(0, reader.FieldCount).Select(reader.GetName).ToList();
        var rows = new List<object?[]>();
        while (reader.Read())
        {
            var row = new object?[reader.FieldCount];
            for (var index = 0; index < row.Length; index++)
            {
                row[index] = reader.IsDBNull(index) ? null : reader.GetValue(index);
            }

            rows.Add(row);
            if (rows.Count > limit)
            {
                command.Cancel();
                break;
            }
        }

        return (columns, rows);
    }

    /// <summary>
    /// The parameter of a value, typed by the rules of FORMATS, section 2: a whole number is int, or bigint when it does not
    /// fit, another number decimal, a moment datetime2, a GUID uniqueidentifier, a boolean bit, any other string nvarchar.
    /// </summary>
    private static SqlParameter Bound(string name, object value) => value switch
    {
        int => new SqlParameter(name, System.Data.SqlDbType.Int) { Value = value },
        long => new SqlParameter(name, System.Data.SqlDbType.BigInt) { Value = value },
        decimal => new SqlParameter(name, System.Data.SqlDbType.Decimal) { Value = value },
        DateTime => new SqlParameter(name, System.Data.SqlDbType.DateTime2) { Value = value },
        Guid => new SqlParameter(name, System.Data.SqlDbType.UniqueIdentifier) { Value = value },
        bool => new SqlParameter(name, System.Data.SqlDbType.Bit) { Value = value },
        string text => new SqlParameter(name, System.Data.SqlDbType.NVarChar, Math.Max(text.Length, 1)) { Value = value },
        _ => new SqlParameter(name, DBNull.Value),
    };

    /// <summary>A value of <c>args</c> as the .NET value it binds as: a number, a string, a boolean, null, a moment, a GUID.</summary>
    private static object Scalar(string name, JsonNode? node)
    {
        if (node is null)
        {
            return DBNull.Value;
        }

        if (node is not JsonValue value)
        {
            throw new ImportException($"the argument {name} is neither a scalar nor an array of scalars");
        }

        switch (value.GetValueKind())
        {
            case JsonValueKind.True:
                return true;
            case JsonValueKind.False:
                return false;
            case JsonValueKind.String:
            {
                var text = value.GetValue<string>();
                return Moment.IsMatch(text) ? DateTime.Parse(text, CultureInfo.InvariantCulture, DateTimeStyles.None)
                    : Guid.TryParseExact(text, "D", out var guid) ? guid
                    : text;
            }

            case JsonValueKind.Number:
            {
                var number = decimal.Parse(value.ToJsonString(), NumberStyles.Float, CultureInfo.InvariantCulture);
                // A whole number binds as an integer: OFFSET and FETCH take nothing else. Each branch is boxed on its
                // own, or the three would meet in decimal.
                if (number == decimal.Truncate(number) && number is >= int.MinValue and <= int.MaxValue)
                {
                    return (int)number;
                }

                return number == decimal.Truncate(number) && number is >= long.MinValue and <= long.MaxValue ? (long)number : number;
            }

            default:
                throw new ImportException($"the argument {name} has a value of a kind FORMATS does not name");
        }
    }

    private void DropLeftovers()
    {
        using var connection = Open();
        var leftovers = new List<string>();
        using (var command = connection.CreateCommand())
        {
            command.CommandText = "SELECT name FROM sys.schemas WHERE name LIKE @prefix;";
            command.Parameters.AddWithValue("@prefix", SchemaPrefix.Replace("_", "[_]", StringComparison.Ordinal) + "%");
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                leftovers.Add(reader.GetString(0));
            }
        }

        foreach (var schema in leftovers)
        {
            Drop(connection, schema);
        }
    }

    private SqlConnection Open()
    {
        var connection = new SqlConnection(connectionString);
        connection.Open();
        return connection;
    }

    private static void Drop(SqlConnection connection, string schema)
    {
        using var command = connection.CreateCommand();
        command.CommandText = DropSchemaSql;
        command.Parameters.AddWithValue("@schema", schema);
        command.ExecuteNonQuery();
    }

    private static void Execute(SqlConnection connection, string sql)
    {
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }
}

/// <summary>
/// The text form in which the stored expected results of the source material state a result, so that the rows of a reference
/// can be compared with them: one line per row, fields separated by a tab, a decimal at a stated scale, an approximate number
/// at a stated number of significant digits, a moment with three fractional digits, a string in quotes. Rows stay in the
/// order they came where the query orders them, and rows that agree on the ordering key are sorted by their line. A result
/// without an ordering is sorted whole.
/// </summary>
internal static class StoredResult
{
    public sealed record Settings(int DecimalScale = 6, int FloatSignificantDigits = 12, int FractionalSecondDigits = 3);

    public static List<string> Lines(string path)
    {
        var lines = Text.WithoutByteOrderMark(Text.Read(path)).Split('\n').ToList();
        if (lines.Count > 0 && lines[^1].Length == 0)
        {
            lines.RemoveAt(lines.Count - 1);
        }

        return lines;
    }

    /// <summary>The rows in the stored form, and whether two rows of an ordered result agree on the whole ordering key.</summary>
    public static (List<string> Lines, bool Ties) Render(IEnumerable<object?[]> rows, Settings settings, IReadOnlyList<string> fields, IReadOnlyList<string> orderingKey)
    {
        var key = orderingKey
            .Select(name => Enumerable.Range(0, fields.Count).First(index => string.Equals(fields[index], name, StringComparison.OrdinalIgnoreCase)))
            .Distinct()
            .ToList();

        var rendered = rows.Select(row => row.Select(field => Field(field, settings)).ToList()).ToList();
        if (key.Count == 0)
        {
            return ([.. rendered.Select(row => string.Join('\t', row)).Order(StringComparer.Ordinal)], false);
        }

        var result = new List<string>(rendered.Count);
        var ties = false;
        var start = 0;
        while (start < rendered.Count)
        {
            var end = start + 1;
            while (end < rendered.Count && key.All(index => rendered[start][index] == rendered[end][index]))
            {
                end++;
            }

            ties |= end - start > 1;
            result.AddRange(rendered.Skip(start).Take(end - start).Select(row => string.Join('\t', row)).Order(StringComparer.Ordinal));
            start = end;
        }

        return (result, ties);
    }

    private static string Field(object? value, Settings settings) => value switch
    {
        null or DBNull => "NULL",
        bool flag => flag ? "true" : "false",
        sbyte or byte or short or ushort or int or uint or long or ulong
            => Convert.ToInt64(value, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture),
        decimal exact => Math.Round(exact, settings.DecimalScale, MidpointRounding.ToEven)
            .ToString("F" + settings.DecimalScale.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture),
        float approximate => Approximate(approximate, settings.FloatSignificantDigits),
        double approximate => Approximate(approximate, settings.FloatSignificantDigits),
        DateTime moment => moment.ToString(
            "yyyy-MM-dd'T'HH:mm:ss" + (settings.FractionalSecondDigits > 0 ? "." + new string('f', settings.FractionalSecondDigits) : string.Empty),
            CultureInfo.InvariantCulture),
        DateOnly date => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        string text => Quoted(text),
        _ => throw new ImportException($"a value of type {value.GetType().FullName} has no stored form"),
    };

    private static string Approximate(double value, int significantDigits)
    {
        var exact = (decimal)value;
        if (exact != 0m)
        {
            var exponent = (int)Math.Floor(Math.Log10((double)Math.Abs(exact)));
            exact = Math.Round(exact, Math.Clamp(significantDigits - 1 - exponent, 0, 28), MidpointRounding.ToEven);
        }

        return exact.ToString("0.############################", CultureInfo.InvariantCulture);
    }

    private static string Quoted(string value)
    {
        var text = new System.Text.StringBuilder(value.Length + 2).Append('"');
        foreach (var character in value)
        {
            text.Append(character switch
            {
                '"' => "\\\"",
                '\\' => "\\\\",
                '\t' => "\\t",
                '\n' => "\\n",
                '\r' => "\\r",
                _ => character.ToString(),
            });
        }

        return text.Append('"').ToString();
    }
}

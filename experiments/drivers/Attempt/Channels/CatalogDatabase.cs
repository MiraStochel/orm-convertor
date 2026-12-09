using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace Experiments.Drivers.Attempts.Channels;

/// <summary>
/// The database the tool's catalog connection points at, for the variant <c>schema</c>. The driver
/// owns it: before a cell it drops every table of one schema and creates the tables of the cell's
/// input there. It creates no database and touches no other schema, except for a foreign key of
/// another schema that points into this one.
/// </summary>
internal static partial class CatalogDatabase
{
    private static readonly string[] SystemDatabases = ["master", "model", "msdb", "tempdb"];

    [GeneratedRegex(@"^[A-Za-z_][A-Za-z0-9_]*$")]
    private static partial Regex SchemaName();

    [GeneratedRegex(@"^[ \t]*GO[ \t]*;?[ \t]*$", RegexOptions.IgnoreCase | RegexOptions.Multiline)]
    private static partial Regex BatchSeparator();

    public static void CheckSchemaName(string schema, string file)
    {
        if (!SchemaName().IsMatch(schema))
        {
            throw new DriverException($"{file}: the catalog schema \"{schema}\" is not a plain identifier.");
        }
    }

    public static void CheckConnection(string connection, string file)
    {
        SqlConnectionStringBuilder builder;
        try
        {
            builder = new SqlConnectionStringBuilder(connection);
        }
        catch (ArgumentException e)
        {
            throw new DriverException($"{file}: \"extra.catalogConnection\" is no connection string: {e.Message}");
        }

        if (builder.InitialCatalog.Length == 0 || SystemDatabases.Contains(builder.InitialCatalog, StringComparer.OrdinalIgnoreCase))
        {
            throw new DriverException($"{file}: \"extra.catalogConnection\" names no database of its own. The driver drops tables in the database it is given.");
        }
    }

    /// <summary>The batches of a script: the text between lines that hold only <c>GO</c>. CRLF is tolerated.</summary>
    public static List<string> Batches(string script)
        => [.. BatchSeparator().Split(Text.Lf(script)).Where(batch => batch.Trim().Length > 0)];

    /// <summary>Drops every table of the schema and runs the script, with <c>{{schema}}</c> replaced by the schema's name.</summary>
    public static async Task ResetAsync(string connection, string schema, string script, CancellationToken cancellation)
    {
        await using var database = new SqlConnection(connection);
        await database.OpenAsync(cancellation);

        const string Drop = """
            DECLARE @sql nvarchar(max) = N'';
            SELECT @sql += N'ALTER TABLE ' + QUOTENAME(SCHEMA_NAME(parent.schema_id)) + N'.' + QUOTENAME(parent.name)
                + N' DROP CONSTRAINT ' + QUOTENAME(fk.name) + N';'
            FROM sys.foreign_keys AS fk
            JOIN sys.tables AS parent ON parent.object_id = fk.parent_object_id
            JOIN sys.tables AS referenced ON referenced.object_id = fk.referenced_object_id
            WHERE SCHEMA_NAME(parent.schema_id) = @schema OR SCHEMA_NAME(referenced.schema_id) = @schema;
            EXEC sys.sp_executesql @sql;

            SET @sql = N'';
            SELECT @sql += N'DROP TABLE ' + QUOTENAME(SCHEMA_NAME(schema_id)) + N'.' + QUOTENAME(name) + N';'
            FROM sys.tables WHERE SCHEMA_NAME(schema_id) = @schema;
            EXEC sys.sp_executesql @sql;

            IF SCHEMA_ID(@schema) IS NULL
            BEGIN
                SET @sql = N'CREATE SCHEMA ' + QUOTENAME(@schema);
                EXEC sys.sp_executesql @sql;
            END
            """;

        await using (var drop = new SqlCommand(Drop, database))
        {
            drop.Parameters.AddWithValue("@schema", schema);
            await drop.ExecuteNonQueryAsync(cancellation);
        }

        foreach (var batch in Batches(script.Replace("{{schema}}", schema, StringComparison.Ordinal)))
        {
            await using var command = new SqlCommand(batch, database) { CommandTimeout = 120 };
            await command.ExecuteNonQueryAsync(cancellation);
        }
    }
}

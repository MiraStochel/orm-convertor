using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace Experiments.Judge;

/// <summary>
/// The database Experiments on the server EXPERIMENTS_SQLSERVER names, one schema per judged
/// attempt. The judge creates the database when it is missing, drops and recreates its own
/// schema, and touches nothing else on the server.
/// </summary>
internal static class Db
{
    public const string Database = "Experiments";

    private const string DefaultServer = @"Server=(localdb)\MSSQLLocalDB;Integrated Security=true;TrustServerCertificate=true";

    private static readonly Regex Go = new(@"^[ \t]*GO[ \t]*(?:--.*)?$", RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.CultureInvariant);

    /// <summary>The connection string of the database Experiments.</summary>
    public static string ConnectionString { get; } = For(Database);

    private static string For(string database)
    {
        var stated = Environment.GetEnvironmentVariable("EXPERIMENTS_SQLSERVER") is { Length: > 0 } value ? value : DefaultServer;
        try
        {
            return new SqlConnectionStringBuilder(stated) { InitialCatalog = database, ApplicationName = "ExperimentsJudge" }.ConnectionString;
        }
        catch (Exception exception) when (exception is ArgumentException or FormatException or KeyNotFoundException)
        {
            throw new JudgeException($"EXPERIMENTS_SQLSERVER is no ADO.NET connection string: {exception.Message}", exception);
        }
    }

    /// <summary>
    /// The schema of an attempt: x_ and the attempt identifier with every other character than a
    /// letter or a digit as _, at most 100 characters; a longer name is cut and closed with a hash
    /// of the whole. The normalized verdict of an attempt has a schema of its own (_n), so both
    /// verdicts of one attempt can be judged at once.
    /// </summary>
    public static string SchemaOf(string attempt, bool normalized)
    {
        var name = "x_" + Regex.Replace(attempt, "[^A-Za-z0-9]", "_") + (normalized ? "_n" : string.Empty);
        if (name.Length <= 100)
        {
            return name;
        }

        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(name)))[..8].ToLowerInvariant();
        return name[..91] + "_" + hash;
    }

    /// <summary>Creates the database when it is missing. Another judge may create it at the same moment.</summary>
    public static void EnsureDatabase()
    {
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                using var connection = new SqlConnection(For("master"));
                connection.Open();
                using var command = connection.CreateCommand();
                command.CommandText = $"IF DB_ID(N'{Database}') IS NULL CREATE DATABASE [{Database}] COLLATE SQL_Latin1_General_CP1_CI_AS;";
                command.CommandTimeout = 120;
                command.ExecuteNonQuery();

                command.CommandText = $"SELECT state_desc FROM sys.databases WHERE name = N'{Database}';";
                if (command.ExecuteScalar() as string == "ONLINE")
                {
                    return;
                }
            }
            catch (SqlException exception) when (attempt < 10 && exception.Number is 1801 or 1802 or 1807 or 5170 or 1205)
            {
                // Created by another process between the test and the statement.
            }
            catch (SqlException exception)
            {
                throw new JudgeException($"the server of EXPERIMENTS_SQLSERVER does not answer or refuses to create the database {Database}: {exception.Message}", exception);
            }

            if (attempt >= 10)
            {
                throw new JudgeException($"the database {Database} is not online");
            }

            Thread.Sleep(1000);
        }
    }

    /// <summary>Drops the schema with everything in it and creates it again from the fixture.</summary>
    public static void ResetSchema(string schema, string fixtureScript)
    {
        EnsureDatabase();
        using var connection = new SqlConnection(ConnectionString);
        connection.Open();

        Execute(connection, DropScript, schema);
        Execute(connection, $"CREATE SCHEMA [{schema}];", null);

        var batches = Batches(fixtureScript.Replace("{{schema}}", schema, StringComparison.Ordinal)).ToList();
        for (var index = 0; index < batches.Count; index++)
        {
            try
            {
                Execute(connection, batches[index], null);
            }
            catch (SqlException exception)
            {
                throw new JudgeException($"fixture batch {index + 1} of {batches.Count} failed: {exception.Message}\n{batches[index]}", exception);
            }
        }
    }

    /// <summary>
    /// Drops the schema with everything in it; nothing where it does not exist. It waits ten
    /// seconds for a lock: an item past its time limit may still hold one until the process ends.
    /// </summary>
    public static void DropSchema(string schema)
    {
        using var connection = new SqlConnection(ConnectionString);
        connection.Open();
        Execute(connection, "SET LOCK_TIMEOUT 10000;", null);
        Execute(connection, DropScript, schema);
    }

    /// <summary>The batches of a script: split at the lines that hold GO alone, CRLF or LF.</summary>
    public static IEnumerable<string> Batches(string script)
        => Go.Split(script.Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n'))
            .Where(batch => batch.Trim().Length > 0 && !OnlyComments(batch));

    private static bool OnlyComments(string batch)
        => batch.Split('\n').All(line => line.Trim().Length == 0 || line.TrimStart().StartsWith("--", StringComparison.Ordinal));

    private static void Execute(SqlConnection connection, string sql, string? schema)
    {
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.CommandTimeout = 300;
        if (schema is not null)
        {
            command.Parameters.AddWithValue("@schema", schema);
        }

        command.ExecuteNonQuery();
    }

    /// <summary>Every object of the schema - foreign keys pointing into it first - and the schema itself.</summary>
    private const string DropScript = """
        DECLARE @sql nvarchar(max) = N'';
        IF SCHEMA_ID(@schema) IS NULL RETURN;
        SELECT @sql += N'ALTER TABLE ' + QUOTENAME(OBJECT_SCHEMA_NAME(fk.parent_object_id)) + N'.' + QUOTENAME(OBJECT_NAME(fk.parent_object_id)) + N' DROP CONSTRAINT ' + QUOTENAME(fk.name) + N';' + CHAR(10)
          FROM sys.foreign_keys AS fk
         WHERE fk.schema_id = SCHEMA_ID(@schema)
            OR fk.referenced_object_id IN (SELECT t.object_id FROM sys.tables AS t WHERE t.schema_id = SCHEMA_ID(@schema));
        SELECT @sql += N'DROP VIEW ' + QUOTENAME(@schema) + N'.' + QUOTENAME(name) + N';' + CHAR(10) FROM sys.views WHERE schema_id = SCHEMA_ID(@schema);
        SELECT @sql += N'DROP TABLE ' + QUOTENAME(@schema) + N'.' + QUOTENAME(name) + N';' + CHAR(10) FROM sys.tables WHERE schema_id = SCHEMA_ID(@schema);
        SELECT @sql += N'DROP PROCEDURE ' + QUOTENAME(@schema) + N'.' + QUOTENAME(name) + N';' + CHAR(10) FROM sys.procedures WHERE schema_id = SCHEMA_ID(@schema);
        SELECT @sql += N'DROP FUNCTION ' + QUOTENAME(@schema) + N'.' + QUOTENAME(name) + N';' + CHAR(10) FROM sys.objects WHERE schema_id = SCHEMA_ID(@schema) AND type IN ('FN', 'IF', 'TF', 'FS', 'FT');
        SELECT @sql += N'DROP SEQUENCE ' + QUOTENAME(@schema) + N'.' + QUOTENAME(name) + N';' + CHAR(10) FROM sys.sequences WHERE schema_id = SCHEMA_ID(@schema);
        SELECT @sql += N'DROP SYNONYM ' + QUOTENAME(@schema) + N'.' + QUOTENAME(name) + N';' + CHAR(10) FROM sys.synonyms WHERE schema_id = SCHEMA_ID(@schema);
        SELECT @sql += N'DROP TYPE ' + QUOTENAME(@schema) + N'.' + QUOTENAME(name) + N';' + CHAR(10) FROM sys.types WHERE schema_id = SCHEMA_ID(@schema) AND is_user_defined = 1;
        EXEC sys.sp_executesql @sql;
        SET @sql = N'DROP SCHEMA ' + QUOTENAME(@schema) + N';';
        EXEC sys.sp_executesql @sql;
        """;
}

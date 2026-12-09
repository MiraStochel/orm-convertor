package experiments.judge;

import java.nio.charset.StandardCharsets;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;
import java.sql.Connection;
import java.sql.DriverManager;
import java.sql.PreparedStatement;
import java.sql.ResultSet;
import java.sql.ResultSetMetaData;
import java.sql.SQLException;
import java.sql.Statement;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.time.OffsetDateTime;
import java.util.ArrayList;
import java.util.HexFormat;
import java.util.List;
import java.util.Locale;
import java.util.Map;
import java.util.UUID;
import java.util.regex.Matcher;
import java.util.regex.Pattern;

/**
 * The database Experiments on the server EXPERIMENTS_JDBC names (a JDBC URL without a database),
 * with the login EXPERIMENTS_JDBC_USER / EXPERIMENTS_JDBC_PASSWORD, one schema per judged
 * attempt. The judge creates the database when it is missing, drops and recreates its own
 * schema, and touches nothing else on the server.
 */
final class Db {

    static final String DATABASE = "Experiments";
    static final String DRIVER = "com.microsoft.sqlserver.jdbc.SQLServerDriver";

    static final String SERVER = env("EXPERIMENTS_JDBC", "jdbc:sqlserver://sqlserver:1433;encrypt=true;trustServerCertificate=true");

    /** The login, or null where the URL carries it. */
    static final String USER = env("EXPERIMENTS_JDBC_USER", null);
    static final String PASSWORD = env("EXPERIMENTS_JDBC_PASSWORD", null);

    private Db() {
    }

    private static String env(String name, String fallback) {
        String value = System.getenv(name);
        return value == null || value.isEmpty() ? fallback : value;
    }

    /** The URL of the database Experiments, which the frameworks connect to. */
    static String url() {
        return url(DATABASE);
    }

    private static String url(String database) {
        return SERVER + (SERVER.endsWith(";") ? "" : ";") + "databaseName=" + database + ";applicationName=ExperimentsJudgeJava";
    }

    private static Connection connect(String database) throws SQLException {
        return USER == null ? DriverManager.getConnection(url(database)) : DriverManager.getConnection(url(database), USER, PASSWORD);
    }

    static Connection connect() throws SQLException {
        return connect(DATABASE);
    }

    /**
     * The schema of an attempt: x_ and the attempt identifier with every other character than a
     * letter or a digit as _, at most 100 characters; a longer name is cut and closed with a hash
     * of the whole. The normalized verdict of an attempt has a schema of its own (_n), so both
     * verdicts of one attempt can be judged at once.
     */
    static String schemaOf(String attempt, boolean normalized) {
        String name = "x_" + attempt.replaceAll("[^A-Za-z0-9]", "_") + (normalized ? "_n" : "");
        if (name.length() <= 100) {
            return name;
        }
        try {
            byte[] hash = MessageDigest.getInstance("SHA-256").digest(name.getBytes(StandardCharsets.UTF_8));
            return name.substring(0, 91) + "_" + HexFormat.of().formatHex(hash).substring(0, 8);
        } catch (NoSuchAlgorithmException e) {
            throw new IllegalStateException(e);
        }
    }

    /** Creates the database when it is missing. Another judge may create it at the same moment. */
    static void ensureDatabase() {
        for (int attempt = 1; ; attempt++) {
            try (Connection connection = connect("master");
                 Statement statement = connection.createStatement()) {
                statement.setQueryTimeout(120);
                statement.execute("IF DB_ID(N'" + DATABASE + "') IS NULL CREATE DATABASE [" + DATABASE + "] COLLATE SQL_Latin1_General_CP1_CI_AS;");
                try (ResultSet state = statement.executeQuery("SELECT state_desc FROM sys.databases WHERE name = N'" + DATABASE + "';")) {
                    if (state.next() && "ONLINE".equals(state.getString(1))) {
                        return;
                    }
                }
            } catch (SQLException e) {
                // 1801, 1802, 1807, 5170: created by another process between the test and the statement. 1205: a deadlock.
                int code = e.getErrorCode();
                boolean concurrent = code == 1801 || code == 1802 || code == 1807 || code == 5170 || code == 1205;
                if (!concurrent || attempt >= 10) {
                    throw new JudgeException("the server of EXPERIMENTS_JDBC does not answer or refuses to create the database " + DATABASE + ": " + e.getMessage(), e);
                }
            }

            if (attempt >= 10) {
                throw new JudgeException("the database " + DATABASE + " is not online");
            }
            try {
                Thread.sleep(1000);
            } catch (InterruptedException e) {
                Thread.currentThread().interrupt();
                throw new JudgeException("interrupted while waiting for the database " + DATABASE, e);
            }
        }
    }

    /** Drops the schema with everything in it and creates it again from the fixture; the same end state however often it runs. */
    static void resetSchema(String schema, String fixtureScript) {
        ensureDatabase();
        try (Connection connection = connect()) {
            execute(connection, dropScript(schema));
            execute(connection, "CREATE SCHEMA [" + schema + "];");
            List<String> batches = batches(fixtureScript.replace("{{schema}}", schema));
            for (int index = 0; index < batches.size(); index++) {
                try {
                    execute(connection, batches.get(index));
                } catch (SQLException e) {
                    throw new JudgeException("fixture batch " + (index + 1) + " of " + batches.size() + " failed: " + e.getMessage() + "\n" + batches.get(index), e);
                }
            }
        } catch (SQLException e) {
            throw new JudgeException("the schema " + schema + " cannot be recreated: " + e.getMessage(), e);
        }
    }

    /**
     * Drops the schema with everything in it; nothing where it does not exist. It waits ten
     * seconds for a lock: an item past its time limit may still hold one until the process ends.
     */
    static void dropSchema(String schema) throws SQLException {
        try (Connection connection = connect()) {
            execute(connection, "SET LOCK_TIMEOUT 10000;");
            execute(connection, dropScript(schema));
        }
    }

    private static final Pattern GO = Pattern.compile("^[ \\t]*GO[ \\t]*(?:--.*)?$", Pattern.CASE_INSENSITIVE | Pattern.MULTILINE);

    /** The batches of a script: split at the lines that hold GO alone, CRLF or LF. */
    static List<String> batches(String script) {
        List<String> batches = new ArrayList<>();
        for (String batch : GO.split(script.replace("\r\n", "\n").replace('\r', '\n'))) {
            if (batch.trim().isEmpty()) {
                continue;
            }
            boolean onlyComments = true;
            for (String line : batch.split("\n")) {
                if (!line.trim().isEmpty() && !line.trim().startsWith("--")) {
                    onlyComments = false;
                    break;
                }
            }
            if (!onlyComments) {
                batches.add(batch);
            }
        }
        return batches;
    }

    private static void execute(Connection connection, String sql) throws SQLException {
        try (Statement statement = connection.createStatement()) {
            statement.setQueryTimeout(300);
            statement.execute(sql);
        }
    }

    /** Every object of the schema - foreign keys pointing into it first - and the schema itself. The name is [A-Za-z0-9_] only. */
    private static String dropScript(String schema) {
        return """
            DECLARE @schema sysname = N'%s';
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
            """.formatted(schema);
    }

    // ---- the reference ----------------------------------------------------------------------

    private static final Pattern IN_ARRAY = Pattern.compile("(?i)\\bIN\\s*(\\(\\s*)?@(\\w+)\\b(\\s*\\))?");
    private static final Pattern PARAMETER = Pattern.compile("(?<![@\\w])@(\\w+)\\b");

    /**
     * The rows of the reference SQL, read by position, with the arguments bound as JDBC
     * parameters: every {@code @name} of an argument becomes a marker, an array argument after
     * IN ({@code IN @ids} or {@code IN (@ids)}) one marker per element.
     */
    static List<Object[]> reference(String sql, Map<String, Object> args, int fields, int timeoutSeconds) throws SQLException {
        List<Object> values = new ArrayList<>();
        StringBuilder text = new StringBuilder();

        // One pass over the parameters in the order they stand, arrays after IN expanded.
        Matcher in = IN_ARRAY.matcher(sql);
        Matcher parameter = PARAMETER.matcher(sql);
        int at = 0;
        while (at < sql.length()) {
            boolean inFound = in.find(at);
            boolean parameterFound = parameter.find(at);
            if (!parameterFound) {
                break;
            }
            String name = argumentName(args, parameter.group(1));
            if (name == null) {
                // Not an argument (a variable the reference declares): left as it is.
                text.append(sql, at, parameter.end());
                at = parameter.end();
                continue;
            }
            Object value = Values.natural(args.get(name));
            if (value instanceof List<?> list) {
                if (!inFound || in.start(2) - 1 != parameter.start() || !in.group(2).equalsIgnoreCase(name)) {
                    throw new IllegalArgumentException("the argument " + name + " is an array and the reference uses @" + parameter.group(1) + " other than after IN");
                }
                text.append(sql, at, in.start());
                if (list.isEmpty()) {
                    text.append("IN (SELECT NULL WHERE 1 = 0");
                } else {
                    text.append("IN (");
                    for (int i = 0; i < list.size(); i++) {
                        text.append(i == 0 ? "?" : ", ?");
                        values.add(list.get(i));
                    }
                }
                text.append(')');
                boolean opened = in.group(1) != null;
                boolean closed = in.group(3) != null;
                if (opened && !closed) {
                    throw new IllegalArgumentException("unbalanced parentheses around @" + name);
                }
                at = in.end();
                if (!opened && closed) {
                    // "IN @ids)" - the parenthesis belongs to the text around.
                    text.append(')');
                }
                continue;
            }
            text.append(sql, at, parameter.start()).append('?');
            values.add(value);
            at = parameter.end();
        }
        text.append(sql.substring(Math.min(at, sql.length())));

        try (Connection connection = connect();
             PreparedStatement statement = connection.prepareStatement(text.toString())) {
            statement.setQueryTimeout(timeoutSeconds);
            for (int i = 0; i < values.size(); i++) {
                bind(statement, i + 1, values.get(i));
            }
            boolean result = statement.execute();
            while (!result) {
                if (statement.getUpdateCount() == -1) {
                    throw new IllegalStateException("the reference returns no result set");
                }
                result = statement.getMoreResults();
            }
            try (ResultSet rows = statement.getResultSet()) {
                ResultSetMetaData meta = rows.getMetaData();
                int count = meta.getColumnCount();
                if (count != fields) {
                    throw new IllegalStateException("the reference returns " + count + " columns and the item states " + fields + " fields");
                }
                List<Object[]> list = new ArrayList<>();
                while (rows.next()) {
                    Object[] row = new Object[count];
                    for (int i = 0; i < count; i++) {
                        row[i] = value(rows, meta, i + 1);
                    }
                    list.add(row);
                }
                return list;
            }
        }
    }

    /**
     * One parameter of a reference, typed by the rules of the input format: a whole number is
     * int (bigint where it does not fit), another number decimal, a moment datetime2, a GUID
     * uniqueidentifier, a flag bit, any other string nvarchar, null NULL.
     */
    private static void bind(PreparedStatement statement, int index, Object value) throws SQLException {
        if (value == null) {
            statement.setNull(index, java.sql.Types.NVARCHAR);
        } else if (value instanceof UUID guid) {
            try {
                statement.setObject(index, guid.toString(), microsoft.sql.Types.GUID);
            } catch (SQLException e) {
                // A driver that refuses the type gets the text, which the server converts.
                statement.setString(index, guid.toString());
            }
        } else if (value instanceof Integer || value instanceof Long || value instanceof java.math.BigDecimal
                || value instanceof Boolean || value instanceof LocalDateTime) {
            statement.setObject(index, value);
        } else {
            statement.setNString(index, String.valueOf(value));
        }
    }

    private static String argumentName(Map<String, Object> args, String name) {
        if (args.containsKey(name)) {
            return name;
        }
        for (String key : args.keySet()) {
            if (key.equalsIgnoreCase(name)) {
                return key;
            }
        }
        return null;
    }

    /** A column read typed: the SQL Server types the driver hands back loosely get the Java type of their meaning. */
    static Object value(ResultSet rows, ResultSetMetaData meta, int index) throws SQLException {
        String type = meta.getColumnTypeName(index).toLowerCase(Locale.ROOT);
        Object value = switch (type) {
            case "uniqueidentifier" -> {
                String text = rows.getString(index);
                yield text == null ? null : UUID.fromString(text);
            }
            case "datetimeoffset" -> rows.getObject(index, OffsetDateTime.class);
            case "time" -> rows.getObject(index, LocalTime.class);
            case "datetime2", "datetime", "smalldatetime" -> rows.getObject(index, LocalDateTime.class);
            case "date" -> rows.getObject(index, LocalDate.class);
            default -> rows.getObject(index);
        };
        return rows.wasNull() ? null : value;
    }
}

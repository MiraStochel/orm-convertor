using System.Diagnostics.CodeAnalysis;
using TransactSql;

namespace JakartaPersistence;

/// <summary>
/// How the name of a table or a column stands in the annotations, so that the SQL an
/// implementation generates over it reads as a name. Neither Hibernate 7.4.5 nor EclipseLink
/// 5.0.0 quotes a keyword by itself: a table or a column spelled like a reserved word of T-SQL
/// - <c>User</c>, <c>Rule</c>, <c>Key</c>, <c>Order</c> - reaches the SQL bare and the server
/// refuses the statement. Such a name is written as the delimited identifier of Jakarta
/// Persistence 3.2 §2.13, the name in double quotes inside the string; Hibernate writes it in
/// the brackets of its dialect, EclipseLink in double quotes, in every statement. Hibernate's
/// backticks would not do: EclipseLink takes them for characters of the name. Measured on the
/// pinned releases (JavaTests <c>hibernate/ReservedSqlNameClaimsTest</c>,
/// <c>eclipselink/ReservedSqlNameClaimsTest</c>). A name that is no regular identifier
/// (<c>Unit Price</c>) EclipseLink leaves bare as well, where the server reads another column;
/// Hibernate brackets it by itself. It is delimited in the same way for both, and both read the
/// delimited name as the column; the test is the one the SQL targets and the NHibernate mapping delimit by
/// (<see cref="SqlNames.NeedsDelimiter"/>), and every other name stays as the source spelled
/// it. The reading strips either delimiter, so an artifact the tool wrote is one it reads.
/// </summary>
internal static class JpaDatabaseNames
{
    /// <summary>The name as the string literal of an annotation spells it, the escaped quotes included.</summary>
    public static string Written(string name)
        => SqlNames.NeedsDelimiter(name) ? $"\\\"{name}\\\"" : name;

    /// <summary>
    /// A table name as <see cref="Written"/> spells it, except that a name with a dot may be the
    /// schema-qualified name a source wrote and stays as it is.
    /// </summary>
    public static string WrittenTable(string name)
        => name.Contains('.') ? name : Written(name);

    /// <summary>A name the source delimited - in the specification's double quotes or in Hibernate's backticks - without the delimiters.</summary>
    [return: NotNullIfNotNull(nameof(name))]
    public static string? Bare(string? name)
        => name is { Length: > 2 } && ((name[0] == '"' && name[^1] == '"') || (name[0] == '`' && name[^1] == '`'))
            ? name[1..^1]
            : name;
}

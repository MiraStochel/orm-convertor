using System.Text.RegularExpressions;

namespace Experiments.Drivers.Shared;

/// <summary>
/// A query of the corpus: one or more texts (its parts) and the tokens left out of all of them. The
/// tool <c>search_documentation</c> asks with one part and leaves nothing out. The variant <c>docs</c>
/// asks with one part per source file of the input and leaves out the names of the input's tables and
/// columns (<see cref="SchemaNames"/>): they name the domain of the application, and a domain word
/// such as <c>order</c> or <c>customer</c> matches the examples of a documentation, not a construct.
/// </summary>
internal sealed partial record CorpusQuery(IReadOnlyList<string> Parts, IReadOnlySet<string> LeaveOut)
{
    public static CorpusQuery Text(string text) => new([text], new HashSet<string>(StringComparer.Ordinal));

    /// <summary>
    /// The reserved keywords of Transact-SQL, as tokens. A token of a name of the schema that is one of
    /// them stays in the query: <c>OrderId</c> must not take <c>order</c> of <c>ORDER BY</c> with it.
    /// </summary>
    public static readonly IReadOnlySet<string> SqlKeywords = new HashSet<string>(CorpusTokenizer.Tokens(
        "ADD ALL ALTER AND ANY AS ASC AUTHORIZATION BACKUP BEGIN BETWEEN BREAK BROWSE BULK BY CASCADE CASE CHECK CHECKPOINT CLOSE " +
        "CLUSTERED COALESCE COLLATE COLUMN COMMIT COMPUTE CONSTRAINT CONTAINS CONTAINSTABLE CONTINUE CONVERT CREATE CROSS CURRENT " +
        "CURRENT_DATE CURRENT_TIME CURRENT_TIMESTAMP CURRENT_USER CURSOR DATABASE DBCC DEALLOCATE DECLARE DEFAULT DELETE DENY DESC " +
        "DISK DISTINCT DISTRIBUTED DOUBLE DROP DUMP ELSE END ERRLVL ESCAPE EXCEPT EXEC EXECUTE EXISTS EXIT EXTERNAL FETCH FILE " +
        "FILLFACTOR FOR FOREIGN FREETEXT FREETEXTTABLE FROM FULL FUNCTION GOTO GRANT GROUP HAVING HOLDLOCK IDENTITY IDENTITY_INSERT " +
        "IDENTITYCOL IF IN INDEX INNER INSERT INTERSECT INTO IS JOIN KEY KILL LEFT LIKE LINENO LOAD MERGE NATIONAL NOCHECK " +
        "NONCLUSTERED NOT NULL NULLIF OF OFF OFFSETS ON OPEN OPENDATASOURCE OPENQUERY OPENROWSET OPENXML OPTION OR ORDER OUTER OVER " +
        "PERCENT PIVOT PLAN PRECISION PRIMARY PRINT PROC PROCEDURE PUBLIC RAISERROR READ READTEXT RECONFIGURE REFERENCES REPLICATION " +
        "RESTORE RESTRICT RETURN REVERT REVOKE RIGHT ROLLBACK ROWCOUNT ROWGUIDCOL RULE SAVE SCHEMA SECURITYAUDIT SELECT " +
        "SEMANTICKEYPHRASETABLE SEMANTICSIMILARITYDETAILSTABLE SEMANTICSIMILARITYTABLE SESSION_USER SET SETUSER SHUTDOWN SOME " +
        "STATISTICS SYSTEM_USER TABLE TABLESAMPLE TEXTSIZE THEN TO TOP TRAN TRANSACTION TRIGGER TRUNCATE TRY_CONVERT TSEQUAL UNION " +
        "UNIQUE UNPIVOT UPDATE UPDATETEXT USE USER VALUES VARYING VIEW WAITFOR WHEN WHERE WHILE WITH WITHIN WRITETEXT"), StringComparer.Ordinal);

    /// <summary>
    /// The tokens of the names a DDL script declares: the name of every table of a <c>CREATE TABLE</c>
    /// (the last part of a qualified name) and the name of every column it defines (the first word of
    /// a definition in its parentheses that does not begin with <c>CONSTRAINT</c>, <c>PRIMARY</c>,
    /// <c>FOREIGN</c>, <c>UNIQUE</c>, <c>CHECK</c>, <c>INDEX</c> or <c>PERIOD</c>), without the tokens of
    /// <see cref="SqlKeywords"/>. Comments are dropped first.
    /// </summary>
    public static HashSet<string> SchemaNames(string ddl)
    {
        var tokens = new HashSet<string>(StringComparer.Ordinal);
        var text = BlockComment().Replace(LineComment().Replace(ddl, string.Empty), " ");
        foreach (Match table in CreateTable().Matches(text))
        {
            Add(table.Groups[1].Value.Split('.')[^1]);

            // The definitions: the text inside the parentheses that open after the name, split by the commas at depth one.
            var depth = 0;
            var start = table.Index + table.Length;
            for (var i = start; i < text.Length; i++)
            {
                var character = text[i];
                if (character == '(')
                {
                    depth++;
                }
                else if (character == ')')
                {
                    depth--;
                    if (depth == 0)
                    {
                        First(text[start..i]);
                        break;
                    }
                }
                else if (character == ',' && depth == 1)
                {
                    First(text[start..i]);
                    start = i + 1;
                }
            }
        }

        tokens.ExceptWith(SqlKeywords);
        return tokens;

        void First(string definition)
        {
            var word = FirstWord().Match(definition.TrimStart('(', ' ', '\t', '\n'));
            if (word.Success && !Keywords.Contains(word.Groups[1].Value.Trim('[', ']', '"', '`').ToUpperInvariant()))
            {
                Add(word.Groups[1].Value);
            }
        }

        void Add(string name) => tokens.UnionWith(CorpusTokenizer.Tokens(name.Trim('[', ']', '"', '`')));
    }

    private static readonly HashSet<string> Keywords = new(StringComparer.Ordinal) { "CONSTRAINT", "PRIMARY", "FOREIGN", "UNIQUE", "CHECK", "INDEX", "PERIOD" };

    [GeneratedRegex(@"--[^\n]*")]
    private static partial Regex LineComment();

    [GeneratedRegex(@"/\*.*?\*/", RegexOptions.Singleline)]
    private static partial Regex BlockComment();

    [GeneratedRegex(@"CREATE\s+TABLE\s+((?:(?:\[[^\]]+\]|""[^""]+""|[\w{}]+)\s*\.\s*)*(?:\[[^\]]+\]|""[^""]+""|\w+))\s*", RegexOptions.IgnoreCase)]
    private static partial Regex CreateTable();

    [GeneratedRegex(@"^\s*(\[[^\]]+\]|""[^""]+""|`[^`]+`|\w+)")]
    private static partial Regex FirstWord();
}

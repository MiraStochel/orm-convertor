namespace AbstractWrappers;

/// <summary>
/// A string constant is the text it spells (decision 239). SQL Server reads a literal
/// <c>'…'</c> as varchar in the code page of the database's collation, which may lack a
/// character outside ASCII and then puts another in its place; <c>N'…'</c> keeps every
/// character, against an nvarchar column and a varchar one alike. Text in ASCII is the same
/// in every code page the server knows, so the line is drawn there and a literal below it
/// stays as it was.
/// </summary>
public static class NationalText
{
    /// <summary>Whether the text holds a character outside ASCII, which a literal without N may lose.</summary>
    public static bool Holds(string text) => text.Any(c => c > '\u007F');

    /// <summary>The text as a T-SQL literal: national where it leaves ASCII, as before otherwise.</summary>
    public static string SqlLiteral(string text) => $"{(Holds(text) ? "N" : string.Empty)}'{text.Replace("'", "''")}'";
}

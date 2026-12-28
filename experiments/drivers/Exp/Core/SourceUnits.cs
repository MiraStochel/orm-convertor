using System.Text.RegularExpressions;

namespace Experiments.Drivers;

/// <summary>
/// The mapped classes and the queries the source of an input holds, read from its source files by
/// rules that know no producer (METHODOLOGY 6.6). Keys, embedded and owned values, contexts,
/// configurations and repositories are no classes here, because a target may write them otherwise.
/// </summary>
internal sealed partial record SourceUnits(IReadOnlyList<string> Classes, IReadOnlyList<string> Queries)
{
    [GeneratedRegex("\"\"\"[\\s\\S]*?\"\"\"|\"(?:\\\\.|[^\"\\\\\\n])*\"|//[^\\n]*|/\\*[\\s\\S]*?\\*/")]
    private static partial Regex LiteralOrComment();

    /// <summary>A query in a file of its own: Name.sql, Name.hql, Name.jpql, Name.query.cs, Name.query.java.</summary>
    [GeneratedRegex(@"^(\w+)\.(sql|hql|jpql|query\.cs|query\.java)$")]
    private static partial Regex QueryFile();

    [GeneratedRegex(@"<select\b[^>]*?\bid=""(\w+)""")]
    private static partial Regex Select();

    [GeneratedRegex(@"@NamedQuery\(\s*name\s*=\s*""([\w.]+)""")]
    private static partial Regex NamedQuery();

    [GeneratedRegex(@"<(?:component|composite-id)\b[^>]*?\bclass=""(?:\w+\.)*(\w+)")]
    private static partial Regex XmlPart();

    [GeneratedRegex(@"@IdClass\(\s*(?:\w+\.)*(\w+)\.class|\[(?:Owned|ComplexType)\][^{;]*?\bclass\s+(\w+)|@Embeddable\b[^{]*?\bclass\s+(\w+)")]
    private static partial Regex CodePart();

    [GeneratedRegex(@"\b(?:class|record)\s+([A-Z]\w*)[^{;]*\{")]
    private static partial Regex Type();

    [GeneratedRegex(@":\s*DbContext\b|IEntityTypeConfiguration<")]
    private static partial Regex Configuration();

    [GeneratedRegex(@"(?:public|private|internal|protected)\s+[^=;(){}]*?\b(\w+)\s*\([^{};]*?\)\s*(\{|=>)")]
    private static partial Regex Method();

    /// <summary>A call on the context, the connection, the session or the entity manager.</summary>
    [GeneratedRegex(@"\b_(?:db)?[cC]ontext\s*\.|\b(?:cn|connection|Connection)\s*\.\s*(?:Query|Execute|Get)|\bsession\s*\.|\b(?:em|entityManager)\s*\.\s*create|\bcontext\s*\.")]
    private static partial Regex ReadsTheDatabase();

    [GeneratedRegex(@"(?:Repository|Handler|Queries)\b")]
    private static partial Regex HolderOfQueries();

    /// <summary>The units of the input in this folder, or null where it has no source files to read.</summary>
    public static SourceUnits? Of(string inputFolder)
    {
        var folder = Path.Combine(inputFolder, "files");
        if (!Directory.Exists(folder))
        {
            return null;
        }

        var files = Directory.GetFiles(folder).Order(StringComparer.Ordinal).ToList();
        // Methods of several repositories or handlers share names, so they are named with their class.
        var qualified = files.Count(file => file.EndsWith("Repository.cs", StringComparison.Ordinal) || file.EndsWith("Handler.cs", StringComparison.Ordinal)) > 3;
        var (classes, queries, parts) = (new List<string>(), new List<string>(), new HashSet<string>(StringComparer.Ordinal));
        foreach (var file in files)
        {
            var name = Path.GetFileName(file);
            if (QueryFile().Match(name) is { Success: true } own)
            {
                // The XML of a mapper interface holds its queries.
                if (!own.Groups[1].Value.EndsWith("Mapper", StringComparison.Ordinal))
                {
                    queries.Add(own.Groups[1].Value);
                }

                continue;
            }

            var code = Text.Normalize(File.ReadAllText(file));
            if (Path.GetExtension(file) == ".xml")
            {
                queries.AddRange(Select().Matches(code).Select(match => match.Groups[1].Value));
                parts.UnionWith(XmlPart().Matches(code).Select(match => match.Groups[1].Value));
                continue;
            }

            if (Path.GetExtension(file) is ".cs" or ".java")
            {
                code = LiteralOrComment().Replace(code, match => match.Value[0] == '/' ? " " : match.Value);
            }

            queries.AddRange(NamedQuery().Matches(code).Select(match => match.Groups[1].Value));
            parts.UnionWith(CodePart().Matches(code).Select(match => match.Groups[1].Value + match.Groups[2].Value + match.Groups[3].Value));
            for (var type = Type().Match(code); type.Success;)
            {
                var end = End(code, type.Index + type.Length - 1);
                Take(type.Groups[1].Value, type.Value, code[(type.Index + type.Length - 1)..(end + 1)], name);
                type = Type().Match(code, end + 1);   // a nested type is a part of its class
            }
        }

        return new([.. classes.Distinct(StringComparer.Ordinal).Where(name => !parts.Contains(name))], queries);

        void Take(string type, string head, string body, string file)
        {
            if (Configuration().IsMatch(head))
            {
                return;
            }

            // A class of methods that read the database: every such method is a query.
            var methods = Method().Matches(body)
                .Where(method => method.Groups[1].Value != type && method.Groups[1].Value != "Dispose" && ReadsTheDatabase().IsMatch(BodyOf(method)))
                .Select(method => method.Groups[1].Value).ToList();
            if (methods.Count > 0)
            {
                queries.AddRange(methods.Select(method => qualified ? $"{type}.{method}" : method));
            }
            else if (!HolderOfQueries().IsMatch(head + file))
            {
                classes.Add(type);
            }

            string BodyOf(Match method)
            {
                var start = method.Groups[2].Index;
                var stop = method.Groups[2].Value == "{" ? End(body, start) : body.IndexOf(';', start);
                return body[start..(stop < 0 ? body.Length : stop + 1)];
            }
        }
    }

    /// <summary>The index of the brace that closes the one at <paramref name="open"/>. Braces inside string literals are not counted.</summary>
    private static int End(string code, int open)
    {
        var depth = 0;
        for (var i = open; i < code.Length; i++)
        {
            if (code[i] == '"')
            {
                i += LiteralOrComment().Match(code, i) is { Success: true } literal && literal.Index == i ? literal.Length - 1 : 0;
            }
            else if (code[i] == '{')
            {
                depth++;
            }
            else if (code[i] == '}' && --depth == 0)
            {
                return i;
            }
        }

        return code.Length - 1;
    }
}

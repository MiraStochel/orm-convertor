// The classes and the queries the source of an input holds, for every input a reported run used (findings.md beside this file).
// Run from experiments/:  dotnet run analyses/2026-12-28-delivered/Expected.cs [<folder of inputs>] > analyses/2026-12-28-delivered/expected.tsv
// Reads the source files of the inputs and nothing a producer wrote. Prints: input, kind (class or query), name.
using System.Text;
using System.Text.RegularExpressions;

Console.OutputEncoding = new UTF8Encoding(false);
var inputs = args.Length > 0 ? args[0] : "inputs";
var used = Directory.GetDirectories("runs").Where(run => !run.Contains("rehearsal") && File.Exists(Path.Combine(run, "cells.tsv")))
    .SelectMany(run => File.ReadLines(Path.Combine(run, "cells.tsv")).Skip(1).Where(line => line.Length > 0).Select(line => line.Split('\t')[1]))
    .Distinct().Where(input => Directory.Exists(Path.Combine(inputs, input))).Order(StringComparer.Ordinal);

// The code without comments; a string literal that holds // or /* stays.
string Code(string file) => Regex.Replace(File.ReadAllText(file).Replace("\r", ""), "\"\"\"[\\s\\S]*?\"\"\"|\"(?:\\\\.|[^\"\\\\\\n])*\"|//[^\\n]*|/\\*[\\s\\S]*?\\*/", match => match.Value[0] == '/' ? " " : match.Value);

// The text from an opening brace to its closing one; braces inside string literals are not counted.
int End(string code, int open)
{
    var depth = 0;
    for (var i = open; i < code.Length; i++)
    {
        if (code[i] == '"')
        {
            var triple = string.CompareOrdinal(code, i, "\"\"\"", 0, 3) == 0;
            var close = code.IndexOf(triple ? "\"\"\"" : "\"", i + (triple ? 3 : 1), StringComparison.Ordinal);
            while (!triple && close > 0 && code[close - 1] == '\\') close = code.IndexOf('"', close + 1);
            i = close + (triple ? 2 : 0);
        }
        else if (code[i] == '{') depth++;
        else if (code[i] == '}' && --depth == 0) return i;
    }
    return code.Length - 1;
}

Console.Write("input\tkind\tname\n");
foreach (var input in used)
{
    var files = Directory.GetFiles(Path.Combine(inputs, input, "files")).Order(StringComparer.Ordinal).ToList();
    var classes = new List<string>();
    var queries = new List<string>();
    var parts = new HashSet<string>();   // keys and values that are a part of an entity: a target may write them otherwise
    foreach (var file in files)
    {
        var name = Path.GetFileName(file);
        var code = Path.GetExtension(file) is ".cs" or ".java" ? Code(file) : File.ReadAllText(file);
        // A query in a file of its own: Name.sql, Name.hql, Name.jpql, Name.query.cs, Name.query.java.
        if (Regex.Match(name, @"^(\w+)\.(sql|hql|jpql|query\.cs|query\.java)$") is { Success: true } own)
        {
            if (!own.Groups[1].Value.EndsWith("Mapper")) queries.Add(own.Groups[1].Value);   // the XML of a mapper interface holds its queries
            continue;
        }
        if (name.EndsWith(".xml"))
        {
            queries.AddRange(Regex.Matches(code, @"<select\b[^>]*?\bid=""(\w+)""").Select(match => match.Groups[1].Value));
            parts.UnionWith(Regex.Matches(code, @"<(?:component|composite-id)\b[^>]*?\bclass=""([\w.]+)").Select(match => match.Groups[1].Value.Split('.')[^1]));
            continue;
        }
        queries.AddRange(Regex.Matches(code, @"@NamedQuery\(\s*name\s*=\s*""([\w.]+)""").Select(match => match.Groups[1].Value));
        parts.UnionWith(Regex.Matches(code, @"@IdClass\(\s*(?:\w+\.)*(\w+)\.class").Select(match => match.Groups[1].Value));
        parts.UnionWith(Regex.Matches(code, @"\[(?:Owned|ComplexType)\][^{;]*?\bclass\s+(\w+)").Select(match => match.Groups[1].Value));
        parts.UnionWith(Regex.Matches(code, @"@Embeddable\b[^{]*?\bclass\s+(\w+)").Select(match => match.Groups[1].Value));

        for (var at = 0; Regex.Match(code[at..], @"\b(?:class|record)\s+([A-Z]\w*)[^{;]*\{") is { Success: true } type;)
        {
            var open = at + type.Index + type.Length - 1;
            var end = End(code, open);
            at = end + 1;   // nested types are parts: they are skipped with their class
            var (body, head, typeName) = (code[open..(end + 1)], type.Value, type.Groups[1].Value);
            if (Regex.IsMatch(head, @":\s*DbContext\b|IEntityTypeConfiguration<")) continue;
            // A class of methods that read the database: every such method is a query.
            var methods = Regex.Matches(body, @"(?:public|private|internal|protected)\s+[^=;(){}]*?\b(\w+)\s*\([^{};]*?\)\s*(\{|=>)").Select(method =>
            {
                var start = method.Groups[2].Index;
                var stop = method.Groups[2].Value == "{" ? End(body, start) : body.IndexOf(';', start);
                return (Name: method.Groups[1].Value, Signature: method.Value, Text: body[start..(stop + 1)]);
            }).Where(method => method.Name != typeName && method.Name != "Dispose"
                && Regex.IsMatch(method.Text, @"\b_(?:db)?[cC]ontext\s*\.|\b(?:cn|connection|Connection)\s*\.\s*(?:Query|Execute|Get)|\bsession\s*\.|\b(?:em|entityManager)\s*\.\s*create|\bcontext\s*\."))
                .Select(method => method.Name).ToList();
            if (methods.Count > 0)
            {
                queries.AddRange(methods.Select(method => files.Count(other => other.EndsWith("Repository.cs") || other.EndsWith("Handler.cs")) > 3 ? $"{typeName}.{method}" : method));
                continue;
            }
            if (!Regex.IsMatch(head + name, @"(?:Repository|Handler|Queries)\b")) classes.Add(typeName);
        }
    }
    foreach (var name in classes.Distinct().Where(name => !parts.Contains(name))) Console.Write($"{input}\tclass\t{name}\n");
    foreach (var name in queries) Console.Write($"{input}\tquery\t{name}\n");
}

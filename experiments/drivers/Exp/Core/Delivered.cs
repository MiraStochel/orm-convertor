using System.Text.RegularExpressions;

namespace Experiments.Drivers;

/// <summary>
/// How many of the classes and queries of the source a reply delivers (METHODOLOGY 6.6). It reads
/// names and files and says nothing of what is right.
/// </summary>
internal sealed partial record Delivered(int Classes, int ClassesOf, int Queries, int QueriesOf)
{
    public bool Complete => Classes == ClassesOf && Queries == QueriesOf;

    [GeneratedRegex(@"\b(?:class|record)\s+(\w+)")]
    private static partial Regex Declaration();

    [GeneratedRegex(@"\b(\w+?)(?:Async)?\s*\(")]
    private static partial Regex Call();

    /// <summary>What a file name says beside the name of its query: the extension, `Query` or `Mapper`, a number.</summary>
    [GeneratedRegex(@"(?:(?:Linq)?(?:Query|Mapper)?\d*)?(?:\.\w+)?$")]
    private static partial Regex Suffix();

    /// <param name="items">The items of the attempt with their status under the verdict that is read.</param>
    public static Delivered Of(SourceUnits source, Reply reply, IReadOnlyList<(string Item, string Status)> items)
    {
        var declared = reply.Files.Zip(reply.Contents).Where(file => file.First.Role.EndsWith("Entity", StringComparison.Ordinal))
            .SelectMany(file => Declaration().Matches(file.Second).Select(match => match.Groups[1].Value)).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var code = reply.Files.Zip(reply.Contents).Where(file => file.First.Role is "CSharpQuery" or "CSharpLinqQuery" or "JavaQuery").ToList();
        return new(source.Classes.Count(declared.Contains), source.Classes.Count, Queries(), source.Queries.Count);

        int Queries()
        {
            // The judge has looked for every query an item calls; the others are found by their name.
            var stems = code.Select(file => Stem(file.First.Name)).ToHashSet(StringComparer.Ordinal);
            var names = code.SelectMany(file => Call().Matches(file.Second).Select(match => match.Groups[1].Value)).ToHashSet(StringComparer.OrdinalIgnoreCase);
            bool Found(string query) => names.Contains(query) || stems.Contains(Plain(query));
            if (items.Count == 0)
            {
                // Producers name the queries each in their own way, so the files are counted too, and the larger number stands: one
                // file may hold several queries. A query given as HQL and as LINQ counts once.
                var hql = code.Where(file => file.First.Role == "CSharpQuery").Select(file => Stem(file.First.Name)).ToHashSet(StringComparer.Ordinal);
                var twice = code.Count(file => file.First.Role == "CSharpLinqQuery" && hql.Contains(Stem(file.First.Name)));
                return Math.Max(source.Queries.Count(Found), Math.Min(source.Queries.Count, code.Count - twice));
            }

            return source.Queries.Count(query =>
            {
                // An item is named after its query, with a suffix where several items call one. The one query of an input is every item's.
                var own = items.Where(item => source.Queries.Count == 1 || item.Item.Equals(query, StringComparison.OrdinalIgnoreCase)
                    || item.Item.StartsWith(query + "_", StringComparison.OrdinalIgnoreCase)).ToList();
                return own.Count > 0
                    ? own.Any(item => item.Status != Items.Missing && !(item.Status == Items.Failed && reply.Files.Count == 0))
                    : Found(query);
            });
        }
    }

    private static string Plain(string name) => string.Concat(name.Where(char.IsAsciiLetterOrDigit)).ToLowerInvariant();

    private static string Stem(string file) => Plain(Suffix().Replace(file, string.Empty, 1));
}

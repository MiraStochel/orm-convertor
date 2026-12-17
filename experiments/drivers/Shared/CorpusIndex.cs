using System.Text;

namespace Experiments.Drivers.Shared;

/// <summary>
/// The tokenizer of the corpus and of a query. A token is a maximal run of letters and digits: every
/// other character separates, so <c>@OneToMany</c> gives <c>onetomany</c>, <c>jakarta.persistence.Id</c>
/// gives <c>jakarta</c>, <c>persistence</c> and <c>id</c>, and <c>snake_case</c> gives <c>snake</c> and
/// <c>case</c>. A run is taken in lower case, and where it has more than one part it also gives its
/// parts: a part ends before an upper-case letter that follows a lower-case letter or a digit, before
/// the last upper-case letter of a run of them that a lower-case letter follows, and between a letter
/// and a digit (<c>HasForeignKey</c>: <c>hasforeignkey</c>, <c>has</c>, <c>foreign</c>, <c>key</c>;
/// <c>HTMLParser2</c>: <c>htmlparser2</c>, <c>html</c>, <c>parser</c>). A token of one character, a
/// token of digits only and a word of <see cref="StopWords"/> are left out: common English words, and
/// the words of C# and Java that every source file holds and that name no construct of a mapping or
/// a query.
/// </summary>
internal static class CorpusTokenizer
{
    public static readonly IReadOnlySet<string> StopWords = new HashSet<string>(StringComparer.Ordinal)
    {
        "a", "an", "and", "are", "as", "at", "be", "but", "by", "can", "do", "does", "for", "from", "has", "have", "if", "in", "into",
        "is", "it", "its", "not", "of", "on", "or", "so", "such", "than", "that", "the", "their", "then", "there", "these", "this",
        "those", "to", "was", "we", "were", "what", "when", "which", "will", "with", "you", "your",
        "class", "false", "final", "get", "import", "namespace", "new", "override", "package", "private", "protected", "public",
        "return", "set", "static", "true", "using", "var", "void",
    };

    public static List<string> Tokens(string text)
    {
        var tokens = new List<string>();
        var start = -1;
        for (var i = 0; i <= text.Length; i++)
        {
            var inside = i < text.Length && char.IsLetterOrDigit(text[i]);
            if (inside && start < 0)
            {
                start = i;
            }
            else if (!inside && start >= 0)
            {
                Add(tokens, text[start..i]);
                start = -1;
            }
        }

        return tokens;
    }

    private static void Add(List<string> tokens, string run)
    {
        Keep(tokens, run.ToLowerInvariant());
        var parts = Parts(run);
        if (parts.Count > 1)
        {
            foreach (var part in parts)
            {
                Keep(tokens, part.ToLowerInvariant());
            }
        }
    }

    private static void Keep(List<string> tokens, string token)
    {
        if (token.Length > 1 && !token.All(char.IsDigit) && !StopWords.Contains(token))
        {
            tokens.Add(token);
        }
    }

    /// <summary>The parts of a run by its case and its digits.</summary>
    internal static List<string> Parts(string run)
    {
        var parts = new List<string>();
        var start = 0;
        for (var i = 1; i < run.Length; i++)
        {
            var (previous, current) = (run[i - 1], run[i]);
            var boundary =
                (char.IsUpper(current) && (char.IsLower(previous) || char.IsDigit(previous)))
                || (char.IsUpper(previous) && char.IsUpper(current) && i + 1 < run.Length && char.IsLower(run[i + 1]))
                || (char.IsDigit(previous) != char.IsDigit(current) && !(char.IsDigit(previous) && char.IsUpper(current)));
            if (boundary)
            {
                parts.Add(run[start..i]);
                start = i;
            }
        }

        parts.Add(run[start..]);
        return parts;
    }
}

/// <summary>One passage of a ranking with its score.</summary>
internal sealed record RankedPassage(Passage Passage, double Score);

/// <summary>What a retrieval took: the passages within the budget, the passages skipped for a forbidden name, and the text of the excerpts.</summary>
internal sealed record Retrieval(IReadOnlyList<RankedPassage> Taken, int Skipped, string Text);

/// <summary>
/// The passages of one framework under BM25 (Robertson and Spärck Jones, with the IDF of Lucene). For
/// a passage d and the distinct tokens t of a query text that occur in the corpus,
/// score(d) = Σ idf(t) · tf(t,d) · (k1 + 1) / (tf(t,d) + k1 · (1 − b + b · |d| / avgdl)),
/// idf(t) = ln(1 + (N − df(t) + 0.5) / (df(t) + 0.5)), with <see cref="K1"/> and <see cref="B"/>.
/// tf counts the tokens of the passage's headings and text, |d| is their number, N the passages of the
/// framework, df(t) the passages that hold t. A query of several parts is fused (<see cref="Rank"/>).
/// Scores are rounded to six decimals, and passages of equal score stand in the order of the corpus. A
/// passage without a token of the query is not ranked.
/// </summary>
internal sealed class CorpusIndex
{
    public const double K1 = 1.2;
    public const double B = 0.75;

    /// <summary>The most characters of the excerpts of a prompt of the variant <c>docs</c>.</summary>
    public const int PromptBudget = 20000;

    /// <summary>The most characters of the excerpts a call of the tool <c>search_documentation</c> returns.</summary>
    public const int ToolBudget = 6000;

    private readonly Dictionary<string, List<(int Passage, int Count)>> postings = new(StringComparer.Ordinal);
    private readonly int[] lengths;
    private readonly double averageLength;

    public CorpusFramework Framework { get; }

    public IReadOnlyList<Passage> Passages { get; }

    public CorpusIndex(CorpusFramework framework, IReadOnlyList<Passage> passages)
    {
        Framework = framework;
        Passages = passages;
        lengths = new int[passages.Count];
        for (var i = 0; i < passages.Count; i++)
        {
            var tokens = CorpusTokenizer.Tokens(passages[i].Heading + "\n" + passages[i].Text);
            lengths[i] = tokens.Count;
            foreach (var group in tokens.GroupBy(token => token, StringComparer.Ordinal))
            {
                if (!postings.TryGetValue(group.Key, out var list))
                {
                    postings[group.Key] = list = [];
                }

                list.Add((i, group.Count()));
            }
        }

        averageLength = passages.Count == 0 ? 1 : Math.Max(1, lengths.Average());
    }

    /// <summary>
    /// The passages that share a token with the query, best first. A query of one part is ranked by
    /// its BM25 score. A query of several parts is ranked by fusion: every part ranks the passages on
    /// its own, a passage's score under a part is divided by the best score under that part, and its
    /// score is the highest of these over the parts (so the best passages of every part stand at the
    /// head, one part per source file of an input); passages of equal score are ordered by the sum of
    /// the divided scores over the parts, then by the order of the corpus.
    /// </summary>
    public List<RankedPassage> Rank(CorpusQuery query)
    {
        if (query.Parts.Count == 1)
        {
            var scores = Bm25(query.Parts[0], query.LeaveOut);
            return [.. Passages
                .Select((passage, index) => (Ranked: new RankedPassage(passage, Math.Round(scores[index], 6)), Sum: 0.0))
                .Where(entry => entry.Ranked.Score > 0)
                .OrderByDescending(entry => entry.Ranked.Score)
                .ThenBy(entry => entry.Ranked.Passage.Order)
                .Select(entry => entry.Ranked)];
        }

        var best = new double[Passages.Count];
        var sum = new double[Passages.Count];
        foreach (var part in query.Parts)
        {
            var scores = Bm25(part, query.LeaveOut);
            var top = scores.DefaultIfEmpty(0).Max();
            if (top <= 0)
            {
                continue;
            }

            for (var i = 0; i < scores.Length; i++)
            {
                var divided = Math.Round(scores[i] / top, 6);
                best[i] = Math.Max(best[i], divided);
                sum[i] += divided;
            }
        }

        return [.. Passages
            .Select((passage, index) => (Ranked: new RankedPassage(passage, best[index]), Sum: Math.Round(sum[index], 6)))
            .Where(entry => entry.Ranked.Score > 0)
            .OrderByDescending(entry => entry.Ranked.Score)
            .ThenByDescending(entry => entry.Sum)
            .ThenBy(entry => entry.Ranked.Passage.Order)
            .Select(entry => entry.Ranked)];
    }

    /// <summary>The BM25 score of every passage for the distinct tokens of one text, the tokens taken in ordinal order.</summary>
    private double[] Bm25(string text, IReadOnlySet<string> leaveOut)
    {
        var scores = new double[Passages.Count];
        var count = (double)Passages.Count;
        foreach (var term in CorpusTokenizer.Tokens(text).Where(token => !leaveOut.Contains(token)).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal))
        {
            if (!postings.TryGetValue(term, out var list))
            {
                continue;
            }

            var idf = Math.Log(1 + ((count - list.Count + 0.5) / (list.Count + 0.5)));
            foreach (var (passage, frequency) in list)
            {
                var norm = K1 * (1 - B + (B * lengths[passage] / averageLength));
                scores[passage] += idf * frequency * (K1 + 1) / (frequency + norm);
            }
        }

        return scores;
    }

    /// <summary>
    /// The best passages for a query within a budget of characters of the rendered excerpts. The
    /// passages are taken in the order of the ranking, at most one of a section (a source and a path
    /// of headings): a later passage of a section a passage was taken from is passed over. A passage
    /// that holds a forbidden name (in its source, heading or text, compared without regard to case)
    /// is skipped and counted. The first passage that does not fit into what is left of the budget
    /// ends the list.
    /// </summary>
    public Retrieval Retrieve(CorpusQuery query, int budget, IReadOnlyList<string> forbidden)
    {
        var taken = new List<RankedPassage>();
        var blocks = new List<string>();
        var sections = new HashSet<(string, string)>();
        var skipped = 0;
        var used = 0;
        foreach (var ranked in Rank(query))
        {
            var passage = ranked.Passage;
            if (sections.Contains((passage.Source, passage.Heading)))
            {
                continue;
            }

            if (forbidden.Any(name => passage.Text.Contains(name, StringComparison.OrdinalIgnoreCase)
                || passage.Heading.Contains(name, StringComparison.OrdinalIgnoreCase)
                || passage.Source.Contains(name, StringComparison.OrdinalIgnoreCase)))
            {
                skipped++;
                continue;
            }

            var block = Excerpt(taken.Count + 1, passage);
            var size = block.Length + (blocks.Count > 0 ? 2 : 0);
            if (used + size > budget)
            {
                break;
            }

            used += size;
            sections.Add((passage.Source, passage.Heading));
            taken.Add(ranked);
            blocks.Add(block);
        }

        return new Retrieval(taken, skipped, string.Join("\n\n", blocks));
    }

    /// <summary>One excerpt as a prompt or a tool result shows it: a line with its number, source and headings, then its text.</summary>
    public static string Excerpt(int number, Passage passage)
    {
        var head = new StringBuilder($"### Excerpt {number}: {passage.Source}");
        if (passage.Heading.Length > 0)
        {
            head.Append(" - ").Append(passage.Heading);
        }

        return head.Append("\n\n").Append(passage.Text).ToString();
    }
}

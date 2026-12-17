using System.Text;
using System.Text.RegularExpressions;

namespace Experiments.Drivers.Shared;

/// <summary>
/// One passage of the corpus: a part of one section of one source, with the path of its headings.
/// <see cref="Order"/> is its place in the corpus of its framework, the order of the sources in the
/// manifest and of the passages in a source, and breaks a tie of the ranking.
/// </summary>
internal sealed record Passage(int Order, string Source, string Heading, string Text);

/// <summary>
/// Cuts a source into passages. The markup is reduced to plain text and every code block is kept as a
/// fenced block. A passage is one section (the text under a heading down to the next heading of any
/// level); a section longer than <see cref="MaxCharacters"/> is cut between its blocks (paragraphs and
/// code blocks), and a block that alone is longer, between its lines.
/// </summary>
internal static partial class CorpusPassages
{
    public const string Markdown = "markdown";
    public const string AsciiDoc = "asciidoc";

    /// <summary>A file only included by a document: not cut into passages itself.</summary>
    public const string Code = "code";

    /// <summary>The most characters of the text of one passage, its heading not counted.</summary>
    public const int MaxCharacters = 1500;

    /// <summary>A section whose text is shorter is joined to the section that follows it in the same source.</summary>
    public const int MinCharacters = 200;

    private abstract record Line;

    private sealed record HeadingLine(int Level, string Title) : Line;

    private sealed record TextLine(string Text) : Line;

    private sealed record BlankLine : Line;

    private sealed record CodeBlock(string Language, IReadOnlyList<string> Lines) : Line;

    /// <summary>The passages of a source. <paramref name="include"/> gives the text of another file of the corpus by its path, or null.</summary>
    public static List<Passage> Cut(CorpusSource source, string text, Func<string, string?> include, int firstOrder = 0)
    {
        var lines = source.Format switch
        {
            Markdown => ReadMarkdown(source.Path, text, include),
            AsciiDoc => ReadAsciiDoc(text),
            _ => [],
        };
        return Build(source.Path, lines, firstOrder);
    }

    // ---- building passages from lines ----

    private static List<Passage> Build(string source, IReadOnlyList<Line> lines, int firstOrder)
    {
        var sections = new List<(string Heading, List<string> Blocks)>();
        var titles = new string?[7];
        var blocks = new List<string>();
        var paragraph = new List<string>();
        var heading = string.Empty;

        void EndParagraph()
        {
            if (paragraph.Count > 0)
            {
                var block = string.Join('\n', paragraph).Trim('\n');
                if (block.Trim().Length > 0)
                {
                    blocks.Add(block);
                }

                paragraph.Clear();
            }
        }

        void EndSection()
        {
            EndParagraph();
            if (blocks.Count > 0)
            {
                sections.Add((heading, [.. blocks]));
            }

            blocks.Clear();
        }

        foreach (var line in lines)
        {
            switch (line)
            {
                case HeadingLine head:
                    EndSection();
                    var level = Math.Clamp(head.Level, 1, 6);
                    titles[level] = head.Title;
                    for (var deeper = level + 1; deeper < titles.Length; deeper++)
                    {
                        titles[deeper] = null;
                    }

                    heading = string.Join(" > ", titles.Skip(1).Where(title => !string.IsNullOrWhiteSpace(title)));
                    break;
                case TextLine textLine:
                    paragraph.Add(textLine.Text.TrimEnd());
                    break;
                case BlankLine:
                    EndParagraph();
                    break;
                case CodeBlock code:
                    EndParagraph();
                    var body = Dedent(code.Lines);
                    if (body.Count > 0)
                    {
                        blocks.Add(Fence(code.Language, body));
                    }

                    break;
            }
        }

        EndSection();

        // A short section is joined to the one that follows it, under the heading the two share, so
        // that a heading with a sentence under it is no passage of its own.
        var joined = new List<(string Heading, List<string> Blocks)>();
        for (var i = 0; i < sections.Count; i++)
        {
            var (head, content) = sections[i];
            while (i + 1 < sections.Count && Length(content) < MinCharacters && Length(content) + Length(sections[i + 1].Blocks) <= MaxCharacters)
            {
                i++;
                content = [.. content, $"{Last(sections[i].Heading, head)}:", .. sections[i].Blocks];
                head = Common(head, sections[i].Heading);
            }

            joined.Add((head, content));
        }

        var passages = new List<Passage>();
        foreach (var (head, content) in joined)
        {
            foreach (var piece in Pieces(content))
            {
                passages.Add(new Passage(firstOrder + passages.Count, source, head, piece));
            }
        }

        return passages;

        static int Length(List<string> content) => content.Sum(block => block.Length + 2);
    }

    /// <summary>The blocks of a section in pieces of at most <see cref="MaxCharacters"/>, cut between blocks and, inside a longer block, between lines.</summary>
    private static List<string> Pieces(List<string> blocks)
    {
        var pieces = new List<string>();
        var current = new StringBuilder();
        foreach (var block in blocks.SelectMany(Split))
        {
            if (current.Length > 0 && current.Length + 2 + block.Length > MaxCharacters)
            {
                pieces.Add(current.ToString());
                current.Clear();
            }

            if (current.Length > 0)
            {
                current.Append("\n\n");
            }

            current.Append(block);
        }

        if (current.Length > 0)
        {
            pieces.Add(current.ToString());
        }

        return pieces;
    }

    /// <summary>A block longer than the most a passage holds, cut between its lines. A code block is fenced again in every part.</summary>
    private static IEnumerable<string> Split(string block)
    {
        if (block.Length <= MaxCharacters)
        {
            yield return block;
            yield break;
        }

        var lines = block.Split('\n').ToList();
        string? opening = null;
        string? closing = null;
        if (FenceLine().IsMatch(lines[0]) && lines.Count > 2 && FenceLine().IsMatch(lines[^1]))
        {
            (opening, closing) = (lines[0], lines[^1]);
            lines = lines[1..^1];
        }

        var reserve = opening is null ? 0 : opening.Length + closing!.Length + 2;
        var part = new List<string>();
        var size = 0;
        foreach (var raw in lines)
        {
            var line = raw.Length + reserve + 1 > MaxCharacters ? raw[..(MaxCharacters - reserve - 1)] : raw;
            if (part.Count > 0 && size + line.Length + 1 + reserve > MaxCharacters)
            {
                yield return Wrap(part);
                part.Clear();
                size = 0;
            }

            part.Add(line);
            size += line.Length + 1;
        }

        if (part.Count > 0)
        {
            yield return Wrap(part);
        }

        string Wrap(List<string> content) => opening is null ? string.Join('\n', content) : $"{opening}\n{string.Join('\n', content)}\n{closing}";
    }

    private static string Last(string heading, string fallback) =>
        heading.Length == 0 ? fallback : heading.Split(" > ")[^1];

    /// <summary>The headings two paths share, from the first.</summary>
    private static string Common(string first, string second)
    {
        var a = first.Split(" > ");
        var b = second.Split(" > ");
        var shared = a.Zip(b).TakeWhile(pair => pair.First == pair.Second).Select(pair => pair.First).ToList();
        return shared.Count > 0 ? string.Join(" > ", shared) : first;
    }

    private static List<string> Dedent(IReadOnlyList<string> lines)
    {
        var trimmed = lines.Select(line => line.TrimEnd()).ToList();
        while (trimmed.Count > 0 && trimmed[0].Length == 0)
        {
            trimmed.RemoveAt(0);
        }

        while (trimmed.Count > 0 && trimmed[^1].Length == 0)
        {
            trimmed.RemoveAt(trimmed.Count - 1);
        }

        var indent = trimmed.Where(line => line.Length > 0).Select(line => line.Length - line.TrimStart(' ', '\t').Length).DefaultIfEmpty(0).Min();
        return [.. trimmed.Select(line => line.Length >= indent ? line[indent..] : line)];
    }

    /// <summary>A fenced block whose fence is longer than the longest run of backticks inside.</summary>
    private static string Fence(string language, IReadOnlyList<string> lines)
    {
        var longest = lines.Select(line => BacktickRun().Matches(line).Select(match => match.Length).DefaultIfEmpty(0).Max()).DefaultIfEmpty(0).Max();
        var fence = new string('`', Math.Max(3, longest + 1));
        return $"{fence}{language}\n{string.Join('\n', lines)}\n{fence}";
    }

    [GeneratedRegex("`+")]
    private static partial Regex BacktickRun();

    [GeneratedRegex(@"^(`{3,}|~{3,})[\w+#.-]*$")]
    private static partial Regex FenceLine();

    // ---- Markdown ----

    [GeneratedRegex(@"^\s*(`{3,}|~{3,})\s*([\w+#.-]*)")]
    private static partial Regex MarkdownFence();

    [GeneratedRegex(@"^\s{0,3}(#{1,6})\s+(.*?)\s*#*\s*$")]
    private static partial Regex MarkdownHeading();

    [GeneratedRegex(@"^\s*\[!code-(\w+)\[[^\]]*\]\(([^)\s]+)\)\]\s*$")]
    private static partial Regex DocFxCode();

    [GeneratedRegex(@"^\s*\[!INCLUDE\s*\[", RegexOptions.IgnoreCase)]
    private static partial Regex DocFxInclude();

    [GeneratedRegex(@"^\s*>\s*\[!(NOTE|TIP|IMPORTANT|WARNING|CAUTION)\]\s*$", RegexOptions.IgnoreCase)]
    private static partial Regex DocFxAlert();

    [GeneratedRegex(@"^(?:=+|-{2,})$")]
    private static partial Regex SetextUnderline();

    [GeneratedRegex(@"^[A-Za-z][\w.-]*:\s")]
    private static partial Regex MetadataLine();

    [GeneratedRegex(@"^\s*<(\w+)[^>]*\bclass=""[^""]*\bd-none\b[^""]*""[^>]*>.*</\1>\s*$")]
    private static partial Regex HiddenElement();

    private static List<Line> ReadMarkdown(string path, string text, Func<string, string?> include)
    {
        var raw = text.Split('\n');
        var lines = new List<Line>();
        var i = 0;

        // Front matter between two lines of three dashes, or metadata lines before the first blank line.
        if (raw.Length > 0 && raw[0].Trim() == "---")
        {
            var end = Array.FindIndex(raw, 1, line => line.Trim() == "---");
            i = end > 0 ? end + 1 : 0;
        }
        else
        {
            while (i < raw.Length && MetadataLine().IsMatch(raw[i]))
            {
                i++;
            }
        }

        var comment = false;
        for (; i < raw.Length; i++)
        {
            var line = raw[i];
            if (comment)
            {
                var close = line.IndexOf("-->", StringComparison.Ordinal);
                if (close < 0)
                {
                    continue;
                }

                comment = false;
                line = line[(close + 3)..];
                if (line.Trim().Length == 0)
                {
                    continue;
                }
            }

            if (MarkdownFence().Match(line) is { Success: true } fence)
            {
                var marker = fence.Groups[1].Value;
                var body = new List<string>();
                for (i++; i < raw.Length; i++)
                {
                    var candidate = raw[i].TrimStart();
                    if (candidate.StartsWith(marker, StringComparison.Ordinal) && candidate.TrimEnd().Trim(marker[0]).Length == 0)
                    {
                        break;
                    }

                    body.Add(raw[i]);
                }

                lines.Add(new CodeBlock(Language(fence.Groups[2].Value), body));
                continue;
            }

            // HTML comments, possibly over several lines.
            var opening = line.IndexOf("<!--", StringComparison.Ordinal);
            if (opening >= 0)
            {
                var closing = line.IndexOf("-->", opening + 4, StringComparison.Ordinal);
                if (closing < 0)
                {
                    comment = true;
                    line = line[..opening];
                }
                else
                {
                    line = line[..opening] + line[(closing + 3)..];
                }

                if (line.Trim().Length == 0)
                {
                    continue;
                }
            }

            if (MarkdownHeading().Match(line) is { Success: true } heading)
            {
                lines.Add(new HeadingLine(heading.Groups[1].Length, MarkdownInline(heading.Groups[2].Value).Trim()));
                continue;
            }

            if (DocFxCode().Match(line) is { Success: true } code)
            {
                if (Included(path, code.Groups[2].Value, include) is { } included)
                {
                    lines.Add(new CodeBlock(Language(code.Groups[1].Value), included));
                }

                continue;
            }

            if (DocFxInclude().IsMatch(line) || HiddenElement().IsMatch(line) || line.TrimStart().StartsWith(":::", StringComparison.Ordinal))
            {
                continue;
            }

            if (DocFxAlert().Match(line) is { Success: true } alert)
            {
                lines.Add(new TextLine(char.ToUpperInvariant(alert.Groups[1].Value[0]) + alert.Groups[1].Value[1..].ToLowerInvariant() + ":"));
                continue;
            }

            var trimmed = line.Trim();

            // A setext heading: one line of text underlined with = (level 1) or - (level 2).
            if (SetextUnderline().IsMatch(trimmed) && lines.Count > 0 && lines[^1] is TextLine title
                && (lines.Count == 1 || lines[^2] is not TextLine))
            {
                lines[^1] = new HeadingLine(trimmed[0] == '=' ? 1 : 2, title.Text.Trim());
                continue;
            }

            if (trimmed.Length == 0 || trimmed is "***" or "---" or "___" or ">")
            {
                lines.Add(new BlankLine());
                continue;
            }

            if (trimmed.StartsWith('>'))
            {
                line = trimmed[1..].TrimStart();
            }

            lines.Add(new TextLine(MarkdownInline(line)));
        }

        return lines;
    }

    [GeneratedRegex(@"!\[[^\]]*\]\([^)]*\)")]
    private static partial Regex MarkdownImage();

    [GeneratedRegex(@"\[([^\]]+)\]\((?:[^()\s]|\([^)]*\))*(?:\s+""[^""]*"")?\)")]
    private static partial Regex MarkdownLink();

    [GeneratedRegex(@"\[([^\]]+)\]\[[^\]]*\]")]
    private static partial Regex MarkdownReference();

    [GeneratedRegex(@"<xref:([^>?]+)(?:\?[^>]*)?>")]
    private static partial Regex XrefTag();

    [GeneratedRegex(@"(?:%60|`)\d+")]
    private static partial Regex GenericArity();

    [GeneratedRegex(@"</?(?:br|sup|sub|b|i|em|strong|a|p|span|div|kbd|code|h[1-6])\b[^>]*>", RegexOptions.IgnoreCase)]
    private static partial Regex HtmlTag();

    [GeneratedRegex(@"(\*\*|__)(\S(?:.*?\S)?)\1")]
    private static partial Regex Strong();

    private static string MarkdownInline(string text)
    {
        text = MarkdownImage().Replace(text, string.Empty);
        text = MarkdownLink().Replace(text, "$1");
        text = MarkdownReference().Replace(text, "$1");
        text = XrefTag().Replace(text, match => "`" + GenericArity().Replace(match.Groups[1].Value.TrimEnd('*'), string.Empty) + "`");
        return OutsideCode(text, segment => Strong().Replace(HtmlTag().Replace(segment, string.Empty), "$2"));
    }

    /// <summary>
    /// The text of a DocFX code include: a file of the corpus by its path relative to the document, the
    /// region <c>name</c> where the reference names one (C# <c>#region</c>, or a comment
    /// <c>&lt;name&gt;</c> … <c>&lt;/name&gt;</c>), the whole file otherwise. Null where the file is not in the corpus or has no such region.
    /// </summary>
    private static List<string>? Included(string documentPath, string reference, Func<string, string?> include)
    {
        var question = reference.IndexOf('?');
        var relative = question < 0 ? reference : reference[..question];
        var query = question < 0 ? string.Empty : reference[(question + 1)..];
        var target = Resolve(documentPath, relative);
        if (target is null || include(target) is not { } content)
        {
            return null;
        }

        var name = query.Split('&').Select(pair => pair.Split('=', 2)).FirstOrDefault(pair => pair.Length == 2 && pair[0].Equals("name", StringComparison.OrdinalIgnoreCase))?[1];
        var lines = content.Split('\n');
        if (name is null)
        {
            return [.. lines.Where(line => !RegionMarker().IsMatch(line))];
        }

        var start = Array.FindIndex(lines, line => RegionStart().Match(line) is { Success: true } match && match.Groups[1].Value.Trim().Equals(name, StringComparison.OrdinalIgnoreCase));
        if (start < 0)
        {
            return null;
        }

        var body = new List<string>();
        var depth = 1;
        for (var i = start + 1; i < lines.Length; i++)
        {
            if (RegionStart().IsMatch(lines[i]))
            {
                depth++;
                continue;
            }

            if (RegionEnd().IsMatch(lines[i]))
            {
                depth--;
                if (depth == 0)
                {
                    break;
                }

                continue;
            }

            body.Add(lines[i]);
        }

        return body;
    }

    [GeneratedRegex(@"^\s*(?:#region|//\s*<|<!--\s*<|--\s*<)\s*([\w.-]+)\s*>?\s*(?:-->)?\s*$")]
    private static partial Regex RegionStart();

    [GeneratedRegex(@"^\s*(?:#endregion|//\s*</|<!--\s*</|--\s*</)")]
    private static partial Regex RegionEnd();

    [GeneratedRegex(@"^\s*(?:#region|#endregion)\b")]
    private static partial Regex RegionMarker();

    /// <summary>A path relative to a document, as a path of the repository. Null where it leaves the repository.</summary>
    private static string? Resolve(string documentPath, string relative)
    {
        var parts = documentPath.Split('/').SkipLast(1).ToList();
        foreach (var part in relative.Replace('\\', '/').Split('/'))
        {
            switch (part)
            {
                case "" or ".":
                    break;
                case "..":
                    if (parts.Count == 0)
                    {
                        return null;
                    }

                    parts.RemoveAt(parts.Count - 1);
                    break;
                default:
                    parts.Add(part);
                    break;
            }
        }

        return string.Join('/', parts);
    }

    private static string Language(string tag) => tag.ToLowerInvariant() switch
    {
        "cs" or "c#" => "csharp",
        var other => other,
    };

    // ---- AsciiDoc ----

    [GeneratedRegex(@"^(={1,6})\s+(\S.*)$")]
    private static partial Regex AsciiHeading();

    [GeneratedRegex(@"^(-{4,}|\.{4,}|={4,}|\*{4,}|_{4,}|/{4,}|\+{4,}|--|\|={3,})\s*$")]
    private static partial Regex AsciiDelimiter();

    [GeneratedRegex(@"^\[\s*source\s*(?:,\s*([\w+#.-]+))?[^\]]*\]\s*$", RegexOptions.IgnoreCase)]
    private static partial Regex AsciiSource();

    [GeneratedRegex(@"^\[[^\]]*\]\s*$")]
    private static partial Regex AsciiAttributeList();

    [GeneratedRegex(@"^:[\w!-]+:")]
    private static partial Regex AsciiAttributeEntry();

    [GeneratedRegex(@"^(?:include|ifdef|ifndef|ifeval|endif|toc|image)::")]
    private static partial Regex AsciiDirective();

    [GeneratedRegex(@"^\.([^.\s].*)$")]
    private static partial Regex AsciiBlockTitle();

    [GeneratedRegex(@"\s*(?://\s*)?(?:<\d+>\s*)+$")]
    private static partial Regex Callout();

    private static List<Line> ReadAsciiDoc(string text)
    {
        var raw = text.Split('\n');
        var lines = new List<Line>();
        var open = new Stack<string>();
        string? language = null;
        for (var i = 0; i < raw.Length; i++)
        {
            var line = raw[i];
            var delimiter = AsciiDelimiter().Match(line);
            if (delimiter.Success)
            {
                var mark = delimiter.Groups[1].Value;
                if (mark[0] is '-' or '.' && mark != "--")
                {
                    // A listing or literal block: code, to its closing delimiter.
                    var body = new List<string>();
                    for (i++; i < raw.Length && raw[i].TrimEnd() != mark; i++)
                    {
                        if (!AsciiDirective().IsMatch(raw[i]))
                        {
                            body.Add(Callout().Replace(raw[i], string.Empty));
                        }
                    }

                    lines.Add(new CodeBlock(language ?? string.Empty, body));
                    language = null;
                    continue;
                }

                if (mark[0] is '/' or '+')
                {
                    // A comment or a passthrough block: left out.
                    for (i++; i < raw.Length && raw[i].TrimEnd() != mark; i++)
                    {
                    }

                    continue;
                }

                // A container (example, sidebar, quote, open block, table): its delimiters are dropped.
                if (open.Count > 0 && open.Peek() == mark)
                {
                    open.Pop();
                }
                else
                {
                    open.Push(mark);
                }

                lines.Add(new BlankLine());
                continue;
            }

            if (line.StartsWith("//", StringComparison.Ordinal))
            {
                continue;
            }

            if (AsciiHeading().Match(line) is { Success: true } heading)
            {
                lines.Add(new HeadingLine(heading.Groups[1].Length, AsciiInline(heading.Groups[2].Value).Trim()));
                continue;
            }

            if (AsciiSource().Match(line) is { Success: true } source)
            {
                language = Language(source.Groups[1].Value);
                continue;
            }

            if (AsciiAttributeList().IsMatch(line) || AsciiAttributeEntry().IsMatch(line) || AsciiDirective().IsMatch(line) || line.Trim() is "'''" or "<<<" or "'''''")
            {
                continue;
            }

            var trimmed = line.Trim();
            if (trimmed.Length == 0 || trimmed == "+")
            {
                lines.Add(new BlankLine());
                continue;
            }

            if (AsciiBlockTitle().Match(trimmed) is { Success: true } title)
            {
                lines.Add(new TextLine(AsciiInline(title.Groups[1].Value)));
                continue;
            }

            lines.Add(new TextLine(AsciiInline(line)));
        }

        return lines;
    }

    [GeneratedRegex(@"<<([^,>]+),\s*([^>]+)>>")]
    private static partial Regex CrossReferenceWithText();

    [GeneratedRegex(@"<<([^>]+)>>")]
    private static partial Regex CrossReference();

    [GeneratedRegex(@"xref:[^\[\s]+\[([^\]]*)\]")]
    private static partial Regex XrefMacro();

    [GeneratedRegex(@"(?:link:([^\[\s]+)|((?:https?|ftp)://[^\[\s]+))\[([^\]]*)\]")]
    private static partial Regex LinkMacro();

    [GeneratedRegex(@"(?:footnote|pass:[a-z,]*|kbd|menu|btn|anchor:[^\[]*)\[([^\]]*)\]")]
    private static partial Regex InlineMacro();

    [GeneratedRegex(@"\[\[[^\]]*\]\]|\[#[^\]]*\]#*\s*")]
    private static partial Regex InlineAnchor();

    [GeneratedRegex(@"(?<![\w*])\*\*?([^*\s](?:[^*]*?[^*\s])?)\*\*?(?![\w*])")]
    private static partial Regex AsciiStrong();

    [GeneratedRegex(@"(?<![\w_])__?([^_\s](?:[^_]*?[^_\s])?)__?(?![\w_])")]
    private static partial Regex AsciiEmphasis();

    private static string AsciiInline(string text)
    {
        text = text.Replace("`+", "`", StringComparison.Ordinal).Replace("+`", "`", StringComparison.Ordinal);
        text = InlineAnchor().Replace(text, string.Empty);
        text = CrossReferenceWithText().Replace(text, "$2");
        text = CrossReference().Replace(text, match => match.Groups[1].Value.Replace('-', ' ').Replace('_', ' '));
        text = XrefMacro().Replace(text, "$1");
        text = LinkMacro().Replace(text, match => match.Groups[3].Value.Length > 0
            ? match.Groups[3].Value.Split(',')[0]
            : match.Groups[2].Value.Length > 0 ? match.Groups[2].Value : match.Groups[1].Value);
        text = InlineMacro().Replace(text, "$1");
        return OutsideCode(text, segment => AsciiEmphasis().Replace(AsciiStrong().Replace(segment, "$1"), "$1"));
    }

    /// <summary>Applies a change to the parts of a line outside inline code (between backticks), which stay as they are.</summary>
    private static string OutsideCode(string text, Func<string, string> change)
    {
        var parts = text.Split('`');
        if (parts.Length % 2 == 0)
        {
            return change(text);
        }

        for (var i = 0; i < parts.Length; i += 2)
        {
            parts[i] = change(parts[i]);
        }

        return string.Join('`', parts);
    }
}

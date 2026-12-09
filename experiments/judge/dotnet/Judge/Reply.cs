using System.Text;
using System.Text.RegularExpressions;

namespace Experiments.Judge;

/// <summary>One file of a reply: its name and role as the FILE line states them, and the content of the block below.</summary>
internal sealed record ReplyFile(string Name, string Role, string Content, bool Cut);

/// <summary>
/// A reply read as the format of a reply defines it: every <c>FILE: name | role</c> line and the
/// fenced block below it (``` or ~~~, three or more, with or without a language tag). Text around
/// the blocks, the REPORT block and blocks under no FILE line are no files. Emphasis, a heading
/// mark, a quote mark or backticks around the FILE line are tolerated, and so is CRLF.
/// </summary>
internal sealed class Reply
{
    private static readonly Regex FenceOpen = new(@"^\s*(`{3,}|~{3,})", RegexOptions.CultureInvariant);

    public List<ReplyFile> Files { get; } = [];

    public List<string> Problems { get; } = [];

    public static readonly string[] KnownRoles =
    [
        "CSharpEntity", "CSharpQuery", "CSharpLinqQuery", "XML", "HqlQuery", "SqlQuery", "JavaEntity", "JavaQuery", "JpqlQuery",
    ];

    /// <summary>The roles of the reply format, per .NET target.</summary>
    public static string[] RolesOf(string target) => target switch
    {
        "Dapper" => ["CSharpEntity", "CSharpQuery"],
        "EFCore" => ["CSharpEntity", "CSharpQuery", "SqlQuery"],
        "NHibernate" => ["CSharpEntity", "XML", "CSharpQuery", "HqlQuery", "CSharpLinqQuery", "SqlQuery"],
        _ => [],
    };

    public static Reply Parse(string text)
    {
        var reply = new Reply();
        var lines = text.Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n').Split('\n');

        int NextNonBlank(int index)
        {
            while (index < lines.Length && lines[index].Trim().Length == 0)
            {
                index++;
            }

            return index;
        }

        var position = 0;
        while (position < lines.Length)
        {
            var (marker, rest) = Marker(lines[position]);
            if (marker == "FILE")
            {
                var bar = rest.IndexOf('|');
                var name = (bar < 0 ? rest : rest[..bar]).Trim();
                var role = bar < 0 ? string.Empty : NormalRole(rest[(bar + 1)..].Trim());
                var block = NextNonBlank(position + 1);

                if (name.Length == 0)
                {
                    reply.Problems.Add($"the line \"{lines[position].Trim()}\" states no file name");
                    position++;
                    continue;
                }

                if (block >= lines.Length || !FenceOpen.IsMatch(lines[block]))
                {
                    reply.Problems.Add($"the file {name} is not followed by a code block");
                    position++;
                    continue;
                }

                var (content, end, cut) = Block(lines, block);
                if (cut)
                {
                    reply.Problems.Add($"the reply ends inside the block of {name}");
                }

                reply.Files.Add(new ReplyFile(name.Replace('\\', '/'), role, content, cut));
                position = end;
                continue;
            }

            if (FenceOpen.IsMatch(lines[position]))
            {
                // A block under no FILE line (the report among them) is no file.
                var (_, end, _) = Block(lines, position);
                position = end;
                continue;
            }

            position++;
        }

        if (reply.Files.Count == 0)
        {
            reply.Problems.Add("the reply holds no FILE line followed by a code block");
        }

        return reply;
    }

    private static string NormalRole(string role)
    {
        role = role.Trim('`', '*', ' ', '\t');
        return KnownRoles.FirstOrDefault(known => known.Equals(role, StringComparison.OrdinalIgnoreCase)) ?? role;
    }

    private static (string? Marker, string After) Marker(string line)
    {
        var stripped = line.Replace("*", string.Empty, StringComparison.Ordinal).Replace("`", string.Empty, StringComparison.Ordinal).Trim().TrimStart('#', '>', '-', ' ', '\t');
        foreach (var marker in (string[])["FILE", "REPORT"])
        {
            if (stripped.StartsWith(marker + ":", StringComparison.OrdinalIgnoreCase))
            {
                return (marker, stripped[(marker.Length + 1)..]);
            }
        }

        return (null, string.Empty);
    }

    private static (string Content, int End, bool Cut) Block(string[] lines, int open)
    {
        var fence = FenceOpen.Match(lines[open]).Groups[1].Value;
        var closing = new Regex($@"^\s*{Regex.Escape(fence[..1])}{{{fence.Length},}}\s*$", RegexOptions.CultureInvariant);

        var content = new StringBuilder();
        for (var index = open + 1; index < lines.Length; index++)
        {
            if (closing.IsMatch(lines[index]))
            {
                return (content.ToString(), index + 1, false);
            }

            content.Append(lines[index]).Append('\n');
        }

        return (content.ToString(), lines.Length, true);
    }

    /// <summary>A relative path that stays under the folder it is written to: no root, no "..", no character Windows refuses.</summary>
    public static string SafeName(string name)
    {
        var parts = name.Replace('\\', '/').Split('/', StringSplitOptions.RemoveEmptyEntries)
            .Where(part => part is not "." and not "..")
            .Select(part => Regex.Replace(part, @"[<>:""|?*\x00-\x1f]", "_"))
            .ToList();
        return parts.Count == 0 ? "unnamed" : string.Join('/', parts);
    }
}

/// <summary>How the judge uses a file of a reply.</summary>
internal enum FileKind
{
    /// <summary>C# source: compiled.</summary>
    Source,

    /// <summary>A mapping document of NHibernate: handed to the configuration.</summary>
    Mapping,

    /// <summary>A query text beside its method, or a file the target has no use for: written out and not read.</summary>
    Text,

    /// <summary>A file whose name does not carry the extension of its role: written out and left out.</summary>
    LeftOut,
}

/// <summary>A file of the artifact as the judge works with it: the schema substituted, the kind decided.</summary>
internal sealed record ArtifactFile(string Name, string Role, string Content, FileKind Kind)
{
    public bool IsQuery => Role is "CSharpQuery" or "CSharpLinqQuery";

    /// <summary>The extension the role of a file implies, or null where the role implies none.</summary>
    public static string? ExtensionOf(string role, string target) => role switch
    {
        "CSharpEntity" or "CSharpQuery" or "CSharpLinqQuery" => ".cs",
        "XML" => target == "NHibernate" ? ".hbm.xml" : ".xml",
        "HqlQuery" => ".hql",
        "SqlQuery" => ".sql",
        _ => null,
    };

    /// <summary>Whether the name carries an extension the role admits: a mapping document may end in .xml of any kind.</summary>
    public static bool Fits(string name, string role)
    {
        var extension = role == "XML" ? ".xml" : ExtensionOf(role, string.Empty);
        return extension is null || name.EndsWith(extension, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// The kind of a file. A role of the target decides, and the name has to carry its extension.
    /// A file that states no role, or a role the target does not have, is taken by its extension.
    /// </summary>
    public static (FileKind Kind, string? Note) KindOf(string name, string role, string target)
    {
        if (Reply.RolesOf(target).Contains(role, StringComparer.Ordinal))
        {
            if (!Fits(name, role))
            {
                return (FileKind.LeftOut, $"{name} has the role {role} and not the extension {ExtensionOf(role, target)}: the file is left out");
            }

            return (role is "CSharpEntity" or "CSharpQuery" or "CSharpLinqQuery" ? FileKind.Source : role == "XML" ? FileKind.Mapping : FileKind.Text, null);
        }

        var kind = name.EndsWith(".cs", StringComparison.OrdinalIgnoreCase) ? FileKind.Source
            : target == "NHibernate" && name.EndsWith(".hbm.xml", StringComparison.OrdinalIgnoreCase) ? FileKind.Mapping
            : FileKind.Text;
        var use = kind switch
        {
            FileKind.Source => "compiled as C# by its extension",
            FileKind.Mapping => "read as a mapping document by its extension",
            _ => "not read",
        };
        return (kind, role.Length == 0
            ? $"{name} states no role: {use}"
            : $"{name} states the role {role}, which {target} does not have: {use}");
    }
}

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Experiments.Judge;

/// <summary>
/// The closed list of repairs of the file envelope that --normalize applies: a file extension,
/// a wrapper class around a bare method, a using directive of the target's standard list.
/// No repair reads or writes a mapping attribute, a type or a query text.
/// </summary>
internal static class Normalizer
{
    /// <summary>The using directives a file of the target may get, beside the implicit usings of the project.</summary>
    public static string[] StandardUsings(string target) => target switch
    {
        "Dapper" => ["System.Data", "Dapper"],
        "EFCore" => ["Microsoft.EntityFrameworkCore", "System.ComponentModel.DataAnnotations", "System.ComponentModel.DataAnnotations.Schema"],
        "NHibernate" => ["NHibernate", "NHibernate.Linq"],
        _ => [],
    };

    /// <summary>The name with the extension its role implies, or null where the name already carries it or the role implies none.</summary>
    public static string? Rename(string name, string role, string target)
    {
        if (!Reply.RolesOf(target).Contains(role, StringComparer.Ordinal) || ArtifactFile.Fits(name, role))
        {
            return null;
        }

        var extension = ArtifactFile.ExtensionOf(role, target)!;
        var slash = name.LastIndexOf('/');
        var folder = name[..(slash + 1)];
        var stem = name[(slash + 1)..];

        // An extension of another kind goes; a part of the implied one (X.hbm of X.hbm.xml) stays.
        var dot = stem.LastIndexOf('.');
        if (dot > 0 && !extension.StartsWith(stem[dot..] + ".", StringComparison.OrdinalIgnoreCase))
        {
            stem = stem[..dot];
        }

        if (stem.EndsWith(extension, StringComparison.OrdinalIgnoreCase))
        {
            return folder + stem;
        }

        dot = stem.LastIndexOf('.');
        var kept = dot > 0 && extension.StartsWith(stem[dot..] + ".", StringComparison.OrdinalIgnoreCase) ? stem[dot..] : string.Empty;
        return folder + stem + extension[kept.Length..];
    }

    /// <summary>The one namespace the entity files of the reply declare, or null where they declare none or several.</summary>
    public static string? EntityNamespace(IEnumerable<ArtifactFile> files)
    {
        var names = files
            .Where(file => file.Kind == FileKind.Source && file.Role == "CSharpEntity")
            .SelectMany(file => Compiler.Parse(file.Name, file.Content).GetRoot().DescendantNodes().OfType<BaseNamespaceDeclarationSyntax>())
            .Select(declaration => declaration.Name.ToString())
            .Distinct(StringComparer.Ordinal)
            .ToList();
        return names.Count == 1 ? names[0] : null;
    }

    /// <summary>
    /// A file that holds only using directives and bare methods - at the top level or directly in
    /// one namespace -, and beside them perhaps type declarations (a class of the rows a method
    /// returns), gets a public static class around the methods, the methods the modifiers public
    /// and static where they lack them, and a file without a namespace the namespace of the entity
    /// files. The type declarations stay as they are, after the class. Null where the file is no
    /// such file.
    /// </summary>
    public static (string Content, string Sentence)? Wrap(string name, string content, string? entityNamespace, HashSet<string> taken)
    {
        var root = (CompilationUnitSyntax)Compiler.Parse(name, content).GetRoot();
        if (root.Externs.Count > 0 || root.AttributeLists.Count > 0 || root.Members.Count == 0)
        {
            return null;
        }

        static bool Bare(MemberDeclarationSyntax member) => member is MethodDeclarationSyntax or GlobalStatementSyntax { Statement: LocalFunctionStatementSyntax };
        static bool Type(MemberDeclarationSyntax member) => member is BaseTypeDeclarationSyntax or DelegateDeclarationSyntax;

        SyntaxList<MemberDeclarationSyntax> members;
        var inNamespace = false;
        if (root.Members is [BaseNamespaceDeclarationSyntax { Members.Count: > 0 } space]
            && space.Members.All(member => member is MethodDeclarationSyntax || Type(member)) && space.Members.Any(member => member is MethodDeclarationSyntax))
        {
            members = space.Members;
            inNamespace = true;
        }
        else if (root.Members.All(member => Bare(member) || Type(member)) && root.Members.Any(Bare))
        {
            members = root.Members;
        }
        else
        {
            return null;
        }

        // The modifiers a method of a static class needs, inserted before its first modifier or its return type.
        var inserts = new List<(int Position, string Text)>();
        var methods = new List<string>();
        foreach (var member in members.Where(member => !Type(member)))
        {
            var (modifiers, returnType, identifier) = member switch
            {
                MethodDeclarationSyntax method => (method.Modifiers, method.ReturnType, method.Identifier),
                GlobalStatementSyntax { Statement: LocalFunctionStatementSyntax function } => (function.Modifiers, function.ReturnType, function.Identifier),
                _ => throw new InvalidOperationException(),
            };
            methods.Add(identifier.ValueText);

            var text = string.Empty;
            if (!modifiers.Any(modifier => modifier.Kind() is SyntaxKind.PublicKeyword or SyntaxKind.InternalKeyword or SyntaxKind.PrivateKeyword or SyntaxKind.ProtectedKeyword))
            {
                text += "public ";
            }

            if (!modifiers.Any(SyntaxKind.StaticKeyword))
            {
                text += "static ";
            }

            if (text.Length > 0)
            {
                inserts.Add((modifiers.Count > 0 ? modifiers[0].SpanStart : returnType.SpanStart, text));
            }
        }

        // Two files of one reply may hold a method of one name (an HQL form and a LINQ form):
        // the second class is named after its file.
        var className = methods[0] + "Query";
        if (!taken.Add(className))
        {
            var stem = new string([.. Path.GetFileNameWithoutExtension(name).Where(character => char.IsLetterOrDigit(character) || character == '_')]);
            className = (stem.Length == 0 || char.IsDigit(stem[0]) ? "File" + stem : stem) + "Wrapper";
            for (var number = 2; !taken.Add(className); number++)
            {
                className = className.TrimEnd('0', '1', '2', '3', '4', '5', '6', '7', '8', '9') + number;
            }
        }
        var start = members[0].FullSpan.Start;
        var end = members[^1].FullSpan.End;

        // The text of each member as it stands, a method with the modifiers it lacks.
        string MemberText(MemberDeclarationSyntax member)
        {
            var text = content[member.FullSpan.Start..member.FullSpan.End];
            foreach (var (position, insert) in inserts.Where(insert => member.FullSpan.Contains(insert.Position)).OrderByDescending(insert => insert.Position))
            {
                text = text.Insert(position - member.FullSpan.Start, insert);
            }

            return text;
        }

        var body = string.Concat(members.Where(member => !Type(member)).Select(MemberText));
        var types = members.Where(Type).ToList();
        var after = string.Concat(types.Select(MemberText));

        var head = content[..start];
        var spaceLine = !inNamespace && entityNamespace is not null ? $"namespace {entityNamespace};\n\n" : string.Empty;
        var wrapped = head
            + (head.Length > 0 && !head.EndsWith('\n') ? "\n" : string.Empty)
            + spaceLine
            + $"public static class {className}\n{{\n"
            + body
            + (body.EndsWith('\n') ? string.Empty : "\n")
            + "}\n"
            + (after.Length > 0 && !after.StartsWith('\n') ? "\n" : string.Empty)
            + after
            + (after.Length > 0 && !after.EndsWith('\n') ? "\n" : string.Empty)
            + content[end..];

        var sentence = $"{name}: the bare method{(methods.Count == 1 ? string.Empty : "s")} {string.Join(", ", methods)} "
            + $"{(methods.Count == 1 ? "is" : "are")} wrapped in the public static class {className}"
            + (spaceLine.Length > 0 ? $" of the namespace {entityNamespace}" : string.Empty)
            + (inserts.Count > 0 ? ", with the modifiers public and static completed" : string.Empty)
            + (types.Count > 0 ? $"; the type{(types.Count == 1 ? string.Empty : "s")} it declares beside {(methods.Count == 1 ? "it" : "them")} stay{(types.Count == 1 ? "s" : string.Empty)} as written, after the class" : string.Empty)
            + ".";
        return (wrapped, sentence);
    }

    /// <summary>The file with the using directives of the target's list it lacks, or null where it lacks none.</summary>
    public static (string Content, string Sentence)? AddUsings(string name, string content, string target)
    {
        var root = (CompilationUnitSyntax)Compiler.Parse(name, content).GetRoot();
        var present = root.DescendantNodes().OfType<UsingDirectiveSyntax>()
            .Where(directive => directive.Alias is null && directive.StaticKeyword.IsKind(SyntaxKind.None) && directive.Name is not null)
            .Select(directive => directive.Name!.ToString())
            .ToHashSet(StringComparer.Ordinal);
        var missing = StandardUsings(target).Where(directive => !present.Contains(directive)).ToList();
        if (missing.Count == 0)
        {
            return null;
        }

        // Before the first using directive of the file that is not global, otherwise after its
        // global ones and its extern aliases, otherwise before its first declaration.
        int position;
        if (root.Usings.FirstOrDefault(directive => directive.GlobalKeyword.IsKind(SyntaxKind.None)) is { } first)
        {
            position = first.SpanStart;
        }
        else if (root.Usings.Count > 0)
        {
            position = root.Usings[^1].FullSpan.End;
        }
        else if (root.Externs.Count > 0)
        {
            position = root.Externs[^1].FullSpan.End;
        }
        else if (root.Members.Count > 0 || root.AttributeLists.Count > 0)
        {
            position = root.AttributeLists.Count > 0 ? root.AttributeLists[0].SpanStart : root.Members[0].SpanStart;
        }
        else
        {
            position = content.Length;
        }

        var text = string.Concat(missing.Select(directive => $"using {directive};\n"));
        return (content.Insert(position, text), $"{name}: added {string.Join(", ", missing.Select(directive => $"using {directive};"))}.");
    }
}

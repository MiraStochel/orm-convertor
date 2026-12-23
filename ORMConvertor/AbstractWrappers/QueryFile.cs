using System.Text;
using System.Text.RegularExpressions;
using Common.Naming;

namespace AbstractWrappers;

/// <summary>
/// The whole file around a generated query method (decision 267), for a caller that asks for
/// one: what the language demands before a compiler looks at the method - the namespace or
/// package, the imports and a type - and nothing a project decides. The namespace is the
/// entities', so that the method sees them; the type is named after the method, the way the
/// method itself is named, and takes the lowest free number where an entity has that name.
/// </summary>
public static class QueryFile
{
    /// <summary>A C# file: the usings, those of the entities' other namespaces after them, and a static class.</summary>
    public static string CSharp(string method, string typeName, IReadOnlyList<string> usings, IReadOnlyList<string?> entityNamespaces)
    {
        var own = entityNamespaces.FirstOrDefault(name => !string.IsNullOrEmpty(name));
        var file = new StringBuilder();
        foreach (var name in usings.Concat(entityNamespaces.OfType<string>().Where(name => name.Length > 0 && name != own)).Distinct())
        {
            file.AppendLine($"using {name};");
        }

        file.AppendLine();
        if (own is not null)
        {
            file.AppendLine($"namespace {own};").AppendLine();
        }

        // The method keeps its own indentation: a raw string literal carries its margin with
        // its closing quotes, and moving some of its lines would change the text.
        return file.AppendLine($"public static class {typeName}")
            .AppendLine("{")
            .AppendLine(method.TrimEnd())
            .Append('}')
            .ToString();
    }

    /// <summary>A Java file: the package, the imports of the types the method names, and the type.</summary>
    /// <param name="method">The method or the declaration of a mapper.</param>
    /// <param name="declaration">The type's modifiers and keyword, <c>public final class</c> or <c>public interface</c>.</param>
    /// <param name="typeName">The simple name of the type, and of its file.</param>
    /// <param name="package">The package, or null for the default one.</param>
    /// <param name="library">The library types the method may use by their simple name.</param>
    /// <param name="entities">
    /// The qualified names of the entities. One spelled like a library type is what the simple
    /// name means, and an import of the library type would hide it.
    /// </param>
    public static string Java(
        string method, string declaration, string typeName, string? package, IEnumerable<string> library, IReadOnlyCollection<string> entities)
    {
        var own = entities.Select(Simple).ToHashSet(StringComparer.Ordinal);
        var importable = library.Where(name => !own.Contains(Simple(name)))
            .Concat(entities.Where(name => name.Contains('.') && name[..name.LastIndexOf('.')] != package));

        var file = new StringBuilder();
        if (!string.IsNullOrEmpty(package))
        {
            file.AppendLine($"package {package};").AppendLine();
        }

        var imports = importable
            .Where(name => Regex.IsMatch(method, $@"(?<![\w.]){Regex.Escape(Simple(name))}\b"))
            .Distinct()
            .Order(StringComparer.Ordinal)
            .ToList();
        foreach (var name in imports)
        {
            file.AppendLine($"import {name};");
        }

        if (imports.Count > 0)
        {
            file.AppendLine();
        }

        return file.AppendLine($"{declaration} {typeName} {{")
            .AppendLine(method.TrimEnd())
            .Append('}')
            .ToString();
    }

    private static string Simple(string name) => name[(name.LastIndexOf('.') + 1)..];

    /// <summary>The name of the type around the method, free of the names the entities took.</summary>
    public static string TypeName(string methodName, string suffix, IEnumerable<string> entities)
    {
        var name = QueryMethodNaming.PascalCase(methodName, "Query") + suffix;
        var taken = entities.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var candidate = name;
        for (var number = 2; taken.Contains(candidate); number++)
        {
            candidate = QueryMethodNaming.Positional(name, number);
        }

        return candidate;
    }

    /// <summary>The types beside java.lang a parameter or a result of a generated method is declared with.</summary>
    public static readonly IReadOnlyList<string> JavaTypes =
    [
        "java.math.BigDecimal", "java.time.Duration", "java.time.LocalDate", "java.time.LocalDateTime",
        "java.time.LocalTime", "java.time.OffsetDateTime", "java.util.Collection", "java.util.List", "java.util.Map", "java.util.UUID",
    ];
}

using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Experiments.Judge;

/// <summary>The result of compiling C# files of a reply into one assembly.</summary>
internal sealed class Compiled
{
    public required bool Success { get; init; }

    /// <summary>The error diagnostics, as the compiler writes them.</summary>
    public required List<string> Errors { get; init; }

    /// <summary>The names of the files an error diagnostic lies in.</summary>
    public required HashSet<string> FilesWithErrors { get; init; }

    public byte[]? Image { get; init; }

    /// <summary>Reflection name of every type the files declare -> the roles of the files that declare it.</summary>
    public required Dictionary<string, HashSet<string>> RolesOfType { get; init; }
}

/// <summary>
/// Roslyn in-process. References: the shared framework the judge runs on and the pinned package
/// of the target with its transitive closure, read from the deps.json of this program. The
/// project the files are compiled in has the implicit usings System, System.Collections.Generic
/// and System.Linq, the nullable context on, and warnings are no errors.
/// </summary>
internal static class Compiler
{
    public static readonly string[] ImplicitUsings = ["System", "System.Collections.Generic", "System.Linq"];

    private static readonly string GlobalUsings = string.Concat(ImplicitUsings.Select(name => $"global using {name};\n"));

    private static readonly CSharpParseOptions ParseOptions = CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.Latest);

    private static readonly string RuntimeDirectory = Path.TrimEndingDirectorySeparator(Path.GetDirectoryName(typeof(object).Assembly.Location)!);

    /// <summary>The references of every target, read once per process; the judgings of a batch share them.</summary>
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, Lazy<IReadOnlyList<MetadataReference>>> ReferenceCache = new(StringComparer.Ordinal);

    public static SyntaxTree Parse(string name, string content) => CSharpSyntaxTree.ParseText(content, ParseOptions, path: name);

    /// <summary>The syntax errors of a C# file: what keeps it from being read as C# at all.</summary>
    public static List<string> SyntaxErrors(string name, string content)
        => [.. Parse(name, content).GetDiagnostics().Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error).Select(diagnostic => diagnostic.ToString())];

    /// <summary>The names of the types and methods a C# file declares, read from its syntax alone.</summary>
    public static HashSet<string> DeclaredNames(string name, string content)
    {
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var node in Parse(name, content).GetRoot().DescendantNodes())
        {
            switch (node)
            {
                case BaseTypeDeclarationSyntax type:
                    names.Add(type.Identifier.ValueText);
                    break;
                case MethodDeclarationSyntax method:
                    names.Add(method.Identifier.ValueText);
                    break;
                case LocalFunctionStatementSyntax function:
                    names.Add(function.Identifier.ValueText);
                    break;
            }
        }

        return names;
    }

    public static IReadOnlyList<MetadataReference> References(string target)
        => ReferenceCache.GetOrAdd(target, key => new Lazy<IReadOnlyList<MetadataReference>>(() => ReadReferences(key))).Value;

    private static IReadOnlyList<MetadataReference> ReadReferences(string target)
    {
        string[] packages = target switch
        {
            "Dapper" => ["Dapper"],
            "EFCore" => ["Microsoft.EntityFrameworkCore.SqlServer", "Microsoft.Data.SqlClient"],
            "NHibernate" => ["NHibernate"],
            _ => throw new ArgumentOutOfRangeException(nameof(target), target, "no .NET target"),
        };

        return SharedFramework()
            .Concat(packages.SelectMany(Closure))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Select(path => (MetadataReference)MetadataReference.CreateFromFile(path))
            .ToList();
    }

    public static Compiled Compile(string assemblyName, IReadOnlyList<ArtifactFile> files, string target)
    {
        var trees = new List<SyntaxTree> { CSharpSyntaxTree.ParseText(GlobalUsings, ParseOptions, path: "<implicit usings>") };
        var roleOfTree = new Dictionary<SyntaxTree, string>();
        foreach (var file in files)
        {
            var tree = Parse(file.Name, file.Content);
            trees.Add(tree);
            roleOfTree[tree] = file.Role;
        }

        var compilation = CSharpCompilation.Create(
            assemblyName,
            trees,
            References(target),
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable));

        using var image = new MemoryStream();
        var emitted = compilation.Emit(image);
        // The compiler builds the methods in parallel and reports in the order they finish; the
        // errors are sorted by file and position so that a verdict does not depend on it.
        var errors = emitted.Diagnostics
            .Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
            .OrderBy(diagnostic => diagnostic.Location.SourceTree?.FilePath ?? string.Empty, StringComparer.Ordinal)
            .ThenBy(diagnostic => diagnostic.Location.SourceSpan.Start)
            .ThenBy(diagnostic => diagnostic.Id, StringComparer.Ordinal)
            .ThenBy(diagnostic => diagnostic.ToString(), StringComparer.Ordinal)
            .ToList();

        var roles = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
        foreach (var (tree, role) in roleOfTree)
        {
            var model = compilation.GetSemanticModel(tree);
            foreach (var declaration in tree.GetRoot().DescendantNodes().OfType<BaseTypeDeclarationSyntax>())
            {
                if (model.GetDeclaredSymbol(declaration) is INamedTypeSymbol symbol)
                {
                    var name = ReflectionName(symbol);
                    if (!roles.TryGetValue(name, out var set))
                    {
                        roles[name] = set = new HashSet<string>(StringComparer.Ordinal);
                    }

                    set.Add(role);
                }
            }
        }

        return new Compiled
        {
            Success = emitted.Success,
            Errors = [.. errors.Select(diagnostic => diagnostic.ToString())],
            FilesWithErrors = [.. errors.Where(diagnostic => diagnostic.Location.SourceTree is not null && roleOfTree.ContainsKey(diagnostic.Location.SourceTree)).Select(diagnostic => diagnostic.Location.SourceTree!.FilePath)],
            Image = emitted.Success ? image.ToArray() : null,
            RolesOfType = roles,
        };
    }

    private static string ReflectionName(INamedTypeSymbol symbol)
    {
        if (symbol.ContainingType is { } outer)
        {
            return ReflectionName(outer) + "+" + symbol.MetadataName;
        }

        var space = symbol.ContainingNamespace;
        return space is null || space.IsGlobalNamespace ? symbol.MetadataName : space.ToDisplayString() + "." + symbol.MetadataName;
    }

    private static IEnumerable<string> SharedFramework()
        => (AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") as string ?? string.Empty)
            .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
            .Where(path => string.Equals(Path.TrimEndingDirectorySeparator(Path.GetDirectoryName(path)!), RuntimeDirectory, StringComparison.OrdinalIgnoreCase));

    /// <summary>The runtime assemblies of the package and its transitive dependencies, as the deps.json of this program resolves them.</summary>
    private static IReadOnlyList<string> Closure(string package)
    {
        var deps = Path.Combine(AppContext.BaseDirectory, typeof(Compiler).Assembly.GetName().Name + ".deps.json");
        using var document = JsonDocument.Parse(File.ReadAllText(deps));
        var target = document.RootElement.GetProperty("targets").EnumerateObject().First(entry => entry.Value.EnumerateObject().Any()).Value;
        var byName = target.EnumerateObject().ToDictionary(entry => entry.Name[..entry.Name.IndexOf('/')], entry => entry.Value, StringComparer.OrdinalIgnoreCase);

        if (!byName.ContainsKey(package))
        {
            throw new JudgeException($"{deps} names no package {package}");
        }

        var paths = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var queue = new Queue<string>([package]);
        while (queue.TryDequeue(out var name))
        {
            if (!seen.Add(name) || !byName.TryGetValue(name, out var entry))
            {
                continue;
            }

            if (entry.TryGetProperty("runtime", out var runtime))
            {
                foreach (var file in runtime.EnumerateObject())
                {
                    var path = Path.Combine(AppContext.BaseDirectory, Path.GetFileName(file.Name.Replace('/', Path.DirectorySeparatorChar)));
                    if (File.Exists(path))
                    {
                        paths.Add(path);
                    }
                }
            }

            if (entry.TryGetProperty("dependencies", out var dependencies))
            {
                foreach (var dependency in dependencies.EnumerateObject())
                {
                    queue.Enqueue(dependency.Name);
                }
            }
        }

        return paths;
    }
}

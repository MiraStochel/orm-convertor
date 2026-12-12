namespace JavaEntityParsing;

/// <summary>
/// The kinds of value an annotation argument can hold that the readers tell apart. Other
/// keeps the text of anything else - an arithmetic expression, a method reference - so
/// that a record can name what was not read.
/// </summary>
public enum JavaAnnotationValueKind
{
    String,
    Number,
    Boolean,
    Char,

    /// <summary>A bare or qualified name: an enum constant such as GenerationType.IDENTITY, or a constant.</summary>
    Name,

    /// <summary>A class literal, Customer.class; <see cref="JavaAnnotationValue.Text"/> holds the type name without .class.</summary>
    ClassLiteral,

    Annotation,
    Array,
    Other,
}

public sealed record JavaAnnotationValue(
    JavaAnnotationValueKind Kind,
    string Text,
    JavaAnnotation? Annotation = null,
    IReadOnlyList<JavaAnnotationValue>? Items = null)
{
    /// <summary>The elements of an array value, or the value itself as a one-element list - annotations admit both spellings.</summary>
    public IReadOnlyList<JavaAnnotationValue> AsList => Kind == JavaAnnotationValueKind.Array ? Items ?? [] : [this];

    /// <summary>The last segment of a name: IDENTITY out of GenerationType.IDENTITY.</summary>
    public string SimpleName => Text.Split('.')[^1];
}

/// <summary>An argument of an annotation; a null name is the single-value form, which means "value".</summary>
public sealed record JavaAnnotationArgument(string? Name, JavaAnnotationValue Value);

/// <param name="Start">The offset of the annotation's at sign in the source; 0 where the reader did not say.</param>
/// <param name="End">The offset after the annotation's last token - the closing parenthesis, or the name (decision 125).</param>
public sealed record JavaAnnotation(string Name, IReadOnlyList<JavaAnnotationArgument> Arguments, int Line, int Column, int Start = 0, int End = 0)
{
    /// <summary>The annotation's name without its package: Column out of jakarta.persistence.Column.</summary>
    public string SimpleName => Name.Split('.')[^1];

    /// <summary>The package the annotation was written with, or null when it was written bare.</summary>
    public string? Qualifier
    {
        get
        {
            var dot = Name.LastIndexOf('.');
            return dot < 0 ? null : Name[..dot];
        }
    }

    /// <summary>The argument of the given element, "value" covering the single-value form.</summary>
    public JavaAnnotationValue? this[string element] =>
        Arguments.FirstOrDefault(a => string.Equals(a.Name ?? "value", element, StringComparison.Ordinal))?.Value;

    public string? String(string element) => this[element] is { Kind: JavaAnnotationValueKind.String } v ? v.Text : null;

    public bool? Boolean(string element) => this[element] is { Kind: JavaAnnotationValueKind.Boolean } v ? v.Text == "true" : null;

    public int? Int(string element) => this[element] is { Kind: JavaAnnotationValueKind.Number } v
        && int.TryParse(v.Text.Replace("_", string.Empty).TrimEnd('L', 'l'), out var n) ? n : null;
}

public sealed record JavaField(
    string Name,
    string Type,
    IReadOnlyList<string> Modifiers,
    IReadOnlyList<JavaAnnotation> Annotations,
    string? Initializer,
    int Line);

/// <summary>
/// One declared parameter of a method: the written type in its normalized spelling, the
/// name, and the annotations in front of it. Read rather than counted since decision 084,
/// because the signature of a MyBatis mapper method is the only place the type of a query
/// parameter lives - the mapper states it nowhere.
/// </summary>
public sealed record JavaParameter(string Name, string Type, IReadOnlyList<JavaAnnotation> Annotations);

public sealed record JavaMethod(
    string Name,
    string ReturnType,
    IReadOnlyList<string> Modifiers,
    IReadOnlyList<JavaAnnotation> Annotations,
    IReadOnlyList<JavaParameter> Parameters,
    int Line)
{
    public int ParameterCount => Parameters.Count;
}

/// <summary>
/// An interface declaration with its method headers (decision 084). Read because a MyBatis
/// mapper is an interface: its methods carry the statements (@Select) and the mapping
/// (@Results), and their parameters carry the types of the query's parameters. Nothing
/// about it is MyBatis's own - an interface means the same thing under every Java
/// framework, which is why it is read here and not in the wrapper.
/// </summary>
public sealed record JavaInterface(
    string Name,
    IReadOnlyList<string> Modifiers,
    IReadOnlyList<JavaAnnotation> Annotations,
    IReadOnlyList<JavaMethod> Methods,
    IReadOnlyList<string> Extends,
    int Line);

/// <summary>
/// Where one member of a class stands in the source: the offsets of its first character and
/// of the one after its last, and the name it declares - the method, the first field of a
/// declaration, the class for a constructor; null for an initializer block. Read so that a
/// place in the text can be told the class and the member it belongs to (decision 111).
/// </summary>
public sealed record JavaMemberSpan(string? Name, int Start, int End)
{
    public bool Contains(int offset) => offset >= Start && offset < End;
}

/// <param name="Start">The offset of the declaration's first character, its annotations included.</param>
/// <param name="End">The offset after its closing brace.</param>
/// <param name="MemberSpans">Where its own members stand; a nested class is a class of its own and not among them.</param>
public sealed record JavaClass(
    string Name,
    IReadOnlyList<string> Modifiers,
    IReadOnlyList<JavaAnnotation> Annotations,
    IReadOnlyList<JavaField> Fields,
    IReadOnlyList<JavaMethod> Methods,
    IReadOnlyList<JavaClass> NestedClasses,
    string? Extends,
    int Line,
    int Start,
    int End,
    IReadOnlyList<JavaMemberSpan> MemberSpans)
{
    public bool Contains(int offset) => offset >= Start && offset < End;

    /// <summary>The getter of a field by the JavaBeans convention: getName, or isName for a boolean.</summary>
    public JavaMethod? GetterOf(string name) => Methods.FirstOrDefault(m =>
        m.ParameterCount == 0
        && (IsAccessor(m.Name, "get", name) || IsAccessor(m.Name, "is", name)));

    public JavaMethod? SetterOf(string name) => Methods.FirstOrDefault(m =>
        m.ParameterCount == 1 && IsAccessor(m.Name, "set", name));

    private static bool IsAccessor(string method, string prefix, string property)
        => method.Length > prefix.Length
           && method.StartsWith(prefix, StringComparison.Ordinal)
           && string.Equals(method[prefix.Length..], Capitalize(property), StringComparison.Ordinal);

    /// <summary>The property name a JavaBeans accessor names: bornOn out of getBornOn, URL out of getURL (JavaBeans §8.8).</summary>
    public static string? PropertyOfAccessor(string method)
    {
        foreach (var prefix in new[] { "get", "set", "is" })
        {
            if (method.Length > prefix.Length && method.StartsWith(prefix, StringComparison.Ordinal))
            {
                var rest = method[prefix.Length..];
                return rest.Length > 1 && char.IsUpper(rest[0]) && char.IsUpper(rest[1])
                    ? rest
                    : char.ToLowerInvariant(rest[0]) + rest[1..];
            }
        }

        return null;
    }

    public static string Capitalize(string name)
        => name.Length == 0 ? name : char.ToUpperInvariant(name[0]) + name[1..];
}

public sealed record JavaCompilationUnit(
    string? Package,
    IReadOnlyList<string> Imports,
    IReadOnlyList<JavaClass> Classes,
    IReadOnlyList<JavaInterface> Interfaces)
{
    /// <summary>The names of the enumerations the unit declares, at any depth; their bodies are not read.</summary>
    public IReadOnlyList<string> Enumerations { get; init; } = [];
}

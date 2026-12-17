using AbstractWrappers;
using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using Common.Reading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Model;
using Model.AbstractRepresentation;

namespace CSharpEntityParsing;

/// <summary>
/// Reads a C# entity class into the entity IR: namespace, class header and the language
/// facts of every property. Nothing here belongs to any ORM — the class structure means
/// the same thing under every framework, the same way the shared LINQ reading owns what
/// is a property of <c>System.Linq</c> (decision 026). What a framework reads on top of
/// the structure — annotations, conventions — is what a subclass adds through the hooks.
/// </summary>
public abstract class CSharpEntityParser(AbstractEntityBuilder entityBuilder) : IEntityParser
{
    protected readonly AbstractEntityBuilder entityBuilder = entityBuilder;

    /// <summary>
    /// The limits this parser reads its input under (decision 092). The orchestration sets
    /// them on every parser it creates; one constructed by hand - in a test - runs under the
    /// default, which is the cap the application uses unless its operator moved it.
    /// </summary>
    public ParseLimits Limits { get; set; } = ParseLimits.Default;

    /// <summary>
    /// How the unit being read was parsed (decision 128), set at the start of every Parse:
    /// whether inside the class of a wrapper, as a fragment is, and how a position of the tree
    /// is taken back to the text the client sent.
    /// </summary>
    private CSharpReadResult unit;

    private bool Wrapped => unit.Wrapper is not null;

    public bool CanParse(ConversionContentType contentType)
    {
        return contentType == ConversionContentType.CSharp;
    }

    /// <summary>
    /// Parses the C# classes of one source into entities. The unit is a whole C# file with
    /// whatever it holds (decision 111), and every class declaration in it becomes an entity
    /// of its own - multi-class input is a shipped form of F14 - with a nested class a peer
    /// entity beside its container, not a member of it. Every class but three: one in whose
    /// own members the source hands a query to the framework, which is the code around its
    /// queries; one the source framework names as its own API; and a static class, which
    /// cannot have an instance for any framework to materialize. Each of the three says so
    /// in a record, since a class that yields nothing is exactly where a wrong split would
    /// hide. A source Roslyn does not read without an error is a failure record with a line
    /// and a column, and yields nothing (decision 128); the query pass reads it after this one
    /// and keeps quiet about it - one fact, one record.
    /// </summary>
    /// <param name="source">C# source code with one or more classes, optionally wrapped in a namespace.</param>
    /// <returns>The entity maps the unit declared; empty when it held no class (decision 066).</returns>
    public IReadOnlyCollection<EntityMap> Parse(string source)
    {
        // Before Roslyn, and not because Roslyn is careless: it is the only one of the five
        // grammars with a guard of its own, but that guard reports a diagnostic at 4096 levels
        // and the process still dies below 6000 (decision 092). Its lexer is a loop, so the
        // scan below is safe at any depth; building the tree is what is not. The query pass
        // reads the same text after this one and keeps quiet about it: one fact, one record.
        if (NestingDepthGuard.FirstBeyond(Tracked(source), Limits) is { } tooDeep)
        {
            entityBuilder.Report(new ConversionRecord
            {
                Kind = ConversionRecordKind.Failure,
                Framework = entityBuilder.Descriptor.Framework,
                Artifact = ConversionContentType.CSharp,
                Reason = NestingDepthGuard.Reason(tooDeep, Limits),
            });

            return [];
        }

        // Not translated from what Roslyn wrote in where the text has an error (decision 128):
        // the unit is refused with the line and the column of the first one, and this pass is
        // the one that says so, as it is for the cap above.
        var parsed = CSharpSource.Read(source);

        if (parsed.Reason is { } unreadable)
        {
            entityBuilder.Report(new ConversionRecord
            {
                Kind = ConversionRecordKind.Failure,
                Framework = entityBuilder.Descriptor.Framework,
                Artifact = ConversionContentType.CSharp,
                Reason = unreadable,
            });

            return [];
        }

        // A fragment is read inside the class of its wrapper, which the client never wrote: it
        // is no class of the unit, and positions count from the wrapper's head. A bare method
        // declares no class of its own (decision 111); a method beside the class of its rows -
        // what the EF Core escape path writes - declares that one.
        unit = parsed;

        var root = parsed.Tree!.GetCompilationUnitRoot();

        // An enumeration is no entity, but that its name is one decides how a property typed
        // by it leaves (decision 231).
        foreach (var enumeration in root.DescendantNodes().OfType<EnumDeclarationSyntax>())
        {
            entityBuilder.DeclareEnumeration(enumeration.Identifier.Text);
        }

        var classes = root.DescendantNodes()
            .OfType<ClassDeclarationSyntax>()
            .Where(cls => !IsWrapper(cls))
            .ToList();

        // Asked only where there is a class to ask about: a fragment holding a method alone
        // has nothing the answer could take out.
        var handovers = classes.Count == 0 ? new Dictionary<ClassKey, string?>() : HandoverMembers(source);

        var read = new List<EntityMap>();

        foreach (var cls in classes)
        {
            if (NotAnEntity(cls, handovers) is { } record)
            {
                entityBuilder.Report(record);
                continue;
            }

            // Find-or-create over the pair of namespace and name (decision 094): a class
            // another unit of this conversion already declared - the other half of a partial
            // class, the same file pasted twice - is this entity, not a second one of its
            // name, and what this declaration adds merges into it under decision 017. A
            // nested class is an entity beside its container and carries it in the identity
            // only, because two containers make two types out of one name.
            var entityMap = entityBuilder.DeclareEntity(
                cls.Identifier.Text,
                GetNamespace(cls),
                GetDeclaringType(cls));

            ParseClassAttributes(cls);
            ParseClassHeader(cls);
            ParseProperties(cls);
            ReportFields(cls);
            RememberComputedProperties(cls, entityMap);

            if (!read.Contains(entityMap))
            {
                read.Add(entityMap);
            }
        }

        return read;
    }

    /// <summary>
    /// The places where the source hands a query to its framework (decision 109), as the
    /// wrapper's own query reading finds them - the same search, so that what the query pass
    /// reads as a query the entity pass does not read as an entity, and the other way round
    /// (decision 111). The nodes may come from a tree of their own; only the class around
    /// each and the member it stands in are asked of them. The structure hands nothing over
    /// to anyone, so the base finds none.
    /// </summary>
    protected virtual IEnumerable<SyntaxNode> FindHandovers(string source) => [];

    /// <summary>
    /// Why the class is the source framework's own API rather than an entity - the reason of
    /// the record that says so -, or null where it is not (decision 111). A fact about the
    /// framework, so the structure knows none; EF Core's context and its entity type
    /// configurations are the cases today (decision 132).
    /// </summary>
    protected virtual string? FrameworkApi(ClassDeclarationSyntax classDeclaration) => null;

    /// <summary>A class as the conversion identifies it: namespace, containers and name (decision 094).</summary>
    private readonly record struct ClassKey(string? Namespace, string? DeclaringType, string Name);

    private ClassKey KeyOf(ClassDeclarationSyntax cls)
        => new(GetNamespace(cls), GetDeclaringType(cls), cls.Identifier.Text);

    /// <summary>
    /// The class a fragment was read inside: the one at the top of a wrapped tree. The test is
    /// the place in the tree, not a name, so that it holds for the tree the query reading
    /// searched as well - the same text is a fragment to both passes, and each wraps it in a
    /// class of its own.
    /// </summary>
    private bool IsWrapper(TypeDeclarationSyntax type) => Wrapped && type.Parent is CompilationUnitSyntax;

    /// <summary>
    /// The classes in whose own members a query is handed over, each with the member of its
    /// first handover. Own members: a handover inside a nested class belongs to that class,
    /// and one in a member of a fragment belongs to no class of the unit.
    /// </summary>
    private Dictionary<ClassKey, string?> HandoverMembers(string source)
    {
        var members = new Dictionary<ClassKey, string?>();

        foreach (var node in FindHandovers(source))
        {
            if (node.AncestorsAndSelf().OfType<TypeDeclarationSyntax>().FirstOrDefault() is not ClassDeclarationSyntax cls
                || IsWrapper(cls))
            {
                continue;
            }

            members.TryAdd(KeyOf(cls), MemberOf(node, cls));
        }

        return members;
    }

    private static string? MemberOf(SyntaxNode node, ClassDeclarationSyntax cls)
        => node.AncestorsAndSelf().OfType<MemberDeclarationSyntax>().FirstOrDefault(member => member.Parent == cls) switch
        {
            MethodDeclarationSyntax method => method.Identifier.Text,
            PropertyDeclarationSyntax property => property.Identifier.Text,
            ConstructorDeclarationSyntax => cls.Identifier.Text,
            BaseFieldDeclarationSyntax field => field.Declaration.Variables.FirstOrDefault()?.Identifier.Text,
            _ => null,
        };

    /// <summary>
    /// The record of a class the unit does not read as an entity (decision 111), or null for
    /// an entity. The source framework's own API first, because the record it gets says what
    /// is lost by it; the code around queries next; a class without an instance last. Every
    /// one of them is the unit's statement about a class, so the unit is what it points at,
    /// and no entity is named - there is none.
    /// </summary>
    private ConversionRecord? NotAnEntity(ClassDeclarationSyntax cls, IReadOnlyDictionary<ClassKey, string?> handovers)
    {
        var name = cls.Identifier.Text;

        if (FrameworkApi(cls) is { } api)
        {
            return Record(ConversionRecordKind.Loss, api);
        }

        if (handovers.TryGetValue(KeyOf(cls), out var member))
        {
            var where = member is null ? string.Empty : $" in its member '{member}'";
            return Record(
                ConversionRecordKind.Convention,
                $"The class '{name}' hands a query over to the framework{where}, so it is read as the code around its queries and not as an entity.");
        }

        if (cls.Modifiers.Any(SyntaxKind.StaticKeyword))
        {
            return Record(
                ConversionRecordKind.Convention,
                $"The class '{name}' is static and cannot have an instance for a framework to materialize, so it is not read as an entity.");
        }

        return null;

        ConversionRecord Record(ConversionRecordKind kind, string reason) => new()
        {
            Kind = kind,
            Framework = entityBuilder.Descriptor.Framework,
            Artifact = ConversionContentType.CSharp,
            Reason = reason,
        };
    }

    /// <summary>
    /// The C# text as the shared nesting guard reads it (decision 092): Roslyn's own lexer,
    /// which is a loop, projected onto text and position. Each reading layer writes this for
    /// its own lexer rather than sharing one - a token type is exactly what the five languages
    /// do not have in common, and the number they are measured against is shared instead.
    /// Counting brackets in the raw text would be cheaper and wrong: a parenthesis inside a
    /// string literal is not nesting, and a Dapper unit is C# full of SQL literals.
    /// </summary>
    private static IEnumerable<SourceToken> Tracked(string source)
    {
        var text = SourceText.From(source);

        foreach (var token in SyntaxFactory.ParseTokens(source))
        {
            var position = text.Lines.GetLinePosition(token.SpanStart);
            yield return new SourceToken(token.Text, position.Line + 1, position.Character + 1);
        }
    }

    /// <summary>
    /// Class-level annotations of the source framework. The structure carries none, so the
    /// base reads none and reports every one it meets (decision 048): a framework that
    /// carries no mapping in the class has nothing to make of an annotation there, and
    /// whatever the annotation states is dropped. A framework that maps through annotations
    /// overrides this.
    /// </summary>
    protected virtual void ParseClassAttributes(ClassDeclarationSyntax classDeclaration)
    {
        foreach (var attribute in classDeclaration.AttributeLists.SelectMany(l => l.Attributes))
        {
            ReportUnreadAttribute(classDeclaration, null, attribute);
        }
    }

    /// <summary>
    /// The properties of the class. The default emits the language facts of each property
    /// and nothing else, reporting an annotation on it the way <see cref="ParseClassAttributes"/>
    /// does; a framework that reads annotations or conventions around them overrides the
    /// loop and takes the language facts from <see cref="ReadProperty"/>.
    /// </summary>
    protected virtual void ParseProperties(ClassDeclarationSyntax classDeclaration)
    {
        foreach (var prop in StoredProperties(classDeclaration))
        {
            EmitProperty(ReadProperty(prop));

            foreach (var attribute in prop.AttributeLists.SelectMany(l => l.Attributes))
            {
                ReportUnreadAttribute(classDeclaration, prop.Identifier.Text, attribute);
            }
        }
    }

    /// <summary>
    /// The properties of the class that hold a value, which is what every .NET framework maps:
    /// all but a computed one - a property with no setter whose getter is code
    /// (<c>public bool IsOpen =&gt; ClosedAt is null;</c>, <c>get { return …; }</c>). EF Core,
    /// Dapper and NHibernate have nothing to write into such a property and none of them maps
    /// it; it is behaviour of the class like a method, and like a method the reading leaves it
    /// where it is. A get-only auto-property holds a value and stays.
    /// </summary>
    protected static IEnumerable<PropertyDeclarationSyntax> StoredProperties(ClassDeclarationSyntax classDeclaration)
        => classDeclaration.Members.OfType<PropertyDeclarationSyntax>().Where(property => !IsComputed(property));

    /// <summary>
    /// The computed properties the reading leaves out (<see cref="StoredProperties"/>) are
    /// members the entity remembers it does not carry (decision 230): no framework maps them to
    /// a column, so a query that names one - EF Core evaluates it in the client after the
    /// query - would name a column no table has, and the gate of the query builder refuses it.
    /// A mapping that does map a member of that name keeps it in the model, and the gate
    /// passes it.
    /// </summary>
    private static void RememberComputedProperties(ClassDeclarationSyntax classDeclaration, EntityMap entityMap)
    {
        foreach (var property in classDeclaration.Members.OfType<PropertyDeclarationSyntax>()
            .Where(p => IsComputed(p) && !p.Modifiers.Any(SyntaxKind.StaticKeyword)))
        {
            entityMap.ExcludedMembers.TryAdd(
                property.Identifier.Text,
                "code of the class: it is a computed property without a setter, which no framework maps to a column");
        }
    }

    private static bool IsComputed(PropertyDeclarationSyntax property)
    {
        if (property.ExpressionBody is not null)
        {
            return true;
        }

        var accessors = property.AccessorList?.Accessors ?? default;
        var written = accessors.Any(a => a.IsKind(SyntaxKind.SetAccessorDeclaration) || a.IsKind(SyntaxKind.InitAccessorDeclaration));
        var codedGetter = accessors.Any(a => a.IsKind(SyntaxKind.GetAccessorDeclaration) && (a.Body is not null || a.ExpressionBody is not null));

        return !written && codedGetter;
    }

    /// <summary>
    /// The record of an annotation the structural reading does not read (decision 048):
    /// the source framework carries no mapping in the class, so the annotation is some other
    /// library's statement about the member, and the generated class does not carry it. Where
    /// the framework knows whose annotation it is (<see cref="UnreadAttributeNote"/>), the
    /// record says that instead.
    /// </summary>
    private void ReportUnreadAttribute(ClassDeclarationSyntax classDeclaration, string? property, AttributeSyntax attribute)
    {
        var where = property is null
            ? $"the class '{classDeclaration.Identifier.Text}'"
            : $"the property '{property}'";

        var note = UnreadAttributeNote(attribute);

        entityBuilder.Report(new ConversionRecord
        {
            Kind = ConversionRecordKind.Loss,
            Framework = entityBuilder.Descriptor.Framework,
            Artifact = ConversionContentType.CSharp,
            Entity = classDeclaration.Identifier.Text,
            Property = property,
            Category = note?.Category,
            Reason = $"The annotation [{attribute.Name}] on {where} is not read: "
                + (note?.Why ?? "the source framework carries no mapping in the class, so the reading takes its structure "
                    + "alone and what the annotation states is dropped") + ".",
        });
    }

    /// <summary>
    /// What the source framework knows of an annotation the structural reading drops: the
    /// clause of its record that says why, and the category of the mapping fact the annotation
    /// states - or null where the framework knows nothing particular of it, and the record says
    /// what the structure alone can (decision 048). A framework names here the annotations of a
    /// package over it, which the tool does not read as that framework (decision 133); the
    /// structure knows no package, so the base names none.
    /// </summary>
    protected virtual (string Why, MappingFactCategory? Category)? UnreadAttributeNote(AttributeSyntax attribute) => null;

    /// <summary>
    /// The fields of the class, which the intermediate representation has no place for - it
    /// carries properties only - and which therefore leave the class on the way through
    /// (decision 048). Every framework's reading reports them, with the one sentence the
    /// framework knows beyond the structure: what it would have made of a field
    /// (<see cref="FieldNote"/>). Constants and static fields are not members of an instance
    /// and are not reported.
    /// </summary>
    private void ReportFields(ClassDeclarationSyntax classDeclaration)
    {
        foreach (var field in classDeclaration.Members.OfType<FieldDeclarationSyntax>())
        {
            if (field.Modifiers.Any(SyntaxKind.StaticKeyword) || field.Modifiers.Any(SyntaxKind.ConstKeyword))
            {
                continue;
            }

            foreach (var variable in field.Declaration.Variables)
            {
                var note = FieldNote;

                entityBuilder.Report(new ConversionRecord
                {
                    Kind = ConversionRecordKind.Loss,
                    Framework = entityBuilder.Descriptor.Framework,
                    Artifact = ConversionContentType.CSharp,
                    Entity = classDeclaration.Identifier.Text,
                    Property = variable.Identifier.Text,
                    Reason = $"The field '{variable.Identifier.Text}' of the class '{classDeclaration.Identifier.Text}' is not "
                        + "read: the intermediate representation carries properties only, so the member is not written into "
                        + "the target class." + (string.IsNullOrEmpty(note) ? string.Empty : " " + note),
                });
            }
        }
    }

    /// <summary>
    /// What the source framework would have made of a field of the class, as one sentence
    /// appended to the record of every field the reading drops (<see cref="ReportFields"/>):
    /// whether a column is lost with the member or only the member itself. The structure
    /// knows nothing of it, so the base adds nothing.
    /// </summary>
    protected virtual string FieldNote => string.Empty;

    /// <summary>
    /// Whether the framework maps a hierarchy over an entity class and its base class where
    /// both are entities (decision 230). EF Core does, by convention; NHibernate maps each
    /// class by its own document and says so there, Dapper maps no class.
    /// </summary>
    protected virtual bool MapsHierarchies => false;

    /// <summary>
    /// Where a syntax node stands in the unit, as the builder's reading scopes take it
    /// (decision 125): the node's own span, without the trivia around it, counted in the text
    /// the client sent - the text Roslyn parsed, less the wrapper's head where a fragment was
    /// read inside one (decision 128).
    /// </summary>
    protected TextRange Range(SyntaxNode node) => new(unit.ToClient(node.Span.Start), node.Span.Length);

    /// <summary>
    /// The language facts of one property declaration — the reading every framework shares.
    /// </summary>
    protected static PropertyReading ReadProperty(PropertyDeclarationSyntax prop)
    {
        var name = prop.Identifier.Text;
        var accessTokens = prop.Modifiers
            .Where(m =>
                m.IsKind(SyntaxKind.PublicKeyword) ||
                m.IsKind(SyntaxKind.PrivateKeyword) ||
                m.IsKind(SyntaxKind.InternalKeyword) ||
                m.IsKind(SyntaxKind.ProtectedKeyword))
            .Select(t => t.Text)
            .ToList();

        var otherModifiers = prop.Modifiers
                    .Where(m => !accessTokens.Contains(m.Text))
                    .Select(m => m.Text)
                    .ToList();

        bool hasGetter = prop.ExpressionBody != null
                || prop.AccessorList?.Accessors.Any(a => a.IsKind(SyntaxKind.GetAccessorDeclaration)) == true;

        // The setter the class offers its callers (decision 134). An accessor with an access
        // modifier of its own - private set, protected set - is the setter the class keeps for
        // itself and its framework, the very form the targets write for a property without a
        // setter; read as none, it comes back from every target in the narrowest form that
        // target's framework needs, rather than widened to a public setter. An init accessor
        // offers the write to callers, in an object initializer, and is a setter.
        var offered = prop.AccessorList?.Accessors.FirstOrDefault(a =>
            (a.IsKind(SyntaxKind.SetAccessorDeclaration) || a.IsKind(SyntaxKind.InitAccessorDeclaration))
            && a.Modifiers.Count == 0);

        bool isNullable = prop.Type is NullableTypeSyntax;
        string type = ((prop.Type as NullableTypeSyntax)?.ElementType ?? prop.Type).ToString();

        return new PropertyReading(
            type,
            name,
            string.Join(" ", accessTokens),
            otherModifiers,
            hasGetter,
            HasSetter: offered is not null,
            IsInitOnly: offered?.IsKind(SyntaxKind.InitAccessorDeclaration) == true,
            prop.Initializer?.Value?.ToString(),
            isNullable);
    }

    /// <summary>
    /// Whether the property is an auto-property with a getter alone - no set or init accessor,
    /// with or without a modifier of its own. A computed property never gets here
    /// (<see cref="StoredProperties"/>), so a property without either accessor holds a value
    /// only its constructor assigns, and a framework writes it, if at all, through the backing
    /// field (decision 134).
    /// </summary>
    protected static bool IsGetOnly(PropertyDeclarationSyntax prop)
        => prop.AccessorList is { } accessors
           && !accessors.Accessors.Any(a => a.IsKind(SyntaxKind.SetAccessorDeclaration) || a.IsKind(SyntaxKind.InitAccessorDeclaration));

    /// <summary>
    /// Modifiers the source framework forces onto its mapped members, which the parser
    /// drops on reading (decision 076): the modifier is the framework's requirement, not a
    /// fact about the domain, so it must not travel into the model - and the parser knows
    /// only its own descriptor, which is what keeps the target free of knowing every
    /// source. NHibernate's virtual is the one case today; the base defers none.
    /// </summary>
    protected virtual IReadOnlyCollection<string> DeferredModifiers => [];

    /// <summary>
    /// Writes the language facts of one property into the builder, without the modifiers
    /// the source framework enforces. An init accessor travels as a setter, and its
    /// restriction to initialization, which the model has no place for, is a loss
    /// (decisions 048 and 134).
    /// </summary>
    protected void EmitProperty(PropertyReading reading)
    {
        entityBuilder.AddProperty(
            reading.Type,
            reading.Name,
            reading.AccessModifiers,
            [.. reading.OtherModifiers.Where(m => !DeferredModifiers.Contains(m, StringComparer.Ordinal))],
            hasGetter: reading.HasGetter,
            hasSetter: reading.HasSetter,
            defaultValue: reading.DefaultValue,
            isNullable: reading.IsNullable);

        if (reading.IsInitOnly)
        {
            entityBuilder.Report(new ConversionRecord
            {
                Kind = ConversionRecordKind.Loss,
                Framework = entityBuilder.Descriptor.Framework,
                Artifact = ConversionContentType.CSharp,
                Entity = entityBuilder.EntityMap.Entity.Name,
                Property = reading.Name,
                Reason = $"The init accessor of '{reading.Name}' has no counterpart in the intermediate representation: the "
                    + "property travels with a setter callers may use, and its restriction to object initialization was "
                    + "dropped (decision 134).",
            });
        }
    }

    private static string? GetNamespace(ClassDeclarationSyntax classDeclaration)
    {
        var namespaces = classDeclaration.Ancestors()
            .OfType<BaseNamespaceDeclarationSyntax>()
            .Select(ns => ns.Name.ToString())
            .Reverse()
            .ToList();

        return namespaces.Count == 0 ? null : string.Join(".", namespaces);
    }

    /// <summary>
    /// The classes this one is nested in, outermost first, or null for a top-level one. Half
    /// of what identifies the entity beside the namespace (decision 094), and nothing the
    /// model records: a nested class becomes an entity beside its container. The class a
    /// fragment was wrapped in contains nothing the client declared.
    /// </summary>
    private string? GetDeclaringType(ClassDeclarationSyntax classDeclaration)
    {
        var containers = classDeclaration.Ancestors()
            .OfType<ClassDeclarationSyntax>()
            .Where(cls => !IsWrapper(cls))
            .Select(cls => cls.Identifier.Text)
            .Reverse()
            .ToList();

        return containers.Count == 0 ? null : string.Join(".", containers);
    }

    /// <summary>
    /// The class header. Only the access tokens are handed over, the same filtering
    /// <see cref="ReadProperty"/> does: the builder reads one access modifier, so a joined
    /// "public sealed" would match none of its arms and the class would be recorded as
    /// internal. A class with no access token stays internal, which is what C# means by it.
    /// The remaining modifiers have no home in the model and are not carried.
    ///
    /// The base list has no home in the model either, and that is exactly why it is handed
    /// over: a base type naming another entity of the conversion is a hierarchy the source
    /// maps - EF Core maps one by convention, table per hierarchy - and a fact the model
    /// cannot keep is a loss that says so (decision 048). The judgement waits for the whole
    /// entity set, so the builder collects the claim and reports what it resolves; nothing
    /// here decides what the base type was. What C# does say is handed over with it: the
    /// base class, if there is one, stands first, and every later entry is an interface.
    /// </summary>
    private void ParseClassHeader(ClassDeclarationSyntax classDeclaration)
    {
        var accessModifiers = string.Join(" ", classDeclaration.Modifiers
            .Where(m =>
                m.IsKind(SyntaxKind.PublicKeyword) ||
                m.IsKind(SyntaxKind.PrivateKeyword) ||
                m.IsKind(SyntaxKind.InternalKeyword) ||
                m.IsKind(SyntaxKind.ProtectedKeyword))
            .Select(m => m.Text));

        entityBuilder.AddClassHeader(
            accessModifiers,
            classDeclaration.Identifier.Text
        );

        if (classDeclaration.BaseList is { } baseList)
        {
            for (var i = 0; i < baseList.Types.Count; i++)
            {
                entityBuilder.AddStatedBaseType(
                    baseList.Types[i].Type.ToString(),
                    i == 0 ? StatedBaseTypeKind.ClassOrInterface : StatedBaseTypeKind.Interface,
                    mapsHierarchy: i == 0 && MapsHierarchies);
            }
        }
    }
}

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace LinqParsing;

/// <summary>
/// The variables of a unit that hold a LINQ query, and what the code does with them
/// (decision 109). An <c>IQueryable</c> is not run where it is written but when it is
/// enumerated, and <c>rich.Select(f)</c> is <c>Queryable.Select(rich, f)</c>, a tree that
/// holds the whole tree of <c>rich</c>: code that keeps a query in a variable and continues it
/// in another statement hands the provider one query, composed of both. So a chain whose head
/// is such a variable is read on from the chain the variable holds, as if it were written in
/// one expression - where the text fixes that chain: the variable is assigned once, and what it
/// holds is a query not yet run.
///
/// Which declaration a name means is decided by the scoping rules of C#, not by the name, so
/// the variables are bound through Roslyn's semantic model over the unit alone, with no
/// references: binding a local to its declaration needs no types, there is no framework in it
/// (S1), and it comes out the same on every run (S2). The model is built only when a chain
/// leans on a name the unit itself assigns a value to, which a query that uses no variable of
/// the unit never does.
///
/// The same model says what the unit states about a name a root is written as a member of
/// (decision 114): whether it holds what a run query returned, and what type the unit gives
/// it and the member. It is built for that only where the unit declares the name.
/// </summary>
internal sealed class QueryVariables
{
    /// <summary>
    /// The steps that run a query rather than add to it: materialization, a single row, an
    /// aggregate, a bulk command - EF Core's ExecuteDelete, NHibernate's Delete, and the last call
    /// of NHibernate's builders of one -, and EF Core's Find, which loads one entity by its key
    /// (decision 114). After one of them the variable holds rows or a value, and what the code
    /// does with it is C# over objects in memory, not a query.
    /// </summary>
    private static readonly HashSet<string> Executing = new(StringComparer.Ordinal)
    {
        "ToList", "ToArray", "ToDictionary", "ToHashSet", "ToLookup", "AsEnumerable", "AsAsyncEnumerable",
        "First", "FirstOrDefault", "Single", "SingleOrDefault", "Last", "LastOrDefault", "ElementAt", "ElementAtOrDefault",
        "Count", "LongCount", "Sum", "Average", "Min", "Max", "MinBy", "MaxBy", "Aggregate", "Any", "All", "Contains",
        "Load", "ForEach", "ExecuteDelete", "ExecuteUpdate", "Find",
        "Delete", "Update", "UpdateVersioned", "InsertInto", "Insert",
    };

    private readonly SyntaxNode root;
    private readonly Func<ExpressionSyntax, bool> isQuery;

    /// <summary>Names the unit declares with a value or assigns to; nothing else can hold a query.</summary>
    private readonly HashSet<string> assigned;

    /// <summary>
    /// Names the unit declares at all - a parameter, a local, a field, a property, a pattern
    /// variable. A name it does not declare, the <c>ctx</c> of a fragment, is one it states
    /// nothing about, and the model is not built for it (decision 114).
    /// </summary>
    private readonly HashSet<string> declared;

    /// <summary>
    /// Names of the types the unit declares - a class, a struct, an interface, an enum, a
    /// record. A member of such a name is a member of a type, not a value from the scope
    /// around a query (<see cref="IsDeclaredType"/>).
    /// </summary>
    private readonly HashSet<string> declaredTypes;

    /// <summary>Names that stand at the head of a call, <c>name.Step(…)</c>; nothing else continues a query.</summary>
    private readonly HashSet<string> continued;

    private readonly Dictionary<ISymbol, Variable> described = new(SymbolEqualityComparer.Default);
    private readonly Dictionary<ISymbol, ExpressionSyntax?> followable = new(SymbolEqualityComparer.Default);
    private readonly HashSet<ISymbol> following = new(SymbolEqualityComparer.Default);
    private readonly Dictionary<ISymbol, Composition?> compositions = new(SymbolEqualityComparer.Default);
    private SemanticModel? model;

    /// <param name="root">The unit, after the rewrite of its query expressions (decision 103).</param>
    /// <param name="isQuery">Whether an expression decomposes to a query root, which the parser knows.</param>
    public QueryVariables(SyntaxNode root, Func<ExpressionSyntax, bool> isQuery)
    {
        this.root = root;
        this.isQuery = isQuery;

        assigned =
        [
            .. root.DescendantNodes().OfType<VariableDeclaratorSyntax>()
                .Where(declarator => declarator.Initializer is not null)
                .Select(declarator => declarator.Identifier.Text),
            .. root.DescendantNodes().OfType<AssignmentExpressionSyntax>()
                .Select(assignment => assignment.Left)
                .OfType<IdentifierNameSyntax>()
                .Select(identifier => identifier.Identifier.Text),
        ];

        continued =
        [
            .. root.DescendantNodes().OfType<IdentifierNameSyntax>()
                .Where(identifier => IsContinuation(identifier) || IsJoinedSequence(identifier))
                .Select(identifier => identifier.Identifier.Text),
        ];

        declared =
        [
            .. root.DescendantNodes().Select(node => node switch
            {
                ParameterSyntax parameter => parameter.Identifier.Text,
                VariableDeclaratorSyntax declarator => declarator.Identifier.Text,
                PropertyDeclarationSyntax property => property.Identifier.Text,
                SingleVariableDesignationSyntax designation => designation.Identifier.Text,
                _ => null,
            }).OfType<string>(),
        ];

        declaredTypes =
        [
            .. root.DescendantNodes().OfType<BaseTypeDeclarationSyntax>().Select(type => type.Identifier.Text),
        ];
    }

    /// <summary>
    /// Whether the unit declares a type of this name. The head of a member in operand
    /// position that names a type the unit declares (<c>Constants.MaxId</c>, a constant of an
    /// enum the unit declares) is no value from the enclosing scope, where a name it declares
    /// as a variable or does not declare at all is one (decision 083).
    /// </summary>
    public bool IsDeclaredType(string name) => declaredTypes.Contains(name);

    /// <summary>
    /// What the unit states about the name a root is written as a member of (decision 114):
    /// that it is a local holding what a run query returned, which is objects in memory; the
    /// declared type of the member, where the unit declares both the name's type and the member
    /// on it; and the name of the type the unit gives the name, for the conversion's mapping to
    /// be asked about. Nothing for a name the unit does not declare.
    /// </summary>
    public sealed record NameStatement(bool HoldsLoadedObjects, TypeSyntax? MemberType, string? TypeName)
    {
        public static readonly NameStatement Nothing = new(false, null, null);
    }

    /// <summary>
    /// What the unit states about <paramref name="name"/> and its member
    /// <paramref name="member"/>, bound through the model over the unit alone (decision 114).
    /// A type the unit does not declare comes out of the model as an error type under the name
    /// the declaration gives it, which is all the reading needs of it; a type it declares comes
    /// out with its members, and those of its base classes the unit declares too.
    /// </summary>
    public NameStatement StatementAbout(IdentifierNameSyntax name, string member)
    {
        // Before the model is built: the ctx of a fragment is bound to nothing.
        if (!declared.Contains(name.Identifier.Text))
        {
            return NameStatement.Nothing;
        }

        var info = Model.GetSymbolInfo(name);
        var symbol = info.Symbol ?? (info.CandidateSymbols.Length == 1 ? info.CandidateSymbols[0] : null);

        if (symbol is ILocalSymbol && HoldsLoadedObjects(symbol))
        {
            return new NameStatement(true, null, null);
        }

        var type = symbol switch
        {
            ILocalSymbol local => local.Type,
            IParameterSymbol parameter => parameter.Type,
            IFieldSymbol field => field.Type,
            IPropertySymbol property => property.Type,
            _ => null,
        };

        return type is null
            ? NameStatement.Nothing
            : new NameStatement(
                false,
                DeclaredMemberType(type, member),
                type.Name is { Length: > 0 } typeName && SyntaxFacts.IsValidIdentifier(typeName) ? typeName : null);
    }

    /// <summary>
    /// What the unit states about the entity a name holds (decision 115), for the explicit load
    /// of one of its navigations: the name of the type the unit gives the name, and, for a local
    /// holding what a run query returned, the run query itself, whose root says which entity
    /// was loaded whatever type the unit gives the local. Both null for a name the unit does
    /// not declare.
    /// </summary>
    public (string? TypeName, ExpressionSyntax? LoadedBy) EntityStatementAbout(IdentifierNameSyntax name)
    {
        if (!declared.Contains(name.Identifier.Text))
        {
            return (null, null);
        }

        var info = Model.GetSymbolInfo(name);
        var symbol = info.Symbol ?? (info.CandidateSymbols.Length == 1 ? info.CandidateSymbols[0] : null);

        var loadedBy = symbol is ILocalSymbol ? LoadingQueryOf(symbol) : null;

        var type = symbol switch
        {
            ILocalSymbol local => local.Type,
            IParameterSymbol parameter => parameter.Type,
            IFieldSymbol field => field.Type,
            IPropertySymbol property => property.Type,
            _ => null,
        };

        var typeName = type?.Name is { Length: > 0 } candidate && SyntaxFacts.IsValidIdentifier(candidate) ? candidate : null;
        return (typeName, loadedBy);
    }

    /// <summary>
    /// A local assigned once whose value ends in a step that runs a query, awaited or not: it
    /// holds what the query returned, objects in memory, whatever the query ran over.
    /// </summary>
    private bool HoldsLoadedObjects(ISymbol symbol) => LoadingQueryOf(symbol) is not null;

    /// <summary>
    /// The run query a local assigned once holds the result of, with the await and its
    /// configuration left behind; null where the local holds anything else.
    /// </summary>
    private ExpressionSyntax? LoadingQueryOf(ISymbol symbol)
    {
        var variable = Describe(symbol);

        if (variable.Writes.Count != 1 || variable.Writes[0] is not { } written)
        {
            return null;
        }

        var value = Stripped(written);
        if (value is AwaitExpressionSyntax awaited)
        {
            value = Stripped(awaited.Expression);
        }

        // await ctx.Orders.FirstAsync().ConfigureAwait(false) - the configuration of the await is no step of the query.
        if (value is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Name.Identifier.Text: "ConfigureAwait", Expression: var configured } })
        {
            value = Stripped(configured);
        }

        return value is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax member }
               && Executing.Contains(WithoutAsync(member.Name.Identifier.Text))
            ? value
            : null;
    }

    /// <summary>
    /// The type the unit declares the member with, looked up in the type and in its base
    /// classes as far as the unit declares them; null where the unit does not declare the type
    /// or the member - an error type has no members, and one inherited from a base outside the
    /// unit is not stated.
    /// </summary>
    private static TypeSyntax? DeclaredMemberType(ITypeSymbol type, string member)
    {
        for (var current = type as INamedTypeSymbol; current is { DeclaringSyntaxReferences.Length: > 0 }; current = current.BaseType)
        {
            foreach (var candidate in current.GetMembers(member))
            {
                foreach (var reference in candidate.DeclaringSyntaxReferences)
                {
                    switch (reference.GetSyntax())
                    {
                        case PropertyDeclarationSyntax property:
                            return property.Type;
                        case VariableDeclaratorSyntax { Parent: VariableDeclarationSyntax declaration }:
                            return declaration.Type;
                        case ParameterSyntax { Type: { } parameterType }:
                            return parameterType;
                    }
                }
            }
        }

        return null;
    }

    /// <summary>What kind of name a declaration makes, as far as the reading of a query asks it.</summary>
    public enum Holder
    {
        /// <summary>A parameter, whose value the caller supplies.</summary>
        Parameter,

        /// <summary>A local, whose values the member that declares it writes.</summary>
        Local,

        /// <summary>A field, whose values the unit may write anywhere.</summary>
        Field,

        /// <summary>A property, whose value its accessor gives.</summary>
        Property,
    }

    /// <summary>
    /// What the unit declares a name as: the kind of the name, the type its declaration states
    /// (null where it states none, a lambda parameter without a type), and the values the unit
    /// writes to a local or a field, one null for each write whose value the text does not state.
    /// </summary>
    public sealed record Declaration(Holder Holder, TypeSyntax? Type, IReadOnlyList<ExpressionSyntax?> Writes);

    /// <summary>
    /// What the unit declares the name a chain starts at as (decision 114): a name written bare,
    /// or a member of the own instance written through <c>this</c>, bound through the model over
    /// the unit alone. Null for a name the unit does not declare, and for anything else.
    /// </summary>
    public Declaration? DeclarationOf(ExpressionSyntax name)
    {
        var (written, bound) = name switch
        {
            IdentifierNameSyntax identifier => (identifier.Identifier.Text, (ExpressionSyntax)identifier),
            MemberAccessExpressionSyntax { Expression: ThisExpressionSyntax, Name: IdentifierNameSyntax own } access => (own.Identifier.Text, access),
            _ => ((string?)null, (ExpressionSyntax?)null),
        };

        // Before the model is built: the ctx of a fragment is bound to nothing.
        if (written is null || !declared.Contains(written))
        {
            return null;
        }

        var info = Model.GetSymbolInfo(bound!);
        var symbol = info.Symbol ?? (info.CandidateSymbols.Length == 1 ? info.CandidateSymbols[0] : null);
        var declaration = symbol?.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax();

        return (symbol, declaration) switch
        {
            (IParameterSymbol, ParameterSyntax parameter) => new Declaration(Holder.Parameter, parameter.Type, []),
            (ILocalSymbol, VariableDeclaratorSyntax { Parent: VariableDeclarationSyntax local }) => new Declaration(Holder.Local, local.Type, Describe(symbol).Writes),
            (IFieldSymbol, VariableDeclaratorSyntax { Parent: VariableDeclarationSyntax field }) => new Declaration(Holder.Field, field.Type, Describe(symbol).Writes),
            (IPropertySymbol, PropertyDeclarationSyntax property) => new Declaration(Holder.Property, property.Type, []),
            _ => null,
        };
    }

    /// <summary>How a chain's value is kept, as far as it decides whether the chain is a query of its own.</summary>
    public enum StorageKind
    {
        /// <summary>Not kept in a variable the code continues: the chain is a query of its own.</summary>
        None,

        /// <summary>Kept in a variable assigned once and only ever continued: the chain is part of the queries that continue it.</summary>
        Prefix,

        /// <summary>Kept in a variable the code continues, whose value the text does not fix: a query composed at run time.</summary>
        RunTime,
    }

    /// <summary>
    /// The chain the variable at the head of a chain holds, when the text fixes it: a variable
    /// assigned once, whose value is a query not yet run. Casts and parentheses around the
    /// value are no part of the query and are left behind.
    /// </summary>
    public bool TryFollow(IdentifierNameSyntax head, out ExpressionSyntax? held)
        => TryFollow(head, out held, out _);

    /// <summary>
    /// The chain the variable at the head of a chain holds where it is read, with the condition
    /// over which that value was written (decision 241): a variable assigned once holds its one
    /// value, without a condition; a variable the code composes a query in holds, at each read,
    /// the write before it - the continuation that assigned it last, under the condition of the
    /// <c>if</c> it stands in, and at the head of that continuation the write before, down to
    /// the value the variable was declared with.
    /// </summary>
    public bool TryFollow(IdentifierNameSyntax head, out ExpressionSyntax? held, out ExpressionSyntax? guard)
    {
        held = guard = null;

        if (!assigned.Contains(head.Identifier.Text) || SymbolOf(head) is not { } symbol)
        {
            return false;
        }

        if (FollowableValue(symbol) is null)
        {
            return false;
        }

        if (CompositionOf(symbol) is { } composition)
        {
            (held, guard) = composition.Writes.Last(write => write.Value.Span.End <= head.SpanStart);
            return true;
        }

        held = FollowableValue(symbol);
        return held is not null;
    }

    /// <summary>
    /// The query a local is composed into, where the text fixes it for every run but for
    /// conditions over values (decision 241): the local is declared with a query not yet run,
    /// in a block, and every later write is a statement of that block, in order, that assigns
    /// the local a continuation of itself - <c>q = q.Where(…)</c> -, either as it stands or as
    /// the one statement of an <c>if</c> without an <c>else</c>; a continuation under an
    /// <c>if</c> only filters, since a filter is the one step whose absence a condition can
    /// stand for. Every other read comes after the last write and continues the local. The
    /// provider then gets one of a family of trees that differ only in which filters they
    /// carry, and each filter is the condition "its <c>if</c> does not hold, or the predicate
    /// does". Null for a local written in any other way.
    /// </summary>
    private Composition? CompositionOf(ISymbol symbol)
    {
        if (compositions.TryGetValue(symbol, out var known))
        {
            return known;
        }

        compositions[symbol] = null;
        var variable = Describe(symbol);

        if (symbol is not ILocalSymbol
            || variable.Writes.Count < 2
            || variable.Writes.Any(write => write is null)
            || symbol.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax()
                is not VariableDeclaratorSyntax
                {
                    Initializer.Value: { } declared,
                    Parent: VariableDeclarationSyntax { Parent: LocalDeclarationStatementSyntax { Parent: BlockSyntax block } declaration },
                }
            || variable.Writes[0] != declared
            || IsExecuted(Stripped(declared)))
        {
            return null;
        }

        var writes = new List<(ExpressionSyntax Value, ExpressionSyntax? Guard)> { (Stripped(declared), null) };
        var heads = new HashSet<IdentifierNameSyntax>();
        var end = declaration.Span.End;

        foreach (var written in variable.Writes.Skip(1))
        {
            if (written!.Parent is not AssignmentExpressionSyntax { Parent: ExpressionStatementSyntax statement })
            {
                return null;
            }

            SyntaxNode placed = statement;
            ExpressionSyntax? guard = null;

            if (placed.Parent is BlockSyntax { Statements.Count: 1, Parent: IfStatementSyntax } braces)
            {
                placed = braces;
            }

            if (placed.Parent is IfStatementSyntax { Else: null } conditional && conditional.Statement == placed)
            {
                guard = conditional.Condition;
                placed = conditional;
            }

            if (placed.Parent != block || placed.SpanStart < end)
            {
                return null;
            }

            end = placed.Span.End;

            var value = Stripped(written);
            if (IsExecuted(value))
            {
                return null;
            }

            var current = value;
            while (current is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax member } call)
            {
                if (guard is not null && (member.Name.Identifier.Text != "Where" || call.ArgumentList.Arguments.Count != 1))
                {
                    return null;
                }

                current = Stripped(member.Expression);
            }

            if (current == value
                || current is not IdentifierNameSyntax head
                || !SymbolEqualityComparer.Default.Equals(SymbolOf(head), symbol))
            {
                return null;
            }

            heads.Add(head);
            writes.Add((value, guard));
        }

        if (variable.Reads.Any(read => !heads.Contains(read) && (read.SpanStart < end || !block.Span.Contains(read.Span) || !IsContinuation(read))))
        {
            return null;
        }

        // Whether the value the local was declared with is a query is asked last and guarded
        // as a single value is: deciding it decomposes the value.
        if (!following.Add(symbol))
        {
            return null;
        }

        try
        {
            return compositions[symbol] = isQuery(writes[0].Value) ? new Composition(writes) : null;
        }
        finally
        {
            following.Remove(symbol);
        }
    }

    /// <summary>
    /// Whether a chain that decomposes to a query root is a query of its own (decision 109). It
    /// is not when the code keeps it in a variable assigned once and does nothing with the
    /// variable but continue it: the queries are the continuations, and the chain is their
    /// beginning. It is refused when the code continues a variable whose value is assigned more
    /// than once or chosen by a condition, since which query reaches the provider is then
    /// decided at run time. In every other case - kept nowhere, run already, returned,
    /// enumerated, passed on - it is a query of its own.
    ///
    /// A chain that starts at a name the unit declares as a query of its own rather than at a
    /// root (<paramref name="rooted"/> false) is no query the variable could be followed to; kept
    /// in a variable assigned once, it is the beginning of the continuations all the same.
    /// </summary>
    public (StorageKind Kind, string? Variable) StorageOf(ExpressionSyntax chain, bool rooted = true)
    {
        if (IsExecuted(chain) || ContinuedVariableOf(chain, out var direct) is not { } symbol)
        {
            return (StorageKind.None, null);
        }

        var variable = Describe(symbol);
        var continuations = variable.Reads.Count(read => IsContinuation(read) || IsJoinedSequence(read));

        if (continuations == 0)
        {
            return (StorageKind.None, null);
        }

        if (direct && (rooted ? FollowableValue(symbol) is not null : variable.Writes is [not null]))
        {
            return continuations == variable.Reads.Count ? (StorageKind.Prefix, symbol.Name) : (StorageKind.None, null);
        }

        return (StorageKind.RunTime, symbol.Name);
    }

    /// <summary>
    /// The reads that continue the variable a value is kept in - <c>name.Step(…)</c>, or the
    /// inner sequence of a join -; none where the value is kept in no variable the code
    /// continues.
    /// </summary>
    public IReadOnlyList<IdentifierNameSyntax> ContinuationsOf(ExpressionSyntax value)
        => ContinuedVariableOf(value, out _) is { } symbol
            ? [.. Describe(symbol).Reads.Where(read => IsContinuation(read) || IsJoinedSequence(read))]
            : [];

    /// <summary>
    /// The values the unit gives the local or field a name is bound to - its initializer and
    /// every simple assignment -, whose value the text states; none for a name the unit assigns
    /// nothing.
    /// </summary>
    public IReadOnlyList<ExpressionSyntax> WritesOf(IdentifierNameSyntax name)
        => assigned.Contains(name.Identifier.Text) && SymbolOf(name) is { } symbol
            ? [.. Describe(symbol).Writes.OfType<ExpressionSyntax>()]
            : [];

    /// <summary>
    /// The types the methods and constructors the unit declares, which a call could bind to,
    /// give the parameter an argument stands for, matched by name or by position, a params
    /// array taking the rest; empty where the unit declares no such callee. Without references
    /// overload resolution never succeeds - not even int is known -, so the model's candidates
    /// are what it has, every one of them; a candidate with no parameter for the argument is
    /// not one the call could bind to.
    /// </summary>
    public IReadOnlyList<TypeSyntax?> ParameterTypesOf(ArgumentSyntax argument)
    {
        if (argument.Parent is not ArgumentListSyntax { Parent: ExpressionSyntax call } list)
        {
            return [];
        }

        var info = Model.GetSymbolInfo(call);
        IEnumerable<IMethodSymbol> candidates = info.Symbol is IMethodSymbol bound ? [bound] : info.CandidateSymbols.OfType<IMethodSymbol>();
        var index = list.Arguments.IndexOf(argument);
        var types = new List<TypeSyntax?>();

        foreach (var method in candidates)
        {
            var parameter = argument.NameColon is { } named
                ? method.Parameters.FirstOrDefault(p => p.Name == named.Name.Identifier.ValueText)
                : index < method.Parameters.Length
                    ? method.Parameters[index]
                    : method.Parameters.LastOrDefault(p => p.IsParams);

            if (parameter is not null)
            {
                types.Add(parameter.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax() is ParameterSyntax { Type: { } type } ? type : null);
            }
        }

        return types;
    }

    /// <summary>
    /// The reads of the local or field a value is kept in, whatever the code does with them;
    /// none where the value is kept in no variable.
    /// </summary>
    public IReadOnlyList<IdentifierNameSyntax> ReadsOf(ExpressionSyntax value)
        => VariableOf(value, out _, continuedOnly: false) is { } symbol ? Describe(symbol).Reads : [];

    private ISymbol? ContinuedVariableOf(ExpressionSyntax value, out bool direct)
        => VariableOf(value, out direct, continuedOnly: true);

    /// <summary>
    /// The variable a value is kept in - the declarator it initializes, or the name a simple
    /// assignment writes it to, past parentheses, casts and <c>as</c> -, with
    /// <paramref name="continuedOnly"/> only where the code continues that name somewhere; null
    /// otherwise. <paramref name="direct"/> is false where the value reaches the variable as a
    /// branch of <c>?:</c> or an operand of <c>??</c>.
    /// </summary>
    private ISymbol? VariableOf(ExpressionSyntax value, out bool direct, bool continuedOnly)
    {
        SyntaxNode node = value;
        direct = true;

        while (true)
        {
            switch (node.Parent)
            {
                case ParenthesizedExpressionSyntax or CastExpressionSyntax:
                case BinaryExpressionSyntax asExpression when asExpression.IsKind(SyntaxKind.AsExpression) && asExpression.Left == node:
                    node = node.Parent;
                    continue;

                case BinaryExpressionSyntax coalesce when coalesce.IsKind(SyntaxKind.CoalesceExpression):
                case ConditionalExpressionSyntax conditional when conditional.Condition != node:
                    direct = false;
                    node = node.Parent;
                    continue;
            }

            break;
        }

        var name = node.Parent switch
        {
            EqualsValueClauseSyntax { Parent: VariableDeclaratorSyntax declarator } => declarator.Identifier.Text,
            AssignmentExpressionSyntax { Left: IdentifierNameSyntax left } assignment
                when assignment.IsKind(SyntaxKind.SimpleAssignmentExpression) && assignment.Right == node => left.Identifier.Text,
            _ => null,
        };

        // Before the model is built: a name nothing continues keeps no query that goes on, and
        // one the unit never assigns keeps nothing at all.
        if (name is null || !(continuedOnly ? continued : assigned).Contains(name))
        {
            return null;
        }

        return node.Parent switch
        {
            EqualsValueClauseSyntax { Parent: VariableDeclaratorSyntax declarator } => SymbolOf(declarator),
            AssignmentExpressionSyntax { Left: IdentifierNameSyntax left } => SymbolOf(left),
            _ => null,
        };
    }

    /// <summary>Whether the expression runs its query: it ends in a step that does, or it is awaited.</summary>
    public static bool IsExecuted(ExpressionSyntax value) => Stripped(value) switch
    {
        AwaitExpressionSyntax => true,
        InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax member } =>
            Executing.Contains(WithoutAsync(member.Name.Identifier.Text)),
        _ => false,
    };

    /// <summary>The identifier stands at the head of a call: <c>name.Step(…)</c>.</summary>
    private static bool IsContinuation(IdentifierNameSyntax identifier)
        => identifier.Parent is MemberAccessExpressionSyntax member
           && member.Expression == identifier
           && member.Parent is InvocationExpressionSyntax invocation
           && invocation.Expression == member;

    /// <summary>
    /// The identifier is the inner sequence of a join: <c>q.Join(name, …)</c>. The query it
    /// holds is read into the query that joins it, as an intermediate result named after the
    /// variable (decision 112), so a variable read only so - or so and by continuation - holds
    /// the beginning of that query, not a query of its own.
    /// </summary>
    private static bool IsJoinedSequence(IdentifierNameSyntax identifier)
        => identifier.Parent is ArgumentSyntax argument
           && argument.Parent is ArgumentListSyntax list
           && list.Arguments.IndexOf(argument) == 0
           && list.Parent is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Name.Identifier.Text: "Join" or "LeftJoin" or "RightJoin" } };

    private static string WithoutAsync(string method)
        => method.Length > 5 && method.EndsWith("Async", StringComparison.Ordinal) ? method[..^5] : method;

    private static ExpressionSyntax Stripped(ExpressionSyntax expression)
    {
        while (true)
        {
            switch (expression)
            {
                case ParenthesizedExpressionSyntax parenthesized:
                    expression = parenthesized.Expression;
                    continue;
                case CastExpressionSyntax cast:
                    expression = cast.Expression;
                    continue;
                case BinaryExpressionSyntax asExpression when asExpression.IsKind(SyntaxKind.AsExpression):
                    expression = asExpression.Left;
                    continue;
                default:
                    return expression;
            }
        }
    }

    /// <summary>
    /// The value of a variable assigned once, when that value is a query not yet run; null
    /// otherwise. A variable met again while its own value is being followed is a cycle the
    /// compiler would reject, and it follows nothing.
    ///
    /// Whether the value is a query is decided once per variable and kept: deciding it
    /// decomposes the value, which follows the variable at its own head in turn, and the chain
    /// that asked then walks the same value on - a chain of variables each continuing the one
    /// before (<c>var c2 = c1.Where(…)</c>) would otherwise be walked below every link again,
    /// doubling the reading with each link (S3).
    /// </summary>
    private ExpressionSyntax? FollowableValue(ISymbol symbol)
    {
        if (followable.TryGetValue(symbol, out var known))
        {
            return known;
        }

        var variable = Describe(symbol);

        if (variable.Writes.Count != 1 || variable.Writes[0] is not { } written)
        {
            // A local the code composes a query in holds the value it was declared with
            // under the continuations (decision 241).
            return followable[symbol] = CompositionOf(symbol)?.Writes[0].Value;
        }

        var value = Stripped(written);

        if (IsExecuted(value))
        {
            return followable[symbol] = null;
        }

        // Inside the cycle the answer is not kept: it is what the cycle makes of it, not what
        // the variable holds.
        if (!following.Add(symbol))
        {
            return null;
        }

        try
        {
            return followable[symbol] = isQuery(value) ? value : null;
        }
        finally
        {
            following.Remove(symbol);
        }
    }

    /// <summary>
    /// Every write and every read of a variable in the unit. A write whose value the text does
    /// not state - a compound assignment, an increment, a ref or out argument - counts as a
    /// write without a value, so the variable is never taken for one assigned once. A local is
    /// looked for only in the member that declares it, the one place C# lets it be named: a
    /// unit whose methods each keep a local of the same name would otherwise bind every one of
    /// them for every one.
    /// </summary>
    private Variable Describe(ISymbol symbol)
    {
        if (described.TryGetValue(symbol, out var known))
        {
            return known;
        }

        var writes = new List<ExpressionSyntax?>();
        var reads = new List<IdentifierNameSyntax>();
        var scope = root;

        foreach (var reference in symbol.DeclaringSyntaxReferences)
        {
            var declaration = reference.GetSyntax();

            if (declaration is VariableDeclaratorSyntax { Initializer: { } initializer })
            {
                writes.Add(initializer.Value);
            }

            if (symbol is ILocalSymbol)
            {
                scope = declaration.Ancestors().FirstOrDefault(ancestor => ancestor is MemberDeclarationSyntax
                    and not (GlobalStatementSyntax or BaseTypeDeclarationSyntax or BaseNamespaceDeclarationSyntax)) ?? root;
            }
        }

        foreach (var identifier in scope.DescendantNodes().OfType<IdentifierNameSyntax>())
        {
            if (identifier.Identifier.Text != symbol.Name
                || !SymbolEqualityComparer.Default.Equals(SymbolOf(identifier), symbol))
            {
                continue;
            }

            switch (identifier.Parent)
            {
                case AssignmentExpressionSyntax assignment when assignment.Left == identifier:
                    writes.Add(assignment.IsKind(SyntaxKind.SimpleAssignmentExpression) ? assignment.Right : null);
                    break;

                case PrefixUnaryExpressionSyntax unary when unary.IsKind(SyntaxKind.PreIncrementExpression) || unary.IsKind(SyntaxKind.PreDecrementExpression):
                case PostfixUnaryExpressionSyntax:
                    writes.Add(null);
                    break;

                case ArgumentSyntax argument when argument.RefKindKeyword.IsKind(SyntaxKind.RefKeyword) || argument.RefKindKeyword.IsKind(SyntaxKind.OutKeyword):
                    writes.Add(null);
                    break;

                default:
                    reads.Add(identifier);
                    break;
            }
        }

        var variable = new Variable(writes, reads);
        described[symbol] = variable;
        return variable;
    }

    private SemanticModel Model => model ??= CSharpCompilation
        .Create("Snippet", [root.SyntaxTree])
        .GetSemanticModel(root.SyntaxTree);

    /// <summary>
    /// A local or a field - the latter is what a statement pasted outside any method parses
    /// as, being a member of the class the unit is wrapped in. A name bound to anything else
    /// holds nothing the unit assigned.
    /// </summary>
    private ISymbol? SymbolOf(IdentifierNameSyntax identifier)
    {
        var info = Model.GetSymbolInfo(identifier);
        var symbol = info.Symbol ?? (info.CandidateSymbols.Length == 1 ? info.CandidateSymbols[0] : null);
        return symbol is ILocalSymbol or IFieldSymbol ? symbol : null;
    }

    private ISymbol? SymbolOf(VariableDeclaratorSyntax declarator)
        => Model.GetDeclaredSymbol(declarator) is { } symbol and (ILocalSymbol or IFieldSymbol) ? symbol : null;

    private sealed record Variable(IReadOnlyList<ExpressionSyntax?> Writes, IReadOnlyList<IdentifierNameSyntax> Reads);

    /// <summary>The writes of a local a query is composed in, in their order, each with the condition of the <c>if</c> it stands under, or none.</summary>
    private sealed record Composition(IReadOnlyList<(ExpressionSyntax Value, ExpressionSyntax? Guard)> Writes);
}

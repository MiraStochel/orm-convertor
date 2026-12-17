using System.Globalization;
using System.Text;
using AbstractWrappers;
using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using Common.Naming;
using Common.Reading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Model;
using Model.AbstractRepresentation;
using Model.AbstractRepresentation.Enums;
using Model.QueryInstructions;
using Model.QueryInstructions.Conditions;
using Model.QueryInstructions.Enums;

namespace LinqParsing;

/// <summary>
/// Reads a LINQ query written in C# into the query IR (decision 026). Everything here is a
/// property of <c>System.Linq</c> rather than of any ORM: the same Where, Join, Select,
/// OrderBy and GroupBy mean the same thing under either provider. What differs between
/// frameworks is how the chain starts, and that is the one thing a subclass supplies.
///
/// The chain is decomposed explicitly, head to tail, the way the paper's Algorithm 2
/// describes. An earlier version rode on the visit order of a syntax walker, which made the
/// head-to-tail order accidental and turned "a Where directly after a GroupBy is a HAVING"
/// into a special case that had to look back up the tree.
/// </summary>
public abstract class LinqQueryParser(Func<AbstractQueryBuilder> queryBuilders) : IQueryParser
{
    /// <summary>
    /// The builder of the query being read. Assigned at the start of every Parse from the
    /// factory the orchestration supplied: one query, one fresh builder (decision 081). The
    /// parser may not make one itself - a builder belongs to the target framework and this
    /// parser to the source (S1) - and it is never touched outside a Parse call.
    /// </summary>
    protected AbstractQueryBuilder queryBuilder = default!;

    private IReadOnlyList<EntityMap>? entityMaps;

    /// <summary>The mapping of the conversion the unit being read belongs to, for a reader a subclass composes (decision 113).</summary>
    protected IReadOnlyList<EntityMap>? EntityMaps => entityMaps;

    /// <summary>
    /// The variables of the unit being read that hold a query (decision 109). Assigned at the
    /// start of every Parse; empty until then, so a chain decomposed outside a Parse follows
    /// nothing.
    /// </summary>
    private QueryVariables variables = new(SyntaxFactory.CompilationUnit(), _ => false);

    /// <summary>The chains the variables on the way of the query being read held.</summary>
    private readonly List<ExpressionSyntax> followed = [];

    /// <summary>
    /// The names the unit declares with the provider's source type - a parameter, a local, a
    /// field or a property declared <c>DbSet&lt;Order&gt;</c> -, the only names a chain may start
    /// at as the set itself (<see cref="DeclaredSet"/>). Taken from the syntax with the
    /// variables, so that a unit declaring none never builds the model for them.
    /// </summary>
    private HashSet<string> declaredSets = [];

    /// <summary>Those of <see cref="declaredSets"/> whose type argument is a type parameter in scope (<see cref="TypeParameterOf"/>).</summary>
    private HashSet<string> genericSets = [];

    /// <summary>The roots met while the query was read whose entity is a type parameter (<see cref="TypeParameterOf"/>).</summary>
    private readonly List<ExpressionSyntax> genericRoots = [];

    /// <summary>The names of the enclosing scope the query being read takes as its parameters, bare or as the head of a member.</summary>
    private readonly List<IdentifierNameSyntax> capturedNames = [];

    private string sourceAlias = "t";

    /// <summary>
    /// The grouping keys recorded in the scope being read, which is what <c>g.Key</c> names
    /// on the LINQ side - and exactly what the EF Core builder writes for a projection of
    /// that key. Without reading it back the round trip broke in the middle: <c>g.Key</c>
    /// went into the representation as a column <c>Key</c> of a table <c>g</c>, so every
    /// target wrote a column nobody declared and the SQL did not even parse. Saved and
    /// restored around a nested chain, because each scope groups on its own.
    /// </summary>
    private List<GroupingKey> groupingKeys = [];

    /// <summary>
    /// One key of the grouping of a scope, under the name the key object gives it: for
    /// <c>GroupBy(c =&gt; new { N = c.CustomerName })</c> the key is the column CustomerName
    /// and the name is N, which is what <c>g.Key.N</c> then says. Since decision 113 the key
    /// may be an expression - <c>GroupBy(m =&gt; m.CreationDate.Year)</c> - and <c>g.Key</c>
    /// reads back to that expression, so the model carries the value in the projection as a
    /// T-SQL source carries it.
    /// </summary>
    private readonly record struct GroupingKey(QueryOperand Key, string Name);

    /// <summary>
    /// What the elements of the scope's groups are, when the GroupBy has an element selector
    /// (decision 103: <c>group c by p.Id</c> after a join rewrites to
    /// <c>GroupBy(x =&gt; x.p.Id, x =&gt; x.c)</c>); null when they are the rows the scope ranges
    /// over. Saved and restored with the grouping keys.
    /// </summary>
    private GroupElement? groupElement;

    /// <summary>
    /// The elements of a group under an element selector: one side of a joined row, under its
    /// alias - carried exactly, a lambda over the elements then ranges over that side -; a
    /// value of the row - what an aggregate without an argument ranges over -; or neither,
    /// when the selector is no shape the representation carries. Written is the selector as
    /// the source has it, for the record that refuses a step over such elements.
    /// </summary>
    private sealed record GroupElement(string Written, string? Alias = null, QueryOperand? Value = null);

    /// <summary>
    /// The shape of the row the lambdas of a scope range over. Before a join it is the one
    /// entity row of the source. The result selector of a join says what the joined row
    /// carries from there on - <c>(ol, o) =&gt; new { ol, o }</c> makes a row whose members
    /// ol and o are the two entity rows, and a further join flattens or nests it as its own
    /// selector says - and the steps after the join reach a column through those members
    /// (<c>x.o.PlacedAt</c>). The parser has to know them to say which table such a column
    /// belongs to: until it did, the selector was not read at all, the middle member was
    /// skipped and the column was qualified by the source, so a projection written in the
    /// selector came out as every column of both tables without a record (decision 048)
    /// and a filter on the joined table was refused as unreadable.
    /// </summary>
    private abstract record RowShape;

    /// <summary>
    /// The row of one table, under the alias its clause declared, with the mapping behind
    /// it when the conversion holds one - a navigation written from the row is matched to
    /// a relation of that mapping (decision 101). <paramref name="Optional"/> says the row
    /// may be absent from a result row - the right side of a left join, the left side of a
    /// right one, either side of a full one -, so that a reference crossed from it joins left
    /// whatever its foreign key says (decision 151).
    /// </summary>
    private sealed record EntityRow(string Alias, EntityMap? Map = null, bool Optional = false) : RowShape;

    /// <summary>The same shape with every row of an entity in it optional: what the rows already in scope become under a right or full join, which may leave them out of a result row.</summary>
    private static RowShape MadeOptional(RowShape shape) => shape switch
    {
        EntityRow entity => entity with { Optional = true },
        JoinedRow joined => new JoinedRow(joined.Members.ToDictionary(member => member.Key, member => MadeOptional(member.Value), StringComparer.Ordinal)),
        _ => shape,
    };

    /// <summary>The row a result selector composed, member by member, under the names it gave them.</summary>
    private sealed record JoinedRow(IReadOnlyDictionary<string, RowShape> Members) : RowShape;

    /// <summary>
    /// Resolves a member path to the row it ends on or to the column it names, from wherever
    /// the caller knows the path starts: the parameters of a result selector, or the row of
    /// the scope for a lambda whose parameter is not tracked.
    /// </summary>
    private delegate bool Resolve(ExpressionSyntax expression, out RowShape? endsOnRow, out (string Alias, string Column)? endsOnColumn);

    /// <summary>
    /// The row of the scope being read, and the rows of the scopes around it, innermost
    /// last - a nested chain reaches the joined row of the chain it sits in the way it
    /// reaches the outer alias (decision 061). Saved and restored around a nested chain
    /// like the grouping keys.
    /// </summary>
    private RowShape row = new EntityRow("t");
    private readonly List<RowShape> enclosingRows = [];

    /// <summary>
    /// The implicit joins a path through a reference has brought into the body being read
    /// (decision 148), by the alias and navigation crossed (<c>o.Customer</c>), each with the
    /// row of the joined entity, so that every path over the same reference in the same body
    /// shares one join. One registry per body: saved and restored around a nested chain and
    /// around the body of a definition like the row.
    /// </summary>
    private Dictionary<string, EntityRow> implicitJoins = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// The construct that sank the condition being read, when the parser can name it - a
    /// value from the enclosing scope, which is what a parameter looks like in LINQ - so
    /// that the clause's refusal says what the caller would have to change (F11). The
    /// category overrides the clause's own only for a parameter, which has a category of
    /// its own (decision 070).
    /// </summary>
    private (string What, QueryFeature? Category)? unread;

    /// <summary>
    /// The values the null guards whose else is being read test (<see cref="ReadNullGuarded"/>),
    /// innermost last: a value a guard tests holds no NULL in its else, so a concatenation
    /// there takes it as it stands (<see cref="AsConcatenated"/>).
    /// </summary>
    private readonly List<List<QueryOperand>> guardedValues = [];

    /// <summary>
    /// The limits this parser reads its input under (decision 092). The orchestration sets
    /// them on every parser it creates; one constructed by hand - in a test - runs under the
    /// default, which is the cap the application uses unless its operator moved it.
    /// </summary>
    public ParseLimits Limits { get; set; } = ParseLimits.Default;

    public bool CanParse(ConversionContentType contentType)
        => contentType == ConversionContentType.CSharp;

    /// <summary>
    /// The content type is not consulted here: C# is the only language this parser claims
    /// (see CanParse), so there is nothing to branch on. It is in the signature because the
    /// unit declares its language and a parser reading two of them - the Dapper one, with
    /// SQL bare beside SQL wrapped in C# - has to be told which (decision 047).
    ///
    /// A unit carries a query for every chain over a query root in it, not for the first one
    /// alone (decision 109), each read into a builder of its own, so a chain the reading
    /// refuses refuses itself alone. Queries of one unit are numbered by the position of their
    /// chain in the text, since a chain names nothing.
    ///
    /// The unit is a whole C# file or a fragment of one (decision 111), and the entity pass
    /// reads the same text for its classes. A unit with no chain in it is therefore no error -
    /// a file holding an entity alone is an ordinary input - and yields no query; whether the
    /// unit yielded anything at all is asked of both passes together (decision 081). A text
    /// nested beyond the cap or one that does not read without an error (decision 128) yields
    /// nothing here either, and says nothing: the entity pass, which read the same text first,
    /// has reported it.
    /// </summary>
    public IReadOnlyCollection<AbstractQueryBuilder> Parse(ConversionContentType contentType, string source, IReadOnlyList<EntityMap>? maps = null)
    {
        entityMaps = maps;

        if (!Prepare(source, out var root, out var rewriter))
        {
            return [];
        }

        var queries = FindQueries(root, rewriter);
        var builders = new List<AbstractQueryBuilder>(queries.Count);

        // Given before the reading, to every query, so that a refused one does not rename its
        // neighbours (decisions 108, 109 and 258): the method each is handed over in, numbered
        // within it, and outside every method the position in the unit.
        var names = QueryMethodNaming.InCode([.. queries.Select(query => CSharpUnit.EnclosingMethod(query.Node))]);

        for (var i = 0; i < queries.Count; i++)
        {
            queryBuilder = queryBuilders();
            unread = null;
            followed.Clear();
            genericRoots.Clear();
            capturedNames.Clear();
            implicitJoins.Clear();

            queryBuilder.QueryName = names[i];

            ReadQuery(root, queries[i], rewriter);
            builders.Add(queryBuilder);
        }

        return builders;
    }

    /// <summary>
    /// The places where the unit hands a query to the provider (decisions 109 and 111): one
    /// node for every query <see cref="Parse"/> would read, found by the same search. The
    /// entity pass of the wrapper asks it which classes hold the code around queries rather
    /// than an entity, and the answer has to be the one the query pass acts on - two searches
    /// would sooner or later disagree, and a class would come out as both or as neither. The
    /// nodes belong to the tree this parser reads, in which a class keeps its name, its
    /// namespace and its members; a text nested beyond the cap or one that does not read has
    /// none.
    /// </summary>
    public IReadOnlyList<SyntaxNode> FindHandovers(string source)
    {
        if (!Prepare(source, out var root, out var rewriter))
        {
            return [];
        }

        return [.. FindQueries(root, rewriter).Select(query => query.Node)];
    }

    /// <summary>
    /// The tree of the unit, ready to be searched: the nesting cap checked over the source as
    /// written (decision 092), a file parsed as it stands and a fragment wrapped
    /// (decision 111), the query expressions rewritten into the chains the language defines
    /// them as (decision 103), and the variables of the unit that hold a query described
    /// (decision 109). False for a text nested beyond the cap, which is not parsed at all, and
    /// for one that does not read without an error, which is not searched (decision 128).
    /// </summary>
    private bool Prepare(string source, out SyntaxNode root, out QueryExpressionRewriter rewriter)
    {
        root = default!;
        rewriter = default!;

        // Before Roslyn, because building the tree is what the cap protects (decision 092).
        if (NestingDepthGuard.FirstBeyond(Tracked(source), Limits) is not null)
        {
            return false;
        }

        // A query is not read out of what Roslyn wrote into a broken text (decision 128).
        if (CSharpSource.Read(source, Wrapper).Tree is not { } tree)
        {
            return false;
        }

        root = tree.GetCompilationUnitRoot();

        // A query expression is read as the method chain the language defines it as
        // (decision 103), so from here on there is only the one shape to read.
        rewriter = new QueryExpressionRewriter(root);
        root = rewriter.Visit(root)!;

        (declaredSets, genericSets) = DeclaredSets(root);
        variables = new QueryVariables(root, expression => TryDecompose(expression, out _, out _));
        return true;
    }

    /// <summary>
    /// Recognises the head of the chain — <c>ctx.Customers</c>, <c>ctx.Set&lt;T&gt;()</c>,
    /// <c>session.Query&lt;T&gt;()</c> — and says what it names.
    /// </summary>
    protected abstract bool TryReadQueryRoot(ExpressionSyntax expression, out LinqQueryRoot? root);

    /// <summary>
    /// Whether the type a member is declared with is the provider's own query root - EF Core's
    /// DbSet. Asked of a member the unit declares on the type of the name a root is written as a
    /// member of (decision 114), and of the property a root alone is the value of, which then
    /// declares the set rather than hands a query over (decision 158). The default knows none:
    /// which type the provider's queries start from is a fact about the provider.
    /// </summary>
    protected virtual bool IsProviderQuerySource(TypeSyntax declaredType) => false;

    /// <summary>
    /// Whether a call over the provider's source composes no query: it tracks an entity for the
    /// provider's next save, or returns the entry that tracks it - EF Core's <c>Add</c>,
    /// <c>Remove</c>, <c>Attach</c>, <c>Update</c>, <c>Entry</c>. A chain that starts with one
    /// hands the provider nothing to read, so it is no place (decision 109), and read as a query
    /// it would be one the source does not pose. The default knows none.
    /// </summary>
    protected virtual bool IsProviderTrackingCall(string name) => false;

    /// <summary>
    /// Whether an expression is a root of a query as the reading takes it: one the wrapper
    /// recognizes (<see cref="TryReadQueryRoot"/>), or a name the unit declares with the
    /// provider's source type, which is the set itself (<see cref="DeclaredSet"/>). For a
    /// wrapper that recognizes a whole query over a root in its own API, as EF Core's FromSql.
    /// </summary>
    protected bool IsQueryRoot(ExpressionSyntax expression)
        => TryReadQueryRoot(expression, out _) || DeclaredSet(expression) is not null;

    /// <summary>
    /// Whether the provider escapes the argument of a string method before it becomes a LIKE
    /// pattern. EF Core does: <c>StartsWith("A_")</c> matches a literal underscore, so the
    /// argument is read as a core whose wildcards are escaped (decision 102). NHibernate's
    /// provider concatenates the argument with the wildcard as it is, so there the same
    /// call matches any character and the argument is read as the pattern's core verbatim.
    /// A fact about the provider, not about System.Linq, which is why the subclass states it.
    /// </summary>
    protected virtual bool ProviderEscapesStringMethodArguments => true;

    /// <summary>
    /// Whether the provider writes a negation as the place where the predicate under it is
    /// false in C# - true over a NULL, where SQL's NOT leaves it unknown (decision 156). EF
    /// Core 10.0.10 does; NHibernate 5.7.0 writes SQL's NOT. Both write == and != as C#'s,
    /// which the shared reading takes for granted.
    /// </summary>
    protected virtual bool ProviderCompensatesNegation => true;

    /// <summary>
    /// Whether Contains over a subquery matches a NULL with a NULL, as C# does (decision 156):
    /// EF Core 10.0.10 writes it as EXISTS of v = x OR both NULL, NHibernate 5.7.0 as IN.
    /// </summary>
    protected virtual bool ProviderMatchesNullInContains => true;

    /// <summary>
    /// Whether the provider's Sum is COALESCE(SUM(x), 0), 0 over no values where SQL's SUM is
    /// NULL (decision 155): EF Core 10.0.10's is, over a group and in a subquery alike;
    /// NHibernate 5.7.0's is the bare sum.
    /// </summary>
    protected virtual bool ProviderCoalescesSum => true;

    /// <summary>
    /// The kind of the join a path through a reference brings (decisions 148 and 151): a fact
    /// about the provider, not about the language. The shared parser says whether the row the
    /// reference leads to may be absent - its foreign key may hold NULL, from the mapping's own
    /// statements in the order the EF Core entity builder reads them, or the row it is crossed
    /// from may itself be absent - and the provider answers with the join it writes. Both
    /// providers the tool reads answer alike here, as measured against their pinned versions:
    /// EF Core writes a left join for an optional reference and an inner one for a required
    /// one, and NHibernate's provider writes a left outer join, which over a required
    /// reference returns the rows an inner join does (<c>NHibernate/NHibernateLinqProviderTest</c>).
    /// Where NHibernate's provider narrows that join after a filter is read is
    /// <see cref="ImplicitJoinsAFilterMakesInner"/>.
    /// </summary>
    protected virtual JoinKind ImplicitJoinKind(bool optional) => optional ? JoinKind.Left : JoinKind.Inner;

    /// <summary>
    /// The implicit joins a filter makes inner, by the aliases of their rows (decision 220): a
    /// fact about the provider. <paramref name="predicate"/> is the body of a Where - also one
    /// the reading synthesized from Count(predicate), First(predicate) or Any(predicate) -,
    /// already read; <paramref name="joinsCrossed"/> gives the aliases of the implicit joins
    /// a path in it crosses, in order, empty for any expression that is no such path. The
    /// shared reader turns each named join inner, for the whole body, as the provider does.
    /// The default narrows none: EF Core 10.0.10 keeps the left join under every filter.
    /// </summary>
    protected virtual IReadOnlyCollection<string> ImplicitJoinsAFilterMakesInner(
        ExpressionSyntax predicate,
        Func<ExpressionSyntax, IReadOnlyList<string>> joinsCrossed) => [];

    /// <summary>
    /// The provider's own pattern function, when it has one and the invocation is it: EF Core's
    /// <c>EF.Functions.Like(column, pattern[, escape])</c>. Returns the column, the pattern
    /// argument and the escape argument (null where the overload has none) so that the shared
    /// reader can read them the way it reads the string methods; false where the invocation
    /// is not the function. The default knows no such function.
    /// </summary>
    protected virtual bool TryReadProviderPatternFunction(
        InvocationExpressionSyntax invocation,
        out ExpressionSyntax? column,
        out ExpressionSyntax? pattern,
        out ExpressionSyntax? escape)
    {
        column = null;
        pattern = null;
        escape = null;
        return false;
    }

    /// <summary>
    /// A step of the provider's own API that decides what the query returns, with the category
    /// it is refused under - the provider's half of <see cref="ChangesTheRowSet"/>, which names
    /// System.Linq only (decision 070). EF Core's <c>FromSqlRaw()</c> replaces the source of
    /// the chain with SQL; read as an unknown step, it left with a loss record while the
    /// artifact went out over the whole table. Null where the step is not one; the default
    /// knows none.
    /// </summary>
    protected virtual QueryFeature? ProviderStepChangesTheRowSet(string method) => null;

    /// <summary>
    /// Whether the step has the query read every row whatever filter the provider puts on the
    /// entities it reads (decision 222): EF Core's IgnoreQueryFilters() without arguments. The
    /// default knows no such step.
    /// </summary>
    protected virtual bool ProviderStepIgnoresRowFilters(InvocationExpressionSyntax step) => false;

    /// <summary>
    /// Whether a step of the provider's own API is known to leave the rows of the query as they
    /// are - loading related rows, tracking, a tag, a cache, a lock (decision 250). The name
    /// comes without its Async suffix. A step of the API that is not named here is refused as
    /// an unknown one; the default knows none.
    /// </summary>
    protected virtual bool ProviderStepLeavesTheRows(string method) => false;

    /// <summary>
    /// Whether the provider translates <c>Reverse()</c> after an ordering as that ordering with
    /// every key inverted (decision 250): EF Core does, NHibernate 5.7.0 translates no
    /// <c>Reverse()</c> at all (<c>NHibernate/NHibernateLinqProviderTest</c>). The default does not.
    /// </summary>
    protected virtual bool ProviderTranslatesReverse => false;

    /// <summary>
    /// The statement a step of the provider's API runs the chain as, where the step makes the
    /// chain a bulk command - <c>DELETE</c>, <c>UPDATE</c>, <c>INSERT</c> of the rows it selects,
    /// answering the number of rows written rather than rows: EF Core's <c>ExecuteDelete</c>,
    /// NHibernate's <c>Delete</c>. Read as an unknown step, it left with a loss record and the
    /// chain came out as the SELECT of the rows the command writes (decision 053). The name comes
    /// without its Async suffix. Null where the step is none; the default knows none.
    /// </summary>
    protected virtual string? ProviderCommandOf(string method) => null;

    /// <summary>
    /// The C# text as the shared nesting guard reads it (decision 092): Roslyn's own lexer,
    /// which is a loop, projected onto text and position. Each reading layer writes this for
    /// its own lexer rather than sharing one - a token type is exactly what the five languages
    /// do not have in common, and the number they are measured against is shared instead.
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

    private static readonly FragmentWrapper Wrapper = new(
        "using System;\n" +
        "using System.Linq;\n" +
        "using System.Collections.Generic;\n" +
        "\n" +
        "public class Snippet\n" +
        "{\n",
        "\n}\n");

    /// <summary>
    /// One query of the unit (decision 109): a chain over a query root, a root a foreach
    /// enumerates, a chain whose query the code composes at run time and which is refused
    /// naming the variable, a query expression the rewrite refused before it became a chain
    /// over a root, or a hand-over in another language than LINQ (decision 113). The node is
    /// the place itself - the chain, the root, the call, or what the refused expression left
    /// behind.
    /// </summary>
    private sealed record QueryPlace(SyntaxNode Node, ExpressionSyntax? Chain, string? ComposedIn, ForeignQuery? Foreign = null, RootReceiver? Receiver = null)
    {
        public int Position => Node.SpanStart;
    }

    /// <summary>
    /// The name a chain's root is written as a member of, as far as the reading of the place
    /// has to check it (decision 114): the root as written; the type the unit gives the name,
    /// which the conversion's mapping may know as an entity; and the type of the member, where
    /// the unit declares it as a query of its own rather than a DbSet. A chain that starts at
    /// such a query of its own without any root - a parameter, a field or a property the unit
    /// declares as an IQueryable - has the same receiver, <paramref name="Holder"/> saying which.
    /// </summary>
    private sealed record RootReceiver(string Written, string? StatedType, string? Queryable, QueryVariables.Holder Holder = QueryVariables.Holder.Property);

    /// <summary>
    /// A place where the unit hands its provider a query in another language than LINQ
    /// (decision 113) - SQL through the framework's API for native queries, NHibernate's HQL
    /// through CreateQuery, a query defined elsewhere and handed over by its name, a query the
    /// API composes at run time -, as the wrapper recognizes it in its framework's API (S1),
    /// the way the Dapper wrapper names Dapper's methods (decision 109). <see cref="Read"/>
    /// puts what the place states into the builder of the query: the query, or the record that
    /// says why there is none. A place of its own, so that it is numbered among the queries of
    /// the unit and the entity pass sees the class around it as code rather than as an entity
    /// (decision 111).
    /// </summary>
    protected sealed record ForeignQuery(Action<AbstractQueryBuilder> Read);

    /// <summary>
    /// The hand-over in another language than LINQ that an expression ending in this call is,
    /// asked of the outermost call of every expression before it is read as a chain
    /// (decision 113); null where it is none. The default knows none: which calls of the API
    /// hand a query over is the wrapper's statement about its framework.
    /// </summary>
    protected virtual ForeignQuery? TryReadForeignQuery(InvocationExpressionSyntax outermost) => null;

    /// <summary>
    /// The calls of a fluent chain from its head out: the call whose receiver is not itself a
    /// call first, the outermost last - <c>session.CreateSQLQuery(…)</c>, then the
    /// <c>.SetParameter(…)</c> on what it returned, and so on.
    /// </summary>
    protected static IReadOnlyList<InvocationExpressionSyntax> CallChain(InvocationExpressionSyntax outermost)
    {
        var calls = new List<InvocationExpressionSyntax> { outermost };
        var current = outermost;

        while (current.Expression is MemberAccessExpressionSyntax { Expression: InvocationExpressionSyntax inner })
        {
            calls.Add(inner);
            current = inner;
        }

        calls.Reverse();
        return calls;
    }

    /// <summary>
    /// The channel a hand-over in another language reports over into the builder of its
    /// query: the record names the language that was handed over, the shape every query
    /// parser of the solution uses - SQL for a native query, HQL for NHibernate's own.
    /// </summary>
    protected static Action<ConversionRecordKind, string, QueryFeature?> ChannelOf(AbstractQueryBuilder builder, ConversionContentType language)
        => (kind, reason, feature) => builder.Report(new ConversionRecord
        {
            Kind = kind,
            Framework = builder.Descriptor.Framework,
            Artifact = language,
            Feature = feature,
            Reason = reason,
        });

    /// <summary>The name of the method a call invokes, its type arguments left out.</summary>
    protected static string? MethodNameOf(InvocationExpressionSyntax call) => call.Expression switch
    {
        MemberAccessExpressionSyntax member => member.Name.Identifier.Text,
        SimpleNameSyntax name => name.Identifier.Text,
        _ => null,
    };

    /// <summary>
    /// The text a string argument states: a regular, verbatim or raw literal through the value
    /// of its token, so that escapes and the indentation of a raw literal have been resolved
    /// by Roslyn rather than unwound by hand - the way the Dapper wrapper takes its SQL. Null
    /// for anything else, which is a text the code composes at run time.
    /// </summary>
    protected static string? LiteralText(ExpressionSyntax? expression)
        => expression is LiteralExpressionSyntax literal && literal.RawKind == (int)SyntaxKind.StringLiteralExpression
            ? literal.Token.ValueText
            : null;

    /// <summary>
    /// The argument of a slice the code sets on a query object as a row count (decision 085):
    /// a non-negative integer literal, or a value from the enclosing scope - a name or a
    /// member of one -, which is the parameter of that name (<see cref="CapturedValueName"/>)
    /// - the reading Skip and Take get. Null for anything else.
    /// </summary>
    protected static RowCount? RowCountOf(ExpressionSyntax? expression) => expression switch
    {
        LiteralExpressionSyntax { Token.Value: int value } when value >= 0 => RowCount.Literal(value),
        LiteralExpressionSyntax { Token.Value: long value } when value >= 0 => RowCount.Literal(value),
        not null when CapturedValueName(expression) is { } fromScope => RowCount.Bound(QueryParameter.Named(fromScope)),
        _ => null,
    };

    /// <summary>
    /// The name a value from the enclosing scope gets as a parameter (decision 083). A bare
    /// name is its own name, the one form of a parameter that needs no decoration stripping,
    /// because C# writes the name itself. A member of a name - <c>query.PageId</c> on the
    /// query object a handler receives, <c>dbPage.PageDirectoryId</c> on a row the code
    /// loaded - is the value of that member, which the provider evaluates and binds as it
    /// binds the bare name; it is named by its path with the dot replaced,
    /// <c>query_PageId</c>, the name EF Core's own provider gives such a parameter, so that
    /// two members of one object stay two parameters. <c>this</c> before the name is the same
    /// name (decision 114). Null for a chain deeper than a name and its member
    /// (<c>query.PageVersionId.Value</c>) and for any other shape: the reading takes a name
    /// and its member for a value, not a longer chain, which it does not know how to evaluate.
    /// </summary>
    private static string? CapturedValueName(ExpressionSyntax expression) => expression switch
    {
        IdentifierNameSyntax identifier => identifier.Identifier.Text,
        MemberAccessExpressionSyntax { Expression: ThisExpressionSyntax, Name: IdentifierNameSyntax own } => own.Identifier.Text,
        MemberAccessExpressionSyntax { Expression: IdentifierNameSyntax head, Name: IdentifierNameSyntax member } => $"{head.Identifier.Text}_{member.Identifier.Text}",
        MemberAccessExpressionSyntax { Expression: MemberAccessExpressionSyntax { Expression: ThisExpressionSyntax, Name: IdentifierNameSyntax own }, Name: IdentifierNameSyntax member } => $"{own.Identifier.Text}_{member.Identifier.Text}",
        _ => null,
    };

    /// <summary>
    /// The variable the statement around a call keeps its result in, where the code goes on to
    /// call a method on that variable in a later statement of the block other than the ones
    /// named harmless (decision 113): a query object a host goes on to slice or bind a list on
    /// out of the reading's sight. Null where the result is not kept, or is kept and only
    /// harmlessly used.
    /// </summary>
    protected static string? ContinuedElsewhere(InvocationExpressionSyntax outermost, IReadOnlySet<string> harmless)
    {
        if (outermost.Parent is not EqualsValueClauseSyntax { Parent: VariableDeclaratorSyntax declarator }
            || declarator.FirstAncestorOrSelf<BlockSyntax>() is not { } block)
        {
            return null;
        }

        var name = declarator.Identifier.Text;

        var continued = block.DescendantNodes()
            .OfType<InvocationExpressionSyntax>()
            .Where(call => call.SpanStart > declarator.Span.End)
            .Any(call => call.Expression is MemberAccessExpressionSyntax { Expression: IdentifierNameSyntax receiver } member
                         && receiver.Identifier.Text == name
                         && !harmless.Contains(member.Name.Identifier.Text));

        return continued ? name : null;
    }

    /// <summary>
    /// The queries of the unit in the order of the text. Outer nodes come before inner ones in
    /// document order, so the first invocation of a chain that decomposes to a query root is
    /// its outermost link, and everything inside it - the inner links, a subquery in a lambda,
    /// a root inside a Join argument - is part of that query, not one of its own. A chain the
    /// code keeps in a variable it only continues is the beginning of the queries that continue
    /// it, not a query (<see cref="QueryVariables"/>).
    ///
    /// Reading every chain rather than the first makes one more line necessary. The root of
    /// EF Core is recognized by its position - <c>x.Customers</c> is a DbSet on whatever x is
    /// (decision 026) - and while the first chain alone was read, the first chain was the
    /// query. Code around it may walk the objects it loaded, though, and <c>o.Lines.Sum(…)</c>
    /// is the same shape: so a root written as a member of a name is a query only where the
    /// unit does not state otherwise (<see cref="IsNavigation"/>). A root that is a call,
    /// <c>Set&lt;T&gt;()</c> or <c>Query&lt;T&gt;()</c>, names the query API whatever it is
    /// called on and stays a root - except as the value of a property declared with the
    /// provider's source type (<see cref="IsSetDeclaration"/>). A root written as a name with no
    /// step over it is a query where the code hands it over whole - enumerates, returns, passes
    /// it on (<see cref="HandOvers"/>) -, under the same questions of what the unit states about
    /// the name; one known by its position only where the unit states a query type for it. A
    /// chain over no root that starts at a query the unit declares as its own - a parameter, a
    /// field or a property declared as an IQueryable -, and such a query enumerated as it stands,
    /// is a place refused naming it (<see cref="QueryOfItsOwn"/>). A name declared with the
    /// provider's source type is a root, the set itself (<see cref="DeclaredSet"/>); a chain
    /// that starts with a call tracking an entity is no query (<see cref="IsProviderTrackingCall"/>).
    /// </summary>
    private List<QueryPlace> FindQueries(SyntaxNode root, QueryExpressionRewriter rewriter)
    {
        var queries = new List<QueryPlace>();
        var taken = new List<TextSpan>();

        bool? ownQueries = null;
        RootReceiver? OwnQueryUnder(ExpressionSyntax expression, out bool throughSteps)
        {
            throughSteps = false;
            return (ownQueries ??= DeclaresAQueryOfItsOwn(root)) ? QueryOfItsOwn(expression, out throughSteps) : null;
        }

        foreach (var invocation in root.DescendantNodes().OfType<InvocationExpressionSyntax>())
        {
            if (taken.Any(span => span.Contains(invocation.Span)))
            {
                continue;
            }

            // A hand-over in another language is asked for before the chain, because a FromSql
            // over a root decomposes as a chain too, and as a whole query it is the other one
            // (decision 113).
            if (TryReadForeignQuery(invocation) is { } foreign)
            {
                taken.Add(invocation.Span);
                queries.Add(new QueryPlace(invocation, null, null, foreign));
                continue;
            }

            // A chain over no root may start at a query of its own the unit declares - a
            // parameter, a field or a property declared as an IQueryable -, a place refused
            // naming it when it is read.
            RootReceiver? receiver = null;
            var rooted = TryDecompose(invocation, out _, out var steps, out var rootExpression);

            // A call that tracks an entity - Add, Remove, Entry - hands the provider nothing to
            // read, and neither does a set written in the chain before it (ctx.Set<Order>().Add(o)),
            // which the search would meet next as a root alone.
            if (rooted && steps.Count > 0 && IsProviderTrackingCall(steps[0].Name))
            {
                if (invocation.Span.Contains(rootExpression!.Span))
                {
                    taken.Add(rootExpression.Span);
                }

                continue;
            }

            if (rooted
                    ? IsNavigation(rootExpression!, out receiver)
                      || (receiver is { Queryable: null } && !steps.Any(step => IsQueryStep(step.Name)))
                      || (steps.Count == 0 && IsSetDeclaration(invocation))
                    : (receiver = OwnQueryUnder(invocation, out _)) is null)
            {
                continue;
            }

            taken.Add(invocation.Span);

            var (kind, variable) = variables.StorageOf(invocation, rooted);
            if (kind == QueryVariables.StorageKind.Prefix)
            {
                continue;
            }

            queries.Add(new QueryPlace(
                invocation,
                invocation,
                kind == QueryVariables.StorageKind.RunTime ? variable : null,
                Receiver: receiver));
        }

        // A query with no call in it - a root alone, or a variable holding a query - kept in a
        // variable the code continues and whose value the text does not fix
        // (IQueryable<Order> q = ctx.Orders; if (…) q = q.Where(…);) begins a query composed at
        // run time, refused naming the variable as a chain kept there is. The search above
        // never meets it, and the continuations do not decompose, since a variable assigned
        // more than once is not followed. A root known by its position begins such a query only
        // where a step of LINQ or of the provider is in it or continues it: items =
        // request.Items, reassigned and continued by Add, is a list. A query of its own kept
        // there (IQueryable<Order> q = source; if (…) q = q.Where(…);) begins one as well.
        foreach (var stored in StoredValues(root))
        {
            if (stored is InvocationExpressionSyntax
                || taken.Any(span => span.Contains(stored.Span))
                || variables.StorageOf(stored) is not (QueryVariables.StorageKind.RunTime, { } variable))
            {
                continue;
            }

            RootReceiver? receiver = null;

            if (TryDecompose(stored, out _, out var steps, out var rootExpression)
                    ? IsNavigation(rootExpression!, out receiver)
                      || (receiver is { Queryable: null }
                          && !steps.Any(step => IsQueryStep(step.Name))
                          && !variables.ContinuationsOf(stored).Any(ContinuesWithAQueryStep))
                    : variables.StorageOf(stored, rooted: false).Kind != QueryVariables.StorageKind.RunTime
                      || (receiver = OwnQueryUnder(stored, out _)) is null)
            {
                continue;
            }

            taken.Add(stored.Span);
            queries.Add(new QueryPlace(stored, stored, variable, Receiver: receiver));
        }

        // A root alone - ctx.Orders, the context's own Orders, a variable holding either - that
        // the code hands over whole (HandOvers: a foreach or a spread enumerates it, a member
        // returns it, a property is given it, a call gets it as an argument) sends the provider
        // the whole table, as Set<T>() handed over the same way does. No call is in it, so the
        // search above never meets it. A root that is a call was met there, and so was a chain a
        // variable holds; a variable handed over twice holds one root, and one place.
        HashSet<string>? queryMembers = null;
        HashSet<string>? holders = null;

        foreach (var handover in HandOvers(root))
        {
            if (taken.Any(span => span.Contains(handover.Value.Span)))
            {
                continue;
            }

            // An await foreach whose only calls configure the await, WithCancellation or
            // ConfigureAwait, over a root alone, which a root known by its position does not
            // begin a query with in the search above.
            if (handover.Loop is { } loop
                && loop.Expression is InvocationExpressionSyntax
                && TryDecompose(loop.Expression, out _, out var configuring, out var configured)
                && configuring.Count > 0)
            {
                if (configuring.All(step => ConfiguresTheAwait(loop, step.Name)) && !IsNavigation(configured!, out var configuredReceiver))
                {
                    taken.Add(loop.Expression.Span);
                    queries.Add(new QueryPlace(loop.Expression, loop.Expression, null, Receiver: configuredReceiver));
                }

                continue;
            }

            // A query of its own enumerated as it stands runs what the caller passed or the
            // member holds, and is refused naming it as a chain over it is. Returned or passed on
            // as it stands, it goes on unchanged to where it is composed and run, which is no
            // place of this unit; one a variable holds with steps over it was met above.
            if (handover.Enumerates)
            {
                foreach (var leaf in Branches(handover.Value))
                {
                    if (leaf is IdentifierNameSyntax or MemberAccessExpressionSyntax
                        && !taken.Any(span => span.Contains(leaf.Span))
                        && OwnQueryUnder(leaf, out var throughSteps) is { } own
                        && !throughSteps)
                    {
                        taken.Add(leaf.Span);
                        queries.Add(new QueryPlace(leaf, leaf, null, Receiver: own));
                    }
                }
            }

            // Before anything that builds the model: a value that is no name cannot be a root
            // alone; and without the statement of a query type, a root alone is one only as a
            // member the unit declares a query starts from - a set, or an IQueryable -, so where
            // it declares none, or none of that name, there is nothing to ask the model.
            queryMembers ??= QueryMembers(root);

            if (!Branches(handover.Value).Any(leaf => leaf is IdentifierNameSyntax or MemberAccessExpressionSyntax)
                || (queryMembers.Count == 0 && !handover.Stated()))
            {
                continue;
            }

            foreach (var held in RootsHeld(handover.Value, handover.Stated() ? null : MayBeDeclared, []))
            {
                if (taken.Any(span => span.Contains(held.Span))
                    || (held is MemberAccessExpressionSyntax { Name.Identifier.Text: var member } && !queryMembers.Contains(member) && !handover.Stated())
                    || IsSetDeclaration(held)
                    || IsNavigation(held, out var receiver)
                    || (receiver is { Queryable: null } && !handover.Stated()))
                {
                    continue;
                }

                taken.Add(held.Span);
                queries.Add(new QueryPlace(held, held, null, Receiver: receiver));
            }
        }

        // Where no query type is stated, a name is followed only where it may lead to a member a
        // query starts from: the member itself, or a variable the unit gives a value that names
        // one or another variable.
        bool MayBeDeclared(ExpressionSyntax leaf) => leaf switch
        {
            MemberAccessExpressionSyntax { Name.Identifier.Text: var name } => queryMembers!.Contains(name),
            IdentifierNameSyntax { Identifier.Text: var name } => queryMembers!.Contains(name) || (holders ??= Holders(root, queryMembers!)).Contains(name),
            _ => true,
        };

        // A query expression refused before it became a chain over a root - a let right after
        // the from clause leaves the bare DbSet - is a query of the unit all the same, refused.
        foreach (var (_, _, anchor) in rewriter.Refusals)
        {
            foreach (var node in root.GetAnnotatedNodes(anchor))
            {
                if (!taken.Any(span => span.Contains(node.Span)))
                {
                    queries.Add(new QueryPlace(node, null, null));
                }
            }
        }

        return [.. queries.OrderBy(query => query.Position)];
    }

    /// <summary>
    /// The values the unit keeps in a variable - an initializer, the right side of a simple
    /// assignment to a name -, through the branches of <c>?:</c> and the operands of <c>??</c>
    /// and past parentheses, casts and <c>as</c>, the way <see cref="QueryVariables.StorageOf"/>
    /// walks back from them.
    /// </summary>
    private static IEnumerable<ExpressionSyntax> StoredValues(SyntaxNode root)
        => root.DescendantNodes()
            .Select(node => node switch
            {
                EqualsValueClauseSyntax { Parent: VariableDeclaratorSyntax } clause => clause.Value,
                AssignmentExpressionSyntax { Left: IdentifierNameSyntax } assignment
                    when assignment.IsKind(SyntaxKind.SimpleAssignmentExpression) => assignment.Right,
                _ => null,
            })
            .OfType<ExpressionSyntax>()
            .SelectMany(Branches);

    private static IEnumerable<ExpressionSyntax> Branches(ExpressionSyntax value) => value switch
    {
        ParenthesizedExpressionSyntax parenthesized => Branches(parenthesized.Expression),
        CastExpressionSyntax cast => Branches(cast.Expression),
        BinaryExpressionSyntax asExpression when asExpression.IsKind(SyntaxKind.AsExpression) => Branches(asExpression.Left),
        BinaryExpressionSyntax coalesce when coalesce.IsKind(SyntaxKind.CoalesceExpression) => Branches(coalesce.Left).Concat(Branches(coalesce.Right)),
        ConditionalExpressionSyntax conditional => Branches(conditional.WhenTrue).Concat(Branches(conditional.WhenFalse)),
        _ => [value],
    };

    /// <summary>
    /// Whether a read that continues a variable continues it with a step of a LINQ query: one in
    /// the chain the read heads, or the join it is the inner sequence of.
    /// </summary>
    private bool ContinuesWithAQueryStep(IdentifierNameSyntax read)
    {
        if (read.Parent is ArgumentSyntax)
        {
            return true;
        }

        SyntaxNode node = read;

        while (node.Parent is MemberAccessExpressionSyntax member
               && member.Expression == node
               && member.Parent is InvocationExpressionSyntax call)
        {
            if (IsQueryStep(member.Name.Identifier.Text))
            {
                return true;
            }

            node = call;
        }

        return false;
    }

    /// <summary>
    /// A value the code hands over whole, and whether the unit states it is a query - the
    /// type it gives the place the value goes to is the provider's source or an IQueryable,
    /// which a collection in memory does not convert to. An enumeration states it by itself: it
    /// is the step that runs the query, as ToList is; so does the body of a query the provider
    /// compiles (<see cref="IsCompiledQuery"/>). Asked lazily, since for an argument the answer
    /// takes the model.
    /// </summary>
    private sealed class HandOver(ExpressionSyntax value, Func<bool> stated, CommonForEachStatementSyntax? loop = null, bool spread = false)
    {
        private bool? isStated;

        public ExpressionSyntax Value => value;

        public CommonForEachStatementSyntax? Loop => loop;

        /// <summary>Whether the hand-over runs the value: a foreach, an await foreach or a spread enumerates it.</summary>
        public bool Enumerates => loop is not null || spread;

        public bool Stated() => isStated ??= stated();
    }

    /// <summary>
    /// The places where the code hands a value over whole (decision 109): a foreach or a
    /// spread enumerates it; a return, an expression body or a lambda body returns it; a
    /// property is initialized or assigned with it; a call or a constructor gets it as an
    /// argument - but not nameof, which names. A property declared with the provider's source
    /// type declares a set rather than hands one over (decision 158), and an assignment in an
    /// object initializer gives a member of another type, which the unit's own declarations
    /// do not say.
    /// </summary>
    private IEnumerable<HandOver> HandOvers(SyntaxNode root)
    {
        HashSet<string>? queryCallables = null;

        foreach (var node in root.DescendantNodes())
        {
            switch (node)
            {
                case CommonForEachStatementSyntax loop:
                    yield return new HandOver(loop.Expression, () => true, loop);
                    break;

                case SpreadElementSyntax spread:
                    yield return new HandOver(spread.Expression, () => true, spread: true);
                    break;

                case ReturnStatementSyntax { Expression: { } returned } statement:
                    yield return new HandOver(returned, () => IsQueryType(ReturnTypeAround(statement)));
                    break;

                case ArrowExpressionClauseSyntax arrow:
                    yield return new HandOver(arrow.Expression, () => IsQueryType(TypeOfValue(arrow.Parent)));
                    break;

                case LambdaExpressionSyntax { ExpressionBody: { } body } lambda:
                    yield return new HandOver(body, () => IsCompiledQuery(lambda) || IsQueryType(TypeOfValue(lambda)));
                    break;

                case PropertyDeclarationSyntax { Initializer.Value: { } initial } property when !IsProviderQuerySource(property.Type):
                    yield return new HandOver(initial, () => IsQueryType(property.Type));
                    break;

                case AssignmentExpressionSyntax { Parent: not InitializerExpressionSyntax } assignment
                    when assignment.IsKind(SyntaxKind.SimpleAssignmentExpression)
                         && OwnProperty(assignment, assignment.Left) is { } assigned
                         && !IsProviderQuerySource(assigned.Type):
                    yield return new HandOver(assignment.Right, () => IsQueryType(assigned.Type));
                    break;

                case ArgumentSyntax { Parent: ArgumentListSyntax { Parent: (InvocationExpressionSyntax or ObjectCreationExpressionSyntax) and ExpressionSyntax call } } argument
                    when call is not InvocationExpressionSyntax { Expression: IdentifierNameSyntax { Identifier.Text: "nameof" } }:
                    yield return new HandOver(argument.Expression, () =>
                        CalleeName(call) is { } callee
                        && (queryCallables ??= QueryCallables(root)).Contains(callee)
                        && variables.ParameterTypesOf(argument) is { Count: > 0 } types
                        && types.All(IsQueryType));
                    break;
            }
        }
    }

    /// <summary>
    /// The roots alone a value handed over holds: the value itself, through the branches of
    /// <c>?:</c> and <c>??</c>; the root a variable assigned once holds; and the roots of
    /// every value the unit gives a variable it assigns more than once, each of which may be
    /// what reaches the hand-over. A chain is none of them - the search for calls met it. A leaf
    /// <paramref name="follows"/> turns down is not read at all.
    /// </summary>
    private IEnumerable<ExpressionSyntax> RootsHeld(ExpressionSyntax value, Func<ExpressionSyntax, bool>? follows, HashSet<SyntaxNode> visited)
    {
        foreach (var leaf in Branches(value))
        {
            if (leaf is InvocationExpressionSyntax || follows?.Invoke(leaf) == false)
            {
                continue;
            }

            if (TryDecompose(leaf, out _, out var steps, out var rootExpression))
            {
                if (steps.Count == 0)
                {
                    yield return rootExpression!;
                }

                continue;
            }

            if (leaf is IdentifierNameSyntax name)
            {
                foreach (var written in variables.WritesOf(name).Where(visited.Add))
                {
                    foreach (var held in RootsHeld(written, follows, visited))
                    {
                        yield return held;
                    }
                }
            }
        }
    }

    /// <summary>
    /// The names of the variables the unit gives a value that names a member a query starts
    /// from, or another variable which may hold one - the only variables through which a set
    /// the unit declares can reach a hand-over.
    /// </summary>
    private static HashSet<string> Holders(SyntaxNode root, HashSet<string> queryMembers)
    {
        var names = new HashSet<string>(StringComparer.Ordinal);

        foreach (var node in root.DescendantNodes())
        {
            var (name, value) = node switch
            {
                EqualsValueClauseSyntax { Parent: VariableDeclaratorSyntax declarator } clause => (declarator.Identifier.Text, clause.Value),
                AssignmentExpressionSyntax { Left: IdentifierNameSyntax left } assignment
                    when assignment.IsKind(SyntaxKind.SimpleAssignmentExpression) => (left.Identifier.Text, assignment.Right),
                _ => ((string?)null, (ExpressionSyntax?)null),
            };

            if (name is not null
                && Branches(value!).Any(leaf => leaf is IdentifierNameSyntax
                    || (leaf is MemberAccessExpressionSyntax { Name.Identifier.Text: var member } && queryMembers.Contains(member))))
            {
                names.Add(name);
            }
        }

        return names;
    }

    /// <summary>The name of what a call or a constructor binds to as written; null where the text does not name it.</summary>
    private static string? CalleeName(ExpressionSyntax call) => call switch
    {
        InvocationExpressionSyntax { Expression: SimpleNameSyntax name } => name.Identifier.Text,
        InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax member } => member.Name.Identifier.Text,
        ObjectCreationExpressionSyntax { Type: SimpleNameSyntax name } => name.Identifier.Text,
        ObjectCreationExpressionSyntax { Type: QualifiedNameSyntax qualified } => qualified.Right.Identifier.Text,
        _ => null,
    };

    /// <summary>
    /// The names under which the unit declares a method, a local function or a type whose
    /// constructor takes a parameter of a query type - the only callees whose parameter can
    /// state that an argument is a query, and the only ones the model is asked about.
    /// </summary>
    private HashSet<string> QueryCallables(SyntaxNode root)
    {
        var names = new HashSet<string>(StringComparer.Ordinal);

        foreach (var node in root.DescendantNodes())
        {
            var (name, parameters) = node switch
            {
                MethodDeclarationSyntax method => (method.Identifier.Text, method.ParameterList),
                LocalFunctionStatementSyntax local => (local.Identifier.Text, local.ParameterList),
                ConstructorDeclarationSyntax constructor => (constructor.Identifier.Text, constructor.ParameterList),
                TypeDeclarationSyntax { ParameterList: { } primary } type => (type.Identifier.Text, primary),
                _ => ((string?)null, (ParameterListSyntax?)null),
            };

            if (name is not null && parameters!.Parameters.Any(parameter => IsQueryType(parameter.Type)))
            {
                names.Add(name);
            }
        }

        return names;
    }

    /// <summary>
    /// The names of the members the unit declares a query starts from - of the provider's source
    /// type or an IQueryable -, and every name it declares with the provider's source type, which
    /// is the set itself (<see cref="DeclaredSet"/>). A root written as a name is one the unit
    /// states anything about (decision 114) only as one of these names or a member of one.
    /// </summary>
    private HashSet<string> QueryMembers(SyntaxNode root)
    {
        var names = new HashSet<string>(declaredSets, StringComparer.Ordinal);

        foreach (var node in root.DescendantNodes())
        {
            switch (node)
            {
                case PropertyDeclarationSyntax property when IsQueryType(property.Type):
                    names.Add(property.Identifier.Text);
                    break;

                case FieldDeclarationSyntax field when IsQueryType(field.Declaration.Type):
                    names.UnionWith(field.Declaration.Variables.Select(variable => variable.Identifier.Text));
                    break;
            }
        }

        return names;
    }

    /// <summary>
    /// Whether a declared type states a query: the provider's source type, or IQueryable of
    /// System.Linq, generic or not, ordered or not. A collection in memory converts to neither,
    /// so a value given such a type is no navigation (<c>EFCore/EFCoreSetHandedOverProviderTest</c>);
    /// IEnumerable, which a list converts to, states nothing.
    /// </summary>
    private bool IsQueryType(TypeSyntax? type)
    {
        if (type is NullableTypeSyntax nullable)
        {
            type = nullable.ElementType;
        }

        return type is not null && (IsProviderQuerySource(type) || IsQueryable(type));
    }

    /// <summary>
    /// Whether a declared type is IQueryable of System.Linq, generic or not, ordered or not: a
    /// query of its own rather than the provider's source (decision 114).
    /// </summary>
    private static bool IsQueryable(TypeSyntax? type)
    {
        if (type is NullableTypeSyntax nullable)
        {
            type = nullable.ElementType;
        }

        return type is not null
               && (GenericNameOf(type) is "IQueryable" or "IOrderedQueryable"
                   || type is IdentifierNameSyntax { Identifier.Text: "IQueryable" } or QualifiedNameSyntax { Right: IdentifierNameSyntax { Identifier.Text: "IQueryable" } });
    }

    /// <summary>
    /// Whether the unit declares any name as an IQueryable - a parameter, a local, a field or a
    /// property -, the only names a chain over no root may start at as a query of its own.
    /// Asked before anything that builds the model.
    /// </summary>
    private static bool DeclaresAQueryOfItsOwn(SyntaxNode root)
        => root.DescendantNodes().Any(node => node switch
        {
            ParameterSyntax parameter => IsQueryable(parameter.Type),
            VariableDeclarationSyntax declaration => IsQueryable(declaration.Type),
            PropertyDeclarationSyntax property => IsQueryable(property.Type),
            _ => false,
        });

    /// <summary>
    /// The query of its own a chain over no root starts at (decision 114): a parameter, a field
    /// or a property the unit declares as an IQueryable - written bare or through this -, or a
    /// local declared so whose value the reading does not follow, reached through the locals
    /// and fields assigned once on the way and through the steps of LINQ, as the reading follows
    /// a variable to the chain it holds. The provider gets a tree that begins with what the
    /// caller passes or the name holds, which the text does not state, so the place is refused
    /// naming it, as a member of a name declared so is. A step of no LINQ - <c>repo.Query()</c>
    /// - returns what the reading does not know, so a query of its own met before it is the one
    /// the chain starts at; a name declared otherwise is objects in memory
    /// (<c>orders.AsQueryable()</c> over a list), and a local or field the code writes more than
    /// once, or gives a value a condition chooses, is a query composed at run time, refused where
    /// its values are kept. Null for those and for a chain that starts at anything the unit does
    /// not declare.
    /// <paramref name="throughSteps"/> says whether the way passed a step.
    /// </summary>
    private RootReceiver? QueryOfItsOwn(ExpressionSyntax expression, out bool throughSteps)
    {
        throughSteps = false;
        RootReceiver? met = null;
        var visited = new HashSet<SyntaxNode>();
        var current = expression;

        while (true)
        {
            switch (current)
            {
                case ParenthesizedExpressionSyntax parenthesized:
                    current = parenthesized.Expression;
                    continue;

                case CastExpressionSyntax cast:
                    current = cast.Expression;
                    continue;

                case BinaryExpressionSyntax asExpression when asExpression.IsKind(SyntaxKind.AsExpression):
                    current = asExpression.Left;
                    continue;

                // A value chosen by a condition is a query composed at run time, refused where
                // each of its values is kept.
                case ConditionalExpressionSyntax:
                case BinaryExpressionSyntax coalesce when coalesce.IsKind(SyntaxKind.CoalesceExpression):
                    return null;

                case InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax step }:
                    if (!IsQueryStep(step.Name.Identifier.Text))
                    {
                        return met;
                    }

                    throughSteps = true;
                    current = step.Expression;
                    continue;

                case IdentifierNameSyntax or MemberAccessExpressionSyntax { Expression: ThisExpressionSyntax }:
                    if (variables.DeclarationOf(current) is not { } declaration)
                    {
                        return met;
                    }

                    var own = IsQueryable(declaration.Type)
                        ? new RootReceiver(current.ToString(), null, declaration.Type!.ToString(), declaration.Holder)
                        : null;

                    if (declaration.Holder is QueryVariables.Holder.Local or QueryVariables.Holder.Field)
                    {
                        if (declaration.Writes.Count > 1 || declaration.Writes.Contains(null))
                        {
                            return null;
                        }

                        if (declaration.Writes is [{ } value] && !QueryVariables.IsExecuted(value) && visited.Add(value))
                        {
                            met = own ?? met;
                            current = value;
                            continue;
                        }
                    }

                    return own;

                default:
                    return met;
            }
        }
    }

    /// <summary>The type of what a return statement returns, from the member, local function or lambda it stands in; null where none is declared.</summary>
    private static TypeSyntax? ReturnTypeAround(ReturnStatementSyntax statement)
        => TypeOfValue(statement.Ancestors().FirstOrDefault(ancestor => ancestor is AnonymousFunctionExpressionSyntax
            or LocalFunctionStatementSyntax or BaseMethodDeclarationSyntax or AccessorDeclarationSyntax));

    /// <summary>
    /// The type the value of a member is declared with: the return type of a method, local
    /// function, operator or lambda, the task's result of an async one, and the type of a
    /// property or indexer, of whose get the value is.
    /// </summary>
    private static TypeSyntax? TypeOfValue(SyntaxNode? member) => member switch
    {
        MethodDeclarationSyntax method => Awaited(method.ReturnType, method.Modifiers),
        LocalFunctionStatementSyntax local => Awaited(local.ReturnType, local.Modifiers),
        ParenthesizedLambdaExpressionSyntax lambda => lambda.ReturnType is { } returned ? Awaited(returned, lambda.Modifiers) : null,
        OperatorDeclarationSyntax op => op.ReturnType,
        ConversionOperatorDeclarationSyntax conversion => conversion.Type,
        BasePropertyDeclarationSyntax property => property.Type,
        AccessorDeclarationSyntax { Parent.Parent: BasePropertyDeclarationSyntax property } accessor when accessor.Keyword.IsKind(SyntaxKind.GetKeyword) => property.Type,
        _ => null,
    };

    /// <summary>The result of the task an async member returns; the type itself for any other.</summary>
    private static TypeSyntax Awaited(TypeSyntax type, SyntaxTokenList modifiers)
        => modifiers.Any(SyntaxKind.AsyncKeyword)
           && type is GenericNameSyntax { Identifier.Text: "Task" or "ValueTask", TypeArgumentList.Arguments: [var result] }
            ? result
            : type;

    /// <summary>The property the class around an assignment declares under the name its target writes, bare or through this; null for any other target.</summary>
    private static PropertyDeclarationSyntax? OwnProperty(SyntaxNode at, ExpressionSyntax target)
    {
        var name = target switch
        {
            IdentifierNameSyntax bare => bare.Identifier.Text,
            MemberAccessExpressionSyntax { Expression: ThisExpressionSyntax, Name: IdentifierNameSyntax own } => own.Identifier.Text,
            _ => null,
        };

        return name is null
            ? null
            : at.Ancestors().OfType<TypeDeclarationSyntax>().FirstOrDefault()?.Members
                .OfType<PropertyDeclarationSyntax>()
                .FirstOrDefault(property => property.Identifier.Text == name);
    }

    /// <summary>
    /// Whether a call over what an await foreach enumerates configures the await rather than the
    /// query: the cancellation token, or the context the loop continues on.
    /// </summary>
    private static bool ConfiguresTheAwait(CommonForEachStatementSyntax loop, string step)
        => loop.AwaitKeyword.IsKind(SyntaxKind.AwaitKeyword) && step is "WithCancellation" or "ConfigureAwait";

    /// <summary>
    /// Whether a root alone is the value of a property declared with the provider's source type
    /// (decision 158): the expression body of the property or of its get, a value its get
    /// returns, or the right side of an assignment to the property, bare or through this. Such
    /// a property declares a set of the context - EF Core reads it by its declared type and name,
    /// whatever supplies the value -, and the value of a DbSet is the root itself, which runs
    /// nothing; the queries are the chains the code composes over the set where it writes them.
    /// On its way to the property the value passes unchanged through parentheses, a
    /// null-forgiving mark, the operands of ?? and an assignment, so <c>orders ??= Set&lt;Order&gt;()</c>,
    /// which keeps the set in a field and returns it, is the value too.
    /// </summary>
    private bool IsSetDeclaration(ExpressionSyntax value)
    {
        SyntaxNode node = value;

        while (true)
        {
            switch (node.Parent)
            {
                case ExpressionSyntax passing when passing is ParenthesizedExpressionSyntax
                    or PostfixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.SuppressNullableWarningExpression }
                    or BinaryExpressionSyntax { RawKind: (int)SyntaxKind.CoalesceExpression }:
                    node = passing;
                    continue;

                case AssignmentExpressionSyntax assignment when assignment.Right == node:
                    if (IsSetProperty(assignment, assignment.Left))
                    {
                        return true;
                    }

                    node = assignment;
                    continue;

                case ArrowExpressionClauseSyntax { Parent: PropertyDeclarationSyntax property }:
                    return IsProviderQuerySource(property.Type);

                case ArrowExpressionClauseSyntax { Parent: AccessorDeclarationSyntax accessor }:
                    return IsGetOfSet(accessor);

                case ReturnStatementSyntax returned:
                    return returned.Ancestors().FirstOrDefault(ancestor => ancestor is AccessorDeclarationSyntax
                        or AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax or BaseMethodDeclarationSyntax)
                        is AccessorDeclarationSyntax getter && IsGetOfSet(getter);

                default:
                    return false;
            }
        }
    }

    private bool IsGetOfSet(AccessorDeclarationSyntax accessor)
        => accessor.Keyword.IsKind(SyntaxKind.GetKeyword)
           && accessor.Parent?.Parent is PropertyDeclarationSyntax property
           && IsProviderQuerySource(property.Type);

    /// <summary>Whether the target of an assignment is a property the class around it declares with the provider's source type.</summary>
    private bool IsSetProperty(SyntaxNode at, ExpressionSyntax target)
        => OwnProperty(at, target) is { } property && IsProviderQuerySource(property.Type);

    /// <summary>
    /// Reads one query into the builder of the moment, and reports on it every clause the
    /// rewrite refused within what the reading covered: the chain itself and every chain a
    /// variable on its way held.
    /// </summary>
    private void ReadQuery(SyntaxNode root, QueryPlace query, QueryExpressionRewriter rewriter)
    {
        if (query.Foreign is { } foreign)
        {
            foreign.Read(queryBuilder);
            return;
        }

        if (query.Chain is null)
        {
            queryBuilder.Push();
            ReportRefusedClauses(root, rewriter, node => node.SpanStart == query.Position);
            queryBuilder.Pop();
            return;
        }

        if (query.Receiver is { } receiver && RefusalOf(receiver) is { } refusal)
        {
            queryBuilder.Push();
            Report(ConversionRecordKind.Failure, refusal);
            ReportRefusedClauses(root, rewriter, node => query.Chain.Span.Contains(node.Span));
            queryBuilder.Pop();
            return;
        }

        if (query.ComposedIn is { } variable)
        {
            queryBuilder.Push();
            Report(
                ConversionRecordKind.Failure,
                $"The query is kept in the variable '{variable}', which the code continues in another statement but whose value the text does not fix - it is assigned more than once or chosen by a condition - so the query that reaches the provider is composed at run time; no artifact was generated.");
            ReportRefusedClauses(root, rewriter, node => query.Chain.Span.Contains(node.Span));
            queryBuilder.Pop();
            return;
        }

        if (StaticStepOver(query.Chain) is (var owner, var step))
        {
            queryBuilder.Push();
            Report(
                ConversionRecordKind.Failure,
                ProviderCommandOf(WithoutAsync(step)) is { } statement
                    ? CommandRefusal($"{owner}.{step}", statement)
                    : $"The query is handed to {owner}.{step}(), a step of LINQ called in its static form, which the reading does not read; the query that reaches the provider is composed by that call, so no artifact was generated.");
            ReportRefusedClauses(root, rewriter, node => query.Chain.Span.Contains(node.Span));
            queryBuilder.Pop();
            return;
        }

        TryDecompose(query.Chain, out var queryRoot, out var steps, out var rootExpression);

        // A chain that ends in a bulk command hands the provider no query but a statement that
        // writes, which is refused naming the call before anything is read over it, as a SQL
        // statement that is not a SELECT that reads is (decision 108) and EF Core's
        // Database.ExecuteSql… (decision 113).
        if (steps.FirstOrDefault(chainStep => ProviderCommandOf(WithoutAsync(chainStep.Name)) is not null) is { } command)
        {
            queryBuilder.Push();
            Report(ConversionRecordKind.Failure, CommandRefusal(command.Name, ProviderCommandOf(WithoutAsync(command.Name))!));
            ReportRefusedClauses(root, rewriter, node => query.Chain.Span.Contains(node.Span));
            queryBuilder.Pop();
            return;
        }

        // A root whose entity is a type parameter reads the table of whatever type the caller
        // supplies, which the text does not state: refused naming the parameter before anything
        // is read over it, so that no record speaks of a table T. One met inside the query - a
        // subquery, a joined sequence - refuses it once the query is read.
        if (TypeParameterRefusal(rootExpression!) is { } generic)
        {
            queryBuilder.Push();
            Report(ConversionRecordKind.Failure, generic);
            ReportRefusedClauses(root, rewriter, node => query.Chain.Span.Contains(node.Span));
            queryBuilder.Pop();
            return;
        }

        if (PlanClosingAggregate(steps, queryRoot is null ? null : MapFor(queryRoot.Name)) is { } closing)
        {
            // The aggregate a chain ends in is the aggregate over the whole result of the
            // chain (decision 242): the query of one row SQL writes without a grouping.
            var castInto = closing.Function == "AVG" ? TakeAverageCast() : null;
            EmitChain(
                queryRoot!,
                steps,
                () =>
                {
                    var value = AggregateOver(closing, castInto);

                    // A Sum of the provider is 0 over no rows, which the expression says
                    // (decision 155). The chain gives the one value no name, and a target
                    // that fills a row by the names of its columns needs one: it takes the
                    // name of the column aggregated, else of the call - names the source wrote.
                    queryBuilder.Project(
                        closing.Function == "SUM" && ProviderCoalescesSum ? CoalescedToZero(value) : value,
                        closing.Attribute == "*" ? closing.Terminal : closing.Attribute);
                },
                closing.ElementParameter);
        }
        else if (PlanWholeResultGroup(steps) is { } whole)
        {
            // The aggregates over the whole result written as a query (decision 246): the one
            // group is the form's, not the query's, so no grouping is recorded.
            EmitChain(queryRoot!, steps, () => ProjectWholeResult(whole), whole.Element);
        }
        else
        {
            EmitChain(queryRoot!, steps);
        }

        ReportWorkAroundTheQuery(query.Chain);

        foreach (var nested in genericRoots.Distinct().OrderBy(node => node.SpanStart))
        {
            Report(ConversionRecordKind.Failure, TypeParameterRefusal(nested)!);
        }

        var covered = followed.Prepend(query.Chain).ToList();
        ReportRefusedClauses(root, rewriter, node => covered.Any(read => read.Span.Contains(node.Span)));
    }

    /// <summary>
    /// What the member holding the query does besides handing it over, which the generated
    /// method - the query alone, its values parameters - does not hold: a value the query reads
    /// from a local the member computes before it (<c>var pattern = "%" + text.Trim() + "%"</c>,
    /// <c>var cutoff = clock.GetUtcNow()…</c>), which becomes a parameter the caller computes;
    /// a statement before the query that may return or throw without it - a guard -, and a
    /// condition the query stands under, which the caller then keeps. Neither changes the rows
    /// of the query for the values it is given, so each is a <c>Loss</c> of the query, by name.
    /// </summary>
    private void ReportWorkAroundTheQuery(ExpressionSyntax chain)
    {
        var locals = new HashSet<string>(StringComparer.Ordinal);
        // A name the reading synthesized (Find, a terminal's predicate) stands in no tree of
        // the unit and was declared by nothing in it.
        foreach (var name in capturedNames.Where(name => name.SyntaxTree == chain.SyntaxTree))
        {
            if (variables.DeclarationOf(name) is { Holder: QueryVariables.Holder.Local } declaration
                && locals.Add(name.Identifier.Text))
            {
                var computed = declaration.Writes.FirstOrDefault(write => write is not null);
                Report(
                    ConversionRecordKind.Loss,
                    $"The query reads '{name.Identifier.Text}', a local the member computes before the query{(computed is null ? string.Empty : $" as '{Abbreviated(computed)}'")}; the generated method takes it as a parameter, so its caller computes the value.",
                    QueryFeature.QueryParameter);
            }
        }

        SyntaxNode node = chain;
        while (node.Parent is { } parent && !IsMemberBody(parent))
        {
            switch (parent)
            {
                case BlockSyntax block when node is StatementSyntax statement:
                    foreach (var before in block.Statements.TakeWhile(candidate => candidate != statement).Where(MayEndTheMember))
                    {
                        Report(
                            ConversionRecordKind.Loss,
                            $"The member runs '{Abbreviated(before)}' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.");
                    }

                    break;

                case IfStatementSyntax conditional when node != conditional.Condition:
                    Report(
                        ConversionRecordKind.Loss,
                        $"The query stands under 'if ({Abbreviated(conditional.Condition)})', which the generated method does not hold; its caller decides whether the query runs.");
                    break;

                case ElseClauseSyntax { Parent: IfStatementSyntax conditional }:
                    Report(
                        ConversionRecordKind.Loss,
                        $"The query stands in the else of 'if ({Abbreviated(conditional.Condition)})', which the generated method does not hold; its caller decides whether the query runs.");
                    break;

                case SwitchSectionSyntax or SwitchExpressionArmSyntax or CatchClauseSyntax:
                    Report(
                        ConversionRecordKind.Loss,
                        $"The query stands in '{Abbreviated(parent)}', which the generated method does not hold; its caller decides whether the query runs.");
                    break;
            }

            node = parent;
        }

        static bool IsMemberBody(SyntaxNode node) => node is BaseMethodDeclarationSyntax or LocalFunctionStatementSyntax
            or AnonymousFunctionExpressionSyntax or AccessorDeclarationSyntax or PropertyDeclarationSyntax or TypeDeclarationSyntax;

        // A return, a throw, a yield break or a goto of the member itself - not one inside a
        // lambda or a local function the statement declares.
        static bool MayEndTheMember(StatementSyntax statement) => statement
            .DescendantNodesAndSelf(descend => !IsMemberBody(descend))
            .Any(inner => inner is ReturnStatementSyntax or ThrowStatementSyntax or ThrowExpressionSyntax or GotoStatementSyntax
                || (inner is YieldStatementSyntax yield && yield.IsKind(SyntaxKind.YieldBreakStatement)));

        static string Abbreviated(SyntaxNode written)
        {
            var text = string.Join(" ", written.ToString().Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries).Select(line => line.Trim()));
            return text.Length <= 80 ? text : text[..77] + "...";
        }
    }

    /// <summary>
    /// The static call of a LINQ step a query is handed to - <c>Queryable.Where(q, f)</c>,
    /// <c>Enumerable.ToList(q)</c>, the provider's own static form of its steps -, as an argument
    /// written directly or through the variable the query is kept in; null where it is handed to
    /// none. Such a call composes the query the provider gets, the way the step written as an
    /// extension does, and a query read without it would answer something else (decision 070):
    /// the whole table for a filter, rows for a count.
    /// </summary>
    private (string Owner, string Step)? StaticStepOver(ExpressionSyntax place)
    {
        return StepAt(place) ?? variables.ReadsOf(place).Select(StepAt).FirstOrDefault(step => step is not null);

        (string Owner, string Step)? StepAt(ExpressionSyntax value)
        {
            SyntaxNode node = value;

            while (node.Parent is ParenthesizedExpressionSyntax or CastExpressionSyntax)
            {
                node = node.Parent;
            }

            return node.Parent is ArgumentSyntax { Parent: ArgumentListSyntax { Parent: InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax call } } }
                   && (call.Expression switch
                   {
                       IdentifierNameSyntax type => type.Identifier.Text,
                       MemberAccessExpressionSyntax qualified => qualified.Name.Identifier.Text,
                       AliasQualifiedNameSyntax alias => alias.Name.Identifier.Text,
                       _ => null,
                   }) is { } owner
                   && (owner is "Queryable" or "Enumerable" or "AsyncEnumerable" || IsProviderStaticQueryClass(owner))
                ? (owner, call.Name.Identifier.Text)
                : null;
        }
    }

    /// <summary>
    /// The refusal of a bulk command (<see cref="ProviderCommandOf"/>), worded as the refusal of a
    /// SQL statement that is not a SELECT that reads (decision 108): the call is named as written,
    /// with the class of its static form where it is called so.
    /// </summary>
    private static string CommandRefusal(string call, string statement)
        => $"{call}() runs the query it is given as {statement}, which is not a SELECT that reads: it writes, and answers with the number of rows it wrote rather than with rows; the tool translates queries that read, so no artifact was generated.";

    /// <summary>
    /// Whether a static class of the provider's API holds the static form of its query steps -
    /// EF Core's <c>EntityFrameworkQueryableExtensions</c>, whose <c>ToListAsync</c> and
    /// <c>Include</c> may be called as <c>EntityFrameworkQueryableExtensions.ToListAsync(q)</c>.
    /// The default knows none.
    /// </summary>
    protected virtual bool IsProviderStaticQueryClass(string name) => false;

    /// <summary>
    /// Whether a lambda is a query the provider compiles - EF Core's <c>EF.CompileQuery</c>,
    /// whose lambda gets the context as its first parameter and is the query itself. Its body is
    /// a place where the unit hands the provider a query, and a member of that first parameter is
    /// a root, not the navigation a member of a lambda parameter is (decision 109). The default
    /// knows none: which API compiles a query is the wrapper's statement about its framework.
    /// </summary>
    protected virtual bool IsCompiledQuery(AnonymousFunctionExpressionSyntax lambda) => false;

    /// <summary>The name of the first parameter of a lambda or an anonymous method; null where it has none.</summary>
    private static string? FirstParameterOf(AnonymousFunctionExpressionSyntax function) => function switch
    {
        SimpleLambdaExpressionSyntax simple => simple.Parameter.Identifier.Text,
        ParenthesizedLambdaExpressionSyntax parenthesized => parenthesized.ParameterList.Parameters.FirstOrDefault()?.Identifier.Text,
        AnonymousMethodExpressionSyntax anonymous => anonymous.ParameterList?.Parameters.FirstOrDefault()?.Identifier.Text,
        _ => null,
    };

    private void ReportRefusedClauses(SyntaxNode root, QueryExpressionRewriter rewriter, Func<SyntaxNode, bool> belongs)
    {
        foreach (var (reason, feature, anchor) in rewriter.Refusals)
        {
            if (root.GetAnnotatedNodes(anchor).Any(belongs))
            {
                Report(ConversionRecordKind.Failure, reason, feature);
            }
        }
    }

    /// <summary>
    /// Whether a root written as a member of a name - <c>x.M</c>, the name bare or through
    /// <c>this</c> - is a navigation over objects in memory rather than a query root
    /// (decision 114). EF Core recognizes its root by position (decision 026), and the position
    /// says nothing about what stands behind the name; what decides in C# is the static type of
    /// <c>x.M</c> - an IQueryable binds Queryable.Where and builds a tree for the provider,
    /// anything else binds Enumerable.Where over objects in memory. The reading has no
    /// references, but it has what the unit states, and the first of these answers decides:
    /// x is an element variable (decision 109); x is a local holding what a run query returned;
    /// the unit declares the type of x and the member on it, and the member's declared type
    /// decides - the provider's root (a DbSet) is a root, an IQueryable is a query composed
    /// through the member, refused when it is read, anything else a navigation. Where the unit
    /// states none of it, the position holds.
    ///
    /// The answer is the unit's alone, so the entity pass, which asks the same search, gets the
    /// same one (decision 111). What the conversion's mapping knows about the type of x is asked
    /// only when the place is read (<see cref="RefusalOf"/>): the mapping may refuse a place,
    /// never make or unmake one. A root that is not a member of a name - a call, a member of
    /// the own instance - is no navigation here; the subclass decided it already.
    /// </summary>
    private bool IsNavigation(ExpressionSyntax rootExpression, out RootReceiver? receiver)
    {
        receiver = null;

        var (name, member) = rootExpression switch
        {
            MemberAccessExpressionSyntax { Expression: IdentifierNameSyntax head } access => (head, access.Name.Identifier.Text),
            MemberAccessExpressionSyntax { Expression: MemberAccessExpressionSyntax { Expression: ThisExpressionSyntax, Name: IdentifierNameSyntax head } } access
                => (head, access.Name.Identifier.Text),
            _ => ((IdentifierNameSyntax?)null, (string?)null),
        };

        if (name is null || member is null)
        {
            return false;
        }

        if (IsElementNavigation(rootExpression))
        {
            return true;
        }

        // A member of a name the unit declares as a set - orders.Local, the provider's view of
        // the entities it tracks - is the API of the set over objects in memory, no set of its
        // own (DeclaredSet).
        if (SetDeclarationOf(name) is not null)
        {
            return true;
        }

        var statement = variables.StatementAbout(name, member);

        if (statement.HoldsLoadedObjects)
        {
            return true;
        }

        if (statement.MemberType is { } memberType)
        {
            if (IsProviderQuerySource(memberType))
            {
                return false;
            }

            if (IsQueryable(memberType))
            {
                receiver = new RootReceiver(rootExpression.ToString(), statement.TypeName, memberType.ToString());
                return false;
            }

            return true;
        }

        receiver = new RootReceiver(rootExpression.ToString(), statement.TypeName, null);
        return false;
    }

    /// <summary>
    /// Whether a link of a chain is a step of a LINQ query: an operator of System.Linq, one of
    /// the executing terminals and their asynchronous forms, a step of the provider's own query
    /// API, or one of its bulk commands, which the reading refuses. A root known only by its
    /// position - <c>x.M</c>, where the unit says nothing of what <c>x</c> is - begins a query
    /// only in a chain that has such a step (decision 109 reads a LINQ chain):
    /// <c>Random.Shared.Next()</c>, <c>span.TotalHours.ToString()</c> and
    /// <c>scope.ServiceProvider.GetRequiredService&lt;T&gt;()</c> have the position and no LINQ
    /// at all, and read as queries they claimed tables named Shared, TotalHours and
    /// ServiceProvider. A root the unit declares as the provider's source, and a root that is
    /// a call, stay roots without one; so does a root a foreach enumerates, the enumeration
    /// being the step that runs it, and one handed over where the unit states a query type.
    /// </summary>
    private bool IsQueryStep(string name)
    {
        var bare = name.EndsWith("Async", StringComparison.Ordinal) ? name[..^"Async".Length] : name;
        return LinqOperators.Contains(bare) || IsProviderQueryStep(bare) || ProviderCommandOf(bare) is not null;
    }

    private static readonly HashSet<string> LinqOperators = new(StringComparer.Ordinal)
    {
        "Where", "Select", "SelectMany", "Join", "LeftJoin", "RightJoin", "GroupJoin", "GroupBy",
        "OrderBy", "OrderByDescending", "ThenBy", "ThenByDescending", "Order", "OrderDescending",
        "Skip", "Take", "SkipWhile", "TakeWhile", "SkipLast", "TakeLast", "Distinct", "DistinctBy",
        "Union", "UnionBy", "Concat", "Intersect", "IntersectBy", "Except", "ExceptBy", "Zip",
        "OfType", "Cast", "DefaultIfEmpty", "Reverse", "AsQueryable", "AsEnumerable",
        "First", "FirstOrDefault", "Single", "SingleOrDefault", "Last", "LastOrDefault",
        "ElementAt", "ElementAtOrDefault", "Count", "LongCount", "Sum", "Average", "Min", "Max",
        "MinBy", "MaxBy", "Aggregate", "Any", "All", "Contains",
        "ToList", "ToArray", "ToDictionary", "ToLookup", "ToHashSet",
    };

    /// <summary>
    /// A step of the provider's own query API that may stand in a chain without any operator
    /// of System.Linq - EF Core's <c>Include</c> or <c>AsNoTracking</c>. The default knows none.
    /// </summary>
    protected virtual bool IsProviderQueryStep(string name) => false;

    /// <summary>
    /// Why a place whose root is a member of a name is refused when it is read (decision 114),
    /// or null where it is read. A member the unit declares as an IQueryable is a query composed
    /// through the member: the provider gets a tree that starts with what the member returns,
    /// which the reading does not follow. A name whose type the unit states without declaring
    /// the member, and which the conversion maps as an entity, holds an entity, and a member of
    /// an entity is a navigation - an entity has no DbSet, the mark only the context bears
    /// (decision 111). Either way an artifact would be a query over a table named after the
    /// member, which the source does not pose.
    /// </summary>
    private string? RefusalOf(RootReceiver receiver)
    {
        if (receiver.Queryable is { } declared)
        {
            return receiver.Holder switch
            {
                QueryVariables.Holder.Parameter => $"The chain starts at '{receiver.Written}', a parameter the unit declares as {declared}: the query that reaches the provider begins with what the caller passes, which the text does not state; no artifact was generated.",
                QueryVariables.Holder.Local => $"The chain starts at '{receiver.Written}', a local the unit declares as {declared}: the query that reaches the provider begins with the value the local is given, which the reading does not follow; no artifact was generated.",
                _ => $"The chain starts at '{receiver.Written}', a member the unit declares as {declared}: the query that reaches the provider begins with what the member returns, which the reading does not follow; no artifact was generated.",
            };
        }

        if (receiver.StatedType is { } type
            && entityMaps?.Any(map => string.Equals(map.Entity?.Name, type, StringComparison.Ordinal)) == true)
        {
            return $"The chain starts at '{receiver.Written}', a member of a value the unit declares as '{type}', which this conversion maps as an entity: a member of an entity is a navigation over objects the code has loaded, which the provider does not translate, so the chain hands no query over; no artifact was generated.";
        }

        return null;
    }

    /// <summary>The name of a generic type as written, without its arguments, its qualifier or a nullable mark.</summary>
    private static string? GenericNameOf(TypeSyntax type) => (type is NullableTypeSyntax nullable ? nullable.ElementType : type) switch
    {
        GenericNameSyntax generic => generic.Identifier.Text,
        QualifiedNameSyntax { Right: GenericNameSyntax generic } => generic.Identifier.Text,
        AliasQualifiedNameSyntax { Name: GenericNameSyntax generic } => generic.Identifier.Text,
        _ => null,
    };

    /// <summary>
    /// Whether the root of a chain is a member of an element variable - a lambda parameter or a
    /// foreach variable - rather than of the context: <c>o.Lines</c> on an order the code
    /// loaded (decision 109). The first parameter of a query the provider compiles is its
    /// context, not an element (<see cref="IsCompiledQuery"/>).
    /// </summary>
    private bool IsElementNavigation(ExpressionSyntax rootExpression)
    {
        if (rootExpression is not MemberAccessExpressionSyntax { Expression: IdentifierNameSyntax head })
        {
            return false;
        }

        var name = head.Identifier.Text;

        foreach (var ancestor in rootExpression.Ancestors())
        {
            switch (ancestor)
            {
                case AnonymousFunctionExpressionSyntax compiled when IsCompiledQuery(compiled) && FirstParameterOf(compiled) == name:
                    return false;

                case SimpleLambdaExpressionSyntax lambda when lambda.Parameter.Identifier.Text == name:
                case ParenthesizedLambdaExpressionSyntax parenthesized when parenthesized.ParameterList.Parameters.Any(p => p.Identifier.Text == name):
                case AnonymousMethodExpressionSyntax anonymous when anonymous.ParameterList?.Parameters.Any(p => p.Identifier.Text == name) == true:
                case ForEachStatementSyntax loop when loop.Identifier.Text == name && loop.Statement.Span.Contains(rootExpression.Span):
                    return true;
            }
        }

        return false;
    }

    /// <summary>
    /// The parameter a member of a name in operand position stands for, where the name is not
    /// a row of the query (decision 083): <c>query.PageId</c> on the query object a handler
    /// receives, <c>o.Id</c> on the row a foreach loaded, <c>this._limit</c> - values from the
    /// enclosing scope, which the provider evaluates and binds as parameters, read as a bare
    /// name is and named by the path (<see cref="CapturedValueName"/>). The name is a row, and
    /// the member its column, where it is the parameter of a lambda around the expression -
    /// but not of a query the provider compiles, whose parameters are the query's - or an
    /// alias of the scope: a member of a joined row, the row a join is bringing in, an element
    /// of a group standing for the source. A type the unit declares (<c>Constants.MaxId</c>,
    /// a constant of an enum it declares) is no value of the scope, and its member keeps the
    /// reading it had. Null for all of those and for a chain deeper than a name and its member.
    /// </summary>
    private string? CapturedMemberName(MemberAccessExpressionSyntax member)
    {
        if (CapturedValueName(member) is not { } name)
        {
            return null;
        }

        // this._limit, this.query.PageId: a member of the instance is never a row.
        if (member.Expression is not IdentifierNameSyntax head)
        {
            return name;
        }

        var written = head.Identifier.Text;
        if (IsLambdaParameterAround(member, written)
            || AliasesInScope().Contains(written)
            || aliasSubstitutions.ContainsKey(written)
            || string.Equals(joiningRow?.Alias, written, StringComparison.OrdinalIgnoreCase)
            || variables.IsDeclaredType(written))
        {
            return null;
        }

        return name;
    }

    /// <summary>
    /// Whether a lambda around the node declares the name as a parameter: the name then
    /// stands for a row (or an element of a group) and its members are columns. The lambda of
    /// a query the provider compiles does not count: its parameters are the query's
    /// parameters, values the caller passes (<see cref="IsCompiledQuery"/>).
    /// </summary>
    private bool IsLambdaParameterAround(SyntaxNode node, string name)
    {
        foreach (var ancestor in node.Ancestors())
        {
            switch (ancestor)
            {
                case AnonymousFunctionExpressionSyntax compiled when IsCompiledQuery(compiled):
                    continue;

                case SimpleLambdaExpressionSyntax lambda when lambda.Parameter.Identifier.Text == name:
                case ParenthesizedLambdaExpressionSyntax parenthesized when parenthesized.ParameterList.Parameters.Any(p => p.Identifier.Text == name):
                case AnonymousMethodExpressionSyntax anonymous when anonymous.ParameterList?.Parameters.Any(p => p.Identifier.Text == name) == true:
                    return true;
            }
        }

        return false;
    }

    /// <summary>
    /// One link of the chain. <paramref name="RewrittenFrom"/> is the terminal a step stands
    /// in for (decision 103): a Take(1) that was First(), a Where that was the predicate of
    /// FirstOrDefault(predicate), so that a record about the step names what was written.
    /// </summary>
    /// <param name="Guard">The condition of the <c>if</c> under which the code adds the step to a query it composes in a variable (decision 241); null for a step every run takes.</param>
    private sealed record ChainStep(string Name, InvocationExpressionSyntax Node, string? RewrittenFrom = null, string? AfterVariable = null, ExpressionSyntax? Guard = null)
    {
        public string Written => RewrittenFrom ?? Name;
    }

    /// <summary>
    /// The links of a chain, with where the chain crossed a variable that holds a query
    /// (decision 112): <see cref="ChainStep.AfterVariable"/> on the first link written after
    /// it, and <see cref="EndsWithVariable"/> where nothing in the expression continues the
    /// variable - the chain is the variable's. Where a step past such a boundary has to read
    /// the rows of the variable as an intermediate result, the variable is the name the
    /// source gave them.
    /// </summary>
    private sealed class ChainSteps : List<ChainStep>
    {
        public ChainSteps()
        {
        }

        public ChainSteps(IEnumerable<ChainStep> steps)
            : base(steps)
        {
        }

        public string? EndsWithVariable { get; set; }
    }

    private bool TryDecompose(
        ExpressionSyntax expression,
        out LinqQueryRoot? root,
        out List<ChainStep> steps)
        => TryDecompose(expression, out root, out steps, out _);

    /// <summary>
    /// The chain from its root to its last link. A head that is a variable holding a query the
    /// text fixes is read on from the chain the variable holds (decision 109): the provider gets
    /// one tree composed of both, and the tool reads that tree, as it reads a query expression
    /// as the chain the language rewrites it into (decision 103). What a variable held is kept
    /// in <see cref="followed"/>, so that what was refused inside it is reported on this query.
    /// </summary>
    private bool TryDecompose(
        ExpressionSyntax expression,
        out LinqQueryRoot? root,
        out List<ChainStep> steps,
        out ExpressionSyntax? rootExpression,
        bool navigationIsRoot = false)
    {
        var chain = new ChainSteps();
        steps = chain;
        var current = expression;
        ExpressionSyntax? guard = null;

        while (true)
        {
            // Inside a lambda, a chain written from a row in scope - c.Orders.Any(…) - ranges
            // over a collection navigation of that row, not over a set of the context,
            // whatever the root recognizer makes of the two-identifier shape (decision 026
            // recognizes ctx.Customers by its position). The nested readers ask for it and
            // derive the source and the correlation from the relation (TryDecomposeNested).
            if (navigationIsRoot && IsNavigationOfRow(current, out _, out var navigation))
            {
                root = new LinqQueryRoot(navigation!);
                steps.Reverse();
                rootExpression = current;
                return true;
            }

            if (TryReadQueryRoot(current, out root))
            {
                steps.Reverse();
                rootExpression = current;
                NoteTypeParameter(current);
                return true;
            }

            // (from c in ctx.Customers select c).ToList(): the parentheses a query expression
            // needs before a terminal are no link of the chain.
            if (current is ParenthesizedExpressionSyntax parenthesized)
            {
                current = parenthesized.Expression;
                continue;
            }

            if (current is InvocationExpressionSyntax invocation
                && invocation.Expression is MemberAccessExpressionSyntax member)
            {
                steps.Add(new ChainStep(member.Name.Identifier.Text, invocation, Guard: guard));
                current = member.Expression;
                continue;
            }

            // A variable a query is composed in holds, at this read, the write before it, and
            // the steps of that write stand under the condition of its if (decision 241).
            if (current is IdentifierNameSyntax head && variables.TryFollow(head, out var held, out guard))
            {
                // The boundary of the variable, for a step that has to read its rows as an
                // intermediate result named after it (decision 112). The steps are collected
                // from the outermost in, so the last one so far is the first written after it.
                var name = head.Identifier.Text;
                if (chain.Count == 0)
                {
                    chain.EndsWithVariable ??= name;
                }
                else if (chain[^1].AfterVariable is null)
                {
                    chain[^1] = chain[^1] with { AfterVariable = name };
                }

                followed.Add(held!);
                current = held!;
                continue;
            }

            // A name the unit declares with the provider's source type, whose value the text
            // does not fix - a parameter DbSet<Order> orders, a field it never assigns -, is the
            // set of the entity the type argument names, whatever supplies the value: a DbSet
            // carries nothing composed over it, so the provider gets the tree Set<Order>() gives
            // (decisions 114 and 158). One holding a value the text fixes was followed above.
            if (DeclaredSet(current) is { } entity)
            {
                root = new LinqQueryRoot(entity);
                steps.Reverse();
                rootExpression = current;
                NoteTypeParameter(current);
                return true;
            }

            root = null;
            rootExpression = null;
            return false;
        }
    }

    /// <summary>Keeps a root whose entity is a type parameter, for the query being read to refuse.</summary>
    private void NoteTypeParameter(ExpressionSyntax rootExpression)
    {
        if (TypeParameterOf(rootExpression) is not null)
        {
            genericRoots.Add(rootExpression);
        }
    }

    /// <summary>
    /// The names the unit declares with the provider's source type - parameters, locals,
    /// fields, properties -, and those of them whose type argument is a type parameter in scope
    /// at the declaration. From the syntax alone: the model binds a name only where one of
    /// these is written.
    /// </summary>
    private (HashSet<string> Declared, HashSet<string> Generic) DeclaredSets(SyntaxNode root)
    {
        var declared = new HashSet<string>(StringComparer.Ordinal);
        var generic = new HashSet<string>(StringComparer.Ordinal);

        foreach (var node in root.DescendantNodes())
        {
            var (type, names) = node switch
            {
                ParameterSyntax { Type: { } parameterType } parameter => (parameterType, new[] { parameter.Identifier.Text }),
                VariableDeclarationSyntax declaration => (declaration.Type, declaration.Variables.Select(variable => variable.Identifier.Text).ToArray()),
                PropertyDeclarationSyntax property => (property.Type, new[] { property.Identifier.Text }),
                _ => ((TypeSyntax?)null, Array.Empty<string>()),
            };

            if (type is null || !IsProviderQuerySource(type))
            {
                continue;
            }

            declared.UnionWith(names);

            if (FirstTypeArgumentOf(type) is IdentifierNameSyntax argument && DeclarerOf(argument) is not null)
            {
                generic.UnionWith(names);
            }
        }

        return (declared, generic);
    }

    /// <summary>
    /// Whether the unit declares a name - bare, or a member of the own instance through
    /// <c>this</c> - with the provider's source type, and the declared type if so.
    /// </summary>
    private QueryVariables.Declaration? SetDeclarationOf(ExpressionSyntax name)
        => HeadName(name) is { } written
           && declaredSets.Contains(written)
           && variables.DeclarationOf(name) is { Type: { } type } declaration
           && IsProviderQuerySource(type)
            ? declaration
            : null;

    /// <summary>
    /// The entity of the set a chain starts at where its head is a name the unit declares with
    /// the provider's source type - a parameter, a local or a field declared
    /// <c>DbSet&lt;Order&gt;</c>, bare or through <c>this</c> - and whose value the text does not
    /// fix: the name is the set of the entity its type argument names, as <c>Set&lt;Order&gt;()</c>
    /// is. A local or a field the code writes more than once is a query composed at run time,
    /// refused where its values are kept (decision 109). Null for any other head.
    /// </summary>
    private string? DeclaredSet(ExpressionSyntax head)
    {
        if (SetDeclarationOf(head) is not { } declaration
            || (declaration.Holder is QueryVariables.Holder.Local or QueryVariables.Holder.Field
                && (declaration.Writes.Count > 1 || declaration.Writes.Contains(null))))
        {
            return null;
        }

        return FirstTypeArgumentOf(declaration.Type!) is { } argument ? NameOfEntity(argument) : null;
    }

    /// <summary>
    /// The type parameter a root names its entity by, and what declares it - <c>ctx.Set&lt;T&gt;()</c>
    /// or <c>session.Query&lt;T&gt;()</c> in a generic repository, a name declared
    /// <c>DbSet&lt;T&gt;</c> -; null for a root that names an entity. The provider reads the table
    /// of the type the caller supplies, which the text does not state.
    /// </summary>
    private (string Name, string Declarer)? TypeParameterOf(ExpressionSyntax rootExpression)
    {
        var argument = rootExpression switch
        {
            InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Name: GenericNameSyntax generic } } => generic.TypeArgumentList.Arguments.FirstOrDefault(),
            InvocationExpressionSyntax { Expression: GenericNameSyntax generic } => generic.TypeArgumentList.Arguments.FirstOrDefault(),
            IdentifierNameSyntax or MemberAccessExpressionSyntax { Expression: ThisExpressionSyntax }
                when HeadName(rootExpression) is { } written && genericSets.Contains(written) && SetDeclarationOf(rootExpression) is { } declaration
                => FirstTypeArgumentOf(declaration.Type!),
            _ => null,
        };

        return argument is IdentifierNameSyntax name && DeclarerOf(name) is { } declarer
            ? (name.Identifier.Text, declarer)
            : null;
    }

    /// <summary>The record that refuses a root whose entity is a type parameter; null for any other root.</summary>
    private string? TypeParameterRefusal(ExpressionSyntax rootExpression)
        => TypeParameterOf(rootExpression) is { } parameter
            ? $"The query reads '{rootExpression}', whose entity is '{parameter.Name}', a type parameter of '{parameter.Declarer}': the provider reads the table of whatever type the caller supplies for it, which the text does not state; no artifact was generated."
            : null;

    /// <summary>
    /// The type, method, local function or delegate whose type parameter a name is, as written
    /// with its type parameters - the nearest that declares one of that name, as C# binds it;
    /// null where none around the name does.
    /// </summary>
    private static string? DeclarerOf(IdentifierNameSyntax name)
    {
        foreach (var ancestor in name.Ancestors())
        {
            var (identifier, parameters) = ancestor switch
            {
                TypeDeclarationSyntax type => (type.Identifier, type.TypeParameterList),
                MethodDeclarationSyntax method => (method.Identifier, method.TypeParameterList),
                LocalFunctionStatementSyntax local => (local.Identifier, local.TypeParameterList),
                DelegateDeclarationSyntax @delegate => (@delegate.Identifier, @delegate.TypeParameterList),
                _ => (default(SyntaxToken), (TypeParameterListSyntax?)null),
            };

            if (parameters?.Parameters.Any(parameter => parameter.Identifier.Text == name.Identifier.Text) == true)
            {
                return identifier.Text + parameters;
            }
        }

        return null;
    }

    /// <summary>The name a head is written as, bare or as a member of the own instance through <c>this</c>; null for any other expression.</summary>
    private static string? HeadName(ExpressionSyntax name) => name switch
    {
        IdentifierNameSyntax identifier => identifier.Identifier.Text,
        MemberAccessExpressionSyntax { Expression: ThisExpressionSyntax, Name: IdentifierNameSyntax own } => own.Identifier.Text,
        _ => null,
    };

    /// <summary>The first type argument of a generic type as written, past a nullable mark and a qualifier; null for a type that has none.</summary>
    private static TypeSyntax? FirstTypeArgumentOf(TypeSyntax type) => (type is NullableTypeSyntax nullable ? nullable.ElementType : type) switch
    {
        GenericNameSyntax generic => generic.TypeArgumentList.Arguments.FirstOrDefault(),
        QualifiedNameSyntax { Right: GenericNameSyntax generic } => generic.TypeArgumentList.Arguments.FirstOrDefault(),
        AliasQualifiedNameSyntax { Name: GenericNameSyntax generic } => generic.TypeArgumentList.Arguments.FirstOrDefault(),
        _ => null,
    };

    private void EmitSource(LinqQueryRoot root, string? elementParameter)
    {
        if (root.Load is { } load)
        {
            EmitExplicitLoad(load, elementParameter);
            return;
        }

        sourceAlias = elementParameter
            ?? (root.Name.Length > 0 ? root.Name[..1].ToLowerInvariant() : "t");
        row = new EntityRow(sourceAlias, MapFor(root.Name));
        queryBuilder.From(ResolveTable(root.Name), sourceAlias);
    }

    /// <summary>
    /// The query the provider composes out of an explicit load (decision 115): the table of
    /// the navigation's target entity, filtered on the foreign key by the key of the entity in
    /// memory, which is a parameter - a value the query names and the call supplies (decision
    /// 083). The relation comes from the mapping as it does for a join along an association
    /// path (decision 101), and which side holds the key follows its role. What the mapping
    /// lacks refuses the place by name: a query emitted without the filter would return the
    /// whole table (decisions 053 and 070). The name of the parameter is the one thing made
    /// here - the property of the loaded entity whose value the provider binds -, and it is
    /// recorded as the convention it is.
    /// </summary>
    private void EmitExplicitLoad(ExplicitLoad load, string? elementParameter)
    {
        var resolved = ResolveExplicitLoad(load, out var failure);
        var target = resolved?.Target;

        sourceAlias = elementParameter
            ?? ((target?.Entity.Name ?? load.Navigation) is { Length: > 0 } name ? name[..1].ToLowerInvariant() : "t");
        row = new EntityRow(sourceAlias, target);

        if (resolved is null)
        {
            // The reading goes on over a placeholder, so that every other reason reaches the
            // caller at once; the failure keeps the artifact in.
            queryBuilder.From(load.Navigation ?? load.Api, sourceAlias);
            Report(ConversionRecordKind.Failure, failure!, QueryFeature.Filtering);
            return;
        }

        var (relation, owner, loaded, pairs) = resolved.Value;
        queryBuilder.From(Qualify(loaded, loaded.Table ?? loaded.Entity.Name), sourceAlias);
        queryBuilder.Where(ExplicitLoadCondition(relation, pairs, sourceAlias));

        var bound = pairs.Select(pair => relation.Role == RelationRole.Owning ? pair.Source.Property.Name : pair.Target.Property.Name);
        Report(
            ConversionRecordKind.Convention,
            $"The explicit load of '{load.Written}' is read as the query the provider composes: the rows of '{loaded.Entity.Name}' whose foreign key equals the key of the '{owner.Entity.Name}' in memory, bound as the parameter {Listed(bound)}, which the source does not name.",
            QueryFeature.QueryParameter);
    }

    /// <summary>
    /// The relation and the two entities an explicit load stands on, or null with the sentence
    /// that says what is missing (decision 115). The entity in memory is the one the unit
    /// states for the owner - the type argument of <c>Entry&lt;T&gt;</c>, the declared type of
    /// the name, the root of the run query a local holds the result of -, and where the unit
    /// states none, the one entity of the conversion that declares a navigation of the name.
    /// The mapping decides the translation of the place, never whether it is one.
    /// </summary>
    private (Relation Relation, EntityMap Owner, EntityMap Target, IReadOnlyList<ColumnPair> Pairs)? ResolveExplicitLoad(ExplicitLoad load, out string? failure)
    {
        const string consequence = "a query emitted without its filter would return the whole table; no artifact was generated.";

        if (load.Navigation is null)
        {
            failure = $"The explicit load '{load.Written}' names its navigation by an argument that is neither a lambda over the entity nor a string literal, so the text does not say which navigation is loaded; {consequence}";
            return null;
        }

        var owner = OwnerOfExplicitLoad(load, out var statedType);
        if (owner is null)
        {
            if (statedType is not null)
            {
                failure = $"The explicit load of '{load.Written}' needs the mapping of the entity '{statedType}' the unit states for '{load.Owner}', which is not part of the conversion, so no relation was there to derive the filter from; {consequence}";
                return null;
            }

            var declaring = (entityMaps ?? [])
                .Where(map => map.Relations.Any(relation => string.Equals(relation.SourceNavigationProperty, load.Navigation, StringComparison.OrdinalIgnoreCase)))
                .Select(map => map.Entity.Name)
                .ToList();

            failure = declaring.Count == 0
                ? $"The explicit load of '{load.Written}' starts from '{load.Owner}', whose type the unit does not state, and no entity of the conversion declares a navigation '{load.Navigation}', so no relation was there to derive the filter from; {consequence}"
                : $"The explicit load of '{load.Written}' starts from '{load.Owner}', whose type the unit does not state, and the navigation '{load.Navigation}' is declared by more than one entity of the conversion ({Listed(declaring)}), so the relation to derive the filter from is ambiguous; {consequence}";
            return null;
        }

        var relation = owner.Relations.FirstOrDefault(r =>
            string.Equals(r.SourceNavigationProperty, load.Navigation, StringComparison.OrdinalIgnoreCase));
        if (relation is null)
        {
            failure = $"The explicit load of '{load.Written}' names no association the mapping of '{owner.Entity.Name}' declares, so no relation was there to derive the filter from; {consequence}";
            return null;
        }

        if (relation.Cardinality == Cardinality.ManyToMany)
        {
            failure = $"The explicit load of '{load.Written}' crosses the many-to-many relation to '{relation.TargetEntity}', which would take a join over its junction entity, and that is not derived; {consequence}";
            return null;
        }

        var target = entityMaps?.FirstOrDefault(m =>
            string.Equals(m.Entity?.Name, relation.TargetEntity, StringComparison.OrdinalIgnoreCase));
        if (target is null)
        {
            failure = $"The explicit load of '{load.Written}' leads to the entity '{relation.TargetEntity}', which is not part of the conversion; {consequence}";
            return null;
        }

        if (RelationJoin.Uncarried(relation, owner, target) is { } uncarried)
        {
            failure = $"The explicit load of '{load.Written}' {uncarried}; {consequence}";
            return null;
        }

        var pairs = ColumnPairsOf(relation, owner, target);
        if (pairs.Count == 0)
        {
            queryBuilder.DemandRelation(owner, relation, target);
            failure = $"The explicit load of '{load.Written}' has no foreign key columns to derive its filter from: the relation to '{relation.TargetEntity}' states none and the database catalog supplied none; {consequence}";
            return null;
        }

        failure = null;
        return (relation, owner, target, pairs);
    }

    /// <summary>
    /// The column pairs a relation stands on: its own, or those of its counterpart on the far
    /// side where it states none - a collection read by EF Core's convention carries no columns
    /// of its own, the reference that points back holds the foreign key and the pairs with it,
    /// and both sides of one relation share the same pairs (decision 012). The counterpart is
    /// the relation of the target with the opposite role that points back at the entity, pinned
    /// by the inverse navigation where either side names it; more than one candidate names
    /// nothing. Empty where neither side states columns.
    /// </summary>
    private static IReadOnlyList<ColumnPair> ColumnPairsOf(Relation relation, EntityMap owner, EntityMap target)
    {
        // A join the source makes over other rows than the pairs say is not derived from them
        // (decisions 225, 226); the caller names why.
        if (RelationJoin.Uncarried(relation, owner, target) is not null)
        {
            return [];
        }

        if (relation.ColumnPairs.Count > 0)
        {
            return relation.ColumnPairs;
        }

        var candidates = target.Relations
            .Where(r => r.Role != relation.Role
                        && r.Cardinality != Cardinality.ManyToMany
                        && r.ColumnPairs.Count > 0
                        && string.Equals(r.TargetEntity, owner.Entity.Name, StringComparison.OrdinalIgnoreCase)
                        && (relation.InverseRelationName is null || string.Equals(r.SourceNavigationProperty, relation.InverseRelationName, StringComparison.OrdinalIgnoreCase))
                        && (r.InverseRelationName is null || string.Equals(r.InverseRelationName, relation.SourceNavigationProperty, StringComparison.OrdinalIgnoreCase)))
            .ToList();

        return candidates.Count == 1 ? candidates[0].ColumnPairs : [];
    }

    /// <summary>
    /// The mapping of the entity in memory an explicit load starts from (decision 115), in the
    /// order of the answers: the type argument of <c>Entry&lt;T&gt;</c>; what the unit states
    /// about the name - its declared type, or the root of the run query a local holds the
    /// result of; else the one entity of the conversion that declares the navigation. Null with
    /// the stated type where the unit states a type the conversion does not map, null without
    /// one where nothing decided.
    /// </summary>
    private EntityMap? OwnerOfExplicitLoad(ExplicitLoad load, out string? statedType)
    {
        statedType = load.StatedType;

        // order!, (order): the mark and the parentheses are no part of the name.
        var owner = load.Owner;
        while (true)
        {
            if (owner is PostfixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.SuppressNullableWarningExpression } suppressed)
            {
                owner = suppressed.Operand;
                continue;
            }

            if (owner is ParenthesizedExpressionSyntax parenthesized)
            {
                owner = parenthesized.Expression;
                continue;
            }

            break;
        }

        var name = owner switch
        {
            IdentifierNameSyntax identifier => identifier,
            MemberAccessExpressionSyntax { Expression: ThisExpressionSyntax, Name: IdentifierNameSyntax own } => own,
            _ => null,
        };

        if (statedType is null && name is not null)
        {
            var (typeName, loadedBy) = variables.EntityStatementAbout(name);

            if (loadedBy is not null && TryDecompose(loadedBy, out var loadingRoot, out _) && loadingRoot!.Load is null && MapFor(loadingRoot.Name) is { } loaded)
            {
                return loaded;
            }

            statedType = typeName;
        }

        if (statedType is { } stated)
        {
            return entityMaps?.FirstOrDefault(m => string.Equals(m.Entity?.Name, stated, StringComparison.OrdinalIgnoreCase));
        }

        var declaring = (entityMaps ?? [])
            .Where(map => map.Relations.Any(relation => string.Equals(relation.SourceNavigationProperty, load.Navigation, StringComparison.OrdinalIgnoreCase)))
            .ToList();

        return declaring.Count == 1 ? declaring[0] : null;
    }

    /// <summary>
    /// The filter of an explicit load over the alias of the target (decision 115): for an
    /// inverse relation - a collection, an inverse reference - the foreign key sits on the
    /// target and equals the key of the entity in memory; for an owning one the entity in
    /// memory holds the foreign key and the target's key equals it. The parameter is named
    /// after the property of the entity in memory whose value is bound, and typed by the
    /// column it is compared with, as every parameter is (decision 083).
    /// </summary>
    private static ConditionNode ExplicitLoadCondition(Relation relation, IReadOnlyList<ColumnPair> pairs, string targetAlias)
    {
        var conjuncts = pairs
            .Select(pair => relation.Role == RelationRole.Owning
                ? (ConditionNode)new ComparisonCondition(
                    QueryOperand.Column(targetAlias, pair.Target.ColumnName ?? pair.Target.Property.Name),
                    ComparisonOperator.Equal,
                    QueryOperand.Bound(QueryParameter.Named(pair.Source.Property.Name)))
                : new ComparisonCondition(
                    QueryOperand.Column(targetAlias, pair.Source.ColumnName ?? pair.Source.Property.Name),
                    ComparisonOperator.Equal,
                    QueryOperand.Bound(QueryParameter.Named(pair.Target.Property.Name))))
            .ToList();

        return conjuncts.Count == 1 ? conjuncts[0] : new LogicalCondition(LogicalOperator.And, conjuncts);
    }

    /// <summary>
    /// The parameter name of the chain's first lambda that ranges over source elements. The
    /// operand qualifiers read from lambda bodies are these names, so the source alias has
    /// to be the same name; the table's first letter is only the fallback for a chain that
    /// opens without such a lambda. Deriving the alias from the table alone broke exactly
    /// where C# forbids a nested lambda from reusing the enclosing parameter (decision 061):
    /// a subquery over the outer query's own table would have claimed the outer alias and
    /// with it the correlated references. A chain that opens with a join has such a lambda
    /// too - the outer key selector ranges over the source - and taking its name keeps the
    /// source alias apart from the one the result selector gives the joined row, which the
    /// first letter of the table (o for OrderLines, o for Orders) did not.
    ///
    /// A terminal aggregate is not a step of the chain, so its lambda is not seen here:
    /// <c>ctx.Products.Average(x =&gt; x.ListPrice)</c> has no step at all, and the caller
    /// that reads the aggregate supplies the parameter of its lambda as the fallback before
    /// the table's first letter, so that the nested scope keeps the name the source gave it
    /// instead of shadowing the outer alias with the table initial.
    /// </summary>
    private static string? FirstElementLambdaParameter(List<ChainStep> steps)
    {
        if (steps.Count == 0)
        {
            return null;
        }

        var first = steps[0];
        var arguments = first.Node.ArgumentList.Arguments;

        if (first.Name is "Join" or "LeftJoin" or "RightJoin")
        {
            return arguments.Count > 1 && arguments[1].Expression is SimpleLambdaExpressionSyntax outerKey
                ? outerKey.Parameter.Identifier.Text
                : null;
        }

        // The collection selector of SelectMany ranges over the source too (decision 101).
        if (first.Name is not ("Where" or "Select" or "OrderBy" or "OrderByDescending" or "GroupBy" or "SelectMany"))
        {
            return null;
        }

        return arguments.FirstOrDefault()?.Expression is SimpleLambdaExpressionSyntax lambda
            ? lambda.Parameter.Identifier.Text
            : null;
    }

    /// <summary>
    /// Emits one whole chain into its own subquery scope. A set-operation step closes the
    /// scope as the left operand, arms the operation and reads its argument as a chain of its
    /// own, recursively (rule Q12); whatever follows a set operation applies to the composed
    /// result, for which the representation has no slot, so it is reported instead of
    /// emitted - as a failure where dropping it would change which rows come back
    /// (decision 053), as a loss elsewhere.
    /// </summary>
    private void EmitChain(
        LinqQueryRoot root,
        List<ChainStep> steps,
        Action? beforeClose = null,
        string? elementParameter = null,
        Action? afterSource = null)
    {
        var enclosingGroupingKeys = groupingKeys;
        var enclosingGroupElement = groupElement;
        var enclosingRow = row;
        var enclosingProjected = scopeProjected;
        var enclosingProjectsRow = scopeProjectsRow;
        var enclosingProjections = scopeProjections;
        var enclosingImplicitJoins = implicitJoins;
        var enclosingKeysStandForTheRow = keysStandForTheRow;
        keysStandForTheRow = null;
        groupingKeys = [];
        groupElement = null;
        scopeProjected = false;
        scopeProjectsRow = false;
        scopeProjections = [];
        implicitJoins = new Dictionary<string, EntityRow>(StringComparer.OrdinalIgnoreCase);
        enclosingRows.Add(enclosingRow);

        try
        {
            EmitChainCore(root, steps, beforeClose, elementParameter, afterSource);
        }
        finally
        {
            groupingKeys = enclosingGroupingKeys;
            groupElement = enclosingGroupElement;
            keysStandForTheRow = enclosingKeysStandForTheRow;
            row = enclosingRow;
            scopeProjected = enclosingProjected;
            scopeProjectsRow = enclosingProjectsRow;
            scopeProjections = enclosingProjections;
            implicitJoins = enclosingImplicitJoins;
            enclosingRows.RemoveAt(enclosingRows.Count - 1);
        }
    }

    /// <summary>
    /// Whether the scope being read has projected columns - a Select or a result selector
    /// that named them - after which the lambdas of the chain range over the projected rows,
    /// which no clause of the scope can point at (decision 112). Saved and restored around a
    /// nested chain like the grouping keys.
    /// </summary>
    private bool scopeProjected;

    /// <summary>
    /// Whether the scope being read projects the whole row of one alias (<c>o.*</c>) - one side
    /// of a join, or the collection of a SelectMany -, which is a projection as much as named
    /// columns are. Saved and restored with <see cref="scopeProjected"/>.
    /// </summary>
    private bool scopeProjectsRow;

    /// <summary>The names the projection of the scope gave its columns, which an ordering after it may name.</summary>
    private List<string> scopeProjections = [];

    /// <summary>
    /// Whether the provider composes a query over the rows of a projection or a slice, which
    /// the representation carries as an intermediate result (decision 112). EF Core does and
    /// turns it into a derived table; NHibernate's provider translates into HQL, which has
    /// neither a derived table nor WITH, and the default reads no such composition.
    /// </summary>
    protected virtual bool ReadsIntermediateResults => false;

    /// <summary>
    /// Whether a step cannot be read in the scope it follows, because what it ranges over
    /// is the result of that scope (decision 112): a filter, a grouping, a join or another
    /// projection over projected rows; an ordering by anything but a projected column;
    /// after a slice, a step the slice does not commute with; after the collapse of
    /// DISTINCT, a step that reads differently before it. Only a scope that projected
    /// columns qualifies - over the whole entity those steps keep the reading they had.
    /// </summary>
    private bool SplitsTheScope(ChainStep step, bool sliced, bool distinct)
    {
        if (!scopeProjected)
        {
            return false;
        }

        switch (step.Name)
        {
            case "Where" or "GroupBy" or "Join" or "LeftJoin" or "RightJoin" or "SelectMany":
                return true;

            case "Select":
                return !(TryReadLambdaBody(step.Node, out var body)
                         && body is IdentifierNameSyntax identity
                         && LambdaParameterOf(step) == identity.Identifier.Text);

            case "OrderBy" or "OrderByDescending" or "ThenBy" or "ThenByDescending":
                if (ProjectedColumnOrdered(step) is null)
                {
                    return true;
                }

                break;
        }

        return (sliced && step.Name is not ("Skip" or "Take") && !CommutesWithPagination(step.Name))
               || (distinct && DoesNotCommuteWithDistinct(step.Name));
    }

    /// <summary>The projected column an ordering after the projection names - <c>p =&gt; p.Total</c> -, or null.</summary>
    private string? ProjectedColumnOrdered(ChainStep step)
        => TryReadLambdaBody(step.Node, out var body)
           && body is MemberAccessExpressionSyntax { Expression: IdentifierNameSyntax parameter } member
           && parameter.Identifier.Text == LambdaParameterOf(step)
           && scopeProjections.Contains(member.Name.Identifier.Text, StringComparer.Ordinal)
            ? member.Name.Identifier.Text
            : null;

    /// <summary>The parameter of the step's lambda that ranges over its rows: the outer key selector of a join, the first lambda of the rest.</summary>
    private static string? LambdaParameterOf(ChainStep step)
    {
        var arguments = step.Node.ArgumentList.Arguments;
        var lambda = step.Name is "Join" or "LeftJoin" or "RightJoin"
            ? (arguments.Count > 1 ? arguments[1].Expression : null)
            : arguments.FirstOrDefault()?.Expression;

        return lambda is SimpleLambdaExpressionSyntax simple ? simple.Parameter.Identifier.Text : null;
    }

    private void EmitChainCore(
        LinqQueryRoot root,
        List<ChainStep> steps,
        Action? beforeClose,
        string? elementParameter,
        Action? afterSource)
    {
        steps = ExpandFind(root, steps);
        steps = ExpandSingleRowTerminals(steps);
        var endsWithVariable = (steps as ChainSteps)?.EndsWithVariable;

        queryBuilder.Push();
        EmitSource(root, FirstElementLambdaParameter(steps) ?? elementParameter);

        // The correlation of a subquery over a collection navigation (TryDecomposeNested),
        // which needs the alias the source just took.
        afterSource?.Invoke();

        bool inSetOperation = false;
        bool distinct = false;
        RowCount? pendingOffset = null;
        RowCount? pendingLimit = null;
        string? refusedTerminal = null;

        // The chain ends in Distinct() and its rows are only counted (decision 243): taken
        // here, so that a chain nested in a lambda of this one does not see the flag.
        var countsDistinct = countsDistinctRows;
        countsDistinctRows = false;
        string? countedRows = null;

        // The distinct rows of an entity are its distinct keys: the key columns are projected
        // in the row's place, under the names of their properties, and the count stands over
        // the collapsed result. False, with the reason reported, where the key is not known.
        bool ProjectTheKeys(RowShape counted)
        {
            if (counted is not EntityRow { Alias: var alias, Map: var map })
            {
                Report(
                    ConversionRecordKind.Failure,
                    "Count() after Distinct() counts the distinct rows of a joined row, which is no single entity whose key could stand for them; no artifact was generated.",
                    QueryFeature.Aggregation);
                return false;
            }

            if (map?.PrimaryKey?.Parts is not { Count: > 0 } parts)
            {
                Report(
                    ConversionRecordKind.Failure,
                    $"Count() after Distinct() counts the distinct rows of '{alias}', which are its distinct keys, and the key of the entity behind it is not known; no artifact was generated.",
                    QueryFeature.Aggregation);
                return false;
            }

            foreach (var part in parts.OrderBy(p => p.Order))
            {
                var property = part.PropertyMap.Property.Name;
                queryBuilder.Project(alias, part.PropertyMap.ColumnName ?? property, property);
                scopeProjections.Add(property);
            }

            scopeProjected = true;
            countedRows = alias;
            return true;
        }

        // Pagination is recorded when the scope closes, so that Skip and Take collected
        // along the chain end up as one instruction in offset-then-limit normal form
        // (decision 060).
        void FlushPagination()
        {
            queryBuilder.Paginate(pendingOffset, pendingLimit);
            pendingOffset = pendingLimit = null;
        }

        // The scope read so far becomes an intermediate result of the query, and the chain
        // goes on in a scope of its own over it (decision 112): the name is the variable
        // that holds the rows where the chain crossed one, else the parameter the next step
        // gives them, and the alias of the new scope is that parameter - the name the
        // lambdas over the rows use. A variable read again - joined once and aggregated
        // once - is one definition, read once; a parameter name met twice would name two.
        bool SplitScope(string? name, bool fromVariable, string? alias)
        {
            if (!ReadsIntermediateResults)
            {
                Report(
                    ConversionRecordKind.Failure,
                    "The chain goes on past its projection or its slice with a step that ranges over their result, which this provider does not compose into a query; no artifact was generated.",
                    QueryFeature.IntermediateResult);
                scopeProjected = false;
                return false;
            }

            if (name is null)
            {
                Report(
                    ConversionRecordKind.Failure,
                    "The chain goes on past its projection or its slice with a step that ranges over their result and names it nowhere - no variable holds the rows and no lambda gives them a name -, and the representation does not invent one; no artifact was generated.",
                    QueryFeature.IntermediateResult);
                scopeProjected = false;
                return false;
            }

            FlushPagination();
            var body = queryBuilder.PopOperand();

            if (!queryBuilder.Defines(name))
            {
                queryBuilder.Define(name, body);
            }
            else if (!fromVariable)
            {
                Report(
                    ConversionRecordKind.Failure,
                    $"The chain names the rows of two intermediate results '{name}', and the representation names each once per query; no artifact was generated.",
                    QueryFeature.IntermediateResult);
            }

            queryBuilder.Push();
            sourceAlias = alias ?? name;
            row = new EntityRow(sourceAlias);
            queryBuilder.From(name, sourceAlias);
            groupingKeys = [];
            groupElement = null;
            scopeProjected = false;
            scopeProjectsRow = false;
            scopeProjections = [];
            return true;
        }

        bool HandleSkipOrTake(ChainStep step)
        {
            var argument = step.Node.ArgumentList.Arguments.FirstOrDefault()?.Expression;

            // A slice of a slice (decision 242). Where every count involved is a number the
            // text states, the two are one slice by arithmetic: Skip(m) after Take(n) leaves
            // the rows m … n-1 of the slice so far, a second Skip() adds to the offset, a
            // second Take() keeps the smaller limit. A count the caller binds makes the
            // composed count an expression, which the representation does not carry.
            if ((step.Name == "Skip" && pendingLimit is not null) || (step.Name == "Skip" ? pendingOffset : pendingLimit) is not null)
            {
                var stated = argument is LiteralExpressionSyntax { Token.Value: int number } && number >= 0 ? number : (int?)null;
                if (stated is not { } next || pendingOffset is { Value: null } || pendingLimit is { Value: null })
                {
                    Report(
                        ConversionRecordKind.Failure,
                        $"{step.Written}() slices a slice, and with a count the caller binds the composed slice has a computed count, which the query representation does not carry; no artifact was generated.",
                        QueryFeature.Pagination);
                    return false;
                }

                if (step.Name == "Take")
                {
                    pendingLimit = RowCount.Literal(Math.Min(pendingLimit!.Value!.Value, next));
                    return true;
                }

                if (pendingLimit is { Value: { } limit })
                {
                    if (limit - next <= 0)
                    {
                        Report(
                            ConversionRecordKind.Failure,
                            $"{step.Written}() after Take({limit}) skips every row the slice holds, so the query returns no row whatever the data; no artifact was generated.",
                            QueryFeature.Pagination);
                        return false;
                    }

                    pendingLimit = RowCount.Literal(limit - next);
                }

                pendingOffset = RowCount.Literal((pendingOffset?.Value ?? 0) + next);
                return true;
            }

            RowCount? count;

            // A value from the enclosing scope - a name or a member of one, query.PageSize -
            // is the parameter of that name, which is the shape a page size has in any real
            // chain (decision 085). It is the same reading the parser does in operand position
            // (decision 083); the scalar is the builder template's to fill in, and here it
            // comes from the clause.
            if (argument is not null && CapturedValueName(argument) is { } fromScope)
            {
                count = RowCount.Bound(QueryParameter.Named(fromScope));
            }
            else if (argument is LiteralExpressionSyntax literal && literal.Token.Value is int value && value >= 0)
            {
                count = RowCount.Literal(value);
            }
            else
            {
                Report(
                    ConversionRecordKind.Failure,
                    $"The argument of {step.Written}() is neither a non-negative integer literal nor a value from the enclosing scope, and a pagination the artifact does not carry would change which rows the query returns; no artifact was generated.",
                    QueryFeature.Pagination);
                return false;
            }

            if (step.Name == "Skip")
            {
                pendingOffset = count;
            }
            else
            {
                pendingLimit = count;
            }

            return true;
        }

        for (int i = 0; i < steps.Count; i++)
        {
            var step = steps[i];

            // The steps a terminal expanded into are one construct: once one of them is
            // refused, the rest would only repeat the refusal in other words.
            if (step.RewrittenFrom is not null && step.RewrittenFrom == refusedTerminal)
            {
                continue;
            }

            if (TryMapSetOperation(step.Name, out var operation))
            {
                var argument = step.Node.ArgumentList.Arguments.FirstOrDefault()?.Expression;
                if (argument is null || !TryDecompose(argument, out var innerRoot, out var innerSteps))
                {
                    Report(
                        ConversionRecordKind.Failure,
                        $"The argument of {step.Name}() is not a query chain, so the set operation could not be read; no artifact was generated.",
                        QueryFeature.SetOperation);
                    continue;
                }

                if (!inSetOperation)
                {
                    FlushPagination();
                    queryBuilder.Pop();
                }

                queryBuilder.SetOperation(operation);
                queryBuilder.Push();
                EmitChain(innerRoot!, innerSteps);
                queryBuilder.Pop();
                inSetOperation = true;
                continue;
            }

            if (inSetOperation)
            {
                ReportStepAfterSetOperation(step);
                continue;
            }

            // A step over the result of the scope so far reads it as an intermediate result
            // (decision 112); the refusals below are what remains for a scope that cannot.
            if (SplitsTheScope(step, pendingOffset is not null || pendingLimit is not null, distinct)
                && SplitScope(step.AfterVariable ?? LambdaParameterOf(step), step.AfterVariable is not null, LambdaParameterOf(step)))
            {
                distinct = false;
            }

            if (step.Name is "Skip" or "Take")
            {
                if (!HandleSkipOrTake(step))
                {
                    refusedTerminal = step.RewrittenFrom;
                }
                else if (step.Name == "Take" && step.RewrittenFrom is { } terminal && WithoutAsync(terminal) != "Find")
                {
                    ReportSingleRowTerminal(terminal);
                }

                continue;
            }

            // The representation carries pagination as the last relational operation, so a
            // step that does not commute with the slice cannot follow it: a filter moved in
            // front of the slice selects different rows (decision 060). Projection and
            // materialization commute and pass.
            if ((pendingOffset is not null || pendingLimit is not null) && !CommutesWithPagination(step.Name))
            {
                Report(
                    ConversionRecordKind.Failure,
                    $"{step.Written}() after Skip() or Take() does not commute with the slice, which the query representation carries only as the last operation; no artifact was generated.",
                    QueryFeature.Pagination);
                refusedTerminal = step.RewrittenFrom;
                continue;
            }

            if (step.Name == "Distinct")
            {
                if (countsDistinct && i == steps.Count - 1 && !scopeProjected)
                {
                    if (scopeProjectsRow)
                    {
                        Report(
                            ConversionRecordKind.Failure,
                            "Count() after Distinct() counts the distinct rows of a whole row the chain projected before a further step, where the keys cannot take the row's place any more; no artifact was generated.",
                            QueryFeature.Aggregation);
                        continue;
                    }

                    if (!ProjectTheKeys(row))
                    {
                        continue;
                    }
                }

                queryBuilder.Distinct();
                distinct = true;
                continue;
            }

            // The representation carries DISTINCT over the final projection (decision 073),
            // so a step that does not commute with the collapse cannot follow it: a
            // projection after it returns duplicates SELECT DISTINCT would fold, a grouping
            // or a join after it groups or multiplies other rows. Filters, orderings, the
            // slice and materialization commute and pass.
            if (distinct && DoesNotCommuteWithDistinct(step.Name))
            {
                Report(
                    ConversionRecordKind.Failure,
                    $"{step.Written}() after Distinct() does not commute with the collapse, which the query representation carries over the final projection; no artifact was generated.",
                    step.Name switch
                    {
                        "Select" => QueryFeature.Projection,
                        "GroupBy" => QueryFeature.Grouping,
                        _ => QueryFeature.Join,
                    });
                continue;
            }

            // The step just before the Distinct() of counted rows - a Select, or the result
            // selector of a join: where it hands over one whole row, the keys of that row are
            // projected in its place (decision 243).
            keysStandForTheRow = countsDistinct && i == steps.Count - 2 ? ProjectTheKeys : null;
            EmitStep(step, followsGrouping: i > 0 && steps[i - 1].Name == "GroupBy");
            keysStandForTheRow = null;
        }

        if (!inSetOperation)
        {
            // A terminal aggregate over projected rows - the maximum of counts - aggregates
            // the result of the scope, so it stands over that result (decision 112).
            if (beforeClose is not null && scopeProjected)
            {
                SplitScope(endsWithVariable ?? elementParameter ?? countedRows, endsWithVariable is not null, elementParameter ?? countedRows);
            }

            if (beforeClose is null)
            {
                ProjectTheRowPastImplicitJoins();
            }

            beforeClose?.Invoke();
            FlushPagination();
            queryBuilder.Pop();
        }
        else if (beforeClose is not null)
        {
            Report(
                ConversionRecordKind.Failure,
                "An aggregate over a set operation cannot be carried as a subquery; no artifact was generated.",
                QueryFeature.Subquery);
        }
    }

    private static bool CommutesWithPagination(string method) => method is
        "Select" or "ToList" or "ToArray" or "ToListAsync" or "ToArrayAsync"
        or "AsQueryable" or "AsNoTracking" or "AsNoTrackingWithIdentityResolution";

    /// <summary>
    /// The steps that read differently before and after a Distinct() (decision 073). An
    /// unknown step is not among them: it is refused by itself (decision 250).
    /// </summary>
    private static bool DoesNotCommuteWithDistinct(string method) => method is
        "Select" or "GroupBy" or "Join" or "LeftJoin" or "RightJoin" or "SelectMany";

    private static bool TryMapSetOperation(string method, out SetOperationType operation)
    {
        switch (method)
        {
            case "Union": operation = SetOperationType.Union; return true;
            case "Concat": operation = SetOperationType.UnionAll; return true;
            case "Intersect": operation = SetOperationType.Intersect; return true;
            case "Except": operation = SetOperationType.Except; return true;
            default: operation = default; return false;
        }
    }

    private void ReportStepAfterSetOperation(ChainStep step)
    {
        switch (step.Name)
        {
            // Materialisation and tracking say nothing about the query's structure.
            case "ToList":
            case "ToArray":
            case "ToListAsync":
            case "ToArrayAsync":
            case "AsQueryable":
            case "AsNoTracking":
            case "AsNoTrackingWithIdentityResolution":
                return;

            case "OrderBy":
            case "OrderByDescending":
            case "ThenBy":
            case "ThenByDescending":
            case "Reverse":
                Report(
                    ConversionRecordKind.Loss,
                    "An ordering applied after a set operation has no place in the query representation; it was dropped.",
                    QueryFeature.Ordering);
                return;

            case "Take":
            case "Skip":
                Report(
                    ConversionRecordKind.Failure,
                    $"{step.Written}() applied after a set operation cannot be carried, and dropping it would change which rows the query returns; no artifact was generated.",
                    QueryFeature.Pagination);
                return;

            case "Select":
                Report(
                    ConversionRecordKind.Loss,
                    "Select() applied after a set operation has no place in the query representation; the operands' own shape is kept.",
                    QueryFeature.Projection);
                return;

            // A Distinct() over the composed result is recorded beside the set operation;
            // what it means there - an identity, a UNION ALL turned UNION, or a refusal - is
            // the template's to say (decision 073).
            case "Distinct":
                queryBuilder.Distinct();
                return;

            case "Where":
            case "Join":
            case "LeftJoin":
            case "RightJoin":
            case "SelectMany":
            case "GroupBy":
                Report(
                    ConversionRecordKind.Failure,
                    $"{step.Written}() applied after a set operation cannot be carried, and dropping it would change which rows the query returns; no artifact was generated.",
                    step.Name switch
                    {
                        "Where" => QueryFeature.Filtering,
                        "GroupBy" => QueryFeature.Grouping,
                        _ => QueryFeature.Join,
                    });
                return;

            default:
                // The same enumeration as on the ordinary chain: a step that decides what
                // comes back is refused wherever it stands, and a set operation behind it
                // changes nothing about that.
                if ((ChangesTheRowSet(step.Name) ?? ProviderStepChangesTheRowSet(step.Name)) is { } feature)
                {
                    Report(
                        ConversionRecordKind.Failure,
                        $"{step.Name}() applied after a set operation decides what the query returns and the representation does not carry it; no artifact was generated.",
                        feature);
                    return;
                }

                if (LeavesTheRows(step.Name))
                {
                    ReportUnsupported(step.Name, null);
                    return;
                }

                RefuseUnknownStep(step.Name);
                return;
        }
    }

    private void EmitStep(ChainStep step, bool followsGrouping)
    {
        // Every step names the rows with a lambda parameter of its own, and only the first
        // one became the alias of the source. A later step that calls the same rows by
        // another name means the same alias, so its name stands for the alias while the step
        // is read - the qualifier used to be the parameter itself, an alias no clause
        // declared. A scope that grouped ranges over groups instead, and a joined row is
        // resolved through its members, so neither is touched.
        var parameter = groupingKeys.Count == 0 && row is EntityRow ? LambdaParameterOf(step) : null;
        var renamed = parameter is not null
                      && row is EntityRow { Alias: var alias }
                      && parameter != alias
                      && aliasSubstitutions.TryAdd(parameter, alias);

        try
        {
            EmitStepCore(step, followsGrouping);
        }
        finally
        {
            if (renamed)
            {
                aliasSubstitutions.Remove(parameter!);
            }
        }
    }

    private void EmitStepCore(ChainStep step, bool followsGrouping)
    {
        switch (step.Name)
        {
            // A Where directly after a GroupBy filters the groups, which is HAVING.
            case "Where" when followsGrouping:
                HandleHaving(step.Node);
                break;
            case "Where":
                HandleWhere(step.Node, step.Guard);
                break;

            case "Join":
                HandleJoin(step.Node, JoinKind.Inner);
                break;

            // EF Core 10 added explicit outer joins; before it, LINQ could only express
            // an inner join directly.
            case "LeftJoin":
                HandleJoin(step.Node, JoinKind.Left);
                break;
            case "RightJoin":
                HandleJoin(step.Node, JoinKind.Right);
                break;

            // A second `from` over a collection of the row: the join along an association
            // path, derived from the relation (decision 101).
            case "SelectMany":
                HandleSelectMany(step.Node);
                break;

            case "Select":
                HandleSelect(step.Node);
                break;

            case "OrderBy":
            case "ThenBy":
                HandleOrderBy(step.Node, asc: true);
                break;
            case "OrderByDescending":
            case "ThenByDescending":
                HandleOrderBy(step.Node, asc: false);
                break;

            // Reverse() after an ordering is the ordering with every key inverted, as EF Core
            // translates it (decision 250, EFCore/EFCoreReverseProviderTest); over rows without
            // an ordering, or where the provider translates no Reverse(), the source does not
            // run, and a slice after the step would take other rows from the uninverted order.
            case "Reverse":
                if (!ProviderTranslatesReverse)
                {
                    Report(
                        ConversionRecordKind.Failure,
                        "Reverse() is a step the LINQ provider of the source does not translate, so the source query does not run; no artifact was generated.",
                        QueryFeature.Ordering);
                }
                else if (!queryBuilder.ReverseOrdering())
                {
                    Report(
                        ConversionRecordKind.Failure,
                        "Reverse() stands over rows without an ordering, which the provider refuses to translate, so the source query does not run; no artifact was generated.",
                        QueryFeature.Ordering);
                }

                break;

            case "GroupBy":
                HandleGroupBy(step.Node);
                break;

            // Materialisation and tracking say nothing about the query's structure.
            case "ToList":
            case "ToArray":
            case "ToListAsync":
            case "ToArrayAsync":
            case "AsQueryable":
            case "AsNoTracking":
            case "AsNoTrackingWithIdentityResolution":
                break;

            default:
                // Last() is the one single-row terminal that is not a slice of the rows as
                // ordered: it is the first row of the reversed ordering, and reversing every
                // ordering key is a rewrite of another instruction, not of this step.
                if (WithoutAsync(step.Name) is "Last" or "LastOrDefault")
                {
                    Report(
                        ConversionRecordKind.Failure,
                        $"{step.Name}() selects the last row of the ordering, which the query representation could carry only by reversing every ordering key, and an artifact emitted without it would answer something else; no artifact was generated.",
                        QueryFeature.Pagination);
                    break;
                }

                if ((ChangesTheRowSet(step.Name) ?? ProviderStepChangesTheRowSet(step.Name)) is { } feature)
                {
                    Report(
                        ConversionRecordKind.Failure,
                        $"{step.Name}() decides what the query returns and the representation does not carry it, so an artifact emitted without it would answer something else; no artifact was generated.",
                        feature);
                    break;
                }

                // A step that has the query read every row whatever filter the provider puts on
                // an entity - EF Core's IgnoreQueryFilters() - reveals that the entity it starts
                // from has one, and the query ignores all of them (decision 222).
                if (ProviderStepIgnoresRowFilters(step.Node))
                {
                    queryBuilder.IgnoresRowFilters = true;
                    if (row is EntityRow { Map: { } filtered })
                    {
                        filtered.RowFilter ??= $"a global query filter, which {step.Name}() in a query over it reveals";
                    }
                }

                if (LeavesTheRows(step.Name))
                {
                    ReportUnsupported(step.Name, null);
                    break;
                }

                RefuseUnknownStep(step.Name);
                break;
        }
    }

    /// <summary>
    /// The steps known to leave the rows of the query as they are (decision 250): a conversion
    /// of the element type - <c>Cast</c>, <c>AsEnumerable</c> -, a materialization into a keyed
    /// collection of the same rows - <c>ToDictionary</c>, <c>ToLookup</c> -, the configuration of
    /// an awaited enumeration - <c>WithCancellation</c>, <c>ConfigureAwait</c> -, and the provider's
    /// own steps of loading, tracking, tagging and caching, which
    /// <see cref="ProviderStepLeavesTheRows"/> names. The artifact goes out without them, with
    /// a loss record. A step the reading does not know at all is not among them: it may filter,
    /// slice or reorder under a slice - <c>DistinctBy</c>, <c>TakeLast</c>, an extension method
    /// of the application whose body is not in the input -, and the reading cannot tell.
    /// </summary>
    private bool LeavesTheRows(string method)
        => WithoutAsync(method) is "Cast" or "AsEnumerable" or "ToDictionary" or "ToLookup" or "WithCancellation" or "ConfigureAwait"
           || ProviderStepLeavesTheRows(WithoutAsync(method));

    /// <summary>
    /// A step of the chain the reading does not know (decision 250, which replaces this part
    /// of decision 070): without knowing what it does, the reading cannot tell an artifact
    /// without it from one that returns other rows - an extension method of the application
    /// that slices, an operator of System.Linq the vocabulary does not carry -, so the query
    /// is refused, naming the step.
    /// </summary>
    private void RefuseUnknownStep(string method)
        => Report(
            ConversionRecordKind.Failure,
            $"The query calls {method}(), a step the reading does not know, so it cannot tell whether an artifact without it would return other rows; no artifact was generated.",
            null);

    /// <summary>
    /// Steps of <c>System.Linq</c> the representation does not carry and which nevertheless
    /// decide what comes back: a filter, a slice, a join, or a terminal that answers with one
    /// value instead of rows. Naming them is what decision 070 asks for - the enumeration
    /// used to stop at Where, Join, GroupBy, Skip and Take, so OfType() (a filter), Last()
    /// (the row of a reversed ordering) and a terminal Count() (a number instead of rows)
    /// fell through to the unknown step and left with a loss record while the artifact went
    /// out returning every row. The async forms EF Core adds are the same steps. First(),
    /// Single() and ElementAt() are not here: they are the slices the chain already carries,
    /// and the chain is expanded to say so before it is read (decision 103); Find() is the
    /// filter on the key with the slice, expanded the same way where the mapping states the
    /// key (<see cref="ExpandFind"/>), and is here for the chain that kept it. SelectMany()
    /// is not here either: it is the join along an association path, read from the relation
    /// (decision 101), and what it cannot be read as it refuses by itself. Null means the
    /// step is not one of them.
    /// </summary>
    private static QueryFeature? ChangesTheRowSet(string method) => WithoutAsync(method) switch
    {
        "OfType" or "Find" => QueryFeature.Filtering,
        "SkipWhile" or "TakeWhile" or "DefaultIfEmpty" => QueryFeature.Pagination,
        "Last" or "LastOrDefault" => QueryFeature.Pagination,
        "GroupJoin" or "Zip" => QueryFeature.Join,
        "Count" or "LongCount" or "Sum" or "Average" or "Min" or "Max" or "Aggregate" => QueryFeature.Aggregation,
        "Any" or "All" or "Contains" => QueryFeature.Filtering,
        _ => null,
    };

    private static string WithoutAsync(string method)
        => method.Length > 5 && method.EndsWith("Async", StringComparison.Ordinal) ? method[..^5] : method;

    /// <summary>
    /// Replaces a single-row terminal by the steps it is short for (decision 103): First(),
    /// FirstOrDefault(), Single() and SingleOrDefault() by Take(1), with the predicate form
    /// putting the predicate in a Where() first, exactly as First(predicate) is defined;
    /// ElementAt(n) and ElementAtOrDefault(n) by Skip(n).Take(1); the async forms EF Core
    /// adds alike. The rows the chain describes are the same. What the terminal adds - one
    /// object instead of a list, for Single() the check that there is no second row - is a
    /// fact of the calling code, which the representation does not describe (decision 065),
    /// so it is said in a convention record when the slice is recorded. Every step carries
    /// the terminal it stands in for, so that a refusal names what was written.
    /// </summary>
    private static List<ChainStep> ExpandSingleRowTerminals(List<ChainStep> steps)
    {
        ChainSteps? expanded = null;

        for (int i = 0; i < steps.Count; i++)
        {
            var step = steps[i];
            var terminal = WithoutAsync(step.Name);

            if (terminal is not ("First" or "FirstOrDefault" or "Single" or "SingleOrDefault" or "ElementAt" or "ElementAtOrDefault"))
            {
                expanded?.Add(step);
                continue;
            }

            expanded ??= new ChainSteps(steps.Take(i)) { EndsWithVariable = (steps as ChainSteps)?.EndsWithVariable };
            var receiver = ((MemberAccessExpressionSyntax)step.Node.Expression).Expression;

            // The boundary of a variable the terminal stood right after stays on the first
            // step it expands into (decision 112).
            var boundary = step.AfterVariable;

            if (terminal is "ElementAt" or "ElementAtOrDefault")
            {
                expanded.Add(new ChainStep("Skip", Synthesized(receiver, "Skip", step.Node.ArgumentList), step.Name, boundary));
                boundary = null;
            }
            else if (step.Node.ArgumentList.Arguments.FirstOrDefault(a => a.Expression is LambdaExpressionSyntax) is { } predicate)
            {
                // A cancellation token beside the predicate says nothing about the rows and
                // is left alone, as it is on ToListAsync().
                expanded.Add(new ChainStep(
                    "Where",
                    Synthesized(receiver, "Where", SyntaxFactory.ArgumentList(SyntaxFactory.SingletonSeparatedList(predicate))),
                    step.Name,
                    boundary));
                boundary = null;
            }

            expanded.Add(new ChainStep(
                "Take",
                Synthesized(receiver, "Take", SyntaxFactory.ArgumentList(SyntaxFactory.SingletonSeparatedList(
                    SyntaxFactory.Argument(SyntaxFactory.LiteralExpression(SyntaxKind.NumericLiteralExpression, SyntaxFactory.Literal(1)))))),
                step.Name,
                boundary));
        }

        return expanded ?? steps;
    }

    private static InvocationExpressionSyntax Synthesized(ExpressionSyntax receiver, string method, ArgumentListSyntax arguments)
        => SyntaxFactory.InvocationExpression(
            SyntaxFactory.MemberAccessExpression(SyntaxKind.SimpleMemberAccessExpression, receiver, SyntaxFactory.IdentifierName(method)),
            arguments);

    /// <summary>
    /// Replaces Find(key…) and FindAsync(key…) on the root by the steps they are short for,
    /// where the mapping of the entity states its key: Where(x =&gt; x.Key1 == key1 &amp;&amp; …)
    /// over the key parts in their order and Take(1), the shape FirstOrDefault(predicate)
    /// expands into (decision 103). The call is the provider's look-up of one row by its
    /// primary key: read as a step the representation does not carry, it was left out with a
    /// loss record and the artifact returned the whole table (decision 053). The key values
    /// are the arguments, or the elements of the one array among them with a cancellation
    /// token after it left alone, and each is read as any operand is - a value from the
    /// enclosing scope is the parameter of the same name (decision 083). What the call says
    /// beyond the rows - the look-up among the entities the context tracks before the
    /// database is asked, the one object instead of a list - is a fact of the calling code,
    /// named in a convention record. Without the key, or with another number of values than
    /// the key has parts, the row cannot be stated, and the call is refused by name: a query
    /// emitted without the filter returns the whole table (decision 070).
    /// </summary>
    private List<ChainStep> ExpandFind(LinqQueryRoot root, List<ChainStep> steps)
    {
        var index = steps.FindIndex(step => WithoutAsync(step.Name) == "Find");
        if (index < 0)
        {
            return steps;
        }

        var step = steps[index];
        var map = root.Load is null ? MapFor(root.Name) : null;
        var values = KeyValuesOf(step.Node);
        string? refusal = null;

        if (index != 0)
        {
            refusal = $"{step.Name}() stands after other steps of the chain, where it is no method of the set and the row it selects cannot be stated";
        }
        else if (map is null)
        {
            refusal = $"{step.Name}() selects the row of the primary key of '{root.Name}', whose entity mapping is not part of the conversion, so the filter on the key could not be derived";
        }
        else if (map.PrimaryKey is null)
        {
            refusal = $"{step.Name}() selects the row of the primary key of '{map.Entity.Name}', which the mapping does not state, so the filter on the key could not be derived";
        }
        else if (values.Count != map.PrimaryKey.Parts.Count)
        {
            var parts = map.PrimaryKey.Parts;
            refusal = $"{step.Name}() is handed {values.Count} key value{(values.Count == 1 ? "" : "s")} and the key of '{map.Entity.Name}' has {parts.Count} part{(parts.Count == 1 ? "" : "s")} ({Listed(parts.Select(p => p.PropertyMap.Property.Name))}), so the row it selects cannot be stated";
        }

        var expanded = new ChainSteps(steps.Take(index)) { EndsWithVariable = (steps as ChainSteps)?.EndsWithVariable };

        if (refusal is not null)
        {
            Report(
                ConversionRecordKind.Failure,
                $"{refusal}, and a query emitted without the filter would return the whole table; no artifact was generated.",
                QueryFeature.Filtering);
            expanded.AddRange(steps.Skip(index + 1));
            return expanded;
        }

        var keyParts = map!.PrimaryKey!.Parts;
        var names = keyParts.Select(part => part.PropertyMap.Property.Name).ToList();
        var parameter = ParameterOutside(map.Entity.Name, values);
        var element = SyntaxFactory.IdentifierName(parameter);
        var comparisons = keyParts
            .Select((part, i) => (ExpressionSyntax)SyntaxFactory.BinaryExpression(
                SyntaxKind.EqualsExpression,
                SyntaxFactory.MemberAccessExpression(SyntaxKind.SimpleMemberAccessExpression, element, SyntaxFactory.IdentifierName(names[i])),
                values[i]))
            .ToList();
        var body = comparisons.Skip(1).Aggregate(comparisons[0], (left, right) => SyntaxFactory.BinaryExpression(SyntaxKind.LogicalAndExpression, left, right));
        var predicate = SyntaxFactory.SimpleLambdaExpression(SyntaxFactory.Parameter(SyntaxFactory.Identifier(parameter)), body);

        var receiver = ((MemberAccessExpressionSyntax)step.Node.Expression).Expression;
        expanded.Add(new ChainStep(
            "Where",
            Synthesized(receiver, "Where", SyntaxFactory.ArgumentList(SyntaxFactory.SingletonSeparatedList(SyntaxFactory.Argument(predicate)))),
            step.Name,
            step.AfterVariable));
        expanded.Add(new ChainStep(
            "Take",
            Synthesized(receiver, "Take", SyntaxFactory.ArgumentList(SyntaxFactory.SingletonSeparatedList(
                SyntaxFactory.Argument(SyntaxFactory.LiteralExpression(SyntaxKind.NumericLiteralExpression, SyntaxFactory.Literal(1)))))),
            step.Name));
        expanded.AddRange(steps.Skip(index + 1));

        Report(
            ConversionRecordKind.Convention,
            $"{step.Name}() is carried as the filter on the key of '{map.Entity.Name}' ({Listed(names)}) with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
            QueryFeature.Filtering);

        return expanded;
    }

    /// <summary>
    /// The key values handed to Find(): its arguments, or the elements of the array its first
    /// argument is - <c>FindAsync(new object[] { a, b }, token)</c> - with a cancellation token
    /// after the array left alone.
    /// </summary>
    private static IReadOnlyList<ExpressionSyntax> KeyValuesOf(InvocationExpressionSyntax node)
    {
        var arguments = node.ArgumentList.Arguments.Select(argument => argument.Expression).ToList();

        if (arguments.Count is 1 or 2 && ArrayElementsOf(arguments[0]) is { } elements)
        {
            return elements;
        }

        return arguments;
    }

    private static IReadOnlyList<ExpressionSyntax>? ArrayElementsOf(ExpressionSyntax expression) => expression switch
    {
        ImplicitArrayCreationExpressionSyntax implicitArray => [.. implicitArray.Initializer.Expressions],
        ArrayCreationExpressionSyntax { Initializer: { } initializer } => [.. initializer.Expressions],
        CollectionExpressionSyntax collection when collection.Elements.All(element => element is ExpressionElementSyntax)
            => [.. collection.Elements.Cast<ExpressionElementSyntax>().Select(element => element.Expression)],
        _ => null,
    };

    /// <summary>
    /// A lambda parameter for the row of the entity that none of the values mentions and no
    /// row in scope has: the first letter of the entity, numbered from 2 while taken - the
    /// same way the source would be aliased without a lambda.
    /// </summary>
    private string ParameterOutside(string entity, IReadOnlyList<ExpressionSyntax> values)
    {
        var taken = AliasesInScope();
        var derived = entity.Length > 0 ? entity[..1].ToLowerInvariant() : "t";
        var candidate = derived;
        for (int n = 2; taken.Contains(candidate) || aliasSubstitutions.ContainsKey(candidate) || values.Any(value => Mentions(value, candidate)); n++)
        {
            candidate = derived + n;
        }

        return candidate;
    }

    /// <summary>
    /// The convention record of a single-row terminal read as a slice (decision 103): the
    /// artifact says Take(1) where the source said First(), and what the source said beyond
    /// the rows is named, because the artifact does not carry it.
    /// </summary>
    private void ReportSingleRowTerminal(string terminal)
    {
        var slice = WithoutAsync(terminal) is "ElementAt" or "ElementAtOrDefault" ? "Skip(n).Take(1)" : "Take(1)";
        var beyondTheRows = WithoutAsync(terminal) is "Single" or "SingleOrDefault"
            ? "the check that the query yields no second row"
            : "that the caller receives it as a single value rather than as a list of one";

        Report(
            ConversionRecordKind.Convention,
            $"{terminal}() is carried as {slice}, which selects the same row; {beyondTheRows} is a fact of the calling code, not of the query, and the artifact does not carry it.",
            QueryFeature.Pagination);
    }

    /// <summary>
    /// A step known to leave the rows as they are (<see cref="LeavesTheRows"/>), which the
    /// representation does not carry: the artifact goes out without it, and the record says
    /// the call was left out.
    /// </summary>
    private void ReportUnsupported(string method, QueryFeature? feature)
        => Report(
            ConversionRecordKind.Loss,
            $"The query calls {method}(), which the query representation does not carry; the call was left out.",
            feature);

    private void HandleWhere(InvocationExpressionSyntax node, ExpressionSyntax? guard = null)
    {
        if (!TryReadLambdaBody(node, out var body))
        {
            Report(
                ConversionRecordKind.Failure,
                "A Where() whose argument is not a lambda cannot be read, and a query emitted without its filter would return different rows; no artifact was generated.",
                QueryFeature.Filtering);
            return;
        }

        var condition = ReadCondition(body!);
        if (condition is null)
        {
            // Silence here used to lose the whole predicate, then a loss record let the
            // query go out without it; both returned rows the source excluded (decision 070).
            Refuse($"predicate '{body}'", "a query emitted without its filter would return different rows", QueryFeature.Filtering);
            return;
        }

        // A filter the code adds under an if (decision 241): the rows are those the predicate
        // holds for, or all of them where the condition of the if does not hold - one
        // condition, whose first half reads only values the caller supplies. An implicit join
        // the predicate would make inner stays as it was: without the filter its rows are kept.
        if (guard is not null)
        {
            var absent = ReadGuard(guard, holds: false);
            if (absent is null)
            {
                Report(
                    ConversionRecordKind.Failure,
                    $"The filter '{body}' is added to the query only if '{guard}' holds, and that condition is not one the query representation reads over the values the caller supplies - a test for null, of a flag, of an empty text, a comparison with a number, and their conjunctions -, so the query that reaches the provider is composed at run time; no artifact was generated.",
                    QueryFeature.Filtering);
                return;
            }

            queryBuilder.Where(absent is LogicalCondition { Operator: LogicalOperator.Or } either ? Or([.. either.Operands, condition]) : Or(absent, condition));
            return;
        }

        queryBuilder.Where(condition);

        foreach (var alias in ImplicitJoinsAFilterMakesInner(body!, ImplicitJoinsCrossedBy))
        {
            MakeImplicitJoinInner(alias);
        }
    }

    /// <summary>
    /// The condition of an <c>if</c> under which the code adds a filter (decision 241), as a
    /// condition over the values the caller supplies that is true exactly where the C#
    /// condition holds - or, with <paramref name="holds"/> false, exactly where it does not.
    /// C# decides it in two values and SQL has three, so every comparison carries its test
    /// for NULL and the negation is taken by polarity, never written as NOT. What is read: a
    /// test for null (<c>== null</c>, <c>is null</c>, <c>HasValue</c> and their negations), a
    /// flag, <c>string.IsNullOrEmpty</c>, a comparison of a value with a number or a boolean,
    /// and <c>&amp;&amp;</c>, <c>||</c> and <c>!</c> over them. A text compared with a text is
    /// not: C# compares it by ordinal and the database by its collation. Null for anything
    /// else, and for a value that is no parameter of the query.
    /// </summary>
    private ConditionNode? ReadGuard(ExpressionSyntax guard, bool holds)
    {
        guard = Unparenthesized(guard);

        QueryOperand? Supplied(ExpressionSyntax value)
            => CapturedValueName(Unparenthesized(value)) is not null && ReadOperand(Unparenthesized(value)) is { IsParameter: true, Parameter.IsCollection: false } parameter ? parameter : null;

        // A value the unit declares with a type that holds no null - bool, int - needs no
        // test for one; any other, and one the unit does not declare, may be null.
        bool HoldsNoNull(ExpressionSyntax value)
            => variables.DeclarationOf(Unparenthesized(value))?.Type is PredefinedTypeSyntax { Keyword.Text: not ("string" or "object") }
                or IdentifierNameSyntax { Identifier.Text: "DateTime" or "DateTimeOffset" or "DateOnly" or "TimeOnly" or "TimeSpan" or "Guid" };

        ConditionNode Compared(ExpressionSyntax written, QueryOperand value, ComparisonOperator op, QueryOperand constant)
            => HoldsNoNull(written)
                ? new ComparisonCondition(value, holds ? op : op.Negated(), constant)
                : holds
                    ? And(IsNotNull(value), new ComparisonCondition(value, op, constant))
                    : Or(IsNull(value), new ComparisonCondition(value, op.Negated(), constant));

        switch (guard)
        {
            case PrefixUnaryExpressionSyntax negation when negation.IsKind(SyntaxKind.LogicalNotExpression):
                return ReadGuard(negation.Operand, !holds);

            case BinaryExpressionSyntax junction when junction.IsKind(SyntaxKind.LogicalAndExpression) || junction.IsKind(SyntaxKind.LogicalOrExpression):
                {
                    if (ReadGuard(junction.Left, holds) is not { } left || ReadGuard(junction.Right, holds) is not { } right)
                    {
                        return null;
                    }

                    return junction.IsKind(SyntaxKind.LogicalAndExpression) == holds ? And(left, right) : Or(left, right);
                }

            case IsPatternExpressionSyntax { Pattern: ConstantPatternSyntax { Expression: var constant } } tested when IsNullLiteral(constant):
                return Supplied(tested.Expression) is { } isNull ? (holds ? IsNull(isNull) : IsNotNull(isNull)) : null;

            case IsPatternExpressionSyntax { Pattern: UnaryPatternSyntax { Pattern: ConstantPatternSyntax { Expression: var constant } } } tested when IsNullLiteral(constant):
                return Supplied(tested.Expression) is { } isNotNull ? (holds ? IsNotNull(isNotNull) : IsNull(isNotNull)) : null;

            case MemberAccessExpressionSyntax { Name.Identifier.Text: "HasValue" } hasValue:
                return Supplied(hasValue.Expression) is { } valued ? (holds ? IsNotNull(valued) : IsNull(valued)) : null;

            case InvocationExpressionSyntax
            {
                Expression: MemberAccessExpressionSyntax { Name.Identifier.Text: "IsNullOrEmpty", Expression: var owner },
                ArgumentList.Arguments: [{ Expression: var text }],
            } when owner.ToString() is "string" or "String":
                {
                    if (Supplied(text) is not { } value)
                    {
                        return null;
                    }

                    // The empty text by a comparison the padding of SQL does not blur: a text
                    // of spaces equals '' there, and with a character after it does not.
                    var mark = QueryOperand.Value(QueryConstant.Of("x", ScalarType.String));
                    var marked = QueryOperand.Computed(QueryExpression.Binary(ExpressionOperator.Concat, value, mark));
                    return holds
                        ? Or(IsNull(value), new ComparisonCondition(marked, ComparisonOperator.Equal, mark))
                        : And(IsNotNull(value), new ComparisonCondition(marked, ComparisonOperator.NotEqual, mark));
                }

            case BinaryExpressionSyntax comparison when MapOperator(comparison.Kind()) is { } op && op.IsRelational():
                {
                    var (side, other, oriented) = IsNullLiteral(comparison.Left) || comparison.Left is LiteralExpressionSyntax
                        ? (comparison.Right, comparison.Left, op.Mirrored())
                        : (comparison.Left, comparison.Right, op);

                    if (Supplied(side) is not { } value)
                    {
                        return null;
                    }

                    if (IsNullLiteral(other))
                    {
                        return oriented switch
                        {
                            ComparisonOperator.Equal => holds ? IsNull(value) : IsNotNull(value),
                            ComparisonOperator.NotEqual => holds ? IsNotNull(value) : IsNull(value),
                            _ => null,
                        };
                    }

                    return other is LiteralExpressionSyntax { Token.Value: bool or int or long or decimal or double or float } literal
                        ? Compared(side, value, oriented, QueryOperand.Value(ReadConstant(literal)))
                        : null;
                }

            default:
                // A flag: true exactly where it is set, which a nullable one is not when it is null.
                return Supplied(guard) is { } flag ? Compared(guard, flag, ComparisonOperator.Equal, BooleanConstant(true)) : null;
        }
    }

    /// <summary>
    /// The aliases of the implicit joins the reference path <paramref name="expression"/>
    /// crosses, in order, as the reading made them in this body (decision 148); empty where
    /// the expression is no path through a reference or crosses no join - a path to a
    /// foreign key reads the column of its holder.
    /// </summary>
    private IReadOnlyList<string> ImplicitJoinsCrossedBy(ExpressionSyntax expression)
    {
        if (PathOf(Unparenthesized(expression)) is not { Count: >= 3 } path || HeadOf(path, out var index) is not { } current)
        {
            return [];
        }

        var crossed = new List<string>();
        for (; index < path.Count - 1; index++)
        {
            if (!implicitJoins.TryGetValue($"{current.Alias}.{path[index]}", out var joined))
            {
                break;
            }

            crossed.Add(joined.Alias);
            current = joined;
        }

        return crossed;
    }

    /// <summary>
    /// Turns the implicit join under <paramref name="alias"/> inner for the whole body
    /// (decision 220): its row is no longer optional for what the body reads after, and the
    /// join the query builder recorded becomes inner wherever it stands.
    /// </summary>
    private void MakeImplicitJoinInner(string alias)
    {
        foreach (var (key, joined) in implicitJoins.ToList())
        {
            if (joined.Optional && string.Equals(joined.Alias, alias, StringComparison.OrdinalIgnoreCase))
            {
                implicitJoins[key] = joined with { Optional = false };
                queryBuilder.NarrowJoinToInner(alias);
            }
        }
    }

    /// <summary>
    /// Refuses the artifact for a clause the condition tree cannot carry (decision 070). A
    /// query emitted without its filter, join or grouping returns different rows, which is
    /// the line decision 053 drew for the builders; the parser holds it on the way in, over
    /// the same channel, so no artifact comes out. Reading goes on afterwards so that every
    /// reason reaches the caller at once.
    /// </summary>
    private void Refuse(string clause, string consequence, QueryFeature feature)
    {
        var (what, category) = unread ?? ("a construct the condition tree cannot carry", (QueryFeature?)null);
        unread = null;

        Report(
            ConversionRecordKind.Failure,
            $"The {clause} uses {what}, and {consequence}; no artifact was generated.",
            category ?? feature);
    }

    private void HandleJoin(InvocationExpressionSyntax node, JoinKind kind)
    {
        // A join both filters and multiplies, so a query emitted without one returns
        // different rows (decisions 065 and 070): refused, never dropped.
        var args = node.ArgumentList.Arguments;
        if (args.Count < 3)
        {
            Report(
                ConversionRecordKind.Failure,
                "A join with too few arguments cannot be read, and a query emitted without its join would return different rows; no artifact was generated.",
                QueryFeature.Join);
            return;
        }

        // The inner sequence is a root the wrapper recognizes before it is a name, as the head
        // of a chain is (decision 185): ctx.Categories is the set the context declares, whatever
        // the name says, and only a sequence no wrapper reads as a root is taken by its name.
        string rightName = TryReadQueryRoot(args[0].Expression, out var innerRoot) && innerRoot!.Load is null
            ? innerRoot.Name
            : NameOfSource(args[0].Expression);
        string rightTable = ResolveTable(rightName);
        var rightMap = MapFor(rightName);

        // A filter on the joined sequence - ctx.Messages.Where(m => …), what the EF Core target
        // writes for a part of the condition that names the joined row alone - is a part of
        // the join's condition, read into it after the keys (decision 113).
        List<SimpleLambdaExpressionSyntax> filters = [];
        if (args[0].Expression is InvocationExpressionSyntax filtered)
        {
            if (!TryReadFilteredSequence(filtered, "joined sequence of the join", out var filteredRoot, out filters))
            {
                return;
            }

            rightName = filteredRoot!.Name;
            rightTable = ResolveTable(rightName);
            rightMap = MapFor(rightName);
        }

        // A variable that holds a query is the inner sequence of the join: the rows it holds,
        // an intermediate result named after it (decision 112). A variable that holds the
        // bare root is that table.
        if (args[0].Expression is IdentifierNameSyntax variable
            && variables.TryFollow(variable, out var held)
            && TryDecompose(held!, out var heldRoot, out var heldSteps))
        {
            if (heldSteps.Count == 0)
            {
                rightName = heldRoot!.Name;
                rightTable = ResolveTable(rightName);
                rightMap = MapFor(rightName);
            }
            else if (DefineVariable(variable.Identifier.Text, held!, heldRoot!, heldSteps) is { } definition)
            {
                rightTable = definition;
                rightMap = null;
            }
            else
            {
                return;
            }
        }
        else if (DeclaredSet(args[0].Expression) is not null
                 && TryDecompose(args[0].Expression, out var declaredRoot, out _))
        {
            // A name declared as a set is the table of its entity, whatever the name says.
            rightName = declaredRoot!.Name;
            rightTable = ResolveTable(rightName);
            rightMap = MapFor(rightName);
        }

        var selector = args.Count > 3 ? args[3].Expression as ParenthesizedLambdaExpressionSyntax : null;
        string rightAlias = JoinedAlias(selector, rightTable);

        if (args[1].Expression is not SimpleLambdaExpressionSyntax outer
            || args[2].Expression is not SimpleLambdaExpressionSyntax inner
            || outer.Body is not ExpressionSyntax outerBody
            || inner.Body is not ExpressionSyntax innerBody)
        {
            Report(
                ConversionRecordKind.Failure,
                "A join whose key selectors are not lambdas cannot be read, and a query emitted without its join would return different rows; no artifact was generated.",
                QueryFeature.Join);
            return;
        }

        // The joined table's columns are named by its mapping before the result selector puts
        // its row into the scope.
        ConditionNode? onCondition;
        joiningRow = new EntityRow(rightAlias, rightMap);
        try
        {
            onCondition = BuildJoinCondition(outerBody, innerBody, sourceAlias, rightAlias);
            if (onCondition is null)
            {
                Report(
                    ConversionRecordKind.Failure,
                    "A join whose key selectors do not pair up column for column has no shape the query representation carries, and a query emitted without its join would return different rows; no artifact was generated.",
                    QueryFeature.Join);
                return;
            }

            if (filters.Count > 0)
            {
                if (ReadFilters(filters, rightAlias, "joined sequence of the join") is not { } filter)
                {
                    return;
                }

                var conjuncts = new List<ConditionNode>();
                Flatten(onCondition, LogicalOperator.And, conjuncts);
                Flatten(filter, LogicalOperator.And, conjuncts);
                onCondition = new LogicalCondition(LogicalOperator.And, conjuncts);
            }
        }
        finally
        {
            joiningRow = null;
        }

        queryBuilder.Join(kind, sourceAlias, rightTable, onCondition, rightAlias);
        if (kind is JoinKind.Right or JoinKind.Full)
        {
            row = MadeOptional(row);
        }

        ReadResultSelector(selector, new EntityRow(rightAlias, rightMap, Optional: kind is JoinKind.Left or JoinKind.Full), "join");
    }

    /// <summary>
    /// The steps of a sequence a join reads its rows from (decision 113): a query root, or a
    /// variable that holds one, filtered by any number of Where calls, which are what the
    /// filters are. A step that does anything else - a projection, an ordering, a slice -
    /// makes the sequence a query of its own, which the representation carries only when a
    /// variable names it (decision 112), so it is refused by name; until then the call was
    /// taken for the name of a table. False when refused, the reason on the channel.
    /// </summary>
    private bool TryReadFilteredSequence(
        ExpressionSyntax sequence,
        string what,
        out LinqQueryRoot? root,
        out List<SimpleLambdaExpressionSyntax> filters)
    {
        filters = [];

        if (!TryDecompose(sequence, out root, out var steps))
        {
            Report(
                ConversionRecordKind.Failure,
                $"The {what}, '{sequence}', is not a chain over a query root, and a query emitted without its join would return different rows; no artifact was generated.",
                QueryFeature.Join);
            return false;
        }

        foreach (var step in steps)
        {
            if (step.Name is "AsNoTracking" or "AsNoTrackingWithIdentityResolution" or "AsQueryable")
            {
                continue;
            }

            if (step.Name == "Where"
                && step.Node.ArgumentList.Arguments.Count == 1
                && step.Node.ArgumentList.Arguments[0].Expression is SimpleLambdaExpressionSyntax { Body: ExpressionSyntax } lambda)
            {
                filters.Add(lambda);
                continue;
            }

            Report(
                ConversionRecordKind.Failure,
                $"The {what} calls {step.Written}(), which makes it a query of its own rather than a filtered table; the representation carries such a query only under the name of a variable that holds it (decision 112), and a query emitted without it would return different rows; no artifact was generated.",
                QueryFeature.IntermediateResult);
            return false;
        }

        return true;
    }

    /// <summary>
    /// The filters of a joined sequence as one condition over the joined row: each lambda's
    /// parameter stands for the row's alias while its body is read, and every other row is
    /// reached as it is anywhere in the step - through the row of the chain, or as a
    /// correlated reference (decision 061). Null when a filter cannot be read, refused by
    /// name, because a join emitted without a part of its condition returns different rows
    /// (decision 070).
    /// </summary>
    private ConditionNode? ReadFilters(List<SimpleLambdaExpressionSyntax> filters, string rightAlias, string what)
    {
        var conjuncts = new List<ConditionNode>();

        foreach (var filter in filters)
        {
            var parameter = filter.Parameter.Identifier.Text;
            var shadowed = aliasSubstitutions.TryGetValue(parameter, out var previous);
            aliasSubstitutions[parameter] = rightAlias;

            ConditionNode? condition;
            try
            {
                condition = ReadCondition((ExpressionSyntax)filter.Body);
            }
            finally
            {
                if (shadowed)
                {
                    aliasSubstitutions[parameter] = previous!;
                }
                else
                {
                    aliasSubstitutions.Remove(parameter);
                }
            }

            if (condition is null)
            {
                Refuse($"filter '{filter.Body}' of the {what}", "a query emitted without a part of its join condition would return different rows", QueryFeature.Join);
                return null;
            }

            Flatten(condition, LogicalOperator.And, conjuncts);
        }

        return conjuncts.Count == 1 ? conjuncts[0] : new LogicalCondition(LogicalOperator.And, conjuncts);
    }

    /// <summary>
    /// The query a variable holds, read as an intermediate result named after the variable
    /// (decision 112) - once per query, so that a variable joined here and aggregated in a
    /// subquery elsewhere is one definition. The chain is read as a scope of its own that
    /// sees no row of the query around it, as a definition does not. Null when the provider
    /// does not compose a query over another, having reported why.
    /// </summary>
    private string? DefineVariable(string name, ExpressionSyntax held, LinqQueryRoot root, List<ChainStep> steps)
    {
        if (queryBuilder.Defines(name))
        {
            return name;
        }

        if (!ReadsIntermediateResults)
        {
            Report(
                ConversionRecordKind.Failure,
                $"The join reads the query the variable '{name}' holds as its inner sequence, which this provider does not compose into a query; no artifact was generated.",
                QueryFeature.IntermediateResult);
            return null;
        }

        var outerRow = row;
        var outerAlias = sourceAlias;
        var outerRows = enclosingRows.ToList();
        enclosingRows.Clear();
        row = new JoinedRow(new Dictionary<string, RowShape>(StringComparer.Ordinal));

        followed.Add(held);

        queryBuilder.Push();
        EmitChain(root, steps);
        var body = queryBuilder.PopOperand();

        row = outerRow;
        sourceAlias = outerAlias;
        enclosingRows.Clear();
        enclosingRows.AddRange(outerRows);

        queryBuilder.Define(name, body);
        return name;
    }

    /// <summary>
    /// <c>SelectMany(c =&gt; c.Orders, (c, o) =&gt; …)</c>, which is what a second <c>from</c>
    /// over a collection of the row rewrites to (decision 103): the join along an
    /// association path, in the shape LINQ writes it (decision 101, paper rule Q7). The
    /// predicate is not in the query but in the mapping, so it is derived from the relation
    /// the navigation names - FK(left) = PK(right) over its column pairs - and the join
    /// reaches the builder in the very shape a Join with key selectors takes; the result
    /// selector is read as a join's. What the maps of the conversion do not hold is refused
    /// by name and never guessed (decision 067), because a query emitted without its join
    /// would return different rows (decision 070). A SelectMany whose collection is not a
    /// navigation from the row - a second source, so a cross join - stays refused as the
    /// comma join is in T-SQL and HQL.
    /// </summary>
    private void HandleSelectMany(InvocationExpressionSyntax node)
    {
        var args = node.ArgumentList.Arguments;
        const string consequence = "a query emitted without its join would return different rows; no artifact was generated.";

        if (args.Count is < 1 or > 2
            || args[0].Expression is not SimpleLambdaExpressionSyntax collection
            || collection.Body is not ExpressionSyntax collectionBody)
        {
            Report(
                ConversionRecordKind.Failure,
                $"SelectMany() whose collection selector is not a lambda over the row cannot be read, and {consequence}",
                QueryFeature.Join);
            return;
        }

        // A chain over a query root filtered by a condition over the row - what the EF Core
        // target writes for a join whose condition names both rows other than as keys - is
        // that join (decision 113), and a bare query root is the cross join (decision 196). A
        // chain whose root is a member of the row is a navigation, and stays the association
        // path's to read below.
        if (TryDecompose(collectionBody, out _, out _, out var rootExpression)
            && !(PathOf(rootExpression!) is [var head, ..] && head == collection.Parameter.Identifier.Text))
        {
            HandleCorrelatedSelectMany(collectionBody, args.Count > 1 ? args[1].Expression as ParenthesizedLambdaExpressionSyntax : null, args.Count);
            return;
        }

        var path = PathOf(collectionBody);
        if (path is not { Count: >= 2 } || path[0] != collection.Parameter.Identifier.Text)
        {
            Report(
                ConversionRecordKind.Failure,
                $"SelectMany() over '{collectionBody}', which is neither an association path from the row nor a query root, is not a join the query representation carries, and {consequence}",
                QueryFeature.Join);
            return;
        }

        var written = string.Join('.', path);
        var association = ResolveAssociation(path, written, out var failure);
        if (association is null)
        {
            Report(ConversionRecordKind.Failure, failure!, QueryFeature.Join);
            return;
        }

        var (relation, owner, target, pairs) = association;
        var rightTable = Qualify(target, target.Table ?? relation.TargetEntity);
        var selector = args.Count > 1 ? args[1].Expression as ParenthesizedLambdaExpressionSyntax : null;
        var rightAlias = JoinedAlias(selector, rightTable);
        var joined = new EntityRow(rightAlias, target);

        queryBuilder.Join(JoinKind.Inner, sourceAlias, rightTable, AssociationCondition(relation, pairs, owner.Alias, rightAlias), rightAlias);

        // Without a result selector the rows are the collection's alone: one side of the
        // join, which is the shape the representation does not carry (decision 048), so it
        // is said and the whole joined row is materialized, as for a selector that names
        // one side.
        if (args.Count == 1)
        {
            // The rows of the collection alone: the whole-row projection of the joined alias.
            queryBuilder.Project(QueryOperand.Column(rightAlias, "*"));
            scopeProjectsRow = true;
            row = joined;
            return;
        }

        ReadResultSelector(selector, joined, "SelectMany()");
    }

    /// <summary>
    /// <c>SelectMany(c =&gt; ctx.Messages.Where(m =&gt; …), (c, m) =&gt; …)</c>: the rows of a query
    /// root for which a condition over both rows holds, which is a join with that condition
    /// (decision 113) - an inner one, and a left one where <c>DefaultIfEmpty()</c> keeps the
    /// row that found no match. The condition is the filters of the collection read as one,
    /// the collection's parameter reaching the row of the chain as every lambda of a step
    /// does, and the result selector is read as a join's. Without a filter the collection is
    /// a second source, which is the cross join the representation carries (decision 196) -
    /// what a second <c>from</c> over a query root rewrites to -, unless DefaultIfEmpty()
    /// makes it an outer join without a condition, which has no shape; any other step makes
    /// it a query of its own.
    /// </summary>
    private void HandleCorrelatedSelectMany(ExpressionSyntax chain, ParenthesizedLambdaExpressionSyntax? selector, int arguments)
    {
        var kind = JoinKind.Inner;
        var collection = chain;
        if (chain is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Name.Identifier.Text: "DefaultIfEmpty" } defaulted, ArgumentList.Arguments.Count: 0 })
        {
            kind = JoinKind.Left;
            collection = defaulted.Expression;
        }

        if (!TryReadFilteredSequence(collection, "collection of SelectMany()", out var root, out var filters))
        {
            return;
        }

        if (filters.Count == 0 && kind == JoinKind.Left)
        {
            Report(
                ConversionRecordKind.Failure,
                $"SelectMany() over '{collection}' with DefaultIfEmpty() is an outer join of a second source with no condition over the row, which the query representation does not carry, and a query emitted without its join would return different rows; no artifact was generated.",
                QueryFeature.Join);
            return;
        }

        var rightTable = ResolveTable(root!.Name);
        var rightAlias = JoinedAlias(selector, rightTable);

        ConditionNode? condition = null;
        if (filters.Count > 0)
        {
            condition = ReadFilters(filters, rightAlias, "collection of SelectMany()");
            if (condition is null)
            {
                return;
            }
        }
        else
        {
            kind = JoinKind.Cross;
        }

        var joined = new EntityRow(rightAlias, MapFor(root.Name), Optional: kind == JoinKind.Left);
        queryBuilder.Join(kind, sourceAlias, rightTable, condition, rightAlias);

        // Without a result selector the rows are the collection's alone, as over an
        // association path above.
        if (arguments == 1)
        {
            // The rows of the collection alone: the whole-row projection of the joined alias.
            queryBuilder.Project(QueryOperand.Column(rightAlias, "*"));
            scopeProjectsRow = true;
            row = joined;
            return;
        }

        ReadResultSelector(selector, joined, "SelectMany()");
    }

    private sealed record AssociationJoin(Relation Relation, EntityRow Owner, EntityMap Target, IReadOnlyList<ColumnPair> Pairs);

    /// <summary>
    /// The relation a navigation path names, or null with the sentence that says what the
    /// maps of the conversion are missing (decision 101) - the same four sentences the HQL
    /// and JPQL parsers say, because the maps are the same and so is what is missing. The
    /// path starts at the lambda parameter, goes through the members of the joined row where
    /// there is one, and ends with the one navigation; a longer one crosses an intermediate
    /// association the model does not carry as a path. A many-to-many relation stands on its
    /// junction entity (decision 005), so a path across it would be two joins and an invented
    /// alias - a stated limit, refused by name.
    /// </summary>
    private AssociationJoin? ResolveAssociation(List<string> path, string written, out string? failure)
    {
        const string consequence = "a query emitted without its join would return different rows; no artifact was generated.";

        // Through the joined row to the entity row the navigation is written from.
        RowShape? shape = row;
        var index = 1;
        while (index < path.Count - 1 && shape is JoinedRow joinedRow && joinedRow.Members.TryGetValue(path[index], out var member))
        {
            shape = member;
            index++;
        }

        if (shape is not EntityRow owner)
        {
            failure = $"The join along the association path '{written}' does not start from a row of an entity in scope, so no relation was there to derive the join condition from; {consequence}";
            return null;
        }

        if (path.Count - index > 1)
        {
            failure = $"The join along the path '{written}' crosses more than one association, and exactly one association is read from a row; {consequence}";
            return null;
        }

        var navigation = path[^1];
        if (owner.Map is null)
        {
            failure = $"The join along the association path '{written}' needs the mapping of the entity behind '{owner.Alias}', which is not part of the conversion, so no relation was there to derive the join condition from; {consequence}";
            return null;
        }

        var relation = owner.Map.Relations.FirstOrDefault(r =>
            string.Equals(r.SourceNavigationProperty, navigation, StringComparison.OrdinalIgnoreCase));
        if (relation is null)
        {
            failure = $"The join along the association path '{written}' names no association the mapping of '{owner.Map.Entity.Name}' declares, so no relation was there to derive the join condition from; {consequence}";
            return null;
        }

        if (relation.Cardinality == Cardinality.ManyToMany)
        {
            failure = $"The join along the association path '{written}' crosses the many-to-many relation to '{relation.TargetEntity}', which would take two joins over its junction entity, and that is not derived; {consequence}";
            return null;
        }

        var target = entityMaps?.FirstOrDefault(m =>
            string.Equals(m.Entity?.Name, relation.TargetEntity, StringComparison.OrdinalIgnoreCase));
        if (target is null)
        {
            failure = $"The join along the association path '{written}' leads to the entity '{relation.TargetEntity}', which is not part of the conversion; {consequence}";
            return null;
        }

        if (RelationJoin.Uncarried(relation, owner.Map, target) is { } uncarried)
        {
            failure = $"The join along the association path '{written}' {uncarried}; {consequence}";
            return null;
        }

        var pairs = ColumnPairsOf(relation, owner.Map, target);
        if (pairs.Count == 0)
        {
            queryBuilder.DemandRelation(owner.Map, relation, target);
            failure = $"The join along the association path '{written}' has no foreign key columns to derive its condition from: the relation to '{relation.TargetEntity}' states none and the database catalog supplied none; {consequence}";
            return null;
        }

        failure = null;
        return new AssociationJoin(relation, owner, target, pairs);
    }

    /// <summary>
    /// FK(left) = PK(right) over the column pairs, in their order (decision 101). Which alias
    /// holds the foreign key follows the role of the relation: the entity behind the path
    /// for an owning one, the joined entity for an inverse one - and a collection navigation
    /// is the inverse side, so the key sits on the joined entity. The same derivation the
    /// JPQL parser makes; it is written here again because this layer reads C# and knows no
    /// JPA (S1).
    /// </summary>
    private static ConditionNode AssociationCondition(Relation relation, IReadOnlyList<ColumnPair> pairs, string pathAlias, string joinAlias)
    {
        var (keyHolder, referenced) = relation.Role == RelationRole.Owning
            ? (pathAlias, joinAlias)
            : (joinAlias, pathAlias);

        var conjuncts = pairs
            .Select(pair => (ConditionNode)new ComparisonCondition(
                QueryOperand.Column(keyHolder, pair.Source.ColumnName ?? pair.Source.Property.Name),
                ComparisonOperator.Equal,
                QueryOperand.Column(referenced, pair.Target.ColumnName ?? pair.Target.Property.Name)))
            .ToList();

        return conjuncts.Count == 1 ? conjuncts[0] : new LogicalCondition(LogicalOperator.And, conjuncts);
    }

    /// <summary>
    /// The alias of the joined table: the name the result selector gives the joined row -
    /// <c>(ol, o) =&gt; …</c> names it o, and o is what the steps after the join then write
    /// - unless the scope has that alias already, and the table's own name otherwise, made
    /// unique the same way. Until the selector was read the alias was always the table's,
    /// so a source that wrote <c>o.CustomerId</c> came out as <c>customerorders.CustomerId</c>.
    /// </summary>
    private string JoinedAlias(ParenthesizedLambdaExpressionSyntax? selector, string rightTable)
    {
        var taken = AliasesInScope();

        if (selector?.ParameterList.Parameters.Count == 2)
        {
            var named = selector.ParameterList.Parameters[1].Identifier.Text;
            if (!taken.Contains(named))
            {
                return named;
            }
        }

        var derived = (rightTable.Split('.').LastOrDefault() ?? rightTable).ToLowerInvariant();
        var candidate = derived;
        for (int n = 2; taken.Contains(candidate); n++)
        {
            candidate = derived + n;
        }

        return candidate;
    }

    /// <summary>
    /// Reads the fourth argument of a join, the result selector, which says what the joined
    /// row carries from here on. Both rows under whatever names - <c>(ol, o) =&gt; new { ol, o
    /// }</c>, or <c>(x, a) =&gt; new { x.ol, x.o, a }</c> after a second join, which is the
    /// shape the EF Core builder writes - is the whole joined row, exactly what the
    /// representation materializes for a join with no projection, so nothing is recorded
    /// and only the row is shaped for the steps that follow. Columns in the selector are the
    /// projection of the query. A row left out, or a whole row beside columns, is a shape
    /// the representation does not carry: the row set is the same, the columns are not, so
    /// it is a loss with the artifact (decision 070), and it is said (decision 048).
    /// </summary>
    private void ReadResultSelector(ParenthesizedLambdaExpressionSyntax? selector, EntityRow joined, string what)
    {
        if (selector is null
            || selector.ParameterList.Parameters.Count != 2
            || selector.Body is not ExpressionSyntax body)
        {
            Report(
                ConversionRecordKind.Loss,
                $"The result selector of the {what} is not a lambda over the two rows, so the shape it materializes was not read; the whole joined row is materialized instead.",
                QueryFeature.Projection);
            row = new JoinedRow(new Dictionary<string, RowShape>(StringComparer.Ordinal));
            return;
        }

        var bindings = new Dictionary<string, RowShape>(StringComparer.Ordinal)
        {
            [selector.ParameterList.Parameters[0].Identifier.Text] = row,
            [selector.ParameterList.Parameters[1].Identifier.Text] = joined,
        };

        var reach = AliasesOf(row);
        reach.Add(joined.Alias);

        row = ReadMaterializedShape(
            body,
            (ExpressionSyntax expression, out RowShape? endsOnRow, out (string Alias, string Column)? endsOnColumn)
                => TryResolveBound(expression, bindings, out endsOnRow, out endsOnColumn),
            reach,
            $"result selector of the {what}");
    }

    /// <summary>
    /// Reads what a selector materializes - a result selector, or a Select after a join -
    /// as rows and columns. Rows only, all of them, is the whole joined row under the names
    /// the selector gave, and no projection; columns only is the projection; a row left out
    /// or a row beside columns is reported and the columns still projected. Returns the row
    /// the lambdas after the selector range over: what it composed, or a row with no members
    /// after a projection, because the representation has no clause to point at a projected
    /// member through.
    /// </summary>
    private RowShape ReadMaterializedShape(ExpressionSyntax body, Resolve resolve, HashSet<string> reach, string clause)
    {
        var members = new Dictionary<string, RowShape>(StringComparer.Ordinal);
        var columns = new List<(ExpressionSyntax Expression, string? Alias)>();

        if (body is AnonymousObjectCreationExpressionSyntax anon)
        {
            foreach (var initializer in anon.Initializers)
            {
                var name = initializer.NameEquals?.Name.Identifier.Text ?? PathOf(initializer.Expression)?[^1];
                if (name is not null
                    && resolve(initializer.Expression, out var endsOnRow, out _)
                    && endsOnRow is not null)
                {
                    members[name] = endsOnRow;
                }
                else
                {
                    columns.Add((initializer.Expression, name));
                }
            }
        }
        else if (resolve(body, out var endsOnRow, out _) && endsOnRow is not null)
        {
            // One row of the joined row alone - Select(x => x.o), (ol, o) => o - is the
            // whole-row projection of that alias, which every target materializes into the
            // row's entity; a row the selector composed of several is the joined row, left out
            // members and all, as before.
            if (keysStandForTheRow is { } projectKeys && endsOnRow is EntityRow)
            {
                keysStandForTheRow = null;
                return projectKeys(endsOnRow) ? new JoinedRow(new Dictionary<string, RowShape>(StringComparer.Ordinal)) : endsOnRow;
            }

            if (endsOnRow is EntityRow { Alias: var alias } && AliasesOf(endsOnRow).Count < reach.Count)
            {
                queryBuilder.Project(QueryOperand.Column(alias, "*"));
                scopeProjectsRow = true;
                return endsOnRow;
            }

            ReportRowsLeftOut(reach, AliasesOf(endsOnRow), clause, $"'{body}' materializes one side of the join and leaves out");
            return endsOnRow;
        }
        else
        {
            columns.Add((body, MemberName(body)));
        }

        if (columns.Count == 0)
        {
            var composed = new JoinedRow(members);
            ReportRowsLeftOut(reach, AliasesOf(composed), clause, "leaves out");
            return composed;
        }

        if (members.Count > 0)
        {
            Report(
                ConversionRecordKind.Loss,
                $"The {clause} puts the whole row{(members.Count == 1 ? string.Empty : "s")} {Listed(members.Keys)} beside columns, which is not a shape the query representation carries; {(members.Count == 1 ? "that member was" : "those members were")} dropped and the columns are projected.",
                QueryFeature.Projection);
        }

        foreach (var (expression, alias) in columns)
        {
            EmitProjection(expression, alias, resolve);
        }

        // From here on the lambdas range over the projected rows (decision 112).
        scopeProjected = true;
        return new JoinedRow(new Dictionary<string, RowShape>(StringComparer.Ordinal));
    }

    private void ReportRowsLeftOut(HashSet<string> reach, HashSet<string> carried, string clause, string how)
    {
        var leftOut = reach.Where(alias => !carried.Contains(alias)).ToList();
        if (leftOut.Count == 0)
        {
            return;
        }

        Report(
            ConversionRecordKind.Loss,
            $"The {clause} {how} the row{(leftOut.Count == 1 ? string.Empty : "s")} {Listed(leftOut)} of the joined row, which is not a shape the query representation carries; the whole joined row is materialized instead.",
            QueryFeature.Projection);
    }

    private static string Listed(IEnumerable<string> names)
        => string.Join(", ", names.Select(name => $"'{name}'"));

    /// <summary>
    /// The identifiers of a member path, root first - <c>x.o.PlacedAt</c> gives x, o,
    /// PlacedAt - or null when the expression is not one (a call, a literal, an index).
    /// </summary>
    private static List<string>? PathOf(ExpressionSyntax expression)
    {
        var path = new List<string>();
        var current = expression;

        while (true)
        {
            switch (current)
            {
                case MemberAccessExpressionSyntax member:
                    path.Add(member.Name.Identifier.Text);
                    current = member.Expression;
                    continue;

                case IdentifierNameSyntax identifier:
                    path.Add(identifier.Identifier.Text);
                    path.Reverse();
                    return path;

                default:
                    return null;
            }
        }
    }

    /// <summary>
    /// Follows a member path from a row shape: through the members of a joined row, down to
    /// the row it ends on or to the column of the entity row it ends in. A path that goes
    /// on past an entity row is a navigation, which is read in one place only - as the
    /// collection of a SelectMany (decision 101) - and nowhere as an operand.
    /// </summary>
    private static bool TryWalk(
        RowShape shape,
        List<string> path,
        int from,
        out RowShape? endsOnRow,
        out (string Alias, string Column)? endsOnColumn)
    {
        endsOnRow = null;
        endsOnColumn = null;
        var index = from;

        while (true)
        {
            var remaining = path.Count - index;
            switch (shape)
            {
                case EntityRow entity when remaining == 0:
                    endsOnRow = entity;
                    return true;

                case EntityRow entity when remaining == 1:
                    endsOnColumn = (entity.Alias, path[index]);
                    return true;

                case JoinedRow joined when remaining == 0:
                    endsOnRow = joined;
                    return true;

                case JoinedRow joined when joined.Members.TryGetValue(path[index], out var member):
                    shape = member;
                    index++;
                    continue;

                default:
                    return false;
            }
        }
    }

    /// <summary>
    /// Resolves a path whose root is a parameter the caller has bound to a row - the two
    /// parameters of a result selector.
    /// </summary>
    private static bool TryResolveBound(
        ExpressionSyntax expression,
        IReadOnlyDictionary<string, RowShape> bindings,
        out RowShape? endsOnRow,
        out (string Alias, string Column)? endsOnColumn)
    {
        endsOnRow = null;
        endsOnColumn = null;

        return PathOf(expression) is { Count: > 0 } path
            && bindings.TryGetValue(path[0], out var shape)
            && TryWalk(shape, path, 1, out endsOnRow, out endsOnColumn);
    }

    /// <summary>
    /// Resolves a path written in a lambda whose parameter is not tracked - every step after
    /// the join - against the joined row of this scope, then of the enclosing ones (a
    /// correlated reference, decision 061). The first identifier is the parameter, whatever
    /// it is called, and only a path with a member of the joined row between it and the
    /// column is resolved here: a one-member path keeps the reading it always had, in which
    /// the parameter name is the alias, because that is what a correlated reference to an
    /// outer scope looks like.
    /// </summary>
    private bool TryResolveInScope(
        ExpressionSyntax expression,
        out RowShape? endsOnRow,
        out (string Alias, string Column)? endsOnColumn)
    {
        endsOnRow = null;
        endsOnColumn = null;

        if (PathOf(expression) is not { Count: >= 2 } path)
        {
            return false;
        }

        foreach (var candidate in ScopeRows())
        {
            if (candidate is JoinedRow joined && joined.Members.ContainsKey(path[1]))
            {
                return TryWalk(joined, path, 1, out endsOnRow, out endsOnColumn);
            }
        }

        return false;
    }

    /// <summary>
    /// Whether the expression names a column of a row in scope: a member of the alias of
    /// the scope's own row (<c>p.ProductName</c>) or a member reached through a joined row
    /// (<c>x.o.PlacedAt</c>). A lambda parameter is never the context, so the two-identifier
    /// shape the root recognizer accepts is a column here - over a parameter that stands for
    /// a row under another name, such as the filter of a joined sequence (decision 113), too.
    /// </summary>
    private bool IsColumnOfScope(ExpressionSyntax expression)
        => (expression is MemberAccessExpressionSyntax { Expression: IdentifierNameSyntax head }
            && (AliasesInScope().Contains(head.Identifier.Text) || aliasSubstitutions.ContainsKey(head.Identifier.Text)))
           || (TryResolveInScope(expression, out _, out var column) && column is not null);

    private IEnumerable<RowShape> ScopeRows()
    {
        yield return row;

        for (int i = enclosingRows.Count - 1; i >= 0; i--)
        {
            yield return enclosingRows[i];
        }
    }

    private HashSet<string> AliasesInScope()
    {
        var aliases = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { sourceAlias };
        foreach (var shape in ScopeRows())
        {
            Collect(shape, aliases);
        }

        return aliases;
    }

    private static HashSet<string> AliasesOf(RowShape shape)
    {
        var aliases = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        Collect(shape, aliases);
        return aliases;
    }

    private static void Collect(RowShape shape, HashSet<string> into)
    {
        switch (shape)
        {
            case EntityRow entity:
                into.Add(entity.Alias);
                break;

            case JoinedRow joined:
                foreach (var member in joined.Members.Values)
                {
                    Collect(member, into);
                }

                break;
        }
    }

    /// <summary>
    /// Simple keys (ol =&gt; ol.OrderId) yield one equality; composite keys expressed with
    /// anonymous types are paired positionally into an AND of several equalities. The outer
    /// key ranges over the row as the joins so far shaped it, so <c>x =&gt; x.o.OrderId</c>
    /// joins on the table an earlier join brought in; the inner key always ranges over the
    /// table being joined.
    /// </summary>
    private ConditionNode? BuildJoinCondition(
        ExpressionSyntax outerBody,
        ExpressionSyntax innerBody,
        string leftAlias,
        string rightAlias)
    {
        if (outerBody is AnonymousObjectCreationExpressionSyntax outerAnon
            && innerBody is AnonymousObjectCreationExpressionSyntax innerAnon)
        {
            if (outerAnon.Initializers.Count == 0
                || outerAnon.Initializers.Count != innerAnon.Initializers.Count)
            {
                return null;
            }

            var equalities = new List<ConditionNode>();
            for (int i = 0; i < outerAnon.Initializers.Count; i++)
            {
                var outerKey = outerAnon.Initializers[i].Expression;
                var left = MemberName(outerKey);
                var right = MemberName(innerAnon.Initializers[i].Expression);
                if (left is null || right is null)
                {
                    return null;
                }

                var outerAlias = OuterKeyAlias(outerKey, leftAlias);
                equalities.Add(new ComparisonCondition(
                    QueryOperand.Column(outerAlias, ColumnOf(outerAlias, left)),
                    ComparisonOperator.Equal,
                    QueryOperand.Column(rightAlias, ColumnOf(rightAlias, right))));
            }

            return equalities.Count == 1
                ? equalities[0]
                : new LogicalCondition(LogicalOperator.And, equalities);
        }

        var outerName = MemberName(outerBody);
        var innerName = MemberName(innerBody);
        if (outerName is null || innerName is null)
        {
            return null;
        }

        var outerKeyAlias = OuterKeyAlias(outerBody, leftAlias);
        return new ComparisonCondition(
            QueryOperand.Column(outerKeyAlias, ColumnOf(outerKeyAlias, outerName)),
            ComparisonOperator.Equal,
            QueryOperand.Column(rightAlias, ColumnOf(rightAlias, innerName)));
    }

    private string OuterKeyAlias(ExpressionSyntax outerKey, string leftAlias)
        => TryResolveInScope(outerKey, out _, out var column) && column is { } resolved
            ? resolved.Alias
            : leftAlias;

    private void HandleSelect(InvocationExpressionSyntax node)
    {
        var enclosing = readingFinalProjection;
        readingFinalProjection = nestedScopes == 0;
        try
        {
            ReadSelect(node);
        }
        finally
        {
            readingFinalProjection = enclosing;
        }
    }

    /// <summary>The scopes of nested queries being read, a subquery operand each.</summary>
    private int nestedScopes;

    /// <summary>Whether the projection of the outermost query is being read - the one a provider may compute on the client (<see cref="ConcatenatesNullAsEmpty"/>).</summary>
    private bool readingFinalProjection;

    /// <summary>
    /// Whether the provider computes a concatenation as C# does, a NULL as the empty string
    /// (decision 228). EF Core 10 does everywhere, by the COALESCE it writes
    /// (<c>EFCoreNullConcatenationProviderTest</c>), which is the base; a provider that hands
    /// the concatenation to the database where the database evaluates it says where it does not.
    /// </summary>
    protected virtual bool ConcatenatesNullAsEmpty(bool inFinalProjection) => true;

    private void ReadSelect(InvocationExpressionSyntax node)
    {
        if (!TryReadLambdaBody(node, out var body))
        {
            Report(ConversionRecordKind.Loss, "A Select() argument was not a lambda and was dropped.", QueryFeature.Projection);
            return;
        }

        switch (body)
        {
            // Select(c => c) materializes the whole entity: rule Q3's default, so no
            // projection instruction is recorded.
            case IdentifierNameSyntax:
                return;

            // The members may be columns, or after a join the rows of the joined result
            // (Select(x => new { x.ol, x.o }) is that whole row under its names, as much
            // as Select(x => x) is), or a mix, which is read the way a result selector is.
            case AnonymousObjectCreationExpressionSyntax anon:
                row = ReadMaterializedShape(anon, TryResolveInScope, AliasesOf(row), "projection");
                return;

            // Select(c => c.Name) is a projection of one column - the commonest shape there
            // is, and one an earlier version dropped entirely. Select(x => x.o) after a join
            // is one side of the joined row, which goes the same way as in a selector.
            case MemberAccessExpressionSyntax member:
                row = ReadMaterializedShape(member, TryResolveInScope, AliasesOf(row), "projection");
                return;

            // A group has no whole entity to fall back on: a projection of the group the
            // representation does not carry - g.OrderBy(…).First(), the first row of each
            // group - would leave SELECT * beside GROUP BY, which no server reads, so the
            // query is refused (the rule of decision 070; the reading as a ranking function
            // over an intermediate result is not made, subset.md 2.9).
            case var _ when groupingKeys.Count > 0:
                Report(
                    ConversionRecordKind.Failure,
                    $"The projection '{body}' of a group is not a shape the query representation carries, and a grouped query has no whole entity to hand over in its place - the whole row beside a grouping is SQL no server reads; no artifact was generated.",
                    QueryFeature.Projection);
                return;

            default:
                Report(
                    ConversionRecordKind.Loss,
                    $"The projection '{body}' is not a shape the query representation carries; the whole entity is materialized instead.",
                    QueryFeature.Projection);
                return;
        }
    }

    private void EmitProjection(ExpressionSyntax expression, string? alias, Resolve? resolve = null)
    {
        if (alias is not null)
        {
            scopeProjections.Add(alias);
        }

        if (TryReadAggregate(expression, out var aggregate))
        {
            queryBuilder.Project(aggregate!, alias);
            return;
        }

        // g.Key, or a member of a key of several parts; a value computed over the key -
        // g.Key.Year, g.Key + 1 - is read below, where the key reads back to its value.
        if (NamesTheGroupingKey(expression) && ResolveGroupingKey(expression) is { } key)
        {
            queryBuilder.Project(key.Key, alias);
            return;
        }

        // A path the rows in scope resolve - ol.Description inside a result selector,
        // x.o.PlacedAt after a join - says which table the column belongs to.
        Resolve resolver = resolve ?? TryResolveInScope;
        if (resolver(expression, out _, out var resolved))
        {
            if (resolved is { } column)
            {
                queryBuilder.Project(column.Alias, ColumnOf(column.Alias, column.Column), alias);
                return;
            }

            Report(
                ConversionRecordKind.Loss,
                $"The projected expression '{expression}' names a whole row of the joined result, which is not a shape the query representation carries; the member was dropped.",
                QueryFeature.Projection);
            return;
        }

        // A column of the row, or an expression over it (decision 107), or a constant under
        // the name of its member (decision 113). A constant without a name is not a shape any
        // target names a column by and stays the loss it was; a construct outside the
        // vocabulary is dropped with a record that names it.
        var operand = ReadOperand(expression);
        if (operand is null || (operand.IsConstant && !operand.IsAggregate && alias is null) || operand.IsParameter || operand.IsValueList)
        {
            var (what, category) = (unread?.What, unread?.Category);
            unread = null;
            Report(
                ConversionRecordKind.Loss,
                what is null
                    ? $"The projected expression '{expression}' is not a column, an aggregate or an expression the query representation carries, and was dropped."
                    : $"The projected expression '{expression}' uses {what}, and was dropped.",
                category ?? QueryFeature.Projection);
            return;
        }

        queryBuilder.Project(operand, alias);
    }

    /// <summary>
    /// An ordering key (decision 107): the grouping key, an aggregate of the group
    /// (<c>OrderByDescending(g =&gt; g.Count())</c>), a column, or an expression over the row.
    /// </summary>
    private void HandleOrderBy(InvocationExpressionSyntax node, bool asc)
    {
        if (!TryReadLambdaBody(node, out var body))
        {
            Report(ConversionRecordKind.Loss, "An ordering argument was not a lambda and was dropped.", QueryFeature.Ordering);
            return;
        }

        // After the projection the lambda ranges over the projected rows, and a member of
        // them is a column the projection named: an ordering by that alias (decision 073).
        // Any other key over them reads the scope as an intermediate result before it comes
        // here (decision 112).
        if (scopeProjected
            && body is MemberAccessExpressionSyntax { Expression: IdentifierNameSyntax } projected
            && scopeProjections.Contains(projected.Name.Identifier.Text, StringComparer.Ordinal))
        {
            queryBuilder.OrderBy(null, projected.Name.Identifier.Text, asc);
            return;
        }

        if (NamesTheGroupingKey(body!) && ResolveGroupingKey(body!) is { } groupingKey)
        {
            queryBuilder.OrderBy(groupingKey.Key, asc);
            return;
        }

        if (TryReadAggregate(body!, out var aggregate))
        {
            queryBuilder.OrderBy(aggregate!, asc);
            return;
        }

        var key = ReadOperand(body!);
        if (key is null || key.IsConstant || key.IsParameter || key.IsValueList)
        {
            var (what, category) = (unread?.What, unread?.Category);
            unread = null;
            Report(
                ConversionRecordKind.Loss,
                what is null
                    ? $"The ordering key '{body}' is not a column, an aggregate or an expression the query representation carries, and was dropped."
                    : $"The ordering key '{body}' uses {what}, and was dropped.",
                category ?? QueryFeature.Ordering);
            return;
        }

        queryBuilder.OrderBy(key, asc);
    }

    private void HandleGroupBy(InvocationExpressionSyntax node)
    {
        // Grouping decides which rows come back, so a key left out is a different query
        // (decision 070); a key inside an anonymous type used to vanish without a record.
        if (!TryReadLambdaBody(node, out var body))
        {
            Report(
                ConversionRecordKind.Failure,
                "A GroupBy() whose argument is not a lambda cannot be read, and a query grouped differently would return different rows; no artifact was generated.",
                QueryFeature.Grouping);
            return;
        }

        // GroupBy(key, element) groups the same rows as GroupBy(key); what the element selector
        // changes is what the steps after the grouping range over. It is what `group c by p.Id`
        // and `group c.Name by c.City` rewrite to (decision 103), and it is read: as one side of
        // the joined row, which a lambda over the elements then ranges over, or as a value,
        // which an aggregate without an argument does. A selector of another shape is a loss
        // with the artifact while nothing reads the elements - the groups are the same - and
        // refuses the step that does (decision 070); read over the whole rows such a step
        // would compute another value. GroupBy(key, (key, group) => …) shapes the result
        // instead, which the representation has no place for (decision 048).
        groupElement = null;
        var arguments = node.ArgumentList.Arguments;
        if (arguments.Count > 1
            && arguments[1].Expression is SimpleLambdaExpressionSyntax { Body: ExpressionSyntax elementBody } elementSelector)
        {
            groupElement = ReadGroupElement(elementSelector, elementBody);
            if (groupElement is { Alias: null, Value: null })
            {
                Report(
                    ConversionRecordKind.Loss,
                    $"The element selector '{elementSelector}' of GroupBy() is not a shape the query representation carries; the groups are the same, and a step that reads their elements is refused.",
                    QueryFeature.Grouping);
            }
        }

        if (arguments.Count > 1 && arguments[^1].Expression is ParenthesizedLambdaExpressionSyntax resultSelector)
        {
            Report(
                ConversionRecordKind.Loss,
                $"The result selector '{resultSelector}' of GroupBy() has no place in the query representation; the steps after the grouping range over the whole rows of each group.",
                QueryFeature.Grouping);
        }

        if (body is AnonymousObjectCreationExpressionSyntax anon)
        {
            foreach (var initializer in anon.Initializers)
            {
                // The name C# gives the member: the one written, or the last member of the
                // path it was inferred from - new { o.PlacedAt.Year } names it Year.
                var name = initializer.NameEquals?.Name.Identifier.Text ?? MemberName(initializer.Expression);
                RecordGroupingKey(initializer.Expression, name ?? initializer.Expression.ToString());
            }

            return;
        }

        RecordGroupingKey(body!, MemberName(body!) ?? body!.ToString());
    }

    /// <summary>
    /// One key of a GroupBy: a column of the row, or since decision 113 an expression over it
    /// - <c>m.CreationDate.Year</c>, <c>o.Quantity &gt; 2 ? 1 : 0</c> -, under the name the key
    /// object gives it. A key the representation does not carry is refused (decision 070): a
    /// grouping read without it returns different rows.
    /// </summary>
    private void RecordGroupingKey(ExpressionSyntax written, string name)
    {
        var key = ReadOperand(written);
        if (key is null || key.IsAggregate || !(key.IsColumn || key.IsExpression))
        {
            var (what, category) = unread ?? ($"the grouping key '{written}', which is neither a column nor an expression the query representation carries", QueryFeature.Grouping);
            unread = null;
            Report(
                ConversionRecordKind.Failure,
                $"The grouping uses {what}, and a query grouped differently would return different rows; no artifact was generated.",
                category ?? QueryFeature.Grouping);
            return;
        }

        if (key.IsColumn && key.Table is null)
        {
            key = QueryOperand.Column(AliasOf(written), key.Property!);
        }

        queryBuilder.GroupBy(key);
        groupingKeys.Add(new GroupingKey(key, name));
    }

    /// <summary>
    /// The elements an element selector of a GroupBy makes (decision 103): the rows themselves
    /// for the selector's own parameter (null), one side of the joined row for a member of it
    /// that is a whole row (<c>x =&gt; x.c</c>), a value for a column or an expression of the row,
    /// and neither for anything else.
    /// </summary>
    private GroupElement? ReadGroupElement(SimpleLambdaExpressionSyntax selector, ExpressionSyntax body)
    {
        if (body is IdentifierNameSyntax same && same.Identifier.Text == selector.Parameter.Identifier.Text)
        {
            return null;
        }

        var written = body.ToString();
        if (TryResolveInScope(body, out var endsOnRow, out _) && endsOnRow is EntityRow side)
        {
            return new GroupElement(written, Alias: side.Alias);
        }

        var value = ReadElement(selector, body);
        unread = null;
        return value is { IsAggregate: false } && (value.IsColumn || value.IsExpression)
            ? new GroupElement(written, Value: value)
            : new GroupElement(written);
    }

    /// <summary>
    /// The alias a lambda over the elements of a group reads its parameter as: the scope's own
    /// row, or the side of the joined row the element selector named. Null, with the refusal
    /// on the channel, when the elements are a value or a shape the representation does not
    /// carry - read as the rows, the lambda would compute another value (decision 070).
    /// </summary>
    private string? ElementAlias(string what)
    {
        if (groupElement is null)
        {
            return sourceAlias;
        }

        if (groupElement.Alias is { } alias)
        {
            return alias;
        }

        var carried = groupElement.Value is null
            ? "the query representation does not carry such elements"
            : "the query representation carries a value as the elements only under an aggregate without an argument";
        Report(
            ConversionRecordKind.Failure,
            $"{what} ranges over the elements of the group, which the element selector of GroupBy() made '{groupElement.Written}'; {carried}, and read as the rows the step would compute another value; no artifact was generated.",
            QueryFeature.Grouping);
        return null;
    }

    /// <summary>
    /// Whether the expression reaches for the grouping key rather than for a column of the
    /// source: <c>g.Key</c>, or <c>g.Key.Part</c> for a key of several columns. It is the
    /// spelling LINQ gives the key of a group and the one the EF Core builder emits, so the
    /// parser has to recognise it for the round trip to close.
    ///
    /// Two things keep an entity whose column happens to be called Key out of this: the scope
    /// has to have grouped at all, and the qualifier has to be something other than the source
    /// alias - after a GroupBy the lambda ranges over the group, so a row's own column is not
    /// reachable under that name.
    /// </summary>
    private bool NamesTheGroupingKey(ExpressionSyntax expression)
        => groupingKeys.Count > 0
           && ReachesForKey(expression)
           && !string.Equals(RootIdentifier(expression), sourceAlias, StringComparison.Ordinal);

    private static bool ReachesForKey(ExpressionSyntax expression) => expression switch
    {
        MemberAccessExpressionSyntax { Name.Identifier.ValueText: "Key" } => true,
        MemberAccessExpressionSyntax member => ReachesForKey(member.Expression),
        _ => false,
    };

    private static string? RootIdentifier(ExpressionSyntax expression) => expression switch
    {
        MemberAccessExpressionSyntax member => RootIdentifier(member.Expression),
        IdentifierNameSyntax identifier => identifier.Identifier.ValueText,
        _ => null,
    };

    /// <summary>
    /// The column of the grouping the expression names, or null when this scope groups by
    /// several columns and the expression does not say which - <c>g.Key</c> over a composite
    /// key is the key object itself, which no clause of the representation points at.
    /// </summary>
    private GroupingKey? ResolveGroupingKey(ExpressionSyntax expression)
    {
        // g.Key.Part names one column of a composite key by the name the grouping gave it.
        if (expression is MemberAccessExpressionSyntax { Name.Identifier.ValueText: not "Key" } part
            && part.Expression is MemberAccessExpressionSyntax { Name.Identifier.ValueText: "Key" })
        {
            var named = part.Name.Identifier.ValueText;
            foreach (var key in groupingKeys)
            {
                if (string.Equals(key.Name, named, StringComparison.Ordinal))
                {
                    return key;
                }
            }

            return null;
        }

        return groupingKeys.Count == 1 ? groupingKeys[0] : null;
    }

    /// <summary>
    /// A Where after GroupBy as the post-aggregation filter: a condition over the group's
    /// aggregates and keys, read as any other condition - the LINQ writer puts the tests a
    /// comparison needs over NULL beside it there too (decision 156).
    /// </summary>
    private void HandleHaving(InvocationExpressionSyntax node)
    {
        if (!TryReadLambdaBody(node, out var body))
        {
            Report(
                ConversionRecordKind.Failure,
                "A post-aggregation filter whose argument is not a lambda cannot be read, and a query emitted without it would return different rows; no artifact was generated.",
                QueryFeature.PostAggregationFiltering);
            return;
        }

        var condition = ReadCondition(body!);
        if (condition is null)
        {
            Refuse($"post-aggregation filter '{body}'", "a query emitted without it would return different rows", QueryFeature.PostAggregationFiltering);
            return;
        }

        queryBuilder.Having(condition);
    }

    /// <summary>
    /// An aggregate of the group as the provider computes it: <see cref="TryReadGroupAggregate"/>,
    /// and where the provider's Sum is 0 over no values (decision 155), a Sum over a value
    /// that may be NULL as COALESCE(SUM(x), 0) - a group whose values are all NULL sums to 0
    /// there, where SQL's SUM is NULL. Over a value that is never NULL the group has one, and
    /// the two agree.
    /// </summary>
    private bool TryReadAggregate(ExpressionSyntax expression, out QueryOperand? aggregate)
    {
        if (!TryReadGroupAggregate(expression, out aggregate))
        {
            return false;
        }

        if (ProviderCoalescesSum && aggregate is { Function: "SUM" } sum && MayBeNull(sum.Bare()))
        {
            aggregate = CoalescedToZero(sum);
        }

        return true;
    }

    /// <summary>COALESCE(value, 0): the Sum of a provider whose Sum is 0 over no values (decision 155).</summary>
    private static QueryOperand CoalescedToZero(QueryOperand value)
        => QueryOperand.Computed(QueryExpression.Call(QueryFunction.Coalesce, [value, QueryOperand.Value(QueryConstant.Of("0", ScalarType.Int))]));

    /// <summary>
    /// Reads g.Sum(x =&gt; x.Total), g.Count() and their kin as the aggregate operand of the
    /// group. The element the lambda ranges over is a row of the source, so its columns are
    /// qualified by the source alias rather than by the lambda's own parameter name, which is
    /// not a table alias at all; the body may be a column or, since decision 107, an
    /// expression over the element (<c>g.Sum(x =&gt; x.Price * x.Quantity)</c>).
    ///
    /// The receiver may also be <c>g.Select(x =&gt; x.Total)</c>, optionally followed by
    /// <c>.Distinct()</c>, with the aggregate then taking no lambda: the column comes from
    /// the Select, and the Distinct() between them is the modifier of the aggregate
    /// (decision 102) - <c>g.Select(x =&gt; x.Id).Distinct().Count()</c> is
    /// <c>COUNT(DISTINCT Id)</c>, which is the shape EF Core translates it to.
    /// </summary>
    private bool TryReadGroupAggregate(ExpressionSyntax expression, out QueryOperand? aggregate)
    {
        // The cast around this Average, where one is being read, is this call's alone: an
        // Average inside its lambda is no average the cast stands over.
        var castInto = IsAverageCall(expression) ? TakeAverageCast() : null;
        if (!TryReadGroupAggregateAsWritten(expression, out aggregate))
        {
            averageCastInto = castInto;
            return false;
        }

        if (aggregate is not null && SqlAverage.IsAverage(aggregate))
        {
            aggregate = Average(aggregate, castInto);
        }

        return true;
    }

    /// <summary>
    /// The integer the cast being read converts an Average into (decision 161), until the
    /// Average it stands over takes it - <c>(int)g.Average(…)</c>, <c>(long?)ctx.Set&lt;T&gt;()
    /// .Average(…)</c> -; null where no such cast is being read.
    /// </summary>
    private ScalarType? averageCastInto;

    /// <summary>Whether the Average that took the cast was SQL's average under it, so that the cast is no conversion of its own.</summary>
    private bool averageCastRestores;

    private ScalarType? TakeAverageCast()
    {
        var into = averageCastInto;
        averageCastInto = null;
        return into;
    }

    private static bool IsAverageCall(ExpressionSyntax expression)
        => Unparenthesized(expression) is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Name.Identifier.Text: "Average" } };

    /// <summary>
    /// C#'s Average as the SQL the provider writes for it (decision 161): over a whole number
    /// the average in floating point - EF Core 10.0.10 and NHibernate 5.7.0 write
    /// AVG(CAST(x AS float)) -, read as SQL's AVG over the value converted into a double; over
    /// anything else SQL's AVG. Under a cast into the integer SQL's AVG answers in over the value,
    /// which cuts the quotient off as SQL does, it is SQL's AVG itself, and the cast is spent.
    /// Where the mapping states no number for the value, the average is refused by name rather
    /// than read as a value it may not be (decision 053).
    /// </summary>
    private QueryOperand Average(QueryOperand average, ScalarType? castInto)
    {
        var scalar = SqlAverage.ScalarOf(average.Bare(), ColumnMapping);
        var restoration = SqlAverage.RestorationOf(scalar);
        if (castInto is { } into
            && (restoration, into) is (AverageRestoration.IntoInt, ScalarType.Int) or (AverageRestoration.IntoLong, ScalarType.Long))
        {
            averageCastRestores = true;
            return average;
        }

        if (scalar is null)
        {
            Report(
                ConversionRecordKind.Failure,
                $"The average '{average}' ranges over a value whose number the mapping does not state, and C#'s Average is the average in floating point over a whole number and SQL's AVG over any other; no artifact was generated.",
                QueryFeature.Aggregation);
            return average;
        }

        return SqlAverage.InFloatingPoint(average, scalar);
    }

    /// <summary>The number a column holds, through the entity of the row its alias names - the source's where it has none.</summary>
    private ColumnNumber? ColumnMapping(QueryOperand column)
        => EntityRowOf(column.Table ?? sourceAlias) is { Map: { } map } ? ColumnNumber.Of(ColumnMember.TypedBy(map, column.Property!)) : null;

    /// <summary>The aggregate as the chain writes it, an Average not yet read as the SQL it computes.</summary>
    private bool TryReadGroupAggregateAsWritten(ExpressionSyntax expression, out QueryOperand? aggregate)
    {
        aggregate = null;

        if (expression is not InvocationExpressionSyntax invocation
            || invocation.Expression is not MemberAccessExpressionSyntax member)
        {
            return false;
        }

        // C# names the average Average, the model AVG, as the terminal aggregate reads it.
        var name = member.Name.Identifier.Text == "Average" ? "AVG" : member.Name.Identifier.Text.ToUpperInvariant();
        if (name is not ("COUNT" or "SUM" or "MIN" or "MAX" or "AVG"))
        {
            return false;
        }

        // The receiver has to be a bare identifier - the grouping's own lambda parameter -
        // or a one-column Select over it, optionally collapsed. An aggregate whose receiver
        // is a chain over a query root is a scalar subquery, not a group aggregate, and
        // belongs to ReadScalarSubQuery (decision 061).
        var distinct = false;
        SimpleLambdaExpressionSyntax? selector = null;
        var receiver = member.Expression;
        if (receiver is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Name.Identifier.Text: "Distinct" } collapse } collapsed
            && collapsed.ArgumentList.Arguments.Count == 0)
        {
            distinct = true;
            receiver = collapse.Expression;
        }

        if (receiver is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Name.Identifier.Text: "Select" } select } projection
            && select.Expression is IdentifierNameSyntax
            && projection.ArgumentList.Arguments.Count == 1
            && projection.ArgumentList.Arguments[0].Expression is SimpleLambdaExpressionSyntax selected
            && invocation.ArgumentList.Arguments.Count == 0)
        {
            selector = selected;
        }
        else if (receiver is not IdentifierNameSyntax || distinct)
        {
            return false;
        }

        var argument = invocation.ArgumentList.Arguments.FirstOrDefault();
        if (argument is null && selector is null)
        {
            // g.Count() counts the elements, as many as the rows whatever an element selector
            // made of them. Sum(), Max() and their kin without an argument range over the
            // elements themselves, which only a value element selector gives them (decision 103).
            if (name != "COUNT" && groupElement is { Alias: null } elements)
            {
                if (elements.Value is { } value)
                {
                    aggregate = value.IsColumn
                        ? QueryOperand.Column(value.Table, value.Property!, name)
                        : QueryOperand.Computed(value.Expression!, name);
                    return true;
                }

                ElementAlias($"The aggregate '{invocation}'");
                aggregate = QueryOperand.Column(sourceAlias, "*", "COUNT");
                return true;
            }

            aggregate = QueryOperand.Column(sourceAlias, "*", name);
            return true;
        }

        var lambda = selector ?? argument!.Expression as SimpleLambdaExpressionSyntax;
        if (lambda?.Body is not ExpressionSyntax body)
        {
            return false;
        }

        // g.Count(x => x.Col != null) counts the non-null values of the column, which is
        // COUNT(Col) - the shape the EF Core target writes it in - and is read back as such.
        var testedForNull = false;
        if (name == "COUNT" && selector is null
            && body is BinaryExpressionSyntax notNull && notNull.IsKind(SyntaxKind.NotEqualsExpression))
        {
            if (notNull.Right.IsKind(SyntaxKind.NullLiteralExpression))
            {
                body = notNull.Left;
                testedForNull = true;
            }
            else if (notNull.Left.IsKind(SyntaxKind.NullLiteralExpression))
            {
                body = notNull.Right;
                testedForNull = true;
            }
        }

        // The lambda's parameter is the element - a row of the source, or the side of the
        // joined row the element selector named: while the body is read, its name stands for
        // that alias. Elements of another shape refuse the aggregate, and a placeholder keeps
        // the clause around it reading, as no artifact comes out of it.
        if (ElementAlias($"The aggregate '{invocation}'") is not { } elementAlias)
        {
            aggregate = QueryOperand.Column(sourceAlias, "*", "COUNT");
            return true;
        }

        var element = lambda.Parameter.Identifier.Text;
        var shadowed = aliasSubstitutions.TryGetValue(element, out var previous);
        aliasSubstitutions[element] = elementAlias;
        QueryOperand? ranged;
        try
        {
            // g.Count(x => x.Customer != null) counts the rows whose reference is set, which
            // is the count of its foreign key column (decision 148).
            ranged = testedForNull && IsReference(body) ? CountedReference(body) : ReadLeaf(body);
        }
        finally
        {
            if (shadowed)
            {
                aliasSubstitutions[element] = previous!;
            }
            else
            {
                aliasSubstitutions.Remove(element);
            }
        }

        if (ranged is null)
        {
            return false;
        }

        if (ranged.IsColumn)
        {
            aggregate = QueryOperand.Column(ranged.Table ?? elementAlias, ranged.Property!, name, distinct);
            return true;
        }

        if (ranged.IsExpression)
        {
            aggregate = QueryOperand.Computed(ranged.Expression!, name, distinct);
            return true;
        }

        return false;
    }

    /* ---- the provider's logic of a predicate (decision 156) --------------------------- */

    /// <summary>
    /// A predicate read as the condition of SQL that is true exactly where the provider of
    /// the source makes it true. <see cref="ParseCondition"/> reads the text as it stands;
    /// over a value that may be NULL the two logics part, and the condition is turned into
    /// the one the provider writes (<see cref="Logic"/>). Null when the predicate cannot be
    /// read, or holds over a NULL in a way the representation does not carry, with the reason
    /// in <see cref="unread"/>.
    /// </summary>
    private ConditionNode? ReadCondition(ExpressionSyntax expression)
        => ParseCondition(expression) is { } read ? Logic(read, holds: true) : null;

    /// <summary>
    /// The condition true where the provider makes <paramref name="node"/> true, or with
    /// <paramref name="holds"/> false, where it makes it false. A negation is the place its
    /// operand is false where the provider compensates one (EF Core), SQL's NOT of what was
    /// read where it does not (NHibernate); a conjunction and a disjunction go over their
    /// parts, by De Morgan where they must fail; a comparison is <see cref="ComparisonLogic"/>.
    /// </summary>
    private ConditionNode? Logic(ConditionNode node, bool holds)
    {
        switch (node)
        {
            case NotCondition negation when ProviderCompensatesNegation && !MeetsNoNull(negation.Operand):
                return Logic(negation.Operand, !holds);

            case NotCondition negation:
                var under = Logic(negation.Operand, holds: true);
                return under is null ? null : holds ? new NotCondition(under) : under;

            case LogicalCondition junction:
                var op = holds ? junction.Operator : junction.Operator == LogicalOperator.And ? LogicalOperator.Or : LogicalOperator.And;
                var parts = new List<ConditionNode>();
                foreach (var operand in junction.Operands)
                {
                    if (Logic(operand, holds) is not { } part)
                    {
                        return null;
                    }

                    Flatten(part, op, parts);
                }

                return new LogicalCondition(op, parts);

            case ComparisonCondition comparison:
                return ComparisonLogic(comparison, holds);

            default:
                return holds ? node : new NotCondition(node);
        }
    }

    /// <summary>
    /// A comparison as the provider writes it (measured, decision 156). == over two values
    /// that may be NULL holds over two NULLs, != over one; the other relational operators are
    /// false over a NULL in C# as SQL leaves them unknown, and fail over it. LIKE and IN over
    /// a list fail where the value is NULL, EXISTS never meets one. Contains over a subquery
    /// matches a NULL with a NULL in EF Core, and a quantifier is <see cref="QuantifiedLogic"/>.
    /// Where every value compared holds no NULL, the two logics agree and the comparison is
    /// what was read.
    /// </summary>
    private ConditionNode? ComparisonLogic(ComparisonCondition comparison, bool holds)
    {
        if (comparison.Quantifier is not null)
        {
            return QuantifiedLogic(comparison, holds);
        }

        var left = comparison.Left;
        var right = comparison.Right;
        switch (comparison.Operator)
        {
            case ComparisonOperator.Exists:
                return holds ? comparison : new NotCondition(comparison);

            case ComparisonOperator.IsNull:
                return holds ? comparison : comparison with { Operator = ComparisonOperator.IsNotNull };

            case ComparisonOperator.IsNotNull:
                return holds ? comparison : comparison with { Operator = ComparisonOperator.IsNull };

            case ComparisonOperator.In when right is { IsSubQuery: true }:
                var projectedMayBeNull = ProjectedValueMayBeNull(right.SubQuery!);
                if (holds)
                {
                    if (ProviderMatchesNullInContains && MayBeNull(left) && projectedMayBeNull)
                    {
                        unread ??= ($"Contains over a subquery where both '{left}' and the value the subquery projects may be NULL, which the provider matches with each other where IN does not", QueryFeature.Subquery);
                        return null;
                    }

                    return comparison;
                }

                if (projectedMayBeNull)
                {
                    unread ??= ($"a negated Contains over a subquery whose value may be NULL, which the provider writes as NOT EXISTS of a match that pairs a NULL with a NULL, where NOT IN is unknown over a NULL", QueryFeature.Subquery);
                    return null;
                }

                return OrNull(new NotCondition(comparison), left);

            case ComparisonOperator.Like:
            case ComparisonOperator.In:
                return holds ? comparison : OrNull(new NotCondition(comparison), left);

            case ComparisonOperator.Equal when holds:
            case ComparisonOperator.NotEqual when !holds:
                var equal = comparison with { Operator = ComparisonOperator.Equal };
                return MayBeNull(left) && MayBeNull(right!)
                    ? Or(equal, And(IsNull(left), IsNull(right!)))
                    : equal;

            case ComparisonOperator.NotEqual when holds:
            case ComparisonOperator.Equal when !holds:
                var differs = comparison with { Operator = ComparisonOperator.NotEqual };
                return (MayBeNull(left), MayBeNull(right!)) switch
                {
                    (true, true) => Or(differs, And(IsNull(left), IsNotNull(right!)), And(IsNotNull(left), IsNull(right!))),
                    (true, false) => Or(differs, IsNull(left)),
                    (false, true) => Or(differs, IsNull(right!)),
                    _ => differs,
                };

            default:
                if (holds)
                {
                    return comparison;
                }

                var failed = new List<ConditionNode> { comparison with { Operator = comparison.Operator.Negated() } };
                failed.AddRange(new[] { left, right! }.Where(MayBeNull).Select(IsNull));
                return failed.Count == 1 ? failed[0] : Or([.. failed]);
        }
    }

    /// <summary>
    /// A quantified comparison as the provider writes All() and Any() (decision 156). Over
    /// values that hold no NULL both logics agree. Over one that may: == and != under the
    /// lambda pair a NULL with a NULL, which no quantifier of SQL does, and are refused; in EF
    /// Core All() and Any() over a relational operator are exactly ALL and ANY - false where
    /// SQL is unknown -, but their negation is not and is refused; NHibernate writes All() as
    /// NOT EXISTS of the negated comparison, NOT (x op' ANY …), which a NULL does not break.
    /// </summary>
    private ConditionNode? QuantifiedLogic(ComparisonCondition quantified, bool holds)
    {
        if (!MayBeNull(quantified.Left) && !ProjectedValueMayBeNull(quantified.Right!.SubQuery!))
        {
            return holds ? quantified : new NotCondition(quantified);
        }

        if (ProviderCompensatesNegation)
        {
            if (holds)
            {
                return quantified;
            }

            unread ??= ($"a negated {quantified.Quantifier} comparison over a value that may be NULL, which the provider makes true where SQL's NOT leaves it unknown", QueryFeature.Subquery);
            return null;
        }

        ConditionNode read = quantified.Quantifier == Quantifier.All
            ? new NotCondition(ComparisonCondition.Quantified(quantified.Left, quantified.Operator.Negated(), Quantifier.Any, quantified.Right!))
            : quantified;
        return holds ? read : new NotCondition(read);
    }

    /// <summary>
    /// Contains over a subquery whose value may be NULL, as the provider writes it (decision
    /// 156, EF Core 10.0.10): EXISTS of a row whose value equals the one sought, a NULL
    /// equal to a NULL - <c>EXISTS (… WHERE v = x OR (v IS NULL AND x IS NULL))</c>. IN would
    /// leave both NULLs unknown, and NOT IN would be unknown over any NULL among the values,
    /// where the negated Contains is NOT EXISTS of a match. The match is a filter of the
    /// subquery's rows, so a subquery that groups, slices or is a set operation, where a filter
    /// would stand elsewhere, is refused.
    /// </summary>
    private ConditionNode? MatchingExists(QueryOperand value, SubQueryInstruction sub)
    {
        var body = sub.Instructions;
        while (body.Count == 1 && body[0] is SubQueryInstruction nested)
        {
            body = nested.Instructions;
        }

        if (body.Any(i => i is GroupByInstruction or HavingInstruction or PaginationInstruction or SetOperationInstruction or WithInstruction)
            || body.OfType<ProjectInstruction>().ToList() is not [{ Operand: { IsAggregate: false } projected }])
        {
            unread ??= ($"Contains over a subquery whose value may be NULL and which groups, slices or composes its rows, where the provider's match of a NULL with a NULL has no place to stand", QueryFeature.Subquery);
            return null;
        }

        ConditionNode match = new ComparisonCondition(projected, ComparisonOperator.Equal, value);
        if (MayBeNull(value))
        {
            match = Or(match, And(IsNull(projected), IsNull(value)));
        }

        return new ComparisonCondition(QueryOperand.Nested(new SubQueryInstruction([.. body, new SelectInstruction(match)])), ComparisonOperator.Exists);
    }

    /// <summary>
    /// Whether the condition compares no value that may be NULL - a null test and EXISTS are
    /// two-valued whatever they test -, so that the provider's logic and SQL's agree on it,
    /// under a negation too, and it reads as written.
    /// </summary>
    private bool MeetsNoNull(ConditionNode node) => node switch
    {
        NotCondition negation => MeetsNoNull(negation.Operand),
        LogicalCondition junction => junction.Operands.All(MeetsNoNull),
        ComparisonCondition { Operator: ComparisonOperator.IsNull or ComparisonOperator.IsNotNull or ComparisonOperator.Exists } => true,
        ComparisonCondition { Right.IsSubQuery: true } overSubQuery
            => !MayBeNull(overSubQuery.Left) && !ProjectedValueMayBeNull(overSubQuery.Right.SubQuery!),
        ComparisonCondition comparison => !MayBeNull(comparison.Left) && (comparison.Right is null or { IsValueList: true } || !MayBeNull(comparison.Right)),
        _ => false,
    };

    /// <summary>The condition, or the value being NULL where it may be - where a negated test of the value holds in C#.</summary>
    private ConditionNode OrNull(ConditionNode condition, QueryOperand value)
        => MayBeNull(value) ? Or(condition, IsNull(value)) : condition;

    private static ConditionNode IsNull(QueryOperand value) => new ComparisonCondition(value, ComparisonOperator.IsNull);

    private static ConditionNode IsNotNull(QueryOperand value) => new ComparisonCondition(value, ComparisonOperator.IsNotNull);

    private static ConditionNode Or(params ConditionNode[] operands) => new LogicalCondition(LogicalOperator.Or, operands);

    private static ConditionNode And(params ConditionNode[] operands) => new LogicalCondition(LogicalOperator.And, operands);

    /// <summary>
    /// Whether a value compared may be NULL, by the facts the LINQ writer reads when it tests
    /// for one (<see cref="IsNeverNull"/>); a parameter is the caller's to bind, as in the
    /// guard of a concatenation (decision 107).
    /// </summary>
    private bool MayBeNull(QueryOperand value) => !value.IsParameter && !IsNeverNull(value);

    /// <summary>
    /// Whether the one value a subquery projects may be NULL, by the mapping of the table it
    /// reads it from: a COUNT and a constant are never NULL, a column the mapping declares
    /// not nullable is not unless an outer join may leave its row out; anything else may be.
    /// </summary>
    private bool ProjectedValueMayBeNull(SubQueryInstruction subQuery)
    {
        IReadOnlyList<QueryInstruction> body = subQuery.Instructions;
        while (body.Count == 1 && body[0] is SubQueryInstruction wrapped)
        {
            body = wrapped.Instructions;
        }

        // A set operation projects what its members project: a NULL of either is one of its.
        if (body is [SetOperationInstruction setOperation])
        {
            return ProjectedValueMayBeNull(setOperation.Left) || ProjectedValueMayBeNull(setOperation.Right);
        }

        var operand = body.OfType<ProjectInstruction>().FirstOrDefault()?.Operand;
        if (operand is null)
        {
            return true;
        }

        if (operand.IsConstant || string.Equals(operand.Function, "COUNT", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (!operand.IsColumn || operand.Function is not null)
        {
            return true;
        }

        var from = body.OfType<FromInstruction>().FirstOrDefault();
        string? table;
        if (operand.Table is null || (from is not null && (string.Equals(from.Alias, operand.Table, StringComparison.OrdinalIgnoreCase) || string.Equals(from.Table, operand.Table, StringComparison.OrdinalIgnoreCase))))
        {
            table = from?.Table;
        }
        else
        {
            var join = body.OfType<JoinInstruction>().FirstOrDefault(j => string.Equals(j.RightTableAlias ?? j.RightTable, operand.Table, StringComparison.OrdinalIgnoreCase));
            if (join is null || join.Kind != JoinKind.Inner)
            {
                return true;
            }

            table = join.RightTable;
        }

        var map = entityMaps?.FirstOrDefault(m => m.Table is { } mapped && (string.Equals(mapped, table, StringComparison.OrdinalIgnoreCase)
                                                                             || string.Equals(Qualify(m, mapped), table, StringComparison.OrdinalIgnoreCase))
                                                  || string.Equals(m.Entity?.Name, table, StringComparison.OrdinalIgnoreCase));
        var mapped = map?.PropertyMaps.FirstOrDefault(p => string.Equals(p.ColumnName ?? p.Property.Name, operand.Property, StringComparison.OrdinalIgnoreCase)
                                                           || string.Equals(p.Property.Name, operand.Property, StringComparison.OrdinalIgnoreCase));
        return mapped is null || (mapped.IsNullable ?? mapped.Property.Type?.IsNullable) != false;
    }

    private ConditionNode? ParseCondition(ExpressionSyntax expression)
    {
        ReaderStack.Ensure();

        switch (expression)
        {
            case ParenthesizedExpressionSyntax parenthesized:
                return ParseCondition(parenthesized.Expression);

            case PrefixUnaryExpressionSyntax unary when unary.IsKind(SyntaxKind.LogicalNotExpression):
                {
                    // !p.Flag is the comparison with false, as the provider translates it.
                    if (BooleanMember(unary.Operand) is { } negated)
                    {
                        return new ComparisonCondition(negated, ComparisonOperator.Equal, BooleanConstant(false));
                    }

                    var operand = ParseCondition(unary.Operand);
                    return operand is null ? null : new NotCondition(operand);
                }

            case MemberAccessExpressionSyntax when BooleanMember(expression) is { } flag:
                return new ComparisonCondition(flag, ComparisonOperator.Equal, BooleanConstant(true));

            case BinaryExpressionSyntax logical when logical.IsKind(SyntaxKind.LogicalAndExpression)
                                                  || logical.IsKind(SyntaxKind.LogicalOrExpression):
                {
                    var op = logical.IsKind(SyntaxKind.LogicalAndExpression)
                        ? LogicalOperator.And
                        : LogicalOperator.Or;

                    var left = ParseCondition(logical.Left);
                    var right = ParseCondition(logical.Right);
                    if (left is null || right is null)
                    {
                        return null;
                    }

                    // Chains of the same operator (a && b && c) are flattened into one node.
                    var operands = new List<ConditionNode>();
                    Flatten(left, op, operands);
                    Flatten(right, op, operands);
                    return new LogicalCondition(op, operands);
                }

            case BinaryExpressionSyntax comparison:
                return ParseComparison(comparison);

            case InvocationExpressionSyntax invocation:
                // The subquery, list and collection-parameter shapes first: they decline a
                // receiver that is none of theirs without a word, and only then is a string
                // method over a column what remains to be read.
                return ReadSubQueryCondition(invocation) ?? ReadPatternCondition(invocation);

            default:
                return null;
        }
    }

    /// <summary>
    /// A column that stands as a predicate by itself - a Where body, an operand of
    /// <c>&amp;&amp;</c>, <c>||</c> or <c>!</c>. C# takes only a <c>bool</c> in that place and
    /// refuses a <c>bool?</c>, so the member is a truth value that is never null, and it reads
    /// as the comparison with <c>true</c> it is to the provider; its negation as the comparison
    /// with <c>false</c>. Only a column: a value from the scope or an expression in that place
    /// stays unread, as before. Null for anything else.
    /// </summary>
    private QueryOperand? BooleanMember(ExpressionSyntax expression)
    {
        while (expression is ParenthesizedExpressionSyntax parenthesized)
        {
            expression = parenthesized.Expression;
        }

        if (expression is not MemberAccessExpressionSyntax member)
        {
            return null;
        }

        // o.Customer.IsActive: a flag of the referenced entity, through the path (decision 148).
        if (!IsColumnOfScope(member))
        {
            return TryReadReferencePath(member, out var throughReference) && throughReference is { IsColumn: true } ? throughReference : null;
        }

        return ReadOperand(member) is { IsColumn: true, IsAggregate: false } column ? column : null;
    }

    private static QueryOperand BooleanConstant(bool value)
        => QueryOperand.Value(QueryConstant.Of(value ? "true" : "false", ScalarType.Bool));

    /// <summary>
    /// The canonical escape character of a pattern this parser has to escape itself. A
    /// LINQ string method states no escape - the provider chooses one when it translates -,
    /// so the reader chooses this one, and escapes it with itself where the core carries it.
    /// One character for every query, because the same call has to read to the same text
    /// (S2), and one every SQL-shaped target accepts as a literal.
    /// </summary>
    private const char PatternEscape = '!';

    /// <summary>
    /// Reads a string method over a column as a LIKE comparison - the table of decision 051
    /// inverted: <c>StartsWith("x")</c> is <c>x%</c>, <c>EndsWith("x")</c> is <c>%x</c>,
    /// <c>Contains("x")</c> over a column is <c>%x%</c> -, and the provider's own pattern
    /// function as LIKE with the pattern as written. Until these were read, the filter around
    /// them stayed unread and decision 070 refused the whole artifact, so EF Core was a source
    /// of no pattern and its own StartsWith did not survive the identity direction.
    ///
    /// The argument of a string method has to be a literal: a value from the enclosing scope
    /// would make the pattern that value joined with a wildcard, which is an expression the
    /// condition tree has no operand for (decision 083 carries a parameter, not a
    /// concatenation) - reading it as the bare parameter would match other rows, so it stays
    /// unread by name. Where the provider escapes the argument (decision 102 gave the escape
    /// a place), a wildcard in the literal is a literal character and goes out escaped; a
    /// character class opener goes with them, because the SQL Server dialect reads it as one.
    /// The provider's pattern function takes a literal or a parameter as the pattern, and an
    /// escape that is a literal - one that is not is refused, as the SQL and JPQL readers
    /// refuse <c>ESCAPE @e</c>.
    /// </summary>
    private ConditionNode? ReadPatternCondition(InvocationExpressionSyntax invocation)
    {
        if (TryReadProviderPatternFunction(invocation, out var columnExpression, out var patternExpression, out var escapeExpression))
        {
            var column = ReadOperand(columnExpression!);
            if (column is null || !column.IsColumn || column.Function is not null)
            {
                unread ??= ($"'{columnExpression}' as the first argument of the pattern function, which is not a column", null);
                return null;
            }

            // The pattern is a literal, a value from the enclosing scope, or since decision
            // 107 an expression the caller composed - prefix + "%" -, which goes out as
            // written: the caller made the pattern, so a wildcard in the value is a wildcard.
            var pattern = ReadLeaf(patternExpression!);
            if (pattern is null || pattern.Function is not null || !(pattern.IsConstant || pattern.IsParameter || pattern.IsExpression))
            {
                unread ??= ($"'{patternExpression}' as the pattern of the pattern function, which is neither a literal, a value from the enclosing scope nor an expression", null);
                return null;
            }

            if (pattern.IsConstant && pattern.Constant!.Type is not (ScalarType.String or ScalarType.Char))
            {
                unread ??= ($"'{patternExpression}' as the pattern of the pattern function, which is not a string", null);
                return null;
            }

            string? escape = null;
            if (escapeExpression is not null)
            {
                var escapeConstant = escapeExpression is LiteralExpressionSyntax escapeLiteral ? ReadConstant(escapeLiteral) : null;
                if (escapeConstant?.Type is not (ScalarType.String or ScalarType.Char))
                {
                    unread ??= ($"'{escapeExpression}' as the escape of the pattern function, which is not a string literal - the escape is a fact about reading the pattern, not a value from the caller", null);
                    return null;
                }

                escape = escapeConstant.Text;
            }

            return new ComparisonCondition(column, ComparisonOperator.Like, pattern, Escape: escape);
        }

        if (invocation.Expression is not MemberAccessExpressionSyntax member)
        {
            return null;
        }

        var (leading, trailing) = member.Name.Identifier.Text switch
        {
            "StartsWith" => (false, true),
            "EndsWith" => (true, false),
            "Contains" => (true, true),
            _ => (false, false),
        };

        if (!leading && !trailing)
        {
            return null;
        }

        var receiver = ReadOperand(member.Expression);
        if (receiver is null || !receiver.IsColumn || receiver.Function is not null)
        {
            return null;
        }

        var method = member.Name.Identifier.Text;
        if (invocation.ArgumentList.Arguments.Count != 1)
        {
            unread ??= ($"{method}() with {invocation.ArgumentList.Arguments.Count} arguments, an overload the provider does not translate to a pattern", null);
            return null;
        }

        var argument = invocation.ArgumentList.Arguments[0].Expression;

        if (argument is LiteralExpressionSyntax literal)
        {
            var core = ReadConstant(literal);
            if (core.Type is not (ScalarType.String or ScalarType.Char))
            {
                unread ??= ($"{method}() with '{argument}', which is not a string literal", null);
                return null;
            }

            var (text, escape2) = ProviderEscapesStringMethodArguments
                ? EscapeCore(core.Text)
                : (core.Text, (string?)null);

            var likePattern = (leading ? "%" : string.Empty) + text + (trailing ? "%" : string.Empty);

            return new ComparisonCondition(
                receiver,
                ComparisonOperator.Like,
                QueryOperand.Value(QueryConstant.Of(likePattern, ScalarType.String)),
                Escape: escape2);
        }

        // An argument that is not a literal - a value from the enclosing scope, a column, an
        // expression - is the pattern that value joined with the wildcard (decision 107):
        // LIKE over a concatenation. Where the provider escapes the argument at run time (EF
        // Core), the value goes in as EscapePattern under the canonical escape, so that a
        // wildcard in it stays literal in every target as it does in the source (decisions
        // 053 and 065); NHibernate's provider concatenates as written, and so does the model.
        var bound = ReadLeaf(argument);
        if (bound is null)
        {
            unread ??= ($"{method}() with '{argument}', which is neither a string literal nor a value the query representation carries", null);
            return null;
        }

        QueryOperand value = ProviderEscapesStringMethodArguments
            ? QueryOperand.Computed(QueryExpression.Call(QueryFunction.EscapePattern, [bound]))
            : bound;

        var wildcard = QueryOperand.Value(QueryConstant.Of("%", ScalarType.String));
        var anchored = value;
        if (leading)
        {
            anchored = QueryOperand.Computed(QueryExpression.Binary(ExpressionOperator.Concat, wildcard, anchored));
        }

        if (trailing)
        {
            anchored = QueryOperand.Computed(QueryExpression.Binary(ExpressionOperator.Concat, anchored, wildcard));
        }

        return new ComparisonCondition(
            receiver,
            ComparisonOperator.Like,
            anchored,
            Escape: ProviderEscapesStringMethodArguments ? PatternEscape.ToString() : null);
    }

    /// <summary>
    /// The core of a pattern as the provider would escape it: every wildcard the SQL Server
    /// dialect knows (<c>%</c>, <c>_</c>, <c>[</c>) behind the canonical escape, and the escape
    /// behind itself, so that the LINQ target's split (decision 051) reads the same core back.
    /// A core without a wildcard needs no escape and gets none - the text is what the source
    /// wrote, and a stray escape character in it is a literal without a clause.
    /// </summary>
    private static (string Text, string? Escape) EscapeCore(string core)
    {
        if (core.IndexOfAny(['%', '_', '[']) < 0)
        {
            return (core, null);
        }

        var escaped = new StringBuilder(core.Length * 2);
        foreach (var character in core)
        {
            if (character is '%' or '_' or '[' or PatternEscape)
            {
                escaped.Append(PatternEscape);
            }

            escaped.Append(character);
        }

        return (escaped.ToString(), PatternEscape.ToString());
    }

    /// <summary>
    /// Reads Contains and Any over a query root as a subquery condition (decision 061):
    /// <c>chain.Select(x =&gt; x.Col).Contains(value)</c> is IN,
    /// <c>chain.Any()</c> is EXISTS and <c>chain.Any(predicate)</c> is
    /// <c>Where(predicate).Any()</c> - the Any invocation itself has exactly the one-lambda
    /// shape the Where handler reads. A Contains whose receiver is an inline collection of
    /// literals - <c>new[] { 1, 2, 3 }</c>, <c>new int[] { … }</c>, <c>new List&lt;int&gt;
    /// { … }</c> - is IN over a list of values (decision 074); a receiver that is a bare
    /// identifier, or a member of a name that is not a row (<c>query.PageIds</c>), is a
    /// collection from the enclosing scope, which is a collection parameter (decision 083).
    /// Any other receiver - a member of a row, a string - is no subquery and no list and
    /// stays unread.
    /// </summary>
    private ConditionNode? ReadSubQueryCondition(InvocationExpressionSyntax invocation)
    {
        if (invocation.Expression is not MemberAccessExpressionSyntax member)
        {
            return null;
        }

        switch (member.Name.Identifier.Text)
        {
            case "Contains":
                {
                    // A receiver that is a column of a row in scope - p.ProductName - is a
                    // string and Contains over it is a pattern (ReadPatternCondition), not
                    // the head of a chain, whatever the root recognizer would make of the
                    // same two-identifier shape.
                    if (IsColumnOfScope(member.Expression))
                    {
                        return null;
                    }

                    // query.PageIds.Contains(p.PageId): the collection is a member of a value
                    // from the enclosing scope, a collection parameter named by the path like a
                    // scalar one (decision 083) - decided before the decomposition of the
                    // receiver, which would read the member as a navigation of a row the name
                    // is not.
                    var capturedCollection = member.Expression is MemberAccessExpressionSyntax captured
                        ? CapturedMemberName(captured)
                        : null;

                    QueryOperand? right;
                    LinqQueryRoot? root = null;
                    List<ChainStep> steps = [];
                    Action? correlate = null;
                    string? defaultAlias = null;
                    if (capturedCollection is not null)
                    {
                        right = QueryOperand.Bound(
                            QueryParameter.Named(capturedCollection, isCollection: true));
                    }
                    else if (TryDecomposeNested(member.Expression, out root, out steps, out correlate, out defaultAlias))
                    {
                        right = null;
                    }
                    else if (TryReadInlineCollection(member.Expression, out var values))
                    {
                        if (values is null)
                        {
                            return null;
                        }

                        right = values;
                    }
                    else if (member.Expression is IdentifierNameSyntax collection)
                    {
                        right = QueryOperand.Bound(
                            QueryParameter.Named(collection.Identifier.Text, isCollection: true));
                    }
                    else
                    {
                        return null;
                    }

                    var value = invocation.ArgumentList.Arguments.Count == 1
                        ? ReadOperand(invocation.ArgumentList.Arguments[0].Expression)
                        : null;
                    if (value is null)
                    {
                        return null;
                    }

                    if (right is null)
                    {
                        var sub = ReadSubQueryOperand(root!, steps, elementParameter: defaultAlias, afterSource: correlate);
                        if (ProviderMatchesNullInContains && ProjectedValueMayBeNull(sub))
                        {
                            return MatchingExists(value, sub);
                        }

                        right = QueryOperand.Nested(sub);
                    }

                    return new ComparisonCondition(value, ComparisonOperator.In, right);
                }

            // chain.All(p => outer op p.X) and chain.Select(x => x.X).All(v => outer op v) are
            // the quantified comparison outer op ALL (SELECT X …) (decision 119). An All over
            // any other predicate is not read: NOT EXISTS over the negated predicate is what
            // the providers make of it, and a negation over a NULL selects other rows than the
            // quantifier in SQL's logic, so the shape is named and refused rather than guessed.
            case "All":
                {
                    if (!TryDecomposeNested(member.Expression, out var allRoot, out var allSteps, out var allCorrelate, out var allAlias))
                    {
                        return null;
                    }

                    var named = unread;
                    if (ReadQuantifiedCondition(invocation, member, allRoot!, [.. allSteps], allCorrelate, allAlias, Quantifier.All, refuseOtherShapes: false, out _) is { } quantified)
                    {
                        return quantified;
                    }

                    // Any other predicate, and == or != over a value that may be NULL: no
                    // row of the chain fails the predicate, which is how both providers write
                    // All() - NOT EXISTS over the rows where it does not hold (decision 243).
                    // The negated predicate is read as the provider negates it, so the rows
                    // are the source's; EXISTS is two-valued and its negation stands as written.
                    if (invocation.ArgumentList.Arguments is not [{ Expression: SimpleLambdaExpressionSyntax predicate }]
                        || predicate.Body is not ExpressionSyntax held)
                    {
                        unread ??= ($"'{invocation}', an All() without the one predicate lambda the query representation reads", QueryFeature.Subquery);
                        return null;
                    }

                    unread = named;
                    var fails = predicate.WithBody(SyntaxFactory.PrefixUnaryExpression(SyntaxKind.LogicalNotExpression, SyntaxFactory.ParenthesizedExpression(held)));
                    if (OverTheRowsOfTheChain(allSteps, fails, "All") is not { } overRows)
                    {
                        return null;
                    }

                    allSteps.Add(new ChainStep(
                        "Where",
                        Synthesized(member.Expression, "Where", SyntaxFactory.ArgumentList(SyntaxFactory.SingletonSeparatedList(SyntaxFactory.Argument(overRows))))));
                    var counterexample = ReadSubQueryOperand(allRoot!, allSteps, elementParameter: allAlias, afterSource: allCorrelate);
                    return new NotCondition(new ComparisonCondition(QueryOperand.Nested(counterexample), ComparisonOperator.Exists));
                }

            case "Any":
                {
                    if (!TryDecomposeNested(member.Expression, out var root, out var steps, out var correlate, out var defaultAlias))
                    {
                        return null;
                    }

                    // Over a chain that ends in a projection, Any(v => outer op v) is the
                    // quantified comparison outer op ANY (SELECT …) (decision 119). Over an
                    // unprojected chain Any(predicate) keeps the reading of decision 061,
                    // Where(predicate).Any(), which selects the same rows.
                    if (steps.Count > 0 && steps[^1].Name == "Select")
                    {
                        var named = unread;
                        if (ReadQuantifiedCondition(invocation, member, root!, steps, correlate, defaultAlias, Quantifier.Any, refuseOtherShapes: false, out var overNull) is { } quantified)
                        {
                            return quantified;
                        }

                        // A comparison of that shape that pairs a NULL with a NULL is no
                        // quantifier of SQL: it is read as the EXISTS over the projection the
                        // provider writes, with the predicate as the provider compares it
                        // (decision 243).
                        if (overNull)
                        {
                            unread = named;
                            if (invocation.ArgumentList.Arguments is not [{ Expression: SimpleLambdaExpressionSyntax match }]
                                || OverTheRowsOfTheChain(steps, match, "Any") is not { } overRows)
                            {
                                return null;
                            }

                            steps.Add(new ChainStep(
                                "Where",
                                Synthesized(member.Expression, "Where", SyntaxFactory.ArgumentList(SyntaxFactory.SingletonSeparatedList(SyntaxFactory.Argument(overRows))))));
                            var matching = ReadSubQueryOperand(root!, steps, elementParameter: defaultAlias, afterSource: correlate);
                            return new ComparisonCondition(QueryOperand.Nested(matching), ComparisonOperator.Exists);
                        }
                    }

                    if (invocation.ArgumentList.Arguments.Count == 1)
                    {
                        steps.Add(new ChainStep("Where", invocation));
                    }

                    var sub = ReadSubQueryOperand(root!, steps, elementParameter: defaultAlias, afterSource: correlate);
                    return new ComparisonCondition(QueryOperand.Nested(sub), ComparisonOperator.Exists);
                }

            default:
                return null;
        }
    }

    /// <summary>
    /// The predicate of All() or Any() as a predicate over the rows of the chain, for the
    /// EXISTS that tests them (decision 243). Over a chain that ends in a projection the
    /// element is the projected value, not a row: the projection leaves the chain - EXISTS
    /// reads no value - and the predicate takes the projected expression in the element's
    /// place, under the projection's own parameter. Null, with the shape named, where the
    /// projection is not one lambda over one value.
    /// </summary>
    private SimpleLambdaExpressionSyntax? OverTheRowsOfTheChain(List<ChainStep> steps, SimpleLambdaExpressionSyntax predicate, string method)
    {
        if (steps.Count == 0 || steps[^1].Name != "Select")
        {
            return predicate;
        }

        if (steps[^1].Node.ArgumentList.Arguments is not [{ Expression: SimpleLambdaExpressionSyntax { Body: ExpressionSyntax projected } projection }]
            || projected is AnonymousObjectCreationExpressionSyntax or ObjectCreationExpressionSyntax or ImplicitObjectCreationExpressionSyntax or TupleExpressionSyntax
            || predicate.Body is not ExpressionSyntax body)
        {
            unread ??= ($"{method}() over the projection '{steps[^1].Node.ArgumentList}', which is not one lambda over one value the predicate could be read over", QueryFeature.Subquery);
            return null;
        }

        var element = predicate.Parameter.Identifier.Text;
        var value = SyntaxFactory.ParenthesizedExpression(projected);
        var overRows = body.ReplaceNodes(
            body.DescendantNodesAndSelf()
                .OfType<IdentifierNameSyntax>()
                .Where(name => name.Identifier.Text == element
                    && !(name.Parent is MemberAccessExpressionSyntax access && access.Name == name)),
            (_, _) => value);
        steps.RemoveAt(steps.Count - 1);
        return SyntaxFactory.SimpleLambdaExpression(projection.Parameter, overRows);
    }

    /// <summary>
    /// Reads All(predicate) or Any(predicate) over a query root as a quantified comparison
    /// (decision 119). The predicate has to be one relational comparison with the lambda's
    /// parameter on exactly one side: that side is the value the subquery projects - the
    /// parameter itself when the chain already ends in a Select, else an expression over the
    /// row, which becomes the chain's Select -, the other side is the value compared, read in
    /// the enclosing scope. A comparison written with the element on the left is mirrored, so
    /// the representation holds its one shape, subquery on the right. Null for any other
    /// shape; with <paramref name="refuseOtherShapes"/> the shape is named for the refusal,
    /// without it the caller reads the invocation its own way. The chain comes decomposed
    /// from the caller (<see cref="TryDecomposeNested"/>), with the correlation and the
    /// alias a collection navigation at its head brings.
    /// </summary>
    private ConditionNode? ReadQuantifiedCondition(
        InvocationExpressionSyntax invocation,
        MemberAccessExpressionSyntax member,
        LinqQueryRoot root,
        List<ChainStep> steps,
        Action? correlate,
        string? defaultAlias,
        Quantifier quantifier,
        bool refuseOtherShapes,
        out bool overNull)
    {
        overNull = false;
        var method = member.Name.Identifier.Text;
        if (invocation.ArgumentList.Arguments.Count != 1
            || invocation.ArgumentList.Arguments[0].Expression is not SimpleLambdaExpressionSyntax lambda)
        {
            if (refuseOtherShapes)
            {
                unread ??= ($"'{invocation}', an {method}() without the one predicate lambda the query representation reads as a quantified comparison", QueryFeature.Subquery);
            }

            return null;
        }

        var parameter = lambda.Parameter.Identifier.Text;
        if (lambda.Body is not BinaryExpressionSyntax binary
            || MapOperator(binary.Kind()) is not { } op
            || !op.IsRelational())
        {
            if (refuseOtherShapes)
            {
                unread ??= ($"'{lambda.Body}' under {method}(), which is not one relational comparison; the query representation carries a quantifier over one comparison only, and NOT EXISTS over a negated predicate selects other rows where a value is NULL", QueryFeature.Subquery);
            }

            return null;
        }

        var leftNamesElement = Mentions(binary.Left, parameter);
        var rightNamesElement = Mentions(binary.Right, parameter);
        if (leftNamesElement == rightNamesElement)
        {
            if (refuseOtherShapes)
            {
                unread ??= ($"'{binary}' under {method}(), where the element '{parameter}' stands on {(leftNamesElement ? "both sides" : "neither side")} of the comparison; a quantified comparison compares a value of the enclosing query against the one value the subquery projects", QueryFeature.Subquery);
            }

            return null;
        }

        var elementSide = leftNamesElement ? binary.Left : binary.Right;
        var outerSide = leftNamesElement ? binary.Right : binary.Left;
        var oriented = leftNamesElement ? op.Mirrored() : op;

        if (steps.Count > 0 && steps[^1].Name == "Select")
        {
            // The chain projects the value already; the element is that value and nothing
            // else - a member of it would be a second projection the chain does not state.
            if (elementSide is not IdentifierNameSyntax)
            {
                if (refuseOtherShapes)
                {
                    unread ??= ($"'{elementSide}' under {method}() over a projected chain, where the element is the projected value itself and an expression over it is not carried", QueryFeature.Subquery);
                }

                return null;
            }
        }
        else
        {
            // The element side names the value the subquery projects: it becomes the chain's
            // Select, over the same lambda parameter, so that the nested scope reads it as
            // its own projection and the aliases stay the source's.
            var projection = SyntaxFactory.SimpleLambdaExpression(SyntaxFactory.Parameter(SyntaxFactory.Identifier(parameter)), elementSide);
            steps.Add(new ChainStep(
                "Select",
                Synthesized(member.Expression, "Select", SyntaxFactory.ArgumentList(SyntaxFactory.SingletonSeparatedList(SyntaxFactory.Argument(projection))))));
        }

        // The compared value belongs to the enclosing scope and is read there, before the
        // nested scope opens, so a correlated subquery does not take it for one of its own.
        var outer = ReadOperand(outerSide);
        if (outer is null)
        {
            return null;
        }

        var subQuery = QueryOperand.Nested(ReadSubQueryOperand(root, steps, elementParameter: defaultAlias, afterSource: correlate));

        // == and != under the lambda pair a NULL with a NULL as C# does - both providers write
        // them so (decision 156) - and no quantifier of SQL does.
        if (oriented is ComparisonOperator.Equal or ComparisonOperator.NotEqual
            && (MayBeNull(outer) || ProjectedValueMayBeNull(subQuery.SubQuery!)))
        {
            unread ??= ($"'{binary}' under {method}() over a value that may be NULL, where the provider pairs a NULL with a NULL and no quantifier of SQL does", QueryFeature.Subquery);
            overNull = true;
            return null;
        }

        if (QuantifiedComparisons.RewriteNote(oriented, quantifier) is { } note)
        {
            Report(ConversionRecordKind.Convention, note, QueryFeature.Subquery);
        }

        return ComparisonCondition.Quantified(outer, oriented, quantifier, subQuery);
    }

    /// <summary>
    /// Whether the expression names the identifier as a value - as itself or as the row a
    /// member is read from -, and not merely as the name of a member (<c>x.p</c>).
    /// </summary>
    private static bool Mentions(ExpressionSyntax expression, string identifier)
        => expression.DescendantNodesAndSelf()
            .OfType<IdentifierNameSyntax>()
            .Any(name => name.Identifier.Text == identifier
                && !(name.Parent is MemberAccessExpressionSyntax access && access.Name == name));

    /// <summary>
    /// Reads an inline collection of literals as the values of an IN list (decision 074).
    /// Three C# spellings carry one: an implicit array, a typed array with an initializer,
    /// and an object creation with a collection initializer. A bare identifier among the
    /// elements is a value from the enclosing scope, so a parameter, which stands among the
    /// values since decision 102. Returns false when the expression is none of the three
    /// spellings; returns true with a null operand when it is one but an element sinks it -
    /// a null literal is no value the model carries (decision 002), and an empty
    /// initializer is a predicate no target writes as a filter.
    /// </summary>
    private bool TryReadInlineCollection(ExpressionSyntax expression, out QueryOperand? values)
    {
        values = null;

        var initializer = expression switch
        {
            ImplicitArrayCreationExpressionSyntax implicitArray => implicitArray.Initializer,
            ArrayCreationExpressionSyntax array => array.Initializer,
            ObjectCreationExpressionSyntax creation when creation.Initializer?.IsKind(SyntaxKind.CollectionInitializerExpression) == true
                => creation.Initializer,
            _ => null,
        };

        if (initializer is null)
        {
            return false;
        }

        if (initializer.Expressions.Count == 0)
        {
            unread ??= ("an empty collection as the receiver of Contains, which is a predicate no target writes as a filter", null);
            return true;
        }

        var elements = new List<QueryOperand>(initializer.Expressions.Count);
        foreach (var element in initializer.Expressions)
        {
            if (IsNullLiteral(element))
            {
                unread ??= ("null among the values of an inline collection, which is no value the query representation carries", null);
                return true;
            }

            var operand = ReadOperand(element);
            if (operand is not null && operand.IsParameter)
            {
                elements.Add(operand);
                continue;
            }

            if (operand is null || !operand.IsConstant || operand.Function is not null)
            {
                unread ??= ($"'{element}' among the values of an inline collection, which is not a literal", null);
                return true;
            }

            elements.Add(operand);
        }

        values = QueryOperand.ValueList(elements);
        return true;
    }

    /// <summary>
    /// Reads a nested chain into a subquery operand (decision 061). The scope is closed
    /// with PopOperand, so its instructions become the operand's body rather than
    /// instructions of the enclosing query, and the enclosing source alias survives the
    /// nested source step. The element parameter, when given, names the nested scope
    /// where the chain itself has no lambda to take the name from.
    /// </summary>
    private SubQueryInstruction ReadSubQueryOperand(
        LinqQueryRoot root,
        List<ChainStep> steps,
        Action? beforeClose = null,
        string? elementParameter = null,
        Action? afterSource = null)
    {
        var enclosingAlias = sourceAlias;

        queryBuilder.Push();
        nestedScopes++;
        try
        {
            EmitChain(root, steps, beforeClose, elementParameter, afterSource);
        }
        finally
        {
            nestedScopes--;
        }

        sourceAlias = enclosingAlias;

        return queryBuilder.PopOperand();
    }

    /// <summary>
    /// Whether the expression is a member of a row in scope - <c>c.Orders</c> under a lambda
    /// over c -, which at the head of a chain is a collection navigation of that row and not
    /// a set of the context: a lambda parameter is never the context. The alias is the row's
    /// - the parameter stands for the alias of its scope -, the navigation the member's name.
    /// </summary>
    private bool IsNavigationOfRow(ExpressionSyntax expression, out string? alias, out string? navigation)
    {
        alias = navigation = null;

        if (expression is not MemberAccessExpressionSyntax { Expression: IdentifierNameSyntax head } member)
        {
            return false;
        }

        var name = head.Identifier.Text;
        if (aliasSubstitutions.TryGetValue(name, out var substituted))
        {
            alias = substituted;
        }
        else if (AliasesInScope().Contains(name))
        {
            alias = name;
        }
        else
        {
            return false;
        }

        navigation = member.Name.Identifier.Text;
        return true;
    }

    /// <summary>
    /// The nested chain of a subquery operand (decision 061). A head that is a member of a
    /// row in scope - <c>c.InvoiceLines.Any(o =&gt; …)</c> - is a collection navigation of
    /// that row: the provider reads it as the rows of the navigation's target that belong to
    /// the outer row, and so does this reading, from the relation of the mapping, exactly as
    /// the join along an association path (decision 101) - the source is the target entity
    /// of the relation and <paramref name="correlate"/> adds FK = PK over its column pairs to
    /// the nested scope once the source is emitted and the nested alias is known. Read as a
    /// set of the context, which is what the root recognizer makes of the shape, the
    /// subquery lost its correlation without a word and the query returned other rows
    /// (decision 053). What the maps lack is named in <see cref="unread"/> and never guessed
    /// (decision 067): the mapping of the row, a relation of the name, the target entity,
    /// the column pairs, and a many-to-many relation, whose rows are two joins away.
    /// <paramref name="defaultAlias"/> is the alias of the nested rows where no lambda of the
    /// chain names them, unique among the aliases in scope, because the outer row is referred
    /// to from the nested scope and the first letter of the entity may be its alias already.
    /// False where the expression is no chain, or a navigation the maps cannot derive.
    /// </summary>
    private bool TryDecomposeNested(
        ExpressionSyntax expression,
        out LinqQueryRoot? root,
        out List<ChainStep> steps,
        out Action? correlate,
        out string? defaultAlias)
    {
        correlate = null;
        defaultAlias = null;

        if (!TryDecompose(expression, out root, out steps, out var rootExpression, navigationIsRoot: true))
        {
            return false;
        }

        if (!IsNavigationOfRow(rootExpression!, out var alias, out var navigation))
        {
            return true;
        }

        var written = rootExpression!.ToString();
        var owner = MapOfAlias(alias!);
        if (owner is null)
        {
            unread ??= ($"'{written}', a navigation of the row '{alias}', whose entity mapping is not part of the conversion, so no relation was there to derive the correlation of the subquery with the row from", QueryFeature.Subquery);
            return false;
        }

        var relation = owner.Relations.FirstOrDefault(r =>
            string.Equals(r.SourceNavigationProperty, navigation, StringComparison.OrdinalIgnoreCase));
        if (relation is null)
        {
            unread ??= ($"'{written}', which names no association the mapping of '{owner.Entity.Name}' declares, so no relation was there to derive the correlation of the subquery with the row from", QueryFeature.Subquery);
            return false;
        }

        if (relation.Cardinality == Cardinality.ManyToMany)
        {
            unread ??= ($"'{written}', the many-to-many relation to '{relation.TargetEntity}', whose rows are reached over its junction entity by two joins, which the subquery does not derive", QueryFeature.Subquery);
            return false;
        }

        var target = entityMaps?.FirstOrDefault(m =>
            string.Equals(m.Entity?.Name, relation.TargetEntity, StringComparison.OrdinalIgnoreCase));
        if (target is null)
        {
            unread ??= ($"'{written}', a navigation to the entity '{relation.TargetEntity}', which is not part of the conversion", QueryFeature.Subquery);
            return false;
        }

        if (RelationJoin.Uncarried(relation, owner, target) is { } uncarried)
        {
            unread ??= ($"'{written}', which {uncarried}", QueryFeature.Subquery);
            return false;
        }

        var pairs = ColumnPairsOf(relation, owner, target);
        if (pairs.Count == 0)
        {
            queryBuilder.DemandRelation(owner, relation, target);
            unread ??= ($"'{written}', a navigation whose relation to '{relation.TargetEntity}' states no foreign key columns and the database catalog supplied none, so the correlation of the subquery with the row could not be derived", QueryFeature.Subquery);
            return false;
        }

        root = new LinqQueryRoot(target.Entity.Name);
        defaultAlias = ParameterOutside(target.Entity.Name, []);
        var outerAlias = alias!;
        correlate = () => queryBuilder.Where(AssociationCondition(relation, pairs, outerAlias, sourceAlias));
        return true;
    }

    private static void Flatten(ConditionNode node, LogicalOperator op, List<ConditionNode> into)
    {
        if (node is LogicalCondition logical && logical.Operator == op)
        {
            into.AddRange(logical.Operands);
            return;
        }

        into.Add(node);
    }

    private ConditionNode? ParseComparison(BinaryExpressionSyntax binary)
    {
        var op = MapOperator(binary.Kind());
        if (op is null)
        {
            return null;
        }

        bool leftIsNull = IsNullLiteral(binary.Left);
        bool rightIsNull = IsNullLiteral(binary.Right);

        if (leftIsNull && rightIsNull)
        {
            return null;
        }

        // A comparison with a null literal is normalized to IS NULL / IS NOT NULL
        // (decision 002).
        if (leftIsNull || rightIsNull)
        {
            if (op is not (ComparisonOperator.Equal or ComparisonOperator.NotEqual))
            {
                return null;
            }

            var tested = leftIsNull ? binary.Right : binary.Left;

            // o.Customer != null: the test of a reference is the test of its foreign key
            // columns (decision 148), as it is in HQL and JPQL (decision 101).
            if (TryReadReferenceNullness(tested, negated: op == ComparisonOperator.NotEqual, out var nullness))
            {
                return nullness;
            }

            var operand = ReadOperand(tested);
            if (operand is null)
            {
                return null;
            }

            return new ComparisonCondition(
                operand,
                op == ComparisonOperator.Equal ? ComparisonOperator.IsNull : ComparisonOperator.IsNotNull);
        }

        var left = ReadOperand(binary.Left);
        var right = ReadOperand(binary.Right);
        if (left is null || right is null)
        {
            return null;
        }

        return new ComparisonCondition(left, op.Value, right);
    }

    /// <summary>
    /// One operand of the six shapes (decisions 024, 061, 074, 083, 107): a column of a row
    /// in scope, a literal, a moment, a terminal aggregate over a chain as a scalar subquery,
    /// a value from the enclosing scope as a parameter, and since decision 107 an expression
    /// - the arithmetic operators, <c>+</c> as a concatenation where a side is a string
    /// literal, <c>??</c>, the conditional operator, the members and methods of System.String
    /// and System.DateTime that the vocabulary names, <c>Math.Abs</c>, <c>DateTime.Now</c> -
    /// and the aggregate of a group over a column or an expression. Null for what the
    /// representation does not carry, with the construct named in <see cref="unread"/>
    /// where the parser can name it.
    /// </summary>
    private QueryOperand? ReadOperand(ExpressionSyntax expression)
    {
        ReaderStack.Ensure();

        // g.Key and g.Key.Part read back to the key they name (decision 113), wherever they
        // stand - g.Key.Year over a single key of a moment is the year of that key, read by
        // the member case below once g.Key has been read. The key object of a grouping by
        // several keys is no value any clause points at.
        if (NamesTheGroupingKey(expression))
        {
            if (ResolveGroupingKey(expression) is { } key)
            {
                return key.Key;
            }

            if (expression is MemberAccessExpressionSyntax { Name.Identifier.ValueText: "Key" })
            {
                unread ??= ($"the key object '{expression}' of a grouping by several keys, which no clause of the representation points at", QueryFeature.Grouping);
                return null;
            }
        }

        switch (expression)
        {
            case ParenthesizedExpressionSyntax parenthesized:
                return ReadOperand(parenthesized.Expression);

            // DateTime.Now is the current moment; UtcNow is another moment and stays refused
            // by name (decision 107). Before the column reading, which the two-identifier
            // shape would otherwise take for a column Now of a table DateTime.
            case MemberAccessExpressionSyntax { Name.Identifier.Text: "Now" or "UtcNow" } clock
                when WrittenName(clock.Expression) is "DateTime" or "System.DateTime" or "global::System.DateTime":
                if (clock.Name.Identifier.Text == "UtcNow")
                {
                    unread ??= ("DateTime.UtcNow, which is another moment than the current timestamp of the database and outside the vocabulary of expressions", QueryFeature.Expression);
                    return null;
                }

                return QueryOperand.Computed(QueryExpression.Call(QueryFunction.CurrentTimestamp, []));

            // query.PageId, this._limit: a member of a name that is not a row of the query is
            // a value from the enclosing scope, read as a bare name is (decision 083). Before
            // the column reading, which would take the name for an alias no row has.
            case MemberAccessExpressionSyntax captured when CapturedMemberName(captured) is { } capturedName:
                if (captured.Expression is IdentifierNameSyntax capturedHead)
                {
                    capturedNames.Add(capturedHead);
                }

                return QueryOperand.Bound(QueryParameter.Named(capturedName));

            case MemberAccessExpressionSyntax member when member.Expression is IdentifierNameSyntax identifier:
                return ColumnUnlessNavigation(AliasFor(identifier.Identifier.Text), member.Name.Identifier.Text, member);

            // x.o.PlacedAt after a join: the middle member is a row of the joined result, in
            // this scope or an enclosing one, and names the table.
            case MemberAccessExpressionSyntax nested when TryResolveInScope(nested, out _, out var resolved) && resolved is { } column:
                return ColumnUnlessNavigation(column.Alias, column.Column, nested);

            // The members of the vocabulary over an operand: c.Name.Length, o.PlacedAt.Year -
            // unless the receiver is a reference, whose member of that name is a column of the
            // referenced entity (o.Period.Year), read as the path below (decision 148).
            case MemberAccessExpressionSyntax { Name.Identifier.Text: "Length" or "Year" or "Month" or "Day" } part
                when !IsReference(part.Expression):
                {
                    var receiver = ReadLeaf(part.Expression);
                    if (receiver is null)
                    {
                        return null;
                    }

                    var function = part.Name.Identifier.Text switch
                    {
                        "Length" => QueryFunction.Length,
                        "Year" => QueryFunction.Year,
                        "Month" => QueryFunction.Month,
                        _ => QueryFunction.Day,
                    };

                    return QueryOperand.Computed(QueryExpression.Call(function, [receiver]));
                }

            // o.Customer.Name, x.o.Customer.Region.Name: a path through a reference of the row
            // (decision 148) - the foreign key column where it ends on the key the reference
            // points at, a column of the joined entity under an implicit join otherwise.
            case MemberAccessExpressionSyntax path when TryReadReferencePath(path, out var throughReference):
                return throughReference;

            case LiteralExpressionSyntax literal:
                return QueryOperand.Value(ReadConstant(literal));

            case PrefixUnaryExpressionSyntax negation when negation.IsKind(SyntaxKind.UnaryMinusExpression)
                                                          && negation.Operand is LiteralExpressionSyntax inner:
                return QueryOperand.Value(Negate(ReadConstant(inner)));

            case ObjectCreationExpressionSyntax creation:
                if (ReadConstruction(creation) is { } constructed)
                {
                    return QueryOperand.Value(constructed);
                }

                if (LiteralLessScalar(TypeName(creation.Type)) is { } created)
                {
                    unread ??= ($"the construction '{creation}', which is not one of the constructions of a {created.Name} from literals that the parser evaluates without running the program", null);
                }

                return null;

            case BinaryExpressionSyntax binary:
                return ReadBinary(binary);

            case ConditionalExpressionSyntax conditional:
                return ReadConditional(conditional);

            case InvocationExpressionSyntax invocation:
                if (ReadOneGroupSubQuery(invocation) is { } oneGroupSubQuery)
                {
                    return oneGroupSubQuery;
                }

                if (ReadScalarSubQuery(invocation) is { } scalarSubQuery)
                {
                    return scalarSubQuery;
                }

                if (TryReadAggregate(invocation, out var aggregate))
                {
                    return aggregate;
                }

                return ReadFunctionInvocation(invocation);

            case IdentifierNameSyntax identifier:
                return ValueFromScope(identifier);

            // (long)x, (int)x, (float)x, (double)x: the conversions of decision 113 into the
            // numbers the vocabulary converts into, which EF Core translates to CAST.
            case CastExpressionSyntax cast:
                return ReadNumericCast(cast);

            case InterpolatedStringExpressionSyntax:
                unread ??= ($"the interpolated string '{expression}', which composes text in a way the vocabulary of expressions does not carry", QueryFeature.Expression);
                return null;

            default:
                return null;
        }
    }

    /// <summary>
    /// The projection a scope needs when a path brought implicit joins into it and nothing
    /// was projected (decision 148): the source's chain materializes the row it ranges over,
    /// but without a projection the targets materialize the whole joined row (rule Q3), the
    /// row of each implicit join in it - a pair of entities in HQL, a tuple in LINQ, the
    /// columns of every table in SQL. So the row of the scope is projected whole, as one side
    /// of a join is. A row a result selector composed has no such projection, and the joined
    /// row the targets materialize then carries the rows of the implicit joins too, which is
    /// said.
    /// </summary>
    private void ProjectTheRowPastImplicitJoins()
    {
        if (implicitJoins.Count == 0 || scopeProjected || scopeProjectsRow || groupingKeys.Count > 0)
        {
            return;
        }

        switch (row)
        {
            case EntityRow { Alias: var alias }:
                queryBuilder.Project(QueryOperand.Column(alias, "*"));
                scopeProjectsRow = true;
                break;

            case JoinedRow { Members.Count: > 0 }:
                Report(
                    ConversionRecordKind.Loss,
                    $"The joined row the chain materializes is composed by its result selector, and a path through a reference added the implicit join{(implicitJoins.Count == 1 ? string.Empty : "s")} {Listed(implicitJoins.Values.Select(joined => joined.Alias))} to it, which the representation cannot leave out of a whole joined row; the materialized row carries {(implicitJoins.Count == 1 ? "that row" : "those rows")} too.",
                    QueryFeature.Projection);
                break;
        }
    }

    /* ---- a path through a reference in an operand (decision 148) ---------------------- */

    /// <summary>
    /// Reads <c>o.Customer.Name</c>, <c>x.o.Customer.Region.Name</c>: a path from a row of an
    /// entity in scope through one or more references to a member (decision 148, paper rule
    /// Q7) - the shape JPQL and HQL read since decision 144, in LINQ. The reference before the
    /// member, where it is an owning one and the member is the key it references, is the
    /// foreign key column the holder carries - the reading both providers make, without a
    /// join, and the inverse of the property the EF Core entity builder declares for such a
    /// column; every other reference on the path is a join derived from the relation, one
    /// per reference and body, of the kind the provider says. False where the expression is
    /// no such path - its head is no row of an entity the conversion maps, or its second
    /// part no association of that entity -, for the other shapes to read; true with a null
    /// operand where the path is one but cannot be derived, the reason in <see cref="unread"/>
    /// for the clause to refuse or drop as it does any operand it cannot read (decision 070).
    /// </summary>
    private bool TryReadReferencePath(MemberAccessExpressionSyntax written, out QueryOperand? operand)
    {
        operand = null;
        if (PathOf(written) is not { Count: >= 3 } path
            || HeadOf(path, out var index) is not { Map: not null } current
            || index > path.Count - 2
            || RelationOf(current.Map, path[index]) is null)
        {
            return false;
        }

        var spelling = string.Join('.', path);

        // A path that ends on a reference or a collection names a row, not a value: the model
        // has no operand for it, as for o.Customer alone, and it is left unread before any
        // join is made for it (decision 148).
        if (IsReference(written))
        {
            unread ??= ($"'{spelling}', a navigation rather than a column, which no operand of the query representation stands for", null);
            return true;
        }

        for (; index < path.Count - 1; index++)
        {
            if (index == path.Count - 2 && ForeignKeyOf(current, path[index], path[^1]) is { } foreignKey)
            {
                operand = foreignKey;
                return true;
            }

            var joined = ImplicitJoin(current, path[index], spelling);
            if (joined is null)
            {
                return true;
            }

            current = joined;
        }

        operand = QueryOperand.Column(current.Alias, ColumnIn(current.Map, path[^1]));
        return true;
    }

    /// <summary>
    /// <c>o.Customer != null</c>, <c>o.Customer.Region == null</c>: the test of a reference for
    /// null is the test of its foreign key columns under the holder (decision 148), as it is in
    /// HQL and JPQL (decision 101) and as both providers translate it - every column of the
    /// pairs, more than one under And. The references before the last are crossed as a path
    /// is. False where the expression names no reference; true with a null condition where the
    /// reference is one whose nullness the representation does not carry - a collection, a
    /// reference whose key the other side holds, one without columns -, the reason in
    /// <see cref="unread"/>.
    /// </summary>
    private bool TryReadReferenceNullness(ExpressionSyntax tested, bool negated, out ConditionNode? condition)
    {
        condition = null;
        if (PathOf(tested) is not { Count: >= 2 } path
            || HeadOf(path, out var index) is not { Map: not null } current
            || index > path.Count - 1
            || RelationOf(current.Map, path[index]) is null)
        {
            return false;
        }

        var spelling = string.Join('.', path);
        for (; index < path.Count - 1; index++)
        {
            var joined = ImplicitJoin(current, path[index], spelling);
            if (joined is null)
            {
                return true;
            }

            current = joined;
        }

        // A path that ends on a column behind the references (o.Customer.CustomerName == null)
        // is no test of a reference: the comparison reads it as a path to a column, through
        // the joins just made.
        if (RelationOf(current.Map, path[^1]) is not { } relation)
        {
            return false;
        }

        var test = negated ? "!= null" : "== null";
        var why = relation switch
        {
            { Cardinality: Cardinality.OneToMany or Cardinality.ManyToMany } =>
                "a collection, which is never null and whose emptiness the query representation does not test",
            { Role: RelationRole.Inverse } =>
                "a reference whose foreign key the other side holds, so its nullness is the absence of a row there, which is not derived",
            _ when PairsOf(relation, current.Map!).Count == 0 =>
                "a reference whose foreign key columns neither the relation states nor the database catalog supplied, so no column was there to test",
            _ => null,
        };

        if (why is not null)
        {
            unread ??= ($"the test '{spelling} {test}' of {why}", null);
            return true;
        }

        var op = negated ? ComparisonOperator.IsNotNull : ComparisonOperator.IsNull;
        var conjuncts = PairsOf(relation, current.Map!)
            .Select(pair => (ConditionNode)new ComparisonCondition(QueryOperand.Column(current.Alias, ColumnNameOf(pair.Source)), op))
            .ToList();

        condition = conjuncts.Count == 1 ? conjuncts[0] : new LogicalCondition(LogicalOperator.And, conjuncts);
        return true;
    }

    /// <summary>
    /// The column whose non-null values a conditional count over a reference counts
    /// (decision 148): the one foreign key column of an owning single-valued reference, under
    /// the holder, the references before it crossed as a path is. Null with the reason in
    /// <see cref="unread"/> where the reference has no such column - a collection, an
    /// inverse side, no pairs - or more than one, since the count of one column of a
    /// composite key is not the count of the rows that have the whole reference.
    /// </summary>
    private QueryOperand? CountedReference(ExpressionSyntax reference)
    {
        var path = PathOf(reference)!;
        var current = HeadOf(path, out var index)!;
        var spelling = string.Join('.', path);
        for (; index < path.Count - 1; index++)
        {
            var joined = ImplicitJoin(current, path[index], spelling);
            if (joined is null)
            {
                return null;
            }

            current = joined;
        }

        var relation = RelationOf(current.Map, path[^1])!;
        if (relation is { Role: RelationRole.Owning, Cardinality: Cardinality.ManyToOne or Cardinality.OneToOne }
            && PairsOf(relation, current.Map!) is [var pair])
        {
            return QueryOperand.Column(current.Alias, ColumnNameOf(pair.Source));
        }

        unread ??= ($"the count of the rows whose reference '{spelling}' is set, which the query representation counts only as the one foreign key column of an owning reference, and '{spelling}' has no such column", QueryFeature.Aggregation);
        return null;
    }

    /// <summary>
    /// Whether the expression is a path from a row of an entity in scope that ends on a
    /// reference of the entity it reaches, every part crossed being an association the maps
    /// resolve - decided without reading, for the member of the vocabulary to step aside
    /// where its receiver is a reference (decision 148).
    /// </summary>
    private bool IsReference(ExpressionSyntax expression)
    {
        if (PathOf(expression) is not { Count: >= 2 } path || HeadOf(path, out var index) is not { } row)
        {
            return false;
        }

        var map = row.Map;
        for (; index < path.Count; index++)
        {
            if (RelationOf(map, path[index]) is not { } relation)
            {
                return false;
            }

            if (index < path.Count - 1)
            {
                map = MapFor(relation.TargetEntity);
            }
        }

        return true;
    }

    /// <summary>
    /// The row of an entity a path starts from and the index of the first part after it: the
    /// row the head names as the alias of the scope or of one around it (through the name a
    /// later step's lambda gave the rows), the row a join is bringing in while its condition
    /// is read, or the row a member of a joined row leads to (<c>x.o</c>). Null where the head
    /// leads to no row of an entity.
    /// </summary>
    private EntityRow? HeadOf(List<string> path, out int index)
    {
        index = 1;
        var head = AliasFor(path[0]);

        foreach (var shape in ScopeRows())
        {
            switch (shape)
            {
                case EntityRow entity when string.Equals(entity.Alias, head, StringComparison.OrdinalIgnoreCase):
                    return entity;

                case JoinedRow joined when joined.Members.ContainsKey(path[1]):
                    RowShape current = joined;
                    while (current is JoinedRow nested && index < path.Count && nested.Members.TryGetValue(path[index], out var member))
                    {
                        current = member;
                        index++;
                    }

                    return current as EntityRow;
            }
        }

        return joiningRow is { } joining && string.Equals(joining.Alias, head, StringComparison.OrdinalIgnoreCase) ? joining : null;
    }

    private static Relation? RelationOf(EntityMap? map, string navigation)
        => map?.Relations.FirstOrDefault(r => string.Equals(r.SourceNavigationProperty, navigation, StringComparison.OrdinalIgnoreCase));

    /// <summary>The column pairs of a relation, from the owning counterpart where it states none itself (decision 012); the target's mapping is looked up by name.</summary>
    private IReadOnlyList<ColumnPair> PairsOf(Relation relation, EntityMap owner)
        => MapFor(relation.TargetEntity) is { } target ? ColumnPairsOf(relation, owner, target) : relation.ColumnPairs;

    private static string ColumnNameOf(PropertyMap map) => map.ColumnName ?? map.Property.Name;

    /// <summary>
    /// The foreign key column under <paramref name="holder"/> that a path through an owning
    /// single-valued reference to the key it references stands for, or null where the
    /// reference is not that - not declared, a collection, an inverse side whose key the other
    /// entity holds - or the member is no referenced key column of its pairs. Both providers
    /// read the path so, without a join, which is why the kind of the join is not asked.
    /// </summary>
    private QueryOperand? ForeignKeyOf(EntityRow holder, string navigation, string member)
    {
        if (holder.Map is not { } owner
            || RelationOf(owner, navigation) is not { Role: RelationRole.Owning, Cardinality: Cardinality.ManyToOne or Cardinality.OneToOne } relation)
        {
            return null;
        }

        var pair = PairsOf(relation, owner).FirstOrDefault(p => string.Equals(p.Target.Property.Name, member, StringComparison.OrdinalIgnoreCase));
        return pair is null ? null : QueryOperand.Column(holder.Alias, ColumnNameOf(pair.Source));
    }

    /// <summary>
    /// The row of the implicit join a path makes by crossing the single-valued reference
    /// <paramref name="navigation"/> of the entity under <paramref name="owner"/> (decision
    /// 148): the one already made for that reference in this body, or a new join of the
    /// reference's target under an alias of its own, with the condition derived from the
    /// relation the way a join along the association path is (decision 101) and of the kind
    /// the provider writes for a reference whose foreign key may or may not hold NULL. Null,
    /// with the reason in <see cref="unread"/>, where the maps of the conversion do not
    /// resolve the reference - nothing is guessed (decision 067) -, where the association is a
    /// collection, which LINQ navigates by a second from or an aggregate over it, or inside the
    /// condition of a join, whose joined row is not in the query yet.
    /// </summary>
    private EntityRow? ImplicitJoin(EntityRow owner, string navigation, string path)
    {
        var key = $"{owner.Alias}.{navigation}";
        if (implicitJoins.TryGetValue(key, out var existing))
        {
            return existing;
        }

        if (owner.Map is not { } ownerMap)
        {
            unread ??= ($"'{key}' in the path '{path}', which needs the mapping of the entity behind '{owner.Alias}', which is not part of the conversion, so no relation was there to derive the implicit join from", QueryFeature.Join);
            return null;
        }

        var relation = RelationOf(ownerMap, navigation);
        if (relation is null)
        {
            unread ??= ($"'{key}' in the path '{path}', which names no association the mapping of '{ownerMap.Entity.Name}' declares, so no relation was there to derive the implicit join from", QueryFeature.Join);
            return null;
        }

        if (relation.Cardinality is Cardinality.OneToMany or Cardinality.ManyToMany)
        {
            unread ??= ($"'{key}' in the path '{path}', which navigates the collection '{navigation}' of '{ownerMap.Entity.Name}', and a path crosses single-valued references only - a collection is joined by a second from or aggregated over", QueryFeature.Join);
            return null;
        }

        if (joiningRow is not null)
        {
            unread ??= ($"'{key}' in the path '{path}', which would bring an implicit join of '{relation.TargetEntity}' inside the condition of a join, where the joined entity is not in scope yet", QueryFeature.Join);
            return null;
        }

        var target = MapFor(relation.TargetEntity);
        if (target is null)
        {
            unread ??= ($"'{key}' in the path '{path}', which leads to the entity '{relation.TargetEntity}', which is not part of the conversion", QueryFeature.Join);
            return null;
        }

        if (RelationJoin.Uncarried(relation, ownerMap, target) is { } uncarried)
        {
            unread ??= ($"'{key}' in the path '{path}', which {uncarried}", QueryFeature.Join);
            return null;
        }

        var pairs = ColumnPairsOf(relation, ownerMap, target);
        if (pairs.Count == 0)
        {
            queryBuilder.DemandRelation(ownerMap, relation, target);
            unread ??= ($"'{key}' in the path '{path}', whose relation to '{relation.TargetEntity}' states no foreign key columns and the database catalog supplied none, so the implicit join could not be derived", QueryFeature.Join);
            return null;
        }

        // A reference crossed from a row that may be absent leads to a row that may be absent,
        // whatever its own foreign key says: an inner join behind the outer one would drop
        // the very rows the outer one kept (decision 151).
        var kind = ImplicitJoinKind(owner.Optional || ForeignKeyMayBeNull(ownerMap, relation, pairs));
        var joined = new EntityRow(ImplicitAlias(owner.Alias, navigation), target, Optional: kind != JoinKind.Inner);
        queryBuilder.Join(kind, sourceAlias, Qualify(target, target.Table ?? relation.TargetEntity), AssociationCondition(relation, pairs, owner.Alias, joined.Alias), joined.Alias);
        implicitJoins[key] = joined;

        return joined;
    }

    /// <summary>
    /// Whether the foreign key of a reference may hold NULL, from what the mapping states
    /// (decision 148), in the order the EF Core entity builder reads the same facts: an
    /// inverse single-valued reference always, since the row of the other side may be absent;
    /// for an owning one the column fact of a pair's foreign key property, else the
    /// nullability of its language type (<c>int?</c>); where no pair states anything - a
    /// column no scalar property maps -, the map of the navigation property (<c>Customer?</c>);
    /// and with nothing stated at all, optional, as EF Core takes an unstated reference.
    /// </summary>
    private static bool ForeignKeyMayBeNull(EntityMap owner, Relation relation, IReadOnlyList<ColumnPair> pairs)
    {
        if (relation.Role == RelationRole.Inverse)
        {
            return true;
        }

        var stated = pairs
            .Select(pair => pair.Source.IsNullable ?? (pair.Source.Property.Type is { } type ? type.IsNullable : (bool?)null))
            .ToList();
        if (stated.Any(nullable => nullable == true))
        {
            return true;
        }

        if (stated.All(nullable => nullable == false))
        {
            return false;
        }

        var navigation = owner.PropertyMaps.FirstOrDefault(pm => string.Equals(pm.Property.Name, relation.SourceNavigationProperty, StringComparison.OrdinalIgnoreCase));
        return navigation?.IsNullable ?? (navigation?.Property.Type is { } navigationType ? navigationType.IsNullable : true);
    }

    /// <summary>
    /// The alias of an implicit join: the alias of the path and the navigation, joined by an
    /// underscore (<c>o_Customer</c>), which says where the row came from and is no name the
    /// source wrote; numbered where the scope, a definition or another implicit join has it.
    /// </summary>
    private string ImplicitAlias(string alias, string navigation)
    {
        var taken = AliasesInScope();
        foreach (var joined in implicitJoins.Values)
        {
            taken.Add(joined.Alias);
        }

        var stem = $"{alias}_{navigation}";
        var candidate = stem;
        for (var number = 2; taken.Contains(candidate) || queryBuilder.Defines(candidate); number++)
        {
            candidate = stem + number;
        }

        return candidate;
    }

    /* ---- expressions (decision 107) --------------------------------------------------- */

    /// <summary>
    /// The lambda parameters that stand for a row of the source without being its alias:
    /// the element of a group inside an aggregate's lambda (<c>g.Sum(x =&gt; x.Price * x.Quantity)</c>),
    /// whose columns belong to the source. Consulted by the column reading, so that an
    /// expression inside the lambda qualifies its columns the way a bare column there always
    /// has been.
    /// </summary>
    private readonly Dictionary<string, string> aliasSubstitutions = new(StringComparer.Ordinal);

    private string AliasFor(string identifier)
        => aliasSubstitutions.GetValueOrDefault(identifier, identifier);

    /// <summary>
    /// The column a member of a row names - unless the mapping behind the row declares the
    /// member a navigation of one of its relations: <c>o.Customer</c> is a reference to
    /// another row, not a column, and read as one it became a column no table has
    /// (<c>o.Customer IS NOT NULL</c>, <c>COUNT(o.Customer)</c>). The model has no operand
    /// for a reference, so the member is not read, and the clause around it answers as it
    /// does for any operand it cannot read (decision 070).
    /// </summary>
    private QueryOperand? ColumnUnlessNavigation(string alias, string member, ExpressionSyntax written)
    {
        if (MapOfAlias(alias)?.Relations.Any(r => string.Equals(r.SourceNavigationProperty, member, StringComparison.Ordinal)) == true)
        {
            unread ??= ($"'{written}', a navigation of the entity rather than a column, which no operand of the query representation stands for", null);
            return null;
        }

        return QueryOperand.Column(alias, ColumnOf(alias, member));
    }

    /// <summary>
    /// The column a member of a row stands for: the column the mapping behind the row states
    /// for the property, or the member itself where no mapping stands behind the row or the
    /// mapping names no other column. LINQ names properties and the representation carries
    /// columns - the T-SQL reader reads them, the JPQL reader resolves an attribute to its
    /// column the same way, and every visitor over entities writes a column back as its
    /// property (<see cref="ColumnMember"/>). Carried as the member, a property over a
    /// renamed column (<c>[Column("ShipToCity")] City</c>) became a column no table has in the
    /// SQL targets, and a parameter compared with it found no scalar to take (decision 083).
    /// </summary>
    private string ColumnOf(string alias, string member)
        => ColumnIn(MapOfAlias(alias), member);

    /// <summary>The column of a member under a mapping, or the member where the mapping names no other column or there is none - for a row an implicit join brought in, which no alias of the scope names (decision 148).</summary>
    private static string ColumnIn(EntityMap? map, string member)
        => map?.PropertyMaps
               .FirstOrDefault(p => string.Equals(p.Property.Name, member, StringComparison.Ordinal))
               ?.ColumnName
           ?? member;

    /// <summary>
    /// The mapping of the row the alias names, in the scope being read or one around it - or
    /// the row a join is bringing in, while its key selectors and the filters of its joined
    /// sequence are read, before the result selector makes it part of the scope's row; null
    /// where no mapping stands behind it.
    /// </summary>
    private EntityMap? MapOfAlias(string alias)
    {
        EntityMap? Find(RowShape shape) => shape switch
        {
            EntityRow entity when string.Equals(entity.Alias, alias, StringComparison.OrdinalIgnoreCase) => entity.Map,
            JoinedRow joined => joined.Members.Values.Select(Find).FirstOrDefault(map => map is not null),
            _ => null,
        };

        return Find(row)
               ?? (joiningRow is { } joining ? Find(joining) : null)
               ?? enclosingRows.Select(Find).LastOrDefault(map => map is not null);
    }

    /// <summary>The row a join brings in, while its condition is read; null otherwise.</summary>
    private EntityRow? joiningRow;

    /// <summary>An operand that may be a leaf of an expression: the lists and collections the factory refuses are refused here first, by name.</summary>
    private QueryOperand? ReadLeaf(ExpressionSyntax expression)
    {
        var operand = ReadOperand(expression);
        if (operand is null)
        {
            return null;
        }

        if (operand.IsValueList || operand.Parameter?.IsCollection == true)
        {
            unread ??= ($"the collection '{expression}' inside an expression, which no target computes with", QueryFeature.Expression);
            return null;
        }

        return operand;
    }

    /// <summary>
    /// The arithmetic operators and <c>??</c> as COALESCE; <c>+</c> is a concatenation where
    /// a side is a string literal or an expression that yields a string, and an addition
    /// otherwise, which the builder's gate resolves where the mapping says a side is a
    /// string, or a column the mapping types as text. C# takes a null operand of a string
    /// concatenation as the empty string, where SQL, HQL and JPQL yield NULL, so the
    /// concatenation is read with that written out (<see cref="Concatenation"/>).
    /// </summary>
    private QueryOperand? ReadBinary(BinaryExpressionSyntax binary)
    {
        ExpressionOperator? op = binary.Kind() switch
        {
            SyntaxKind.AddExpression => ExpressionOperator.Add,
            SyntaxKind.SubtractExpression => ExpressionOperator.Subtract,
            SyntaxKind.MultiplyExpression => ExpressionOperator.Multiply,
            SyntaxKind.DivideExpression => ExpressionOperator.Divide,
            SyntaxKind.ModuloExpression => ExpressionOperator.Modulo,
            _ => null,
        };

        if (binary.IsKind(SyntaxKind.CoalesceExpression))
        {
            var first = ReadLeaf(binary.Left);
            var rest = ReadLeaf(binary.Right);
            if (first is null || rest is null)
            {
                return null;
            }

            // a ?? b ?? c parses right-nested; the model carries one COALESCE of three.
            var arguments = new List<QueryOperand> { first };
            if (rest is { IsExpression: true, IsAggregate: false } && rest.Expression!.Function == QueryFunction.Coalesce)
            {
                arguments.AddRange(rest.Expression.Arguments!);
            }
            else
            {
                arguments.Add(rest);
            }

            return QueryOperand.Computed(QueryExpression.Call(QueryFunction.Coalesce, arguments));
        }

        if (op is null)
        {
            return null;
        }

        var left = ReadLeaf(binary.Left);
        var right = ReadLeaf(binary.Right);
        if (left is null || right is null)
        {
            return null;
        }

        if (op == ExpressionOperator.Add && (ReadsAsString(left) || ReadsAsString(right) || IsTextColumn(left) || IsTextColumn(right)))
        {
            return Concatenation(left, right);
        }

        return QueryOperand.Computed(QueryExpression.Binary(op.Value, left, right));
    }

    /// <summary>
    /// A concatenation as C# computes it (decision 228): a NULL in a side is the empty string,
    /// where the concatenation of SQL, HQL and JPQL is NULL, so a side that may be NULL is
    /// read as <c>COALESCE(side, '')</c> - the very thing EF Core 10 writes for it
    /// (<c>EFCoreNullConcatenationProviderTest</c>) - and the representation carries the
    /// value of the source. A column that is not text and may be NULL has no such reading -
    /// the empty string is no value of its type - and the concatenation is not read.
    /// </summary>
    private QueryOperand? Concatenation(QueryOperand left, QueryOperand right)
    {
        foreach (var side in (QueryOperand[])[left, right])
        {
            if (MappedColumn(side) is { Property.Type.ScalarType: not null and not (ScalarType.String or ScalarType.Char) }
                && !ReferenceEquals(AsConcatenated(side), side))
            {
                unread ??= ($"a concatenation of '{side}', which is not text and may be NULL: C# takes its NULL as the empty string, SQL makes the whole text NULL, and the empty string has no form in a value that is not text", QueryFeature.Expression);
                return null;
            }
        }

        return QueryOperand.Computed(QueryExpression.Binary(ExpressionOperator.Concat, AsConcatenated(left), AsConcatenated(right)));
    }

    /// <summary>
    /// A side of a concatenation with its NULL taken as the empty string
    /// (<see cref="Concatenation"/>). Left as it stands is what holds no NULL - a literal, a
    /// column the mapping declares not nullable in a row that cannot be absent, a COALESCE
    /// ending in such a value, a value an enclosing null guard tests, a concatenation, whose
    /// own sides are already read so - and a parameter, whose value is the caller's to bind
    /// (decision 107).
    /// </summary>
    private QueryOperand AsConcatenated(QueryOperand side)
    {
        if (!ConcatenatesNullAsEmpty(readingFinalProjection && nestedScopes == 0)
            || side.IsConstant
            || side.IsParameter
            || side is { IsExpression: true, IsAggregate: false, Expression.Operator: ExpressionOperator.Concat }
            || IsNeverNull(side)
            || guardedValues.Any(tested => tested.Any(value => OperandStructure.Same(value, side))))
        {
            return side;
        }

        return OrEmpty(side);
    }

    /// <summary>COALESCE(value, ''), which is how C# reads a null text.</summary>
    private static QueryOperand OrEmpty(QueryOperand value)
        => QueryOperand.Computed(QueryExpression.Call(QueryFunction.Coalesce, [value, QueryOperand.Value(QueryConstant.Of(string.Empty, ScalarType.String))]));

    /// <summary>The map of the property a column operand names, in the row its alias stands for; null for anything else.</summary>
    private PropertyMap? MappedColumn(QueryOperand column)
    {
        if (!column.IsColumn || column.IsAggregate || column.Property is null or "*")
        {
            return null;
        }

        var map = column.Table is { } alias ? EntityRowOf(alias)?.Map : (row as EntityRow)?.Map;
        return map?.PropertyMaps.FirstOrDefault(p =>
            string.Equals(p.ColumnName ?? p.Property.Name, column.Property, StringComparison.OrdinalIgnoreCase)
            || string.Equals(p.Property.Name, column.Property, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Whether the operand is a column the mapping types as text.</summary>
    private bool IsTextColumn(QueryOperand operand)
        => MappedColumn(operand)?.Property.Type?.ScalarType is ScalarType.String or ScalarType.Char;

    private static bool ReadsAsString(QueryOperand operand)
    {
        if (operand.IsAggregate)
        {
            return false;
        }

        if (operand.IsConstant)
        {
            return operand.Constant!.Type is ScalarType.String or ScalarType.Char;
        }

        return operand.IsExpression
               && (operand.Expression!.Operator == ExpressionOperator.Concat
                   || operand.Expression.Function is QueryFunction.Upper or QueryFunction.Lower or QueryFunction.Trim or QueryFunction.TrimEnd
                       or QueryFunction.Substring or QueryFunction.EscapePattern
                   || operand.Expression.CastTo == ScalarType.String
                   || operand.Expression.IsListAggregate);
    }

    /// <summary>
    /// The conditional operator as a searched CASE (decision 107): the condition is a
    /// condition tree, a nested conditional in the else position is a further branch, and a
    /// null literal there is a CASE without an ELSE.
    /// </summary>
    private QueryOperand? ReadConditional(ConditionalExpressionSyntax conditional)
    {
        if (ReadSumOverValues(conditional) is { } sum)
        {
            return sum;
        }

        if (NullGuard(conditional) is { } guard)
        {
            return ReadNullGuarded(conditional, guard);
        }

        var branches = new List<CaseBranch>();
        ExpressionSyntax current = conditional;

        while (current is ConditionalExpressionSyntax ternary)
        {
            var when = ReadCondition(ternary.Condition);
            var then = ReadLeaf(ternary.WhenTrue);
            if (when is null || then is null)
            {
                unread ??= ($"the conditional '{conditional}', a branch of which the query representation does not carry", QueryFeature.Expression);
                return null;
            }

            branches.Add(new CaseBranch(when, then));
            current = ternary.WhenFalse;
        }

        QueryOperand? otherwise = null;
        if (!IsNullLiteral(current))
        {
            otherwise = ReadLeaf(current);
            if (otherwise is null)
            {
                unread ??= ($"the conditional '{conditional}', whose else the query representation does not carry", QueryFeature.Expression);
                return null;
            }
        }

        return QueryOperand.Computed(QueryExpression.Case(branches, otherwise));
    }

    /// <summary>
    /// The shape of a null guard - <c>x == null || y == null ? null : …</c>, one conditional,
    /// null when any of the tested values is -, as the tested values; null for any other
    /// conditional.
    /// </summary>
    private static List<ExpressionSyntax>? NullGuard(ConditionalExpressionSyntax conditional)
    {
        if (!IsNullLiteral(conditional.WhenTrue) || Unparenthesized(conditional.WhenFalse) is ConditionalExpressionSyntax)
        {
            return null;
        }

        var tested = new List<ExpressionSyntax>();
        var pending = new Stack<ExpressionSyntax>();
        pending.Push(conditional.Condition);
        while (pending.Count > 0)
        {
            var test = Unparenthesized(pending.Pop());
            if (test is BinaryExpressionSyntax disjunction && disjunction.IsKind(SyntaxKind.LogicalOrExpression))
            {
                pending.Push(disjunction.Right);
                pending.Push(disjunction.Left);
            }
            else if (test is BinaryExpressionSyntax equality && equality.IsKind(SyntaxKind.EqualsExpression) && IsNullLiteral(equality.Right))
            {
                tested.Add(equality.Left);
            }
            else if (test is BinaryExpressionSyntax reversed && reversed.IsKind(SyntaxKind.EqualsExpression) && IsNullLiteral(reversed.Left))
            {
                tested.Add(reversed.Right);
            }
            else
            {
                return null;
            }
        }

        return tested;
    }

    private static ExpressionSyntax Unparenthesized(ExpressionSyntax expression)
    {
        while (expression is ParenthesizedExpressionSyntax parenthesized)
        {
            expression = parenthesized.Expression;
        }

        return expression;
    }

    /// <summary>
    /// SQL's SUM in the spelling the LINQ writer gives it over a group where the value may be
    /// NULL, for a provider whose Sum is 0 over no values (decision 155):
    /// <c>count &gt; 0 ? (T?)g.Sum(…) : null</c>, whose count is of the values the sum ranges
    /// over, or of the row they are members of (<see cref="CountsTheValuesOf"/>). It is NULL
    /// where the group has no value, as SQL's SUM is, and is read back as that SUM. Null for
    /// any other conditional, which is the CASE it is.
    /// </summary>
    private QueryOperand? ReadSumOverValues(ConditionalExpressionSyntax conditional)
    {
        if (!IsNullLiteral(Unparenthesized(conditional.WhenFalse))
            || Unparenthesized(conditional.Condition) is not BinaryExpressionSyntax test
            || !test.IsKind(SyntaxKind.GreaterThanExpression)
            || Unparenthesized(test.Right) is not LiteralExpressionSyntax { Token.Value: 0 }
            || LiftedSum(conditional.WhenTrue) is not { } sum
            || !CountsTheValuesOf(Unparenthesized(test.Left), sum))
        {
            return null;
        }

        return TryReadGroupAggregate(sum, out var read) && read is { Function: "SUM" } ? read : null;
    }

    /// <summary>A Sum call under a cast into a nullable type, <c>(T?)g.Sum(…)</c>, as the call; null for anything else.</summary>
    private static InvocationExpressionSyntax? LiftedSum(ExpressionSyntax expression)
        => Unparenthesized(expression) is CastExpressionSyntax { Type: NullableTypeSyntax } cast
           && Unparenthesized(cast.Expression) is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Name.Identifier.Text: "Sum" } } sum
            ? sum
            : null;

    /// <summary>
    /// Whether <paramref name="count"/> is <c>g.Count(e =&gt; tested != null)</c> over the receiver
    /// of <paramref name="sum"/> and with the parameter of its lambda, where the tested value is
    /// the value summed - <c>g.Sum(e =&gt; v)</c>, or <c>g.Select(e =&gt; v).Distinct().Sum()</c> -
    /// or the row it is a member of, which the writer tests on the side of an outer join.
    /// </summary>
    private static bool CountsTheValuesOf(ExpressionSyntax count, InvocationExpressionSyntax sum)
    {
        if (count is not InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Name.Identifier.Text: "Count", Expression: IdentifierNameSyntax counted } } countCall
            || countCall.ArgumentList.Arguments is not [{ Expression: SimpleLambdaExpressionSyntax { Body: BinaryExpressionSyntax notNull } countLambda }]
            || !notNull.IsKind(SyntaxKind.NotEqualsExpression)
            || !IsNullLiteral(notNull.Right))
        {
            return false;
        }

        var member = (MemberAccessExpressionSyntax)sum.Expression;
        SimpleLambdaExpressionSyntax? summed = sum.ArgumentList.Arguments is [{ Expression: SimpleLambdaExpressionSyntax lambda }] ? lambda : null;
        var receiver = member.Expression;
        if (summed is null
            && receiver is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Name.Identifier.Text: "Distinct" } collapse }
            && collapse.Expression is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Name.Identifier.Text: "Select" } select } selection
            && selection.ArgumentList.Arguments is [{ Expression: SimpleLambdaExpressionSyntax selected }])
        {
            summed = selected;
            receiver = select.Expression;
        }

        return summed is { Body: ExpressionSyntax value }
            && receiver is IdentifierNameSyntax group
            && group.Identifier.Text == counted.Identifier.Text
            && summed.Parameter.Identifier.Text == countLambda.Parameter.Identifier.Text
            && (SyntaxFactory.AreEquivalent(notNull.Left, value, topLevel: false)
                || (Unparenthesized(value) is MemberAccessExpressionSyntax ofRow && SyntaxFactory.AreEquivalent(ofRow.Expression, notNull.Left, topLevel: false)));
    }

    /// <summary>
    /// A conditional in the shape of a null guard. When its else is a concatenation, every
    /// tested value is one a NULL in which makes that concatenation NULL, and every such value
    /// it does not test holds no NULL - a literal, a parameter, a column the mapping declares
    /// not nullable in a row that cannot be absent, a value read with its NULL as the empty
    /// string -, the guard says in C# what SQL's concatenation says by itself - it is the
    /// spelling the LINQ writer gives a concatenation that may be NULL -, so it is read as the
    /// bare concatenation. Any other guard is the CASE it is. Either way the values the guard
    /// tests stand in the else as they are, since they hold no NULL there, and the others are
    /// read as any concatenated value is (<see cref="AsConcatenated"/>).
    /// </summary>
    private QueryOperand? ReadNullGuarded(ConditionalExpressionSyntax conditional, List<ExpressionSyntax> guard)
    {
        var when = ReadCondition(conditional.Condition);
        var tested = guard.Select(ReadLeaf).ToList();
        guardedValues.Add([.. tested.OfType<QueryOperand>()]);
        var otherwise = ReadLeaf(conditional.WhenFalse);
        guardedValues.RemoveAt(guardedValues.Count - 1);

        if (when is null || otherwise is null)
        {
            unread ??= ($"the conditional '{conditional}', a branch of which the query representation does not carry", QueryFeature.Expression);
            return null;
        }

        if (otherwise is { IsExpression: true, IsAggregate: false }
            && otherwise.Expression!.Operator is ExpressionOperator.Concat or ExpressionOperator.Add
            && OperandStructure.NullSources(otherwise.Expression).ToList() is var sources
            && tested.All(value => value is not null && sources.Any(source => OperandStructure.Same(value, source)))
            && sources.All(source => source.IsParameter || IsNeverNull(source) || tested.Any(value => OperandStructure.Same(value!, source))))
        {
            return otherwise;
        }

        return QueryOperand.Computed(QueryExpression.Case([new CaseBranch(when, ReadLeaf(conditional.WhenTrue)!)], otherwise));
    }

    /// <summary>
    /// Whether a value holds no NULL, by the facts the LINQ writer reads when it decides what
    /// its guard tests: a literal other than NULL, a COUNT, a column the mapping declares not
    /// nullable in a row that cannot be absent, a COALESCE whose last value is such, or an
    /// expression - no list, no window, no CASE without an ELSE - over such values alone.
    /// </summary>
    private bool IsNeverNull(QueryOperand value)
    {
        if (value.IsConstant)
        {
            return !(value.Constant!.Type is null && value.Constant.Text.Equals("NULL", StringComparison.OrdinalIgnoreCase));
        }

        if (string.Equals(value.Function, "COUNT", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (value.IsColumn)
        {
            return !value.IsAggregate
                && value is { Table: { } alias, Property: { } column and not "*" }
                && EntityRowOf(alias) is { Optional: false, Map: { } map }
                && map.PropertyMaps.FirstOrDefault(p => string.Equals(p.ColumnName ?? p.Property.Name, column, StringComparison.OrdinalIgnoreCase)) is { } mapped
                && DeclaredNullable(mapped) == false;
        }

        if (!value.IsExpression || value.IsAggregate)
        {
            return false;
        }

        if (value.Expression!.Function == QueryFunction.Coalesce)
        {
            return IsNeverNull(value.Expression.Arguments![^1]);
        }

        return !value.Expression.IsListAggregate
            && !value.Expression.IsWindow
            && (!value.Expression.IsCase || value.Expression.Else is not null)
            && OperandStructure.Inside(value.Expression).All(IsNeverNull);
    }

    /// <summary>
    /// The row of an entity an alias names: in the scope being read or one around it, the row a
    /// join is bringing in, or the row of an implicit join a path made; null where none does.
    /// </summary>
    private EntityRow? EntityRowOf(string alias)
    {
        EntityRow? Find(RowShape shape) => shape switch
        {
            EntityRow entity when string.Equals(entity.Alias, alias, StringComparison.OrdinalIgnoreCase) => entity,
            JoinedRow joined => joined.Members.Values.Select(Find).FirstOrDefault(found => found is not null),
            _ => null,
        };

        return Find(row)
               ?? (joiningRow is { } joining ? Find(joining) : null)
               ?? implicitJoins.Values.FirstOrDefault(joined => string.Equals(joined.Alias, alias, StringComparison.OrdinalIgnoreCase))
               ?? enclosingRows.Select(Find).LastOrDefault(found => found is not null);
    }

    /// <summary>
    /// The methods of the vocabulary: <c>ToUpper()</c>, <c>ToLower()</c>, <c>Trim()</c>
    /// and <c>Substring(start[, length])</c> over an operand, <c>string.Concat(…)</c> and
    /// <c>Math.Abs(…)</c>. The start of a Substring is carried counted from one, as three of
    /// the four languages count it (decision 107): a literal has one added, anything else
    /// goes as <c>x + 1</c>, which the LINQ visitor takes off again. A Substring without a
    /// length takes the length of the text as its third argument, which selects the same
    /// characters. A method the vocabulary does not name is refused by name.
    /// </summary>
    private QueryOperand? ReadFunctionInvocation(InvocationExpressionSyntax invocation)
    {
        if (invocation.Expression is not MemberAccessExpressionSyntax member)
        {
            return null;
        }

        var arguments = invocation.ArgumentList.Arguments;
        var name = member.Name.Identifier.Text;

        if (WrittenName(member.Expression) is "string" or "String" or "System.String" && name == "Concat")
        {
            if (arguments.Count < 2)
            {
                unread ??= ($"'{invocation}', a Concat of fewer than two arguments", QueryFeature.Expression);
                return null;
            }

            QueryOperand? result = null;
            foreach (var argument in arguments)
            {
                var value = ReadLeaf(argument.Expression);
                if (value is null)
                {
                    return null;
                }

                result = result is null ? value : Concatenation(result, value);
                if (result is null)
                {
                    return null;
                }
            }

            return result;
        }

        if (WrittenName(member.Expression) is "Math" or "System.Math" && name == "Abs")
        {
            var value = arguments.Count == 1 ? ReadLeaf(arguments[0].Expression) : null;
            return value is null ? null : QueryOperand.Computed(QueryExpression.Call(QueryFunction.Abs, [value]));
        }

        // Math.Round(x[, places]) and Math.Sqrt(x) (decision 113). EF Core translates both
        // for the database to compute, so ROUND rounds by SQL Server's rule, not by .NET's
        // banker's rounding; Round without places is Round(x, 0), the one form T-SQL has.
        if (WrittenName(member.Expression) is "Math" or "System.Math" && name is "Round" or "Sqrt")
        {
            return ReadMathFunction(invocation, name);
        }

        // string.Join(separator, g.OrderBy(…).Select(…)) over the elements of a group: the
        // aggregate into a list of decision 113, which EF Core translates to STRING_AGG.
        if (WrittenName(member.Expression) is "string" or "String" or "System.String" && name == "Join")
        {
            return ReadListAggregate(invocation);
        }

        // DateTime.Parse("…") and its kin: a constant of a type C# has no literal for, in the
        // form the LINQ writer gives it.
        if (LiteralLessScalar(WrittenName(member.Expression)) is { } parsed)
        {
            return ReadParsedConstant(invocation, name, parsed);
        }

        // The provider's own functions of the vocabulary - EF Core's DateDiff of decision 113.
        if (TryReadProviderFunction(invocation, ReadLeaf) is { } provided)
        {
            return provided;
        }

        switch (name)
        {
            // x.AddDays(n) and its kin (decision 113): DATEADD with the unit the method names.
            case "AddYears" or "AddMonths" or "AddDays" or "AddHours" or "AddMinutes" or "AddSeconds" or "AddMilliseconds" when arguments.Count == 1:
                {
                    var receiver = ReadLeaf(member.Expression);
                    var count = receiver is null ? null : ReadLeaf(arguments[0].Expression);
                    if (receiver is null || count is null)
                    {
                        return null;
                    }

                    var unit = name switch
                    {
                        "AddYears" => DateUnit.Year,
                        "AddMonths" => DateUnit.Month,
                        "AddDays" => DateUnit.Day,
                        "AddHours" => DateUnit.Hour,
                        "AddMinutes" => DateUnit.Minute,
                        "AddMilliseconds" => DateUnit.Millisecond,
                        _ => DateUnit.Second,
                    };

                    return QueryOperand.Computed(QueryExpression.Call(QueryFunction.DateAdd, [count, receiver], unit));
                }

            // x.ToString() is the conversion into text (decision 113), which EF Core
            // translates to CONVERT; with a format it is .NET's formatting, which is not.
            case "ToString" when arguments.Count == 0:
                {
                    var receiver = ReadLeaf(member.Expression);
                    return receiver is null ? null : QueryOperand.Computed(QueryExpression.Call(QueryFunction.Cast, [receiver], castTo: ScalarType.String));
                }

            case "ToUpper" or "ToLower" or "Trim" or "TrimEnd" when arguments.Count == 0:
                {
                    var receiver = ReadLeaf(member.Expression);
                    if (receiver is null)
                    {
                        return null;
                    }

                    var function = name switch
                    {
                        "ToUpper" => QueryFunction.Upper,
                        "ToLower" => QueryFunction.Lower,
                        "TrimEnd" => QueryFunction.TrimEnd,
                        _ => QueryFunction.Trim,
                    };

                    return QueryOperand.Computed(QueryExpression.Call(function, [receiver]));
                }

            case "Substring" when arguments.Count is 1 or 2:
                {
                    var receiver = ReadLeaf(member.Expression);
                    var start = receiver is null ? null : ReadLeaf(arguments[0].Expression);
                    if (receiver is null || start is null)
                    {
                        return null;
                    }

                    var position = start is { IsConstant: true, Function: null }
                                   && int.TryParse(start.Constant!.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var zeroBased)
                        ? QueryOperand.Value(QueryConstant.Of((zeroBased + 1).ToString(CultureInfo.InvariantCulture), ScalarType.Int))
                        : QueryOperand.Computed(QueryExpression.Binary(ExpressionOperator.Add, start, QueryOperand.Value(QueryConstant.Of("1", ScalarType.Int))));

                    var length = arguments.Count == 2
                        ? ReadLeaf(arguments[1].Expression)
                        : QueryOperand.Computed(QueryExpression.Call(QueryFunction.Length, [receiver]));
                    if (length is null)
                    {
                        return null;
                    }

                    return QueryOperand.Computed(QueryExpression.Call(QueryFunction.Substring, [receiver, position, length]));
                }

            case "ToUpper" or "ToLower" or "Trim" or "Substring":
                unread ??= ($"{name}() with {arguments.Count} argument(s), an overload outside the vocabulary of expressions", QueryFeature.Expression);
                return null;

            default:
                // Replace, PadLeft, ToString, Round, AddDays and the rest: outside the
                // vocabulary, and named where the receiver is a column of a row in scope - a
                // chain over a query root is no expression and keeps the reading it had.
                if (IsColumnOfScope(member.Expression))
                {
                    unread ??= ($"the method {name}() in '{invocation}', which is outside the vocabulary of expressions the query representation carries", QueryFeature.Expression);
                }

                return null;
        }
    }

    /// <summary>
    /// The provider's own function of the vocabulary, when the invocation is one (decision
    /// 113): EF Core's <c>EF.Functions.DateDiffMinute(start, end)</c> and its kin. The reader
    /// of a leaf comes from the shared parser, so that the arguments are read the way every
    /// other argument is. Null where the invocation is no such function; the default knows
    /// none - NHibernate's LINQ provider has no date difference to read.
    /// </summary>
    protected virtual QueryOperand? TryReadProviderFunction(InvocationExpressionSyntax invocation, Func<ExpressionSyntax, QueryOperand?> readLeaf) => null;

    /// <summary>
    /// <c>Math.Round(x)</c>, <c>Math.Round(x, places)</c> and <c>Math.Sqrt(x)</c> (decision
    /// 113). A Round with a MidpointRounding chooses a rule the database does not have, and is
    /// refused by name.
    /// </summary>
    private QueryOperand? ReadMathFunction(InvocationExpressionSyntax invocation, string name)
    {
        var arguments = invocation.ArgumentList.Arguments;

        if (name == "Sqrt")
        {
            // Math.Sqrt takes a double, so C# casts a decimal into one; SQL Server's SQRT makes
            // the same conversion of its argument itself, so the cast is the overload's and not
            // the query's, and is read as the argument it converts - which is what the EF Core
            // target writes it for.
            var argument = arguments.Count == 1 ? arguments[0].Expression : null;
            while (argument is ParenthesizedExpressionSyntax parenthesized)
            {
                argument = parenthesized.Expression;
            }

            if (argument is CastExpressionSyntax { Type: PredefinedTypeSyntax { Keyword.Text: "double" } } toDouble)
            {
                argument = toDouble.Expression;
            }

            var value = argument is null ? null : ReadLeaf(argument);
            return value is null ? null : QueryOperand.Computed(QueryExpression.Call(QueryFunction.Sqrt, [value]));
        }

        if (arguments.Count is not (1 or 2))
        {
            unread ??= ($"'{invocation}', a Math.Round with a rule of its own for the midpoint, which the database does not have", QueryFeature.Expression);
            return null;
        }

        // A value that may be null reaches Math.Round through its Value (ReadNumericCast); the
        // Value of a member of the row - p.UnitPrice.Value - or of an expression is the value
        // itself to SQL. A member named Value directly on a range variable is a column.
        var first = arguments[0].Expression;
        if (Unparenthesized(first) is MemberAccessExpressionSyntax { Name.Identifier.Text: "Value", Expression: not IdentifierNameSyntax } unwrapped)
        {
            first = unwrapped.Expression;
        }

        var rounded = ReadLeaf(first);
        var places = arguments.Count == 2
            ? ReadLeaf(arguments[1].Expression)
            : QueryOperand.Value(QueryConstant.Of("0", ScalarType.Int));

        return rounded is null || places is null ? null : QueryOperand.Computed(QueryExpression.Call(QueryFunction.Round, [rounded, places]));
    }

    /// <summary>
    /// A cast into one of the numbers the vocabulary converts into (decision 113): <c>(int)</c>,
    /// <c>(long)</c>, <c>(float)</c> and <c>(double)</c>, or their nullable forms, which the
    /// EF Core target writes over a column that may hold NULL - SQL converts a NULL into NULL
    /// either way. A cast into anything else - a decimal, an object - is not a conversion the
    /// vocabulary carries.
    /// </summary>
    private QueryOperand? ReadNumericCast(CastExpressionSyntax cast)
    {
        // The lift the LINQ writer puts around a ROUND of a value that may be null,
        // (decimal?)Math.Round((x).Value, n): Math.Round takes no nullable, and SQL's ROUND
        // yields NULL from a NULL, so the cast and the Value are the overload's, not the
        // query's, and the call reads as the ROUND of x.
        if (cast.Type is NullableTypeSyntax
            && Unparenthesized(cast.Expression) is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Name.Identifier.Text: "Round" } round } rounding
            && WrittenName(round.Expression) is "Math" or "System.Math")
        {
            return ReadMathFunction(rounding, "Round");
        }

        // The lift the LINQ writer puts on a moment C# types as holding a value where the row
        // may be absent - the left side of ?? over the outer side of a join (decision 232):
        // (DateTime?)x converts nothing, C# casts into it from a DateTime alone, and SQL has
        // one type for both, so the cast reads as the value it stands over. The same holds
        // for every value type of the vocabulary C# has no literal for, the writer lifting
        // each of them alike.
        if (cast.Type is NullableTypeSyntax { ElementType: var lifted }
            && LiteralLessScalar(TypeName(lifted)) is not null)
        {
            return ReadLeaf(cast.Expression);
        }

        var target = cast.Type is NullableTypeSyntax nullable ? nullable.ElementType : cast.Type;
        ScalarType? scalar = target is PredefinedTypeSyntax predefined
            ? predefined.Keyword.Text switch
            {
                "int" => ScalarType.Int,
                "long" => ScalarType.Long,
                "float" => ScalarType.Float,
                "double" => ScalarType.Double,
                _ => null,
            }
            : null;

        if (scalar is null)
        {
            unread ??= ($"the cast '{cast}', which is not one of the conversions the vocabulary of expressions carries", QueryFeature.Expression);
            return null;
        }

        // A cast into an integer over an Average may be the one the LINQ writer writes to
        // restore SQL's average (decision 161): the Average it stands over decides, knowing what
        // it averages, and where it is, the cast is spent.
        var (savedInto, savedRestores) = (averageCastInto, averageCastRestores);
        averageCastInto = scalar is ScalarType.Int or ScalarType.Long && IsAverageCall(cast.Expression) ? scalar : null;
        averageCastRestores = false;
        QueryOperand? value;
        bool restores;
        try
        {
            value = ReadLeaf(cast.Expression);
            restores = averageCastRestores;
        }
        finally
        {
            (averageCastInto, averageCastRestores) = (savedInto, savedRestores);
        }

        if (value is null || restores)
        {
            return value;
        }

        return QueryOperand.Computed(QueryExpression.Call(QueryFunction.Cast, [value], castTo: scalar));
    }

    /// <summary>
    /// <c>string.Join(separator, g.OrderBy(…).ThenBy(…).Select(e =&gt; value))</c> over the
    /// elements of a group (decision 113): the aggregate into a list, its separator a string
    /// the query states, its ordering the OrderBy and ThenBy steps before the Select, whose
    /// lambdas range over the elements - a row of the source, as in a group aggregate.
    /// EF Core translates it to STRING_AGG over values it first turns from NULL into the empty
    /// string (<c>EFCoreNullConcatenationProviderTest</c>), where STRING_AGG leaves a NULL
    /// out; a text value that may be NULL is therefore read as <c>COALESCE(value, '')</c>
    /// (decision 228), and one that is not text and may be NULL is not read. The whole is
    /// never the list of none: a group is never empty, and the one group of a correlated
    /// subquery is no group where the chain selects nothing, in C# as in SQL. Over anything
    /// but the elements of a group - a chain over a query
    /// root, which EF Core 10 does not translate at all - it is not read; the one group of a
    /// correlated subquery grouped by a constant is a group (<see cref="ReadOneGroupSubQuery"/>).
    /// </summary>
    private QueryOperand? ReadListAggregate(InvocationExpressionSyntax invocation)
    {
        var arguments = invocation.ArgumentList.Arguments;
        if (arguments.Count != 2
            || arguments[0].Expression is not LiteralExpressionSyntax { Token.Value: string separator }
            || arguments[1].Expression is not InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Name.Identifier.Text: "Select" } select } projection
            || projection.ArgumentList.Arguments is not [{ Expression: SimpleLambdaExpressionSyntax selected }]
            || selected.Body is not ExpressionSyntax selectedBody)
        {
            unread ??= ($"'{invocation}', a string.Join that is not a separator and a Select over the elements of a group", QueryFeature.ListAggregation);
            return null;
        }

        // The steps between the group and the Select, innermost first: only orderings.
        var steps = new List<(string Method, SimpleLambdaExpressionSyntax Lambda)>();
        var receiver = select.Expression;
        while (receiver is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax step } call
               && step.Name.Identifier.Text is "OrderBy" or "OrderByDescending" or "ThenBy" or "ThenByDescending"
               && call.ArgumentList.Arguments is [{ Expression: SimpleLambdaExpressionSyntax lambda }])
        {
            steps.Insert(0, (step.Name.Identifier.Text, lambda));
            receiver = step.Expression;
        }

        // The group is the scope's own, or the one group of a list over a correlated subquery
        // (ReadOneGroupSubQuery), whose grouping by a constant records no key.
        if (receiver is not IdentifierNameSyntax group
            || (groupingKeys.Count == 0 && !string.Equals(group.Identifier.Text, oneGroup, StringComparison.Ordinal))
            || aliasSubstitutions.ContainsKey(group.Identifier.Text))
        {
            unread ??= ($"'{invocation}', a string.Join over something other than the elements of a group", QueryFeature.ListAggregation);
            return null;
        }

        var value = ReadElement(selected, selectedBody);
        var ordering = new List<OrderingKey>(steps.Count);
        foreach (var (method, lambda) in steps)
        {
            if (lambda.Body is not ExpressionSyntax body || ReadElement(lambda, body) is not { } key)
            {
                return null;
            }

            ordering.Add(new OrderingKey(key, !method.EndsWith("Descending", StringComparison.Ordinal)));
        }

        if (value is null)
        {
            return null;
        }

        if (ConcatenatesNullAsEmpty(readingFinalProjection && nestedScopes == 0)
            && !value.IsConstant && !IsNeverNull(value) && !(value.IsColumn && IsNonNullableColumn(value)))
        {
            if (!IsTextColumn(value) && !ReadsAsString(value))
            {
                unread ??= ($"'{invocation}', a string.Join over the value '{value}', which may be NULL and is not text: C# joins its NULL as the empty string, STRING_AGG leaves it out, and the empty string has no form in a value that is not text", QueryFeature.ListAggregation);
                return null;
            }

            value = OrEmpty(value);
        }

        return QueryOperand.Computed(QueryExpression.ListAggregate(value, separator, ordering));
    }

    /// <summary>A body of a lambda over the elements of a group, read with its parameter standing for the alias the elements are rows of, as an aggregate's lambda is.</summary>
    private QueryOperand? ReadElement(SimpleLambdaExpressionSyntax lambda, ExpressionSyntax body)
    {
        if (ElementAlias($"'{lambda}'") is not { } alias)
        {
            return null;
        }

        var element = lambda.Parameter.Identifier.Text;
        var shadowed = aliasSubstitutions.TryGetValue(element, out var previous);
        aliasSubstitutions[element] = alias;
        try
        {
            return ReadLeaf(body);
        }
        finally
        {
            if (shadowed)
            {
                aliasSubstitutions[element] = previous!;
            }
            else
            {
                aliasSubstitutions.Remove(element);
            }
        }
    }

    /// <summary>Whether the mapping of the scope's own row declares the column as one that holds no NULL.</summary>
    private bool IsNonNullableColumn(QueryOperand column)
        => row is EntityRow { Map: { } map } entity
           && (column.Table is null || string.Equals(column.Table, entity.Alias, StringComparison.OrdinalIgnoreCase))
           && map.PropertyMaps.FirstOrDefault(p => string.Equals(p.Property.Name, column.Property, StringComparison.OrdinalIgnoreCase)
                                                    || string.Equals(p.ColumnName, column.Property, StringComparison.OrdinalIgnoreCase)) is { } mapped
           && DeclaredNullable(mapped) == false;

    /// <summary>
    /// Whether the source's framework takes a reference type written without a question mark
    /// as a column that holds no NULL. EF Core does, by its convention over nullable reference
    /// types, which is the base; a framework whose mapping alone says what a column holds says
    /// no, and a text column its mapping is silent about may then hold NULL.
    /// </summary>
    protected virtual bool ReferenceTypeWithoutAnnotationHoldsNoNull => true;

    /// <summary>
    /// Whether the column of a property may hold NULL, as far as the source says: what the
    /// mapping states, else what the language type states - a value type always, a reference
    /// type only for a framework that reads it so
    /// (<see cref="ReferenceTypeWithoutAnnotationHoldsNoNull"/>); null where nothing says.
    /// </summary>
    private bool? DeclaredNullable(PropertyMap mapped)
    {
        if (mapped.IsNullable is { } stated)
        {
            return stated;
        }

        if (mapped.Property.Type is not { } type)
        {
            return null;
        }

        var isReference = type.ScalarType is null or ScalarType.String or ScalarType.ByteArray or ScalarType.Object;
        return !type.IsNullable && isReference && !ReferenceTypeWithoutAnnotationHoldsNoNull ? null : type.IsNullable;
    }

    /// <summary>
    /// The value types of the vocabulary C# has no literal for, by the name a source writes
    /// them under - bare, after <c>System.</c> or after <c>global::System.</c> - with the C#
    /// name a record calls them by; null for any other name. A constant of one is written
    /// as a construction or a call, which is where the parser meets it.
    /// </summary>
    private static (ScalarType Scalar, string Name)? LiteralLessScalar(string? written)
    {
        var name = written switch
        {
            null => null,
            _ when written.StartsWith("global::System.", StringComparison.Ordinal) => written["global::System.".Length..],
            _ when written.StartsWith("System.", StringComparison.Ordinal) => written["System.".Length..],
            _ => written,
        };

        ScalarType? scalar = name switch
        {
            "DateTime" => ScalarType.DateTime,
            "DateOnly" => ScalarType.Date,
            "TimeOnly" => ScalarType.TimeOfDay,
            "DateTimeOffset" => ScalarType.DateTimeOffset,
            "TimeSpan" => ScalarType.Duration,
            "Guid" => ScalarType.Guid,
            _ => null,
        };

        return scalar is { } found ? (found, name!) : null;
    }

    /// <summary>
    /// Reads a construction in operand position as a constant (decisions 024, 233): a moment
    /// <c>new DateTime(2025, 1, 1)</c>, a date <c>new DateOnly(2025, 1, 1)</c>, a time of day
    /// <c>new TimeOnly(8, 30)</c>, a duration <c>new TimeSpan(1, 30, 0)</c>, a GUID
    /// <c>new Guid("…")</c>. The constructor is the way C# spells such a value inside a
    /// predicate, and unread, the filter around it would refuse the whole artifact (decision
    /// 070). Three spellings of each type are the same type (<see cref="LiteralLessScalar"/>).
    /// Read are the date, the date with a time of day and the same with milliseconds for a
    /// moment; the date for a date; hours and minutes, with seconds, with milliseconds, for a
    /// time of day; hours, minutes and seconds under a day for a duration; one string literal
    /// for a GUID.
    ///
    /// Every number has to be a non-negative integer literal. Anything computed is a value
    /// this parser cannot evaluate without running the program, and components that do not
    /// make a real value - month 13, a duration of a day - stay unread rather than leaving as
    /// text no target could use; both refuse instead of inventing a value. Other arities stay
    /// unread too: <c>new DateTime(ticks)</c> says the same thing in a unit no target writes,
    /// the overloads taking a DateTimeKind or a Calendar carry a fact the model has no place
    /// for, and a DateTimeOffset is built with an offset that is a TimeSpan, not a literal.
    ///
    /// The value goes into the model undecorated, in the spelling of
    /// <see cref="ConstantSpelling"/>: a moment always with its time of day - a .NET DateTime
    /// has one even when the source left it at midnight -, milliseconds where
    /// the source wrote them. Quoting is each target's own, as decision 024 divided the work.
    /// </summary>
    private static QueryConstant? ReadConstruction(ObjectCreationExpressionSyntax creation)
    {
        if (LiteralLessScalar(TypeName(creation.Type)) is not { } type)
        {
            return null;
        }

        var arguments = creation.ArgumentList?.Arguments ?? default;

        if (type.Scalar == ScalarType.Guid)
        {
            return arguments.Count == 1
                   && arguments[0].Expression is LiteralExpressionSyntax { Token.Value: string written }
                   && ConstantSpelling.Guid(written) is { } guid
                ? QueryConstant.Of(guid, ScalarType.Guid)
                : null;
        }

        int[] arities = type.Scalar switch
        {
            ScalarType.DateTime => [3, 6, 7],
            ScalarType.Date => [3],
            ScalarType.TimeOfDay => [2, 3, 4],
            ScalarType.Duration => [3],
            _ => [],
        };

        if (!arities.Contains(arguments.Count))
        {
            return null;
        }

        var parts = new int[arguments.Count];
        for (var i = 0; i < arguments.Count; i++)
        {
            if (arguments[i].Expression is not LiteralExpressionSyntax literal
                || literal.Token.Value is not int part
                || part < 0)
            {
                return null;
            }

            parts[i] = part;
        }

        int Part(int index) => index < parts.Length ? parts[index] : 0;

        try
        {
            var text = type.Scalar switch
            {
                ScalarType.DateTime => new DateTime(parts[0], parts[1], parts[2], Part(3), Part(4), Part(5), Part(6))
                    .ToString(parts.Length == 7 ? "yyyy-MM-dd HH:mm:ss.fff" : "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                ScalarType.Date => new DateOnly(parts[0], parts[1], parts[2])
                    .ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                ScalarType.Duration => new TimeSpan(parts[0], parts[1], parts[2]) is { Days: 0 } duration
                    ? duration.ToString(@"hh\:mm\:ss", CultureInfo.InvariantCulture)
                    : null,
                _ => new TimeOnly(parts[0], parts[1], Part(2), Part(3))
                    .ToString(parts.Length == 4 ? "HH:mm:ss.fff" : "HH:mm:ss", CultureInfo.InvariantCulture),
            };

            return text is null ? null : QueryConstant.Of(text, type.Scalar);
        }
        catch (ArgumentOutOfRangeException)
        {
            return null;
        }
    }

    /// <summary>
    /// Reads <c>DateTime.Parse("…")</c> and its kin over the six types without a literal -
    /// <c>DateOnly</c>, <c>TimeOnly</c>, <c>DateTimeOffset</c>, <c>TimeSpan</c>, <c>Guid</c> -
    /// as a constant: the form the LINQ writer gives such a constant (decisions 024, 071, 233),
    /// so that what the tool writes it reads back. The one argument has to be a string literal
    /// in a form of <see cref="ConstantSpelling"/>, and the value goes into the model in its
    /// spelling: any other string .NET would parse by the culture or the offset of the machine
    /// running the program, which is no value the parser can know, and a duration of a day or
    /// more EF Core would write without its days. A call of another member of these types is
    /// refused by name.
    /// </summary>
    private QueryOperand? ReadParsedConstant(InvocationExpressionSyntax invocation, string method, (ScalarType Scalar, string Name) type)
    {
        if (method != "Parse")
        {
            unread ??= ($"the method {method}() in '{invocation}', which is outside the vocabulary of expressions the query representation carries", QueryFeature.Expression);
            return null;
        }

        var arguments = invocation.ArgumentList.Arguments;
        if (arguments.Count != 1 || arguments[0].Expression is not LiteralExpressionSyntax { Token.Value: string text })
        {
            unread ??= ($"'{invocation}', which is not a {type.Name}.Parse of one string literal, the one call of it the parser evaluates without running the program", null);
            return null;
        }

        if (ConstantSpelling.Of(text, type.Scalar) is not { } spelled)
        {
            unread ??= ($"the string '{text}' of '{invocation}', which does not read as {ConstantSpelling.Expected(type.Scalar)}", null);
            return null;
        }

        return QueryOperand.Value(QueryConstant.Of(spelled, type.Scalar));
    }

    /// <summary>
    /// The written name of a type standing as an expression - the receiver of a static
    /// member such as <c>DateTime.Now</c>, <c>string.Concat</c>, <c>Math.Abs</c> -, dotted
    /// and without an alias qualifier's separator changed; null for an expression that is
    /// no name.
    /// </summary>
    private static string? WrittenName(ExpressionSyntax expression) => expression switch
    {
        PredefinedTypeSyntax predefined => predefined.Keyword.Text,
        IdentifierNameSyntax identifier => identifier.Identifier.Text,
        MemberAccessExpressionSyntax member when WrittenName(member.Expression) is { } head => $"{head}.{member.Name.Identifier.Text}",
        AliasQualifiedNameSyntax aliased => $"{aliased.Alias.Identifier.Text}::{aliased.Name.Identifier.Text}",
        _ => null,
    };

    /// <summary>
    /// The written name of a type in source, with the generic arguments and the nullable
    /// question mark left out - what is left is what the operand reader compares against.
    /// </summary>
    private static string? TypeName(TypeSyntax type) => type switch
    {
        NullableTypeSyntax nullable => TypeName(nullable.ElementType),
        AliasQualifiedNameSyntax aliased => $"{aliased.Alias.Identifier.Text}::{TypeName(aliased.Name)}",
        QualifiedNameSyntax qualified => $"{TypeName(qualified.Left)}.{TypeName(qualified.Right)}",
        SimpleNameSyntax simple => simple.Identifier.Text,
        _ => null,
    };

    /// <summary>
    /// A bare identifier in operand position is a value captured from the enclosing scope -
    /// the LINQ form of a query parameter, and the one form that needs no decoration
    /// stripping, because C# writes the name itself (decision 083); a member of such a name
    /// is one too (<see cref="CapturedMemberName"/>). What the value is, the chain does not
    /// say; the builder template derives the scalar from the other side of the comparison.
    /// </summary>
    private QueryOperand ValueFromScope(IdentifierNameSyntax identifier)
    {
        capturedNames.Add(identifier);
        return QueryOperand.Bound(QueryParameter.Named(identifier.Identifier.Text));
    }

    /// <summary>
    /// Reads a value over the one group of a correlated subquery back from the form the LINQ
    /// builder writes it in: <c>root.Where(…).GroupBy(x =&gt; 1).Select(g =&gt; value).Max()</c>,
    /// the chain grouped by a constant so that the value ranges over the one group, and the
    /// maximum over its at most one value taken (decision 159) - or its one row taken by
    /// FirstOrDefault(), the form of the same value before that decision, which returns the
    /// same rows. The value is a list, <c>string.Join(…, g.OrderBy(…).Select(x =&gt; v))</c>
    /// (decision 113), or a SUM spelled to be NULL over no values (decision 155): lifted,
    /// <c>(T?)g.Sum(…)</c>, or guarded by the count of its values (<see cref="ReadSumOverValues"/>);
    /// a Sum that is not lifted is not this shape. The grouping is the form's, not the query's:
    /// the subquery is the aggregate over the rows the chain selects, without a GROUP BY, and
    /// that is what is recorded. A chain of another tail, or a terminal with an argument, is
    /// not this shape either.
    /// </summary>
    private QueryOperand? ReadOneGroupSubQuery(InvocationExpressionSyntax invocation)
    {
        if (invocation.Expression is not MemberAccessExpressionSyntax { Name.Identifier.Text: "Max" or "FirstOrDefault" } member
            || invocation.ArgumentList.Arguments.Count != 0
            || (member.Expression is IdentifierNameSyntax head && aliasSubstitutions.ContainsKey(head.Identifier.Text))
            || !TryDecomposeNested(member.Expression, out var root, out var steps, out var correlate, out _)
            || steps.Count < 2
            || steps[^1] is not { Name: "Select" } select
            || steps[^2] is not { Name: "GroupBy" } groupBy
            || groupBy.Node.ArgumentList.Arguments is not [{ Expression: SimpleLambdaExpressionSyntax { Body: LiteralExpressionSyntax } groupLambda }]
            || select.Node.ArgumentList.Arguments is not [{ Expression: SimpleLambdaExpressionSyntax { Body: ExpressionSyntax body } selectLambda }])
        {
            return null;
        }

        var joined = body is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Name.Identifier.Text: "Join" } joinMember } join
                     && WrittenName(joinMember.Expression) is "string" or "String" or "System.String"
            ? join
            : null;
        var guarded = Unparenthesized(body) as ConditionalExpressionSyntax;
        var lifted = LiftedSum(body);
        if (joined is null && guarded is null && lifted is null)
        {
            return null;
        }

        steps.RemoveRange(steps.Count - 2, 2);

        var enclosingOneGroup = oneGroup;
        QueryOperand? value = null;
        var sub = ReadSubQueryOperand(
            root!,
            steps,
            () =>
            {
                oneGroup = selectLambda.Parameter.Identifier.Text;
                try
                {
                    value = joined is not null
                        ? ReadListAggregate(joined)
                        : guarded is not null
                            ? ReadSumOverValues(guarded)
                            : TryReadGroupAggregate(lifted!, out var sum) && sum is { Function: "SUM" } ? sum : null;
                }
                finally
                {
                    oneGroup = enclosingOneGroup;
                }

                if (value is not null)
                {
                    queryBuilder.Project(value);
                }
            },
            groupLambda.Parameter.Identifier.Text,
            correlate);

        // What the value could not be read as is in <see cref="unread"/>; the caller reports it
        // as it reports any operand outside the vocabulary.
        return value is null ? null : QueryOperand.Nested(sub);
    }

    /// <summary>One value of the one group of an aggregate over the whole result: its name, how the group computes it, and whether the row after DefaultIfEmpty() answers 0 in its place over no rows.</summary>
    private sealed record WholeResultMember(string Name, ExpressionSyntax Value, bool OrZero);

    /// <summary>The tail of a chain that says an aggregate over the whole result as a query (decision 246): the parameter the grouping ranges over and the values of the one group.</summary>
    private sealed record WholeResultGroup(string Element, IReadOnlyList<WholeResultMember> Members);

    /// <summary>
    /// The aggregates over a whole result written as a query, in the form the EF Core builder
    /// writes them in (decision 246): <c>….GroupBy(x =&gt; 1).Select(g =&gt; new { N = …, S = … })
    /// .DefaultIfEmpty().Select(r =&gt; new { N = r.N ?? 0, S = r.S })</c> - the chain grouped by
    /// a constant, the values of that one group, the row DefaultIfEmpty() supplies where there
    /// is none, and over it each value again under its name, a 0 in place of the NULL of that
    /// row where SQL answers 0. The four steps are taken off the chain, which is then read as
    /// the rows the aggregates range over. A tail of another shape - a member renamed, computed
    /// or left out by the last projection, a default other than 0 - is not this form, and the
    /// chain is read step by step as before.
    /// </summary>
    private static WholeResultGroup? PlanWholeResultGroup(List<ChainStep> steps)
    {
        // A call that hands the rows over - ToList() and its kin - may close the chain.
        var end = steps.Count;
        while (end > 0 && WithoutAsync(steps[end - 1].Name) is "ToList" or "ToArray")
        {
            end--;
        }

        if (end < 4
            || steps[end - 1] is not { Name: "Select" } answered
            || steps[end - 2] is not { Name: "DefaultIfEmpty" } completed
            || completed.Node.ArgumentList.Arguments.Count != 0
            || steps[end - 3] is not { Name: "Select" } grouped
            || steps[end - 4] is not { Name: "GroupBy" } groupBy
            || groupBy.Node.ArgumentList.Arguments is not [{ Expression: SimpleLambdaExpressionSyntax { Body: LiteralExpressionSyntax } groupLambda }]
            || grouped.Node.ArgumentList.Arguments is not [{ Expression: SimpleLambdaExpressionSyntax { Body: AnonymousObjectCreationExpressionSyntax values } }]
            || answered.Node.ArgumentList.Arguments is not [{ Expression: SimpleLambdaExpressionSyntax { Body: AnonymousObjectCreationExpressionSyntax answers } answeredLambda }]
            || values.Initializers.Count == 0
            || values.Initializers.Count != answers.Initializers.Count)
        {
            return null;
        }

        var row = answeredLambda.Parameter.Identifier.Text;
        var members = new List<WholeResultMember>(values.Initializers.Count);
        for (var i = 0; i < values.Initializers.Count; i++)
        {
            if (values.Initializers[i].NameEquals?.Name.Identifier.Text is not { } name)
            {
                return null;
            }

            var answer = Unparenthesized(answers.Initializers[i].Expression);
            var orZero = false;
            if (answer is BinaryExpressionSyntax coalesce && coalesce.IsKind(SyntaxKind.CoalesceExpression))
            {
                if (coalesce.Right is not LiteralExpressionSyntax { Token.ValueText: "0" })
                {
                    return null;
                }

                orZero = true;
                answer = Unparenthesized(coalesce.Left);
            }

            if (answer is not MemberAccessExpressionSyntax { Expression: IdentifierNameSyntax of } read
                || of.Identifier.Text != row
                || read.Name.Identifier.Text != name
                || (answers.Initializers[i].NameEquals?.Name.Identifier.Text ?? name) != name)
            {
                return null;
            }

            members.Add(new WholeResultMember(name, values.Initializers[i].Expression, orZero));
        }

        steps.RemoveRange(end - 4, 4);
        return new WholeResultGroup(groupLambda.Parameter.Identifier.Text, members);
    }

    /// <summary>
    /// Projects the values of the one group as the aggregates over the rows the chain selects
    /// (decision 246). What the form answers with over no rows is what is read: a value under
    /// <c>?? 0</c> is the count it is, or COALESCE(value, 0); a value without it is NULL there,
    /// which a count and a sum the provider answers 0 for are not in SQL - such a member has
    /// no aggregate that answers as the chain does, and the query is refused naming it
    /// (decision 070).
    /// </summary>
    private void ProjectWholeResult(WholeResultGroup whole)
    {
        foreach (var member in whole.Members)
        {
            scopeProjections.Add(member.Name);

            // The cast into a nullable type is the form's - it makes room for the NULL of the
            // row DefaultIfEmpty() supplies - and converts nothing; over an Average it is also
            // the integer SQL's AVG answers in (decision 161), which the average reads itself.
            var written = Unparenthesized(member.Value);
            while (written is CastExpressionSyntax { Type: NullableTypeSyntax } lifted && !IsAverageCall(lifted.Expression))
            {
                written = Unparenthesized(lifted.Expression);
            }

            if (!TryReadAggregate(written, out var value))
            {
                value = ReadOperand(written);
            }

            if (value is null || value.IsParameter || value.IsValueList || !AggregatesAllRows(value))
            {
                var what = unread?.What;
                unread = null;
                Report(
                    ConversionRecordKind.Failure,
                    what is null
                        ? $"The value '{member.Name} = {member.Value}' of the one group the chain aggregates its whole result over is not an aggregate the query representation carries, and the row the query answers with would lack it or hold another value; no artifact was generated."
                        : $"The value '{member.Name} = {member.Value}' of the one group the chain aggregates its whole result over uses {what}; no artifact was generated.",
                    QueryFeature.Aggregation);
                continue;
            }

            var zeroOverNoRows = string.Equals(value.Function, "COUNT", StringComparison.OrdinalIgnoreCase)
                || (value is { IsExpression: true, IsAggregate: false } && value.Expression!.Function == QueryFunction.Coalesce);

            if (!member.OrZero && zeroOverNoRows)
            {
                Report(
                    ConversionRecordKind.Failure,
                    $"The value '{member.Name}' of the one group the chain aggregates its whole result over is NULL in the row DefaultIfEmpty() supplies over no rows, where the aggregate '{value}' it would be read as answers 0; no artifact was generated.",
                    QueryFeature.Aggregation);
                continue;
            }

            queryBuilder.Project(member.OrZero && !zeroOverNoRows ? CoalescedToZero(value) : value, member.Name);
        }
    }

    /// <summary>Whether the value ranges over all the rows of the scope: an aggregate, or a COALESCE over one.</summary>
    private static bool AggregatesAllRows(QueryOperand value)
        => value.IsAggregate
           || (value.IsExpression && value.Expression!.Function == QueryFunction.Coalesce && value.Expression.Arguments![0].IsAggregate);

    /// <summary>
    /// The parameter standing for the one group of a correlated subquery while its value is
    /// read (<see cref="ReadOneGroupSubQuery"/>): the nested scope groups by the form's
    /// constant, which is no key, so the receiver of a list is admitted by this name.
    /// </summary>
    private string? oneGroup;

    /// <summary>
    /// Reads a terminal aggregate over a query root - <c>ctx.Set&lt;T&gt;().Max(x =&gt;
    /// x.Total)</c> - as a scalar subquery operand (decision 061): the aggregate becomes the
    /// subquery's own projection, recorded just before the nested scope closes so that it
    /// carries the nested source's alias. Count(predicate) folds its predicate into a Where
    /// the way Any(predicate) does. The aggregate's own lambda names the nested scope when
    /// the chain before it has no lambda step - <c>ctx.Products.Average(x =&gt;
    /// x.ListPrice)</c> ranges over x, and the table initial would shadow an outer alias
    /// that happens to be the same letter.
    /// </summary>
    private QueryOperand? ReadScalarSubQuery(InvocationExpressionSyntax invocation)
    {
        if (invocation.Expression is not MemberAccessExpressionSyntax member)
        {
            return null;
        }

        var function = member.Name.Identifier.Text switch
        {
            "Max" => "MAX",
            "Min" => "MIN",
            "Sum" => "SUM",
            "Average" => "AVG",
            "Count" => "COUNT",
            _ => null,
        };

        // A receiver that is a lambda parameter standing for a row - the element of a group
        // - is no query root, whatever the root recognizer makes of a bare identifier.
        if (function is null
            || (member.Expression is IdentifierNameSyntax head && aliasSubstitutions.ContainsKey(head.Identifier.Text))
            || !TryDecomposeNested(member.Expression, out var root, out var steps, out var correlate, out var defaultAlias))
        {
            return null;
        }

        if (PlanTerminalAggregate(member.Name.Identifier.Text, function, invocation, steps, root is null ? null : MapFor(root.Name)) is not { } aggregate)
        {
            return null;
        }

        // The cast around this Average, where one is being read, is this call's alone; the
        // average is projected as the provider computes it, in the nested scope that types it
        // (decision 161).
        var castInto = function == "AVG" ? TakeAverageCast() : null;
        var sub = ReadSubQueryOperand(
            root!,
            steps,
            () => queryBuilder.Project(AggregateOver(aggregate, castInto)),
            aggregate.ElementParameter ?? defaultAlias,
            correlate);

        // The Sum of a provider whose Sum is 0 over no rows is COALESCE((SELECT SUM(x) …), 0)
        // (decision 155): a subquery may select nothing.
        return function == "SUM" && ProviderCoalescesSum
            ? CoalescedToZero(QueryOperand.Nested(sub))
            : QueryOperand.Nested(sub);
    }

    /// <summary>
    /// The aggregate the chain of a whole query ends in - Count(), LongCount(), Sum(), Average(),
    /// Min(), Max() and their async forms - taken off the chain and planned (decision 242), or
    /// null with the chain untouched where it ends in none or in a shape the plan does not
    /// read; the step then stays and is refused by name as a step that decides the result.
    /// </summary>
    private TerminalAggregate? PlanClosingAggregate(List<ChainStep> steps, EntityMap? rootMap)
    {
        if (steps.Count == 0)
        {
            return null;
        }

        var terminal = steps[^1];
        var function = WithoutAsync(terminal.Name) switch
        {
            "Max" => "MAX",
            "Min" => "MIN",
            "Sum" => "SUM",
            "Average" => "AVG",
            "Count" or "LongCount" => "COUNT",
            _ => null,
        };

        if (function is null)
        {
            return null;
        }

        // An async form takes a cancellation token after the lambda, which says nothing of the query.
        var planned = steps.Take(steps.Count - 1).ToList();
        if (PlanTerminalAggregate(terminal.Name, function, terminal.Node, planned, rootMap) is not { } aggregate)
        {
            return null;
        }

        steps.Clear();
        steps.AddRange(planned);
        return aggregate;
    }

    /// <summary>The aggregate a chain ends in, as its planning left it: what it ranges over and under which name the lambdas know the rows.</summary>
    private sealed record TerminalAggregate(string Function, string Attribute, string? ElementParameter, bool Distinct, string Terminal);

    /// <summary>The aggregate operand over the rows of the scope it closes, qualified by the alias the scope ended with.</summary>
    private QueryOperand AggregateOver(TerminalAggregate aggregate, ScalarType? castInto)
    {
        var column = aggregate.Attribute == "*" ? aggregate.Attribute : ColumnOf(sourceAlias, aggregate.Attribute);
        var operand = QueryOperand.Column(sourceAlias, column, aggregate.Function, aggregate.Distinct);
        return aggregate.Function == "AVG" ? Average(operand, castInto) : operand;
    }

    /// <summary>
    /// The aggregate a chain ends in, read off its tail (decisions 061 and 102), with the
    /// chain left as the rows it ranges over. Count(predicate) folds its predicate into a
    /// Where the way Any(predicate) does; a one-column Select with an optional Distinct()
    /// before an aggregate without a lambda is the aggregate's column and modifier.
    ///
    /// An aggregate ranges over the rows the chain yields, and where the chain slices or
    /// collapses them first, those are the rows of an intermediate result (decision 242):
    /// after Skip() or Take() the column aggregated is projected, so that the scope ends in
    /// named columns and the aggregate stands over its result; Count() after Distinct() over
    /// whole rows counts the distinct keys of the entity (decision 243), which the scope
    /// projects in the rows' place (<see cref="countsDistinctRows"/>). Null, with the shape
    /// named where it decides the rows, for what is none of these.
    /// </summary>
    private TerminalAggregate? PlanTerminalAggregate(string terminal, string function, InvocationExpressionSyntax invocation, List<ChainStep> steps, EntityMap? rootMap)
    {
        string attribute;
        string? elementParameter = null;
        var distinct = false;
        var argument = invocation.ArgumentList.Arguments.FirstOrDefault()?.Expression;

        // A one-column Select just before the aggregate names the column the aggregate
        // ranges over, and a Distinct() between them is the modifier of the aggregate
        // (decision 102): .Select(o => o.CustomerId).Distinct().Count() is
        // COUNT(DISTINCT CustomerId). Both steps leave the chain, being the aggregate's.
        // Count() counts rows, a NULL among them too, where COUNT over a column leaves the
        // NULL out: the column stands for the rows only where the mapping of the entity the
        // chain reads says it holds none; any other Count() over a projection counts the
        // rows of its result (decision 243).
        if (argument is null
            && !Slices(steps)
            && (function != "COUNT" || SelectsAColumnWithoutNull(steps, rootMap))
            && TryTakeSelectedColumn(steps, out var selectedColumn, out var selectedParameter, out distinct))
        {
            attribute = selectedColumn!;
            elementParameter = selectedParameter;
        }
        else if (argument is null)
        {
            // Count() counts rows; every other aggregate needs a column to range over.
            if (function != "COUNT")
            {
                return null;
            }

            attribute = "*";

            // The rows of a projection the count stands over take the name the projection
            // gave the rows it read - the one name the chain has for them (decision 112).
            var tail = steps.Count > 0 && steps[^1].Name == "Distinct" ? steps.Count - 2 : steps.Count - 1;
            if (tail >= 0 && steps[tail].Name == "Select")
            {
                elementParameter = LambdaParameterOf(steps[tail]);
            }
        }
        else if (function == "COUNT" && argument is SimpleLambdaExpressionSyntax)
        {
            steps.Add(new ChainStep("Where", invocation));
            attribute = "*";
        }
        else if (argument is SimpleLambdaExpressionSyntax lambda
            && lambda.Body is ExpressionSyntax body
            && MemberName(body) is { } column)
        {
            attribute = column;
            elementParameter = lambda.Parameter.Identifier.Text;

            // The aggregate of a column of sliced rows: the column is projected, the slice
            // stays the last operation of its scope, and the aggregate ranges over the
            // result (decision 242) - Sum(selector) is Select(selector).Sum().
            if (Slices(steps) && !steps.Any(s => s.Name is "Select" or "GroupBy" or "Distinct"))
            {
                var projection = SyntaxFactory.ParseExpression($"{elementParameter} => new {{ {column} = {body} }}");
                steps.Add(new ChainStep(
                    "Select",
                    Synthesized(invocation.Expression, "Select", SyntaxFactory.ArgumentList(SyntaxFactory.SingletonSeparatedList(SyntaxFactory.Argument(projection))))));
            }
        }
        else
        {
            return null;
        }

        // A count of rows a slice already limits is the smaller of two numbers, which no
        // clause of the scope says and the representation does not carry.
        if (attribute == "*" && Slices(steps) && !steps.Any(s => s.Name is "Select"))
        {
            Report(
                ConversionRecordKind.Failure,
                $"{terminal}() after Skip() or Take() over whole rows counts the rows of the slice, which the query representation carries only over a projection of named columns; no artifact was generated.",
                QueryFeature.Pagination);
        }

        // A terminal aggregate over a Distinct() (decision 073). Count() of the collapsed
        // rows counts them: over a projection of named columns as the count over its result,
        // over whole rows of an entity as the count of its distinct keys (decision 243), and
        // the Distinct() stays the chain's. Sum and Average over the collapsed rows of an
        // entity are a sum that SUM(DISTINCT ...) is not, and refuse; Max and Min do not
        // depend on the collapse, so the call is left out with a record. A Distinct() over a
        // one-column Select is the modifier instead, read above (decision 102).
        if (steps.Any(s => s.Name == "Distinct"))
        {
            if (function == "COUNT" && argument is null && steps[^1].Name == "Distinct")
            {
                countsDistinctRows = true;
            }
            else
            {
                if (function is "MAX" or "MIN")
                {
                    Report(
                        ConversionRecordKind.Convention,
                        $"Distinct() before {terminal}() changes nothing, as the extreme of a set does not depend on duplicates; the call was left out.",
                        QueryFeature.Aggregation);
                }
                else
                {
                    Report(
                        ConversionRecordKind.Failure,
                        $"{terminal}() over Distinct() aggregates over the collapsed set - {function}(DISTINCT ...), which the query representation does not carry; no artifact was generated.",
                        QueryFeature.Aggregation);
                }

                steps.RemoveAll(s => s.Name == "Distinct");
            }
        }

        return new TerminalAggregate(function, attribute, elementParameter, distinct, WithoutAsync(terminal) == "LongCount" ? "Count" : WithoutAsync(terminal));
    }

    /// <summary>
    /// While the Select before the Distinct() of counted rows is read (decision 243): what
    /// projects the keys of the whole row the Select hands over, in the row's place. Null
    /// everywhere else, and in every chain nested in that Select.
    /// </summary>
    private Func<RowShape, bool>? keysStandForTheRow;

    /// <summary>
    /// Whether the chain ends in a Select of one member, optionally under Distinct(), that is
    /// a column of the entity the chain reads which the mapping declares not nullable, with
    /// no step before it that could bring another row or leave this one out - the one case in
    /// which COUNT over the column counts what Count() over the projection counts.
    /// </summary>
    private bool SelectsAColumnWithoutNull(List<ChainStep> steps, EntityMap? rootMap)
    {
        var last = steps.Count - 1;
        if (last >= 0 && steps[last].Name == "Distinct")
        {
            last--;
        }

        return last >= 0
            && rootMap is not null
            && steps[last].Name == "Select"
            && steps[last].Node.ArgumentList.Arguments is [{ Expression: SimpleLambdaExpressionSyntax { Body: MemberAccessExpressionSyntax { Expression: IdentifierNameSyntax row } selected } lambda }]
            && row.Identifier.Text == lambda.Parameter.Identifier.Text
            && steps.Take(last).All(s => s.Name is "Where" or "OrderBy" or "OrderByDescending" or "ThenBy" or "ThenByDescending" or "AsNoTracking" or "AsQueryable")
            && rootMap.PropertyMaps.FirstOrDefault(p => string.Equals(p.Property.Name, selected.Name.Identifier.Text, StringComparison.Ordinal)) is { } mapped
            && DeclaredNullable(mapped) == false;
    }

    /// <summary>Whether the chain slices its rows: Skip(), Take(), or a single-row terminal that stands for them.</summary>
    private static bool Slices(List<ChainStep> steps) => steps.Any(s => s.Name is "Skip" or "Take");

    /// <summary>
    /// Set by <see cref="PlanTerminalAggregate"/> for the chain it planned: the chain ends in
    /// Distinct() and its rows are only counted (decision 243). The scope that reads the
    /// chain takes the flag when it opens, so that no chain nested in a lambda sees it.
    /// </summary>
    private bool countsDistinctRows;

    /// <summary>
    /// Takes a trailing <c>Select(x =&gt; x.Col)</c>, optionally followed by
    /// <c>Distinct()</c>, off the chain of a scalar subquery whose terminal aggregate has
    /// no lambda of its own (decision 102). Returns false and leaves the chain as it was
    /// when the tail is not that shape.
    /// </summary>
    private static bool TryTakeSelectedColumn(
        List<ChainStep> steps,
        out string? column,
        out string? elementParameter,
        out bool distinct)
    {
        column = elementParameter = null;
        distinct = false;

        var last = steps.Count - 1;
        if (last >= 0 && steps[last].Name == "Distinct" && steps[last].Node.ArgumentList.Arguments.Count == 0)
        {
            distinct = true;
            last--;
        }

        if (last < 0
            || steps[last].Name != "Select"
            || steps[last].Node.ArgumentList.Arguments.Count != 1
            || steps[last].Node.ArgumentList.Arguments[0].Expression is not SimpleLambdaExpressionSyntax lambda
            || lambda.Body is not ExpressionSyntax body
            || MemberName(body) is not { } selected)
        {
            distinct = false;
            return false;
        }

        column = selected;
        elementParameter = lambda.Parameter.Identifier.Text;

        // The Select taken off was the first step after a variable: what is left is the
        // variable's chain, and its rows keep the variable's name (decision 112).
        if (steps[last].AfterVariable is { } variable && steps is ChainSteps chain)
        {
            chain.EndsWithVariable ??= variable;
        }

        steps.RemoveRange(last, steps.Count - last);
        return true;
    }

    /// <summary>
    /// Turns a C# literal into a typed constant (decision 024). The token's own value
    /// carries the type, so 2000m arrives as the decimal 2000 and leaves the suffix behind
    /// in the source where it belongs.
    /// </summary>
    private QueryConstant ReadConstant(LiteralExpressionSyntax literal)
    {
        var value = literal.Token.Value;

        switch (value)
        {
            case string text: return QueryConstant.Of(text, ScalarType.String);
            case char character: return QueryConstant.Of(character.ToString(), ScalarType.Char);
            case bool flag: return QueryConstant.Of(flag ? "true" : "false", ScalarType.Bool);
            case int number: return QueryConstant.Of(number.ToString(CultureInfo.InvariantCulture), ScalarType.Int);
            case long number: return QueryConstant.Of(number.ToString(CultureInfo.InvariantCulture), ScalarType.Long);
            case decimal number: return QueryConstant.Of(number.ToString(CultureInfo.InvariantCulture), ScalarType.Decimal);
            case double number: return QueryConstant.Of(number.ToString(CultureInfo.InvariantCulture), ScalarType.Double);
            case float number: return QueryConstant.Of(number.ToString(CultureInfo.InvariantCulture), ScalarType.Float);
        }

        Report(
            ConversionRecordKind.Incompleteness,
            $"The literal '{literal}' has no counterpart in the scalar vocabulary; it is carried verbatim.",
            QueryFeature.Filtering);

        return QueryConstant.Unrecognized(literal.Token.ValueText);
    }

    private static QueryConstant Negate(QueryConstant constant)
        => constant.Type is null
            ? QueryConstant.Unrecognized("-" + constant.Text)
            : QueryConstant.Of("-" + constant.Text, constant.Type.Value);

    private static bool IsNullLiteral(ExpressionSyntax expression)
        => expression is LiteralExpressionSyntax literal && literal.IsKind(SyntaxKind.NullLiteralExpression);

    private static ComparisonOperator? MapOperator(SyntaxKind kind) => kind switch
    {
        SyntaxKind.EqualsExpression => ComparisonOperator.Equal,
        SyntaxKind.NotEqualsExpression => ComparisonOperator.NotEqual,
        SyntaxKind.GreaterThanExpression => ComparisonOperator.GreaterThan,
        SyntaxKind.GreaterThanOrEqualExpression => ComparisonOperator.GreaterThanOrEqual,
        SyntaxKind.LessThanExpression => ComparisonOperator.LessThan,
        SyntaxKind.LessThanOrEqualExpression => ComparisonOperator.LessThanOrEqual,
        _ => null,
    };

    private static bool TryReadLambdaBody(InvocationExpressionSyntax node, out ExpressionSyntax? body)
    {
        body = null;

        if (node.ArgumentList.Arguments.FirstOrDefault()?.Expression is SimpleLambdaExpressionSyntax lambda
            && lambda.Body is ExpressionSyntax lambdaBody)
        {
            body = lambdaBody;
            return true;
        }

        return false;
    }

    /// <summary>
    /// Member name of a column reference, or null when the expression is not one. Returning
    /// null rather than throwing is the point: an unsupported shape is a record, never an
    /// exception escaping to the caller.
    /// </summary>
    private static string? MemberName(ExpressionSyntax expression) => expression switch
    {
        MemberAccessExpressionSyntax member => member.Name.Identifier.Text,
        _ => null,
    };

    /// <summary>
    /// The table alias a column reference is qualified by: the row of the joined result it
    /// goes through (<c>x.o.PlacedAt</c>), else the identifier before the column, which is
    /// the lambda parameter and, for the chain's first lambda, the source alias itself.
    /// </summary>
    private string AliasOf(ExpressionSyntax expression)
    {
        if (TryResolveInScope(expression, out _, out var resolved) && resolved is { } column)
        {
            return column.Alias;
        }

        return expression switch
        {
            MemberAccessExpressionSyntax member when member.Expression is IdentifierNameSyntax identifier
                => AliasFor(identifier.Identifier.Text),
            _ => sourceAlias,
        };
    }

    private static string NameOfSource(ExpressionSyntax expression) => expression switch
    {
        InvocationExpressionSyntax invocation when invocation.Expression is MemberAccessExpressionSyntax member
            => TypeArgumentOf(member.Name) ?? member.Name.Identifier.Text,
        MemberAccessExpressionSyntax member => member.Name.Identifier.Text,
        IdentifierNameSyntax identifier => identifier.Identifier.Text,
        _ => "unknown_table",
    };

    /// <summary>
    /// Resolves the name the source wrote — a DbSet name or an entity name — to a qualified
    /// table, using the mapping IR built by the entity parsers (rule Q2).
    /// </summary>
    private string ResolveTable(string name)
        => MapFor(name) is { } map ? Qualify(map, map.Table ?? name) : name;

    /// <summary>
    /// The mapping behind the name the source wrote - by table, by entity, or by the naming
    /// convention between the two - or null when the conversion holds none. The row of a
    /// source or of a joined table keeps it, so that a navigation written from that row
    /// can be matched to a relation of the entity (decision 101).
    /// </summary>
    private EntityMap? MapFor(string name)
    {
        if (entityMaps is not { Count: > 0 })
        {
            return null;
        }

        var byTable = entityMaps.FirstOrDefault(m =>
            string.Equals(m.Table, name, StringComparison.OrdinalIgnoreCase));
        if (byTable is not null)
        {
            return byTable;
        }

        var byEntity = entityMaps.FirstOrDefault(m =>
            string.Equals(m.Entity?.Name, name, StringComparison.OrdinalIgnoreCase));
        if (byEntity is not null)
        {
            return byEntity;
        }

        // The other grammatical number comes from the one rule (decision 050); a glued
        // "s" used to answer differently for an entity already ending in s.
        return entityMaps.FirstOrDefault(m =>
            m.Entity?.Name is { Length: > 0 } entityName
            && EntityTableNaming.TableCandidatesFor(entityName)
                .Any(candidate => string.Equals(candidate, name, StringComparison.OrdinalIgnoreCase)));
    }

    private static string Qualify(EntityMap map, string table)
        => string.IsNullOrWhiteSpace(map.Schema) ? table : $"{map.Schema}.{table}";

    protected static string? TypeArgumentOf(SimpleNameSyntax name)
        => name is GenericNameSyntax generic && generic.TypeArgumentList.Arguments.Count > 0
            ? NameOfEntity(generic.TypeArgumentList.Arguments[0])
            : null;

    /// <summary>The entity a type argument names: its last identifier, without a qualifier or type arguments of its own.</summary>
    private static string NameOfEntity(TypeSyntax argument) => argument switch
    {
        IdentifierNameSyntax identifier => identifier.Identifier.Text,
        QualifiedNameSyntax qualified => qualified.Right.Identifier.Text,
        GenericNameSyntax nested => nested.Identifier.Text,
        var other => other.ToString(),
    };

    private void Report(ConversionRecordKind kind, string reason, QueryFeature? feature = null)
        => queryBuilder.Report(new ConversionRecord
        {
            Kind = kind,
            Framework = queryBuilder.Descriptor.Framework,
            Artifact = ConversionContentType.CSharpQuery,
            Feature = feature,
            Reason = reason,
        });
}

using System.Text;
using AbstractWrappers;
using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using Common.Naming;
using JavaEntityParsing;
using Model;
using Model.AbstractRepresentation;
using Model.AbstractRepresentation.Enums;
using Model.QueryInstructions;
using Model.QueryInstructions.Conditions;
using Model.QueryInstructions.Enums;

namespace JakartaPersistence;

/// <summary>
/// Reads JPQL into the query IR (decision 077): a hand-written recursive descent over the
/// subset the IR carries, the shape decision 062 chose for HQL, because the only
/// reference parsers of JPQL live inside the implementations (S1). The grammar is pinned
/// by the round trip against the JPQL builder; a syntax error refuses the artifact with a
/// line and a column, and a construct outside the model gets the record the other query
/// parsers issue in the same situation (decisions 010 and 070).
///
/// Two languages are claimed (decision 025): bare JPQL, and a Java method wrapping the
/// JPQL in a createQuery call, from which the string literal is taken - the two phases the
/// Dapper parser has for SQL in C# - together with the slice the method sets on the query
/// object, which is where JPQL keeps its pagination (decision 060). What an implementation's
/// dialect adds over JPQL is the fourth hook of decision 076: <see cref="TryReadDialectClause"/>.
///
/// A Java unit hands a query over in two more ways, and since decision 113 both are read:
/// <c>createNativeQuery</c> with native SQL, by the shared T-SQL reader in the dialect the
/// source declared (decision 088) - which is what the escape path writes, so that it reads
/// back -, and <c>createNamedQuery</c> with the name of a query an annotation or orm.xml
/// defines, which yields no query of its own and says so: the definition is where the query
/// is read.
///
/// The definitions are the third language claimed (decision 143): a named query stands on
/// a class of a Java unit - <c>@NamedQuery</c>, its container, the native pair - or in an
/// orm.xml, on the root or inside an <c>&lt;entity&gt;</c>, and this parser reads them out of
/// the same unit the entity pass read its mapping from, on the query pass, which is what
/// decision 081 lets a unit be. The class or the document is parsed a second time on
/// purpose, for the reason <c>NHibernateXmlQueryParser</c> gives: the catalog completion
/// phase stands between the two passes. What the definition states beside its text is
/// answered the way the calls on a query object are (<see cref="ReadDefinitionOptions"/>).
///
/// What the code calls on the query object beside the slice passes in silence nowhere
/// either (decisions 048 and 109), the answer the reading of a CreateQuery in NHibernate
/// gives: a call that binds a value or runs the query says nothing the artifact would lose,
/// one that locks the rows or says how they are materialized is a loss with a reason of its
/// own, one that changes which rows the query returns refuses it (decision 070), and any
/// other call is a loss. Which calls and hints change the rows, beyond the specification,
/// is the implementation's to say: <see cref="ImplementationCalls"/> and
/// <see cref="ImplementationHints"/>.
/// </summary>
public abstract class JpqlQueryParser(
    Func<AbstractQueryBuilder> queryBuilders,
    SourceSqlDialect? declaredSourceDialect = null) : IQueryParser
{
    protected enum TokenKind { Identifier, Number, String, Symbol, Parameter, End }

    protected readonly record struct Token(TokenKind Kind, string Text, int Line, int Column);

    protected sealed class JpqlParseError(int line, int column, string message) : Exception(message)
    {
        public int Line { get; } = line;

        public int Column { get; } = column;
    }

    private static readonly HashSet<string> Keywords = new(StringComparer.OrdinalIgnoreCase)
    {
        "select", "distinct", "new", "from", "as", "inner", "left", "right", "full", "outer",
        "join", "fetch", "on", "with", "where", "group", "having", "order", "by", "asc", "desc",
        "and", "or", "not", "like", "in", "is", "null", "between", "exists", "escape",
        "union", "intersect", "except", "all", "any", "some", "limit", "offset",
        "case", "when", "then", "else", "end",
    };

    /// <summary>
    /// The builder of the query being read. Assigned at the start of every Parse from the
    /// factory the orchestration supplied: one query, one fresh builder (decision 081). The
    /// parser may not make one itself - a builder belongs to the target framework and this
    /// parser to the source (S1) - and it is never touched outside a Parse call.
    /// </summary>
    protected AbstractQueryBuilder queryBuilder = default!;

    private List<Token> tokens = [];
    private int position;
    private IReadOnlyList<EntityMap>? maps;
    private string sourceAlias = "e";

    /// <summary>The declared aliases with their entities; a subquery sees the enclosing ones and shadows them.</summary>
    private Dictionary<string, EntityMap?> aliases = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// The implicit joins of the body being read (decision 144): the association a path
    /// crossed, as <c>alias.navigation</c>, and the alias of the join it brought, so that
    /// every path over the same association shares one join. Each body keeps its own.
    /// </summary>
    private Dictionary<string, string> implicitJoins = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Whether the written condition of a join is being read, where a path cannot bring a join of its own (decision 144).</summary>
    private bool readingJoinCondition;

    private (string What, QueryFeature? Category)? unread;

    /// <summary>
    /// The limits this parser reads its input under (decision 092). The orchestration sets
    /// them on every parser it creates; one constructed by hand - in a test - runs under the
    /// default, which is the cap the application uses unless its operator moved it.
    /// </summary>
    public ParseLimits Limits { get; set; } = ParseLimits.Default;

    public bool CanParse(ConversionContentType contentType)
        => contentType is ConversionContentType.JpqlQuery or ConversionContentType.Java or ConversionContentType.XML;

    /// <summary>
    /// A bare JPQL unit is one query. A Java unit carries a query for every createQuery and
    /// createSelectionQuery call in it, not for the first one alone (decision 109): each call
    /// makes a query object of its own and is read into a builder of its own, so a call whose
    /// query is composed at run time refuses itself alone. Queries of one unit are numbered by
    /// the position of their call in the text, since the calls name nothing - and beside them
    /// a query for every named query a class of the unit defines (decision 143), under the
    /// name the source gave it. An XML unit carries a query for every named query the
    /// orm.xml defines, and nothing where the document is not an orm.xml.
    ///
    /// The Java unit is a whole file or a fragment of one (decision 111), and the entity pass
    /// reads the same text for its classes. One without a call or a definition is therefore
    /// no error - a file holding an entity alone is an ordinary input - and yields no query;
    /// whether the unit yielded anything at all is asked of both passes together (decision
    /// 081). A text the lexer cannot read yields nothing here either, and says nothing: the
    /// entity pass, which read the same text first, has reported it (decision 093).
    /// </summary>
    public IReadOnlyCollection<AbstractQueryBuilder> Parse(ConversionContentType contentType, string source, IReadOnlyList<EntityMap>? entityMaps = null)
    {
        maps = entityMaps;

        if (contentType == ConversionContentType.XML)
        {
            return ReadOrmXml(source);
        }

        // Every builder leaves, refused ones included: it holds the records of what went
        // wrong, and only the parser can say that this unit yielded a query at all (decision
        // 081).
        if (contentType != ConversionContentType.Java)
        {
            queryBuilder = queryBuilders();
            ReadQuery(source);
            return [queryBuilder];
        }

        var javaTokens = Calls(source, out var calls);
        var builders = new List<AbstractQueryBuilder>(calls.Count);

        // The definitions first: they stand on the classes, before any code that hands a
        // query over, and each carries its own name, so the numbering of the calls is
        // untouched by them.
        builders.AddRange(ReadDefinedQueries(source));

        // Given before the reading, to every call, so that a refused query does not rename its
        // neighbours (decisions 108 and 109): the method the call stands in, numbered within
        // it, and outside every method the position in the unit (decision 258).
        var names = QueryMethodNaming.InCode([.. calls.Select(call => EnclosingMethod(javaTokens, call))]);

        for (var i = 0; i < calls.Count; i++)
        {
            queryBuilder = queryBuilders();
            queryBuilder.QueryName = names[i];

            var method = javaTokens[calls[i]].Text;

            if (method == "createNamedQuery")
            {
                // The reference, not the query: the definition is read where it stands - the
                // @NamedQuery of a class or the <named-query> of an orm.xml (decision 143) -,
                // the answer the NHibernate reading gives GetNamedQuery.
                Report(ConversionRecordKind.Incompleteness,
                    $"The code hands over the named query {(javaTokens[calls[i] + 2].Kind == JavaTokenKind.String ? $"'{javaTokens[calls[i] + 2].Text}'" : "named at run time")} through createNamedQuery; a named query is read where it is defined - an @NamedQuery on a class or a <named-query> of an orm.xml -, so the reference yields no query of its own.");
            }
            else if (LiteralOf(javaTokens, calls[i]) is not { } text)
            {
                Report(ConversionRecordKind.Incompleteness,
                    $"The query handed to {method} is not a string literal - it is composed at run time - so the parser has nothing to read.");
            }
            else if (method == "createNativeQuery")
            {
                ReadNative(text, javaTokens, calls[i]);
                ReadQueryObject(javaTokens, calls[i], method);
            }
            else
            {
                ReadQuery(text, ReadSlice(javaTokens, calls[i]));
                ReadQueryObject(javaTokens, calls[i], method);
            }

            builders.Add(queryBuilder);
        }

        return builders;
    }

    /// <summary>
    /// One query of JPQL into the builder of the moment, with the state of the previous one
    /// cleared, and the slice its Java unit set on the query object, if it came from one.
    /// </summary>
    private void ReadQuery(string jpql, QueryObjectSlice? slice = null)
    {
        aliases = new Dictionary<string, EntityMap?>(StringComparer.OrdinalIgnoreCase);
        definitionOfAlias.Clear();
        definitionColumns.Clear();
        unread = null;
        entityResult = null;
        lastBody = null;
        var composed = false;

        queryBuilder.Push();
        try
        {
            tokens = Lex(jpql);
            position = 0;

            // Before the descent, because the descent is what the cap protects: from here on
            // the depth of the input is the depth of the recursion, and an overflow is not a
            // record but the end of the process (decision 092). Lexing is a loop, so reaching
            // this line is safe at any depth, and the tokens are already in hand.
            if (NestingDepthGuard.FirstBeyond(Tracked(tokens), Limits, caseNests: true) is { } tooDeep)
            {
                Report(ConversionRecordKind.Failure, NestingDepthGuard.Reason(tooDeep, Limits));
            }
            else if (AtKeyword("update") || AtKeyword("delete") || AtKeyword("insert"))
            {
                // A bulk statement changes the rows other queries read rather than reading
                // them, and the tool translates read-only queries (decision 053): the answer
                // the SQL reading gives a statement that is not a SELECT (decision 108) and
                // the MyBatis reading gives <insert>, <update> and <delete>, named here
                // rather than left to fail on its first token (decision 143).
                Report(ConversionRecordKind.Failure,
                    $"The query is a bulk {Current.Text.ToLowerInvariant()} statement, which changes the rows other queries read rather than reading them; the tool translates read-only queries, so no artifact was generated.");
            }
            else
            {
                position = 0;
                ParseWithClause();
                composed = ParseSetChain();

                if (Current.Kind != TokenKind.End)
                {
                    throw Error("expected the end of the query");
                }

                if (!composed)
                {
                    ReadEntityResult(slice);
                }
            }
        }
        catch (JpqlParseError error)
        {
            Report(ConversionRecordKind.Failure,
                $"The JPQL could not be parsed at line {error.Line}, column {error.Column}: {error.Message}.");
        }

        // Before the scope closes, as every parser records its pagination (decision 085).
        if (slice is not null)
        {
            ApplySlice(slice, composed);
        }

        queryBuilder.Pop();
    }

    /// <summary>
    /// Whether the implementation hands a result of one entity over with each entity once,
    /// whatever repeated its row (decision 227). Hibernate 7.4.5 does - over a collection with
    /// fetch and without it, an entity join and a second root alike - and EclipseLink 5.0.0
    /// hands the rows over as SQL returns them (<c>EntityResultClaimsTest</c> of the Java
    /// suite, in both packages), so the base says no and Hibernate's profile yes
    /// (<see cref="JpaImplementationProfile.HandsAnEntityOverOncePerResult"/>).
    /// </summary>
    protected virtual bool HandsAnEntityOverOncePerResult => false;

    /// <summary>
    /// The shape of the body read last, where its select clause is one whole entity: the
    /// alias selected, whether a row source of the body may repeat its row, and what the body
    /// says that the reading as DISTINCT depends on. The outermost body finishes last, so
    /// after the query is read this is its shape; null where it selects anything else.
    /// </summary>
    private sealed record EntityResult(string Alias, bool MayRepeat, bool Distinct, bool Grouped, bool Sliced, bool OrderedOutside);

    private EntityResult? entityResult;

    /// <summary>The row sources of the body being read that may repeat the row of another: every join and further root but a join along a single-valued association.</summary>
    private int repeatingJoins;

    /// <summary>
    /// A result of one entity under an implementation that hands each entity over once
    /// (decision 227): where a row source of the query may repeat the entity's row, the
    /// result is what SQL calls DISTINCT over that row - the rows of an entity differ by its
    /// key -, and the query is read so, with a record. Two shapes have no such reading and
    /// are refused: a slice, which the implementation applies to the repeated rows before it
    /// makes the entities one, so the result is shorter than the slice by the rows repeated;
    /// and an ordering by a value outside the entity, which SQL does not admit beside
    /// DISTINCT. A set operation hands its rows over one by one and is not read here.
    /// </summary>
    private void ReadEntityResult(QueryObjectSlice? slice)
    {
        if (!HandsAnEntityOverOncePerResult || entityResult is not { MayRepeat: true, Distinct: false, Grouped: false } result)
        {
            return;
        }

        var once = $"The query selects the entity '{result.Alias}' alone over a row source that may repeat its row, and {Framework} hands each entity of such a result over once";

        if (result.Sliced || slice is { Offset: not null } or { Limit: not null })
        {
            Report(ConversionRecordKind.Failure,
                $"{once} - after the rows are sliced, so the result is shorter than the slice by the rows repeated, which no query of the representation returns; no artifact was generated.",
                QueryFeature.Pagination);
        }
        else if (result.OrderedOutside)
        {
            Report(ConversionRecordKind.Failure,
                $"{once}, which is DISTINCT in SQL, and SQL does not order a DISTINCT result by a value outside the selected row; no artifact was generated.",
                QueryFeature.Ordering);
        }
        else
        {
            queryBuilder.Distinct();
            Report(ConversionRecordKind.Convention, $"{once}; the query was read as select distinct, which returns those rows.", QueryFeature.Projection);
        }
    }

    /// <summary>The implementation as a record names it.</summary>
    protected virtual string Framework => "the implementation";

    /// <summary>
    /// The native SQL a Java unit hands createNativeQuery (decision 113), read by the shared
    /// T-SQL reader once the parameters are spelled as it takes them: <c>?1</c> as <c>@p1</c>,
    /// carried as the positional parameter it is, <c>:name</c> as <c>@name</c>. A parameter is
    /// a list where setParameter binds it to a variable the method declares as a collection
    /// or an array, or where Hibernate's setParameterList binds it - the one place a Java unit
    /// says so, since the text writes <c>IN (?1)</c> for a single value as much as for a list -,
    /// on the call itself or on the variable that keeps the query object, as a binding in a
    /// later statement makes the parameter a list all the same. The slice set on the query object goes into
    /// the query as the JPQL reading puts it there; a result set mapping named in the second
    /// argument says how rows are materialized, which the representation does not carry, and
    /// is a loss, as the children of an hbm.xml &lt;sql-query&gt; are.
    /// </summary>
    private void ReadNative(string sql, List<JavaToken> javaTokens, int call)
    {
        var close = Closing(javaTokens, call + 1);
        var mapping = javaTokens.Skip(call + 3).Take(Math.Max(0, close - call - 3))
            .FirstOrDefault(token => token.Kind == JavaTokenKind.String);

        var read = ReadNativeText(
            sql,
            mapping.Kind == JavaTokenKind.String ? mapping.Text : null,
            "The native query",
            facts =>
            {
                foreach (var (parameter, variable, isList) in BoundParameters(javaTokens, QueryObjectChains(javaTokens, call)))
                {
                    if (isList || (variable is not null && IsCollectionVariable(javaTokens, call, variable)))
                    {
                        facts[parameter] = facts.GetValueOrDefault(parameter) with { IsCollection = true };
                    }
                }
            });

        if (!read)
        {
            return;
        }

        var slice = ReadSlice(javaTokens, call);
        foreach (var reason in slice.Unread)
        {
            Report(ConversionRecordKind.Failure, reason, QueryFeature.Pagination);
        }

        if (slice.Unread.Count == 0)
        {
            queryBuilder.PaginateReadQuery(slice.Offset, slice.Limit);
        }
    }

    /// <summary>
    /// Native SQL - the text of a createNativeQuery or of a native named query - read by the
    /// shared T-SQL reader once the parameters are spelled as it takes them (decision 113):
    /// <c>?1</c> as <c>@p1</c>, carried as the positional parameter it is, <c>:name</c> as
    /// <c>@name</c>. A result set mapping says how the rows are materialized, which the
    /// representation does not carry, and is a loss, as the children of an hbm.xml
    /// &lt;sql-query&gt; are. <paramref name="bind"/> lets a unit of code mark the parameters
    /// it binds as lists; a definition binds nothing. <paramref name="what"/> names the query
    /// in the records. False where the text could not be read at all.
    /// </summary>
    private bool ReadNativeText(string sql, string? resultSetMapping, string what, Action<Dictionary<string, TransactSql.SqlParameterFacts>>? bind)
    {
        var channel = (Action<ConversionRecordKind, string, QueryFeature?>)((kind, reason, feature) => queryBuilder.Report(new ConversionRecord
        {
            Kind = kind,
            Framework = queryBuilder.Descriptor.Framework,
            Artifact = ConversionContentType.SqlQuery,
            Feature = feature,
            Reason = reason,
        }));

        if (resultSetMapping is not null)
        {
            channel(ConversionRecordKind.Loss,
                $"{what} names the result set mapping '{resultSetMapping}', which states how its rows are materialized and which the query representation does not carry; it was dropped and every target derives the row again.",
                QueryFeature.Projection);
        }

        if (TransactSql.SqlPlaceholders.FromHost(sql, out var facts, out var unread) is not { } text)
        {
            channel(ConversionRecordKind.Failure,
                $"{what} writes {unread}, so it could not be read; no artifact was generated.",
                QueryFeature.QueryParameter);
            return false;
        }

        bind?.Invoke(facts);

        new TransactSql.SqlQueryReader(queryBuilder, channel, declaredSourceDialect, facts, Limits).Read(text);
        return true;
    }

    /* ---- the definitions of named queries (decision 143) ------------------------------ */

    /// <summary>
    /// The named queries the classes of a Java unit define, nested classes included, in the
    /// order of the text, each read into a builder of its own. A text the reader cannot read,
    /// or one deeper than the cap, yields none and says nothing: the entity pass read the
    /// same text first and has reported it (decision 093).
    /// </summary>
    private IReadOnlyCollection<AbstractQueryBuilder> ReadDefinedQueries(string source)
    {
        JavaCompilationUnit unit;
        try
        {
            unit = JavaClassReader.Read(source, Limits);
        }
        catch (JavaSyntaxError)
        {
            return [];
        }
        catch (JavaInputTooDeep)
        {
            return [];
        }

        return Classes(unit.Classes)
            .SelectMany(cls => cls.Annotations)
            .SelectMany(JpaNamedQueryReader.FromAnnotation)
            .Select(ReadDefinition)
            .ToList();
    }

    private static IEnumerable<JavaClass> Classes(IReadOnlyList<JavaClass> classes)
    {
        foreach (var cls in classes)
        {
            yield return cls;

            foreach (var nested in Classes(cls.NestedClasses))
            {
                yield return nested;
            }
        }
    }

    /// <summary>
    /// The named queries of an orm.xml: the definitions on the root and inside every
    /// &lt;entity&gt;, in the order of the document. A document that is no orm.xml - an
    /// hbm.xml or a MyBatis mapper sent to a JPA source - yields none, and one that cannot
    /// be read yields none and says nothing (decision 093): the entity pass read the same
    /// unit first and has reported it.
    /// </summary>
    private IReadOnlyCollection<AbstractQueryBuilder> ReadOrmXml(string source)
    {
        if (string.IsNullOrWhiteSpace(source))
        {
            return [];
        }

        var root = XmlSource.Read(source).Root;
        if (root is null || root.Name.LocalName != "entity-mappings")
        {
            return [];
        }

        var filled = new List<AbstractQueryBuilder>();

        foreach (var element in root.Elements())
        {
            if (JpaNamedQueryReader.Defines(element))
            {
                filled.Add(ReadDefinition(JpaNamedQueryReader.FromElement(element)));
            }
            else if (element.Name.LocalName == "entity")
            {
                filled.AddRange(element.Elements().Where(JpaNamedQueryReader.Defines).Select(child => ReadDefinition(JpaNamedQueryReader.FromElement(child))));
            }
        }

        return filled;
    }

    /// <summary>
    /// One definition into a fresh builder, which carries the source's name of the query from
    /// the moment it exists (decision 081): the generated method is named after it and so are
    /// the records of this query. Every form requires the name, so a nameless definition is
    /// malformed input and refused rather than a query under the fixed name. The text goes
    /// where the text of the matching call goes - JPQL into this parser's reading, native SQL
    /// into the shared reader -, after what the definition states beside it has been answered.
    /// </summary>
    private AbstractQueryBuilder ReadDefinition(JpaNamedQueryFacts facts)
    {
        queryBuilder = queryBuilders();
        queryBuilder.QueryName = facts.Name;
        queryBuilder.QueryNameStated = !string.IsNullOrWhiteSpace(facts.Name);

        if (string.IsNullOrWhiteSpace(facts.Name))
        {
            Report(ConversionRecordKind.Failure,
                $"A {facts.Form} states the name of its query and this one carries none, so the query could not be translated.");
            return queryBuilder;
        }

        ReadDefinitionOptions(facts);

        if (string.IsNullOrWhiteSpace(facts.Text))
        {
            Report(ConversionRecordKind.Failure,
                $"The named query '{facts.Name}' states no query text, so there is nothing to read; no artifact was generated.");
        }
        else if (facts.Native)
        {
            ReadNativeText(facts.Text, facts.ResultSetMapping, $"The native query '{facts.Name}'", null);
        }
        else
        {
            ReadQuery(facts.Text);
        }

        return queryBuilder;
    }

    /// <summary>
    /// What a definition states beside its text, answered as the calls on a query object are
    /// (decisions 048 and 109): a hint by the implementation's vocabulary - one that changes
    /// the rows refuses the query, one that locks or materializes is a loss with its own
    /// reason, any other a loss as a hint the reading does not take -, a lock mode as a lock,
    /// and a child the orm.xml schema gives no named query as a loss by name; the text stands
    /// in its own &lt;query&gt; element, so a stray child cannot be a piece of it.
    /// </summary>
    private void ReadDefinitionOptions(JpaNamedQueryFacts facts)
    {
        foreach (var hint in facts.Hints)
        {
            var known = ImplementationHints.TryGetValue(hint.Key, out var byKey) ? byKey
                : ImplementationHints.TryGetValue(hint.Constant, out var byConstant) ? byConstant
                : (QueryObjectCall?)null;

            switch (known?.Kind)
            {
                case QueryObjectCallKind.ChangesRows:
                    Report(ConversionRecordKind.Failure,
                        $"The hint {hint.Spelled} of the named query '{facts.Name}' {known.Value.Effect}, which the query representation does not carry, and dropping it would change which rows the query returns; no artifact was generated.",
                        known.Value.Feature);
                    break;

                case QueryObjectCallKind.Locks:
                    Report(ConversionRecordKind.Loss,
                        $"The hint {hint.Spelled} of the named query '{facts.Name}' has the query lock the rows it reads, which changes what the query does with its rows rather than which rows they are; the query representation has no place for a lock, so it was dropped and every target reads the rows without one.");
                    break;

                case QueryObjectCallKind.MapsResult:
                    Report(ConversionRecordKind.Loss,
                        $"The hint {hint.Spelled} of the named query '{facts.Name}' states how its rows are materialized, which the query representation does not carry; it was dropped and every target derives the row again.",
                        QueryFeature.Projection);
                    break;

                default:
                    Report(ConversionRecordKind.Loss,
                        $"The hint {hint.Spelled} of the named query '{facts.Name}' is a hint the reading does not take; it was dropped, which changes nothing the query text says about its rows.");
                    break;
            }
        }

        if (facts.LockMode is { } lockMode)
        {
            Report(ConversionRecordKind.Loss,
                $"The named query '{facts.Name}' states the lock mode {lockMode}, which has the query lock the rows it reads, which changes what the query does with its rows rather than which rows they are; the query representation has no place for a lock, so it was dropped and every target reads the rows without one.");
        }

        foreach (var unread in facts.Unread)
        {
            Report(ConversionRecordKind.Loss,
                $"The named query '{facts.Name}' carries {unread}, which the reading does not take; it was dropped, and the text of the query is read as it stands.");
        }
    }

    /// <summary>
    /// The parameters setParameter and setParameterList bind on the query object of one call,
    /// each with the variable it binds and whether the call binds a list: the parameter as the
    /// respelled text names it - <c>p1</c> for the position 1, the name for a named one - and
    /// the variable a bare name passed as the value, null for any other value.
    /// </summary>
    private static IEnumerable<(string Parameter, string? Variable, bool IsList)> BoundParameters(
        List<JavaToken> javaTokens,
        IEnumerable<List<(string Method, int From, int To)>> chains)
    {
        foreach (var (method, start, end) in chains.SelectMany(chain => chain))
        {
            if (method is not ("setParameter" or "setParameterList") || end - start < 3
                || javaTokens[start + 1] is not { Kind: JavaTokenKind.Symbol, Text: "," })
            {
                continue;
            }

            var key = javaTokens[start];
            var parameter = key.Kind switch
            {
                JavaTokenKind.Number => $"p{key.Text}",
                JavaTokenKind.String => key.Text,
                _ => null,
            };

            if (parameter is not null)
            {
                var variable = end - start == 3 && javaTokens[start + 2] is { Kind: JavaTokenKind.Identifier } value ? value.Text : null;
                yield return (parameter, variable, method == "setParameterList");
            }
        }
    }

    /// <summary>
    /// Whether the variable is declared, before the call, as a collection or an array: a
    /// generic type of the collection interfaces and classes, or a type with brackets. The
    /// nearest declaration of the name decides, which is the parameter of the method around
    /// the call or a local of it.
    /// </summary>
    private static bool IsCollectionVariable(List<JavaToken> javaTokens, int call, string variable)
    {
        string[] collections = ["Collection", "List", "Set", "Iterable", "ArrayList", "LinkedList", "HashSet", "LinkedHashSet", "TreeSet", "SortedSet"];

        for (var i = call - 1; i > 0; i--)
        {
            if (javaTokens[i] is not { Kind: JavaTokenKind.Identifier } name || name.Text != variable)
            {
                continue;
            }

            var before = javaTokens[i - 1];
            if (before is { Kind: JavaTokenKind.Symbol, Text: "]" })
            {
                return true;
            }

            if (before is { Kind: JavaTokenKind.Symbol, Text: ">" })
            {
                var depth = 0;
                for (var j = i - 1; j > 0; j--)
                {
                    if (javaTokens[j] is { Kind: JavaTokenKind.Symbol, Text: ">" })
                    {
                        depth++;
                    }
                    else if (javaTokens[j] is { Kind: JavaTokenKind.Symbol, Text: "<" } && --depth == 0)
                    {
                        return javaTokens[j - 1] is { Kind: JavaTokenKind.Identifier } type && collections.Contains(type.Text);
                    }
                }

                return false;
            }

            if (before.Kind == JavaTokenKind.Identifier && before.Text is not ("return" or "new"))
            {
                return false;
            }
        }

        return false;
    }

    /// <summary>
    /// The slice of the query object into the scope of the query (decision 060), or the
    /// reason it cannot go there. A query emitted without its slice returns other rows, so
    /// what cannot be carried refuses the query (decision 070). Over a set operation the
    /// slice applies to the composed result, which the representation has no place for -
    /// the same refusal the SQL reader gives a trailing OFFSET - and the open scope here is
    /// the last operand, which would be a slice of something else. A slice in the text as
    /// well - HQL's limit, read by the dialect hook - makes two instructions in one scope,
    /// which the template refuses.
    /// </summary>
    private void ApplySlice(QueryObjectSlice slice, bool composed)
    {
        foreach (var reason in slice.Unread)
        {
            Report(ConversionRecordKind.Failure, reason, QueryFeature.Pagination);
        }

        if (slice.Unread.Count > 0 || (slice.Offset is null && slice.Limit is null))
        {
            return;
        }

        if (composed)
        {
            Report(ConversionRecordKind.Failure,
                "The slice set on the query object (setFirstResult, setMaxResults) applies to the result of the set operation, which the query representation cannot carry, and dropping it would change which rows the query returns; no artifact was generated.",
                QueryFeature.Pagination);
            return;
        }

        if (lastBody is { } body)
        {
            RefuseADroppedKeyUnderTheSlice(body, "setFirstResult or setMaxResults on the query object");
        }

        queryBuilder.Paginate(slice.Offset, slice.Limit);
    }

    /// <summary>
    /// The JPQL a createQuery or createSelectionQuery call of a Java unit is handed: the
    /// string literal, whether a plain one or a text block (decision 109). A query composed
    /// at run time - concatenation, a variable - is null: the same case the Dapper parser
    /// reports for SQL that is not a literal (decision 026), an incompleteness of that query
    /// and nothing to read.
    /// </summary>
    private static string? LiteralOf(List<JavaToken> javaTokens, int call)
        => javaTokens[call + 2].Kind == JavaTokenKind.String
            && !(javaTokens[call + 3] is { Kind: JavaTokenKind.Symbol, Text: "+" })
                ? javaTokens[call + 2].Text
                : null;

    /// <summary>
    /// The slice a Java unit sets on the query object of one call: the offset and the limit,
    /// each a row count (decision 085), and the reasons a slice the code sets cannot be read.
    /// </summary>
    private sealed record QueryObjectSlice(RowCount? Offset, RowCount? Limit, List<string> Unread);

    /// <summary>
    /// The inverse of what the JPA builder writes (decision 060): setFirstResult and
    /// setMaxResults chained onto the call, read in the offset-then-limit normal form whatever
    /// order the code calls them in - they are setters of the query object, not steps of a
    /// chain as Skip and Take are, so the last call of each is the one the query runs with.
    /// The argument is a non-negative integer literal or a value from the enclosing scope,
    /// the parameter of the same name, as the LINQ reader takes Skip and Take (decision 085);
    /// anything else is a value computed at run time.
    ///
    /// The reading follows the expression and not the variable: a query object kept in one
    /// and sliced in another statement may be sliced on a condition, so that slice is named
    /// and refused rather than read. A query object handed to another method, or returned,
    /// leaves the unit, and what is done with it there is not in the text.
    /// </summary>
    private static QueryObjectSlice ReadSlice(List<JavaToken> javaTokens, int call)
    {
        var chain = Chain(javaTokens, Closing(javaTokens, call + 1) + 1, out var end);
        RowCount? offset = null, limit = null;
        var unread = new List<string>();

        foreach (var setter in (string[])["setFirstResult", "setMaxResults"])
        {
            var last = chain.FindLast(c => c.Method == setter);
            if (last.Method is null)
            {
                continue;
            }

            if (RowCountOf(javaTokens, last.From, last.To) is not { } count)
            {
                unread.Add($"The argument of {setter}() on the query object is neither a non-negative integer literal nor a value from the enclosing scope, and a pagination the artifact does not carry would change which rows the query returns; no artifact was generated.");
            }
            else if (setter == "setFirstResult")
            {
                offset = count;
            }
            else
            {
                limit = count;
            }
        }

        if (AssignedVariable(javaTokens, call) is { } variable && SlicedLater(javaTokens, end, variable) is { } setterLater)
        {
            unread.Add($"The query object kept in the variable '{variable}' gets {setterLater}() in another statement, which the reading does not follow - the call there may run on a condition -, and a pagination the artifact does not carry would change which rows the query returns; no artifact was generated.");
        }

        return new QueryObjectSlice(offset, limit, unread);
    }

    /// <summary>
    /// The calls chained onto an expression from <paramref name="at"/> on: every
    /// <c>.name(arguments)</c> in a row, with the token range of its arguments, up to the
    /// first token that continues no chain; <paramref name="end"/> is that token.
    /// </summary>
    private static List<(string Method, int From, int To)> Chain(List<JavaToken> javaTokens, int at, out int end)
    {
        var chain = new List<(string Method, int From, int To)>();

        end = Math.Min(at, javaTokens.Count - 1);
        while (javaTokens[end] is { Kind: JavaTokenKind.Symbol, Text: "." }
            && javaTokens[end + 1] is { Kind: JavaTokenKind.Identifier } method
            && javaTokens[end + 2] is { Kind: JavaTokenKind.Symbol, Text: "(" })
        {
            var close = Closing(javaTokens, end + 2);
            chain.Add((method.Text, end + 3, close));
            end = Math.Min(close + 1, javaTokens.Count - 1);
        }

        return chain;
    }

    /// <summary>The parenthesis that closes the one at <paramref name="open"/>, or the end marker of an unbalanced text.</summary>
    private static int Closing(List<JavaToken> javaTokens, int open)
    {
        var depth = 0;
        for (var i = open; i < javaTokens.Count; i++)
        {
            if (javaTokens[i] is { Kind: JavaTokenKind.Symbol, Text: "(" })
            {
                depth++;
            }
            else if (javaTokens[i] is { Kind: JavaTokenKind.Symbol, Text: ")" } && --depth == 0)
            {
                return i;
            }
        }

        return javaTokens.Count - 1;
    }

    /// <summary>
    /// The argument between <paramref name="from"/> and <paramref name="to"/> as a row count:
    /// a decimal literal - Java reads a leading zero as octal, and a count is not written
    /// so - or a bare name, which is a value from the enclosing scope; null for anything else.
    /// </summary>
    private static RowCount? RowCountOf(List<JavaToken> javaTokens, int from, int to)
    {
        if (to - from != 1)
        {
            return null;
        }

        var argument = javaTokens[from];

        if (argument.Kind == JavaTokenKind.Number
            && (argument.Text == "0" || argument.Text[0] is >= '1' and <= '9')
            && argument.Text.All(c => char.IsAsciiDigit(c) || c == '_')
            && long.TryParse(argument.Text.Replace("_", string.Empty), out var value))
        {
            return RowCount.Literal(value);
        }

        if (argument.Kind == JavaTokenKind.Identifier && argument.Text is not ("this" or "super" or "null" or "true" or "false"))
        {
            return RowCount.Bound(QueryParameter.Named(argument.Text));
        }

        return null;
    }

    /// <summary>
    /// The variable the statement around a call assigns its expression to, found by walking
    /// back to the start of the statement at the depth of the call; null where the call is an
    /// argument of another call, or the statement assigns nothing.
    /// </summary>
    private static string? AssignedVariable(List<JavaToken> javaTokens, int call)
    {
        var depth = 0;
        for (var i = call - 1; i > 0; i--)
        {
            if (javaTokens[i].Kind != JavaTokenKind.Symbol)
            {
                continue;
            }

            switch (javaTokens[i].Text)
            {
                case ")" or "]":
                    depth++;
                    break;

                case "(" or "[":
                    if (depth == 0)
                    {
                        return null;
                    }

                    depth--;
                    break;

                case ";" or "{" or "}" or "->" when depth == 0:
                    return null;

                // The lexer spells == and the compound assignments as two symbols; an
                // assignment is the = with neither half of such a pair beside it.
                case "=" when depth == 0:
                    return javaTokens[i + 1] is not { Kind: JavaTokenKind.Symbol, Text: "=" }
                           && javaTokens[i - 1] is { Kind: JavaTokenKind.Identifier } assigned
                        ? assigned.Text
                        : null;
            }
        }

        return null;
    }

    /// <summary>The setter of a slice the rest of the enclosing block calls on <paramref name="variable"/>, or null.</summary>
    private static string? SlicedLater(List<JavaToken> javaTokens, int from, string variable)
        => CallsLater(javaTokens, from, variable)
            .SelectMany(chain => chain)
            .Select(call => call.Method)
            .FirstOrDefault(method => method is "setFirstResult" or "setMaxResults");

    /// <summary>
    /// The calls the rest of the enclosing block chains onto <paramref name="variable"/>, one
    /// chain for every place the variable stands. The search ends with the block, or where the
    /// variable is assigned again: after that, the calls on it belong to another query object.
    /// </summary>
    private static List<List<(string Method, int From, int To)>> CallsLater(List<JavaToken> javaTokens, int from, string variable)
    {
        var later = new List<List<(string Method, int From, int To)>>();
        var depth = 0;

        for (var i = from; i + 1 < javaTokens.Count; i++)
        {
            var token = javaTokens[i];

            if (token is { Kind: JavaTokenKind.Symbol, Text: "{" })
            {
                depth++;
            }
            else if (token is { Kind: JavaTokenKind.Symbol, Text: "}" } && --depth < 0)
            {
                break;
            }
            else if (token.Kind == JavaTokenKind.Identifier
                && token.Text == variable
                && javaTokens[i - 1] is not { Kind: JavaTokenKind.Symbol, Text: "." })
            {
                if (javaTokens[i + 1] is { Kind: JavaTokenKind.Symbol, Text: "=" }
                    && javaTokens[i + 2] is not { Kind: JavaTokenKind.Symbol, Text: "=" })
                {
                    break;
                }

                if (Chain(javaTokens, i + 1, out _) is { Count: > 0 } chain)
                {
                    later.Add(chain);
                }
            }
        }

        return later;
    }

    /// <summary>What a call on the query object states, which decides what the reading makes of it.</summary>
    protected enum QueryObjectCallKind
    {
        /// <summary>Binds the value of a parameter, or hands over the same query object as another type: nothing the artifact would lose.</summary>
        Binds,

        /// <summary>Sets the slice, which <see cref="ReadSlice"/> reads.</summary>
        Slices,

        /// <summary>Runs the query as it stands; what follows it is a call on the result.</summary>
        Runs,

        /// <summary>Passes a hint, answered by its key.</summary>
        Hints,

        /// <summary>
        /// Passes a hint to the database in the words of its dialect, answered by its text: the
        /// limit of recursion is read (decision 139), any other hint is a loss.
        /// </summary>
        HintsDatabase,

        /// <summary>Locks the rows the query reads: a loss with a reason of its own.</summary>
        Locks,

        /// <summary>Says how the rows are materialized, which every target derives again: a loss.</summary>
        MapsResult,

        /// <summary>Changes which rows the query returns, which the representation does not carry: a refusal (decision 070).</summary>
        ChangesRows,
    }

    /// <summary>
    /// What one call on the query object, or one hint, states: its kind; for a call that
    /// changes the rows, what it does to them, spelled to follow the call's name, and the
    /// feature it touches; and whether the call hands back something other than the query
    /// object, so that the calls after it are calls on that.
    /// </summary>
    protected readonly record struct QueryObjectCall(QueryObjectCallKind Kind, string? Effect = null, QueryFeature? Feature = null, bool Leaves = false);

    private static readonly IReadOnlyDictionary<string, QueryObjectCall> NoCalls = new Dictionary<string, QueryObjectCall>();

    /// <summary>
    /// The calls the specification gives the query object (Jakarta Persistence 3.2, Query
    /// and TypedQuery), other than its getters: a getter reads a value off the object and
    /// says nothing, and what follows it is a call on that value. Every other setter - the
    /// flush mode, the timeout, the cache modes - says how the query runs and falls to the
    /// loss every call the reading does not know is.
    /// </summary>
    private static readonly Dictionary<string, QueryObjectCall> SpecificationCalls = new(StringComparer.Ordinal)
    {
        ["setParameter"] = new(QueryObjectCallKind.Binds),
        ["unwrap"] = new(QueryObjectCallKind.Binds),
        ["setFirstResult"] = new(QueryObjectCallKind.Slices),
        ["setMaxResults"] = new(QueryObjectCallKind.Slices),
        ["setHint"] = new(QueryObjectCallKind.Hints),
        ["setLockMode"] = new(QueryObjectCallKind.Locks),
        ["getResultList"] = new(QueryObjectCallKind.Runs, Leaves: true),
        ["getResultStream"] = new(QueryObjectCallKind.Runs, Leaves: true),
        ["getSingleResult"] = new(QueryObjectCallKind.Runs, Leaves: true),
        ["getSingleResultOrNull"] = new(QueryObjectCallKind.Runs, Leaves: true),
        ["executeUpdate"] = new(QueryObjectCallKind.Runs, Leaves: true),
    };

    /// <summary>
    /// The calls the implementation adds to the query object, by name - what its API adds to
    /// the object, as <see cref="TryReadDialectClause"/> is what its dialect adds to the text.
    /// None for the specification alone; a call named here wins over the specification's.
    /// </summary>
    protected virtual IReadOnlyDictionary<string, QueryObjectCall> ImplementationCalls => NoCalls;

    /// <summary>
    /// The hints the implementation reads that do more than tune how the query runs, by key
    /// and by the name of the constant that spells the key. A hint not named here is a loss:
    /// the implementation either runs the query differently under it or ignores it.
    /// </summary>
    protected virtual IReadOnlyDictionary<string, QueryObjectCall> ImplementationHints => NoCalls;

    /// <summary>
    /// What the code calls on the query object of one call (decisions 048 and 109), on the
    /// call itself and on the variable that keeps the object, beside the slice
    /// <see cref="ReadSlice"/> reads and the bindings the native reading takes: each call is
    /// answered by what it states (<see cref="QueryObjectCallKind"/>), and none passes in
    /// silence. A call that runs the query - or a terminal such as getSingleResult, which
    /// runs it as it stands and leaves the rest to the caller, whom the generated method
    /// hands the query object - says nothing the artifact would lose. A call made in a later
    /// statement may run only on a condition, which changes nothing here: a loss is a loss
    /// either way, and a call that changes the rows is refused either way, as the slice is.
    /// </summary>
    private void ReadQueryObject(List<JavaToken> javaTokens, int call, string method)
    {
        var mapped = new List<string>();

        foreach (var (name, from, to) in QueryObjectChains(javaTokens, call).SelectMany(chain => chain))
        {
            var spelled = $"{name}()";
            var known = KnownCall(name);

            if (known is { Kind: QueryObjectCallKind.Hints })
            {
                var key = HintKey(javaTokens, from, to);
                spelled = $"setHint({key.Spelled})";
                known = ImplementationHints.TryGetValue(key.Text, out var hint) || ImplementationHints.TryGetValue(key.Constant, out hint)
                    ? hint
                    : null;

                if (known is null)
                {
                    Report(ConversionRecordKind.Loss,
                        $"{spelled} on the query object of {method} is a hint the reading does not take; it was dropped, which changes nothing the query text says about its rows.");
                    continue;
                }
            }

            switch (known?.Kind)
            {
                case QueryObjectCallKind.Binds or QueryObjectCallKind.Slices or QueryObjectCallKind.Runs:
                    break;

                case QueryObjectCallKind.HintsDatabase:
                    ReadDatabaseHint(javaTokens, from, to, name, method);
                    break;

                case QueryObjectCallKind.Locks:
                    Report(ConversionRecordKind.Loss,
                        $"{spelled} on the query object of {method} has the query lock the rows it reads, which changes what the query does with its rows rather than which rows they are; the query representation has no place for a lock, so it was dropped and every target reads the rows without one.");
                    break;

                case QueryObjectCallKind.MapsResult:
                    mapped.Add(spelled);
                    break;

                case QueryObjectCallKind.ChangesRows:
                    Report(ConversionRecordKind.Failure,
                        $"{spelled} on the query object of {method} {known.Value.Effect}, which the query representation does not carry, and dropping it would change which rows the query returns; no artifact was generated.",
                        known.Value.Feature);
                    break;

                default:
                    Report(ConversionRecordKind.Loss,
                        $"{spelled} on the query object of {method} is a call the reading does not know; it was dropped, which changes nothing the query text says about its rows.");
                    break;
            }
        }

        if (mapped.Count > 0)
        {
            Report(ConversionRecordKind.Loss,
                $"The code declares how the rows of the {method} query are materialized ({string.Join(", ", mapped)}), which the query representation does not carry; it was dropped and every target derives the row again.",
                QueryFeature.Projection);
        }
    }

    /// <summary>
    /// A hint to the database between <paramref name="from"/> and <paramref name="to"/>
    /// (decision 139). <c>MAXRECURSION n</c> as a string literal is the limit of recursion,
    /// which the implementation closes the SQL with as T-SQL's <c>OPTION (MAXRECURSION n)</c>
    /// does - on the query in its language and on a native one alike, as measured - and which
    /// decides whether the query finishes, so it is read as the T-SQL reader reads the
    /// clause, out of a list of hints the literal may hold as much as alone, since the
    /// implementation writes the literal into the clause as it stands. Any other hint tunes
    /// how the database runs the query and is a loss, as the T-SQL reader's other hints are;
    /// an argument that is no string literal is one the reading cannot tell apart from a
    /// limit, and its record says so.
    /// </summary>
    private void ReadDatabaseHint(List<JavaToken> javaTokens, int from, int to, string name, string method)
    {
        var spelled = string.Concat(javaTokens[from..to].Select(token => token.Kind == JavaTokenKind.String ? $"\"{token.Text}\"" : token.Text));
        if (to - from != 1 || javaTokens[from] is not { Kind: JavaTokenKind.String } literal)
        {
            Report(ConversionRecordKind.Loss,
                $"{name}({spelled}) on the query object of {method} is a hint to the database whose argument is no string literal, so the reading cannot tell what it says; it was dropped, and where it limited recursion, a recursive query runs under the database's default limit.");
            return;
        }

        var dropped = new List<string>();
        foreach (var hint in literal.Text.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            if (System.Text.RegularExpressions.Regex.Match(hint, @"^MAXRECURSION\s+(\d+)$", System.Text.RegularExpressions.RegexOptions.IgnoreCase) is { Success: true } match
                && int.TryParse(match.Groups[1].Value, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var maximum))
            {
                queryBuilder.LimitRecursion(maximum);
                continue;
            }

            dropped.Add(hint);
        }

        if (dropped.Count > 0)
        {
            Report(ConversionRecordKind.Loss,
                $"{name}(\"{string.Join(", ", dropped)}\") on the query object of {method} is a hint to the database the reading does not take; it was dropped, which changes nothing the query text says about its rows.");
        }
    }

    /// <summary>A call by its name: the implementation's first, then the specification's; null for one neither names.</summary>
    private QueryObjectCall? KnownCall(string name)
        => ImplementationCalls.TryGetValue(name, out var call) || SpecificationCalls.TryGetValue(name, out call) ? call : null;

    /// <summary>
    /// The calls made on the query object of one call: those chained onto the call, and -
    /// where the statement keeps the object in a variable - those chained onto the variable
    /// in the rest of the block (<see cref="CallsLater"/>). A chain is cut where a call hands
    /// back something else: after a call that runs the query, the calls are on its result,
    /// and after a getter on the value it read, which the reading follows no further than the
    /// rows. A statement whose chain is cut so keeps the result in its variable, not the
    /// query object, and the variable is not followed.
    /// </summary>
    private List<List<(string Method, int From, int To)>> QueryObjectChains(List<JavaToken> javaTokens, int call)
    {
        var chains = new List<List<(string Method, int From, int To)>>
        {
            OnQueryObject(Chain(javaTokens, Closing(javaTokens, call + 1) + 1, out var end), out var leaves),
        };

        if (!leaves && AssignedVariable(javaTokens, call) is { } variable)
        {
            chains.AddRange(CallsLater(javaTokens, end, variable).Select(chain => OnQueryObject(chain, out _)));
        }

        return chains;
    }

    /// <summary>The calls of a chain up to the one that hands back something other than the query object, that one included unless it is a getter the reading does not know.</summary>
    private List<(string Method, int From, int To)> OnQueryObject(List<(string Method, int From, int To)> chain, out bool leaves)
    {
        for (var i = 0; i < chain.Count; i++)
        {
            var known = KnownCall(chain[i].Method);

            if (known is { Leaves: true } || (known is null && IsGetter(chain[i].Method)))
            {
                leaves = true;
                return chain[..(known is null ? i : i + 1)];
            }
        }

        leaves = false;
        return chain;
    }

    /// <summary>A JavaBeans getter, getX or isX: it reads a value off the object.</summary>
    private static bool IsGetter(string name)
        => (name.Length > 3 && name.StartsWith("get", StringComparison.Ordinal) && char.IsUpper(name[3]))
            || (name.Length > 2 && name.StartsWith("is", StringComparison.Ordinal) && char.IsUpper(name[2]));

    /// <summary>
    /// The key of a setHint call between <paramref name="from"/> and <paramref name="to"/>:
    /// the text of a string literal, or the name of the constant that spells it - the last
    /// name of <c>QueryHints.JDBC_MAX_ROWS</c> -, with the key as the code wrote it.
    /// </summary>
    private static (string Text, string Constant, string Spelled) HintKey(List<JavaToken> javaTokens, int from, int to)
    {
        var end = from;
        while (end < to && javaTokens[end] is not { Kind: JavaTokenKind.Symbol, Text: "," })
        {
            end++;
        }

        var key = javaTokens[from..end];
        var spelled = string.Concat(key.Select(token => token.Kind == JavaTokenKind.String ? $"\"{token.Text}\"" : token.Text));

        return key switch
        {
            [{ Kind: JavaTokenKind.String } literal] => (literal.Text, string.Empty, spelled),
            [.., { Kind: JavaTokenKind.Identifier } last] => (string.Empty, last.Text, spelled),
            _ => (string.Empty, string.Empty, spelled),
        };
    }

    /// <summary>
    /// The places where a Java unit hands a query over (decisions 109 and 111): the offset in
    /// the source of every call <see cref="Parse"/> reads a query of, found by the same
    /// search. The entity pass of the wrapper asks it which classes hold the code around
    /// queries rather than an entity, and the answer has to be the one the query pass acts on.
    /// A text the lexer cannot read has none.
    /// </summary>
    public static IReadOnlyList<int> FindHandovers(string source)
    {
        var javaTokens = Calls(source, out var calls);
        return [.. calls.Select(i => javaTokens[i].Offset)];
    }

    /// <summary>
    /// The name of the innermost method or constructor whose body holds the token at
    /// <paramref name="index"/>, or null where it stands in none - a field initializer, an
    /// initializer block (decision 258). A body is a brace that follows the parameter list of
    /// a declaration, past a throws clause: a name, its parameters in parentheses, and before
    /// the name no new, no dot and no word of a statement that takes parentheses.
    /// </summary>
    private static string? EnclosingMethod(List<JavaToken> javaTokens, int index)
    {
        var open = new Stack<string?>();

        for (var i = 0; i < index; i++)
        {
            if (javaTokens[i] is not { Kind: JavaTokenKind.Symbol } symbol)
            {
                continue;
            }

            if (symbol.Text == "{")
            {
                open.Push(DeclaredBy(javaTokens, i));
            }
            else if (symbol.Text == "}" && open.Count > 0)
            {
                open.Pop();
            }
        }

        return open.FirstOrDefault(name => name is not null);

        static string? DeclaredBy(List<JavaToken> tokens, int brace)
        {
            var k = brace - 1;

            // A throws clause stands between the parameters and the body: names, dots and
            // commas back to the word throws. Without the word nothing is skipped.
            var clause = k;
            while (clause >= 0 && (tokens[clause] is { Kind: JavaTokenKind.Symbol, Text: "," or "." }
                                   || tokens[clause].Kind == JavaTokenKind.Identifier && tokens[clause].Text != "throws"))
            {
                clause--;
            }

            if (clause >= 0 && tokens[clause] is { Kind: JavaTokenKind.Identifier, Text: "throws" })
            {
                k = clause - 1;
            }

            if (k < 0 || tokens[k] is not { Kind: JavaTokenKind.Symbol, Text: ")" })
            {
                return null;
            }

            var depth = 0;
            for (; k >= 0; k--)
            {
                if (tokens[k] is { Kind: JavaTokenKind.Symbol, Text: ")" })
                {
                    depth++;
                }
                else if (tokens[k] is { Kind: JavaTokenKind.Symbol, Text: "(" } && --depth == 0)
                {
                    break;
                }
            }

            if (k < 1 || tokens[k - 1] is not { Kind: JavaTokenKind.Identifier } name
                || name.Text is "if" or "for" or "while" or "switch" or "catch" or "synchronized" or "try" or "return" or "throw" or "assert"
                || k >= 2 && tokens[k - 2] is { Kind: JavaTokenKind.Identifier, Text: "new" or "record" } or { Kind: JavaTokenKind.Symbol, Text: "." or "->" or "@" })
            {
                return null;
            }

            return name.Text;
        }
    }

    /// <summary>
    /// The tokens of the unit and the index of every createQuery or createSelectionQuery
    /// called with an argument list, in the order of the text - and since decision 113 every
    /// createNativeQuery and createNamedQuery, the two other ways the specification hands a
    /// query over -; none where the lexer cannot read the text.
    /// </summary>
    private static List<JavaToken> Calls(string source, out List<int> calls)
    {
        calls = [];

        List<JavaToken> javaTokens;
        try
        {
            javaTokens = JavaLexer.Lex(source);
        }
        catch (JavaSyntaxError)
        {
            return [];
        }

        for (var i = 0; i + 2 < javaTokens.Count; i++)
        {
            if (javaTokens[i].Kind == JavaTokenKind.Identifier
                && javaTokens[i].Text is "createQuery" or "createSelectionQuery" or "createNativeQuery" or "createNamedQuery"
                && javaTokens[i + 1] is { Kind: JavaTokenKind.Symbol, Text: "(" })
            {
                calls.Add(i);
            }
        }

        return javaTokens;
    }

    /* ---- lexer ---------------------------------------------------------------------- */

    private static List<Token> Lex(string source)
    {
        var read = new List<Token>();
        int line = 1, column = 1, i = 0;

        while (i < source.Length)
        {
            char c = source[i];

            if (c == '\n')
            {
                line++;
                column = 1;
                i++;
                continue;
            }

            if (char.IsWhiteSpace(c))
            {
                column++;
                i++;
                continue;
            }

            int startLine = line, startColumn = column;

            if (c == '\'')
            {
                var text = new StringBuilder();
                i++;
                column++;
                while (true)
                {
                    if (i >= source.Length)
                    {
                        throw new JpqlParseError(startLine, startColumn, "unterminated string literal");
                    }

                    if (source[i] == '\'')
                    {
                        if (i + 1 < source.Length && source[i + 1] == '\'')
                        {
                            text.Append('\'');
                            i += 2;
                            column += 2;
                            continue;
                        }

                        i++;
                        column++;
                        break;
                    }

                    if (source[i] == '\n')
                    {
                        line++;
                        column = 1;
                    }
                    else
                    {
                        column++;
                    }

                    text.Append(source[i]);
                    i++;
                }

                read.Add(new Token(TokenKind.String, text.ToString(), startLine, startColumn));
                continue;
            }

            if (char.IsAsciiDigit(c))
            {
                int start = i;
                while (i < source.Length && char.IsAsciiDigit(source[i]))
                {
                    i++;
                    column++;
                }

                if (i + 1 < source.Length && source[i] == '.' && char.IsAsciiDigit(source[i + 1]))
                {
                    i++;
                    column++;
                    while (i < source.Length && char.IsAsciiDigit(source[i]))
                    {
                        i++;
                        column++;
                    }
                }

                var exponent = Exponent(source, i);
                i += exponent;
                column += exponent;

                read.Add(new Token(TokenKind.Number, source[start..i], startLine, startColumn));
                continue;
            }

            if (char.IsLetter(c) || c == '_')
            {
                int start = i;
                while (i < source.Length && (char.IsLetterOrDigit(source[i]) || source[i] == '_'))
                {
                    i++;
                    column++;
                }

                read.Add(new Token(TokenKind.Identifier, source[start..i], startLine, startColumn));
                continue;
            }

            if (c == ':' || c == '?')
            {
                int start = i;
                i++;
                column++;
                while (i < source.Length && (char.IsLetterOrDigit(source[i]) || source[i] == '_'))
                {
                    i++;
                    column++;
                }

                read.Add(new Token(TokenKind.Parameter, source[start..i], startLine, startColumn));
                continue;
            }

            if (i + 1 < source.Length && source.Substring(i, 2) is ("<>" or "<=" or ">=" or "!=" or "||") and var pair)
            {
                read.Add(new Token(TokenKind.Symbol, pair, startLine, startColumn));
                i += 2;
                column += 2;
                continue;
            }

            // The arithmetic operators and the concatenation of Jakarta Persistence 3.2
            // entered with decision 107.
            if (c is '(' or ')' or ',' or '.' or '*' or '=' or '<' or '>' or '-' or '{' or '}' or '+' or '/' or '%')
            {
                read.Add(new Token(TokenKind.Symbol, c.ToString(), startLine, startColumn));
                i++;
                column++;
                continue;
            }

            throw new JpqlParseError(startLine, startColumn, $"unexpected character '{c}'");
        }

        read.Add(new Token(TokenKind.End, string.Empty, line, column));
        return read;
    }

    /// <summary>
    /// The lexer's own tokens as the shared nesting guard reads them - text and position, and
    /// nothing else, because that is all a token type has in common across five languages
    /// (decision 092). Lazy on purpose: the guard stops at the first token past the cap.
    /// </summary>
    private static IEnumerable<SourceToken> Tracked(IEnumerable<Token> read)
        => read.Select(token => new SourceToken(token.Text, token.Line, token.Column));

    /* ---- token helpers -------------------------------------------------------------- */

    protected Token Current => tokens[position];

    protected Token Next => tokens[Math.Min(position + 1, tokens.Count - 1)];

    /// <summary>The token n places ahead, clamped to the end marker.</summary>
    protected Token Ahead(int n) => tokens[Math.Min(position + n, tokens.Count - 1)];

    protected void Advance() => position++;

    protected bool AtKeyword(string keyword)
        => Current.Kind == TokenKind.Identifier && string.Equals(Current.Text, keyword, StringComparison.OrdinalIgnoreCase);

    protected bool TryConsumeKeyword(string keyword)
    {
        if (!AtKeyword(keyword))
        {
            return false;
        }

        Advance();
        return true;
    }

    protected void ConsumeKeyword(string keyword)
    {
        if (!TryConsumeKeyword(keyword))
        {
            throw Error($"expected '{keyword}'");
        }
    }

    protected bool AtSymbol(string symbol) => Current.Kind == TokenKind.Symbol && Current.Text == symbol;

    protected bool TryConsumeSymbol(string symbol)
    {
        if (!AtSymbol(symbol))
        {
            return false;
        }

        Advance();
        return true;
    }

    protected void ConsumeSymbol(string symbol)
    {
        if (!TryConsumeSymbol(symbol))
        {
            throw Error($"expected '{symbol}'");
        }
    }

    /// <summary>A non-negative integer literal in a position that needs one - a limit, an offset.</summary>
    protected long ConsumeInteger()
    {
        if (Current.Kind != TokenKind.Number || !long.TryParse(Current.Text, out var value))
        {
            throw Error("expected an integer");
        }

        Advance();
        return value;
    }

    /// <summary>
    /// A row count in a position that needs one: the number the query states, or the
    /// parameter it leaves to the caller (decision 085). JPQL itself has no clause that
    /// takes a row count - the slice is setFirstResult and setMaxResults on the query object
    /// (decision 060) - so the only caller is the dialect hook of a profile whose language
    /// does have one, which is HQL's limit, offset and fetch (decision 076).
    /// </summary>
    protected RowCount ConsumeRowCount()
    {
        if (Current.Kind != TokenKind.Parameter)
        {
            return RowCount.Literal(ConsumeInteger());
        }

        // Built before the token is consumed, so that it points at the parameter rather than
        // at whatever follows it.
        var malformed = Error("expected a parameter naming a name or an ordinal");

        return ReadParameter() is { } parameter ? RowCount.Bound(parameter) : throw malformed;
    }

    protected JpqlParseError Error(string message) => new(
        Current.Line,
        Current.Column,
        Current.Kind == TokenKind.End ? $"{message}, found the end of the query" : $"{message}, found '{Current.Text}'");

    /* ---- clauses -------------------------------------------------------------------- */

    /// <summary>
    /// Whether the dialect reads an operand of a set operation in parentheses. A fact of the
    /// implementation, measured by the Java suite's SetOperationChainClaimsTest of each:
    /// Hibernate 7.4.5 reads one on either side, around one query or around a set operation,
    /// and EclipseLink 5.0.0 refuses one anywhere - the same fact the builder writes by
    /// (<see cref="JpaImplementationProfile.RefusesParenthesizedSetOperands"/>). The base reads
    /// none, so a parenthesis where a query begins is refused by name.
    /// </summary>
    protected virtual bool ReadsParenthesizedSetOperands => false;

    /// <summary>
    /// One query expression into the scope the caller opened: a query, or a chain of operands
    /// under set operators, folded from the left as both implementations read a bare chain
    /// (<see cref="AbstractJpaQueryBuilder"/>, the same measurement). The last operand's
    /// scope is left open for the caller to close, which completes the last operation. True
    /// where the expression is a set operation, in parentheses or not.
    /// </summary>
    private bool ParseSetChain()
    {
        var composed = ParseSetOperand(rightSide: false);

        while (TryParseSetOperator() is { } operation)
        {
            composed = true;
            queryBuilder.Pop();
            queryBuilder.SetOperation(operation);
            queryBuilder.Push();
            ParseSetOperand(rightSide: true);
        }

        return composed;
    }

    /// <summary>
    /// One operand of a set operation: a query body, or a query expression in parentheses -
    /// the grouping the builder writes for a nested right operand and Hibernate reads
    /// (hibernate/SetOperationChainClaimsTest). On the left the parentheses group what the
    /// fold from the left groups anyway, so the expression is read into the scope that is
    /// open. On the right it gets a scope of its own, as in the SQL reader, so that an
    /// operation inside it closes at a deeper mark and cannot complete the outer one early;
    /// a single query there is wrapped twice, which every reader of a body unwraps.
    ///
    /// What stands after the closing parenthesis belongs to what the parentheses enclose
    /// (the same test): after one query it is that query's own ordering and slice, and after
    /// a set operation it applies to the composed rows, for which the representation has no
    /// place - the ordering is a loss and the slice refuses the query, as the SQL reader
    /// answers the same clauses (decisions 053 and 060).
    /// </summary>
    private bool ParseSetOperand(bool rightSide)
    {
        if (!AtSymbol("("))
        {
            ParseQueryBody();
            return false;
        }

        if (!ReadsParenthesizedSetOperands)
        {
            throw Error($"a parenthesized operand of a set operation, which {Framework} does not read");
        }

        Advance();

        if (rightSide)
        {
            queryBuilder.Push();
        }

        var composed = ParseSetChain();
        ConsumeSymbol(")");

        if (!composed)
        {
            var enclosed = lastBody!;
            ReadOrderingAndSlice(enclosed);
            lastBody = enclosed;
        }
        else
        {
            ReadClausesOverASetOperation();
        }

        if (rightSide)
        {
            queryBuilder.Pop();
        }

        return composed;
    }

    /// <summary>
    /// An ordering and a slice after the parentheses of a set operation. The keys of the
    /// ordering are skipped rather than read - they name the columns of the composed rows,
    /// which no scope of the reader holds - and the slice is read into a scope that is thrown
    /// away, because the scope that is open is the last operand's.
    /// </summary>
    private void ReadClausesOverASetOperation()
    {
        if (TryConsumeKeyword("order"))
        {
            ConsumeKeyword("by");

            var depth = 0;
            while (Current.Kind != TokenKind.End
                   && (depth > 0 || !(AtSymbol(")") || IsSetOperator(Current) || AtKeyword("limit") || AtKeyword("offset") || AtKeyword("fetch"))))
            {
                depth += AtSymbol("(") ? 1 : AtSymbol(")") ? -1 : 0;
                Advance();
            }

            Report(ConversionRecordKind.Loss,
                "An order by over a parenthesized set operation has no place in the query representation; it was dropped.",
                QueryFeature.Ordering);
        }

        queryBuilder.Push();
        var sliced = false;
        while (TryReadDialectClause())
        {
            sliced = true;
        }

        queryBuilder.PopOperand();

        if (sliced)
        {
            Report(ConversionRecordKind.Failure,
                "A slice over a parenthesized set operation cannot be carried, and dropping it would change which rows the query returns; no artifact was generated.",
                QueryFeature.Pagination);
        }
    }

    private SetOperationType? TryParseSetOperator()
    {
        if (TryConsumeKeyword("union"))
        {
            return TryConsumeKeyword("all") ? SetOperationType.UnionAll : SetOperationType.Union;
        }

        if (TryConsumeKeyword("intersect"))
        {
            if (TryConsumeKeyword("all"))
            {
                Report(ConversionRecordKind.Failure,
                    "INTERSECT ALL has no form in the query representation; no artifact was generated.",
                    QueryFeature.SetOperation);
            }

            return SetOperationType.Intersect;
        }

        if (TryConsumeKeyword("except"))
        {
            return TryConsumeKeyword("all") ? SetOperationType.ExceptAll : SetOperationType.Except;
        }

        return null;
    }

    /// <summary>
    /// Whether the dialect reads a query as a source of rows - a with clause before the
    /// statement and a subquery in from or after join (decision 112). JPQL 3.2 has neither,
    /// so the shared parser reads neither; HQL has both, and Hibernate's profile says so.
    /// </summary>
    protected virtual bool ReadsIntermediateResults => false;

    /// <summary>
    /// HQL's with clause, every common table expression of it into a definition of the
    /// query (decision 112). A hint whether to materialize steers the plan, not the rows,
    /// and is a loss (decision 048); a column list HQL does not have. A definition that names
    /// itself is recursive (decision 113) and reads like any other - HQL has no keyword for
    /// it, the name in its body reads as a row source of that name, and the builder template
    /// holds the body to the rules of recursion. The search and cycle clauses of a recursive
    /// one are refused: SQL Server has neither, so the vocabulary does not carry them, and a
    /// cycle is guarded in the text of the query instead.
    /// </summary>
    private void ParseWithClause()
    {
        if (!AtKeyword("with"))
        {
            return;
        }

        if (!ReadsIntermediateResults)
        {
            throw Error("a with clause, which JPQL does not have");
        }

        Advance();

        do
        {
            if (Current.Kind != TokenKind.Identifier)
            {
                throw Error("expected the name of a common table expression");
            }

            var name = Current.Text;
            Advance();

            if (AtSymbol("("))
            {
                throw Error("a column list after the name of a common table expression, which HQL does not have");
            }

            ConsumeKeyword("as");

            var hint = TryConsumeKeyword("not") ? "not materialized" : null;
            if (hint is not null)
            {
                ConsumeKeyword("materialized");
            }
            else if (TryConsumeKeyword("materialized"))
            {
                hint = "materialized";
            }

            if (hint is not null)
            {
                Report(ConversionRecordKind.Loss,
                    $"The common table expression '{name}' is declared {hint}, which steers how the database evaluates it and not which rows it holds; the hint was dropped.",
                    QueryFeature.IntermediateResult);
            }

            ConsumeSymbol("(");
            var body = ParseDefinitionBody(out var columns);
            ConsumeSymbol(")");
            definitionColumns.TryAdd(name, columns);

            if (AtKeyword("search") || AtKeyword("cycle"))
            {
                throw Error("a search or cycle clause of a recursive common table expression, which SQL Server does not have and the query representation does not carry");
            }

            if (queryBuilder.Defines(name))
            {
                Report(ConversionRecordKind.Failure,
                    $"The with clause defines '{name}' twice; no artifact was generated.",
                    QueryFeature.IntermediateResult);
            }
            else
            {
                queryBuilder.Define(name, body);
            }
        }
        while (TryConsumeSymbol(","));
    }

    /// <summary>
    /// The body of a definition: a query or a set operation of queries, read as a scope of
    /// its own that sees no alias of the query around it - a definition does not (decision
    /// 112), and a column it qualifies by an outer alias stays unresolved for the template
    /// to refuse as the lateral reference it is.
    /// </summary>
    private SubQueryInstruction ParseDefinitionBody(out Dictionary<string, ScalarType?> columns)
    {
        var enclosingAlias = sourceAlias;
        var enclosing = aliases;
        aliases = new Dictionary<string, EntityMap?>(StringComparer.OrdinalIgnoreCase);

        queryBuilder.Push();
        queryBuilder.Push();
        ParseSetChain();
        queryBuilder.Pop();
        var body = queryBuilder.PopOperand();

        // Typed while the body's aliases still stand (decision 161).
        columns = ColumnsOf(body);

        sourceAlias = enclosingAlias;
        aliases = enclosing;

        return body;
    }

    /// <summary>
    /// A subquery in from or after join, read into a definition of the query named by its
    /// alias (decision 112), which HQL requires. The alias may not name a definition the
    /// query has already, nor an entity or a table of the conversion: a definition is found
    /// by its name, and the name would mean two things.
    /// </summary>
    private (string Table, string Alias) ParseDerivedTable()
    {
        ConsumeSymbol("(");
        var body = ParseDefinitionBody(out var columns);
        ConsumeSymbol(")");

        var alias = ParseOptionalAlias() ?? throw Error("expected an alias after a subquery in the from clause");
        definitionColumns.TryAdd(alias, columns);

        if (queryBuilder.Defines(alias)
            || maps?.Any(m => string.Equals(m.Entity.Name, alias, StringComparison.OrdinalIgnoreCase)
                              || string.Equals(m.Table, alias, StringComparison.OrdinalIgnoreCase)) == true)
        {
            Report(ConversionRecordKind.Failure,
                $"The subquery in the from clause takes the alias '{alias}', which the query already gives a definition, an entity or a table, and the representation names each intermediate result once per query; no artifact was generated.",
                QueryFeature.IntermediateResult);
        }
        else
        {
            queryBuilder.Define(alias, body);
        }

        aliases[alias] = null;
        BindDefinition(alias, alias);
        return (alias, alias);
    }

    /// <summary>Whether a subquery stands where a row source would: in from, or after join.</summary>
    private bool AtDerivedTable()
    {
        if (!AtSymbol("(") || !NextIsSubQuery())
        {
            return false;
        }

        if (!ReadsIntermediateResults)
        {
            throw Error("a subquery as a source of rows, which JPQL does not have");
        }

        return true;
    }

    /// <summary>
    /// One (sub)query body in JPQL's clause order: the select clause first, emitted after
    /// the source and the joins because a whole-entity projection needs the declared
    /// aliases (decision 023). The select clause is optional on reading - HQL admits its
    /// absence - and always written on emission. A body keeps the implicit joins of its own
    /// paths (decision 144), and a path inside it may bring a join whatever clause of the
    /// enclosing query the body stands in.
    /// </summary>
    private void ParseQueryBody()
    {
        var enclosingImplicitJoins = implicitJoins;
        var enclosingJoinCondition = readingJoinCondition;
        var enclosingRootMayBeAbsent = rootMayBeAbsent;
        var enclosingRepeatingJoins = repeatingJoins;
        implicitJoins = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        readingJoinCondition = false;
        rootMayBeAbsent = false;
        repeatingJoins = 0;

        try
        {
            ParseClauses();
        }
        finally
        {
            implicitJoins = enclosingImplicitJoins;
            readingJoinCondition = enclosingJoinCondition;
            rootMayBeAbsent = enclosingRootMayBeAbsent;
            repeatingJoins = enclosingRepeatingJoins;
        }
    }

    private void ParseClauses()
    {
        // The select clause is skipped on the first pass and read after the from clause and
        // the joins have declared the aliases (decision 107): a projected expression
        // resolves its attributes through the aliases the same way a condition does, and the
        // tokens are a list, so the reader comes back to the clause by position.
        int? selectStart = null;
        var distinct = false;
        string? selectedEntity = null;
        var grouped = false;
        List<QueryOperand?> positions = [];
        if (TryConsumeKeyword("select"))
        {
            if (TryConsumeKeyword("distinct"))
            {
                distinct = true;
                queryBuilder.Distinct();
            }

            selectStart = position;
            SkipToFrom();
        }

        ConsumeKeyword("from");
        var (table, alias) = AtDerivedTable() ? ParseDerivedTable() : ParseEntityReference();
        sourceAlias = alias;
        queryBuilder.From(table, alias);

        // Comma-separated range variables are cross joins (decision 196): each further one is
        // joined onto the rows so far without a condition, whatever the where clause says
        // about the two, and the joins written after it follow in the order written.
        while (true)
        {
            if (TryConsumeSymbol(","))
            {
                var (crossed, crossedAlias) = ParseEntityReference();
                queryBuilder.Join(JoinKind.Cross, sourceAlias, crossed, null, crossedAlias);
                repeatingJoins++;
                continue;
            }

            if (AtKeyword("inner") || AtKeyword("left") || AtKeyword("right") || AtKeyword("full") || AtKeyword("cross") || AtKeyword("join"))
            {
                ParseJoin();
                continue;
            }

            break;
        }

        if (selectStart is { } selectAt)
        {
            var afterJoins = position;
            position = selectAt;
            var projections = new List<Projection>();

            if (TryConsumeKeyword("new"))
            {
                // A constructor expression names a DTO the representation does not carry;
                // the projected columns inside it are read as they are (decision 070: the
                // output is poorer, not different).
                var dto = ParseDottedName("expected a class name after 'new'");
                Report(ConversionRecordKind.Loss,
                    $"The constructor expression new {string.Join('.', dto)}(...) names a result class the query representation does not carry; the projected columns are kept and the class is dropped.",
                    QueryFeature.Projection);
                ConsumeSymbol("(");
                do
                {
                    projections.Add(ParseProjection());
                }
                while (TryConsumeSymbol(","));

                ConsumeSymbol(")");
                ReadProjectedAssociations(projections);
            }
            else
            {
                do
                {
                    projections.Add(ParseProjection());
                }
                while (TryConsumeSymbol(","));

                ReadProjectedAssociations(projections);

                // One bare identification variable is a result of one entity (decision 227).
                if (projections is [{ Operand: { IsColumn: true, IsAggregate: false, Property: "*" } entity }])
                {
                    selectedEntity = entity.Table ?? sourceAlias;
                }
            }

            if (!AtKeyword("from"))
            {
                throw Error("expected 'from' after the select clause");
            }

            position = afterJoins;
            positions = [.. projections.Select(PositionOf)];
            EmitProjections(projections);
        }

        if (TryConsumeKeyword("where"))
        {
            var condition = ParseCondition();
            if (condition is null)
            {
                Refuse("where clause", "a query emitted without its filter would return different rows", QueryFeature.Filtering);
            }
            else
            {
                queryBuilder.Where(condition);
            }
        }

        if (TryConsumeKeyword("group"))
        {
            grouped = true;
            ConsumeKeyword("by");
            do
            {
                var start = position;
                var key = ParseOperand();
                if (key is null && position == start)
                {
                    throw Error("expected a grouping key");
                }

                if (key is { IsColumn: true, IsAggregate: false } && key.Property != "*" && !IsEntity(key))
                {
                    queryBuilder.GroupBy(key.Table ?? sourceAlias, key.Property!);
                }
                else if (key is { IsExpression: true, IsAggregate: false })
                {
                    // An expression is a grouping key since decision 113; what the rest of the
                    // scope may name beside it is the template's rule.
                    queryBuilder.GroupBy(key);
                }
                else
                {
                    if (key is not null && key.Property != "*" && IsEntity(key))
                    {
                        unread ??= ($"the association '{key.Table}.{key.Property}' as a grouping key, a whole entity, which the query representation groups by only through the columns a query names", QueryFeature.Grouping);
                    }

                    var (what, category) = unread ?? ("a grouping key that is neither an attribute reference nor an expression", QueryFeature.Grouping);
                    unread = null;
                    Report(ConversionRecordKind.Failure,
                        $"The grouping uses {what}, and a query grouped differently would return different rows; no artifact was generated.",
                        category ?? QueryFeature.Grouping);
                }
            }
            while (TryConsumeSymbol(","));
        }

        if (TryConsumeKeyword("having"))
        {
            var condition = ParseCondition();
            if (condition is null)
            {
                Refuse("having clause", "a query emitted without its post-aggregation filter would return different rows", QueryFeature.PostAggregationFiltering);
            }
            else
            {
                queryBuilder.Having(condition);
            }
        }

        var body = new BodyShape
        {
            SelectedEntity = selectedEntity,
            MayRepeat = repeatingJoins > 0 || !string.Equals(selectedEntity, sourceAlias, StringComparison.OrdinalIgnoreCase),
            Distinct = distinct,
            Grouped = grouped,
            Positions = positions,
        };
        ReadOrderingAndSlice(body);

        // After its ordering, whose keys may hold a subquery with a body of its own.
        lastBody = body;
    }

    /// <summary>What a query body said that its ordering and slice are read against - its own, and those after the parentheses around it.</summary>
    private sealed class BodyShape
    {
        public string? SelectedEntity { get; init; }

        public bool MayRepeat { get; init; }

        public bool Distinct { get; init; }

        public bool Grouped { get; init; }

        public bool Ordered { get; set; }

        public bool OrderedOutside { get; set; }

        public bool Sliced { get; set; }

        /// <summary>What each item of the select list names as an ordering key, by position; null where the item is nothing a key can name.</summary>
        public IReadOnlyList<QueryOperand?> Positions { get; init; } = [];

        /// <summary>The ordering keys the reading could not carry, with their categories; under a slice they decide which rows are kept.</summary>
        public List<(string What, QueryFeature? Category)> DroppedKeys { get; } = [];

        /// <summary>Whether a dropped key has refused the query under a slice already.</summary>
        public bool DroppedKeyRefused { get; set; }
    }

    /// <summary>
    /// The refusal of a query whose ordering lost a key while a slice keeps some of its rows
    /// (decisions 053 and 070): which rows the slice keeps depends on the key, so the artifact
    /// would return others - as the SQL reader answers the same key under TOP or OFFSET.
    /// </summary>
    private void RefuseADroppedKeyUnderTheSlice(BodyShape body, string slice)
    {
        if (body.DroppedKeys.Count == 0 || body.DroppedKeyRefused)
        {
            return;
        }

        body.DroppedKeyRefused = true;
        var (what, category) = body.DroppedKeys[0];
        Report(ConversionRecordKind.Failure,
            $"An ordering key that is {what} is not carried, and the query slices its rows with {slice}, so without the key it would keep other rows; no artifact was generated.",
            category ?? QueryFeature.Ordering);
    }

    /// <summary>
    /// What an item of the select list names when an ordering key gives its position, as the
    /// SQL reader takes one: its alias where it has one - an ordering by the alias, as the reading
    /// of the alias itself makes it -, else the value it projects. A whole entity, a constant
    /// without an alias and an item the reading dropped name nothing the representation orders
    /// by.
    /// </summary>
    private QueryOperand? PositionOf(Projection projection) => projection switch
    {
        { Operand: null } => null,
        { Alias: { } alias } => QueryOperand.Column(null, alias),
        { Operand: { IsColumn: true, IsAggregate: false, Property: "*" } } => null,
        { Operand: { IsConstant: true, IsAggregate: false } or { IsParameter: true } } => null,
        { Operand: { IsColumn: true, Table: null, Property: "*" } counted } => QueryOperand.Column(sourceAlias, "*", counted.Function, counted.Distinct),
        { Operand: { IsColumn: true, Table: null } column } => QueryOperand.Column(sourceAlias, column.Property!, column.Function, column.Distinct),
        { Operand: var operand } => operand,
    };

    /// <summary>
    /// Whether the implementation reads a whole number as an ordering key as the position of
    /// an item of the select list, as SQL does. The base reads it as the constant it is.
    /// </summary>
    protected virtual bool ReadsAnOrderingPositionAsTheSelectItem => false;

    /// <summary>The body read last; a body inside another finishes first, so after a body is read this is its shape.</summary>
    private BodyShape? lastBody;

    /// <summary>
    /// The ordering and the slice of a query body into the scope that is open, which is the
    /// body's: at the end of its clauses, and again after the parentheses around it, where
    /// Hibernate reads a slice as that query's own (hibernate/SetOperationChainClaimsTest).
    /// The shape of a result of one entity (decision 227) follows what was read.
    /// </summary>
    private void ReadOrderingAndSlice(BodyShape body)
    {
        var droppedBefore = body.DroppedKeys.Count;

        if (AtKeyword("order"))
        {
            if (body.Ordered)
            {
                throw Error("a second order by of one query");
            }

            Advance();
            ConsumeKeyword("by");
            body.Ordered = true;
            do
            {
                // An attribute, an aggregate (order by count(e) desc), an expression or a
                // projection alias (decision 107); a whole number, where the implementation
                // reads it as SQL does, the item of the select list at that position; any other
                // constant is no ordering key the representation carries.
                var start = position;
                var positional = ReadsAnOrderingPositionAsTheSelectItem
                                 && Current.Kind == TokenKind.Number
                                 && int.TryParse(Current.Text, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var index)
                    ? index
                    : (int?)null;
                var key = ParseOperand();
                if (key is null && position == start)
                {
                    throw Error("expected an ordering key");
                }

                if (positional is { } at && key is { IsConstant: true })
                {
                    key = at >= 1 && at <= body.Positions.Count ? body.Positions[at - 1] : null;
                    if (key is null)
                    {
                        unread ??= ($"the position '{at}', which names no item of the select list the query representation can order by", QueryFeature.Ordering);
                    }
                }

                bool asc = true;
                if (TryConsumeKeyword("desc"))
                {
                    asc = false;
                }
                else
                {
                    TryConsumeKeyword("asc");
                }

                body.OrderedOutside |= key is not { IsColumn: true, IsAggregate: false, Property: not "*" }
                    || !string.Equals(key.Table ?? sourceAlias, body.SelectedEntity, StringComparison.OrdinalIgnoreCase);

                var association = key is not null && key.Property != "*" && IsEntity(key);
                if (association)
                {
                    unread ??= ($"the association '{key!.Table}.{key.Property}', a whole entity rather than a value", QueryFeature.Ordering);
                }

                if (key is null || key.IsConstant || key.IsParameter || association)
                {
                    var (what, category) = unread ?? ("a construct that is not an attribute reference", null);
                    unread = null;
                    if (category == QueryFeature.Join)
                    {
                        Report(ConversionRecordKind.Failure, PathNotDropped("An ordering key", what), QueryFeature.Join);
                    }
                    else
                    {
                        // Whether the key decides which rows come back depends on a slice, and
                        // the slice is read after the ordering - here, after the parentheses
                        // around the query, or on the query object.
                        body.DroppedKeys.Add((what, category));
                    }
                }
                else if (key is { IsColumn: true, Property: "*" })
                {
                    queryBuilder.OrderBy(QueryOperand.Column(sourceAlias, "*", key.Function, key.Distinct), asc);
                }
                else
                {
                    queryBuilder.OrderBy(key, asc);
                }
            }
            while (TryConsumeSymbol(","));
        }

        while (TryReadDialectClause())
        {
            body.Sliced = true;
        }

        if (body.Sliced)
        {
            RefuseADroppedKeyUnderTheSlice(body, "limit, offset or fetch");
        }
        else
        {
            foreach (var (what, category) in body.DroppedKeys.Skip(droppedBefore))
            {
                Report(ConversionRecordKind.Loss, $"An ordering key that is {what} was dropped.", category ?? QueryFeature.Ordering);
            }
        }

        entityResult = body.SelectedEntity is null
            ? null
            : new EntityResult(body.SelectedEntity, body.MayRepeat, body.Distinct, body.Grouped, body.Sliced, body.OrderedOutside);
    }

    /// <summary>
    /// The fourth hook of decision 076: a clause the implementation's dialect adds over
    /// JPQL after the standard ones. The base reads none; an override consumes its clause
    /// and returns true, or leaves the tokens and returns false.
    /// </summary>
    protected virtual bool TryReadDialectClause() => false;

    /// <summary>
    /// Skips the select list up to the <c>from</c> that closes it, at the nesting depth the
    /// clause opened at, so that a subquery in the list does not end the skip early.
    /// </summary>
    private void SkipToFrom()
    {
        var depth = 0;
        while (Current.Kind != TokenKind.End)
        {
            if (AtSymbol("("))
            {
                depth++;
            }
            else if (AtSymbol(")"))
            {
                depth--;
            }
            else if (depth == 0 && AtKeyword("from"))
            {
                return;
            }

            Advance();
        }
    }

    /// <summary>One projected value as read (decision 107): the operand, or null for a construct the representation does not carry, and the alias the source gave it.</summary>
    private sealed record Projection(QueryOperand? Operand, string? Alias);

    private Projection ParseProjection()
    {
        var start = position;
        var operand = ParseOperand();
        if (operand is null && position == start)
        {
            throw Error("expected a projected value");
        }

        string? alias = null;
        if (TryConsumeKeyword("as"))
        {
            if (Current.Kind != TokenKind.Identifier)
            {
                throw Error("expected an alias after 'as'");
            }

            alias = Current.Text;
            Advance();
        }
        else if (Current.Kind == TokenKind.Identifier && !Keywords.Contains(Current.Text))
        {
            alias = Current.Text;
            Advance();
        }

        return new Projection(operand, alias);
    }

    /// <summary>
    /// Whether the implementation returns a path that ends in a single-valued association in
    /// the select list through an outer join - a null where the row has no associated entity -
    /// instead of leaving the row out as the specification's inner join does
    /// (<see cref="JpaImplementationProfile.ProjectedAssociationJoinsOuter"/>).
    /// </summary>
    protected virtual bool ProjectedAssociationJoinsOuter => false;

    /// <summary>
    /// A path that ends in a single-valued association in the select list -
    /// <c>select c.parent from Child c</c> - is the associated entity, not a value: the whole
    /// row of an implicit inner join along the association, made the way a path through one
    /// is (decision 144; Jakarta Persistence 3.2, section 4.4.4; Hibernate 7.4.5 measured by
    /// ProjectedAssociationClaimsTest of the Java suite). Read as a column it went out under
    /// the name of the navigation, a column no table has. Where the join cannot be derived -
    /// a collection, an entity outside the conversion, no foreign key columns - and under an
    /// implementation that returns a null for a row without the association, which no row of
    /// the joined entity stands for, the query is refused naming the path.
    /// </summary>
    private void ReadProjectedAssociations(List<Projection> projections)
    {
        for (var index = projections.Count - 1; index >= 0; index--)
        {
            var operand = projections[index].Operand;
            if (operand is not { IsColumn: true, IsAggregate: false, Table: { } holder } || operand.Property == "*" || !IsEntity(operand))
            {
                continue;
            }

            var path = $"{holder}.{operand.Property}";
            string? joined = null;

            if (ProjectedAssociationJoinsOuter)
            {
                Report(
                    ConversionRecordKind.Failure,
                    $"The projected path '{path}' ends in an association, which {Framework} returns through an outer join - a null where the row has no associated entity -, and no row of the joined entity stands for that null; no artifact was generated.",
                    QueryFeature.Join);
                projections.RemoveAt(index);
                continue;
            }

            joined = ImplicitJoin(holder, operand.Property!, path);

            if (joined is null)
            {
                var (what, _) = unread ?? ($"'{path}'", null);
                unread = null;
                Report(ConversionRecordKind.Failure, PathNotDropped("A projected path", what), QueryFeature.Join);
                projections.RemoveAt(index);
                continue;
            }

            projections[index] = projections[index] with { Operand = QueryOperand.Column(joined, "*") };
        }
    }

    private void EmitProjections(List<Projection> projections)
    {
        foreach (var projection in projections)
        {
            var operand = projection.Operand;

            // A constant is carried under its alias, which names its column - the starting
            // depth of a recursion is one (decision 113); without one it names nothing.
            if (operand is null || (operand.IsConstant && !operand.IsAggregate && projection.Alias is null) || operand.IsParameter)
            {
                var (what, category) = unread ?? ("an attribute reference, an aggregate, an expression or a constant under an alias", null);
                unread = null;
                if (category == QueryFeature.Join)
                {
                    Report(ConversionRecordKind.Failure, PathNotDropped("A projected path", what), QueryFeature.Join);
                }
                else
                {
                    Report(ConversionRecordKind.Loss, $"A projected expression that is not {what} was dropped.", category ?? QueryFeature.Projection);
                }

                continue;
            }

            // A bare identification variable projects the whole row of that variable - the
            // root's, which rule Q3 spells as the absence of a projection, or one side of a
            // join (select c from R r join C c …), which the builder template materializes
            // into that entity; beside other columns the template drops it with a record.
            // count(c) over one is JPQL's count(*).
            if (operand is { IsColumn: true, IsAggregate: false, Property: "*" })
            {
                queryBuilder.Project(operand);
                continue;
            }

            if (operand is { IsColumn: true, Property: "*" })
            {
                queryBuilder.Project(sourceAlias, "*", projection.Alias, operand.Function, operand.Distinct);
                continue;
            }

            // The projection names its table; an attribute the text left unqualified belongs
            // to the source.
            if (operand is { IsColumn: true, Table: null })
            {
                queryBuilder.Project(sourceAlias, operand.Property!, projection.Alias, operand.Function, operand.Distinct);
                continue;
            }

            queryBuilder.Project(operand, projection.Alias);
        }
    }

    private (string Table, string Alias) ParseEntityReference()
    {
        var parts = ParseDottedName("expected an entity name");
        var entity = parts[^1];
        var map = MapFor(entity);
        var alias = ParseOptionalAlias() ?? entity;
        aliases[alias] = map;
        BindDefinition(alias, entity);

        return (TableFor(map, entity), alias);
    }

    private void ParseJoin()
    {
        // `cross join` is HQL's other spelling of the cross join the comma spells in JPQL
        // (decision 196): an entity with no condition.
        if (TryConsumeKeyword("cross"))
        {
            ConsumeKeyword("join");
            var (crossed, crossedAlias) = ParseEntityReference();
            queryBuilder.Join(JoinKind.Cross, sourceAlias, crossed, null, crossedAlias);
            repeatingJoins++;
            return;
        }

        JoinKind kind;
        if (TryConsumeKeyword("inner"))
        {
            kind = JoinKind.Inner;
        }
        else if (TryConsumeKeyword("left"))
        {
            TryConsumeKeyword("outer");
            kind = JoinKind.Left;
        }
        else if (TryConsumeKeyword("right"))
        {
            TryConsumeKeyword("outer");
            kind = JoinKind.Right;
        }
        else if (TryConsumeKeyword("full"))
        {
            TryConsumeKeyword("outer");
            kind = JoinKind.Full;
        }
        else
        {
            kind = JoinKind.Inner;
        }

        // Under a right or a full join the root's row may be absent too.
        rootMayBeAbsent |= kind is JoinKind.Right or JoinKind.Full;
        repeatingJoins++;

        ConsumeKeyword("join");

        if (TryConsumeKeyword("fetch"))
        {
            Report(ConversionRecordKind.Loss,
                "The fetch modifier of a join only changes what is loaded eagerly; the join was read without it.",
                QueryFeature.Join);
        }

        if (AtKeyword("lateral"))
        {
            throw Error("a lateral join, which the query representation does not carry");
        }

        // A subquery after join is a definition of the query joined by its alias, under the
        // condition the source wrote (decision 112).
        if (AtDerivedTable())
        {
            var (definition, derivedAlias) = ParseDerivedTable();

            if (!TryConsumeKeyword("on") && !TryConsumeKeyword("with"))
            {
                Report(ConversionRecordKind.Failure,
                    "A join onto a subquery without an on condition has no join predicate the query representation can carry, and a query emitted without its join would return different rows; no artifact was generated.",
                    QueryFeature.Join);
                return;
            }

            var derivedCondition = ParseJoinCondition();
            if (derivedCondition is null)
            {
                Refuse("join's on condition", "a query emitted without its join would return different rows", QueryFeature.Join);
                return;
            }

            queryBuilder.Join(kind, sourceAlias, definition, derivedCondition, derivedAlias);
            return;
        }

        var parts = ParseDottedName("expected an entity name after 'join'");

        if (parts.Count > 1 && aliases.ContainsKey(parts[0]))
        {
            ParseAssociationJoin(kind, parts);
            return;
        }

        var entity = parts[^1];
        var map = MapFor(entity);
        var alias = ParseOptionalAlias() ?? entity;
        aliases[alias] = map;
        BindDefinition(alias, entity);

        if (!TryConsumeKeyword("on") && !TryConsumeKeyword("with"))
        {
            Report(ConversionRecordKind.Failure,
                "An entity join without an on condition has no join predicate the query representation can carry, and a query emitted without its join would return different rows; no artifact was generated.",
                QueryFeature.Join);
            return;
        }

        var condition = ParseJoinCondition();
        if (condition is null)
        {
            Refuse("join's on condition", "a query emitted without its join would return different rows", QueryFeature.Join);
            return;
        }

        // An inner or a left join onto the whole key of the joined entity brings at most one
        // row for each row so far, as a join along a single-valued association does (decision 227).
        if (kind is JoinKind.Inner or JoinKind.Left && EntityJoinKey.IsJoinedOnto(condition, alias, map))
        {
            repeatingJoins--;
        }

        queryBuilder.Join(kind, sourceAlias, TableFor(map, entity), condition, alias);
    }

    /// <summary>
    /// The written condition of a join. A path inside it may not bring an implicit join of
    /// its own (decision 144): the join would have to stand before the one whose condition
    /// names it, and after it at the same time. Read as a column, the path says what it is.
    /// </summary>
    private ConditionNode? ParseJoinCondition()
    {
        readingJoinCondition = true;
        try
        {
            return ParseCondition();
        }
        finally
        {
            readingJoinCondition = false;
        }
    }

    /// <summary>
    /// A join along an association path - <c>join o.customer c</c>, the shape JPQL writes a
    /// join in (decision 101, paper rule Q7). The predicate is not in the query but in the
    /// mapping, so it is derived from the relation the path names, FK(left) = PK(right) over
    /// its column pairs, and the join reaches the builder in the very shape an entity join
    /// with a written condition takes. What the maps of the conversion do not hold is
    /// refused by name and never guessed (decision 067): a query emitted without its join
    /// would return different rows (decision 070). The syntax is consumed either way, so
    /// that the clauses after it are still read and every reason arrives at once. A path of
    /// more than one association crosses the earlier ones as implicit joins (decision 144)
    /// and joins the last one explicitly, under the alias the source wrote.
    /// </summary>
    private void ParseAssociationJoin(JoinKind kind, List<string> parts)
    {
        var association = ResolveAssociation(parts, out var failure);

        // The alias is declared before the written condition is read, because that
        // condition may refer to it; an unresolved path still declares it, as null.
        var alias = ParseOptionalAlias() ?? parts[^1];
        aliases[alias] = association?.Target;

        ConditionNode? written = null;
        if (TryConsumeKeyword("on") || TryConsumeKeyword("with"))
        {
            written = ParseJoinCondition();
            if (written is null)
            {
                if (failure is null)
                {
                    Refuse("join's on condition", "a query emitted without its join would return different rows", QueryFeature.Join);
                    return;
                }

                unread = null;
            }
        }

        if (association is null)
        {
            Report(ConversionRecordKind.Failure, failure!, QueryFeature.Join);
            return;
        }

        // An inner or a left join along a single-valued association brings at most one row
        // for each row so far, so it repeats none (decision 227).
        if (kind is JoinKind.Inner or JoinKind.Left
            && association.Relation.Cardinality is Cardinality.ManyToOne or Cardinality.OneToOne)
        {
            repeatingJoins--;
        }

        var condition = AssociationCondition(association.Relation, association.Pairs, association.PathAlias, alias, written);
        queryBuilder.Join(kind, sourceAlias, TableFor(association.Target, association.Relation.TargetEntity), condition, alias);
    }

    /// <param name="PathAlias">The alias the joined association is written from: the declared one, or the alias of the implicit join that crossed the associations before it.</param>
    private sealed record AssociationJoin(Relation Relation, EntityMap Target, IReadOnlyList<ColumnPair> Pairs, string PathAlias);

    /// <summary>
    /// The relation a path names, or null with the sentence that says what the maps of the
    /// conversion are missing (decision 101). The path is an alias, the associations crossed
    /// on the way - each an implicit join (decision 144) - and the association joined. A
    /// many-to-many relation stands on its junction entity (decision 005), so a path across
    /// it would be two joins and an invented alias - a stated limit, refused by name.
    /// </summary>
    private AssociationJoin? ResolveAssociation(List<string> parts, out string? failure)
    {
        var path = string.Join('.', parts);
        const string consequence = "a query emitted without its join would return different rows; no artifact was generated.";

        var pathAlias = parts[0];
        for (var index = 1; index < parts.Count - 1; index++)
        {
            var crossed = ImplicitJoin(pathAlias, parts[index], path);
            if (crossed is null)
            {
                var (what, _) = unread!.Value;
                unread = null;
                failure = $"The join along the association path '{path}' could not be derived from {what}; {consequence}";
                return null;
            }

            pathAlias = crossed;
        }

        var owner = aliases[pathAlias];
        if (owner is null)
        {
            failure = $"The join along the association path '{path}' needs the mapping of the entity behind '{pathAlias}', which is not part of the conversion, so no relation was there to derive the join condition from; {consequence}";
            return null;
        }

        var relation = owner.Relations.FirstOrDefault(r =>
            string.Equals(r.SourceNavigationProperty, parts[^1], StringComparison.OrdinalIgnoreCase));
        if (relation is null)
        {
            failure = $"The join along the association path '{path}' names no association the mapping of '{owner.Entity.Name}' declares, so no relation was there to derive the join condition from; {consequence}";
            return null;
        }

        if (relation.Cardinality == Cardinality.ManyToMany)
        {
            failure = $"The join along the association path '{path}' crosses the many-to-many relation to '{relation.TargetEntity}', which would take two joins over its junction entity, and that is not derived; {consequence}";
            return null;
        }

        var target = MapFor(relation.TargetEntity);
        if (target is null)
        {
            failure = $"The join along the association path '{path}' leads to the entity '{relation.TargetEntity}', which is not part of the conversion; {consequence}";
            return null;
        }

        if (RelationJoin.Uncarried(relation, owner, target) is { } uncarried)
        {
            failure = $"The join along the association path '{path}' {uncarried}; {consequence}";
            return null;
        }

        var pairs = ColumnPairsOf(relation, owner, target);
        if (pairs.Count == 0)
        {
            queryBuilder.DemandRelation(owner, relation, target);
            failure = $"The join along the association path '{path}' has no foreign key columns to derive its condition from: the relation to '{relation.TargetEntity}' states none and the database catalog supplied none; {consequence}";
            return null;
        }

        failure = null;
        return new AssociationJoin(relation, target, pairs, pathAlias);
    }

    /// <summary>
    /// The column pairs a relation stands on: its own, or those of its counterpart on the far
    /// side where it states none - a collection under mappedBy carries no columns of its own,
    /// the reference that owns the relation holds the foreign key and the pairs with it, and
    /// both sides of one relation share the same pairs (decision 012). The counterpart is the
    /// relation of the target with the opposite role that points back at the entity, pinned
    /// by the inverse navigation where either side names it; more than one candidate names
    /// nothing. Empty where neither side states columns. The same reading the shared LINQ
    /// parser takes; it is written here again because the two layers share no query code (S1).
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
    /// FK(left) = PK(right) over the column pairs, in their order (decision 101). Which alias
    /// holds the foreign key follows the role of the relation: the entity behind the path
    /// for an owning one, the joined entity for an inverse one. A condition the source
    /// wrote after the path narrows the join further and joins the conjunction.
    /// </summary>
    private static ConditionNode AssociationCondition(Relation relation, IReadOnlyList<ColumnPair> pairs, string pathAlias, string joinAlias, ConditionNode? written)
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

        if (written is not null)
        {
            conjuncts.Add(written);
        }

        return conjuncts.Count == 1 ? conjuncts[0] : new LogicalCondition(LogicalOperator.And, conjuncts);
    }

    /// <summary>
    /// The refusal of an operand whose path through an association could not be derived, in a
    /// clause that would drop any other operand it cannot read (decision 152): the path has the
    /// semantics of an inner join (Jakarta Persistence 3.2, §4.4.4), so the source leaves out
    /// every row in which an association on it is NULL, and a query without the path keeps
    /// them - other rows, which decision 053 does not emit, not a poorer projection.
    /// </summary>
    private static string PathNotDropped(string what, string why)
        => $"{what} cannot be read - {why} -, and it cannot be dropped either: a path through an association has the semantics of an inner join, so the query without it would return other rows; no artifact was generated.";

    /* ---- a path through an association outside join (decision 144) ------------------ */

    /// <summary>
    /// A path of an alias, one or more associations and an attribute - <c>c.user.id</c>,
    /// <c>alert.alertHistory.clusterId</c> - wherever an operand stands (decision 144, paper
    /// rule Q7). The association before the attribute, where it is an owning reference and
    /// the attribute is the key it references, is the foreign key column the holder carries:
    /// the reading Hibernate makes of the path, the one the hand rewrites made, and the
    /// inverse of what <see cref="ColumnMember.PathOf"/> writes for that column, so that the
    /// language's own text reads back to the same column. Every other association on the
    /// path is an implicit inner join derived from the relation, one per association and
    /// body, with the attribute read from the alias of the last one. What cannot be derived
    /// leaves the reason in <see cref="unread"/> and the operand unread, for the clause to
    /// refuse or drop as it does any operand it cannot read (decision 070).
    /// </summary>
    private QueryOperand? ReadPathOperand(List<string> parts)
    {
        var path = string.Join('.', parts);
        if (!aliases.ContainsKey(parts[0]))
        {
            unread ??= ($"the path '{path}', whose first part '{parts[0]}' is no identification variable of the query", null);
            return null;
        }

        var alias = parts[0];
        for (var index = 1; index < parts.Count - 1; index++)
        {
            if (index == parts.Count - 2 && ForeignKeyOf(alias, parts[index], parts[^1]) is { } foreignKey)
            {
                return foreignKey;
            }

            var joined = ImplicitJoin(alias, parts[index], path);
            if (joined is null)
            {
                return null;
            }

            alias = joined;
        }

        return QueryOperand.Column(alias, ColumnFor(alias, parts[^1]));
    }

    /// <summary>
    /// The foreign key column under <paramref name="holder"/> that a path through an owning
    /// single-valued association to the key it references stands for, or null where the
    /// association is not that - not declared, a collection, an inverse side whose key the
    /// other entity holds - or the attribute is not a referenced key column of its pairs.
    /// </summary>
    private QueryOperand? ForeignKeyOf(string holder, string navigation, string attribute)
    {
        if (aliases[holder] is not { } owner)
        {
            return null;
        }

        var relation = owner.Relations.FirstOrDefault(r =>
            r is { Role: RelationRole.Owning, Cardinality: Cardinality.ManyToOne or Cardinality.OneToOne }
            && string.Equals(r.SourceNavigationProperty, navigation, StringComparison.OrdinalIgnoreCase));
        if (relation is null)
        {
            return null;
        }

        var pairs = MapFor(relation.TargetEntity) is { } target ? ColumnPairsOf(relation, owner, target) : relation.ColumnPairs;
        var pair = pairs.FirstOrDefault(p => string.Equals(p.Target.Property.Name, attribute, StringComparison.OrdinalIgnoreCase));

        return pair is null ? null : QueryOperand.Column(holder, pair.Source.ColumnName ?? pair.Source.Property.Name);
    }

    /// <summary>
    /// The alias of the implicit join a path makes by crossing the single-valued association
    /// <paramref name="navigation"/> of the entity under <paramref name="alias"/> (decision
    /// 144): the one already made for that association in this body, or a new inner join of
    /// the association's target under an alias of its own, with the condition derived from
    /// the relation the way a join along the association path is (decision 101). Null, with
    /// the reason in <see cref="unread"/>, where the maps of the conversion do not resolve
    /// the association - nothing is guessed (decision 067) -, where the association is a
    /// collection, which a path does not navigate in either language, or inside the written
    /// condition of a join.
    /// </summary>
    private string? ImplicitJoin(string alias, string navigation, string path)
    {
        var key = $"{alias}.{navigation}";
        if (implicitJoins.TryGetValue(key, out var existing))
        {
            return existing;
        }

        var owner = aliases[alias];
        if (owner is null)
        {
            unread ??= ($"'{key}' in the path '{path}', which needs the mapping of the entity behind '{alias}', which is not part of the conversion, so no relation was there to derive the implicit join from", QueryFeature.Join);
            return null;
        }

        var relation = owner.Relations.FirstOrDefault(r =>
            string.Equals(r.SourceNavigationProperty, navigation, StringComparison.OrdinalIgnoreCase));
        if (relation is null)
        {
            unread ??= ($"'{key}' in the path '{path}', which names no association the mapping of '{owner.Entity.Name}' declares, so no relation was there to derive the implicit join from", QueryFeature.Join);
            return null;
        }

        if (relation.Cardinality is Cardinality.OneToMany or Cardinality.ManyToMany)
        {
            unread ??= ($"'{key}' in the path '{path}', which navigates the collection '{navigation}' of '{owner.Entity.Name}', and a path crosses single-valued associations only - a collection is joined by name", QueryFeature.Join);
            return null;
        }

        if (readingJoinCondition)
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

        if (RelationJoin.Uncarried(relation, owner, target) is { } uncarried)
        {
            unread ??= ($"'{key}' in the path '{path}', which {uncarried}", QueryFeature.Join);
            return null;
        }

        var pairs = ColumnPairsOf(relation, owner, target);
        if (pairs.Count == 0)
        {
            queryBuilder.DemandRelation(owner, relation, target);
            unread ??= ($"'{key}' in the path '{path}', whose relation to '{relation.TargetEntity}' states no foreign key columns and the database catalog supplied none, so the implicit join could not be derived", QueryFeature.Join);
            return null;
        }

        var joinAlias = ImplicitAlias(alias, navigation);
        aliases[joinAlias] = target;
        implicitJoins[key] = joinAlias;
        queryBuilder.Join(JoinKind.Inner, sourceAlias, TableFor(target, relation.TargetEntity), AssociationCondition(relation, pairs, alias, joinAlias, written: null), joinAlias);

        return joinAlias;
    }

    /// <summary>
    /// The alias of an implicit join: the alias of the path and the navigation, joined by an
    /// underscore (<c>o_customer</c>), which says where the row came from and is no word of
    /// either grammar; numbered where the query already declares it.
    /// </summary>
    private string ImplicitAlias(string alias, string navigation)
    {
        var stem = $"{alias}_{navigation}";
        var candidate = stem;
        for (var number = 2; aliases.ContainsKey(candidate) || queryBuilder.Defines(candidate); number++)
        {
            candidate = stem + number;
        }

        return candidate;
    }

    private List<string> ParseDottedName(string expectation)
    {
        if (Current.Kind != TokenKind.Identifier)
        {
            throw Error(expectation);
        }

        var parts = new List<string> { Current.Text };
        Advance();

        while (TryConsumeSymbol("."))
        {
            if (Current.Kind != TokenKind.Identifier)
            {
                throw Error("expected a name after '.'");
            }

            parts.Add(Current.Text);
            Advance();
        }

        return parts;
    }

    private string? ParseOptionalAlias()
    {
        if (TryConsumeKeyword("as"))
        {
            if (Current.Kind != TokenKind.Identifier)
            {
                throw Error("expected an alias after 'as'");
            }

            var name = Current.Text;
            Advance();
            return name;
        }

        if (Current.Kind == TokenKind.Identifier && !Keywords.Contains(Current.Text))
        {
            var name = Current.Text;
            Advance();
            return name;
        }

        return null;
    }

    /* ---- conditions ----------------------------------------------------------------- */

    private ConditionNode? ParseCondition() => ParseOr();

    private ConditionNode? ParseOr()
    {
        var operands = new List<ConditionNode?> { ParseAnd() };
        while (TryConsumeKeyword("or"))
        {
            operands.Add(ParseAnd());
        }

        return Combine(operands, LogicalOperator.Or);
    }

    private ConditionNode? ParseAnd()
    {
        var operands = new List<ConditionNode?> { ParseNot() };
        while (TryConsumeKeyword("and"))
        {
            operands.Add(ParseNot());
        }

        return Combine(operands, LogicalOperator.And);
    }

    private static ConditionNode? Combine(List<ConditionNode?> parts, LogicalOperator op)
    {
        if (parts.Count == 1)
        {
            return parts[0];
        }

        if (parts.Any(part => part is null))
        {
            return null;
        }

        var flattened = new List<ConditionNode>();
        foreach (var part in parts)
        {
            if (part is LogicalCondition logical && logical.Operator == op)
            {
                flattened.AddRange(logical.Operands);
            }
            else
            {
                flattened.Add(part!);
            }
        }

        return new LogicalCondition(op, flattened);
    }

    private ConditionNode? ParseNot()
    {
        ReaderStack.Ensure();

        if (TryConsumeKeyword("not"))
        {
            var operand = ParseNot();
            return operand is null ? null : new NotCondition(operand);
        }

        return ParsePrimary();
    }

    private ConditionNode? ParsePrimary()
    {
        if (AtSymbol("("))
        {
            if (NextIsSubQuery())
            {
                var sub = ParseParenthesizedSubQuery();
                var op = ParseComparisonOperator() ?? throw Error("expected a comparison operator after the subquery");
                var right = ParseOperandOrSubQuery();
                return right is null ? null : new ComparisonCondition(QueryOperand.Nested(sub), op, right);
            }

            Advance();
            var grouped = ParseCondition();
            ConsumeSymbol(")");
            return grouped;
        }

        if (TryConsumeKeyword("exists"))
        {
            var sub = ParseParenthesizedSubQuery();
            return new ComparisonCondition(QueryOperand.Nested(sub), ComparisonOperator.Exists);
        }

        return ParsePredicate();
    }

    private ConditionNode? ParsePredicate()
    {
        var start = position;
        var left = ParseOperand();
        if (left is null && position == start)
        {
            throw Error("expected a condition");
        }

        if (TryConsumeKeyword("is"))
        {
            bool negated = TryConsumeKeyword("not");
            ConsumeKeyword("null");
            if (left is null)
            {
                return null;
            }

            return IsEntity(left)
                ? EntityNullness(left, negated)
                : new ComparisonCondition(left, negated ? ComparisonOperator.IsNotNull : ComparisonOperator.IsNull);
        }

        bool notPrefixed = TryConsumeKeyword("not");

        if (TryConsumeKeyword("like"))
        {
            var pattern = ParseRequiredOperand();

            // The escape character travels on the comparison (decision 102), as the
            // character the query wrote; an escape that is not a string literal - a
            // parameter, which the grammar admits - is a fact about how the pattern reads
            // that the caller would supply, which the representation does not carry.
            string? escape = null;
            if (TryConsumeKeyword("escape"))
            {
                if (Current.Kind != TokenKind.String)
                {
                    unread ??= (
                        $"the escape '{Current.Text}' of a like, which is not a string literal; the query representation carries the escape as a character the query states",
                        null);
                    Advance();
                    return null;
                }

                escape = Current.Text;
                Advance();
            }

            if (left is null || pattern is null)
            {
                return null;
            }

            ConditionNode like = new ComparisonCondition(left, ComparisonOperator.Like, pattern, escape);
            return notPrefixed ? new NotCondition(like) : like;
        }

        if (TryConsumeKeyword("in"))
        {
            // The grammar of Jakarta Persistence 3.2 puts a collection-valued input
            // parameter in IN's place itself, without parentheses; both implementations also
            // take it parenthesized, so both spellings are read as the same collection
            // parameter (decision 083).
            if (Current.Kind == TokenKind.Parameter)
            {
                var bound = ReadParameter(isCollection: true);
                if (bound is null || left is null)
                {
                    return null;
                }

                ConditionNode bare = new ComparisonCondition(left, ComparisonOperator.In, QueryOperand.Bound(bound));
                return notPrefixed ? new NotCondition(bare) : bare;
            }

            if (!AtSymbol("("))
            {
                throw Error("expected '(' after 'in'");
            }

            QueryOperand? members;
            if (NextIsSubQuery())
            {
                members = QueryOperand.Nested(ParseParenthesizedSubQuery());
            }
            else if (Next.Kind == TokenKind.Parameter && Ahead(2) is { Kind: TokenKind.Symbol, Text: ")" })
            {
                Advance();
                var bound = ReadParameter(isCollection: true);
                ConsumeSymbol(")");
                members = bound is null ? null : QueryOperand.Bound(bound);
            }
            else
            {
                Advance();
                members = ParseValueList();
                ConsumeSymbol(")");
            }

            if (left is null || members is null)
            {
                return null;
            }

            ConditionNode inNode = new ComparisonCondition(left, ComparisonOperator.In, members);
            return notPrefixed ? new NotCondition(inNode) : inNode;
        }

        if (TryConsumeKeyword("between"))
        {
            var low = ParseRequiredOperand();
            ConsumeKeyword("and");
            var high = ParseRequiredOperand();
            if (left is null || low is null || high is null)
            {
                return null;
            }

            Report(ConversionRecordKind.Convention, "A between predicate was rewritten as a pair of comparisons (rule Q14).", QueryFeature.Filtering);

            ConditionNode pair = new LogicalCondition(LogicalOperator.And,
            [
                new ComparisonCondition(left, ComparisonOperator.GreaterThanOrEqual, Compared(low)),
                new ComparisonCondition(left, ComparisonOperator.LessThanOrEqual, Compared(high)),
            ]);

            return notPrefixed ? new NotCondition(pair) : pair;
        }

        if (notPrefixed)
        {
            throw Error("expected 'like', 'in' or 'between' after 'not'");
        }

        var op = ParseComparisonOperator();
        if (op is null)
        {
            return null;
        }

        // all, any or some between the operator and a subquery: a quantified comparison
        // (decision 119), standard JPQL. Nothing but a subquery follows the quantifier.
        if (TryConsumeQuantifier(out var quantifier, out var word))
        {
            if (!(AtSymbol("(") && NextIsSubQuery()))
            {
                throw Error($"expected a subquery after '{word}'");
            }

            var subQuery = QueryOperand.Nested(ParseParenthesizedSubQuery());
            if (left is null)
            {
                return null;
            }

            if (QuantifiedComparisons.RewriteNote(op.Value, quantifier) is { } note)
            {
                Report(ConversionRecordKind.Convention, note, QueryFeature.Subquery);
            }

            return ComparisonCondition.Quantified(left, op.Value, quantifier, subQuery);
        }

        var beforeRight = position;
        var right = ParseOperandOrSubQuery();
        if (right is null && position == beforeRight)
        {
            throw Error("expected a value, an attribute or a subquery");
        }

        if (left is null || right is null)
        {
            return null;
        }

        return TryReadEntityComparison(left, op.Value, right, out var entityComparison)
            ? entityComparison
            : new ComparisonCondition(Compared(left), op.Value, Compared(right));
    }

    /// <summary>
    /// A comparison that names a whole entity rather than a value - an identification
    /// variable, or a single-valued association reached from one. <c>p.customer = c</c> says
    /// the reference points at the row, which is the equality of the reference's foreign key
    /// columns with the key they reference, and is read as that, derived from the relation the
    /// way a join along the association is (decision 101); <c>&lt;&gt;</c> is its negation. Any
    /// other comparison of an entity - with a value, a parameter, another kind of row, or
    /// over a relation whose columns nobody states - is not read: the representation has no
    /// operand for an entity, and read as a column it came out as <c>c.*</c>, which no target
    /// parses. False where neither side names an entity.
    /// </summary>
    private bool TryReadEntityComparison(QueryOperand left, ComparisonOperator op, QueryOperand right, out ConditionNode? condition)
    {
        condition = null;
        if (!IsEntity(left) && !IsEntity(right))
        {
            return false;
        }

        if (op is ComparisonOperator.Equal or ComparisonOperator.NotEqual
            && (ReferenceEquality(left, right) ?? ReferenceEquality(right, left)) is { } equalities)
        {
            condition = op == ComparisonOperator.Equal ? equalities : new NotCondition(equalities);
            return true;
        }

        unread ??= ($"a comparison of '{Spelling(left)}' with '{Spelling(right)}' that names a whole entity rather than a value, which the query representation carries only as a single-valued association compared with the row it points at", null);
        return true;

        static string Spelling(QueryOperand operand)
            => operand is { IsColumn: true, Property: "*" } ? operand.Table! : operand.ToString();
    }

    /// <summary>An identification variable standing alone, or an association of the entity behind one - a whole entity either way.</summary>
    private bool IsEntity(QueryOperand operand)
        => operand is { IsColumn: true, IsAggregate: false, Table: { } alias }
           && aliases.TryGetValue(alias, out var map)
           && (operand.Property == "*"
               || (map is not null
                   && map.Relations.Any(r => string.Equals(r.SourceNavigationProperty, operand.Property, StringComparison.OrdinalIgnoreCase))
                   && !map.PropertyMaps.Any(p => !ColumnMember.IsNavigation(map, p)
                       && string.Equals(p.ColumnName ?? p.Property.Name, operand.Property, StringComparison.OrdinalIgnoreCase))));

    /// <summary>
    /// The equalities a single-valued association compared with a row stands for, or null
    /// where the path is not such an association, the row is not the entity it leads to, or
    /// no columns are stated on either side of the relation.
    /// </summary>
    private ConditionNode? ReferenceEquality(QueryOperand path, QueryOperand row)
    {
        if (path is not { IsColumn: true, IsAggregate: false, Table: { } holder } || path.Property == "*"
            || row is not { IsColumn: true, IsAggregate: false, Property: "*", Table: { } rowAlias }
            || !aliases.TryGetValue(holder, out var owner) || owner is null
            || !aliases.TryGetValue(rowAlias, out var target) || target is null)
        {
            return null;
        }

        var relation = owner.Relations.FirstOrDefault(r =>
            r.Cardinality is Cardinality.ManyToOne or Cardinality.OneToOne
            && string.Equals(r.SourceNavigationProperty, path.Property, StringComparison.OrdinalIgnoreCase));
        if (relation is null || !ReferenceEquals(MapFor(relation.TargetEntity), target))
        {
            return null;
        }

        var pairs = ColumnPairsOf(relation, owner, target);
        return pairs.Count == 0 ? null : AssociationCondition(relation, pairs, holder, rowAlias, written: null);
    }

    /// <summary>
    /// <c>is null</c> or <c>is not null</c> over a whole entity. Over a single-valued
    /// association that owns its foreign key - <c>p.customer is null</c> - it is the nullness
    /// of the key's columns, which the relation states the way a join along the association
    /// takes them (decision 101): every column null, or every column not null, a conjunction
    /// over a composite key. Read as a column, the association came out under its own name,
    /// a column no table has. Nothing else is read: the reference of an inverse side is the
    /// absence of a row on the side holding the key, a collection is never null, the whole
    /// row of an identification variable has no column of its own, and a relation whose
    /// columns nobody states leaves nothing to test - each refused by name, never guessed.
    /// </summary>
    private ConditionNode? EntityNullness(QueryOperand path, bool negated)
    {
        var test = negated ? "is not null" : "is null";
        if (path.Property == "*")
        {
            unread ??= ($"the test '{path.Table} {test}' of the whole row of an identification variable, which the query representation carries only as a test of a column of that row", null);
            return null;
        }

        var spelling = $"{path.Table}.{path.Property}";
        var relation = aliases[path.Table!]!.Relations.First(r =>
            string.Equals(r.SourceNavigationProperty, path.Property, StringComparison.OrdinalIgnoreCase));

        var why = relation switch
        {
            { Cardinality: Cardinality.OneToMany or Cardinality.ManyToMany } =>
                "a collection, which is never null and whose emptiness the query representation does not test",
            { Role: RelationRole.Inverse } =>
                "a reference whose foreign key the other side holds, so its nullness is the absence of a row there, which is not derived",
            { ColumnPairs.Count: 0 } =>
                "a reference whose foreign key columns neither the relation states nor the database catalog supplied, so no column was there to test",
            _ => null,
        };

        if (why is not null)
        {
            unread ??= ($"the test '{spelling} {test}' of {why}", null);
            return null;
        }

        var op = negated ? ComparisonOperator.IsNotNull : ComparisonOperator.IsNull;
        var conjuncts = relation.ColumnPairs
            .Select(pair => (ConditionNode)new ComparisonCondition(
                QueryOperand.Column(path.Table, pair.Source.ColumnName ?? pair.Source.Property.Name),
                op))
            .ToList();

        return conjuncts.Count == 1 ? conjuncts[0] : new LogicalCondition(LogicalOperator.And, conjuncts);
    }

    private QueryOperand? ParseRequiredOperand()
    {
        var before = position;
        var operand = ParseOperand();
        if (operand is null && position == before)
        {
            throw Error("expected a value or an attribute");
        }

        return operand;
    }

    private QueryOperand? ParseValueList()
    {
        var values = new List<QueryOperand>();
        bool carried = true;

        do
        {
            if (AtKeyword("null"))
            {
                unread ??= ("null among the values of an in list, which is no value the query representation carries", null);
                Advance();
                carried = false;
                continue;
            }

            var before = position;
            var element = ParseOperand();
            if (position == before)
            {
                throw Error("expected a value");
            }

            // A scalar parameter stands among the values (decision 102); its scalar comes
            // from the left side of in through the builder's parameter gate.
            if (element is not null && element.IsParameter)
            {
                values.Add(element);
                continue;
            }

            if (element is null)
            {
                unread ??= ("an element of an in list that is not a literal", null);
                carried = false;
                continue;
            }

            if (!element.IsConstant || element.Function is not null)
            {
                unread ??= ($"'{element}' among the values of an in list, which is not a literal", null);
                carried = false;
                continue;
            }

            values.Add(element);
        }
        while (TryConsumeSymbol(","));

        return carried && values.Count > 0 ? QueryOperand.ValueList([.. values.Select(Compared)]) : null;
    }

    private ComparisonOperator? ParseComparisonOperator()
    {
        if (Current.Kind != TokenKind.Symbol)
        {
            return null;
        }

        ComparisonOperator? op = Current.Text switch
        {
            "=" => ComparisonOperator.Equal,
            "<>" or "!=" => ComparisonOperator.NotEqual,
            ">" => ComparisonOperator.GreaterThan,
            ">=" => ComparisonOperator.GreaterThanOrEqual,
            "<" => ComparisonOperator.LessThan,
            "<=" => ComparisonOperator.LessThanOrEqual,
            _ => null,
        };

        if (op is not null)
        {
            Advance();
        }

        return op;
    }

    /// <summary>
    /// Whether the parenthesis the reader stands at opens a subquery: a query follows it, or -
    /// where the dialect reads parenthesized operands - the first operand of a set operation
    /// in parentheses of its own, <c>((A) except (B))</c>. The second shape is told from a
    /// parenthesized expression that begins with a scalar subquery, <c>((select …) + 1)</c>,
    /// by what follows the operand: a set operator and nothing else.
    /// </summary>
    private bool NextIsSubQuery()
    {
        if (StartsQuery(Next))
        {
            return true;
        }

        if (!ReadsParenthesizedSetOperands || !IsSymbol(Next, "("))
        {
            return false;
        }

        var first = position + 1;
        var query = first;
        while (query < tokens.Count && IsSymbol(tokens[query], "("))
        {
            query++;
        }

        if (query >= tokens.Count || !StartsQuery(tokens[query]))
        {
            return false;
        }

        var depth = 0;
        for (var i = first; i < tokens.Count - 1; i++)
        {
            if (IsSymbol(tokens[i], "("))
            {
                depth++;
            }
            else if (IsSymbol(tokens[i], ")") && --depth == 0)
            {
                return IsSetOperator(tokens[i + 1]);
            }
        }

        return false;
    }

    private static bool StartsQuery(Token token)
        => token.Kind == TokenKind.Identifier
           && (string.Equals(token.Text, "select", StringComparison.OrdinalIgnoreCase)
               || string.Equals(token.Text, "from", StringComparison.OrdinalIgnoreCase));

    private static bool IsSymbol(Token token, string symbol) => token.Kind == TokenKind.Symbol && token.Text == symbol;

    private static bool IsSetOperator(Token token)
        => token.Kind == TokenKind.Identifier
           && (string.Equals(token.Text, "union", StringComparison.OrdinalIgnoreCase)
               || string.Equals(token.Text, "intersect", StringComparison.OrdinalIgnoreCase)
               || string.Equals(token.Text, "except", StringComparison.OrdinalIgnoreCase));

    private SubQueryInstruction ParseParenthesizedSubQuery()
    {
        ConsumeSymbol("(");
        var sub = ParseSubQuery();
        ConsumeSymbol(")");
        return sub;
    }

    private SubQueryInstruction ParseSubQuery()
    {
        var enclosingAlias = sourceAlias;
        var enclosing = new Dictionary<string, EntityMap?>(aliases, StringComparer.OrdinalIgnoreCase);

        // Two scopes, as for a definition body: the inner one is a member, and a set operator
        // after it composes the members into the outer one (decision 120) - a subquery whose
        // body is a set operation. Without an operator the inner scope is all there is, and
        // the double wrapping is what every reader of a body unwraps.
        queryBuilder.Push();
        queryBuilder.Push();
        ParseSetChain();
        queryBuilder.Pop();

        sourceAlias = enclosingAlias;
        aliases = enclosing;

        return queryBuilder.PopOperand();
    }

    /* ---- operands ------------------------------------------------------------------- */

    /// <summary>
    /// An operand, which since decision 107 is an expression over the primary operands:
    /// the additive level - <c>+</c>, <c>-</c> and the concatenation <c>||</c> of Jakarta
    /// Persistence 3.2 - over the multiplicative one, over the primaries. A null anywhere
    /// sinks the whole operand after every token of it has been consumed, so that the
    /// clause refuses by name.
    /// </summary>
    private QueryOperand? ParseOperand()
    {
        var left = ParseMultiplicative();

        while (Current.Kind == TokenKind.Symbol && Current.Text is "+" or "-" or "||")
        {
            var op = Current.Text switch
            {
                "+" => ExpressionOperator.Add,
                "-" => ExpressionOperator.Subtract,
                _ => ExpressionOperator.Concat,
            };
            Advance();

            var right = ParseMultiplicative();
            left = Combine(op, left, right);
        }

        return left;
    }

    private QueryOperand? ParseMultiplicative()
    {
        var left = ParsePrimaryOperand();

        while (Current.Kind == TokenKind.Symbol && Current.Text is "*" or "/" or "%")
        {
            var op = Current.Text switch
            {
                "*" => ExpressionOperator.Multiply,
                "/" => ExpressionOperator.Divide,
                _ => ExpressionOperator.Modulo,
            };
            Advance();

            var right = ParsePrimaryOperand();
            left = Combine(op, left, right);
        }

        return left;
    }

    private QueryOperand? Combine(ExpressionOperator op, QueryOperand? left, QueryOperand? right)
    {
        if (left is null || right is null || !IsLeaf(left) || !IsLeaf(right))
        {
            return null;
        }

        return QueryOperand.Computed(QueryExpression.Binary(op, left, right));
    }

    /// <summary>A leaf of an expression: a collection parameter has no place in one (decision 107), and the factory would refuse it; refused here first, by name.</summary>
    private bool IsLeaf(QueryOperand operand)
    {
        if (operand.IsValueList || operand.Parameter?.IsCollection == true)
        {
            unread ??= ($"the collection '{operand}' inside an expression, which no target computes with", QueryFeature.Expression);
            return false;
        }

        return true;
    }

    private QueryOperand? ParsePrimaryOperand()
    {
        ReaderStack.Ensure();

        if (Current.Kind == TokenKind.String)
        {
            var text = Current.Text;
            Advance();
            return QueryOperand.Value(QueryConstant.Of(text, ScalarType.String));
        }

        if (Current.Kind == TokenKind.Number)
        {
            var text = Current.Text;
            Advance();
            return QueryOperand.Value(NumberConstant(text));
        }

        if (AtSymbol("-") && Next.Kind == TokenKind.Number)
        {
            Advance();
            var text = "-" + Current.Text;
            Advance();
            return QueryOperand.Value(NumberConstant(text));
        }

        if (AtSymbol("{"))
        {
            return ParseJdbcEscape();
        }

        // A parenthesis opens a scalar subquery standing as a leaf of an expression, or a
        // grouped expression (decision 107).
        if (AtSymbol("("))
        {
            if (NextIsSubQuery())
            {
                return QueryOperand.Nested(ParseParenthesizedSubQuery());
            }

            Advance();
            var grouped = ParseOperand();
            ConsumeSymbol(")");
            return grouped;
        }

        if (Current.Kind == TokenKind.Parameter)
        {
            return ReadParameter() is { } parameter ? QueryOperand.Bound(parameter) : null;
        }

        if (Current.Kind != TokenKind.Identifier)
        {
            return null;
        }

        if (string.Equals(Current.Text, "true", StringComparison.OrdinalIgnoreCase)
            || string.Equals(Current.Text, "false", StringComparison.OrdinalIgnoreCase))
        {
            var text = Current.Text.ToLowerInvariant();
            Advance();
            return QueryOperand.Value(QueryConstant.Of(text, ScalarType.Bool));
        }

        if (AtKeyword("null"))
        {
            Advance();
            return null;
        }

        if (AtKeyword("case"))
        {
            return ParseCase();
        }

        // The current moment: a keyword-like identifier without parentheses in JPQL.
        if (string.Equals(Current.Text, "current_timestamp", StringComparison.OrdinalIgnoreCase)
            && Next is not { Kind: TokenKind.Symbol, Text: "(" })
        {
            Advance();
            return QueryOperand.Computed(QueryExpression.Call(QueryFunction.CurrentTimestamp, []));
        }

        if (IsAggregate(Current.Text) && Next is { Kind: TokenKind.Symbol, Text: "(" })
        {
            return ParseAggregate();
        }

        if (string.Equals(Current.Text, "extract", StringComparison.OrdinalIgnoreCase) && Next is { Kind: TokenKind.Symbol, Text: "(" })
        {
            return ParseExtract();
        }

        if (Next is { Kind: TokenKind.Symbol, Text: "(" })
        {
            return ParseFunctionCall();
        }

        var parts = ParseDottedName("expected an attribute reference");

        // A bare identification variable is the whole entity - the projection reads it as
        // rule Q3's absence of a projection, count(c) as the count of its key.
        if (parts.Count == 1)
        {
            return aliases.ContainsKey(parts[0])
                ? QueryOperand.Column(parts[0], "*")
                : QueryOperand.Column(null, ColumnFor(null, parts[0]));
        }

        if (parts.Count == 2)
        {
            return QueryOperand.Column(parts[0], ColumnFor(parts[0], parts[1]));
        }

        return ReadPathOperand(parts);
    }

    /* ---- expressions (decision 107) --------------------------------------------------- */

    /// <summary>
    /// Whether the row of the root may be absent in this body: a right or a full join brings
    /// rows the root has no counterpart in.
    /// </summary>
    private bool rootMayBeAbsent;

    /// <summary>
    /// An aggregate over a bare identification variable: count(c) counts the rows that have
    /// c, as the providers write it - over the variable's key, measured by the claims tests
    /// <c>CountOverAJoinVariableClaimsTest</c> and <c>NHibernate/NHibernateHqlProviderTest</c> -,
    /// so a row a left join brought without c counts 0, not 1. COUNT(*) where the variable's
    /// row cannot be absent - the root outside a right or a full join -, which counts the same
    /// rows; the first column of the key otherwise, which a present row never holds NULL in. A
    /// variable whose key is not known is refused by name. count(distinct c) counts the
    /// distinct rows of c, which are its distinct keys: over a key of one column it is the
    /// distinct count of that column, as the providers write it (decision 243). Over a key of
    /// more columns, and any other aggregate over a bare variable, the whole-row operand
    /// stays, which the gate refuses (decisions 073 and 102).
    /// </summary>
    private QueryOperand AggregateOfVariable(string? variable, string function, bool distinct)
    {
        var whole = QueryOperand.Column(null, "*", function, distinct);
        if (function != "COUNT"
            || variable is null
            || (!distinct && !rootMayBeAbsent && string.Equals(variable, sourceAlias, StringComparison.OrdinalIgnoreCase)))
        {
            return whole;
        }

        if (distinct)
        {
            return aliases.TryGetValue(variable, out var counted) && counted?.PrimaryKey?.Parts is [{ PropertyMap: var only }]
                ? QueryOperand.Column(variable, only.ColumnName ?? only.Property.Name, function, distinct)
                : whole;
        }

        var key = aliases.TryGetValue(variable, out var map) ? map?.PrimaryKey?.Parts : null;
        if (key is not { Count: > 0 })
        {
            Report(ConversionRecordKind.Failure,
                $"The count of '{variable}' counts the rows that have it, which is a count over its key, and the key of the entity behind it is not known, so no target could count the same; no artifact was generated.",
                QueryFeature.Aggregation);
            return whole;
        }

        var column = key[0].PropertyMap;
        return QueryOperand.Column(variable, column.ColumnName ?? column.Property.Name, function, distinct);
    }

    /// <summary>
    /// One of the five aggregates: over the whole row (<c>count(*)</c>, or the count of an
    /// identification variable, which is JPQL's spelling), over an attribute, or over an
    /// expression (decision 107), with <c>distinct</c> inside the function as the modifier
    /// of the aggregate (decision 102).
    /// </summary>
    private QueryOperand? ParseAggregate()
    {
        var function = Current.Text.ToUpperInvariant();
        Advance();
        Advance();
        var distinct = TryConsumeKeyword("distinct");

        QueryOperand? aggregated;
        if (TryConsumeSymbol("*"))
        {
            aggregated = QueryOperand.Column(null, "*", function, distinct);
        }
        else
        {
            var argument = ParseOperand();
            if (argument is null || !IsLeaf(argument))
            {
                aggregated = null;
            }
            else if (argument.IsAggregate)
            {
                // max(sum(x)): the operand holds one aggregate, so rebuilt under the outer
                // function it would lose the inner one and compute another value. No target
                // writes an aggregate over an aggregate (decision 107); refused here, in the
                // words of the template's gate, which sees only one inside an expression.
                Report(ConversionRecordKind.Failure,
                    $"The aggregate {function} stands over '{argument}', which is an aggregate itself, and no target writes an aggregate over an aggregate; no artifact was generated.",
                    QueryFeature.Expression);
                aggregated = argument;
            }
            else if (argument is { IsColumn: true, IsAggregate: false, Property: "*" })
            {
                aggregated = AggregateOfVariable(argument.Table, function, distinct);
            }
            else if (argument.IsColumn)
            {
                aggregated = QueryOperand.Column(argument.Table, argument.Property!, function, distinct);
            }
            else if (argument.IsConstant)
            {
                aggregated = QueryOperand.Value(argument.Constant!, function);
            }
            else if (argument.IsParameter)
            {
                aggregated = QueryOperand.Bound(argument.Parameter!, function);
            }
            else if (argument.IsExpression)
            {
                aggregated = QueryOperand.Computed(argument.Expression!, function, distinct);
            }
            else
            {
                unread ??= ($"an aggregate over '{argument}'", QueryFeature.Aggregation);
                aggregated = null;
            }
        }

        ConsumeSymbol(")");

        // An average of an implementation that averages a whole number in floating point is
        // read as the SQL it writes (decision 161), over a window too.
        if (aggregated is not null && AveragesWholeNumbersInFloatingPoint && SqlAverage.IsAverage(aggregated))
        {
            aggregated = InFloatingPoint(aggregated);
        }

        // An aggregate over a window is HQL's (decision 161); JPQL has no window.
        if (aggregated is not null && ReadsHqlFunctions && AtKeyword("over"))
        {
            return aggregated.IsAggregate ? ParseWindowAggregate(aggregated) : null;
        }

        return aggregated;
    }

    /// <summary>
    /// The standard <c>trim([leading | trailing | both] [char] from x)</c> of Jakarta
    /// Persistence 3.2 where the character is a space or left out: <c>trailing</c> is
    /// <see cref="QueryFunction.TrimEnd"/> (decision 169), <c>both</c> or no specification
    /// the plain <see cref="QueryFunction.Trim"/>. Another character, and <c>leading</c>,
    /// the vocabulary does not carry, so the call is refused by name.
    /// </summary>
    private QueryOperand? ParseTrim()
    {
        Advance();
        ConsumeSymbol("(");

        var specification = "both";
        if (Current.Kind == TokenKind.Identifier && Current.Text.ToLowerInvariant() is "leading" or "trailing" or "both")
        {
            specification = Current.Text.ToLowerInvariant();
            Advance();
        }

        string? character = null;
        if (Current.Kind == TokenKind.String)
        {
            character = Current.Text;
            Advance();
        }

        ConsumeKeyword("from");
        var argument = ParseOperand();
        ConsumeSymbol(")");

        if (argument is null || !IsLeaf(argument))
        {
            return null;
        }

        if (specification == "leading" || character is not null && character != " ")
        {
            unread ??= ($"trim({specification}{(character is null ? string.Empty : $" '{character}'")} from …), a trimming the vocabulary of expressions does not carry", QueryFeature.Expression);
            return null;
        }

        return QueryOperand.Computed(QueryExpression.Call(specification == "trailing" ? QueryFunction.TrimEnd : QueryFunction.Trim, [argument]));
    }

    /// <summary>
    /// The standard <c>extract(year from x)</c> of Jakarta Persistence 3.2 for the parts of
    /// a date the vocabulary names; Hibernate's own <c>year(x)</c> is not read in a JPQL
    /// unit, because EclipseLink does not know it (decision 107).
    /// </summary>
    private QueryOperand? ParseExtract()
    {
        Advance();
        ConsumeSymbol("(");

        if (Current.Kind != TokenKind.Identifier)
        {
            throw Error("expected the field of extract");
        }

        var field = Current.Text.ToLowerInvariant();
        Advance();
        ConsumeKeyword("from");
        var argument = ParseOperand();
        ConsumeSymbol(")");

        if (argument is null || !IsLeaf(argument))
        {
            return null;
        }

        QueryFunction? function = field switch
        {
            "year" => QueryFunction.Year,
            "month" => QueryFunction.Month,
            "day" => QueryFunction.Day,
            _ => null,
        };

        if (function is null)
        {
            unread ??= ($"extract({field} from …), a field outside the vocabulary of expressions the query representation carries", QueryFeature.Expression);
            return null;
        }

        return QueryOperand.Computed(QueryExpression.Call(function.Value, [argument]));
    }

    /// <summary>
    /// A call of a function under its JPQL name (decision 107): the vocabulary in lower
    /// case, <c>concat</c> of any number of arguments nested, <c>mod</c> as the modulo. A
    /// name outside the vocabulary - Hibernate's <c>year</c>, <c>replace</c>, <c>size</c> -
    /// is consumed to its closing parenthesis and refused by name.
    /// </summary>
    private QueryOperand? ParseFunctionCall()
    {
        var name = Current.Text.ToLowerInvariant();
        var line = Current.Line;
        var column = Current.Column;

        switch (name)
        {
            case "cast":
                return ParseCast();
            case "trim" when Ahead(2) is { Kind: TokenKind.Identifier } specification
                             && specification.Text.ToLowerInvariant() is "leading" or "trailing" or "both"
                             || Ahead(3) is { Kind: TokenKind.Identifier, Text: var from } && from.Equals("from", StringComparison.OrdinalIgnoreCase):
                return ParseTrim();
            case "row_number" or "rank" or "dense_rank" when ReadsHqlFunctions:
                return ParseWindow(name);
            case "listagg" when ReadsHqlFunctions:
                return ParseListAggregate();
            case "timestampadd" or "timestampdiff" when ReadsHqlFunctions:
                return ParseDateFunction(name == "timestampadd" ? QueryFunction.DateAdd : QueryFunction.DateDiff);
            case "size":
                return ParseSize();
        }

        Advance();
        ConsumeSymbol("(");

        var arguments = new List<QueryOperand>();
        var carried = true;
        if (!AtSymbol(")"))
        {
            do
            {
                var start = position;
                var argument = ParseOperand();
                if (argument is null && position == start)
                {
                    throw new JpqlParseError(line, column, $"expected an argument of {name}");
                }

                if (argument is null || !IsLeaf(argument))
                {
                    carried = false;
                    continue;
                }

                arguments.Add(argument);
            }
            while (TryConsumeSymbol(","));
        }

        ConsumeSymbol(")");

        if (!carried)
        {
            return null;
        }

        switch (name)
        {
            case "concat":
                if (arguments.Count < 2)
                {
                    unread ??= ($"concat with {arguments.Count} argument(s), which takes at least two", QueryFeature.Expression);
                    return null;
                }

                return arguments.Skip(1).Aggregate(arguments[0], (left, right) => QueryOperand.Computed(QueryExpression.Binary(ExpressionOperator.Concat, left, right)));

            case "mod":
                if (arguments.Count != 2)
                {
                    unread ??= ($"mod with {arguments.Count} argument(s), which takes two", QueryFeature.Expression);
                    return null;
                }

                return QueryOperand.Computed(QueryExpression.Binary(ExpressionOperator.Modulo, arguments[0], arguments[1]));

            case "substring":
                // The two-argument form takes the rest of the text; the model carries three
                // arguments and the length of the text selects the same characters.
                if (arguments.Count == 2)
                {
                    arguments.Add(QueryOperand.Computed(QueryExpression.Call(QueryFunction.Length, [arguments[0]])));
                }

                return Call(QueryFunction.Substring, arguments, name);
        }

        QueryFunction? function = name switch
        {
            "upper" => QueryFunction.Upper,
            "lower" => QueryFunction.Lower,
            "trim" => QueryFunction.Trim,
            "length" => QueryFunction.Length,
            "coalesce" => QueryFunction.Coalesce,
            "abs" => QueryFunction.Abs,
            "current_timestamp" => QueryFunction.CurrentTimestamp,
            "round" => QueryFunction.Round,
            "sqrt" => QueryFunction.Sqrt,
            _ => null,
        };

        if (function is null)
        {
            unread ??= ($"the function {name}, which is outside the vocabulary of expressions the query representation carries", QueryFeature.Expression);
            return null;
        }

        return Call(function.Value, arguments, name);
    }

    /// <summary>
    /// <c>size(c.orders)</c>, the number of elements of a collection of the row (Jakarta
    /// Persistence 3.2, §4.6.17.2.2): the count of the rows the relation reaches, read as the
    /// correlated scalar subquery the implementations write for it (decision 243) -
    /// <c>(select count(*) from Order orders where orders.customer = c)</c>, the condition
    /// derived from the relation as a join along the path is (decision 101). The rows of the
    /// subquery take the name of the collection, the one name the source gave them. What a
    /// join along the path is refused for refuses the count too.
    /// </summary>
    private QueryOperand? ParseSize()
    {
        Advance();
        ConsumeSymbol("(");
        var parts = ParseDottedName("expected the collection whose size is taken");
        ConsumeSymbol(")");

        var path = string.Join('.', parts);
        if (parts.Count < 2 || !aliases.ContainsKey(parts[0]))
        {
            unread ??= ($"size({path}), which names no collection of a row the query ranges over", QueryFeature.Subquery);
            return null;
        }

        var counted = parts[^1];
        if (aliases.ContainsKey(counted))
        {
            unread ??= ($"size({path}), whose collection has the name of an alias the query declares, so the rows it counts have no name of their own", QueryFeature.Subquery);
            return null;
        }

        var association = ResolveAssociation(parts, out var failure);
        if (association is null)
        {
            unread ??= ($"size({path}), whose rows could not be derived from the mapping: {failure}", QueryFeature.Subquery);
            return null;
        }

        if (association.Relation.Cardinality is not (Cardinality.OneToMany or Cardinality.ManyToMany))
        {
            unread ??= ($"size({path}), which names a reference, not a collection", QueryFeature.Subquery);
            return null;
        }

        queryBuilder.Push();
        queryBuilder.Push();
        queryBuilder.From(TableFor(association.Target, association.Relation.TargetEntity), counted);
        queryBuilder.Where(AssociationCondition(association.Relation, association.Pairs, association.PathAlias, counted, null));
        queryBuilder.Project(counted, "*", null, "COUNT", false);
        queryBuilder.Pop();
        return QueryOperand.Nested(queryBuilder.PopOperand());
    }

    /// <summary>
    /// Whether the dialect reads the functions HQL 7.4 adds over JPQL and the vocabulary
    /// carries (decision 113): <c>timestampadd</c> and <c>timestampdiff</c>, the ranking
    /// functions over a window, and <c>listagg</c>. Standard JPQL has none of them, so the
    /// shared parser reads none; Hibernate's profile says it does - the same hook as
    /// <see cref="ReadsIntermediateResults"/>.
    /// </summary>
    protected virtual bool ReadsHqlFunctions => false;

    /// <summary>
    /// Whether the implementation averages a whole number in floating point (decision 161):
    /// Hibernate 7.4.5 writes avg(x) over one as avg(cast(x as float(53))), which does not cut
    /// the quotient off as SQL's AVG does, so its average over a whole number is read as SQL's
    /// AVG over the value converted into a double. EclipseLink writes SQL's AVG.
    /// </summary>
    protected virtual bool AveragesWholeNumbersInFloatingPoint => false;

    /// <summary>
    /// An average as the implementation computes it, which over a whole number differs from
    /// SQL's (<see cref="AveragesWholeNumbersInFloatingPoint"/>), so the scalar of what it
    /// averages decides how it is read; where the mapping states none, the average is refused
    /// by name rather than read as a value it may not be (decision 053).
    /// </summary>
    private QueryOperand InFloatingPoint(QueryOperand average)
    {
        var scalar = SqlAverage.ScalarOf(average.Bare(), ColumnMapping);
        if (scalar is null)
        {
            Report(ConversionRecordKind.Failure,
                $"The average '{average}' ranges over a value whose number neither the mapping nor a definition states, and HQL averages a whole number in floating point and any other number as SQL does; no artifact was generated.",
                QueryFeature.Aggregation);
            return average;
        }

        return SqlAverage.InFloatingPoint(average, scalar);
    }

    /// <summary>
    /// The number a column holds: through the entity behind its alias - the source's where it
    /// has none -, or, behind the alias of a definition, the scalar of the value the definition
    /// projects under the column's name (decision 161).
    /// </summary>
    private ColumnNumber? ColumnMapping(QueryOperand column)
    {
        var alias = column.Table ?? sourceAlias;
        if (aliases.TryGetValue(alias, out var map) && map is not null)
        {
            return ColumnNumber.Of(ColumnMember.TypedBy(map, column.Property!));
        }

        return definitionOfAlias.TryGetValue(alias, out var definition)
               && definitionColumns.TryGetValue(definition, out var columns)
               && columns.TryGetValue(column.Property!, out var scalar)
            ? new ColumnNumber(scalar, null)
            : null;
    }

    /// <summary>The definition an alias names, where it names one (decision 112).</summary>
    private readonly Dictionary<string, string> definitionOfAlias = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>The scalar of every column of every definition, as its leftmost select projects it - what an average over such a column needs (decision 161).</summary>
    private readonly Dictionary<string, Dictionary<string, ScalarType?>> definitionColumns = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Records which definition, if any, the alias of a row source names.</summary>
    private void BindDefinition(string alias, string source)
    {
        if (aliases.GetValueOrDefault(alias) is null && queryBuilder.Defines(source))
        {
            definitionOfAlias[alias] = source;
        }
        else
        {
            definitionOfAlias.Remove(alias);
        }
    }

    /// <summary>The scalar of each column the body of a definition projects, typed in the body's own scope.</summary>
    private Dictionary<string, ScalarType?> ColumnsOf(SubQueryInstruction body)
    {
        IReadOnlyList<QueryInstruction> select = body.Instructions;
        while (select is [SubQueryInstruction or SetOperationInstruction])
        {
            select = select[0] is SetOperationInstruction set ? set.Left.Instructions : ((SubQueryInstruction)select[0]).Instructions;
        }

        var columns = new Dictionary<string, ScalarType?>(StringComparer.OrdinalIgnoreCase);
        foreach (var projection in select.OfType<ProjectInstruction>())
        {
            if ((projection.Alias ?? (projection.Operand.IsColumn ? projection.Operand.Property : null)) is { } name)
            {
                columns[name] = SqlAverage.ScalarOf(projection.Operand, ColumnMapping);
            }
        }

        return columns;
    }

    /// <summary>
    /// <c>cast(x as type)</c> of Jakarta Persistence 3.2 (decision 113): the five types the
    /// specification names - Integer, Long, Float, Double and String - in any case, which are
    /// the five scalars the vocabulary converts into. Over an average, the conversions the JPQL
    /// writers write to restore SQL's average are read back as that average (decision 161):
    /// Hibernate's Integer, Long and BigDecimal(p,s), EclipseLink's INTEGER, BIGINT and
    /// DECIMAL(p,s), the last two names of SQL Server's types, which EclipseLink hands through.
    /// A string converted into a temporal type is the constant the JPQL writers write that way
    /// (decision 235, <see cref="TemporalCast"/>), a decimal constant converted into the decimal
    /// T-SQL types it as is that constant (decision 260), and a parameter converted into a time
    /// of day is that parameter, typed (decision 236). Any other type is refused by name.
    /// </summary>
    private QueryOperand? ParseCast()
    {
        Advance();
        ConsumeSymbol("(");
        var value = ParseOperand();
        ConsumeKeyword("as");

        if (Current.Kind != TokenKind.Identifier)
        {
            throw Error("expected the name of a type after 'as'");
        }

        var type = Current.Text;
        Advance();

        // A size - BigDecimal(38,6), DECIMAL(38,6) -, the scale none where it is left out.
        long? decimalScale = null;
        long? decimalPrecision = null;
        var sized = TryConsumeSymbol("(");
        if (sized)
        {
            var precision = ConsumeInteger();
            long? scale = TryConsumeSymbol(",") ? ConsumeInteger() : null;
            ConsumeSymbol(")");
            decimalScale = scale ?? 0;
            decimalPrecision = precision;
            type = scale is null ? $"{type}({precision})" : $"{type}({precision},{scale})";
        }

        ConsumeSymbol(")");

        // A decimal constant converted into the decimal of exactly the precision and scale T-SQL
        // types it as is that constant: the JPQL writers write a decimal literal that way
        // (decision 260). Into another size the conversion changes the value's type and stays
        // refused below.
        if (sized
            && value is { IsConstant: true, IsAggregate: false, Constant: { Type: ScalarType.Decimal or ScalarType.Double } number }
            && type.Split('(')[0].ToLowerInvariant() is "bigdecimal" or "decimal"
            && JpaDecimalLiteral.TypeOf(number.Text) is { } own
            && own.Precision == decimalPrecision && own.Scale == decimalScale)
        {
            return QueryOperand.Value(QueryConstant.Of(number.Text, ScalarType.Decimal));
        }

        if (value is not null && RestoredAverage(value, type, (int?)decimalScale) is { } restored)
        {
            return restored;
        }

        if (!sized && value is { IsConstant: true, Constant: { Type: ScalarType.String } text } && TemporalCast(type) is { } temporal)
        {
            if (ConstantSpelling.Of(text.Text, temporal) is not { } spelled)
            {
                unread ??= ($"the conversion of '{text.Text}' into {type}, which is not {ConstantSpelling.Expected(temporal)}", QueryFeature.Expression);
                return null;
            }

            return QueryOperand.Value(QueryConstant.Of(spelled, temporal));
        }

        // A parameter converted into a time of day, a moment or a moment with an offset is that
        // parameter, typed: the JPQL builders write a temporal value an implementation binds
        // inexactly that way, its ISO text bound, and a moment compared with a datetime column as
        // its conversion into datetime (decisions 236 and 237).
        if (!sized && value is { IsParameter: true, Function: null, Parameter: { IsCollection: false } parameter }
            && ParameterCast(type) is { } converted && (parameter.Type is null || parameter.Type == converted))
        {
            return QueryOperand.Bound(parameter.WithType(converted));
        }

        ScalarType? scalar = sized ? null : type.ToLowerInvariant() switch
        {
            "integer" => ScalarType.Int,
            "long" => ScalarType.Long,
            "float" => ScalarType.Float,
            "double" => ScalarType.Double,
            "string" => ScalarType.String,
            _ => null,
        };

        if (scalar is null)
        {
            unread ??= ($"the conversion into {type}, which is not one of the five types Jakarta Persistence 3.2 converts into", QueryFeature.Expression);
            return null;
        }

        return value is null || !IsLeaf(value) ? null : QueryOperand.Computed(QueryExpression.Call(QueryFunction.Cast, [value], castTo: scalar));
    }

    /// <summary>
    /// The scalar of a temporal constant written as the conversion of its text (decision 235):
    /// the type names of Java Hibernate converts into and those of SQL Server EclipseLink
    /// hands through, in any case - what the JPQL builders write for the two implementations.
    /// Null for any other type.
    /// </summary>
    /// <summary>
    /// The scalar of a parameter written as a conversion (decisions 236 and 237): the temporal
    /// names but the date, and datetime, into which a moment compared with a datetime column is
    /// converted. Null for any other type.
    /// </summary>
    private static ScalarType? ParameterCast(string type)
        => type.Equals("datetime", StringComparison.OrdinalIgnoreCase) ? ScalarType.DateTime
            : TemporalCast(type) is { } scalar and not ScalarType.Date ? scalar
            : null;

    private static ScalarType? TemporalCast(string type) => type.ToLowerInvariant() switch
    {
        "localdatetime" or "datetime2" => ScalarType.DateTime,
        "localdate" or "date" => ScalarType.Date,
        "localtime" or "time" => ScalarType.TimeOfDay,
        "offsetdatetime" or "datetimeoffset" => ScalarType.DateTimeOffset,
        _ => null,
    };

    /// <summary>
    /// A conversion over an average - with a window or without - that restores SQL's average,
    /// read back as that average (decision 161); null where the value is no average or the
    /// conversion restores nothing, and the conversion is then read as any other.
    /// </summary>
    private QueryOperand? RestoredAverage(QueryOperand value, string type, int? decimalScale)
    {
        var into = type.Split('(')[0].ToLowerInvariant() switch
        {
            "integer" => AverageRestoration.IntoInt,
            "long" or "bigint" => AverageRestoration.IntoLong,
            "bigdecimal" or "decimal" when decimalScale is not null => AverageRestoration.IntoDecimal,
            _ => AverageRestoration.None,
        };

        if (into == AverageRestoration.None)
        {
            return null;
        }

        if (value is { IsAggregate: false, Expression: { IsWindowAggregate: true } window })
        {
            return SqlAverage.Restored(window, into, decimalScale, ColumnMapping) is { } restored ? QueryOperand.Computed(restored) : null;
        }

        return SqlAverage.Restored(value, into, decimalScale, ColumnMapping);
    }

    /// <summary>
    /// HQL's <c>timestampadd(unit, n, moment)</c> and <c>timestampdiff(unit, start, end)</c>
    /// (decision 113), the unit a word of HQL's temporal units; a unit outside the six the
    /// vocabulary names is refused by name.
    /// </summary>
    private QueryOperand? ParseDateFunction(QueryFunction function)
    {
        Advance();
        ConsumeSymbol("(");

        if (Current.Kind != TokenKind.Identifier)
        {
            throw Error("expected a temporal unit");
        }

        var written = Current.Text;
        Advance();
        ConsumeSymbol(",");
        var first = ParseOperand();
        ConsumeSymbol(",");
        var second = ParseOperand();
        ConsumeSymbol(")");

        DateUnit? unit = written.ToLowerInvariant() switch
        {
            "year" => DateUnit.Year,
            "month" => DateUnit.Month,
            "day" => DateUnit.Day,
            "hour" => DateUnit.Hour,
            "minute" => DateUnit.Minute,
            "second" => DateUnit.Second,
            "quarter" => DateUnit.Quarter,
            "week" => DateUnit.Week,
            _ => null,
        };

        if (unit is null)
        {
            unread ??= ($"the temporal unit {written}, which is not one of the units the vocabulary of expressions carries", QueryFeature.Expression);
            return null;
        }

        return first is null || second is null || !IsLeaf(first) || !IsLeaf(second)
            ? null
            : QueryOperand.Computed(QueryExpression.Call(function, [first, second], unit));
    }

    /// <summary>
    /// A ranking function over a window in HQL (decision 113): <c>row_number()</c>,
    /// <c>rank()</c> or <c>dense_rank()</c> and its <c>over (partition by … order by …)</c>.
    /// A frame or a missing ordering is refused by name; where the window stands is the
    /// template's to judge.
    /// </summary>
    private QueryOperand? ParseWindow(string name)
    {
        Advance();
        ConsumeSymbol("(");
        ConsumeSymbol(")");

        if (ParseOverClause(out var partitions, out var ordering) is not true)
        {
            return null;
        }

        if (ordering is null)
        {
            unread ??= ($"{name}() over a window without an ordering, which the vocabulary of expressions does not carry", QueryFeature.WindowFunction);
            return null;
        }

        var function = name switch
        {
            "row_number" => RankingFunction.RowNumber,
            "rank" => RankingFunction.Rank,
            _ => RankingFunction.DenseRank,
        };

        return ordering.Count > 0 ? QueryOperand.Computed(QueryExpression.Window(function, partitions, ordering)) : null;
    }

    /// <summary>
    /// An aggregate over a window in HQL (decision 161): the aggregate just read, over a leaf,
    /// and its <c>over (partition by … order by …)</c>, the ordering optional. DISTINCT inside
    /// the window SQL Server does not compute, and is refused by name.
    /// </summary>
    private QueryOperand? ParseWindowAggregate(QueryOperand aggregated)
    {
        var carried = ParseOverClause(out var partitions, out var ordering);

        if (aggregated.Distinct)
        {
            unread ??= ($"'{aggregated}' over a window - an aggregate over distinct values inside a window, which SQL Server does not compute", QueryFeature.WindowFunction);
            return null;
        }

        if (!carried)
        {
            return null;
        }

        var argument = aggregated switch
        {
            { IsColumn: true } => QueryOperand.Column(aggregated.Table, aggregated.Property!),
            { IsConstant: true } => QueryOperand.Value(aggregated.Constant!),
            { IsParameter: true } => QueryOperand.Bound(aggregated.Parameter!),
            _ => QueryOperand.Computed(aggregated.Expression!),
        };

        return QueryOperand.Computed(QueryExpression.Window(aggregated.Function!, argument, partitions, ordering ?? []));
    }

    /// <summary>
    /// The <c>over (…)</c> of a window: its partitions and, where written, its ordering (null
    /// where the clause has none). False where a key is not carried or the clause names a
    /// frame, which the vocabulary does not carry.
    /// </summary>
    private bool ParseOverClause(out List<QueryOperand> partitions, out List<OrderingKey>? ordering)
    {
        ConsumeKeyword("over");
        ConsumeSymbol("(");

        var carried = true;
        partitions = new List<QueryOperand>();
        if (TryConsumeKeyword("partition"))
        {
            ConsumeKeyword("by");
            do
            {
                var partition = ParseOperand();
                carried &= partition is not null && IsLeaf(partition);
                if (partition is not null)
                {
                    partitions.Add(partition);
                }
            }
            while (TryConsumeSymbol(","));
        }

        ordering = null;
        if (AtKeyword("order"))
        {
            ordering = ParseOrdering();
            carried &= ordering is not null && ordering.Count > 0;
        }

        if (AtKeyword("rows") || AtKeyword("range") || AtKeyword("groups"))
        {
            throw Error("a frame of a window, which the vocabulary of expressions does not carry");
        }

        ConsumeSymbol(")");
        return carried;
    }

    /// <summary>
    /// HQL's <c>listagg(value, separator) [within group (order by …)]</c> (decision 113): the
    /// separator a string the query states.
    /// </summary>
    private QueryOperand? ParseListAggregate()
    {
        Advance();
        ConsumeSymbol("(");
        var value = ParseOperand();
        ConsumeSymbol(",");

        if (Current.Kind != TokenKind.String)
        {
            throw Error("expected the separator of listagg as a string");
        }

        var separator = Current.Text;
        Advance();
        ConsumeSymbol(")");

        List<OrderingKey>? ordering = [];
        if (TryConsumeKeyword("within"))
        {
            ConsumeKeyword("group");
            ConsumeSymbol("(");
            ordering = ParseOrdering();
            ConsumeSymbol(")");
        }

        return value is null || !IsLeaf(value) || ordering is null
            ? null
            : QueryOperand.Computed(QueryExpression.ListAggregate(value, separator, ordering));
    }

    /// <summary>The <c>order by</c> of a window or of listagg (decision 113); null when a key is not carried, after every key has been consumed.</summary>
    private List<OrderingKey>? ParseOrdering()
    {
        ConsumeKeyword("order");
        ConsumeKeyword("by");

        var carried = true;
        var ordering = new List<OrderingKey>();
        do
        {
            var key = ParseOperand();
            var ascending = !TryConsumeKeyword("desc");
            if (ascending)
            {
                TryConsumeKeyword("asc");
            }

            if (key is null || !IsLeaf(key))
            {
                carried = false;
                continue;
            }

            ordering.Add(new OrderingKey(key, ascending));
        }
        while (TryConsumeSymbol(","));

        return carried ? ordering : null;
    }

    private QueryOperand? Call(QueryFunction function, List<QueryOperand> arguments, string name)
    {
        var (least, most) = QueryExpression.Arity(function);
        if (arguments.Count < least || arguments.Count > most)
        {
            unread ??= ($"{name} with {arguments.Count} argument(s), a number the function of the vocabulary does not take", QueryFeature.Expression);
            return null;
        }

        return QueryOperand.Computed(QueryExpression.Call(function, function == QueryFunction.Coalesce ? [.. arguments.Select(Compared)] : arguments));
    }

    /// <summary>
    /// A searched <c>case when … then … [else …] end</c>, or a simple <c>case x when v then …</c>
    /// read as the searched form with an equality per branch (decision 107).
    /// </summary>
    private QueryOperand? ParseCase()
    {
        ConsumeKeyword("case");
        var carried = true;

        QueryOperand? input = null;
        if (!AtKeyword("when"))
        {
            input = ParseOperand();
            carried &= input is not null && IsLeaf(input);
        }

        var branches = new List<CaseBranch>();
        while (TryConsumeKeyword("when"))
        {
            ConditionNode? when;
            if (input is null && !carried)
            {
                ParseOperand();
                when = null;
            }
            else if (input is not null)
            {
                var value = ParseOperand();
                when = value is null || !IsLeaf(value) ? null : new ComparisonCondition(input, ComparisonOperator.Equal, value);
            }
            else
            {
                when = ParseCondition();
            }

            ConsumeKeyword("then");
            var then = ParseOperand();

            if (when is null || then is null || !IsLeaf(then))
            {
                carried = false;
                continue;
            }

            branches.Add(new CaseBranch(when, Compared(then)));
        }

        QueryOperand? otherwise = null;
        if (TryConsumeKeyword("else"))
        {
            if (AtKeyword("null"))
            {
                Advance();
            }
            else
            {
                otherwise = ParseOperand();
                carried &= otherwise is not null && IsLeaf(otherwise);
                otherwise = otherwise is null ? null : Compared(otherwise);
            }
        }

        ConsumeKeyword("end");

        if (!carried || branches.Count == 0)
        {
            unread ??= ("a case with a branch the query representation does not carry", QueryFeature.Expression);
            return null;
        }

        return QueryOperand.Computed(QueryExpression.Case(branches, otherwise));
    }

    /// <summary>
    /// The JDBC escape syntax JPQL prescribes for temporal literals (§4.6.1): {d '…'},
    /// {t '…'} and {ts '…'}, read into the Date, TimeOfDay and DateTime scalars. A timestamp
    /// with an offset - the form the JPQL builder writes a DateTimeOffset in for Hibernate
    /// (decision 233) - is that scalar, in the spelling of <see cref="ConstantSpelling"/>.
    /// </summary>
    private QueryOperand ParseJdbcEscape()
    {
        ConsumeSymbol("{");
        if (Current.Kind != TokenKind.Identifier)
        {
            throw Error("expected d, t or ts after '{'");
        }

        var marker = Current.Text.ToLowerInvariant();
        Advance();

        if (Current.Kind != TokenKind.String)
        {
            throw Error("expected a quoted literal in the JDBC escape");
        }

        var text = Current.Text;
        Advance();
        ConsumeSymbol("}");

        var scalar = marker switch
        {
            "d" => ScalarType.Date,
            "t" => ScalarType.TimeOfDay,
            "ts" => ScalarType.DateTime,
            _ => throw Error($"unknown JDBC escape '{marker}'"),
        };

        if (scalar == ScalarType.DateTime && ConstantSpelling.MomentWithOffset(text) is { } withOffset)
        {
            return QueryOperand.Value(QueryConstant.Of(withOffset, ScalarType.DateTimeOffset));
        }

        return QueryOperand.Value(QueryConstant.Of(text, scalar));
    }

    /// <summary>
    /// One parameter token as the model carries it (decision 083): <c>:id</c> is the name
    /// id and <c>?1</c> is the order 1, the colon and the question mark being JPQL's
    /// decoration and stripped like the quotes of a string. A bare <c>?</c> is not JPQL -
    /// the specification writes an ordinal after it - and there is no order to carry, so it
    /// sinks the clause under the parameter's own category.
    /// </summary>
    private QueryParameter? ReadParameter(bool isCollection = false)
    {
        var text = Current.Text;
        Advance();

        if (text[0] == ':')
        {
            return QueryParameter.Named(text[1..], isCollection: isCollection);
        }

        if (text.Length > 1 && int.TryParse(text[1..], out var order) && order >= 1)
        {
            return QueryParameter.Positional(order, isCollection: isCollection);
        }

        unread ??= (
            $"the parameter '{text}', which names neither a name nor an ordinal",
            QueryFeature.QueryParameter);
        return null;
    }

    private QueryOperand? ParseOperandOrSubQuery()
    {
        if (AtSymbol("(") && NextIsSubQuery())
        {
            return QueryOperand.Nested(ParseParenthesizedSubQuery());
        }

        return ParseOperand();
    }

    /// <summary>The quantifier of decision 119 at the current token, consumed; <c>some</c> is <c>any</c>.</summary>
    private bool TryConsumeQuantifier(out Quantifier quantifier, out string word)
    {
        foreach (var (keyword, value) in new[] { ("all", Quantifier.All), ("any", Quantifier.Any), ("some", Quantifier.Any) })
        {
            if (TryConsumeKeyword(keyword))
            {
                quantifier = value;
                word = keyword;
                return true;
            }
        }

        quantifier = default;
        word = string.Empty;
        return false;
    }

    private QueryConstant NumberConstant(string text) => ConstantSpelling.Number(text, FractionalLiteral);

    /// <summary>
    /// What a number with a fraction and no exponent is in the source's implementation
    /// (decision 265): a decimal where the implementation writes it into the SQL as it stands,
    /// so that the server computes a decimal.
    /// </summary>
    protected virtual ScalarType FractionalLiteral => ScalarType.Decimal;

    /// <summary>
    /// A number with a fraction as a side of a comparison, an argument of COALESCE or a branch
    /// of CASE: the number itself, a decimal, whatever the implementation binds it as - it is
    /// compared or chosen, not computed with, so its value does not depend on it, and beside a
    /// decimal column the two are one type. The scalar of
    /// <see cref="FractionalLiteral"/> is for a number something is computed with.
    /// </summary>
    private static QueryOperand Compared(QueryOperand side)
        => side is { IsConstant: true, IsAggregate: false, Constant: { Type: ScalarType.Double } number } && JpaDecimalLiteral.TypeOf(number.Text) is not null
            ? QueryOperand.Value(QueryConstant.Of(number.Text, ScalarType.Decimal))
            : side;

    /// <summary>The length of the exponent that starts at the place, or zero where none does.</summary>
    private static int Exponent(string source, int start)
    {
        var i = start;
        if (i >= source.Length || source[i] is not ('e' or 'E'))
        {
            return 0;
        }

        i++;
        if (i < source.Length && source[i] is '+' or '-')
        {
            i++;
        }

        var digits = i;
        while (i < source.Length && char.IsAsciiDigit(source[i]))
        {
            i++;
        }

        return i == digits ? 0 : i - start;
    }

    private static bool IsAggregate(string name)
        => name.ToUpperInvariant() is "COUNT" or "SUM" or "MIN" or "MAX" or "AVG";

    /* ---- names through the mapping IR ----------------------------------------------- */

    /// <summary>
    /// The map of the entity a query names: by its class name, or by the entity name the source
    /// gave it (@Entity(name), orm.xml), which is the name JPQL knows it by.
    /// </summary>
    private EntityMap? MapFor(string entity)
        => maps?.FirstOrDefault(m => string.Equals(m.Entity?.Name, entity, StringComparison.OrdinalIgnoreCase))
           ?? maps?.FirstOrDefault(m => string.Equals(m.QueryName, entity, StringComparison.OrdinalIgnoreCase));

    private static string TableFor(EntityMap? map, string entity)
    {
        if (map is null)
        {
            return entity;
        }

        var table = map.Table ?? entity;
        return string.IsNullOrWhiteSpace(map.Schema) ? table : $"{map.Schema}.{table}";
    }

    private string ColumnFor(string? qualifier, string property)
    {
        aliases.TryGetValue(qualifier ?? sourceAlias, out var map);

        return map?.PropertyMaps
                   .FirstOrDefault(p => string.Equals(p.Property.Name, property, StringComparison.OrdinalIgnoreCase))
                   ?.ColumnName
               ?? property;
    }

    private void Refuse(string clause, string consequence, QueryFeature feature)
    {
        var (what, category) = unread ?? ("a construct the condition tree cannot carry", (QueryFeature?)null);
        unread = null;

        Report(ConversionRecordKind.Failure, $"The {clause} uses {what}, and {consequence}; no artifact was generated.", category ?? feature);
    }

    protected void Report(ConversionRecordKind kind, string reason, QueryFeature? feature = null)
        => queryBuilder.Report(new ConversionRecord
        {
            Kind = kind,
            Framework = queryBuilder.Descriptor.Framework,
            Artifact = ConversionContentType.JpqlQuery,
            Feature = feature,
            Reason = reason,
        });
}

using AbstractWrappers;
using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using Microsoft.SqlServer.TransactSql.ScriptDom;
using Model;
using Model.AbstractRepresentation.Enums;
using Model.QueryInstructions;
using Model.QueryInstructions.Conditions;
using Model.QueryInstructions.Enums;
using ScriptDomLiteral = Microsoft.SqlServer.TransactSql.ScriptDom.Literal;
using ModelExpression = Model.QueryInstructions.Conditions.QueryExpression;
using QueryExpression = Microsoft.SqlServer.TransactSql.ScriptDom.QueryExpression;

namespace TransactSql;

/// <summary>
/// Reads one T-SQL SELECT into a query builder (decision 082). A parser of a
/// <em>language</em>, exactly as Roslyn is for C#, so every framework whose queries are
/// written in SQL reads them here: Dapper, MyBatis, and the &lt;sql-query&gt; of an
/// NHibernate hbm.xml. Depending on it is not depending on any of those frameworks, which
/// is what S1 forbids (decision 026).
///
/// Deliberately not an <see cref="IQueryParser"/>. Which parser claims which content type
/// stays a statement of the wrapper (decisions 025, 047 and 081), and so does where the
/// text comes from - out of a Dapper call by Roslyn, out of an XML element, out of a
/// MyBatis mapper with its placeholders already substituted. The grammar itself has nothing
/// to parameterize, so the wrapper composes this reader rather than inheriting it; the
/// NHibernate XML parser could not inherit it in any case, being the reader of two
/// languages at once.
///
/// One reader per query: the builder and the report channel are fixed at construction, the
/// same shape <see cref="SqlQueryVisitor"/> has, so nothing carries over from one query of
/// a document to the next. Beside them stand the facts the source stated about the text -
/// the dialect it is written in (decision 088) and its parameters (decision 084) - neither
/// of which the grammar reads, and therefore neither of which the grammar has to be taught.
///
/// What stands over the whole text - both guards, the grammar, the refusal of a statement
/// that does not read - is <see cref="SqlText"/> (decision 108), because a bare SQL unit is a
/// script and its SELECTs are queries with builders of their own. A wrapper whose text is
/// one command of its host calls <see cref="Read(string)"/>, which takes both steps; the
/// Dapper wrapper, whose bare unit is a script, takes the first itself and reads each
/// SELECT with a reader of its own.
/// </summary>
/// <param name="declaredSourceDialect">
/// The dialect the source declared for this text (decision 088). A declaration of a system
/// this version does not read stops the reading: the text is refused and no artifact comes
/// of it. The parameter is required rather than defaulted, because a seventh framework
/// writing its queries in SQL must say where its declaration comes from instead of falling
/// silently through the guard (S1); null is the answer for a source that declared nothing,
/// and it reads exactly as it did before.
/// </param>
public class SqlQueryReader(
    AbstractQueryBuilder queryBuilder,
    Action<ConversionRecordKind, string, QueryFeature?> report,
    SourceSqlDialect? declaredSourceDialect,
    IReadOnlyDictionary<string, SqlParameterFacts>? statedParameters = null,
    ParseLimits? limits = null)
{
    private readonly ParseLimits limits = limits ?? ParseLimits.Default;

    private string sourceAlias = "t";

    /// <summary>
    /// Whether the next SELECT is a member of a set operation after its leftmost one, whose
    /// columns SQL names after the leftmost member by position (decision 112): a constant
    /// projected there without an alias is a column with a name, not the nameless loss it is
    /// anywhere else. Armed before a right operand is read, consumed by the SELECT that reads
    /// it, so that a subquery inside that member is not taken for a member itself.
    /// </summary>
    private bool furtherMember;

    /// <summary>
    /// The names the statement gives a table or a common table expression, which a derived
    /// table lifted into a definition of the whole query may not take (decision 112).
    /// </summary>
    private HashSet<string> reservedNames = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>The base name of every table reference of a statement, a reference to a common table expression included.</summary>
    private sealed class StatementTableNames : TSqlFragmentVisitor
    {
        public HashSet<string> Names { get; } = new(StringComparer.OrdinalIgnoreCase);

        public override void Visit(NamedTableReference node)
        {
            Names.Add(node.SchemaObject.BaseIdentifier.Value);
            base.Visit(node);
        }
    }

    /// <summary>
    /// One common table expression into a definition of the query (decision 112). A
    /// definition whose body reads its own name is recursive (decision 113): T-SQL has no
    /// keyword for it, and the reference reads as a row source of that name like any other -
    /// the builder template finds the definition behind it and holds the body to the rules
    /// of recursion, the same for every source.
    /// </summary>
    private void ReadCommonTableExpression(CommonTableExpression expression)
    {
        var name = expression.ExpressionName.Value;

        if (queryBuilder.Defines(name))
        {
            Report(
                ConversionRecordKind.Failure,
                $"The WITH clause defines '{name}' twice, which T-SQL does not accept; no artifact was generated.",
                QueryFeature.IntermediateResult);
            return;
        }

        queryBuilder.Define(name, ReadDefinitionBody(expression.QueryExpression, expression.Columns, name));
    }

    /// <summary>
    /// A derived table into a definition of the query named by its alias (decision 112),
    /// lifted out of the scope it stands in - exact, because the definition sees nothing of
    /// the query around it, which the builder template holds. Null when the table cannot be
    /// a definition: its alias would name two things in one query.
    /// </summary>
    private string? ReadDerivedTable(QueryDerivedTable derived)
    {
        var name = derived.Alias?.Value;
        if (name is null)
        {
            Report(
                ConversionRecordKind.Failure,
                "A derived table without an alias has no name a definition of the query could take, and T-SQL does not accept it; no artifact was generated.",
                QueryFeature.IntermediateResult);
            return null;
        }

        if (queryBuilder.Defines(name) || reservedNames.Contains(name))
        {
            Report(
                ConversionRecordKind.Failure,
                $"The derived table '{name}' takes a name the query already gives a table, a common table expression or another derived table, and the representation names each intermediate result once per query; no artifact was generated.",
                QueryFeature.IntermediateResult);
            return null;
        }

        queryBuilder.Define(name, ReadDefinitionBody(derived.QueryExpression, derived.Columns, name));
        return name;
    }

    /// <summary>
    /// The body of a definition, read as a scope of its own and closed without becoming an
    /// instruction of the scope around it. A list of column names renames the columns of the
    /// body's naming SELECT - an exact rewrite, which every target writes as aliases because
    /// HQL has no column list.
    /// </summary>
    private SubQueryInstruction ReadDefinitionBody(QueryExpression expression, IList<Identifier> columns, string name)
    {
        var enclosingAlias = sourceAlias;

        queryBuilder.Push();
        definitionDepth++;
        try
        {
            ReadQueryExpression(expression);
        }
        finally
        {
            definitionDepth--;
        }

        sourceAlias = enclosingAlias;
        var body = queryBuilder.PopOperand();

        return columns.Count == 0 ? body : Renamed(body, [.. columns.Select(c => c.Value)], name);
    }

    private SubQueryInstruction Renamed(SubQueryInstruction body, IReadOnlyList<string> columns, string name)
    {
        var inner = body.Instructions;
        while (inner.Count == 1 && inner[0] is SubQueryInstruction wrapped)
        {
            inner = wrapped.Instructions;
        }

        if (inner.Count > 0 && inner[0] is SetOperationInstruction operation)
        {
            return new SubQueryInstruction([operation with { Left = Renamed(operation.Left, columns, name) }, .. inner.Skip(1)]);
        }

        var projections = inner.OfType<ProjectInstruction>().ToList();
        if (projections.Count != columns.Count)
        {
            Report(
                ConversionRecordKind.Failure,
                $"The column list of '{name}' names {columns.Count} columns where its body projects {projections.Count}; no artifact was generated.",
                QueryFeature.IntermediateResult);
            return body;
        }

        var position = 0;
        return new SubQueryInstruction([.. inner.Select(instruction =>
            instruction is ProjectInstruction projection ? projection with { Alias = columns[position++] } : instruction)]);
    }

    /// <summary>
    /// The construct that sank the condition being read, when the parser can name it - a
    /// parameter, a NULL among the values of an IN list - so that the clause's refusal says
    /// what the caller would have to change (F11). The category overrides the clause's own
    /// only for a parameter, which has a category of its own (decision 070).
    /// </summary>
    private (string What, QueryFeature? Category)? unread;

    /// <summary>The operands already refused for a collation, so that one read twice is reported once.</summary>
    private readonly HashSet<TSqlFragment> collated = new(ReferenceEqualityComparer.Instance);

    /// <summary>How many definitions and derived tables the reader is inside; a dropped projection there is a refusal, not a loss.</summary>
    private int definitionDepth;

    /// <summary>
    /// What the ORDER BY of one SELECT reads of its select list: the value each element names
    /// by its position from one - the alias of a projection under one, the operand of one
    /// without, null for an element the representation does not carry -, the aliases as they
    /// were declared by their case-insensitive name, which is how SQL Server pairs a reference
    /// with them, and the aliases of projections that were dropped, which nothing may read.
    /// </summary>
    private sealed class SelectList
    {
        public List<QueryOperand?> Positions { get; } = [];

        public Dictionary<string, string> Aliases { get; } = new(StringComparer.OrdinalIgnoreCase);

        public HashSet<string> Dropped { get; } = new(StringComparer.OrdinalIgnoreCase);
    }

    private SelectList selectList = new();

    /// <summary>
    /// Reads the one SELECT the text states into the builder: the text is the argument of
    /// one construct of the host framework, so a second SELECT refuses it as much as a
    /// statement that writes (decision 108). A text that cannot be read leaves its reason on
    /// the channel and the builder empty; the builder is the caller's either way, because
    /// only the caller can say that the unit yielded a query at all (decision 081).
    /// </summary>
    public void Read(string sql)
    {
        if (SqlText.Selects(sql, report, declaredSourceDialect, limits) is [var select])
        {
            Read(select);
        }
    }

    /// <summary>
    /// Reads one SELECT the whole-text step found (<see cref="SqlText.Selects"/>) into the
    /// builder. A refusal here refuses this query alone: the neighbours in a script have
    /// builders and readers of their own (decision 108).
    /// </summary>
    public void Read(SqlSelect select)
    {
        ArgumentNullException.ThrowIfNull(select);

        var statement = select.Statement;

        // The names a derived table must not take, because a definition is found by its name
        // and lifted to the whole query (decision 112): every table the statement reads, and
        // every common table expression it defines, whichever comes first in the text.
        var names = new StatementTableNames();
        statement.Accept(names);
        reservedNames = names.Names;

        if (statement.WithCtesAndXmlNamespaces is { } with)
        {
            // XMLNAMESPACES declares prefixes for FOR XML and the XML methods, neither of
            // which the representation carries; the query would mean nothing without them.
            if (with.XmlNamespaces is not null)
            {
                Report(
                    ConversionRecordKind.Failure,
                    "The SELECT declares XML namespaces, which the query representation does not carry; no artifact was generated.");
                return;
            }

            foreach (var expression in with.CommonTableExpressions)
            {
                reservedNames.Add(expression.ExpressionName.Value);
            }

            foreach (var expression in with.CommonTableExpressions)
            {
                ReadCommonTableExpression(expression);
            }
        }

        ReadOptimizerHints(statement.OptimizerHints);
        ReadQueryExpression(statement.QueryExpression);
    }

    /// <summary>
    /// The OPTION clause. MAXRECURSION is a fact of the query - it decides whether a recursive
    /// query finishes or is stopped with an error - and the builder carries it (decision 113);
    /// every other hint steers the plan, not the rows, so it is a loss rather than a refusal
    /// (decision 048) - but it is not nothing, which is what it used to be.
    /// </summary>
    private void ReadOptimizerHints(IList<OptimizerHint> hints)
    {
        var dropped = new List<OptimizerHint>();

        foreach (var hint in hints)
        {
            if (hint is LiteralOptimizerHint { HintKind: OptimizerHintKind.MaxRecursion, Value: IntegerLiteral literal }
                && int.TryParse(literal.Value, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var maximum))
            {
                queryBuilder.LimitRecursion(maximum);
                continue;
            }

            dropped.Add(hint);
        }

        if (dropped.Count > 0)
        {
            Report(
                ConversionRecordKind.Loss,
                "The SELECT carries an OPTION clause, which the query representation does not carry; the query hints were dropped.");
        }
    }

    /// <summary>
    /// Reads one query expression: a SELECT into its own subquery scope, a set operation
    /// recursively per rule Q12. The right operand always gets an explicit scope, so that a
    /// nested right side - A UNION (B INTERSECT C) - closes its own operations at deeper
    /// marks and cannot complete the outer one early.
    /// </summary>
    /// <summary>The SELECT whose clauses are being read, for a clause that has to look at another of them (<see cref="ReadApply"/>).</summary>
    private QuerySpecification? reading;

    private void ReadQueryExpression(QueryExpression expression)
    {
        switch (expression)
        {
            case QueryParenthesisExpression parenthesis:
                ReadQueryExpression(parenthesis.QueryExpression);
                break;

            case QuerySpecification query:
                var namedByPosition = furtherMember;
                furtherMember = false;

                // FOR XML and FOR JSON turn the rows into one value; a query read without the
                // clause returns something else entirely (decision 070).
                if (query.ForClause is not null)
                {
                    Report(
                        ConversionRecordKind.Failure,
                        "The SELECT carries a FOR clause, which returns one document instead of rows and which the query representation does not carry; no artifact was generated.",
                        QueryFeature.Projection);
                    break;
                }

                // The select list of this SELECT, which its ORDER BY reads by position and by
                // alias; a subquery read on the way has its own and gives this one back.
                var enclosingList = selectList;
                selectList = new SelectList();
                var enclosingReading = reading;
                reading = query;

                queryBuilder.Push();
                ReadFrom(query);
                ReadSelect(query, namedByPosition);
                ReadWhere(query);
                ReadGroupBy(query);
                ReadHaving(query);
                ReadOrderBy(query);
                ReadPagination(query);
                queryBuilder.Pop();

                selectList = enclosingList;
                reading = enclosingReading;
                break;

            case BinaryQueryExpression binary:
                ReadSetOperationChain(binary);
                ReadTrailingClauses(binary);
                break;

            default:
                Report(
                    ConversionRecordKind.Failure,
                    $"The query is a {Describe(expression)}, which the query representation cannot carry.");
                break;
        }
    }

    private abstract record SetNode;
    private sealed record SetLeaf(QueryExpression Expression) : SetNode;
    private sealed record SetBranch(SetOperationType Operation, SetNode Left, SetNode Right) : SetNode;

    /// <summary>
    /// Reads a chain of set operations with SQL Server's own precedence. ScriptDom hands the
    /// chain over purely left-associated - A UNION B INTERSECT C arrives as
    /// (A UNION B) INTERSECT C - but the engine documents INTERSECT as binding first, so
    /// reading the tree literally would translate a different row set than the source means
    /// (decision 053). Parentheses in the source are their own node type and stay hard
    /// boundaries.
    /// </summary>
    private void ReadSetOperationChain(BinaryQueryExpression root)
    {
        var operands = new List<QueryExpression>();
        var operations = new List<SetOperationType>();
        Flatten(root, operands, operations);

        var nodes = operands.Select(SetNode (o) => new SetLeaf(o)).ToList();

        // An INTERSECT anywhere but at the front binds a pair the left-to-right fold would
        // not, so the emitted text has to say the grouping out loud.
        if (operations.Skip(1).Any(IsIntersect))
        {
            Report(
                ConversionRecordKind.Convention,
                "INTERSECT binds before UNION and EXCEPT (SQL Server operator precedence); the grouping was made explicit.",
                QueryFeature.SetOperation);
        }

        for (int i = 0; i < operations.Count;)
        {
            if (IsIntersect(operations[i]))
            {
                nodes[i] = new SetBranch(operations[i], nodes[i], nodes[i + 1]);
                nodes.RemoveAt(i + 1);
                operations.RemoveAt(i);
                continue;
            }

            i++;
        }

        while (operations.Count > 0)
        {
            nodes[0] = new SetBranch(operations[0], nodes[0], nodes[1]);
            nodes.RemoveAt(1);
            operations.RemoveAt(0);
        }

        EmitSetNode(nodes[0]);
    }

    private static bool IsIntersect(SetOperationType operation) => operation == SetOperationType.Intersect;

    private void Flatten(QueryExpression expression, List<QueryExpression> operands, List<SetOperationType> operations)
    {
        if (expression is BinaryQueryExpression binary)
        {
            Flatten(binary.FirstQueryExpression, operands, operations);
            operations.Add(MapSetOperation(binary));
            operands.Add(binary.SecondQueryExpression);
            return;
        }

        operands.Add(expression);
    }

    /// <summary>
    /// Emits one node of the regrouped chain. The right operand always gets an explicit
    /// scope, so that a nested right side closes its own operations at deeper marks and
    /// cannot complete the outer one early.
    /// </summary>
    private void EmitSetNode(SetNode node)
    {
        if (node is SetLeaf leaf)
        {
            ReadQueryExpression(leaf.Expression);
            return;
        }

        var branch = (SetBranch)node;
        EmitSetNode(branch.Left);
        queryBuilder.SetOperation(branch.Operation);
        queryBuilder.Push();
        furtherMember = true;
        EmitSetNode(branch.Right);
        queryBuilder.Pop();
    }

    private SetOperationType MapSetOperation(BinaryQueryExpression binary)
    {
        switch (binary.BinaryQueryExpressionType)
        {
            case BinaryQueryExpressionType.Union:
                return binary.All ? SetOperationType.UnionAll : SetOperationType.Union;
            case BinaryQueryExpressionType.Intersect when !binary.All:
                return SetOperationType.Intersect;
            case BinaryQueryExpressionType.Except when !binary.All:
                return SetOperationType.Except;
            case BinaryQueryExpressionType.Except:
                return SetOperationType.ExceptAll;
            default:
                // INTERSECT ALL has no place in the vocabulary; reading it as INTERSECT
                // would silently deduplicate (decision 053).
                Report(
                    ConversionRecordKind.Failure,
                    $"The set operation {binary.BinaryQueryExpressionType} ALL has no counterpart in the query representation; no artifact was generated.",
                    QueryFeature.SetOperation);
                return SetOperationType.Intersect;
        }
    }

    /// <summary>
    /// ORDER BY and OFFSET written after a set operation apply to the whole composed result,
    /// for which the query representation has no slot. Ordering only reorders the rows, so
    /// the query is still emitted with a loss record; a dropped OFFSET/FETCH would change
    /// which rows come back, so it refuses the artifact instead (decision 060).
    /// </summary>
    private void ReadTrailingClauses(BinaryQueryExpression binary)
    {
        if (binary.OrderByClause is not null)
        {
            Report(
                ConversionRecordKind.Loss,
                "An ORDER BY over a set operation has no place in the query representation; it was dropped.",
                QueryFeature.Ordering);
        }

        if (binary.OffsetClause is not null)
        {
            Report(
                ConversionRecordKind.Failure,
                "An OFFSET/FETCH clause over a set operation cannot be carried, and dropping it would change which rows the query returns; no artifact was generated.",
                QueryFeature.Pagination);
        }
    }

    /// <summary>
    /// TOP and OFFSET/FETCH become the pagination of the (sub)query (decision 060). Two
    /// shapes carry a meaning the representation holds: a non-negative integer literal, and
    /// a variable, which is the value the caller binds (decision 085). WITH TIES is the
    /// slice that takes the rows tying with its last one (decision 244). Everything else -
    /// PERCENT, an expression - refuses the artifact, because a query emitted without its
    /// pagination returns a different set of rows.
    /// </summary>
    private void ReadPagination(QuerySpecification query)
    {
        if (query.TopRowFilter is not null && query.OffsetClause is not null)
        {
            Report(
                ConversionRecordKind.Failure,
                "TOP and OFFSET/FETCH in the same query are not valid T-SQL; no artifact was generated.",
                QueryFeature.Pagination);
            return;
        }

        RowCount? offset = null;
        RowCount? limit = null;
        var withTies = false;

        if (query.TopRowFilter is { } top)
        {
            if (top.Percent)
            {
                Report(
                    ConversionRecordKind.Failure,
                    "TOP PERCENT has no counterpart in the query representation, and dropping it would change which rows the query returns; no artifact was generated.",
                    QueryFeature.Pagination);
                return;
            }

            withTies = top.WithTies;

            if (ReadRowCount(top.Expression) is not { } topCount)
            {
                ReportUnreadableRowCount("TOP");
                return;
            }

            limit = topCount;
        }

        if (query.OffsetClause is { } clause)
        {
            if (ReadRowCount(clause.OffsetExpression) is not { } skipped)
            {
                ReportUnreadableRowCount("OFFSET");
                return;
            }

            offset = skipped;

            if (clause.FetchExpression is not null)
            {
                if (ReadRowCount(clause.FetchExpression) is not { } fetched)
                {
                    ReportUnreadableRowCount("FETCH");
                    return;
                }

                limit = fetched;
            }
        }

        queryBuilder.Paginate(offset, limit, withTies);
    }

    /// <summary>
    /// A row count that is neither a number nor a parameter - an arithmetic expression, a
    /// function call - so the representation cannot hold it, and a query emitted without its
    /// pagination returns a different set of rows (decision 060).
    /// </summary>
    private void ReportUnreadableRowCount(string clause)
        => Report(
            ConversionRecordKind.Failure,
            $"The {clause} value is neither an integer literal nor a parameter, so the pagination cannot be carried, and dropping it would change which rows the query returns; no artifact was generated.",
            QueryFeature.Pagination);

    private static ScalarExpression? Unparenthesize(ScalarExpression? expression)
        => expression is ParenthesisExpression parenthesis ? Unparenthesize(parenthesis.Expression) : expression;

    /// <summary>
    /// The count the clause states, or the parameter it leaves to the caller
    /// (decision 085). A negative count arrives as a unary minus, which is not a literal
    /// here, and the guard keeps it from reaching a factory that refuses one.
    /// </summary>
    private RowCount? ReadRowCount(ScalarExpression? expression) => Unparenthesize(expression) switch
    {
        IntegerLiteral integer when long.TryParse(integer.Value, out var value) && value >= 0
            => RowCount.Literal(value),
        VariableReference variable => BoundRowCount(variable),
        _ => null,
    };

    /// <summary>
    /// A variable in a row count is the parameter of the same name, undecorated. Its scalar
    /// is the builder template's to fill in from the clause, so nothing is read here but
    /// what the source stated of its own - which for MyBatis includes that the value is a
    /// list, and that is what makes the template able to refuse it (decision 085).
    /// </summary>
    private RowCount BoundRowCount(VariableReference variable)
    {
        var name = variable.Name.TrimStart('@');
        var stated = StatedFor(name);

        return RowCount.Bound(Parameter(name, stated, stated.IsCollection));
    }

    /// <summary>
    /// The parameter a variable of the text stands for: the named one of that name, or - where
    /// the wrapper stated that the source binds it by its order (decision 113) - the positional
    /// one at that position.
    /// </summary>
    private static QueryParameter Parameter(string name, SqlParameterFacts stated, bool isCollection)
        => stated.Position is { } position
            ? QueryParameter.Positional(position, stated.Scalar, isCollection)
            : QueryParameter.Named(name, stated.Scalar, isCollection);

    private void ReadFrom(QuerySpecification query)
    {
        var references = query.FromClause?.TableReferences;
        if (references is null || references.Count == 0)
        {
            Report(ConversionRecordKind.Failure, "The SELECT has no FROM clause (rule Q2).");
            return;
        }

        // Comma-separated table references are cross joins (decision 196): the first is the
        // source of rows and each further one is joined onto the rows so far without a
        // condition, whatever the WHERE clause says about the two. Each reference carries its
        // own tree of joins.
        for (var index = 0; index < references.Count; index++)
        {
            if (!ReadTableReference(references[index], crossJoined: index > 0))
            {
                return;
            }
        }
    }

    /// <summary>
    /// One table reference of the FROM clause with the joins written onto it: the first one
    /// is the source of rows, every further one is cross-joined (decision 196). False when
    /// the reference could not be read, the reason on the channel.
    /// </summary>
    private bool ReadTableReference(TableReference reference, bool crossJoined)
    {
        var joins = new List<TableReference>();
        var current = reference;

        // A join tree leans left, so walking down the reference reaches the base table and
        // unwinding it emits the joins in the order they were written. CROSS JOIN is a join
        // without a condition (decision 196); CROSS APPLY and OUTER APPLY are lateral and
        // multiply the rows by a set computed per row, read as the join they are where the
        // set is correlated by equalities, and refused otherwise (decision 244).
        while (true)
        {
            if (current is QualifiedJoin qualified)
            {
                joins.Add(qualified);
                current = qualified.FirstTableReference;
            }
            else if (current is UnqualifiedJoin unqualified)
            {
                joins.Add(unqualified);
                current = unqualified.FirstTableReference;
            }
            else
            {
                break;
            }
        }

        joins.Reverse();

        string name;
        string alias;

        // A derived table is the source of rows a definition of the query is, named by its
        // alias (decision 112); the scope reads it by that name, as it reads a table.
        if (current is QueryDerivedTable derived)
        {
            if (ReadDerivedTable(derived) is not { } definition)
            {
                return false;
            }

            name = alias = definition;
        }
        else if (current is NamedTableReference table)
        {
            if (!ReadTableModifiers(table))
            {
                return false;
            }

            (name, alias) = NameAndAlias(table);
        }
        else
        {
            Report(
                ConversionRecordKind.Failure,
                $"The query source is a {current.GetType().Name}, which the query representation cannot carry.");
            return false;
        }

        DeclareAlias(alias);
        if (crossJoined)
        {
            queryBuilder.Join(JoinKind.Cross, sourceAlias, name, null, alias);
        }
        else
        {
            sourceAlias = alias;
            queryBuilder.From(name, alias);
        }

        foreach (var join in joins)
        {
            if (join is QualifiedJoin qualified)
            {
                ReadJoin(qualified);
            }
            else if (((UnqualifiedJoin)join).UnqualifiedJoinType == UnqualifiedJoinType.CrossJoin)
            {
                ReadCrossJoin((UnqualifiedJoin)join);
            }
            else
            {
                ReadApply((UnqualifiedJoin)join);
            }
        }

        return true;
    }

    /// <summary>
    /// CROSS APPLY and OUTER APPLY onto a SELECT correlated with the rows before it by
    /// equalities (decision 244). The applied SELECT is computed once per row, and what it
    /// yields for a row is what a join yields over the same SELECT with the correlation
    /// taken out of it: the rows of the SELECT whose correlated columns equal the row's
    /// values. So it is read as that join - inner for CROSS APPLY, left for OUTER APPLY -
    /// onto a derived table that projects the correlated columns beside its own, with the
    /// equalities as its ON condition. A <c>TOP (n) … ORDER BY</c> in the applied SELECT is
    /// the first n rows per value of the correlated columns: ROW_NUMBER() over that
    /// partition and that ordering, projected as <c>RowNumber</c> and held to n in the ON
    /// condition - the form "the latest row of each group" has in every language without a
    /// lateral join.
    ///
    /// The rewrite is exact where the correlation is a conjunction of equalities between a
    /// column of the applied SELECT and a column of the rows before it, nothing else in the
    /// SELECT names those rows, and the SELECT neither groups nor collapses. Anything else is
    /// refused by name; so is a star, in the applied SELECT or over its alias, which would
    /// return the columns the rewrite adds.
    /// </summary>
    private void ReadApply(UnqualifiedJoin join)
    {
        var outer = join.UnqualifiedJoinType == UnqualifiedJoinType.OuterApply;
        var spelled = outer ? "OUTER APPLY" : "CROSS APPLY";

        void RefuseApply(string why)
            => Report(
                ConversionRecordKind.Failure,
                $"{spelled} is a lateral join, which the query representation carries only as a join onto rows correlated by equalities, and this one {why}; a query emitted without it would return different rows; no artifact was generated.",
                QueryFeature.Join);

        if (join.SecondTableReference is not QueryDerivedTable { Alias.Value: { } alias, QueryExpression: QuerySpecification applied } derived
            || derived.Columns.Count > 0)
        {
            RefuseApply("applies something other than one SELECT under an alias");
            return;
        }

        if (applied.GroupByClause is not null
            || applied.HavingClause is not null
            || applied.UniqueRowFilter == UniqueRowFilter.Distinct
            || applied.OffsetClause is not null
            || applied.FromClause is null)
        {
            RefuseApply("applies a SELECT that groups, collapses or offsets its rows");
            return;
        }

        string? limit = null;
        if (applied.TopRowFilter is { } top)
        {
            if (top.Percent || top.WithTies || Unparenthesize(top.Expression) is not (IntegerLiteral or VariableReference) || applied.OrderByClause is null)
            {
                RefuseApply("takes a TOP that is not a count of rows over an ordering");
                return;
            }

            limit = Print(Unparenthesize(top.Expression)!);
        }
        else if (applied.OrderByClause is not null)
        {
            RefuseApply("orders its rows without taking the first of them");
            return;
        }

        // The rows the applied SELECT reads itself, by the names it gives them.
        var own = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var tables = new Stack<TableReference>(applied.FromClause.TableReferences);
        while (tables.Count > 0)
        {
            switch (tables.Pop())
            {
                case NamedTableReference named:
                    own.Add(named.Alias?.Value ?? named.SchemaObject.BaseIdentifier.Value);
                    break;
                case QualifiedJoin qualified:
                    tables.Push(qualified.FirstTableReference);
                    tables.Push(qualified.SecondTableReference);
                    break;
                case UnqualifiedJoin { UnqualifiedJoinType: UnqualifiedJoinType.CrossJoin } crossed:
                    tables.Push(crossed.FirstTableReference);
                    tables.Push(crossed.SecondTableReference);
                    break;
                default:
                    RefuseApply("applies a SELECT over something other than tables");
                    return;
            }
        }

        bool IsOwn(ScalarExpression expression)
            => expression is ColumnReferenceExpression { MultiPartIdentifier.Identifiers: [var qualifier, _] } && own.Contains(qualifier.Value);

        bool IsOfTheRow(ScalarExpression expression)
            => expression is ColumnReferenceExpression { MultiPartIdentifier.Identifiers: [var qualifier, _] } && !own.Contains(qualifier.Value);

        var conjuncts = new List<BooleanExpression>();
        void Flatten(BooleanExpression? condition)
        {
            switch (condition)
            {
                case null:
                    return;
                case BooleanParenthesisExpression parenthesized:
                    Flatten(parenthesized.Expression);
                    return;
                case BooleanBinaryExpression { BinaryExpressionType: BooleanBinaryExpressionType.And } both:
                    Flatten(both.FirstExpression);
                    Flatten(both.SecondExpression);
                    return;
                default:
                    conjuncts.Add(condition);
                    return;
            }
        }

        Flatten(applied.WhereClause?.SearchCondition);

        var correlations = new List<(ColumnReferenceExpression Own, ScalarExpression OfTheRow)>();
        var rest = new List<TSqlFragment>();
        foreach (var conjunct in conjuncts)
        {
            if (conjunct is BooleanComparisonExpression { ComparisonType: BooleanComparisonType.Equals } equality)
            {
                if (IsOwn(equality.FirstExpression) && IsOfTheRow(equality.SecondExpression))
                {
                    correlations.Add(((ColumnReferenceExpression)equality.FirstExpression, equality.SecondExpression));
                    continue;
                }

                if (IsOwn(equality.SecondExpression) && IsOfTheRow(equality.FirstExpression))
                {
                    correlations.Add(((ColumnReferenceExpression)equality.SecondExpression, equality.FirstExpression));
                    continue;
                }
            }

            rest.Add(conjunct);
        }

        if (correlations.Count == 0)
        {
            RefuseApply("is not correlated with the rows before it by an equality of two columns");
            return;
        }

        // Nothing else in the applied SELECT may name a row from outside it: every column is
        // qualified by a name the SELECT gives its own rows.
        var columns = new ColumnReferences();
        foreach (var fragment in rest.Concat(applied.SelectElements).Concat(applied.OrderByClause?.OrderByElements ?? []).Concat(applied.FromClause.TableReferences))
        {
            fragment.Accept(columns);
        }

        if (columns.Found.Any(column => !IsOwn(column)) || columns.Nested)
        {
            RefuseApply("names a row from outside it elsewhere than in an equality of its WHERE clause, leaves a column unqualified, or nests a query");
            return;
        }

        var projected = new List<(string Name, string? Column)>();
        foreach (var element in applied.SelectElements)
        {
            if (element is not SelectScalarExpression scalar
                || (scalar.ColumnName?.Value ?? (scalar.Expression as ColumnReferenceExpression)?.MultiPartIdentifier.Identifiers[^1].Value) is not { } name)
            {
                RefuseApply("projects a star or a value without a name");
                return;
            }

            projected.Add((name, scalar.Expression is ColumnReferenceExpression direct ? Print(direct) : null));
        }

        if (reading?.SelectElements.OfType<SelectStarExpression>().Any(star => star.Qualifier is null || star.Qualifier.Identifiers[^1].Value.Equals(alias, StringComparison.OrdinalIgnoreCase)) == true)
        {
            RefuseApply($"stands under a star that takes every column of '{alias}'");
            return;
        }

        var added = new List<string>();
        var on = new List<string>();
        foreach (var (column, ofTheRow) in correlations)
        {
            var written = Print(column);
            var name = projected.FirstOrDefault(p => string.Equals(p.Column, written, StringComparison.OrdinalIgnoreCase)).Name;
            if (name is null)
            {
                name = column.MultiPartIdentifier.Identifiers[^1].Value;
                if (projected.Any(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                {
                    RefuseApply($"is correlated by the column '{written}', whose name the applied SELECT gives another value");
                    return;
                }

                projected.Add((name, written));
                added.Add(written);
            }

            on.Add($"[{alias}].[{name}] = {Print(ofTheRow)}");
        }

        const string rank = "RowNumber";
        var select = string.Join(", ", applied.SelectElements.Select(Print).Concat(added));
        if (limit is not null)
        {
            if (projected.Any(p => p.Name.Equals(rank, StringComparison.OrdinalIgnoreCase)))
            {
                RefuseApply($"projects a column named '{rank}', the name the rank of its rows takes");
                return;
            }

            var partition = string.Join(", ", correlations.Select(c => Print(c.Own)).Distinct(StringComparer.OrdinalIgnoreCase));
            var ordering = string.Join(", ", applied.OrderByClause!.OrderByElements.Select(Print));
            select += $", ROW_NUMBER() OVER (PARTITION BY {partition} ORDER BY {ordering}) AS {rank}";
            on.Add($"[{alias}].[{rank}] <= {limit}");
        }

        var filter = rest.Count == 0 ? string.Empty : $" WHERE {string.Join(" AND ", rest.Select(conjunct => $"({Print(conjunct)})"))}";
        var source = string.Join(", ", applied.FromClause.TableReferences.Select(Print));
        var rewritten = $"SELECT 1 FROM r {(outer ? "LEFT" : "INNER")} JOIN (SELECT {select} FROM {source}{filter}) AS [{alias}] ON {string.Join(" AND ", on)}";

        var fragmentRead = new TSql160Parser(initialQuotedIdentifiers: true).Parse(new StringReader(rewritten), out var errors);
        if (errors.Count > 0
            || fragmentRead is not TSqlScript { Batches: [{ Statements: [SelectStatement { QueryExpression: QuerySpecification { FromClause.TableReferences: [QualifiedJoin joined] } }] }] })
        {
            RefuseApply("could not be written as a join");
            return;
        }

        Report(
            ConversionRecordKind.Convention,
            limit is null
                ? $"{spelled} onto '{alias}' is read as {(outer ? "a left" : "an inner")} join onto the applied SELECT, which projects its correlated column{(correlations.Count == 1 ? string.Empty : "s")} for the join condition; the rows are the same."
                : $"{spelled} onto the first {limit} row(s) of '{alias}' is read as {(outer ? "a left" : "an inner")} join onto the applied SELECT with its rows numbered per value of the correlated column{(correlations.Count == 1 ? string.Empty : "s")}; the number is projected as '{rank}' and held to {limit} in the join condition; the rows are the same.",
            QueryFeature.Join);

        ReadJoin(joined);
    }

    /// <summary>The column references of a fragment, and whether it nests a query.</summary>
    private sealed class ColumnReferences : TSqlFragmentVisitor
    {
        public List<ColumnReferenceExpression> Found { get; } = [];

        public bool Nested { get; private set; }

        public override void Visit(ColumnReferenceExpression node) => Found.Add(node);

        public override void Visit(ScalarSubquery node) => Nested = true;

        public override void Visit(QueryDerivedTable node) => Nested = true;
    }

    /// <summary>CROSS JOIN onto a table or a derived table: a join without a condition (decision 196).</summary>
    private void ReadCrossJoin(UnqualifiedJoin join)
    {
        if (join.SecondTableReference is QueryDerivedTable derived)
        {
            if (ReadDerivedTable(derived) is { } definition)
            {
                queryBuilder.Join(JoinKind.Cross, sourceAlias, definition, null, definition);
            }

            return;
        }

        if (join.SecondTableReference is not NamedTableReference right)
        {
            Report(
                ConversionRecordKind.Failure,
                "A join onto something other than a table or a derived table is not carried by the query representation, and a query emitted without its join would return different rows; no artifact was generated.",
                QueryFeature.Join);
            return;
        }

        if (!ReadTableModifiers(right))
        {
            return;
        }

        var (name, alias) = NameAndAlias(right);
        DeclareAlias(alias);
        queryBuilder.Join(JoinKind.Cross, sourceAlias, name, null, alias);
    }

    private void ReadJoin(QualifiedJoin join)
    {
        // A join both filters and multiplies, so a query emitted without one returns
        // different rows (decisions 065 and 070): refused, never dropped. A derived table is
        // the one row source besides a table it may stand on (decision 112).
        var derived = join.SecondTableReference as QueryDerivedTable;
        if (join.SecondTableReference is not NamedTableReference && derived is null)
        {
            Report(
                ConversionRecordKind.Failure,
                "A join onto something other than a table or a derived table is not carried by the query representation, and a query emitted without its join would return different rows; no artifact was generated.",
                QueryFeature.Join);
            return;
        }

        var kind = join.QualifiedJoinType switch
        {
            QualifiedJoinType.Inner => JoinKind.Inner,
            QualifiedJoinType.LeftOuter => JoinKind.Left,
            QualifiedJoinType.RightOuter => JoinKind.Right,
            _ => JoinKind.Full,
        };

        var condition = ReadCondition(join.SearchCondition);
        if (condition is null)
        {
            Refuse("join's ON condition", "a query emitted without its join would return different rows", QueryFeature.Join);
            return;
        }

        if (derived is not null)
        {
            if (ReadDerivedTable(derived) is { } definition)
            {
                queryBuilder.Join(kind, sourceAlias, definition, condition, definition);
            }

            return;
        }

        var right = (NamedTableReference)join.SecondTableReference;
        if (!ReadTableModifiers(right))
        {
            return;
        }

        var (name, alias) = NameAndAlias(right);
        DeclareAlias(alias);
        queryBuilder.Join(kind, sourceAlias, name, condition, alias);
    }

    private static (string Name, string Alias) NameAndAlias(NamedTableReference table)
    {
        var schema = table.SchemaObject.SchemaIdentifier?.Value;
        var bare = table.SchemaObject.BaseIdentifier.Value;
        var name = schema is null ? bare : $"{schema}.{bare}";
        return (name, table.Alias?.Value ?? bare);
    }

    /// <summary>
    /// What a table reference may carry beside its name. TABLESAMPLE returns a sample of the
    /// rows, so a query read without it returns a different set and is refused (decision 070);
    /// a hint changes how the server reads, not which rows the query names, so it is a loss
    /// with the artifact still emitted (decision 048). Both used to be dropped without a word.
    /// Returns false when the reference cannot be read at all.
    /// </summary>
    private bool ReadTableModifiers(NamedTableReference table)
    {
        if (table.TableSampleClause is not null)
        {
            Report(
                ConversionRecordKind.Failure,
                $"The table '{NameAndAlias(table).Name}' is read with TABLESAMPLE, which returns a sample of its rows and which the query representation does not carry; no artifact was generated.");
            return false;
        }

        if (table.TableHints.Count > 0)
        {
            Report(
                ConversionRecordKind.Loss,
                $"The table '{NameAndAlias(table).Name}' is read with a table hint, which the query representation does not carry; the hint was dropped.");
        }

        return true;
    }

    private void ReadSelect(QuerySpecification query, bool namedByPosition)
    {
        // DISTINCT is a property of the whole projection, carried per SELECT (decision 073)
        // - inside set-operation operands and subqueries too, where the grammar puts it. It
        // used to be skipped without a record, then refused (decision 070).
        if (query.UniqueRowFilter == UniqueRowFilter.Distinct)
        {
            queryBuilder.Distinct();
        }

        var projected = 0;
        var dropped = 0;

        foreach (var element in query.SelectElements)
        {
            // Rule Q3: SELECT * is the absence of a projection, not a projection of everything.
            // SELECT t.* names the one row of the joined row it materializes, and is carried
            // as the whole-row projection of that alias; read as the absence of a projection,
            // it materialized the whole joined row and typed it after the first table. A bare
            // * beside other elements is every column of the row sources, which over one row
            // source is the whole row of its alias - the builder template gives it the columns
            // the mapping knows (decision 161) -; over several no alias names it, and dropped
            // it is a column fewer for the query around an intermediate result to read.
            if (element is SelectStarExpression star)
            {
                selectList.Positions.Add(null);
                if (star.Qualifier is { Identifiers.Count: > 0 } qualifier)
                {
                    queryBuilder.Project(QueryOperand.Column(qualifier.Identifiers[^1].Value, "*"));
                    projected++;
                }
                else if (query.SelectElements.Count > 1)
                {
                    if (query.FromClause?.TableReferences is [NamedTableReference or QueryDerivedTable])
                    {
                        queryBuilder.Project(QueryOperand.Column(sourceAlias, "*"));
                        projected++;
                    }
                    else
                    {
                        Report(
                            definitionDepth > 0 ? ConversionRecordKind.Failure : ConversionRecordKind.Loss,
                            definitionDepth > 0
                                ? "The * beside other columns stands over several row sources, whose columns no alias names, and it is a part of an intermediate result the query reads; no artifact was generated."
                                : "The * beside other columns stands over several row sources, whose columns no alias names, and was dropped.",
                            QueryFeature.Projection);
                        dropped++;
                    }
                }

                continue;
            }

            if (element is not SelectScalarExpression scalar)
            {
                selectList.Positions.Add(null);
                Report(
                    ConversionRecordKind.Loss,
                    "A select element that is not a scalar expression was dropped.",
                    QueryFeature.Projection);
                dropped++;
                continue;
            }

            // The alias undecorated, with whether the source delimited it (AS "product.productId",
            // AS [Order]) - a name that is no identifier, which a target delimits in its own
            // spelling or refuses; written bare it is text no parser reads. T-SQL takes a string
            // literal in the place of an alias as a delimited identifier (AS 'Number of votes').
            var alias = scalar.ColumnName?.Value;
            var delimited = scalar.ColumnName?.Identifier is { QuoteType: not QuoteType.NotQuoted }
                            || scalar.ColumnName?.ValueExpression is StringLiteral;
            if (ReadProjection(scalar.Expression, alias, delimited, namedByPosition, out var unreadable) is { } operand)
            {
                selectList.Positions.Add(alias is null ? operand : QueryOperand.Column(null, alias));
                if (alias is not null)
                {
                    selectList.Aliases.TryAdd(alias, alias);
                }

                projected++;
            }
            else
            {
                selectList.Positions.Add(null);
                if (alias is not null)
                {
                    selectList.Dropped.Add(alias);
                }

                // A constant without an alias names nothing and is no column the source asked
                // for - EXISTS (SELECT 1 …) is the idiom; a construct the representation does
                // not carry is.
                if (unreadable)
                {
                    dropped++;
                }
            }
        }

        // A select list whose every element was dropped is no projection at all, which rule
        // Q3 reads as the whole row - another result than the columns the source asked for.
        // Inside an intermediate result each drop is a refusal of its own already.
        if (projected == 0 && dropped > 0 && definitionDepth == 0)
        {
            Report(
                ConversionRecordKind.Failure,
                "No element of the select list is one the query representation carries, and a query without them would return whole rows instead; no artifact was generated.",
                QueryFeature.Projection);
        }
    }

    /// <summary>
    /// One projected value (decision 107): a column, an aggregate over a column, the whole
    /// row as <c>COUNT(*)</c>, an expression - arithmetic, a function of the vocabulary,
    /// a CASE -, or a constant under an alias (decision 113). A column the text left
    /// unqualified stays so: which row of a join it belongs to is the schema's to say, and the
    /// builder template resolves it through the mapping - qualified here by the source alias,
    /// it named the first table of a join whatever table held it. A constant without an alias is not a shape
    /// any target names a column by and stays the loss it was - except in a member of a set
    /// operation after the leftmost, where SQL names the column after the leftmost member's
    /// by position (decision 112) and the builder gives it that name, as it does an
    /// expression there; a construct outside the vocabulary is dropped with a record that
    /// names it, under the category of expressions. Returns the operand projected, or null
    /// where nothing was.
    /// </summary>
    private QueryOperand? ReadProjection(ScalarExpression expression, string? alias, bool delimitedAlias, bool namedByPosition, out bool unreadable)
    {
        unreadable = false;
        var operand = ReadOperand(expression);

        if (operand is null)
        {
            unreadable = true;
            var (what, category) = (unread?.What, unread?.Category);
            unread = null;

            var reason = what is null
                ? $"The projected expression '{Describe(expression)}' is not a column, an aggregate or an expression the query representation carries"
                : $"The projected expression '{Describe(expression)}' uses {what}";

            // A column of a definition or a derived table is a column the query around it
            // reads by name; dropped, it would leave that query naming a column that does not
            // exist - an artifact no target runs -, so here the loss is a refusal (decision 070).
            if (definitionDepth > 0)
            {
                Report(
                    ConversionRecordKind.Failure,
                    $"{reason}, and it is a column of an intermediate result the query reads; no artifact was generated.",
                    category ?? QueryFeature.Projection);
                return null;
            }

            Report(
                ConversionRecordKind.Loss,
                $"{reason}, and was dropped.",
                category ?? QueryFeature.Projection);
            return null;
        }

        // A constant under an alias is a column of the result with a value every row shares -
        // the starting depth of a recursion is one (decision 113); without an alias it names
        // no column any target could read it by, and stays the loss it was - unless the
        // member it stands in takes its names from the leftmost member by position.
        if (operand.IsConstant && !operand.IsAggregate && alias is null && !namedByPosition)
        {
            Report(
                ConversionRecordKind.Loss,
                $"The projected expression '{Describe(expression)}' is a constant without an alias, which names no column, and was dropped.",
                QueryFeature.Projection);
            return null;
        }

        queryBuilder.Project(operand, alias, delimitedAlias);
        return operand;
    }

    private void ReadWhere(QuerySpecification query)
    {
        if (query.WhereClause is null)
        {
            return;
        }

        var condition = ReadCondition(query.WhereClause.SearchCondition);
        if (condition is null)
        {
            Refuse("WHERE clause", "a query emitted without its filter would return different rows", QueryFeature.Filtering);
            return;
        }

        queryBuilder.Where(condition);
    }

    private void ReadHaving(QuerySpecification query)
    {
        if (query.HavingClause is null)
        {
            return;
        }

        var condition = ReadCondition(query.HavingClause.SearchCondition);
        if (condition is null)
        {
            Refuse("HAVING clause", "a query emitted without its post-aggregation filter would return different rows", QueryFeature.PostAggregationFiltering);
            return;
        }

        queryBuilder.Having(condition);
    }

    private void ReadGroupBy(QuerySpecification query)
    {
        if (query.GroupByClause is null)
        {
            return;
        }

        // Grouping decides which rows come back, so a grouping read differently from the
        // source - an option dropped, a key left out - is a different query (decision 070).
        if (query.GroupByClause.GroupByOption != GroupByOption.None)
        {
            Report(
                ConversionRecordKind.Failure,
                $"GROUP BY {query.GroupByClause.GroupByOption} is not carried by the query representation, and a query grouped differently would return different rows; no artifact was generated.",
                QueryFeature.Grouping);
        }

        foreach (var specification in query.GroupByClause.GroupingSpecifications)
        {
            // A column, bare where the text left it bare, as the projection is; or since
            // decision 113 an expression, which the builder template holds the projection,
            // the HAVING and the ordering to.
            if (specification is ExpressionGroupingSpecification { Expression: { } written }
                && ReadOperand(written) is { } key
                && (key is { IsColumn: true, IsAggregate: false } || key is { IsExpression: true, IsAggregate: false }))
            {
                queryBuilder.GroupBy(key);
                continue;
            }

            // ROLLUP, CUBE and GROUPING SETS add rows of subtotals to those of the grouping; the
            // representation carries none of them (decision 244) and the refusal names the one
            // the query uses, with the text it wrote.
            var grouped = specification switch
            {
                RollupGroupingSpecification => "ROLLUP",
                CubeGroupingSpecification => "CUBE",
                GroupingSetsGroupingSpecification => "GROUPING SETS",
                GrandTotalGroupingSpecification => "the grand total ()",
                _ => null,
            };

            if (grouped is not null)
            {
                unread = null;
                Report(
                    ConversionRecordKind.Failure,
                    $"The grouping uses {grouped} in '{Print(specification)}', which adds rows of subtotals the query representation does not carry, and a query grouped without it would return different rows; no artifact was generated.",
                    QueryFeature.Grouping);
                continue;
            }

            var (what, category) = unread ?? ("a grouping key that is neither a column nor an expression", QueryFeature.Grouping);
            unread = null;
            Report(
                ConversionRecordKind.Failure,
                $"The grouping uses {what}, and a query grouped differently would return different rows; no artifact was generated.",
                category ?? QueryFeature.Grouping);
        }
    }

    /// <summary>
    /// The ordering keys (decision 107): a column, an aggregate - <c>ORDER BY COUNT(*) DESC</c>,
    /// which used to be dropped -, an expression, or an alias of the projection, which the
    /// grammar hands over as an unqualified column and SQL Server pairs with the alias without
    /// regard to case, so the key takes the spelling the alias was declared with. A bare number
    /// is a position in T-SQL, not a value: it names the element of the select list at that
    /// position, and a string literal that spells an alias of the select list names that alias,
    /// as SQL Server reads both. A key that names nothing the representation carries - a
    /// position of an element it does not carry, the alias of a dropped projection, a construct
    /// outside the vocabulary - is the loss it was; under TOP or OFFSET it decides which rows
    /// the slice keeps, and the query is refused (decisions 053 and 070).
    /// </summary>
    private void ReadOrderBy(QuerySpecification query)
    {
        if (query.OrderByClause is null)
        {
            return;
        }

        var sliced = query.TopRowFilter is not null || query.OffsetClause is not null;

        foreach (var element in query.OrderByClause.OrderByElements)
        {
            var ascending = element.SortOrder != SortOrder.Descending;
            var written = Unparenthesize(element.Expression);

            // ORDER BY (SELECT NULL): the key T-SQL is given where OFFSET wants an ORDER BY and
            // the query has no ordering to state - the form the SQL builder itself writes. It
            // orders by one constant, which is no ordering, and is read as none.
            if (IsOrderNeutral(written))
            {
                continue;
            }

            QueryOperand? key;
            string? lost = null;

            if (written is IntegerLiteral position)
            {
                key = int.TryParse(position.Value, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var index)
                      && index >= 1 && index <= selectList.Positions.Count
                    ? selectList.Positions[index - 1]
                    : null;
                lost = key is null ? $"the position '{position.Value}' of an element of the select list, which the query representation does not carry" : null;
            }
            else if (written is StringLiteral literal && selectList.Aliases.TryGetValue(literal.Value, out var spelled))
            {
                key = QueryOperand.Column(null, spelled);
            }
            else
            {
                key = ReadOperand(element.Expression);

                if (key is { IsColumn: true, Table: null, Function: null } bare)
                {
                    if (selectList.Dropped.Contains(bare.Property!) && !selectList.Aliases.ContainsKey(bare.Property!))
                    {
                        lost = $"the alias '{bare.Property}' of a projection that was dropped";
                        key = null;
                    }
                    else if (selectList.Aliases.TryGetValue(bare.Property!, out var declared))
                    {
                        key = QueryOperand.Column(null, declared);
                    }
                }

                if (key is { IsConstant: true })
                {
                    key = null;
                }
            }

            if (key is not null)
            {
                queryBuilder.OrderBy(key, ascending);
                continue;
            }

            var (what, category) = lost is not null
                ? (lost, QueryFeature.Ordering)
                : (unread?.What, unread?.Category);
            unread = null;

            // What the key is, then why it is not carried - in one sentence whether or not the
            // reading named the construct.
            var reason = what is null
                ? $"The ordering key '{Print(element.Expression)}' is not a column, an aggregate or an expression the query representation carries"
                : $"The ordering key '{Print(element.Expression)}' uses {what}";

            if (sliced)
            {
                Report(
                    ConversionRecordKind.Failure,
                    $"{reason}, and the query slices its rows with TOP or OFFSET, so without the key it would keep other rows; no artifact was generated.",
                    category ?? QueryFeature.Ordering);
                continue;
            }

            Report(
                ConversionRecordKind.Loss,
                $"{reason}, and was dropped.",
                category ?? QueryFeature.Ordering);
        }
    }

    /// <summary>
    /// Whether an ordering key is a scalar subquery that selects one literal from no table -
    /// <c>(SELECT NULL)</c>, <c>(SELECT 1)</c> -, the same value for every row: T-SQL takes it
    /// where it refuses a bare constant, and it states no ordering.
    /// </summary>
    private static bool IsOrderNeutral(ScalarExpression key)
        => key is ScalarSubquery
        {
            QueryExpression: QuerySpecification
            {
                FromClause: null,
                WhereClause: null,
                TopRowFilter: null,
                SelectElements: [SelectScalarExpression { Expression: Literal }],
            },
        };

    private ConditionNode? ReadCondition(BooleanExpression? expression)
    {
        ReaderStack.Ensure();

        switch (expression)
        {
            case BooleanParenthesisExpression parenthesis:
                return ReadCondition(parenthesis.Expression);

            case BooleanNotExpression not:
                {
                    var operand = ReadCondition(not.Expression);
                    return operand is null ? null : new NotCondition(operand);
                }

            case BooleanBinaryExpression binary:
                {
                    var op = binary.BinaryExpressionType == BooleanBinaryExpressionType.And
                        ? LogicalOperator.And
                        : LogicalOperator.Or;

                    var left = ReadCondition(binary.FirstExpression);
                    var right = ReadCondition(binary.SecondExpression);
                    if (left is null || right is null)
                    {
                        return null;
                    }

                    var operands = new List<ConditionNode>();
                    Flatten(left, op, operands);
                    Flatten(right, op, operands);
                    return new LogicalCondition(op, operands);
                }

            case BooleanIsNullExpression isNull:
                {
                    var operand = ReadOperand(isNull.Expression);
                    return operand is null
                        ? null
                        : new ComparisonCondition(
                            operand,
                            isNull.IsNot ? ComparisonOperator.IsNotNull : ComparisonOperator.IsNull);
                }

            case BooleanComparisonExpression comparison:
                {
                    var op = MapOperator(comparison.ComparisonType);
                    var left = ReadOperand(comparison.FirstExpression);
                    var right = ReadOperand(comparison.SecondExpression);
                    return op is null || left is null || right is null
                        ? null
                        : new ComparisonCondition(left, op.Value, right);
                }

            case ExistsPredicate exists:
                return new ComparisonCondition(
                    QueryOperand.Nested(ReadSubQueryOperand(exists.Subquery.QueryExpression)),
                    ComparisonOperator.Exists);

            // A comparison against the rows of a subquery under ALL, ANY or SOME (decision
            // 119); ScriptDom reads SOME as Any. The compared value is read in the enclosing
            // scope before the nested one opens, so a correlated subquery sees the aliases it
            // refers to and the outer value is never taken for one of the subquery's columns.
            case SubqueryComparisonPredicate quantified:
                {
                    var op = MapOperator(quantified.ComparisonType);
                    var left = ReadOperand(quantified.Expression);
                    if (op is null || left is null)
                    {
                        return null;
                    }

                    var subQuery = QueryOperand.Nested(ReadSubQueryOperand(quantified.Subquery.QueryExpression));
                    if (quantified.SubqueryComparisonPredicateType == SubqueryComparisonPredicateType.None)
                    {
                        return new ComparisonCondition(left, op.Value, subQuery);
                    }

                    var quantifier = quantified.SubqueryComparisonPredicateType == SubqueryComparisonPredicateType.All
                        ? Quantifier.All
                        : Quantifier.Any;
                    if (QuantifiedComparisons.RewriteNote(op.Value, quantifier) is { } note)
                    {
                        Report(ConversionRecordKind.Convention, note, QueryFeature.Subquery);
                    }

                    return ComparisonCondition.Quantified(left, op.Value, quantifier, subQuery);
                }

            // IN carries two right sides: a subquery (decision 061) and a list of values
            // (decision 074). NOT IN is a negation over either.
            case InPredicate inPredicate:
                {
                    var value = ReadOperand(inPredicate.Expression);
                    var right = inPredicate.Subquery is not null
                        ? QueryOperand.Nested(ReadSubQueryOperand(inPredicate.Subquery.QueryExpression))
                        : ReadCollectionParameter(inPredicate.Values) ?? ReadValueList(inPredicate.Values);
                    if (value is null || right is null)
                    {
                        return null;
                    }

                    ConditionNode inNode = new ComparisonCondition(value, ComparisonOperator.In, right);
                    return inPredicate.NotDefined ? new NotCondition(inNode) : inNode;
                }

            case LikePredicate like:
                {
                    var left = ReadOperand(like.FirstExpression);
                    var right = ReadOperand(like.SecondExpression);
                    if (left is null || right is null)
                    {
                        return null;
                    }

                    // The escape character travels on the comparison (decision 102), as the
                    // character the query wrote. A variable in its place is a fact about how
                    // the pattern reads that the caller would supply, which the representation
                    // does not carry - and a pattern read without its escape treats the
                    // escaped wildcard as a wildcard again (decision 070).
                    string? escape = null;
                    if (like.EscapeExpression is StringLiteral literalEscape)
                    {
                        escape = literalEscape.Value;
                    }
                    else if (like.EscapeExpression is not null)
                    {
                        Report(
                            ConversionRecordKind.Failure,
                            $"The ESCAPE clause of a LIKE predicate names '{Print(like.EscapeExpression)}', which is not a string literal; the query representation carries the escape as a character the query states, and a pattern matched without it would select different rows; no artifact was generated.",
                            QueryFeature.Filtering);
                        return null;
                    }

                    ConditionNode node = new ComparisonCondition(left, ComparisonOperator.Like, right, escape);
                    return like.NotDefined ? new NotCondition(node) : node;
                }

            // BETWEEN is rewritten as two comparisons, which rule Q14 explicitly permits and
            // which is exact rather than approximate.
            case BooleanTernaryExpression ternary
                when ternary.TernaryExpressionType is BooleanTernaryExpressionType.Between
                    or BooleanTernaryExpressionType.NotBetween:
                {
                    var value = ReadOperand(ternary.FirstExpression);
                    var low = ReadOperand(ternary.SecondExpression);
                    var high = ReadOperand(ternary.ThirdExpression);
                    if (value is null || low is null || high is null)
                    {
                        return null;
                    }

                    Report(
                        ConversionRecordKind.Convention,
                        "A BETWEEN predicate was rewritten as a pair of comparisons (rule Q14).",
                        QueryFeature.Filtering);

                    ConditionNode node = new LogicalCondition(LogicalOperator.And,
                    [
                        new ComparisonCondition(value, ComparisonOperator.GreaterThanOrEqual, low),
                        new ComparisonCondition(value, ComparisonOperator.LessThanOrEqual, high),
                    ]);

                    return ternary.TernaryExpressionType == BooleanTernaryExpressionType.NotBetween
                        ? new NotCondition(node)
                        : node;
                }

            default:
                return null;
        }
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

    /// <summary>
    /// One operand of the six shapes (decisions 024, 061, 074, 083, 107): a column, a
    /// literal, a subquery, a variable as the parameter of the query, and since decision 107
    /// an expression - arithmetic and concatenation, a function of the closed vocabulary, a
    /// CASE - with an aggregate over a column or over an expression as the aggregate shape.
    /// Null for what the representation does not carry, with the construct named in
    /// <see cref="unread"/> for the clause to refuse or the projection to drop by name.
    /// </summary>
    private QueryOperand? ReadOperand(ScalarExpression? expression)
    {
        ReaderStack.Ensure();

        // A collation changes how the value matches, orders and groups - case and accents
        // included -, and the representation carries none: a query read without it would
        // return other rows (rule of 070), so it is refused by name wherever it stands, the
        // value itself read on so that every reason reaches the caller at once.
        if (expression is PrimaryExpression { Collation: { } collation } && collated.Add(expression))
        {
            Report(
                ConversionRecordKind.Failure,
                $"The query reads '{Print(expression)}' under the collation {collation.Value}, which the query representation does not carry, and without it the value matches, orders and groups otherwise; no artifact was generated.",
                QueryFeature.Expression);
        }

        switch (expression)
        {
            case ParenthesisExpression parenthesis:
                return ReadOperand(parenthesis.Expression);

            case ColumnReferenceExpression column when ReadColumn(column) is { } reference:
                return QueryOperand.Column(reference.Table, reference.Column);

            case ScriptDomLiteral literal:
                return QueryOperand.Value(ReadConstant(literal));

            case UnaryExpression unary when unary.UnaryExpressionType == UnaryExpressionType.Negative
                                            && unary.Expression is ScriptDomLiteral inner:
                {
                    var constant = ReadConstant(inner);
                    return QueryOperand.Value(constant.Type is null
                        ? QueryConstant.Unrecognized("-" + constant.Text)
                        : QueryConstant.Of("-" + constant.Text, constant.Type.Value));
                }

            case BinaryExpression binary:
                return ReadBinary(binary);

            case FunctionCall call:
                return ReadFunctionCall(call);

            case CoalesceExpression coalesce:
                return ReadCall(QueryFunction.Coalesce, coalesce.Expressions, coalesce);

            case SearchedCaseExpression searched:
                return ReadSearchedCase(searched);

            case SimpleCaseExpression simple:
                return ReadSimpleCase(simple);

            case ScalarSubquery scalar:
                return QueryOperand.Nested(ReadSubQueryOperand(scalar.QueryExpression));

            case CastCall cast:
                return ReadCast(cast);

            // CURRENT_TIMESTAMP without parentheses is the grammar's own call, not a function
            // call by name - which is how the T-SQL writer spells the current moment, so that
            // its own text reads back (decision 107).
            case ParameterlessCall { ParameterlessCallType: ParameterlessCallType.CurrentTimestamp }:
                return QueryOperand.Computed(ModelExpression.Call(QueryFunction.CurrentTimestamp, []));

            // A T-SQL variable in operand position is a parameter of the query: the value
            // the caller binds (decision 083). The @ is T-SQL's decoration and is stripped,
            // the way the quotes of a string literal are - the model carries the bare name.
            // The scalar comes along only where the source stated one (decision 084);
            // otherwise the builder template derives it from the other side.
            case VariableReference variable:
                {
                    var name = variable.Name.TrimStart('@');
                    return QueryOperand.Bound(Parameter(name, StatedFor(name), isCollection: false));
                }

            case null:
                return null;

            default:
                // CONVERT, a NULLIF, an IIF, a subquery with more than one column and the
                // rest of what T-SQL computes: outside the vocabulary, named.
                unread ??= ($"'{Print(expression)}', which is a construct outside the vocabulary of expressions the query representation carries", QueryFeature.Expression);
                return null;
        }
    }

    /* ---- expressions (decision 107) --------------------------------------------------- */

    /// <summary>
    /// The arithmetic operators, and <c>+</c> as a concatenation where a side is a string
    /// literal or an expression whose scalar is a string by its own shape; a <c>+</c> over
    /// two columns is carried as an addition and the builder's gate, which has the mapping,
    /// says whether it concatenates. The bitwise operators have no counterpart in three of
    /// the four targets and stay outside the vocabulary.
    /// </summary>
    private QueryOperand? ReadBinary(BinaryExpression binary)
    {
        ExpressionOperator? op = binary.BinaryExpressionType switch
        {
            BinaryExpressionType.Add => ExpressionOperator.Add,
            BinaryExpressionType.Subtract => ExpressionOperator.Subtract,
            BinaryExpressionType.Multiply => ExpressionOperator.Multiply,
            BinaryExpressionType.Divide => ExpressionOperator.Divide,
            BinaryExpressionType.Modulo => ExpressionOperator.Modulo,
            _ => null,
        };

        if (op is null)
        {
            unread ??= ($"the operator {binary.BinaryExpressionType} in '{Print(binary)}', which is outside the vocabulary of expressions the query representation carries", QueryFeature.Expression);
            return null;
        }

        var left = ReadOperand(binary.FirstExpression);
        var right = ReadOperand(binary.SecondExpression);
        if (left is null || right is null || !IsLeaf(left, binary.FirstExpression) || !IsLeaf(right, binary.SecondExpression))
        {
            return null;
        }

        if (op == ExpressionOperator.Add && (ReadsAsString(left) || ReadsAsString(right)))
        {
            op = ExpressionOperator.Concat;
        }

        return QueryOperand.Computed(ModelExpression.Binary(op.Value, left, right));
    }

    /// <summary>A value that is a string by the shape the reader saw: a string literal, or an expression that yields one.</summary>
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
    /// A leaf of an expression: a list of values and a collection parameter have no place in
    /// one (decision 107), and the factory would refuse them; refused here first, by name.
    /// </summary>
    private bool IsLeaf(QueryOperand operand, ScalarExpression written)
    {
        if (operand.IsValueList || operand.Parameter?.IsCollection == true)
        {
            unread ??= ($"the collection '{Print(written)}' inside an expression, which no target computes with", QueryFeature.Expression);
            return false;
        }

        return true;
    }

    /// <summary>
    /// A function call: one of the five aggregates over a column, over the whole row or
    /// over an expression; a function of the vocabulary under its T-SQL name - <c>ISNULL</c>
    /// is its own, typed by its first argument (decision 252), <c>CONCAT</c> of several arguments is nested, <c>GETDATE()</c>
    /// and <c>CURRENT_TIMESTAMP</c> are the same moment, and since decision 113
    /// <c>DATEADD</c>, <c>DATEDIFF</c>, <c>ROUND</c>, <c>SQRT</c>, <c>STRING_AGG</c> and the
    /// three ranking functions and the five aggregates over a window; anything else -
    /// <c>REPLACE</c>, <c>SYSDATETIME()</c>, a window with a frame - is outside the vocabulary and named.
    /// </summary>
    private QueryOperand? ReadFunctionCall(FunctionCall call)
    {
        var name = call.FunctionName.Value.ToUpperInvariant();

        if (call.OverClause is not null)
        {
            return ReadWindow(call, name);
        }

        if (name is "COUNT" or "SUM" or "MIN" or "MAX" or "AVG")
        {
            return ReadAggregate(call, name);
        }

        switch (name)
        {
            case "DATEADD": return ReadDateFunction(QueryFunction.DateAdd, call);
            case "DATEDIFF": return ReadDateFunction(QueryFunction.DateDiff, call);
            case "ROUND" when call.Parameters.Count == 2: return ReadCall(QueryFunction.Round, call.Parameters, call);
            case "ROUND":
                unread ??= ($"'{Print(call)}', a ROUND whose third argument truncates instead of rounding, which the vocabulary of expressions does not carry", QueryFeature.Expression);
                return null;
            case "SQRT": return ReadCall(QueryFunction.Sqrt, call.Parameters, call);
            case "STRING_AGG": return ReadListAggregate(call);
            case "UPPER": return ReadCall(QueryFunction.Upper, call.Parameters, call);
            case "LOWER": return ReadCall(QueryFunction.Lower, call.Parameters, call);
            case "TRIM": return ReadCall(QueryFunction.Trim, call.Parameters, call);
            case "RTRIM" when call.Parameters.Count == 1: return ReadCall(QueryFunction.TrimEnd, call.Parameters, call);
            case "SUBSTRING": return ReadCall(QueryFunction.Substring, call.Parameters, call);
            case "LEN": return ReadCall(QueryFunction.Length, call.Parameters, call);
            case "ISNULL": return ReadCall(QueryFunction.IsNull, call.Parameters, call);
            case "COALESCE": return ReadCall(QueryFunction.Coalesce, call.Parameters, call);
            case "ABS": return ReadCall(QueryFunction.Abs, call.Parameters, call);
            case "YEAR": return ReadCall(QueryFunction.Year, call.Parameters, call);
            case "MONTH": return ReadCall(QueryFunction.Month, call.Parameters, call);
            case "DAY": return ReadCall(QueryFunction.Day, call.Parameters, call);
            case "GETDATE":
            case "CURRENT_TIMESTAMP":
                return ReadCall(QueryFunction.CurrentTimestamp, call.Parameters, call);
            case "CONCAT": return ReadConcat(call);
            default:
                unread ??= ($"the function {name} in '{Print(call)}', which is outside the vocabulary of expressions the query representation carries", QueryFeature.Expression);
                return null;
        }
    }

    /// <summary>
    /// A function over a window: a ranking function (decision 113) - <c>ROW_NUMBER</c>,
    /// <c>RANK</c> or <c>DENSE_RANK</c>, without an argument, with the partitions and the
    /// ordering of its OVER clause - or one of the five aggregates over one argument (decision
    /// 161), whose ordering is optional. A frame of rows, DISTINCT inside a window aggregate
    /// and any other function compute something the vocabulary has no place for - carried
    /// otherwise they would hold another value - and are refused by name; an aggregate over
    /// an aggregate is refused as the plain aggregate refuses it; where the window stands is
    /// the builder template's to judge.
    /// </summary>
    private QueryOperand? ReadWindow(FunctionCall call, string name)
    {
        RankingFunction? ranking = name switch
        {
            "ROW_NUMBER" => RankingFunction.RowNumber,
            "RANK" => RankingFunction.Rank,
            "DENSE_RANK" => RankingFunction.DenseRank,
            _ => null,
        };
        var aggregate = ModelExpression.WindowAggregates.Contains(name) ? name : null;

        var over = call.OverClause;
        if (over.WindowFrameClause is not null)
        {
            unread ??= ($"the windowed function '{Print(call)}' with a frame of rows, which the vocabulary of expressions does not carry", QueryFeature.WindowFunction);
            return null;
        }

        if (ranking is null && aggregate is null)
        {
            unread ??= ($"the windowed function '{Print(call)}', which is neither a ranking function nor an aggregate the vocabulary of expressions carries over a window", QueryFeature.WindowFunction);
            return null;
        }

        QueryOperand? argument = null;
        if (ranking is not null)
        {
            if (call.Parameters.Count > 0 || over.OrderByClause is null)
            {
                unread ??= ($"the windowed function '{Print(call)}' - a ranking with an argument, or without an ordering - which the vocabulary of expressions does not carry", QueryFeature.WindowFunction);
                return null;
            }
        }
        else
        {
            if (call.UniqueRowFilter == UniqueRowFilter.Distinct)
            {
                unread ??= ($"'{Print(call)}', an aggregate over distinct values inside a window, which SQL Server does not compute", QueryFeature.WindowFunction);
                return null;
            }

            var parameter = call.Parameters.FirstOrDefault();
            if (parameter is ColumnReferenceExpression { ColumnType: ColumnType.Wildcard })
            {
                if (aggregate != "COUNT")
                {
                    unread ??= ($"'{Print(call)}', an aggregate over the whole row that is not COUNT", QueryFeature.Aggregation);
                    return null;
                }

                argument = QueryOperand.Column(sourceAlias, "*");
            }
            else
            {
                if (parameter is null || call.Parameters.Count != 1)
                {
                    unread ??= ($"'{Print(call)}', an aggregate without exactly one argument", QueryFeature.Aggregation);
                    return null;
                }

                argument = ReadOperand(parameter);
                if (argument is null || !IsLeaf(argument, parameter))
                {
                    return null;
                }

                if (argument.IsAggregate)
                {
                    Report(
                        ConversionRecordKind.Failure,
                        $"The aggregate {aggregate} stands over '{argument}', which is an aggregate itself, and no target writes an aggregate over an aggregate; no artifact was generated.",
                        QueryFeature.Expression);
                    return argument;
                }
            }
        }

        var partitions = new List<QueryOperand>(over.Partitions.Count);
        foreach (var written in over.Partitions)
        {
            if (ReadOperand(written) is not { } partition || !IsLeaf(partition, written))
            {
                return null;
            }

            partitions.Add(partition);
        }

        var ordering = over.OrderByClause is null ? [] : ReadOrdering(over.OrderByClause.OrderByElements);
        if (ordering is null)
        {
            return null;
        }

        return QueryOperand.Computed(ranking is not null
            ? ModelExpression.Window(ranking.Value, partitions, ordering)
            : ModelExpression.Window(aggregate!, argument!, partitions, ordering));
    }

    /// <summary>The keys of an ordering inside a window or a list aggregate (decision 113); null when one of them is not carried.</summary>
    private List<OrderingKey>? ReadOrdering(IList<ExpressionWithSortOrder> elements)
    {
        var ordering = new List<OrderingKey>(elements.Count);
        foreach (var element in elements)
        {
            if (ReadOperand(element.Expression) is not { } key || !IsLeaf(key, element.Expression))
            {
                return null;
            }

            ordering.Add(new OrderingKey(key, element.SortOrder != SortOrder.Descending));
        }

        return ordering;
    }

    /// <summary>
    /// <c>DATEADD</c> or <c>DATEDIFF</c> (decision 113): the datepart, a keyword T-SQL hands
    /// over as an identifier, read into the unit of the vocabulary - its abbreviations too -,
    /// and the two arguments after it. A datepart outside the units of the vocabulary - a day
    /// of the year, a weekday, a microsecond, a nanosecond - is refused by name.
    /// </summary>
    private QueryOperand? ReadDateFunction(QueryFunction function, FunctionCall call)
    {
        if (call.Parameters.Count != 3 || call.Parameters[0] is not IdentifierLiteral datepart)
        {
            unread ??= ($"'{Print(call)}', which is not a datepart and two arguments", QueryFeature.Expression);
            return null;
        }

        DateUnit? unit = datepart.Value.ToLowerInvariant() switch
        {
            "year" or "yy" or "yyyy" => DateUnit.Year,
            "month" or "mm" or "m" => DateUnit.Month,
            "day" or "dd" or "d" => DateUnit.Day,
            "hour" or "hh" => DateUnit.Hour,
            "minute" or "mi" or "n" => DateUnit.Minute,
            "second" or "ss" or "s" => DateUnit.Second,
            "quarter" or "qq" or "q" => DateUnit.Quarter,
            "week" or "wk" or "ww" => DateUnit.Week,
            "millisecond" or "ms" => DateUnit.Millisecond,
            _ => null,
        };

        if (unit is null)
        {
            unread ??= ($"the datepart {datepart.Value} in '{Print(call)}', which is not one of the units the vocabulary of expressions carries", QueryFeature.Expression);
            return null;
        }

        var arguments = new List<QueryOperand>(2);
        foreach (var written in call.Parameters.Skip(1))
        {
            if (ReadOperand(written) is not { } argument || !IsLeaf(argument, written))
            {
                return null;
            }

            arguments.Add(argument);
        }

        return QueryOperand.Computed(ModelExpression.Call(function, arguments, unit));
    }

    /// <summary>
    /// <c>STRING_AGG(value, separator) [WITHIN GROUP (ORDER BY …)]</c> (decision 113): the
    /// separator is a string the query states, as the escape of a LIKE is; a separator the
    /// caller would supply is a fact the representation does not carry.
    /// </summary>
    private QueryOperand? ReadListAggregate(FunctionCall call)
    {
        if (call.Parameters.Count != 2 || call.Parameters[1] is not StringLiteral separator || call.UniqueRowFilter == UniqueRowFilter.Distinct)
        {
            unread ??= ($"'{Print(call)}', a STRING_AGG whose separator is not a string literal", QueryFeature.ListAggregation);
            return null;
        }

        if (ReadOperand(call.Parameters[0]) is not { } value || !IsLeaf(value, call.Parameters[0]))
        {
            return null;
        }

        var ordering = call.WithinGroupClause is { OrderByClause: { } order } ? ReadOrdering(order.OrderByElements) : [];
        return ordering is null ? null : QueryOperand.Computed(ModelExpression.ListAggregate(value, separator.Value, ordering));
    }

    /// <summary>
    /// The scalar of a parameter's conversion the writers of the Java targets write (decisions
    /// 236 and 237): time, datetime2 and datetimeoffset without a precision or with 7, datetime,
    /// and datetime over a datetime2 - each over a bare variable. Null for anything else, which
    /// <see cref="ReadCast"/> then reads as any other conversion.
    /// </summary>
    private static ScalarType? ParameterCast(CastCall cast)
    {
        static bool Full(SqlDataTypeReference type) => type.Parameters.Count == 0 || type.Parameters is [IntegerLiteral { Value: "7" }];

        var scalar = cast.DataType switch
        {
            SqlDataTypeReference { SqlDataTypeOption: SqlDataTypeOption.Time } t when Full(t) => ScalarType.TimeOfDay,
            SqlDataTypeReference { SqlDataTypeOption: SqlDataTypeOption.DateTime2 } t when Full(t) => ScalarType.DateTime,
            SqlDataTypeReference { SqlDataTypeOption: SqlDataTypeOption.DateTimeOffset } t when Full(t) => ScalarType.DateTimeOffset,
            SqlDataTypeReference { SqlDataTypeOption: SqlDataTypeOption.DateTime, Parameters.Count: 0 } => ScalarType.DateTime,
            _ => (ScalarType?)null,
        };

        var operand = Unparenthesize(cast.Parameter);
        var bare = operand is VariableReference
            || (cast.DataType is SqlDataTypeReference { SqlDataTypeOption: SqlDataTypeOption.DateTime }
                && operand is CastCall { DataType: SqlDataTypeReference { SqlDataTypeOption: SqlDataTypeOption.DateTime2 } through } inner
                && Full(through) && Unparenthesize(inner.Parameter) is VariableReference);

        return bare ? scalar : null;
    }

    /// <summary>
    /// <c>CAST(x AS type)</c> (decision 113), read only where the type is one the writer of
    /// the escape path writes back for a scalar of the vocabulary: <c>INT</c>, <c>BIGINT</c>,
    /// <c>REAL</c>, bare <c>FLOAT</c> and <c>NVARCHAR(MAX)</c>. A conversion with a length, a
    /// precision or into text that is not unicode could cut or change the value, which the
    /// model - carrying the scalar and not the type - would not carry, so it is refused by
    /// name; so is a conversion into anything else. A parameter converted into a temporal type the
    /// Java targets write is read as the parameter (<see cref="ParameterCast"/>).
    /// </summary>
    private QueryOperand? ReadCast(CastCall cast)
    {
        // A parameter converted into time, datetime2 or datetimeoffset of full precision, into
        // datetime, or through a datetime2 into a datetime, is that parameter, typed: the native
        // SQL of the Java targets writes a temporal value the implementation binds inexactly that
        // way, its ISO text bound, and a moment compared with a datetime column as its conversion
        // into datetime (decisions 236 and 237).
        if (ParameterCast(cast) is { } converted)
        {
            var inner = Unparenthesize(cast.Parameter) is CastCall through && converted == ScalarType.DateTime ? through.Parameter : cast.Parameter;
            if (ReadOperand(inner) is { IsParameter: true, Function: null, Parameter: { IsCollection: false } parameter }
                && (parameter.Type is null || parameter.Type == converted))
            {
                return QueryOperand.Bound(parameter.WithType(converted));
            }

            unread ??= ($"the conversion '{Print(cast)}', whose type is not one the vocabulary converts into without a length or a precision that could change the value", QueryFeature.Expression);
            return null;
        }

        ScalarType? scalar = cast.DataType switch
        {
            SqlDataTypeReference { SqlDataTypeOption: SqlDataTypeOption.Int, Parameters.Count: 0 } => ScalarType.Int,
            SqlDataTypeReference { SqlDataTypeOption: SqlDataTypeOption.BigInt, Parameters.Count: 0 } => ScalarType.Long,
            SqlDataTypeReference { SqlDataTypeOption: SqlDataTypeOption.Real, Parameters.Count: 0 } => ScalarType.Float,
            SqlDataTypeReference { SqlDataTypeOption: SqlDataTypeOption.Float, Parameters.Count: 0 } => ScalarType.Double,
            SqlDataTypeReference { SqlDataTypeOption: SqlDataTypeOption.NVarChar, Parameters: [MaxLiteral] } => ScalarType.String,
            _ => null,
        };

        if (scalar is null)
        {
            unread ??= ($"the conversion '{Print(cast)}', whose type is not one the vocabulary converts into without a length or a precision that could change the value", QueryFeature.Expression);
            return null;
        }

        if (ReadOperand(cast.Parameter) is not { } value || !IsLeaf(value, cast.Parameter))
        {
            return null;
        }

        return QueryOperand.Computed(ModelExpression.Call(QueryFunction.Cast, [value], castTo: scalar));
    }

    /// <summary>
    /// One of the five aggregates: over the whole row (<c>COUNT(*)</c>, the star parsed as a
    /// wildcard column), over a column, or over an expression (decision 107), with DISTINCT
    /// inside the function as the modifier of the aggregate (decision 102).
    /// </summary>
    private QueryOperand? ReadAggregate(FunctionCall call, string function)
    {
        var distinct = call.UniqueRowFilter == UniqueRowFilter.Distinct;
        var parameter = call.Parameters.FirstOrDefault();

        if (parameter is ColumnReferenceExpression { ColumnType: ColumnType.Wildcard })
        {
            return QueryOperand.Column(sourceAlias, "*", function, distinct);
        }

        if (parameter is null || call.Parameters.Count != 1)
        {
            unread ??= ($"'{Print(call)}', an aggregate without exactly one argument", QueryFeature.Aggregation);
            return null;
        }

        var argument = ReadOperand(parameter);
        if (argument is null || !IsLeaf(argument, parameter))
        {
            return null;
        }

        // An aggregate over an aggregate - MAX(SUM(x)), MAX(COUNT(*)) - has no form in any
        // target, and the operand holds one aggregate: rebuilt under the outer function it
        // would lose the inner one and compute another value. The template's gate refuses the
        // aggregate it finds inside an expression (decision 107); this one is refused here, in
        // the gate's words, and reading goes on over the inner aggregate.
        if (argument.IsAggregate)
        {
            Report(
                ConversionRecordKind.Failure,
                $"The aggregate {function} stands over '{argument}', which is an aggregate itself, and no target writes an aggregate over an aggregate; no artifact was generated.",
                QueryFeature.Expression);
            return argument;
        }

        if (argument.IsColumn)
        {
            return QueryOperand.Column(argument.Table, argument.Property!, function, distinct);
        }

        if (argument.IsConstant)
        {
            return QueryOperand.Value(argument.Constant!, function);
        }

        if (argument.IsParameter)
        {
            return QueryOperand.Bound(argument.Parameter!, function);
        }

        if (argument.IsExpression)
        {
            return QueryOperand.Computed(argument.Expression!, function, distinct);
        }

        unread ??= ($"'{Print(call)}', an aggregate over a subquery", QueryFeature.Aggregation);
        return null;
    }

    /// <summary>
    /// A call of a function of the vocabulary; an arity the function does not take is named and
    /// refused, as the factory would refuse it. The call is printed only for the refusal: a
    /// print at every level of a nesting would print the subtree below it again each time.
    /// </summary>
    private QueryOperand? ReadCall(QueryFunction function, IList<ScalarExpression> written, TSqlFragment call)
    {
        var (least, most) = ModelExpression.Arity(function);
        if (written.Count < least || written.Count > most)
        {
            unread ??= ($"'{Print(call)}', whose number of arguments the function {function} of the vocabulary does not take", QueryFeature.Expression);
            return null;
        }

        var arguments = new List<QueryOperand>(written.Count);
        foreach (var expression in written)
        {
            var argument = ReadOperand(expression);
            if (argument is null || !IsLeaf(argument, expression))
            {
                return null;
            }

            arguments.Add(argument);
        }

        return QueryOperand.Computed(ModelExpression.Call(function, arguments));
    }

    /// <summary>
    /// CONCAT of any number of arguments as a left-nested concatenation - the model is binary
    /// and a target with an n-ary spelling flattens it again. The concatenation of the model is
    /// SQL's <c>+</c> over text, which yields NULL from a NULL and takes no number, while
    /// CONCAT converts each argument into text and takes a NULL for the empty string; so each
    /// argument is read as exactly that, <c>COALESCE(CAST(x AS NVARCHAR(MAX)), '')</c>, in the
    /// vocabulary every target writes - a string literal is the text already, and a NULL the
    /// empty string. The T-SQL writer folds the shape back into CONCAT
    /// (<see cref="SqlQueryVisitor"/>).
    /// </summary>
    private QueryOperand? ReadConcat(FunctionCall call)
    {
        if (call.Parameters.Count < 2)
        {
            unread ??= ($"'{Print(call)}', a CONCAT of fewer than two arguments", QueryFeature.Expression);
            return null;
        }

        QueryOperand? result = null;
        foreach (var expression in call.Parameters)
        {
            QueryOperand argument;
            if (Unparenthesize(expression) is NullLiteral)
            {
                argument = QueryOperand.Value(QueryConstant.Of(string.Empty, ScalarType.String));
            }
            else
            {
                if (ReadOperand(expression) is not { } read || !IsLeaf(read, expression))
                {
                    return null;
                }

                argument = read is { IsConstant: true, IsAggregate: false, Constant.Type: ScalarType.String }
                    ? read
                    : AsConcatenatedText(read);
            }

            result = result is null ? argument : QueryOperand.Computed(ModelExpression.Binary(ExpressionOperator.Concat, result, argument));
        }

        return result;
    }

    /// <summary>One argument of CONCAT as the text CONCAT makes of it: converted into text, and the empty string for a NULL.</summary>
    private static QueryOperand AsConcatenatedText(QueryOperand value)
        => QueryOperand.Computed(ModelExpression.Call(
            QueryFunction.Coalesce,
            [
                QueryOperand.Computed(ModelExpression.Call(QueryFunction.Cast, [value], castTo: ScalarType.String)),
                QueryOperand.Value(QueryConstant.Of(string.Empty, ScalarType.String)),
            ]));

    private QueryOperand? ReadSearchedCase(SearchedCaseExpression searched)
    {
        var branches = new List<CaseBranch>(searched.WhenClauses.Count);
        foreach (var clause in searched.WhenClauses)
        {
            var when = ReadCondition(clause.WhenExpression);
            var then = ReadOperand(clause.ThenExpression);
            if (when is null || then is null || !IsLeaf(then, clause.ThenExpression))
            {
                unread ??= ($"'{Print(searched)}', a CASE with a branch the query representation does not carry", QueryFeature.Expression);
                return null;
            }

            branches.Add(new CaseBranch(when, then));
        }

        return ReadCaseElse(searched.ElseExpression, branches, searched);
    }

    /// <summary>A simple CASE read as the searched form with an equality per branch - an exact rewrite (decision 107).</summary>
    private QueryOperand? ReadSimpleCase(SimpleCaseExpression simple)
    {
        var input = ReadOperand(simple.InputExpression);
        if (input is null || !IsLeaf(input, simple.InputExpression))
        {
            return null;
        }

        var branches = new List<CaseBranch>(simple.WhenClauses.Count);
        foreach (var clause in simple.WhenClauses)
        {
            var value = ReadOperand(clause.WhenExpression);
            var then = ReadOperand(clause.ThenExpression);
            if (value is null || then is null || !IsLeaf(value, clause.WhenExpression) || !IsLeaf(then, clause.ThenExpression))
            {
                unread ??= ($"'{Print(simple)}', a CASE with a branch the query representation does not carry", QueryFeature.Expression);
                return null;
            }

            branches.Add(new CaseBranch(new ComparisonCondition(input, ComparisonOperator.Equal, value), then));
        }

        return ReadCaseElse(simple.ElseExpression, branches, simple);
    }

    /// <summary>The ELSE of a CASE; the CASE is printed only for the refusal, as a call is (<see cref="ReadCall"/>).</summary>
    private QueryOperand? ReadCaseElse(ScalarExpression? written, List<CaseBranch> branches, TSqlFragment caseExpression)
    {
        QueryOperand? otherwise = null;
        if (written is not null and not NullLiteral)
        {
            otherwise = ReadOperand(written);
            if (otherwise is null || !IsLeaf(otherwise, written))
            {
                unread ??= ($"'{Print(caseExpression)}', a CASE whose ELSE the query representation does not carry", QueryFeature.Expression);
                return null;
            }
        }

        return QueryOperand.Computed(ModelExpression.Case(branches, otherwise));
    }

    /// <summary>
    /// The one right side of IN that is neither a subquery nor a list of values: a
    /// collection parameter, whose elements the caller supplies (decisions 074 and 083).
    /// T-SQL has no syntax of its own for it - the text says <c>IN (@ids)</c>, which is a
    /// one-element list of values to the grammar - so it is read here only where the source
    /// stated that the parameter binds a list, which is a fact the wrapper carried in and
    /// the grammar could not have known. Null when it is not this shape, and the ordinary
    /// list reading follows.
    /// </summary>
    private QueryOperand? ReadCollectionParameter(IList<ScalarExpression> elements)
    {
        if (elements.Count != 1 || Unparenthesize(elements[0]) is not VariableReference variable)
        {
            return null;
        }

        var name = variable.Name.TrimStart('@');
        var stated = StatedFor(name);

        return stated.IsCollection
            ? QueryOperand.Bound(Parameter(name, stated, isCollection: true))
            : null;
    }

    /// <summary>What the wrapper peeled off the source about one parameter, or nothing.</summary>
    private SqlParameterFacts StatedFor(string name)
        => statedParameters?.TryGetValue(name, out var facts) == true ? facts : default;

    /// <summary>
    /// Reads the values IN enumerates into a list operand (decision 074). Every element has
    /// to be a literal, because the list carries values the query itself states: a variable
    /// is a parameter, which since decision 102 stands among the values as well - a scalar
    /// one; a collection parameter, which MyBatis's foreach writes as a parenthesized
    /// element (decision 084), is no element of a list -, a NULL is no value the model
    /// carries (decision 002) and would make NOT IN mean different things in SQL and in
    /// LINQ, and a column or a function is no value at all. Each of the refused ones sinks
    /// the condition, named, for the enclosing clause to refuse.
    /// </summary>
    private QueryOperand? ReadValueList(IList<ScalarExpression> elements)
    {
        var values = new List<QueryOperand>(elements.Count);

        foreach (var element in elements)
        {
            if (element is NullLiteral)
            {
                unread ??= ("NULL among the values of an IN list, which is no value the query representation carries", null);
                return null;
            }

            var operand = ReadOperand(element);
            if (operand is null)
            {
                unread ??= ($"'{Print(element)}' among the values of an IN list, which is not a literal", null);
                return null;
            }

            if (operand.IsParameter)
            {
                if (operand.Parameter!.IsCollection)
                {
                    unread ??= (
                        $"the collection parameter '{Print(element)}' among the values of an IN list, which takes single values only",
                        QueryFeature.QueryParameter);
                    return null;
                }

                values.Add(operand);
                continue;
            }

            if (!operand.IsConstant || operand.Function is not null)
            {
                unread ??= ($"'{Print(element)}' among the values of an IN list, which is not a literal", null);
                return null;
            }

            values.Add(operand);
        }

        return values.Count == 0 ? null : QueryOperand.ValueList(values);
    }

    private static string Print(TSqlFragment fragment)
    {
        var generator = new Sql160ScriptGenerator();
        generator.GenerateScript(fragment, out var text);
        return text.Trim();
    }

    /// <summary>
    /// Reads a nested query expression into a subquery operand (decision 061). The scope is
    /// closed with PopOperand, so its instructions become the operand's body rather than
    /// instructions of the enclosing query, and the enclosing source alias survives the
    /// nested FROM.
    /// </summary>
    private SubQueryInstruction ReadSubQueryOperand(QueryExpression expression)
    {
        var enclosingAlias = sourceAlias;

        queryBuilder.Push();
        ReadQueryExpression(expression);
        sourceAlias = enclosingAlias;

        return queryBuilder.PopOperand();
    }

    private (string? Table, string Column)? ReadColumn(ColumnReferenceExpression column)
    {
        var parts = column.MultiPartIdentifier?.Identifiers;
        if (parts is null || parts.Count == 0)
        {
            return null;
        }

        if (parts.Count == 1)
        {
            return (null, parts[0].Value);
        }

        // T-SQL resolves an alias without regard to case (oPERSON for oPerson); the targets
        // that name their range variables in C# or Java do not, so the reference takes the
        // spelling the alias was declared with (found over the FIBEN catalog, decision 149).
        var table = parts[^2].Value;
        return (aliasSpellings.TryGetValue(table, out var declared) ? declared : table, parts[^1].Value);
    }

    /// <summary>The aliases of the query as they were declared, by their case-insensitive name; the first declaration of a spelling wins.</summary>
    private readonly Dictionary<string, string> aliasSpellings = new(StringComparer.OrdinalIgnoreCase);

    private void DeclareAlias(string alias) => aliasSpellings.TryAdd(alias, alias);

    /// <summary>
    /// Turns a T-SQL literal into a typed constant (decision 024), undecorated: the quotes
    /// of a string belong to T-SQL and are added back by whichever target needs them.
    /// </summary>
    private QueryConstant ReadConstant(ScriptDomLiteral literal) => literal switch
    {
        IntegerLiteral integer => QueryConstant.Of(integer.Value, ScalarType.Int),
        NumericLiteral numeric => QueryConstant.Of(numeric.Value, ScalarType.Decimal),
        MoneyLiteral money => QueryConstant.Of(money.Value, ScalarType.Decimal),
        RealLiteral real => QueryConstant.Of(real.Value, ScalarType.Double),
        StringLiteral text => QueryConstant.Of(text.Value, ScalarType.String),
        _ => Unrecognized(literal),
    };

    private QueryConstant Unrecognized(ScriptDomLiteral literal)
    {
        Report(
            ConversionRecordKind.Incompleteness,
            $"The literal '{literal.Value}' has no counterpart in the scalar vocabulary; it is carried verbatim.",
            QueryFeature.Filtering);

        return QueryConstant.Unrecognized(literal.Value);
    }

    private static ComparisonOperator? MapOperator(BooleanComparisonType type) => type switch
    {
        BooleanComparisonType.Equals => ComparisonOperator.Equal,
        BooleanComparisonType.NotEqualToBrackets => ComparisonOperator.NotEqual,
        BooleanComparisonType.NotEqualToExclamation => ComparisonOperator.NotEqual,
        BooleanComparisonType.GreaterThan => ComparisonOperator.GreaterThan,
        BooleanComparisonType.GreaterThanOrEqualTo => ComparisonOperator.GreaterThanOrEqual,
        BooleanComparisonType.LessThan => ComparisonOperator.LessThan,
        BooleanComparisonType.LessThanOrEqualTo => ComparisonOperator.LessThanOrEqual,
        _ => null,
    };

    private static string Describe(TSqlFragment fragment) => fragment.GetType().Name;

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

    private void Report(ConversionRecordKind kind, string reason, QueryFeature? feature = null)
        => report(kind, reason, feature);
}

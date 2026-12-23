using AbstractWrappers;
using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using Common.Naming;
using JavaEntityParsing;
using Model.AbstractRepresentation;
using Model.AbstractRepresentation.Enums;
using Model.QueryInstructions;
using Model.QueryInstructions.Conditions;
using Model.QueryInstructions.Enums;

namespace JakartaPersistence;

/// <summary>
/// Writes query instructions as JPQL (decision 077). Shaped like the HQL visitor of
/// NHibernate - JPQL names entities and attributes rather than tables and columns, so
/// every reference goes through the mapping IR - and standard where JPQL 3.2 has a form
/// both implementations deliver: count over the alias instead of count(*). A temporal
/// constant is the conversion of its text the profile names rather than the JDBC escape the
/// specification prescribes, which neither implementation delivers exactly (decision 235).
/// The entity join with on is the one form outside the standard, which both implementations
/// add (decision 077).
/// </summary>
/// <param name="typing">The typed view of the query's expressions the builder's gate filled (decision 107): which <c>+</c> stands over a string, because JPQL spells a concatenation with a word of its own.</param>
/// <param name="intermediate">The aliases whose rows are an intermediate result of the query (decision 112), over which HQL counts with <c>count(*)</c>: a derived row has no identity for <c>count(d)</c> to count.</param>
/// <param name="profile">The implementation the JPQL is written for, where its spelling of a construct is measured to differ (<see cref="JpaImplementationProfile.KeyThroughReferenceJoins"/>).</param>
/// <param name="temporalValueList">Called when a value list with a temporal constant in it is written, for the builder, which alone knows whether the query writes its literals inline (<see cref="JpaImplementationProfile.InlineLiteralsConvertValueLists"/>).</param>
/// <param name="conversion">The type a parameter is converted into where it is written (decisions 236 and 237): the type of its bound ISO text (<see cref="JpaImplementationProfile.TemporalParametersAsText"/>), or datetime against a datetime column (<see cref="JpaImplementationProfile.DatetimeCast"/>); null where it is written as it is. The builder alone knows the scalar the gate resolved and what the parameter stands against.</param>
public sealed class JpqlQueryVisitor(
    Dictionary<string, EntityMap> entities,
    string sourceAlias,
    Action<ConversionRecordKind, string, QueryFeature?> report,
    Func<SubQueryInstruction, ComparisonOperator, string?> renderSubQuery,
    ExpressionTyping typing,
    IReadOnlySet<string>? intermediate = null,
    JpaImplementationProfile? profile = null,
    Action? temporalValueList = null,
    Func<QueryParameter, string?>? conversion = null) : IQueryVisitor
{
    /// <summary>The escape character of the like whose pattern is being written (decision 107); null outside a pattern.</summary>
    private string? patternEscape;

    public string Visit(FromInstruction instr) => instr.Alias ?? instr.Table;

    /// <summary>
    /// A projected value under its result variable. EclipseLink 5.0.0 refuses a reserved
    /// identifier there as well (<c>select count(o) as count</c>, <c>… as value</c>, verified),
    /// so the result variable is respelled like an identification variable
    /// (<see cref="JpqlNames"/>), and so is every name that refers to it - an ordering by it,
    /// a column of the intermediate result it names. The result is read by position, so the
    /// respelling changes no shape the caller sees (decision 104).
    /// </summary>
    public string Visit(ProjectInstruction instr)
    {
        var value = Operand(instr.Operand);
        return instr.Alias is null ? value : $"{value} as {JpqlNames.Alias(instr.Alias)}";
    }

    public string Visit(SelectInstruction instr) => instr.Condition.Accept(this);

    public string Visit(HavingInstruction instr) => instr.Condition.Accept(this);

    /// <summary>A grouping key (decision 113): a path, or an expression, which Hibernate groups by as written and EclipseLink as well where its descriptor says so.</summary>
    public string Visit(GroupByInstruction instr) => Operand(instr.Key);

    public string Visit(OrderByInstruction instr)
        => $"{Operand(instr.Operand)} {(instr.Asc ? "asc" : "desc")}";

    public string Visit(JoinInstruction instr)
    {
        // A cross join is spelled as a further range variable of the from clause (decision
        // 196), which the JPA builder writes itself (<see cref="RangeVariable"/>); it never
        // reaches here as a join keyword, because Jakarta Persistence has none for it.
        var keyword = instr.Kind switch
        {
            JoinKind.Inner => "join",
            JoinKind.Left => "left join",
            JoinKind.Right => "right join",
            JoinKind.Full => "full join",
            _ => throw new ArgumentOutOfRangeException(nameof(instr), instr.Kind, null),
        };

        // Jakarta Persistence has the inner and the left join only; an implementation that
        // refuses the full join with a syntax error (EclipseLink 5.0.0, measured) cannot take an
        // inner join in its place, which would return fewer rows (decision 065) - so the query
        // goes out in native SQL, which has the join (decisions 113 and 180). HQL has the full
        // join and keeps it.
        if (instr.Kind == JoinKind.Full && profile is { RefusesFullJoin: true })
        {
            report(
                ConversionRecordKind.Fallback,
                $"JPQL in {profile.Implementation} has no full outer join",
                QueryFeature.JoinKind);
            return string.Empty;
        }

        var (entity, alias) = JoinTarget(instr);

        // JPQL has no other spelling of an entity name than the name itself, so a name the
        // implementation's parser refuses as a join target leaves the query to native SQL,
        // which names the table (decision 113, measured).
        if (profile is not null
            && (profile.EntityNamesRefused?.Contains(entity) == true || profile.EntityNamesRefusedAsJoinTarget?.Contains(entity) == true))
        {
            report(
                ConversionRecordKind.Fallback,
                $"JPQL in {profile.Implementation} does not read '{entity}', which is spelled like a word of its grammar, as the entity of a join",
                QueryFeature.Join);
        }

        // A condition of several conjuncts goes in parentheses: EclipseLink 5.0 reads an
        // unparenthesized `on a = b and c = d join …` on to the next clause instead of
        // stopping at the next join and refuses it as "the right expression is not a valid
        // expression", whereas the parenthesized form is the same JPQL expression and
        // Hibernate reads it as well. Found by the Java suite over the deeply nested query.
        var condition = JoinCondition(instr.OnCondition!);

        return $"{keyword} {entity} {alias} on {condition}";
    }

    /// <summary>
    /// A further range variable of the from clause: the spelling of a cross join (decision
    /// 196), which has no condition, and JPQL's original spelling of an inner join, whose
    /// condition <see cref="RangeVariableCondition"/> writes into the where clause. The JPA
    /// builder reaches for the latter inside a subquery under an implementation that leaves
    /// an entity join of a subquery out of its SQL
    /// (<see cref="JpaImplementationProfile.DropsJoinsInSubqueries"/>): the implementation
    /// writes the range variables as a cross join with the condition in WHERE, which answers
    /// the rows the entity join answers.
    /// </summary>
    public string RangeVariable(JoinInstruction instr)
    {
        var (entity, alias) = JoinTarget(instr);

        // In a from clause the name has to pass as the name of an entity, wherever the
        // parser refuses it (decision 113, measured).
        if (profile?.EntityNamesRefused?.Contains(entity) == true)
        {
            report(
                ConversionRecordKind.Fallback,
                $"JPQL in {profile.Implementation} does not read '{entity}', which is spelled like a word of its grammar, as the name of an entity",
                QueryFeature.Join);
        }

        return $"{entity} {alias}";
    }

    /// <summary>The condition of a join written as a range variable, as a conjunct of the where clause - parenthesized where it has several conjuncts; null for a cross join, which has none.</summary>
    public string? RangeVariableCondition(JoinInstruction instr) => instr.OnCondition is { } condition ? JoinCondition(condition) : null;

    /// <summary>
    /// The entity a join reaches and the alias it stands under. A table no entity maps to
    /// takes the name the one naming convention derives (decision 050), as the source step
    /// does for the from clause.
    /// </summary>
    private (string Entity, string Alias) JoinTarget(JoinInstruction instr)
    {
        var entity = EntityName(instr.RightTableAlias ?? instr.RightTable) ?? EntityTableNaming.EntityNameFor(instr.RightTable);
        var alias = JpqlNames.Alias(instr.RightTableAlias ?? entity.ToLowerInvariant());
        return (Qualified(entity), alias);
    }

    /// <summary>
    /// The entity of a join by its fully qualified class name where the implementation would
    /// read the bare name as an attribute of an entity already in the from clause
    /// (<see cref="JpaImplementationProfile.ResolvesNamesAsAttributesBeforeEntities"/>; Hibernate
    /// 7.4.5 read <c>join POSTALADDRESS p</c> as the column POSTALADDRESS of the joined ADDRESS
    /// over the FIBEN catalog, decision 149). A name no attribute shadows stays bare, as JPQL
    /// writes it.
    /// </summary>
    private string Qualified(string entity)
    {
        if (profile is not { ResolvesNamesAsAttributesBeforeEntities: true })
        {
            return entity;
        }

        var shadowed = entities.Values.Any(map => map.Entity.Properties.Any(property => property.Name == entity));
        var package = entities.Values.FirstOrDefault(map => map.Entity.Name == entity)?.Entity.Namespace;
        return shadowed && !string.IsNullOrEmpty(package) ? $"{package}.{entity}" : entity;
    }

    /// <summary>
    /// The condition of an entity join, in parentheses where it has several conjuncts. The
    /// equalities that say an owning reference points at the other row are written as the
    /// reference compared with the row (<see cref="ColumnMember.ReferenceComparisons"/>):
    /// both implementations read <c>p.customer = c</c> off the foreign key columns, a
    /// composite key included, where EclipseLink 5.0.0 reaches <c>p.customer.id</c> with a
    /// join it cannot write inside the on of an outer join (verified).
    /// </summary>
    private string JoinCondition(ConditionNode condition)
    {
        var references = ColumnMember.ReferenceComparisons(condition, entities);
        if (references.Count == 0)
        {
            return condition is LogicalCondition ? $"({condition.Accept(this)})" : condition.Accept(this);
        }

        var parts = new List<string>();
        foreach (var conjunct in ColumnMember.Conjuncts(condition))
        {
            if (references.FirstOrDefault(r => r.StandsFor(conjunct)) is { } reference)
            {
                if (ReferenceEquals(reference.Conjuncts[0], conjunct))
                {
                    parts.Add($"{JpqlNames.Alias(reference.Alias)}.{JavaMemberNames.Of(reference.Navigation)} = {JpqlNames.Alias(reference.Target)}");
                }

                continue;
            }

            parts.Add(conjunct is LogicalCondition ? $"({conjunct.Accept(this)})" : conjunct.Accept(this));
        }

        return parts.Count == 1 ? parts[0] : $"({string.Join(" and ", parts)})";
    }

    public string Visit(SetOperationInstruction instr) => string.Empty; // composed by the builder

    public string Visit(ComparisonCondition cond)
    {
        if (cond.Operator == ComparisonOperator.Exists)
        {
            var sub = renderSubQuery(cond.Left.SubQuery!, cond.Operator);
            return sub is null ? string.Empty : $"exists ({sub})";
        }

        // A null test over a scalar subquery (decision 156) writes the subquery in the
        // operand's place.
        if (cond.Operator is ComparisonOperator.IsNull or ComparisonOperator.IsNotNull && cond.Left.IsSubQuery)
        {
            var tested = OperandOrSubQuery(cond.Left, cond.Operator);
            return tested is null ? string.Empty : $"{tested} {(cond.Operator == ComparisonOperator.IsNull ? "is null" : "is not null")}";
        }

        if (cond.Left.IsSubQuery || cond.Right?.IsSubQuery == true)
        {
            var left = OperandOrSubQuery(cond.Left, cond.Operator);
            var right = OperandOrSubQuery(cond.Right!, cond.Operator);

            // JPQL spells the quantifier of decision 119 as SQL does: x > all (select …).
            var quantifier = cond.Quantifier is { } q ? QuantifiedComparisons.Spelled(q).ToLowerInvariant() + " " : string.Empty;
            return left is null || right is null ? string.Empty : $"{left} {Operator(cond.Operator)} {quantifier}{right}";
        }

        var operand = Beside(cond.Left, cond.Right);

        if (cond.Operator == ComparisonOperator.IsNull)
        {
            return $"{operand} is null";
        }

        if (cond.Operator == ComparisonOperator.IsNotNull)
        {
            return $"{operand} is not null";
        }

        if (cond.Right is null)
        {
            report(ConversionRecordKind.Failure, $"Operator {cond.Operator} has no right operand; the query was not generated.", QueryFeature.Filtering);
            return string.Empty;
        }

        patternEscape = cond.Operator == ComparisonOperator.Like ? cond.Escape : null;
        var rightText = Beside(cond.Right, cond.Left);
        patternEscape = null;

        return $"{operand} {Operator(cond.Operator)} {rightText}{Escape(cond)}";
    }

    /// <summary>
    /// An operand written beside the other operand of its comparison. T-SQL tests a BIT column
    /// against 0 or 1 and reads any other number as 1, so a query read from SQL compares a
    /// Boolean attribute with a whole number; Hibernate 7.4.5 refuses a Boolean beside an
    /// Integer, at the top of a query and inside a member of a set operation, and both
    /// implementations read the truth value in its place and return the same rows
    /// (BooleanComparedWithANumberClaimsTest of both packages), so the number is written as
    /// the truth value it stands for - the rule the LINQ visitor has for C#.
    /// </summary>
    private string Beside(QueryOperand operand, QueryOperand? other)
    {
        if (other is not null
            && operand is { IsConstant: true, IsAggregate: false, Constant.Type: ScalarType.Byte or ScalarType.Short or ScalarType.Int or ScalarType.Long }
            && LeafScalar(other) == ScalarType.Bool)
        {
            return operand.Constant!.Text.Trim().TrimStart('+', '-').TrimStart('0').Length == 0 ? "false" : "true";
        }

        return Operand(operand);
    }

    /// <summary>The escape clause of a like (decision 102); the template holds it to like and to one character.</summary>
    private static string Escape(ComparisonCondition cond)
        => cond.Escape is null ? string.Empty : $" escape '{cond.Escape.Replace("'", "''")}'";

    private string? OperandOrSubQuery(QueryOperand operand, ComparisonOperator op)
    {
        if (!operand.IsSubQuery)
        {
            return Operand(operand);
        }

        var sub = renderSubQuery(operand.SubQuery!, op);
        return sub is null ? null : $"({sub})";
    }

    public string Visit(LogicalCondition cond)
    {
        var keyword = cond.Operator == LogicalOperator.And ? "and" : "or";
        var parts = cond.Operands.Select(operand =>
            operand is LogicalCondition ? $"({operand.Accept(this)})" : operand.Accept(this));

        return string.Join($" {keyword} ", parts);
    }

    public string Visit(NotCondition cond) => $"not ({cond.Operand.Accept(this)})";

    private string Operator(ComparisonOperator op)
    {
        switch (op)
        {
            case ComparisonOperator.Equal: return "=";
            case ComparisonOperator.NotEqual: return "<>";
            case ComparisonOperator.GreaterThan: return ">";
            case ComparisonOperator.GreaterThanOrEqual: return ">=";
            case ComparisonOperator.LessThan: return "<";
            case ComparisonOperator.LessThanOrEqual: return "<=";
            case ComparisonOperator.Like: return "like";
            case ComparisonOperator.In: return "in";
            default:
                report(ConversionRecordKind.Failure, $"Operator {op} has no JPQL form; the query was not generated.", QueryFeature.Filtering);
                return string.Empty;
        }
    }

    private string Operand(QueryOperand operand)
        => SqlAverage.IsAverage(operand) ? Average(Written(operand), operand.Bare()) : Written(operand);

    /// <summary>
    /// SQL's average in JPQL (decision 161): the implementation's own average converted into the
    /// scalar SQL answers in - its avg hands every average over as a Double, and Hibernate's
    /// averages a whole number in floating point besides -, in the type names the profile says
    /// the implementation converts into. Over a floating-point number it is the average itself;
    /// where the argument has no scalar, no conversion can be chosen and the query goes out in
    /// native SQL.
    /// </summary>
    private string Average(string average, QueryOperand argument)
    {
        var restoration = SqlAverage.RestorationOf(LeafScalar(argument));
        if (restoration == AverageRestoration.None)
        {
            return average;
        }

        if (restoration == AverageRestoration.Unknown || profile?.NumberCasts is not { } casts)
        {
            report(
                ConversionRecordKind.Fallback,
                $"JPQL hands the average '{average}' over as a Double, and the scalar of '{argument}' that SQL's AVG answers in does not follow from the mapping, so no conversion restores it",
                QueryFeature.Aggregation);
            return average;
        }

        var type = restoration switch
        {
            AverageRestoration.IntoInt => casts.Int,
            AverageRestoration.IntoLong => casts.Long,
            _ => casts.DecimalOf(SqlAverage.DecimalPrecision, SqlAverage.DecimalScale(LeafScale(argument))),
        };

        return $"cast({average} as {type})";
    }

    private string Written(QueryOperand operand)
    {
        if (operand.IsValueList)
        {
            if (operand.Values!.Any(value => value is { IsConstant: true, Constant.Type: var scalar } && JpaTemporalCasts.IsTemporal(scalar)))
            {
                temporalValueList?.Invoke();
            }

            return $"({string.Join(", ", operand.Values!.Select(Operand))})";
        }

        if (operand.IsParameter)
        {
            return Parameter(operand.Parameter!, operand.Function);
        }

        if (operand.IsConstant)
        {
            return Wrap(Literal(operand.Constant!), operand.Function);
        }

        // A subquery in a scalar position - a leaf of an expression (decision 107).
        if (operand.IsSubQuery)
        {
            var sub = renderSubQuery(operand.SubQuery!, ComparisonOperator.Equal);
            return sub is null ? string.Empty : $"({sub})";
        }

        if (operand.IsExpression)
        {
            return Wrap(Expression(operand.Expression!), operand.Function, operand.Distinct);
        }

        return Column(operand.Table, operand.Property!, operand.Function, operand.Distinct);
    }

    /// <summary>
    /// A parameter in JPQL (decision 083). The one target language with a positional form,
    /// so a positional parameter keeps its order here instead of being renamed. A collection
    /// parameter is written without parentheses: the grammar of Jakarta Persistence 3.2
    /// puts a collection-valued input parameter in IN's place itself, and parentheses there
    /// would make it one item of a list. A temporal value the implementation binds inexactly is
    /// bound as its ISO text and converted here, and a moment compared with a datetime column is
    /// converted into a datetime (decisions 236 and 237).
    /// </summary>
    private string Parameter(QueryParameter parameter, string? function)
    {
        var placeholder = parameter.IsPositional
            ? $"?{parameter.Position}"
            : $":{parameter.Name}";

        if (parameter.IsCollection)
        {
            return placeholder;
        }

        if (conversion?.Invoke(parameter) is { } type)
        {
            placeholder = $"cast({placeholder} as {type})";
        }

        return Wrap(placeholder, function);
    }

    private static string Wrap(string value, string? function, bool distinct = false)
        => function is null ? value : $"{function.ToLowerInvariant()}({(distinct ? "distinct " : string.Empty)}{value})";

    /// <param name="distinct">Whether the aggregate ranges over the distinct values of the column (decision 102).</param>
    private string Column(string? alias, string attribute, string? function, bool distinct = false)
    {
        // count(*) is not JPQL; the standard counts the identification variable. A row of an
        // intermediate result has no identity to count, so there HQL's count(*) stands - the
        // one target that writes a definition is Hibernate (decision 112).
        if (function is not null && attribute == "*")
        {
            var counted = alias ?? sourceAlias;
            return intermediate?.Contains(counted) == true
                ? $"{function.ToLowerInvariant()}(*)"
                : $"{function.ToLowerInvariant()}({JpqlNames.Alias(counted)})";
        }

        // An unqualified name in JPQL is a result variable, and a column of an intermediate
        // result is the result variable of its definition: both are written as declared.
        var path = alias is null
            ? JpqlNames.Alias(Property(null, attribute))
            : intermediate?.Contains(alias) == true
                ? $"{JpqlNames.Alias(alias)}.{JpqlNames.Alias(Property(alias, attribute))}"
                : $"{JpqlNames.Alias(alias)}.{Property(alias, attribute)}";
        return Wrap(path, function, distinct);
    }

    /// <summary>
    /// The attribute a column is written as: its persistent attribute, or the referenced
    /// identifier through the reference that holds a foreign key column no attribute maps
    /// (<see cref="ColumnMember"/>) - the usual shape in Jakarta Persistence, where the join
    /// column belongs to the reference alone.
    /// </summary>
    public string Property(string? alias, string column)
    {
        var map = alias is not null && entities.TryGetValue(alias, out var found) ? found : null;

        // An implementation that reaches the key through the reference with an inner join of
        // the referenced table drops the rows whose foreign key is NULL, and inside the on of
        // an outer join EclipseLink 5.0.0 writes SQL the database refuses (verified); the
        // native SQL names the column itself (decision 113).
        if (profile?.KeyThroughReferenceJoins == true
            && map is not null
            && ColumnMember.ScalarOf(map, column) is null
            && ColumnMember.HeldBy(map, column) is { } held)
        {
            report(
                ConversionRecordKind.Fallback,
                $"JPQL in {profile.Implementation} reaches the key '{held.Pair.Target.Property.Name}' the reference '{held.Reference.SourceNavigationProperty}' holds as '{column}' only through an inner join of the referenced table, which drops the rows whose foreign key is NULL",
                QueryFeature.Join);
        }

        // The member as the entity builder wrote it (JavaMemberNames): a property whose getter
        // would be getClass() is a field with a trailing underscore.
        return ColumnMember.PathOf(map, column) is { } path ? JavaMemberNames.PathOf(path) : column;
    }

    public string? EntityName(string alias)
        => entities.TryGetValue(alias, out var map) ? map.Entity.Name : null;

    /* ---- expressions (decision 107) --------------------------------------------------- */

    /// <summary>
    /// An expression in the spelling of Jakarta Persistence 3.2 (decision 107):
    /// <c>concat(a, b, …)</c> for a concatenation, flattened; the arithmetic operators and
    /// <c>mod(a, b)</c>; the functions of the vocabulary in lower case, the parts of a date
    /// through the standard <c>extract</c> - not Hibernate's <c>year()</c>, so that EclipseLink
    /// reads it too -, <c>current_timestamp</c> without parentheses; and a searched case,
    /// whose else the grammar demands, so a CASE without one writes <c>else null</c>.
    /// </summary>
    private string Expression(QueryExpression expression)
    {
        // HQL 7.4's ranking functions and listagg (decision 113). Standard JPQL has neither,
        // so EclipseLink's descriptor leaves both out and its query goes to native SQL before
        // a step runs; only Hibernate reaches here.
        if (expression.IsWindow)
        {
            var partitions = expression.Partitions!.Count == 0
                ? string.Empty
                : $"partition by {string.Join(", ", expression.Partitions.Select(Operand))}";
            var ordering = expression.Ordering!.Count == 0 ? string.Empty : $"order by {Ordered(expression.Ordering)}";
            var window = string.Join(" ", new[] { partitions, ordering }.Where(c => c.Length > 0));

            // An aggregate over the window, which HQL 7.4 writes as SQL does (decision 161,
            // verified against 7.4.5 over SQL Server) - an average converted into SQL's scalar,
            // as without a window -, or a ranking function (decision 113).
            if (expression.IsWindowAggregate)
            {
                var argument = expression.Argument!.Property == "*" ? "*" : Operand(expression.Argument);
                var aggregate = $"{expression.WindowAggregate!.ToLowerInvariant()}({argument}) over ({window})";
                return SqlAverage.IsAverage(expression) ? Average(aggregate, expression.Argument) : aggregate;
            }

            var function = expression.Ranking switch
            {
                RankingFunction.RowNumber => "row_number",
                RankingFunction.Rank => "rank",
                RankingFunction.DenseRank => "dense_rank",
                _ => throw new ArgumentOutOfRangeException(nameof(expression), expression.Ranking, null),
            };

            return $"{function}() over ({window})";
        }

        if (expression.IsListAggregate)
        {
            var within = expression.Ordering!.Count == 0 ? string.Empty : $" within group (order by {Ordered(expression.Ordering)})";
            return $"listagg({Operand(expression.Listed!)}, '{expression.Separator!.Replace("'", "''")}'){within}";
        }

        if (expression.IsBinary)
        {
            if (typing.IsConcatenation(expression))
            {
                return $"concat({string.Join(", ", Concatenated(expression).Select(Operand))})";
            }

            if (expression.Operator == ExpressionOperator.Modulo)
            {
                return $"mod({Operand(expression.Left!)}, {Operand(expression.Right!)})";
            }

            var symbol = expression.Operator!.Value switch
            {
                ExpressionOperator.Add => "+",
                ExpressionOperator.Subtract => "-",
                ExpressionOperator.Multiply => "*",
                ExpressionOperator.Divide => "/",
                _ => throw new ArgumentOutOfRangeException(nameof(expression), expression.Operator, null),
            };

            return $"{Side(expression.Left!, expression, rightSide: false)} {symbol} {Side(expression.Right!, expression, rightSide: true)}";
        }

        if (expression.IsCall)
        {
            // HQL counts in years, quarters, months, weeks, days, hours, minutes and seconds;
            // a millisecond is no unit of it - Hibernate 7.4.5 reads the word as a path that
            // names nothing (decision 247, measured by hibernate/DateUnitClaimsTest).
            if (expression.Function is QueryFunction.DateAdd or QueryFunction.DateDiff && expression.Unit == DateUnit.Millisecond)
            {
                report(
                    ConversionRecordKind.Fallback,
                    $"{profile.Implementation} has no millisecond among the units of timestampadd and timestampdiff",
                    QueryFeature.Expression);
                return string.Empty;
            }

            // A whole number where a moment stands - DATEDIFF(day, 0, x), which T-SQL reads as
            // the datetime that many days after 1900-01-01, converting the other moment into a
            // datetime with it - is no temporal value in HQL: Hibernate 7.4.5 refuses the
            // argument (decision 249, measured by hibernate/DateUnitClaimsTest). The native SQL
            // writes the number as the source did.
            if (expression.Function is QueryFunction.DateAdd or QueryFunction.DateDiff
                && expression.Arguments!.Skip(expression.Function == QueryFunction.DateAdd ? 1 : 0).Any(IsWholeNumber))
            {
                report(
                    ConversionRecordKind.Fallback,
                    $"{profile.Implementation} takes no number where a moment of timestampadd or timestampdiff stands, and T-SQL reads the number as a day counted from 1900-01-01",
                    QueryFeature.Expression);
                return string.Empty;
            }

            var arguments = expression.Arguments!.Select(Operand).ToList();
            return expression.Function!.Value switch
            {
                QueryFunction.Upper => $"upper({arguments[0]})",
                QueryFunction.Lower => $"lower({arguments[0]})",
                QueryFunction.Trim => $"trim({arguments[0]})",
                QueryFunction.TrimEnd => $"trim(trailing from {arguments[0]})",
                QueryFunction.Substring => $"substring({arguments[0]}, {arguments[1]}, {arguments[2]})",
                QueryFunction.Length => $"length({arguments[0]})",
                QueryFunction.Coalesce or QueryFunction.IsNull => $"coalesce({string.Join(", ", arguments)})",
                QueryFunction.Abs => $"abs({arguments[0]})",
                QueryFunction.Year => $"extract(year from {arguments[0]})",
                QueryFunction.Month => $"extract(month from {arguments[0]})",
                QueryFunction.Day => $"extract(day from {arguments[0]})",
                QueryFunction.CurrentTimestamp => "current_timestamp",
                QueryFunction.EscapePattern => ExpressionSpelling.EscapePattern(arguments[0], patternEscape ?? "!", "replace"),
                QueryFunction.Round => $"round({arguments[0]}, {arguments[1]})",
                QueryFunction.Sqrt => $"sqrt({arguments[0]})",
                QueryFunction.Cast => Cast(expression, arguments[0]),
                QueryFunction.DateAdd => $"timestampadd({Unit(expression.Unit!.Value)}, {arguments[0]}, {arguments[1]})",
                QueryFunction.DateDiff => $"timestampdiff({Unit(expression.Unit!.Value)}, {arguments[0]}, {arguments[1]})",
                _ => throw new ArgumentOutOfRangeException(nameof(expression), expression.Function, null),
            };
        }

        return Case(expression);
    }

    /// <summary>
    /// A searched CASE, whose else the grammar demands, so a CASE without one writes
    /// <c>else null</c>. Under an implementation that moves the outer WHEN branches into a
    /// CASE found under the ELSE (<see cref="JpaImplementationProfile.MovesTheOuterBranchesIntoACaseInElse"/>;
    /// EclipseLink 5.0.0, measured by the Java suite's eclipselink/NestedCaseClaimsTest) a
    /// CASE directly in the ELSE is written as one CASE with the inner branches after the
    /// outer ones - the same value, because the model's CASE is searched and the inner CASE is
    /// reached only where no outer branch held (decision 201) -, and a CASE deeper under the
    /// ELSE, which no respelling reaches, sends the query out in native SQL (decision 113).
    /// </summary>
    private string Case(QueryExpression expression)
    {
        var branches = expression.Branches!;
        var otherwise = expression.Else;

        if (profile?.MovesTheOuterBranchesIntoACaseInElse == true)
        {
            var flattened = new List<CaseBranch>(branches);
            while (otherwise is { IsExpression: true, Expression.IsCase: true })
            {
                flattened.AddRange(otherwise.Expression!.Branches!);
                otherwise = otherwise.Expression.Else;
            }

            branches = flattened;

            if (otherwise is not null && HoldsACase(otherwise))
            {
                report(
                    ConversionRecordKind.Fallback,
                    $"{profile.Implementation} moves the branches of a CASE into the CASE under its else, so the else '{otherwise}' would leave the outer CASE without a branch",
                    QueryFeature.Expression);
                return string.Empty;
            }
        }

        var whens = string.Join(" ", branches.Select(b => $"when {b.When.Accept(this)} then {Operand(b.Then)}"));
        return $"case {whens} else {(otherwise is null ? "null" : Operand(otherwise))} end";
    }

    /// <summary>
    /// Whether a CASE stands anywhere under the operand: in its expression, in the conditions
    /// of a CASE inside it, or in a subquery of it at any depth - EclipseLink 5.0.0 moves the
    /// branches into a CASE inside a subquery of the ELSE as well (the same claims test).
    /// </summary>
    private static bool HoldsACase(QueryOperand operand)
    {
        var pending = new Stack<object>();
        pending.Push(operand);

        while (pending.Count > 0)
        {
            switch (pending.Pop())
            {
                case QueryOperand o:
                    if (o.Expression is { } expression)
                    {
                        if (expression.IsCase)
                        {
                            return true;
                        }

                        foreach (var inner in OperandStructure.Inside(expression))
                        {
                            pending.Push(inner);
                        }
                    }

                    if (o.SubQuery is { } subQuery)
                    {
                        pending.Push(subQuery);
                    }

                    foreach (var value in o.Values ?? [])
                    {
                        pending.Push(value);
                    }

                    break;
                case SubQueryInstruction nested:
                    foreach (var instruction in nested.Instructions)
                    {
                        pending.Push(instruction);
                    }

                    break;
                case ProjectInstruction projection:
                    pending.Push(projection.Operand);
                    break;
                case OrderByInstruction order:
                    pending.Push(order.Operand);
                    break;
                case GroupByInstruction grouping:
                    pending.Push(grouping.Key);
                    break;
                case SelectInstruction filter:
                    pending.Push(filter.Condition);
                    break;
                case HavingInstruction postFilter:
                    pending.Push(postFilter.Condition);
                    break;
                case JoinInstruction { OnCondition: { } joinCondition }:
                    pending.Push(joinCondition);
                    break;
                case SetOperationInstruction set:
                    pending.Push(set.Left);
                    pending.Push(set.Right);
                    break;
                case WithInstruction definition:
                    pending.Push(definition.Body);
                    break;
                case NotCondition negation:
                    pending.Push(negation.Operand);
                    break;
                case LogicalCondition logical:
                    foreach (var condition in logical.Operands)
                    {
                        pending.Push(condition);
                    }

                    break;
                case ComparisonCondition comparison:
                    pending.Push(comparison.Left);
                    if (comparison.Right is { } right)
                    {
                        pending.Push(right);
                    }

                    break;
            }
        }

        return false;
    }

    /// <summary>
    /// A conversion (decision 113): <c>cast(x as type)</c> under the type's name in Jakarta
    /// Persistence 3.2. Hibernate 7.4.5 writes the conversion into String as
    /// <c>varchar(max)</c> over SQL Server - verified -, which is the same text as the model's
    /// <c>NVARCHAR(MAX)</c> for a number or a moment converted and a poorer one for a text
    /// holding characters outside the code page; so a conversion into text is written over a
    /// value known not to be text, and over any other the query goes out in native SQL.
    /// Neither the registered type nstring nor hibernate.use_nationalized_character_data
    /// changes the type the SQL names - the converter adjusts the cast target to indicators
    /// of its own (measured against 7.4.5, the Java suite's HibernateClaimsTest). EclipseLink's
    /// descriptor leaves cast out altogether.
    /// </summary>
    private string Cast(QueryExpression expression, string argument)
    {
        if (expression.CastTo == ScalarType.String && LeafScalar(expression.Arguments![0]) is null or ScalarType.String or ScalarType.Char)
        {
            report(
                ConversionRecordKind.Fallback,
                $"JPQL converts into String as varchar(max), which would lose the characters of the text '{expression.Arguments[0]}' that no code page holds",
                QueryFeature.Expression);
            return string.Empty;
        }

        return $"cast({argument} as {CastType(expression.CastTo!.Value)})";
    }

    /// <summary>
    /// The scalar of a leaf as this visitor can know it: a constant's own, a column's from the
    /// mapping behind its alias, an expression's from the typed view; null for a parameter, a
    /// subquery or an aggregate.
    /// </summary>
    private ScalarType? LeafScalar(QueryOperand operand)
    {
        if (operand.IsAggregate)
        {
            return null;
        }

        if (operand.IsConstant)
        {
            return operand.Constant!.Type;
        }

        if (operand.IsExpression)
        {
            return typing.ScalarOf(operand.Expression!);
        }

        if (operand.IsColumn && operand.Table is not null && entities.TryGetValue(operand.Table, out var map))
        {
            return ColumnMember.TypedBy(map, operand.Property!)?.Property.Type is { Category: LangTypeCategory.Scalar } type
                ? type.ScalarType
                : null;
        }

        return null;
    }

    /// <summary>The scale of a value as T-SQL gives it (decision 265): a column's as the mapping behind its alias states it, an operation's from both sides; null where a part states none.</summary>
    private int? LeafScale(QueryOperand operand)
        => operand.IsColumn ? MappingOf(operand)?.Scale : SqlDecimalType.Of(operand, MappingOf)?.Scale;

    private PropertyMap? MappingOf(QueryOperand column)
        => column is { IsAggregate: false, Table: { } alias } && entities.TryGetValue(alias, out var map)
            ? ColumnMember.TypedBy(map, column.Property!)
            : null;

    /// <summary>The keys of a window or of a list aggregate, each with its direction (decision 113).</summary>
    private string Ordered(IReadOnlyList<OrderingKey> ordering)
        => string.Join(", ", ordering.Select(key => $"{Operand(key.Operand)} {(key.Ascending ? "asc" : "desc")}"));

    /// <summary>
    /// The type a conversion names (decision 113): the five names of Jakarta Persistence 3.2,
    /// <c>Integer</c>, <c>Long</c>, <c>Float</c>, <c>Double</c> and <c>String</c>, which both
    /// implementations take.
    /// </summary>
    public static string CastType(ScalarType scalar) => scalar switch
    {
        ScalarType.Int => "Integer",
        ScalarType.Long => "Long",
        ScalarType.Float => "Float",
        ScalarType.Double => "Double",
        ScalarType.String => "String",
        _ => throw new ArgumentOutOfRangeException(nameof(scalar), scalar, null),
    };

    /// <summary>Whether the operand is a whole number the query states - a constant of an integral scalar.</summary>
    private static bool IsWholeNumber(QueryOperand operand)
        => operand is { IsConstant: true, IsAggregate: false, Constant.Type: ScalarType.Byte or ScalarType.Short or ScalarType.Int or ScalarType.Long };

    /// <summary>The temporal unit of HQL's timestampadd and timestampdiff (decision 113); the quarter and the week count as T-SQL counts them (decision 247), a millisecond is no unit of HQL.</summary>
    public static string Unit(DateUnit unit) => unit switch
    {
        DateUnit.Year => "year",
        DateUnit.Month => "month",
        DateUnit.Day => "day",
        DateUnit.Hour => "hour",
        DateUnit.Minute => "minute",
        DateUnit.Second => "second",
        DateUnit.Quarter => "quarter",
        DateUnit.Week => "week",
        _ => throw new ArgumentOutOfRangeException(nameof(unit), unit, null),
    };

    /// <summary>The operands of a concatenation, its nested concatenations flattened into one argument list.</summary>
    private IEnumerable<QueryOperand> Concatenated(QueryExpression concatenation)
    {
        foreach (var side in new[] { concatenation.Left!, concatenation.Right! })
        {
            if (side is { IsExpression: true, IsAggregate: false } && side.Expression!.IsBinary && typing.IsConcatenation(side.Expression))
            {
                foreach (var inner in Concatenated(side.Expression))
                {
                    yield return inner;
                }
            }
            else
            {
                yield return side;
            }
        }
    }

    private string Side(QueryOperand side, QueryExpression parent, bool rightSide)
    {
        var text = Operand(side);
        return ExpressionSpelling.NeedsParentheses(side, parent, rightSide) ? $"({text})" : text;
    }

    /// <summary>
    /// A constant the way JPQL wants it (decision 024): strings quoted, numbers bare. A
    /// moment, a date, a time of day and a moment with an offset are the conversion of their
    /// ISO text into the type the profile names (decision 235) - the text reaches the database
    /// as written and is converted there, whole, whatever the zone of the JVM and the language
    /// of the connection; a moment takes the T between date and time it takes in SQL
    /// (<see cref="ConstantSpelling.ForSql"/>). Without such names, the JDBC escape syntax the
    /// specification names for date, time and timestamp literals (Jakarta Persistence 3.2
    /// §4.6.1), a moment with an offset joined to the time. A GUID and a duration reach no
    /// JPQL builder - neither descriptor writes their constant, so the query goes to native
    /// SQL (decision 233) -, and the branch keeps the visitor total. A decimal is the conversion
    /// of the literal into the decimal T-SQL types it as, under the profile's name
    /// (<see cref="JpaDecimalLiteral"/>, decision 260): Hibernate 7.4.5 types arithmetic over a
    /// bare decimal literal as a Double and hands the server's decimal over as one, and
    /// EclipseLink 5.0.0 binds the literal as a float, so the server computes in floating point
    /// (DecimalLiteralClaimsTest of both packages); converted, the server computes what the
    /// source computes and both hand the decimal over.
    /// </summary>
    public string Literal(QueryConstant constant)
    {
        if (profile?.TemporalCasts?.For(constant.Type) is { } type)
        {
            return $"cast('{ConstantSpelling.ForSql(constant.Text, constant.Type)}' as {type})";
        }

        if (constant.Type == ScalarType.Decimal && profile?.NumberCasts is { } casts && JpaDecimalLiteral.TypeOf(constant.Text) is { } own)
        {
            return $"cast({constant.Text.Trim()} as {casts.DecimalOf(own.Precision, own.Scale)})";
        }

        return Escaped(constant);
    }

    private static string Escaped(QueryConstant constant) => constant.Type switch
    {
        ScalarType.String or ScalarType.Char or ScalarType.Guid => $"'{constant.Text.Replace("'", "''")}'",
        ScalarType.Date => $"{{d '{constant.Text}'}}",
        ScalarType.TimeOfDay => $"{{t '{constant.Text}'}}",
        ScalarType.DateTime => $"{{ts '{constant.Text}'}}",
        ScalarType.DateTimeOffset => $"{{ts '{constant.Text.Replace(" +", "+", StringComparison.Ordinal).Replace(" -", "-", StringComparison.Ordinal)}'}}",
        ScalarType.Duration => $"'{constant.Text}'",
        ScalarType.Bool => constant.Text.ToLowerInvariant(),
        ScalarType.Double or ScalarType.Float => ConstantSpelling.FloatingPoint(constant.Text),
        _ => constant.Text,
    };
}

using AbstractWrappers;
using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using JakartaPersistence;
using Model.QueryInstructions;

namespace HibernateWrappers;

/// <summary>
/// Reads HQL as the superset of JPQL it is (decision 077): the shared JPQL reading plus
/// what HQL adds and the model has a place for - the fourth hook of decision 076. Here it
/// is the limit and offset clauses of HQL 6, which the representation carries as the
/// pagination of the scope (decision 060); what HQL adds and the model has no place for
/// falls to the shared parser's records.
///
/// Both clauses take a number or a parameter, which is the shape paged HQL is written in,
/// and the representation carries either (decision 085).
///
/// HQL also reads a query as a source of rows - the with clause and a subquery in from or
/// after join -, which the representation carries as a named intermediate result
/// (decision 112), so the profile turns the shared reading of it on; and the functions HQL
/// adds that the vocabulary carries since decision 113 - timestampadd and timestampdiff, the
/// ranking functions over a window and listagg -, which it turns on the same way.
///
/// What Hibernate adds to the query object (SelectionQuery, Query and NativeQuery of 7.4)
/// is the other half of its profile: three calls change the rows - a page, a keyed page and
/// a count in place of the rows -, and are refused; the transformers and the result mapping
/// of a native query say how rows are materialized; its own lock calls lock; its own
/// ways of binding a parameter and of running the query say nothing the artifact would lose;
/// and a hint to the database carries the limit of recursion (decision 139).
///
/// And one fact of how Hibernate hands a result over (decision 227): a result of one entity
/// holds each entity once, so a query that selects one entity over a row source that may
/// repeat its row is read as DISTINCT.
/// </summary>
public sealed class HibernateJpqlQueryParser(
    Func<AbstractQueryBuilder> queryBuilders,
    Model.SourceSqlDialect? declaredSourceDialect = null) : JpqlQueryParser(queryBuilders, declaredSourceDialect)
{
    private static readonly Dictionary<string, QueryObjectCall> Calls = new(StringComparer.Ordinal)
    {
        ["setParameterList"] = new(QueryObjectCallKind.Binds),
        ["setProperties"] = new(QueryObjectCallKind.Binds),
        ["list"] = new(QueryObjectCallKind.Runs, Leaves: true),
        ["stream"] = new(QueryObjectCallKind.Runs, Leaves: true),
        ["scroll"] = new(QueryObjectCallKind.Runs, Leaves: true),
        ["uniqueResult"] = new(QueryObjectCallKind.Runs, Leaves: true),
        ["uniqueResultOptional"] = new(QueryObjectCallKind.Runs, Leaves: true),
        ["setPage"] = new(QueryObjectCallKind.ChangesRows, "sets the page of the result the query returns", QueryFeature.Pagination),
        ["getKeyedResultList"] = new(QueryObjectCallKind.ChangesRows, "runs the query for a page keyed by the last row of the page before it", QueryFeature.Pagination, Leaves: true),
        ["getResultCount"] = new(QueryObjectCallKind.ChangesRows, "runs a count of the query's rows in place of the rows", QueryFeature.Projection, Leaves: true),
        ["setTupleTransformer"] = new(QueryObjectCallKind.MapsResult),
        ["setResultListTransformer"] = new(QueryObjectCallKind.MapsResult),
        ["setResultTransformer"] = new(QueryObjectCallKind.MapsResult),
        ["addScalar"] = new(QueryObjectCallKind.MapsResult),
        ["addEntity"] = new(QueryObjectCallKind.MapsResult),
        ["addJoin"] = new(QueryObjectCallKind.MapsResult),
        ["addAttributeResult"] = new(QueryObjectCallKind.MapsResult),
        ["addRoot"] = new(QueryObjectCallKind.MapsResult, Leaves: true),
        ["addFetch"] = new(QueryObjectCallKind.MapsResult, Leaves: true),
        ["addInstantiation"] = new(QueryObjectCallKind.MapsResult, Leaves: true),
        ["setHibernateLockMode"] = new(QueryObjectCallKind.Locks),
        ["setLockOptions"] = new(QueryObjectCallKind.Locks),
        ["setLockScope"] = new(QueryObjectCallKind.Locks),
        ["setFollowOnLocking"] = new(QueryObjectCallKind.Locks),
        ["setFollowOnStrategy"] = new(QueryObjectCallKind.Locks),
        ["addQueryHint"] = new(QueryObjectCallKind.HintsDatabase),
    };

    protected override IReadOnlyDictionary<string, QueryObjectCall> ImplementationCalls => Calls;

    protected override bool ReadsIntermediateResults => true;

    protected override bool ReadsParenthesizedSetOperands => !HibernateDescriptor.Profile.RefusesParenthesizedSetOperands;

    protected override bool ReadsHqlFunctions => true;

    protected override bool AveragesWholeNumbersInFloatingPoint => true;

    /// <summary>
    /// Hibernate 7.4.5 reads <c>order by 1</c> as the first item of the select list, in a plain
    /// query and after the last operand of a set operation alike (measured by
    /// <c>hibernate/SetOperationChainClaimsTest</c> of the Java suite).
    /// </summary>
    protected override bool ReadsAnOrderingPositionAsTheSelectItem => true;

    protected override bool HandsAnEntityOverOncePerResult => HibernateDescriptor.Profile.HandsAnEntityOverOncePerResult;

    protected override string Framework => "Hibernate";

    /// <summary>
    /// The slice HQL states in the text (decision 076, measured by <c>SliceSpellingClaimsTest</c>
    /// of the Java suite): <c>limit n</c>, <c>offset n [row|rows]</c> and the standard
    /// <c>fetch first|next n row|rows only</c>, which states the same count as <c>limit</c>
    /// and is refused beside it as Hibernate refuses it. <c>with ties</c> is the slice that
    /// takes the rows tying with its last one (decision 244). A percentage chooses other
    /// rows than a count does and the representation has no place for it, so it refuses the
    /// artifact by name.
    /// </summary>
    protected override bool TryReadDialectClause()
    {
        RowCount? limit = null, offset = null;
        var read = false;
        var limited = false;
        var withTies = false;
        string? uncarried = null;

        while (AtKeyword("limit") || AtKeyword("offset") || AtKeyword("fetch"))
        {
            if (TryConsumeKeyword("limit"))
            {
                if (limited)
                {
                    throw Error("a second limit clause");
                }

                limit = ConsumeRowCount();
                limited = true;
            }
            else if (TryConsumeKeyword("offset"))
            {
                if (offset is not null)
                {
                    throw Error("a second offset clause");
                }

                offset = ConsumeRowCount();
                if (!TryConsumeKeyword("rows"))
                {
                    TryConsumeKeyword("row");
                }
            }
            else
            {
                ConsumeKeyword("fetch");
                if (!TryConsumeKeyword("first") && !TryConsumeKeyword("next"))
                {
                    throw Error("expected 'first' or 'next'");
                }

                if (limited)
                {
                    throw Error("a fetch clause beside another limit of the rows");
                }

                limited = true;

                // A count is a whole number or a parameter; a number with a fraction is a
                // percentage only, and Hibernate takes it nowhere else.
                RowCount? count = null;
                if (Current.Kind == TokenKind.Number && !long.TryParse(Current.Text, out _))
                {
                    Advance();
                    ConsumeKeyword("percent");
                    uncarried = "a percentage of the rows";
                }
                else
                {
                    count = ConsumeRowCount();
                    if (TryConsumeKeyword("percent"))
                    {
                        uncarried = "a percentage of the rows";
                    }
                }

                if (!TryConsumeKeyword("rows"))
                {
                    ConsumeKeyword("row");
                }

                if (TryConsumeKeyword("with"))
                {
                    ConsumeKeyword("ties");
                    withTies = true;
                }
                else
                {
                    ConsumeKeyword("only");
                }

                limit = uncarried is null ? count : null;
            }

            read = true;
        }

        if (uncarried is not null)
        {
            Report(ConversionRecordKind.Failure,
                $"A fetch clause that takes {uncarried} has no place in the query representation, and reading it as a count would change which rows the query returns; no artifact was generated.",
                QueryFeature.Pagination);
        }
        else if (read)
        {
            queryBuilder.Paginate(offset, limit, withTies);
        }

        return read;
    }
}

namespace Model.QueryInstructions;

/// <summary>
/// Pagination of one (sub)query in offset-then-limit normal form (decision 060). Either
/// count may be absent, and at most one instruction is carried per (sub)query scope.
///
/// Each count is a <see cref="RowCount"/>: a number the query states, or a parameter the
/// caller binds (decision 085). Pagination written with a parameter is the shape paging
/// code actually has - a literal offset asks for one fixed page - so the slot carries both
/// and neither the instruction nor the visitor changes for it.
///
/// Not rendered through the visitor: the instruction holds two counts rather than a tree,
/// and where they land is a property of the target - inside the SELECT clause as TOP, after
/// the ordering as OFFSET/FETCH, at the end of a LINQ chain, or outside the query text
/// altogether on NHibernate's IQuery and JPA's Query. Normalize sorts the counts into the
/// clauses and the pagination step of each builder reads them from there.
///
/// <paramref name="WithTies"/> says that the slice takes, beside its limit, every row that
/// ties with the last one by the ordering of the query (decision 244) - T-SQL's
/// <c>TOP (n) WITH TIES</c>, HQL's <c>fetch first n rows with ties</c>. A fact of the slice,
/// not of a count: it changes which rows the limit stands for. It stands on a limit without
/// an offset and on an ordering, which the builder template holds.
/// </summary>
public sealed record PaginationInstruction(RowCount? Offset, RowCount? Limit, bool WithTies = false) : QueryInstruction
{
    public override string Accept(IQueryVisitor visitor) => string.Empty;
}

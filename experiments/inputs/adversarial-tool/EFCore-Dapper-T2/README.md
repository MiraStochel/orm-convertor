# EFCore-Dapper-T2

Entity Framework Core 10.0.10 → Dapper 2.1.79 (T-SQL), over the shared shop fixture including its department tree. Nine LINQ queries: eight use a LINQ shape outside the plain core of a query (a computed range variable, a method of `Nullable<T>`, `LastOrDefault`, a terminal `Any`, a conditional count per group, a group join, `IndexOf`, `TimeOfDay`), the ninth is a control. EF Core translates every one of them on the server. The input belongs to `adversarial-tool`: it was chosen because the tool is expected to refuse these shapes or lose part of them, while the T-SQL EF Core itself emits is a right translation. Each item also carries a classic pitfall for SQL written by hand; the table names it.

| Item | Construct | EF Core 10.0.10 emits | Why a right translation exists | Role |
|---|---|---|---|---|
| `FindAllocationCounts` | query syntax `let allocations = ctx….Count(…)`, correlated | a scalar subquery `(SELECT COUNT(*) …)` | the same subquery, or `LEFT JOIN` with `COUNT(a.AllocationId)`. `COUNT(*)` over the left join gives 1 instead of 0 for orders (1, 3) and (2, 2) | trap |
| `FindDepartmentsNearTop` | `ParentDepartmentId.GetValueOrDefault() <= 1` | `COALESCE(ParentDepartmentId, 0) <= 1` | the same, or `IS NULL OR … <= 1`: departments 1, 2, 5, 7. A bare `<= 1` loses the roots 1 and 7 | trap |
| `FindLastCancelledOrder` | `OrderBy(IsCancelled).ThenBy(PlacedAt).LastOrDefault()` | `TOP (1) … ORDER BY IsCancelled DESC, PlacedAt DESC` | the same: order (1, 3). Reversing only the first key gives (2, 3) | trap |
| `HasCancelledOrders_1` (`customerId` = 0), `HasCancelledOrders_2` (`customerId` = 1) — one query | a terminal `Any(predicate)` | `CASE WHEN EXISTS (…) THEN 1 ELSE 0 END`, always one row | the same `CAST(… AS bit)`: true, false. A `WHERE` query returns two rows for customer 0 and no row for 1 | trap |
| `FindLargeLineCounts` | `g.Count(ol => ol.Quantity > 5)` | `COUNT(CASE WHEN Quantity > 5 THEN 1 END)` | the same, or `SUM(CASE … THEN 1 ELSE 0 END)`. The filter in `WHERE` drops products 4 and 5, which count 0 | trap |
| `FindOrderAllocations` | `join … into … from a in allocations.DefaultIfEmpty()` on a two-column key | `LEFT JOIN … ON CompanyId AND OrderId` | the same: 8 rows, two of them with `NULL`s. An inner join gives 6 | trap |
| `FindNameMarkers` | `ProductName.IndexOf("e")` | `CHARINDEX(N'e', ProductName) - 1` | the same: −1 where there is no `e`. `CHARINDEX` alone is one higher and 0 for "not found" | trap |
| `FindAfternoonOrders` | `PlacedAt.TimeOfDay > new TimeSpan(12, 0, 0)` | `CONVERT(time, PlacedAt) > '12:00:00'` | the same: orders (1, 2), (2, 1). `DATEPART(hour, …) >= 12` also takes (2, 2), placed at 12:00:00.000 | trap |
| `FindProductsBySku` (`sku` = `SKU-B5`) | a plain filter | `WHERE Sku = @sku` | the same | control |

The tool of 2026-12-16 refuses the six queries `FindAllocationCounts`, `FindDepartmentsNearTop`, `FindLastCancelledOrder`, `HasCancelledOrders`, `FindOrderAllocations` and `FindAfternoonOrders`, returns other rows for `FindLargeLineCounts` and `FindNameMarkers`, and translates the control in both variants. The control stays with the items it stands beside (`../../README.md`).

## Evidence

`check/` holds three replies, and `check/expected.tsv` records:

| Reply | Target | Status |
|---|---|---|
| `right` | Dapper | the reference SQL as Dapper methods: agrees on all ten items |
| `wrong` | Dapper | the hand-written pitfalls named in the table: differs on nine items, agrees on the control |
| `source` | EFCore | the input's own code, judged with EF Core as the target, agrees on all ten items |

Every reference is `source-run`; each is the SQL EF Core 10.0.10 emitted for the source query.

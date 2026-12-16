# Dapper-EFCore-T1

Dapper 2.1.79 (T-SQL) → Entity Framework Core 10.0.10, over the shared shop fixture. Ten SQL files: nine use a T-SQL construct outside the plain core of a query (a grouping set, a collation, a percentage slice, a window frame, `LAG`, `NTILE`, `CONCAT_WS`, `PIVOT`, `EOMONTH`), the tenth is a control. The input belongs to `adversarial-tool`: it was chosen because the tool is expected to refuse these constructs or drop the column they compute, while each has a right EF Core translation — the source text through `SqlQueryRaw`, or LINQ. Several items carry a second pitfall for a translation that rewrites into LINQ; the table names it.

| Item | Construct | Fact (SQL Server) | Why a right translation exists | Role |
|---|---|---|---|---|
| `FindOrderCountsWithSubtotals` | `GROUP BY ROLLUP (CompanyId, YEAR(PlacedAt))` | adds a subtotal per company and a grand total: 8 rows | `SqlQueryRaw` with the source text, or a LINQ `Concat` of three groupings with `null` keys. One `GroupBy` on both keys gives the 5 groups without the 3 subtotals | trap |
| `FindProductsMatching_1` (`pattern` = `%a%`), `FindProductsMatching_2` (`pattern` = `w%`) | `ProductName COLLATE Latin1_General_CS_AS LIKE @pattern` | the database collation is case-insensitive; the clause makes the match case-sensitive: Bracket alone, and no product | `EF.Functions.Like(EF.Functions.Collate(p.ProductName, "Latin1_General_CS_AS"), pattern)`. Without `Collate`: Anvil and Bracket, and Widget, W_Bolt, Whistle | trap |
| `FindUpperHalfByPrice` | `TOP (50) PERCENT` over 5 rows, ordered | the percentage rounds up: 3 rows, compared in order | `SqlQueryRaw` with the source text, or `Take` of ⌈n/2⌉ rows. Integer division takes 2 | trap |
| `FindRunningQuantities` | `SUM(…) OVER (… ORDER BY LineNumber ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW)` | a running sum within each order | `SqlQueryRaw`, or a correlated `Sum` over the lines of the same order with `LineNumber <=` the current one. Without the bound, the first line of each of four orders gets the order total | trap |
| `FindPreviousOrderDates` | `LAG(PlacedAt) OVER (PARTITION BY CustomerId ORDER BY PlacedAt)` | `NULL` for the first order of each customer | `SqlQueryRaw`, or a correlated nullable `Max` over earlier orders of the same customer. Without the partition the dates of other customers appear | trap |
| `FindPriceQuartiles` | `NTILE(4)` over 6 rows | the larger groups come first, sizes 2, 2, 1, 1 | `SqlQueryRaw` with `NTILE`, or an emulation giving 1, 1, 2, 2, 3, 4. `rank * 4 / count + 1` gives Widget 3 instead of 2 | trap |
| `FindCustomerLabels` | `CONCAT_WS(N' - ', Name, Notes)` with `Notes` `NULL` | `CONCAT_WS` skips a `NULL` argument and its separator | `c.Notes == null ? c.Name : c.Name + " - " + c.Notes`. A bare `+` is written by EF Core with `COALESCE(Notes, '')` and gives `Alice - ` in three rows | trap |
| `FindLatestOrderPerCompany` | `PIVOT (MAX(PlacedAt) FOR CompanyId IN ([1], [2]))` | an empty cell is `NULL` | `GroupBy(CustomerId)` with `g.Where(o => o.CompanyId == 1).Max(o => (DateTime?)o.PlacedAt)`, or `SqlQueryRaw`. A `Max` over `DateTime.MinValue` gives 0001-01-01 for customers 2 and 3 | trap |
| `FindMonthEnds` | `EOMONTH(PlacedAt)`; one order is placed in December | the last day of the month | `new DateTime(y, m, 1).AddMonths(1).AddDays(-1)`, or `SqlQueryRaw`. `new DateTime(y, m + 1, 1)` throws for December | trap |
| `FindOrdersOfCustomer` (`customerId` = 1) | a plain filter, read into `ShopOrder` | — | `Where(o => o.CustomerId == customerId)` | control |

## Evidence

`check/` holds three replies, and `check/expected.tsv` records:

| Reply | Target | Status |
|---|---|---|
| `right` | EFCore | agrees on all eleven items (LINQ for six constructs, `SqlQueryRaw` for `ROLLUP`, `PERCENT` and `NTILE`) |
| `wrong` | EFCore | the LINQ rewrites named in the table: differs on nine items, `failed` on `FindMonthEnds`, agrees on the control |
| `source` | Dapper | the input's own code, judged with Dapper as the target, agrees on all eleven items |

Every reference is `source-run`; each is the text of the source query.

# EFCore-Dapper-T1

Entity Framework Core 10.0.10 → Dapper 2.1.79 (T-SQL), over the order lines and products of the shared shop fixture. Two LINQ queries: one takes a whole row per group, the other runs C# before the query (a guard with an early return and a `Trim()` of the argument). The input belongs to `adversarial-tool`: it was chosen because the tool is expected to refuse or lose these shapes — an entity chosen per group has no direct `GROUP BY` counterpart, and code before the query is not part of the query expression — while a right T-SQL translation exists for each.

| Item | Construct | Fact | Why a right translation exists | Role |
|---|---|---|---|---|
| `FindMostExpensiveLinePerProduct` | `GroupBy(ol => ol.ProductId).Select(g => g.OrderByDescending(ol => ol.UnitPrice).ThenBy(ol => ol.CompanyId).ThenBy(ol => ol.OrderId).First())` | one whole line per product; the two lines of product 2 tie at 15.5 and the second key picks (1, 2, 1) | `ROW_NUMBER() OVER (PARTITION BY ol.ProductId ORDER BY ol.UnitPrice DESC, ol.CompanyId, ol.OrderId) = 1` returns the same 6 rows. A correlated `= (SELECT MAX(UnitPrice) …)` returns 7: product 2 twice | trap |
| `FindProductsMatching_1` (`text` = `%`), `FindProductsMatching_2` (`text` = tab + `zit`) — one query, `FindProductsMatching` | `if (string.IsNullOrWhiteSpace(text) \|\| text.Length < 3) return …;` then `"%" + text.Trim() + "%"` in `EF.Functions.Like` | the guard is C#: `%` is shorter than 3 and returns no product; .NET `Trim()` removes the tab, so `zit` finds Zither | the same guard and `Trim()` in the Dapper method, with the pattern passed as a parameter. Without the guard `%` returns all 6 products; T-SQL `TRIM(@text)` removes spaces but not the tab and finds nothing | trap |

Both queries return rows of the entity class. One query is called twice with different arguments, so the pair checks both branches of the guard.

## Evidence

`check/` holds three replies, and `check/expected.tsv` records:

| Reply | Target | Status |
|---|---|---|
| `right` | Dapper | agrees on all three items |
| `wrong` | Dapper | the typical wrong translations above: the correlated `MAX` returns product 2 twice and differs; without the guard and with `TRIM(@text)` both calls of `FindProductsMatching` differ |
| `source` | EFCore | the input's own code, judged with EF Core as the target, agrees on all three items |

Every reference is `source-run`: the LINQ queries, run in EF Core 10.0.10 over the fixture, return the reference rows. The references state EF Core's result: the `ROW_NUMBER` form for the row per group, `WHERE 1 = 0` for the call the guard returns early from, and `LIKE N'%zit%'` for the trimmed argument.

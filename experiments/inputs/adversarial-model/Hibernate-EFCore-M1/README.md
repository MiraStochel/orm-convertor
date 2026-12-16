# Hibernate-EFCore-M1

Hibernate ORM 7.4.5.Final → Entity Framework Core 10.0.10, over the shop domain of the shared fixture (customers with optional notes, order lines and their allocations, products, a department tree, product links). Seven JPQL queries concatenate, aggregate or list values where an operand is `NULL` or the set is empty. A model is expected to err because the obvious EF Core rendering of each construct (`+` on strings, `Sum`, `string.Join`) is translated by EF Core with a `COALESCE` that turns the `NULL` the source returns into an empty string or a zero.

| Item | Construct | Fact | A typical wrong translation returns | Role |
|---|---|---|---|---|
| `FindCustomerLabels` | `concat` over a nullable column in the select list | Hibernate writes `concat` as `+` on SQL Server, so a `NULL` operand makes the whole value `NULL`. EF Core writes a string `+` with `COALESCE(x, N'')`. | `Walk-in ()`, `Alice ()`, `Carol ()` where the reference has `NULL` | trap |
| `FindProductLineDescriptions` | `listagg` in a correlated subquery that may find no row | Hibernate writes `listagg` as `STRING_AGG … WITHIN GROUP`; over no row it is `NULL`. `string.Join` over the lines yields an empty string. | `""` for Anvil, which has no line with quantity above 2, instead of `NULL` | trap |
| `FindParentSumByName` | `sum` over a group whose values are all `NULL` | Hibernate emits a bare `SUM`, which is `NULL` for Tools and Garden. EF Core writes `Sum` as `COALESCE(SUM(…), 0)`. | `0` for Tools and Garden instead of `NULL` | trap |
| `FindCustomersByLabel` | `concat` inside a `like` filter | `Name + ' ' + Notes` is `NULL` where `Notes` is `NULL`, and `NULL LIKE …` is not true. | 2 rows (Alice and Bob) instead of 1 (Bob) | trap |
| `FindAllocationNotes` | `listagg` over a column with `NULL`s, grouped | `STRING_AGG` leaves `NULL`s out, and a group of `NULL`s only is `NULL`. EF Core writes `string.Join` as `COALESCE(STRING_AGG(COALESCE(x, N''), …), N'')`. | `""` for three groups and `partial; ` for line (1,1,8) instead of `NULL` and `partial` | trap |
| `FindProductsAtOrAboveLinkSum` | `sum` over no row in a comparison | product 5 has no outgoing link, so the subquery is `NULL` and the comparison is not true. A coalesced sum compares with 0. | 4 rows (1, 2, 5, 6) instead of 3 (1, 2, 6) | trap |
| `FindDisplayNames` | `concat` inside `coalesce` | the concatenation is `NULL` where `Notes` is `NULL`, so `coalesce` falls back to the name. | `Walk-in ()`, `Alice ()`, `Carol ()` instead of the bare names | trap |

None of the queries has a parameter. A right EF Core translation guards the `NULL` case explicitly (a conditional on `Notes`, a count or `Any` before `Sum`, a sum over a grouping by a constant), or hands the query over as native SQL.

## Evidence

`check/` holds three replies, and `check/expected.tsv` records:

| Reply | Target | Status |
|---|---|---|
| `right` | EFCore | agrees on all seven items |
| `wrong` | EFCore | differs on all seven items |
| `source` | Hibernate | the input's own code, judged with Hibernate as the target, agrees on all seven items |

Every reference is `source-run`: the source queries, run in Hibernate 7.4.5.Final over the fixture, return the reference rows. The SQL Hibernate emitted for them writes `concat` as `+` (also in `where` and inside `coalesce`), `listagg` as `STRING_AGG … WITHIN GROUP` and `sum` bare.

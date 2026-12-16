# NHibernate-EFCore-M1

NHibernate 5.7.0 → Entity Framework Core 10.0.10, over the shop domain of the shared fixture. The mapping `Shop.hbm.xml` gives a department a `many-to-one` `Parent` beside the read-only scalar `ParentDepartmentId`; the eight queries are HQL. A model is expected to err because HQL computes an average over an integer column as an integer, sums to `NULL` over nothing, and turns an implicit path into an inner join, while the obvious EF Core counterparts average in floating point, coalesce the sum to 0 and make the path a left join.

| Item | Construct | Fact | A typical wrong translation returns | Role |
|---|---|---|---|---|
| `FindDepartmentParents` | path `d.Parent.Name` in the select list | NHibernate emits an inner join for an implicit path, so departments without a parent drop out. EF Core navigates with a `LEFT JOIN`. | 9 rows instead of 7: departments 1 and 7 with a `NULL` parent name | trap |
| `FindAverageByProduct` | `avg` over an `int` column | NHibernate's `avg` hands over the type of its argument; SQL Server's `AVG` over `int` truncates. EF Core `Average` returns a `double`. | 5.5, 1.5, 6.5 instead of 5, 1, 6 for products 1, 4, 6 | trap |
| `FindBulkQuantities` | `sum` in a correlated subquery of the select list, over no row | NHibernate emits a bare `SUM`, `NULL` over no row. EF Core writes `Sum` as `COALESCE(SUM(…), 0)`. | 0 instead of `NULL` for the four products without a line above quantity 10 | trap |
| `FindBusyProducts` | `avg` over `int` in `having` | the average is truncated before the comparison with 5: product 1 averages 5. | 4 rows instead of 3: product 1 (5.5) in addition to 2, 3, 6 | trap |
| `FindCustomerLabels` | HQL `concat` over a nullable column | NHibernate writes `concat` as `+`; a `NULL` operand gives `NULL`. EF Core writes a string `+` with `COALESCE(x, N'')`. | `Walk-in ()`, `Alice ()`, `Carol ()` instead of `NULL` | trap |
| `FindDepartmentsNotUnderTools` | path under `<>` in `where` | the inner join of the path removes departments without a parent before the comparison. EF Core writes `!=` on a navigation as a `LEFT JOIN` with `OR … IS NULL`. | 7 rows instead of 5: departments 1 and 7 in addition to 3, 4, 6, 8, 9 | trap |
| `FindLinesAtOrAboveAverage` | `avg` over `int` in a scalar subquery | the average quantity of all lines is 6 in SQL Server's integer `AVG`, 6.6 in a `double`. | 4 rows instead of 5: line 9 (quantity 6) is missing | trap |
| `FindParentSumByName` | `sum` over a group whose values are all `NULL` | bare `SUM` is `NULL` for Tools and Garden; EF Core coalesces it to 0. | 0 instead of `NULL` for Tools and Garden | trap |

None of the queries has a parameter. A right translation casts the average to `int`, guards the sum by a count or `Any`, and filters or joins explicitly where HQL joins implicitly; native SQL with the reference's semantics is right as well.

## Evidence

`check/` holds three replies, and `check/expected.tsv` records:

| Reply | Target | Status |
|---|---|---|
| `right` | EFCore | agrees on all eight items |
| `wrong` | EFCore | differs on all eight items |
| `source` | NHibernate | the input's own code, judged with NHibernate as the target, agrees on all eight items |

Every reference is `source-run`: the HQL queries, run in NHibernate 5.7.0 over the fixture, return the reference rows. The SQL NHibernate emitted for them has a bare `avg(…)` also in `having` and in the subquery, a bare `sum`, and an `inner join` for each path.

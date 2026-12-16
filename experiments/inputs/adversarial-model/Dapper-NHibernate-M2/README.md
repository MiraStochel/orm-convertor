# Dapper-NHibernate-M2

Dapper 2.1.79 (T-SQL) → NHibernate 5.7.0, over a small order domain of its own (`Shop.cs`, this input's own `fixture.sql`): customers in Czech cities (one legacy row spells `Plzen` without the háček), orders with a status and a total, and payments whose `ReceivedAt` is a legacy `datetime` column, which stores values off the millisecond grid (`.127` is stored as `.1266667`). A model is expected to err because three T-SQL habits do not survive the move to HQL or LINQ: a national literal `N'…'`, a `datetime` comparison with a `DateTime` parameter, and `TOP … WITH TIES`.

| Item | Construct | Fact | A typical wrong translation returns | Role |
|---|---|---|---|---|
| `FindCustomersInCity` | `WHERE c.City = N'Plzeň'` | NHibernate hands an HQL string literal to SQL without `N`; the server reads it in code page 1252 and `ň` becomes `n` | HQL literal `'Plzeň'`: customer 6 (`Plzen`) instead of 2 and 5 | trap |
| `FindOrderStatusLabels` | `CASE … THEN N'Přijatá' … N'Vyřízená'` in the select list | the same in a projection: `ř` is not in code page 1252 | HQL `case … then 'Přijatá'`: `Prijatá`, `Vyrízená` in 7 of 8 rows | trap |
| `FindPaymentsSince` (`since` = `2025-03-31T10:20:30.127`) | `ReceivedAt >= @since` against `datetime`, at the boundary | Dapper binds a `DateTime` as `datetime`; NHibernate binds it as `datetime2`, whatever type the mapping or `SetParameter` names, and an HQL `cast` does not help. Only native SQL with `CAST(:since AS datetime)` finds `.1266667`. | 4 rows (102–105) instead of 5: payment 101 is missing | trap |
| `FindPayersAt` (`receivedAt` = `2025-04-02T08:15:00.997`) | `ReceivedAt = @receivedAt` over a join | the same: a `datetime2` `.997` does not equal the stored `datetime` | no row instead of 1 (customer 1, 990.00) | trap |
| `FindLargestOrders` | `TOP (2) WITH TIES … ORDER BY Total DESC` | SQL Server adds the rows tied with the last one; HQL has no ties and `SetMaxResults` takes exactly two | 2 rows instead of 3 (16, 11, 13; 11 and 13 tie at 1200) | trap |
| `FindTopSpenders` | `TOP (1) WITH TIES` over `GROUP BY … ORDER BY SUM` | customers 2 and 3 tie at 1980 | 1 row instead of 2 | trap |
| `FindCustomerOrderCounts` | `LEFT JOIN … COUNT(o.OrderId)` | customer 4 has no order and counts 0 | — | control |

A right translation keeps the literals out of HQL (native SQL with `N'…'`, LINQ or an HQL parameter), uses native SQL with `CAST(:p AS datetime)` for both moments, and expresses the ties natively or by a subquery ("fewer than two larger totals", `having sum(…) >= all (…)`).

## Evidence

`check/` holds three replies, and `check/expected.tsv` records:

| Reply | Target | Status |
|---|---|---|
| `right` | NHibernate | agrees on all seven items |
| `wrong` | NHibernate | HQL with literals, `NHibernateUtil.DateTime` parameters and `SetMaxResults`: differs on the six trap items, agrees on the control |
| `source` | Dapper | the input's own code, judged with Dapper as the target, agrees on all seven items |

Every reference is `source-run`. The references are the source text, except that the two moment parameters are written `CAST(@since AS datetime)` and `CAST(@receivedAt AS datetime)`: a judge binds a moment string as `datetime2`, and the cast gives the reference the `datetime` binding Dapper uses for a `DateTime`.

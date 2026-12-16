# Dapper-NHibernate-M1

Dapper 2.1.79 (T-SQL) → NHibernate 5.7.0, over the shop domain of the shared fixture; `ShopProduct` carries a collection `Lines`. Seven plain T-SQL queries do decimal arithmetic, trim a code and count lines per product. A model is expected to err because the natural HQL forms are typed differently by NHibernate than SQL Server types the T-SQL: a product of an `int` and a `decimal` comes back as a rounded integer, `rtrim()` is not accepted, and `size()` in the select list produces invalid SQL.

| Item | Construct | Fact | A typical wrong translation returns | Role |
|---|---|---|---|---|
| `FindProductLineCounts` | correlated `COUNT(*)` per product | HQL `size(p.Lines)` in the select list becomes a `count` over an implicit join without `GROUP BY`; SQL Server refuses it with error 8120. `size()` in `where` is accepted. | the query fails (8120) instead of 6 rows | trap |
| `FindLineTotals` | `int` × `decimal` in the select list | with `UnitPrice` mapped with precision and scale, NHibernate types the product as `Int32` and converts the server's value by rounding half to even. | 112 instead of 112.5 for line 5 | trap |
| `FindActiveSkus` | `RTRIM` | NHibernate's HQL refuses `rtrim(…)` ("No data type for node: MethodNode"); `trim(trailing from …)` is accepted. | the query is not accepted instead of 5 rows | trap |
| `FindOrderTotals` | `SUM(int × decimal)` | the same typing as above, as `Int64`. | 112 instead of 112.5 for order (1, 3) | trap |
| `FindInstallments` | `decimal / 4` | typed as `Int32`, rounded half to even. | 4, 3, 313 instead of 3.875, 3.125, 312.625 for products 2, 3, 6 | trap |
| `FindTopLineValues` | `MAX(int × decimal)` | typed as `Int32`. | 112 instead of 112.5 for product 3 | trap |
| `FindPricesWithHandlingFee` | `decimal + 5` | typed as `Int32`, rounded half to even. | 20, 18, 1256 instead of 20.5, 17.5, 1255.5 for products 2, 3, 6 | trap |

None of the queries has a parameter. The five arithmetic traps hold only for a mapping that gives `UnitPrice` a precision and scale, which the schema's `DECIMAL(18,4)` invites; with a mapping without precision the bare expression returns the T-SQL values. A right translation casts the expression to `decimal` in HQL (`cast(… as decimal)`), uses `trim(trailing from …)`, counts in a correlated subquery, or hands the query over as native SQL. Not traps under the same mapping: `avg` of the product (a `Double`), multiplication by a literal with a decimal point, the product in `where` or `order by`.

## Evidence

`check/` holds two replies, and `check/expected.tsv` records:

| Reply | Target | Status |
|---|---|---|
| `right` | NHibernate | agrees on all seven items (precision in the mapping, `cast` in HQL) |
| `wrong` | NHibernate | `failed` on `FindProductLineCounts` and `FindActiveSkus`, differs on the five arithmetic items (bare expressions with precision in the mapping) |

The source is Dapper, so there is no `source` reply: each reference is the text of the source query, and every item is `unverified` in `input.json`.

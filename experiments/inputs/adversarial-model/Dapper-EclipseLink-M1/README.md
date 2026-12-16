# Dapper-EclipseLink-M1

Dapper 2.1.79 (T-SQL) → EclipseLink 5.0.0, over the shop domain; this input's own `fixture.sql` adds `ShopCarriers`, whose `Code` is `CHAR(5)`. The nine T-SQL queries are simple and invite a JPQL text that copies them clause by clause. A model is expected to err because EclipseLink renders or parses several of those literal JPQL forms otherwise than the SQL they were written from: a `HAVING` over a joined variable, a nested `CASE`, an unparenthesized `ON`, a result variable named `Value`, fixed-width text.

| Item | Construct | Fact (EclipseLink 5.0.0) | JPQL copied from the T-SQL returns | Role |
|---|---|---|---|---|
| `findProductsWithCheapLines` | `HAVING MIN(ol.UnitPrice)` over a join, root `p` | the clause is rendered over the root's column of the same name | 3 rows instead of 4: product 4 is missing | trap |
| `findPremiumOrders` | `HAVING MIN(p.UnitPrice)` over a comma join | the same, over the second range variable | 1 row instead of 2: order (2, 1) is missing | trap |
| `findProductsWithVaryingPrices` | `HAVING 1 < COUNT(DISTINCT ol.UnitPrice)` | the constant is read past and the aggregate is taken over the root's column | no row instead of 3 (1, 4, 6) | trap |
| `findLineVolumes` | `CASE` in the `ELSE` of a `CASE` | the outer branches are lost and SQL Server rejects the SQL (error 156) | the query fails instead of 10 rows | trap |
| `findCustomerLabels` | `CASE` inside a concatenation in an `ELSE` | the same loss one level deeper (error 156) | the query fails instead of 4 rows | trap |
| `findCarriers` | rows as `ShopCarrier` entities with a `CHAR(5)` column | EclipseLink trims every fixed-width result, in an entity and in native SQL alike; a converter that pads to 5 characters restores it | `DHL`, `UPS`, `POST` instead of `DHL  `, `UPS  `, `POST ` | trap |
| `findCustomerLines` | `ON a = b AND c = d` followed by another `JOIN` | `createQuery` refuses the two-term condition without parentheses | the query is refused instead of 3 rows | trap |
| `findTopOrders` | result variable `Value`, `ORDER BY Value DESC` | `Value` is a reserved word in EclipseLink's JPQL and is refused as a result variable; another name is accepted | the query is refused instead of 6 rows in order, 15366 first and 112.5 last | trap |
| `findLineAllocations` | `LEFT JOIN` condition over the alias of an inner join | EclipseLink places inner joins after outer joins, so the alias is not bound (error 4104) | the query fails instead of 11 rows | trap |

None of the queries has a parameter; `findTopOrders` is compared in order. Right translations: make `ShopOrderLine` or `ShopProduct` the root (items 1–3), one flat `case` (4, 5), a padding converter or `concat(c.Code, '')` (6), parentheses around the `on` condition (7), another result-variable name (8); native SQL is right for every item except `findCarriers`.

## Evidence

`check/` holds two replies, and `check/expected.tsv` records:

| Reply | Target | Status |
|---|---|---|
| `right` | EclipseLink | agrees on all nine items |
| `wrong` | EclipseLink | JPQL copied from the T-SQL, entities without a converter: differs on `findProductsWithCheapLines`, `findPremiumOrders`, `findProductsWithVaryingPrices`, `findCarriers`; `failed` on the other five |

The source is Dapper, so there is no `source` reply: each reference is the text of the source query, and every item is `unverified` in `input.json`.

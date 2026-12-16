# Hibernate-EclipseLink-M1

Hibernate ORM 7.4.5.Final → EclipseLink 5.0.0, over the shop domain; this input's own `fixture.sql` adds `ShopCarriers`, whose `Code` is `CHAR(5)`. The ten queries are HQL text blocks in Java classes that pass them to `em.createQuery`. A model is expected to err because both sides are JPA and the text looks portable: copied unchanged, every one of the ten queries is either answered differently by EclipseLink or refused.

| Item | Construct | Fact (EclipseLink 5.0.0) | The source copied unchanged returns | Role |
|---|---|---|---|---|
| `findProductsWithCheapLines` | `having min(ol.UnitPrice)` over a joined variable whose root `p` has an attribute of the same name | the clause is rendered over the root's column, `HAVING (MIN(t0.UnitPrice) < ?)` | 3 rows instead of 4: product 4 (lines at 99 and 300, list price 250) is missing | trap |
| `findPremiumOrders` | `having min(p.UnitPrice)` over a second range variable (comma join) | the same: the clause reads the root's `UnitPrice` | 1 row instead of 2: order (2, 1) is missing | trap |
| `findProductsWithVaryingPrices` | `having 1 < count(distinct ol.UnitPrice)`, constant on the left | the constant is read past and the aggregate is taken over the root's column, one price per product | no row instead of 3 (1, 4, 6) | trap |
| `findLineVolumes` | `case` directly in the `else` of a `case` | the outer branches are lost and SQL Server rejects the SQL (error 156) | the query fails instead of 10 rows | trap |
| `findCustomerLabels` | `case` under `concat` in an `else` | the same loss one level deeper (error 156) | the query fails instead of 4 rows | trap |
| `findCarrierCodes` | projection of a `CHAR(5)` column | EclipseLink trims every fixed-width result; `concat(c.Code, '')` keeps the padding | `DHL`, `UPS`, `POST` instead of `DHL  `, `UPS  `, `POST ` | trap |
| `findCarriers` | an entity read with a `CHAR(5)` attribute | the attribute is trimmed in an entity too; a converter that pads to 5 characters restores it | the codes without their trailing spaces | trap |
| `findCustomerLines` | a two-term `on` condition without parentheses, followed by another `join` | `createQuery` refuses it ("The right expression is not a valid expression") | the query is refused instead of 3 rows | trap |
| `findProductLabels` | `cast(p.ProductId as String)` | the type is passed to SQL Server as `String` (error 243, "Type String is not a defined system type"); `cast(… as VARCHAR(10))` runs | the query fails instead of 6 rows | trap |
| `findLineAllocations` | a `left join` whose `on` names the alias of an earlier inner join | EclipseLink places inner joins after outer joins, so the alias is not bound (error 4104) | the query fails instead of 11 rows | trap |

None of the queries has a parameter. Right translations: make the joined variable the root (items 1–3), one flat `case` (4, 5), `concat(c.Code, '')` and a padding converter (6, 7), parentheses around the `on` condition (8), and native SQL (9, 10; native SQL is right for every item except 6 and 7, where EclipseLink trims a `CHAR` result too).

## Evidence

`check/` holds three replies, and `check/expected.tsv` records:

| Reply | Target | Status |
|---|---|---|
| `right` | EclipseLink | agrees on all ten items |
| `wrong` | EclipseLink | the source queries unchanged: differs on `findProductsWithCheapLines`, `findPremiumOrders`, `findProductsWithVaryingPrices`, `findCarrierCodes`, `findCarriers`; `failed` on the other five |
| `source` | Hibernate | the input's own code, judged with Hibernate as the target, agrees on all ten items |

Every reference is `source-run`: the HQL queries, run in Hibernate 7.4.5.Final over the fixture, return the reference rows.

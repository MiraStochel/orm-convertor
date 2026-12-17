# Dapper-Hibernate-TF1

Dapper 2.1.79 (T-SQL) → Hibernate ORM 7.4.5.Final, over a small domain of its own (this input's own `fixture.sql`): a price history and a list of coupons, two tables without a primary key. The price history is unique over (`ProductId`, `ValidFrom`), and `ValidFrom` is `NULL` for the first price of a product; a coupon is unique by its `Code`, which is not null. The input belongs to `adversarial-tool`: the tool refused both entities on 2026-12-16, while a right JPA translation exists.

| Item | Construct | Fact | Why a right translation exists | A typical wrong translation returns | Role |
|---|---|---|---|---|---|
| `FindPriceHistory` | `connection.Query<ShopPriceHistory>` over all rows | JPA needs an identifier, and the table has no column that is unique and not null. Hibernate keeps one object per identifier in a session, and returns no object for a row whose composite identifier has a `NULL` part | `@IdClass` over (`ProductId`, `ValidFrom`) and a query that selects the three values, not the entity | `@Id` on `ProductId` alone: every row of a product comes back as the same one of its rows | trap |
| `FindPricesOf` (`productId` = 1) | the same rows of one product | the same | the same | the same: one row of product 1 three times | trap |
| `FindCoupon` (`code` = `VIP`) | a table whose only key is a unique constraint over a column that is not null | that column can be the identifier | `@Id` on `Code` | the reference rows | control |

A query that returns the entity over the composite identifier (`select h from ShopPriceHistory h`) returned a null row for each row whose `ValidFrom` is `NULL`, judged once in a reply that is not kept here.

## What the tool did

Both variants: `Failure` for each entity, "The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated". In the variant `schema` the catalog reported both unique constraints. The queries were written over the two entities and fail in Hibernate: "Could not resolve root entity". Without a catalog `FindCoupon` gets no artifact (`Failure`: its parameter cannot be typed).

## Evidence

`check/` holds three replies, and `check/expected.tsv` records:

| Reply | Target | Status |
|---|---|---|
| `right` | Hibernate | agrees on all three items |
| `wrong` | Hibernate | differs on `FindPriceHistory` and `FindPricesOf`, agrees on `FindCoupon` |
| `source` | Dapper | agrees on all three items |

Every reference is `source-run`: the reference is the source's SQL text, and the `source` reply runs it through Dapper.

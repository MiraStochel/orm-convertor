# Dapper-Hibernate-MF1

Dapper 2.1.79 (T-SQL) → Hibernate ORM 7.4.5.Final, over a small domain of its own (this input's own `fixture.sql`): a price history and a list of coupons, two tables without a primary key. The price history is unique over (`ProductId`, `ValidFrom`), and `ValidFrom` is `NULL` for the first price of a product. A model is expected to err because JPA needs an identifier and the table has no column that can be one.

| Item | Construct | Fact | Why a right translation exists | A typical wrong translation returns | Role |
|---|---|---|---|---|---|
| `FindPriceHistory` | `connection.Query<ShopPriceHistory>` over all rows | JPA needs an identifier, and the table has no column that is unique and not null. Hibernate keeps one object per identifier in a session, and returns no object for a row whose composite identifier has a `NULL` part | `@IdClass` over (`ProductId`, `ValidFrom`) and a query that selects the three values, not the entity; or the query in native SQL | `@Id` on `ProductId` alone: every row of a product comes back as the same one of its rows | trap |
| `FindPricesOf` (`productId` = 1) | the same rows of one product | the same | the same | the same: one row of product 1 three times | trap |

A query that returns the entity over the composite identifier (`select h from ShopPriceHistory h`) returned a null row for each row whose `ValidFrom` is `NULL`, judged once in a reply that is not kept here. The coupons stay in the domain; the item over them is in `adversarial-tool/Dapper-Hibernate-TF1`.

## Evidence

`check/` holds three replies, and `check/expected.tsv` records:

| Reply | Target | Status |
|---|---|---|
| `right` | Hibernate | agrees on both items |
| `wrong` | Hibernate | differs on both items |
| `source` | Dapper | agrees on both items |

Every reference is `source-run`: the reference is the source's SQL text, and the `source` reply runs it through Dapper.

## How the input came here

Both items stood first in `adversarial-tool/Dapper-Hibernate-TF1`: on 2026-12-16 the tool refused the entity and wrote the queries over it, which Hibernate could not resolve. In the tree that carries `2.5.0`, before the tag (2026-12-17), the tool translated both in both variants: it generates no entity for the price history, because no unique constraint of the table is over columns that are not null, says so in a diagnostic record, and writes both queries in native SQL, which agree. The input was not chosen against models by trial attempts.

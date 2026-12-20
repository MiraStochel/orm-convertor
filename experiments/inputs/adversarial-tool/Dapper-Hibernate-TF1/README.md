# Dapper-Hibernate-TF1

Dapper 2.1.79 (T-SQL) → Hibernate ORM 7.4.5.Final, over a small domain of its own (this input's own `fixture.sql`): a price history and a list of coupons, two tables without a primary key. A coupon is unique by its `Code`, which is not null. The input belongs to `adversarial-tool`: the tool refuses the coupon without a catalog, while a right JPA translation exists.

| Item | Construct | Fact | Why a right translation exists | A typical wrong translation returns | Role |
|---|---|---|---|---|---|
| `FindCoupon` (`code` = `VIP`) | a table whose only key is a unique constraint over a column that is not null | that column can be the identifier | `@Id` on `Code` | an identifier the table does not have (`@Id @GeneratedValue Long Id`) fails: "Invalid column name 'Id'" | trap |

The price history stays in the domain; the items over it are in `adversarial-model/Dapper-Hibernate-MF1`.

## What the tool did

In the tree that carries `2.5.0`, before the tag (2026-12-17):

| Variant | What the tool did with `FindCoupon` |
|---|---|
| `schema` | The catalog reports the unique constraint over `Code`, which is not null, and the tool makes `Code` the identifier (release `2.5.0`: a table without a primary key gets as its identifier a unique constraint over columns that admit no null). The item agrees. |
| `no-schema` | `Failure` for the entity, "The target requires PrimaryKey and neither the source nor a catalog supplied it", and `Failure` for the query, whose parameter cannot be typed. No artifact. |

On 2026-12-16 the tool refused both entities in both variants. `FindCoupon` was then a control beside the two items over the price history, which the tool translates in both variants since and which moved to `adversarial-model`; it stays here as a trap of the tool without a catalog.

## Evidence

`check/` holds three replies, and `check/expected.tsv` records:

| Reply | Target | Status |
|---|---|---|
| `right` | Hibernate | agrees |
| `wrong` | Hibernate | failed |
| `source` | Dapper | agrees |

The reference is `source-run`: the reference is the source's SQL text, and the `source` reply runs it through Dapper.

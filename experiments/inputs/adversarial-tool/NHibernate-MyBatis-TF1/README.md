# NHibernate-MyBatis-TF1

NHibernate 5.7.0 → MyBatis 3.5.19 (T-SQL in a mapper), over a small domain of its own (this input's own `fixture.sql`): customers with a count of orders mapped by a formula and a collection of open orders filtered by the mapping. The queries are HQL files. The input belongs to `adversarial-tool`: the tool refused each item on 2026-12-16, while a right SQL translation exists for each.

| Item | Construct | Fact | Why a right translation exists | A typical wrong translation returns | Role |
|---|---|---|---|---|---|
| `FindOrderCounts` | `<property name="OrderCount" formula="(select count(*) from … ShopOrders o where o.CustomerId = CustomerId)"/>` | the property has no column; NHibernate writes the formula into the query, the bare `CustomerId` qualified by the customer's alias | the formula as a correlated subquery | `c.OrderCount` fails: "Invalid column name 'OrderCount'" | trap |
| `FindOpenOrderTotals` | `<bag name="OpenOrders" where="IsCancelled = 0">`, `join c.OpenOrders o` | the `where` of the collection is part of every join along it | `AND o.IsCancelled = 0` in the join | a join without it: Alice 150.00 instead of 100.00, and a row for Cyril, whose only order is cancelled | trap |

## What the tool did

Both variants: no artifact for either query, each with a `Failure` record (a member mapped by a formula; a join across a collection whose rows the source filters).

The domain held a third item, `FindNicknames`, a one-to-one association over a shared key. The tool refused it in the tree that follows commit `9e10655` and translated it in both variants after the fixes of the same day, so it was moved to `adversarial-model/NHibernate-MyBatis-MF1`. The profiles and cards of the domain stay here, read by no item.

## Evidence

`check/` holds three replies, and `check/expected.tsv` records:

| Reply | Target | Status |
|---|---|---|
| `right` | MyBatis | agrees on both items |
| `wrong` | MyBatis | failed on `FindOrderCounts`, differs on `FindOpenOrderTotals` |
| `source` | NHibernate | agrees on both items |

Every reference is `source-run`: the HQL queries, run in NHibernate 5.7.0 over the fixture, return the reference rows.

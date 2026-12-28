# Findings: real projects

The 20 cells of `external` that [`2026-12-23-subscription`](../2026-12-23-subscription/findings.md) does not hold, in `schema`, one attempt a cell. The totals below join both runs: all 30 pairs of six excerpts of open-source projects and their five targets.

**Both models translate whole projects almost without a loss; the tool loses items of one project, and says so. Nobody makes a silent error.**

## All 30 cells

| | Better is | Tool 2.5.1 | Fable 5.2 | Opus 5.6 |
|---|---|---|---|---|
| Correct cells | more | 25/30 | 28/30 | 30/30 |
| Correct items, `jpetstore-MyBatis` only | more | 44/65 | 65/65 | 65/65 |
| Silent errors | fewer | 0 | 0 | 0 |
| Hours of requests, this run's 20 cells | fewer | 0.01 | 3.07 | 1.52 |
| USD at the list price, this run's 20 cells | fewer | under 0.001 | 59.23 | 19.39 |

## The errors

- **The tool fails in one project of six, into all five targets.** In `jpetstore-MyBatis` it does not deliver the 7 queries whose mapper names a `resultType` when the target is EF Core, and into the other four targets 2 or 4 items return other rows. All 21 are not delivered or flagged by its records. Into Hibernate, EclipseLink and NHibernate it also leaves out the class `Account`, whose key it does not find, and says so; its queries are delivered as SQL without the class, so the count of items does not show it.
- **Fable 5.2 fails twice.** `ambari-EclipseLink` into EF Core pairs a foreign key `int` with a key `long`, which EF Core refuses. `cofoundry-EFCore` into EclipseLink is cut at the output cap of 128 000 tokens.
- **Size is the limit of a model here, not difficulty.** `cofoundry-EFCore` has 97 source files. Fable 5.2 writes 115 000 to 125 000 tokens for it into Hibernate, MyBatis and NHibernate, and more than the cap into EclipseLink; Opus 5.6 at most 100 000.

## What the 30 cells do not show

**Rows are compared in one project of the six.** The other five have no items and are judged to level 3: the framework accepts the mapping and builds every delivered query. A correct cell of theirs says neither that the queries return the right rows nor that everything was delivered. In `schema` this hides nothing: a count of the replies of both runs finds every class and query of the five projects with all three producers, but for the reply that was cut. In `no-schema` it hides most of `chinook-Dapper` ([findings](../2026-12-26-subscription-no-schema/findings.md)).

[`analyses/2026-12-28-content`](../../analyses/2026-12-28-content/findings.md) judges the queries of the five projects over tables with rows.

## Limits

Six projects, cut to what the tool reads, so the choice favours the tool. One attempt a cell. Their code is public, and a model may have seen it. The 6 items of the tool with other rows in this run were read by two agents and by no person.

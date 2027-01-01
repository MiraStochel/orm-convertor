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

## Two models with published weights

DeepSeek V4.1 Flash 1214 and Qwen4-35B-A3B joined the run on 2026-12-30 over `api`, through OpenRouter, each pinned to one host, one attempt a cell. Their other 10 cells are in `2026-12-23-subscription`. Their numbers are pooled with none of those above: another channel, another week.

**DeepSeek V4.1 Flash translates 23 of the 30 pairs and Qwen4 14. What fails does not compile or is refused by the framework; neither makes a silent error.**

| All 30 cells | Better is | DeepSeek V4.1 Flash | Qwen4 |
|---|---|---|---|
| Correct cells | more | 23/30 | 14/30 |
| Correct and complete cells (METHODOLOGY 6.6) | more | 18/30 | 13/30 |
| Correct items, `jpetstore-MyBatis` only | more | 46/65 | 25/65 |
| Items that do not run | fewer | 19 | 40 |
| Silent errors | fewer | 0 | 0 |
| Hours of requests, this run's 20 cells | fewer | 0.92 | 0.70 |
| USD at the list price, this run's 20 cells | fewer | 0.24 | 0.32 |

- **NHibernate is the target both fail.** Of the six projects into NHibernate, DeepSeek V4.1 Flash has one accepted and Qwen4 none; in this run three of those replies map a composite key by a class without `Equals`, which NHibernate refuses.
- **Outside NHibernate DeepSeek V4.1 Flash fails twice in 24 cells:** `jpetstore-MyBatis` into Hibernate does not compile as a whole, with 7 of its 13 items right, and `keycloak-Hibernate` into EclipseLink is refused.
- **Qwen4 fails in every target but MyBatis:** 16 cells, three with an empty reply, four that do not compile, eight refused by the framework and one with a query that fails. `cofoundry-EFCore`, 97 source files, has an empty reply into Hibernate and into NHibernate: all output tokens are reasoning.
- **The cost is under a sixtieth of a Claude model's.** The 20 cells cost 0.24 and 0.32 USD against 59.23 of Fable 5.2 and 19.39 of Opus 5.6; over all 30, DeepSeek V4.1 Flash has 23 correct cells against their 28 and 30.

## Limits

Six projects, cut to what the tool reads, so the choice favours the tool. One attempt a cell. Their code is public, and a model may have seen it. The 6 items of the tool with other rows in this run were read by two agents and by no person.

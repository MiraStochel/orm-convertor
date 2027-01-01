# Findings: Claude Haiku 5.5 and the tool over the benchmark queries

ORMorpher `2.5.1` and Claude Haiku 5.5 translated 90 queries of `benchmark`, the quota 5 a stratum: queries of LDBC SNB, FIBEN and SEDE given in Dapper, into the five other frameworks, in `schema`. The model ran over `api-batch`, three attempts a cell; the tool once. It is the benchmark run of METHODOLOGY 12 for one model, over the cells of [`2026-12-24-subscription-benchmark`](../2026-12-24-subscription-benchmark/findings.md).

**The tool has 87 of the 90 queries and the small model 85 % of its attempts; with the best of three attempts the model has 85 of 90. The model's wrong attempts are refused by the framework or the database, all but one item of 270, which is a silent error. The tool's three wrong queries are refused or not delivered.**

## Correctness

**More is better.** A cell has one item, so an attempt is an item.

| | Tool | Haiku 5.5 |
|---|---|---|
| Correct attempts | 87/90 | 229/270 |
| by attempt number | | 75, 73, 81 of 90 |
| Cells right in every attempt, in some, in none | 87, 0, 3 | 68, 17, 5 |
| Cells right in the best attempt | 87/90 | 85/90 |
| Rejected by the compiler, the framework or the database | 1 | 40 |
| Not delivered | 2 | 0 |
| Silent errors (fewer is better) | 0 | 1 |

- **Per attempt the tool is 11.9 percentage points ahead,** with a 95 % interval of 4.5 to 19.2; against the best of three attempts the difference is 2.2 points, -3.4 to 7.7.
- **A quarter of the cells depend on the attempt:** 17 of 90 are right in one or two of the three.

By data set and by target, correct attempts:

| | Tool | Haiku 5.5 |
|---|---|---|
| FIBEN | 50/50 | 138/150 |
| LDBC SNB | 30/30 | 65/90 |
| SEDE | 7/10 | 26/30 |
| into EF Core | 19/19 | 55/57 |
| into MyBatis | 18/19 | 56/57 |
| into Hibernate | 15/15 | 43/45 |
| into NHibernate | 24/26 | 56/78 |
| into EclipseLink | 11/11 | 19/33 |

- **The model fails into NHibernate and EclipseLink:** 36 of its 41 wrong attempts. Into NHibernate 14 have the composite-key class without `Equals`, as over `matrix`, and 6 a type NHibernate cannot determine. Into EclipseLink the queries are refused: JPQL it does not parse, or SQL with a column the database does not have.
- **LDBC SNB is the hard set for the model,** 65 of 90: 16 of its 30 attempts into NHibernate fail and 7 of 18 into EclipseLink.
- **The tool's three wrong cells are of SEDE:** one query NHibernate refuses, and one into NHibernate and one into MyBatis that it does not deliver.
- **The one silent error** is `fiben-q211` into EF Core in one of three attempts: EF Core wraps the inner sum in `COALESCE`, 13 rows more come back, and the report says as a fact that EF Core does not do that.

## Beside the other producers over the same cells

One attempt a cell, from `2026-12-24-subscription-benchmark`; the models of Anthropic there through Claude Code, the two others over `api`. More correct is better.

| Producer | Correct attempts | Silent errors |
|---|---|---|
| Tool `2.5.1` | 87/90 | 0 |
| Claude Opus 5.6 | 89/90 | 0 |
| Claude Fable 5.2 | 87/90 | 0 |
| Claude Haiku 5.5, three attempts (this run) | 229/270, 85 % | 1 |
| DeepSeek V4.1 Flash 1214 | 69/90 | 2 |
| Qwen4-35B-A3B | 46/90 | 2 |

## Cost

**Fewer is better.** 270 requests, 1.51 million input tokens and 3.80 million output tokens: **1.02 USD** at the batch list price, half of the standard one, 0.4 cent an attempt. The requests went in two batches, the first of 18 attempts, and ended within six minutes; a batch has no time of a request (METHODOLOGY 5.5). The Console showed 12.34 USD for the model, the cost in the ledgers of this run and of the two others of the day together.

## Limits

- **One model,** where METHODOLOGY 12 gives the benchmark run three.
- 90 of the 452 queries, five a stratum; the source is always Dapper. The queries are those the tool's release serves as catalogs and are public, as are the benchmarks.
- `fiben-q201` into NHibernate returns 534 460 rows: its four attempts were judged without a batch after the judge ran out of memory (`deviations` of `run.json`).
- No rehearsal (`deviations` of `run.json`).
- The one item with other rows was read by two agents running Claude Opus 5.6, with the same reading, and by no person.

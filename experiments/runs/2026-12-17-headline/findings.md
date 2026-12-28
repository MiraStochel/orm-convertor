# Findings: Claude Haiku 5.5 and the tool over every population

294 cells in `schema` and the same in `no-schema`, three attempts a cell of Claude Haiku 5.5 over the API, one of the tool 2.5.0. Protocol version 1: the prompts of `external` held comments that marked the changes of the excerpts, some naming the tool, and those of `matrix` named the category of the query (`deviations` of `run.json`). Version 1 writes `loud failure` for what version 2 splits into rejected and not delivered. Intervals are 95 % bootstrap intervals over inputs, in percentage points.

**A small model translates ordinary queries well and fails on the hard ones, mostly without a warning. The schema makes no measurable difference to it, while the tool needs the schema.**

## Correct attempts and items

**More is better.** Attempts for `external`, items elsewhere.

| Population | Tool `schema` | Tool `no-schema` | Haiku 5.5 `schema` | Haiku 5.5 `no-schema` |
|---|---|---|---|---|
| `matrix` | 232/232 | 202/232 | 644/696 | 646/696 |
| `external` | 30/30 | 30/30 | 77/90 | 80/90 |
| `adversarial-model` | 107/111 | 102/111 | 157/333 | 169/333 |
| `adversarial-tool` | 4/42 | 1/42 | 124/126 | 122/126 |
| `untranslatable` | 10/27 | 7/27 | 38/81 | 34/81 |

**Silent errors: fewer is better.**

| Population | Tool `schema` | Tool `no-schema` | Haiku 5.5 `schema` | Haiku 5.5 `no-schema` |
|---|---|---|---|---|
| `matrix` | 0 | 0 | 6 | 7 |
| `adversarial-model` | 0 | 1 | 102 | 107 |
| `adversarial-tool` | 0 | 0 | 0 | 0 |
| `untranslatable` | 0 | 0 | 11 | 7 |

## Without the schema

- **The tool loses 30 of 232 cells of `matrix`**, +12.9 [8.6, 17.2] for the schema, all loudly. All 30 have a source in Dapper or MyBatis, 15 each. Neither states a primary key; without one the tool generates no entity, or refuses a query that returns whole rows.
- **Haiku 5.5 loses nothing measurable:** -0.3 [-2.3, 1.9] in `matrix`, -3.6 [-14.6, 5.2] in `adversarial-model`. Fable 5.2 shows the same in [`2026-12-26-subscription-no-schema`](../2026-12-26-subscription-no-schema/findings.md).

## Where Haiku 5.5 fails

- **NHibernate, on formal grounds.** 80 of its 102 wrong attempts in `matrix` have that target, a sixth of the cells. 66 of them have one cause: a class with a composite key that does not override `Equals`, which NHibernate refuses. The other five targets together have 22 wrong attempts of 1 152.
- **The same holds for real projects:** 22 of the 23 wrong attempts of `external` are into NHibernate. The verdicts of the run hold no reason for a refusal of an input without items; a later judging of the same replies gives one:

| Attempts | Reason |
|---|---|
| 8 | a composite-key class without `Equals` |
| 5 | an attribute the mapping's XML schema does not know |
| 6 | the name of a type NHibernate does not know, five times `AnsiStringFixedLength` |
| 2 | a method that is not `virtual` in a class with a proxy |
| 1 | a query that does not compile |

- **In `adversarial-model` most wrong items are silent**, 102 of 176 in `schema`. These errors no framework reports.

## What "correct" hides in `external`

No input of `external` had items in this version, so correct means that the framework accepts what was delivered. Judged later over tables with rows ([`analyses/2026-12-28-content`](../../analyses/2026-12-28-content/findings.md)), 60 of 114 correct attempts of Haiku 5.5 over five of the projects have every query right; the 17 more that lack queries are not judged.

- **Haiku 5.5 leaves out a part of the largest project.** 13 of its 157 correct attempts, all over `cofoundry-EFCore`, deliver 10 to 38 queries where most replies deliver 45. All 13 say so in their report.
- **The tool does it too.** In `schema` it delivers 7 of 14 queries of `jpetstore-MyBatis` into EF Core, and into Hibernate, EclipseLink and NHibernate no class `Account`, whose key it does not find; its records name the class. In `no-schema` it delivers no class and 4 of 38 queries of `chinook-Dapper` into Hibernate, EclipseLink and NHibernate. Its 30/30 holds all of these. With the items `jpetstore-MyBatis` has since version 2, the 7 missing queries count as not delivered ([`2026-12-24-subscription-external`](../2026-12-24-subscription-external/findings.md)).

## The tool's replies as received

**Nothing the tool 2.5.0 delivers for `matrix` or `external` in `schema` compiles as received.** Its artifacts lack imports and `using` directives, which the normalization of the envelope adds. All numbers above are after normalization. Haiku 5.5 needs it in 3 of 1 764 attempts. The tool 2.5.1 of the later runs writes them, and its results are the same with and without normalization.

## Time and cost

**Fewer is better.** Haiku 5.5 took 31.5 hours of requests and 24 USD at the list price for 1 764 attempts, 1.4 cents each; the tool takes seconds. A cell of three attempts costs 2 cents in `matrix` and 22 in `external`.

## Limits

One model, a small one. The prompts of `matrix` and `external` said more than they should. The items with other rows were read under an earlier, looser rubric, by two agents and by no person, so the counts of silent errors are not comparable with the runs of version 2: under the later rubric some flagged errors would be silent.

A correct attempt need not deliver every class and query of its input: [`analyses/2026-12-28-delivered`](../../analyses/2026-12-28-delivered/findings.md) counts them.

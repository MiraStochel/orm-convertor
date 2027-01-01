# Findings: Claude Haiku 5.5 and the tool over the open-source excerpts, with and without the schema

ORMorpher `2.5.1` and Claude Haiku 5.5 translated `external` whole, the 30 pairs of an excerpt of an open-source project and a target, in `schema` and in `no-schema`. The model ran over `api-batch`, three attempts a cell; the tool once. It is the external run of METHODOLOGY 12 for one model. Only `jpetstore-MyBatis` has items, 13 for each of its five targets; for the other 25 pairs correct means that the framework accepts the mapping.

**The model and the tool have the same share of correct attempts, five of six, and fail on different cells: the tool on the five of `jpetstore-MyBatis`, the only ones whose rows are compared, and the model on mappings NHibernate refuses and on the largest excerpt, whose replies are cut at the output cap. Without the schema neither share changes, but three of the tool's correct attempts then lack classes or queries of the source.**

## Correctness

**More is better.** Correct attempts.

| | Tool `schema` | Tool `no-schema` | Haiku 5.5 `schema` | Haiku 5.5 `no-schema` |
|---|---|---|---|---|
| `external`, 30 pairs | 25/30 | 25/30 | 75/90 | 77/90 |
| the 25 pairs without items | 25/25 | 25/25 | 64/75 | 65/75 |
| `jpetstore-MyBatis`, 5 pairs | 0/5 | 0/5 | 11/15 | 12/15 |

By attempt number the model has 24, 26 and 25 of 30 in `schema` and 24, 27 and 26 in `no-schema`. In each variant 21 pairs are right every time, 8 some of the time and 1 never, `cofoundry-EFCore` into NHibernate. The interval of its share over the six inputs is 70 to 96 % in `schema` and 74 to 94 % in `no-schema`.

The pairs without items, by target, correct attempts of the model:

| Target | `schema` | `no-schema` |
|---|---|---|
| Dapper | 11/12 | 12/12 |
| EF Core | 9/9 | 9/9 |
| MyBatis | 15/15 | 15/15 |
| Hibernate | 10/12 | 10/12 |
| EclipseLink | 10/12 | 10/12 |
| NHibernate | 9/15 | 9/15 |

- **Six of the model's 15 attempts into NHibernate fail in each variant,** nearly all refused by the framework: a composite-key class without `Equals`, an attribute its mapping schema does not have, a class it cannot proxy, a type it cannot determine.
- **The wrong attempts into Hibernate and EclipseLink are cut replies, all but one.** `cofoundry-EFCore`, the largest excerpt, stopped at the output cap of 128 000 tokens in 12 of its 18 attempts into Hibernate, EclipseLink and NHibernate; 9 of the 12 do not compile or map, and 3 are whole enough to be accepted.
- **The tool has every pair without items, in both variants.**
- **Correct is not complete** (`summary.md`, *Correct and complete*; METHODOLOGY 6.6): of the tool's 25 correct attempts all are complete with the schema and 22 without it; of the model's 75 and 77, 68 and 72 are. More is better.

## `jpetstore-MyBatis`: the rows

Each cell holds correct items, then items with other rows, then items that did not run or were not delivered. More correct is better.

| 13 items a target, 5 targets | Tool, each variant | Haiku 5.5 `schema` | Haiku 5.5 `no-schema` |
|---|---|---|---|
| Attempts | 5 | 15 | 15 |
| Items | 44, 14, 7 of 65 | 154, 2, 39 of 195 | 167, 2, 26 of 195 |
| Silent errors (fewer is better) | 0 | 0 | 2 |

- **The tool is wrong in every target, on the same queries, and says so.** Its 14 items with other rows are flagged: the records name the result type it dropped for the two queries of the account, in four targets, and the columns it did not nest for two queries of the item, in three. The seven items not delivered are seven queries into EF Core.
- **The model is right in 23 of 30 attempts.** Five of its seven wrong attempts are refused whole, four of them by NHibernate: 65 rejected items. The other two have two items with other rows each, flagged into Dapper and silent into EclipseLink.
- **Two silent errors in 390 items:** `favouriteCategoryId` comes back empty in one attempt into EclipseLink without the schema, where the report calls the join column it wrote a placeholder that is never used.

## Beside the run of protocol 1

[`2026-12-17-headline`](../2026-12-17-headline/findings.md) has the same model over `external` in both variants, over `api`, when no input of `external` had items: 77 and 80 of 90 correct attempts, 22 of the 23 wrong ones into NHibernate, and the tool at `2.5.0` with 30 of 30. Here the model has 75 and 77 of 90, and the tool's five wrong cells are those that since got items.

## Cost

**Fewer is better.** At the batch list price, half of the standard one; a batch has no time of a request (METHODOLOGY 5.5).

| | Attempts | Input tokens | Output tokens | USD, batch list price | USD an attempt |
|---|---|---|---|---|---|
| `schema` | 90 | 3.97 million | 6.11 million | **3.68** | 0.041 |
| `no-schema` | 90 | 3.49 million | 6.07 million | **1.69** | 0.019 |

- **The schema doubles the bill by crossing a tier of the price list.** The ledger prices a request of more than 100 000 input tokens whole at the higher prices of the model: 15 requests of `schema`, 2.44 of its 3.68 USD, and none of `no-schema`. At the base prices the two variants cost the same. The Console showed 12.34 USD for the model, the ledgers of this run and of the two others of the day together, so the vendor bills these requests as the ledger prices them.
- **An attempt costs ten times one over `matrix`,** 4 cents against 0.4: the excerpts are whole projects.
- The 180 requests went in two batches, the first of 18 attempts, and ended within twelve minutes.

## Limits

- **One model,** where METHODOLOGY 12 gives the external run three.
- **Six inputs, one with items.** For 25 of the 30 pairs correct means accepted by the framework, and no row is compared; the intervals are over the six inputs, and for the items they rest on one input.
- The excerpts are cut to what the tool reads (`inputs/README.md`), so the tool's 25 of 25 is over code chosen to be in its subset.
- The output cap of 128 000 tokens decides 9 wrong attempts of one input.
- No rehearsal (`deviations` of `run.json`).
- The 32 items with other rows were read by two agents running Claude Opus 5.6, with the same readings, and by no person.

# Findings: the tool first, a model where the tool is not enough

ORMorpher `2.5.1` translated the 152 cells of `external`, `adversarial-model`, `adversarial-tool`, `untranslatable` and `benchmark` (quota 5) in `schema`. Claude Fable 5.2 through Claude Code then got the 24 cells in which a user of the tool sees that its translation is not complete, with that translation and the tool's records (`after-tool`, METHODOLOGY 4.7). The other 128 cells keep the translation of the tool.

"Fable 5.2 alone" are its attempts of `schema` over the same 152 cells, one a cell, in [`2026-12-23-subscription`](../2026-12-23-subscription), [`2026-12-24-subscription-external`](../2026-12-24-subscription-external) and [`2026-12-24-subscription-benchmark`](../2026-12-24-subscription-benchmark): byte-identical prompts of `schema`, the same version of the client and the same judges.

**Together they translate every item whose input holds enough to be translated, 308 of 308, with no silent error, for a sixth of the cost of the model alone.**

## Correctness

Correct is better when more, a silent error is worse than any other: other rows, and nothing said.

| Population | Items | Tool: correct, silent | Fable 5.2 alone: correct, silent | Together: correct, silent |
|---|---|---|---|---|
| `adversarial-model` | 111 | 107, 0 | 85, 23 | **111, 0** |
| `adversarial-tool` | 42 | 4, 0 | 42, 0 | **42, 0** |
| `external` | 65 | 44, 0 | 65, 0 | **65, 0** |
| `benchmark` | 90 | 87, 0 | 87, 0 | **90, 0** |
| these four | 308 | 242, 0 | 279, 23 | **308, 0** |
| `untranslatable` | 27 | 10, 0 | 11, 0 | **11, 0** |

| Correct attempts (more is better) | Tool | Fable 5.2 alone | Together |
|---|---|---|---|
| `adversarial-model` | 18/19 | 11/19 | **19/19** |
| `adversarial-tool` | 1/9 | 9/9 | **9/9** |
| `external` | 25/30 | 28/30 | **30/30** |
| `benchmark` | 87/90 | 87/90 | **90/90** |
| these four | 131/148 | 135/148 | **148/148** |
| `untranslatable` | 0/4 | 0/4 | 0/4 |

- **The gain over the model alone is established for `adversarial-model` only:** +23.4 pp of the items [11.1, 34.2] and +42.1 pp of the attempts [21.1, 63.2], 95 % bootstrap intervals over inputs. For `benchmark` it is +3.3 pp [0.0, 7.5]; in the other populations the model alone has every item.
- **The computed upper bound is reached.** [`analyses/2026-12-27-tool-and-model`](../../analyses/2026-12-27-tool-and-model/findings.md) picked each item by the verdict of the judge. Here the cells are picked by what a user sees, and the model works on the translation of the tool.

## Where the gain comes from

- **The model is not asked where it would be wrong.** Of the 29 items Fable 5.2 alone gets wrong in the four populations, 25 lie in cells it never got: the tool translates them.
- **The record of the tool tells the model what it does not know.** The other four are the arithmetic queries of `NHibernate-Dapper-M1`. NHibernate 5.7 types `Quantity * UnitPrice` as a whole number and rounds. Fable 5.2 alone returned the exact decimals and said nothing. The tool refuses the queries with a record that states this fact, and with it all four are correct. This is one attempt: alone the same model has them right in three attempts of four.
- **The tool gains 67 items, and the model broke none.** Of the 83 items wrong in the tool's translation 67 are correct afterwards; the other 16 are in `untranslatable`. Every item that was correct before still is, although the model writes the whole translation again.

## The rule that asks the model

| | Cells |
|---|---|
| Sent to the model | 24 |
| with a wrong item | 21 |
| with every item correct already (1.69 USD) | 3 |
| Kept | 128 |
| with a wrong item (fewer is better) | **0** |

- **Without the records it would miss four cells.** In `jpetstore-MyBatis` into Dapper, EclipseLink, Hibernate and NHibernate every query runs, and 14 items return other rows. Only the records of the tool show it.
- The three requests that gained no item follow a class that was not generated for want of a key, while its queries return the right rows as SQL (`Dapper-Hibernate-MF1`, `-TF1`; the model wrote the class), and a record on a literal `NULL` (`ldbc-ic14-Dapper` into NHibernate).

## `untranslatable`: no more correct, but fewer wrong rows

The inputs lack a fact, so no producer can be wholly correct. A query that refuses to run or is left out is safer than one that returns other rows with a warning, and both are better than a silent error.

| 27 items | Tool | Fable 5.2 alone | Together |
|---|---|---|---|
| Correct | 10 | 11 | 11 |
| Other rows, flagged | 0 | 13 | 10 |
| Refused to run | 4 | 3 | 4 |
| Not delivered | 13 | 0 | 2 |
| Silent error | 0 | 0 | 0 |

A user who takes the answer of the model gets 10 queries with wrong rows that the tool had left out or that had failed. Each is named in the report.

## Time and cost

**Fewer is better.** Sums; the tool costs machine time alone (192 s for the 152 cells).

| | Requests | Hours | Output tokens | USD at the list price |
|---|---|---|---|---|
| Fable 5.2 alone, 152 cells | 152 | 9.97 | 4.10 million | 182.62 |
| Together, 152 cells | 24 | 1.55 | 0.62 million | **29.07** |
| Fable 5.2 alone, the same 24 cells | 24 | 1.91 | 0.75 million | 32.04 |

- **The saving is in the cells not sent.** For a cell that is sent the request costs about a tenth less than a translation from nothing, because the model writes every file again.
- The share of cells that need the model decides the cost, and these populations do not say what it is in a real project: `adversarial-tool` is built to need it, `benchmark` needed it in 4 cells of 90, the one project with executable queries in every cell.

## Limits

- **The rule was written after the results of the tool over these cells were known.** It reads no comparison of rows, but that it misses no wrong item is measured on the cells it was written for.
- One attempt a cell and one model. Over the cells of `adversarial-model`, attempts of Fable 5.2 alone differ by up to four correct cells of 19 (`2026-12-25-subscription-attempts`).
- The attempts of the model alone are four and five days older and were not mixed at random with these.
- 25 of the 30 cells of `external` have no items: correct means there that the framework accepts the translation. Judged later over tables with rows, 18 of these 25 cells, all carried from the tool, have a query that is wrong ([`analyses/2026-12-28-content`](../../analyses/2026-12-28-content/findings.md)).
- The run had no rehearsal. The 36 items with other rows were read by two agents and by no person (`deviations` of `run.json`).

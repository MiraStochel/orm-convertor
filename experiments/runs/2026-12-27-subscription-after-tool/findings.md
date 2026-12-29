# Findings: the tool first, a model where the tool is not enough

ORMorpher `2.5.1` translated the 152 cells of `external`, `adversarial-model`, `adversarial-tool`, `untranslatable` and `benchmark` (quota 5) in `schema`. Claude Fable 5.2 through Claude Code then got the 24 cells in which a user of the tool sees that its translation is not complete, with that translation and the tool's records (`after-tool`, METHODOLOGY 4.7). The other 128 cells keep the translation of the tool. Claude Opus 5.6 through Claude Code joined the run on 2026-12-28 (METHODOLOGY 10.1) and got the same 24 prompts on 2026-12-29.

A model "alone" are its attempts of `schema` over the same 152 cells, one a cell, in [`2026-12-23-subscription`](../2026-12-23-subscription), [`2026-12-24-subscription-external`](../2026-12-24-subscription-external) and [`2026-12-24-subscription-benchmark`](../2026-12-24-subscription-benchmark): byte-identical prompts of `schema`, the same version of the client and the same judges. Those of Fable 5.2 were made on 2026-12-23 and 2026-12-24, those of Opus 5.6 on 2026-12-25.

**The tool and either model together translate every item whose input holds enough to be translated, 308 of 308, with no silent error, for a sixth (Fable 5.2) or a seventh (Opus 5.6) of the cost of the model alone.**

## Correctness

Correct is better when more, a silent error is worse than any other: other rows, and nothing said.

Each cell holds correct items, then silent errors.

| Population | Items | Tool | Fable 5.2 alone | Tool and Fable 5.2 | Opus 5.6 alone | Tool and Opus 5.6 |
|---|---|---|---|---|---|---|
| `adversarial-model` | 111 | 107, 0 | 85, 23 | **111, 0** | 94, 7 | **111, 0** |
| `adversarial-tool` | 42 | 4, 0 | 42, 0 | **42, 0** | 42, 0 | **42, 0** |
| `external` | 65 | 44, 0 | 65, 0 | **65, 0** | 65, 0 | **65, 0** |
| `benchmark` | 90 | 87, 0 | 87, 0 | **90, 0** | 89, 0 | **90, 0** |
| these four | 308 | 242, 0 | 279, 23 | **308, 0** | 290, 7 | **308, 0** |
| `untranslatable` | 27 | 10, 0 | 11, 0 | **11, 0** | 14, 0 | **14, 0** |

| Correct attempts (more is better) | Tool | Fable 5.2 alone | Tool and Fable 5.2 | Opus 5.6 alone | Tool and Opus 5.6 |
|---|---|---|---|---|---|
| `adversarial-model` | 18/19 | 11/19 | **19/19** | 13/19 | **19/19** |
| `adversarial-tool` | 1/9 | 9/9 | **9/9** | 9/9 | **9/9** |
| `external` | 25/30 | 28/30 | **30/30** | 30/30 | **30/30** |
| `benchmark` | 87/90 | 87/90 | **90/90** | 89/90 | **90/90** |
| these four | 131/148 | 135/148 | **148/148** | 141/148 | **148/148** |
| `untranslatable` | 0/4 | 0/4 | 0/4 | 0/4 | 0/4 |

- **The gain over the model alone is established for `adversarial-model` only**, with 95 % bootstrap intervals over inputs. Fable 5.2: +23.4 pp of the items [11.1, 34.2] and +42.1 pp of the attempts [21.1, 63.2]. Opus 5.6: +15.3 pp of the items [5.4, 26.4] and +31.6 pp of the attempts [10.5, 52.6]. For `benchmark` it is +3.3 pp [0.0, 7.5] and +1.1 pp [0.0, 4.0]; in the other populations each model alone has every item.
- **The two models end at the same result.** Outside `untranslatable` every item has the same outcome with either model after the tool.
- **The computed upper bound is reached.** [`analyses/2026-12-27-tool-and-model`](../../analyses/2026-12-27-tool-and-model/findings.md) picked each item by the verdict of the judge. Here the cells are picked by what a user sees, and the model works on the translation of the tool.

## Where the gain comes from

- **The model is not asked where it would be wrong.** Of the 29 items Fable 5.2 alone gets wrong in the four populations, 25 lie in cells it never got: the tool translates them. Of the 18 of Opus 5.6 it is 14.
- **The record of the tool tells the model what it does not know.** The other four are, for both models, the arithmetic queries of `NHibernate-Dapper-M1`. NHibernate 5.7 types `Quantity * UnitPrice` as a whole number and rounds. Alone, Fable 5.2 returned the exact decimals and said nothing, and Opus 5.6 returned other rows with a warning. The tool refuses the queries with a record that states this fact, and with it all four are correct for both. This is one attempt: alone Fable 5.2 has them right in three attempts of four.
- **The tool gains 67 items with Fable 5.2 and 70 with Opus 5.6, and neither model broke one.** Of the 83 items wrong in the tool's translation that many are correct afterwards; the others are in `untranslatable`. Every item that was correct before still is, although the model writes the whole translation again.

## The rule that asks the model

| | Cells |
|---|---|
| Sent to the model | 24 |
| with a wrong item | 21 |
| with every item correct already (1.69 USD of Fable 5.2, 0.60 USD of Opus 5.6) | 3 |
| Kept | 128 |
| with a wrong item (fewer is better) | **0** |

- **Without the records it would miss four cells.** In `jpetstore-MyBatis` into Dapper, EclipseLink, Hibernate and NHibernate every query runs, and 14 items return other rows. Only the records of the tool show it.
- The three requests that gained no item follow a class that was not generated for want of a key, while its queries return the right rows as SQL (`Dapper-Hibernate-MF1`, `-TF1`; the model wrote the class), and a record on a literal `NULL` (`ldbc-ic14-Dapper` into NHibernate).

## `untranslatable`: no more correct, but fewer wrong rows

The inputs lack a fact, so no producer can be wholly correct. A query that refuses to run or is left out is safer than one that returns other rows with a warning, and both are better than a silent error.

| 27 items | Tool | Fable 5.2 alone | Tool and Fable 5.2 | Opus 5.6 alone | Tool and Opus 5.6 |
|---|---|---|---|---|---|
| Correct | 10 | 11 | 11 | 14 | 14 |
| Other rows, flagged | 0 | 13 | 10 | 13 | 10 |
| Refused to run | 4 | 3 | 4 | 0 | 1 |
| Not delivered | 13 | 0 | 2 | 0 | 2 |
| Silent error | 0 | 0 | 0 | 0 | 0 |

- A user who takes the answer of either model gets 10 queries with wrong rows that the tool had left out or that had failed. Each is named in the report.
- The models differ in five items of two inputs. Opus 5.6 has `FindCustomersByName` (two items) and `FindPaymentsOfCustomer` correct where Fable 5.2 flags or fails, and returns flagged rows for `FindPremiumProducts` and `FindCardPayments` where the answer of Fable 5.2 refuses to run.

## Time and cost

**Fewer is better.** Sums; the tool costs machine time alone (192 s for the 152 cells).

| | Requests | Hours | Output tokens | USD at the list price |
|---|---|---|---|---|
| Fable 5.2 alone, 152 cells | 152 | 9.97 | 4.10 million | 182.62 |
| Tool and Fable 5.2, 152 cells | 24 | 1.55 | 0.62 million | **29.07** |
| Fable 5.2 alone, the same 24 cells | 24 | 1.91 | 0.75 million | 32.04 |
| Opus 5.6 alone, 152 cells | 152 | 4.29 | 2.16 million | 51.56 |
| Tool and Opus 5.6, 152 cells | 24 | 0.55 | 0.27 million | **7.51** |
| Opus 5.6 alone, the same 24 cells | 24 | 0.62 | 0.30 million | 7.04 |

- **The saving is in the cells not sent.** For a cell that is sent, the request of Fable 5.2 costs about a tenth less than a translation from nothing and that of Opus 5.6 about 7 % more: the prompt holds the translation of the tool as well, and the model writes every file again.
- The share of cells that need the model decides the cost, and these populations do not say what it is in a real project: `adversarial-tool` is built to need it, `benchmark` needed it in 4 cells of 90, the one project with executable queries in every cell.

## Limits

- **The rule was written after the results of the tool over these cells were known.** It reads no comparison of rows, but that it misses no wrong item is measured on the cells it was written for.
- One attempt a cell of each model. Over the cells of `adversarial-model`, attempts of Fable 5.2 alone differ by up to four correct cells of 19 and those of Opus 5.6 by up to three (`2026-12-25-subscription-attempts`).
- The attempts of a model alone are four and five days older and were not mixed at random with these.
- Opus 5.6 was added after the results of Fable 5.2 in this run were known.
- 25 of the 30 cells of `external` have no items: correct means there that the framework accepts the translation. Judged later over tables with rows, 18 of these 25 cells, all carried from the tool, have a query that is wrong ([`analyses/2026-12-28-content`](../../analyses/2026-12-28-content/findings.md)).
- The run had no rehearsal. The 46 items with other rows were read by two agents and by no person; for the 10 of Opus 5.6 the agents ran the model they read (`deviations` of `run.json`).

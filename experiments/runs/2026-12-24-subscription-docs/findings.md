# Findings: passages of the documentation in the prompt

`docs` of this run against `schema` of [`2026-12-23-subscription`](../2026-12-23-subscription/findings.md) over the same 33 pairs of an input and a target, the same producers, one attempt a cell. The differences are those of `exp summary` over the joined rows of the two runs; intervals are 95 % bootstrap intervals over inputs, in percentage points. No cell has the target NHibernate, whose documentation the corpus does not hold.

**The passages bring no measurable gain. They correct some errors and leave the three EclipseLink queries that both models get wrong everywhere.**

## The difference

**More is better.** Correct cells, then correct items.

| Population | Tool 2.5.1 | Fable 5.2 `schema` | Fable 5.2 `docs` | Opus 5.6 `schema` | Opus 5.6 `docs` |
|---|---|---|---|---|---|
| `adversarial-model`, 14 cells, 82 items | 13, 78 | 8, 61 | 9, 67 | 9, 66 | 11, 74 |
| `adversarial-tool`, 8 cells, 37 items | 1, 4 | 8, 37 | 8, 37 | 8, 37 | 8, 37 |
| `external`, 7 cells, 13 items | 6, 9 | 6, 13 | 6, 13 | 7, 13 | 7, 13 |
| `untranslatable`, 27 items | 10 | 11 | 11 | 14 | 12 |

**Silent errors of `adversarial-model`: fewer is better.** Fable 5.2 19 in `schema` and 15 in `docs`, Opus 5.6 7 and 7, the tool 0. The other populations have none.

Items of `adversarial-model`, `docs` minus `schema`: Fable 5.2 +7.3 [-6.1, 21.4], Opus 5.6 +9.8 [-2.5, 25.7]. Both intervals hold zero, and single attempts of one variant differ as much ([`2026-12-25-subscription-attempts`](../2026-12-25-subscription-attempts/findings.md)).

## Where items changed

- **For the better, 9 items of Fable 5.2 and 9 of Opus 5.6.** The integer product of `NHibernate-Dapper-M1` (4 items) comes right for both. Its fact is one of NHibernate, the source, while the passages are those of the target Dapper, so they are not the evident cause.
- **For the worse, 3 items of Fable 5.2:** `NHibernate-EFCore-M1`, where the report states that NHibernate computes `avg` over an integer as a floating-point number. It hands over the type of the argument. The same cell was correct in `schema`. Opus 5.6 loses 1 item of `Dapper-Hibernate-M2` and 2 of `untranslatable`.
- **The `HAVING` of EclipseLink stays wrong in all 6 items of both models.** EclipseLink aggregates the column of the same name of the query's root.
- **The belief that Hibernate repeats an entity per joined row stays too** (4 items of `Hibernate-Dapper-M1`, Fable 5.2).

The errors that remain are mostly about how a framework behaves, often the source framework. The variant retrieves passages on the target only.

## Two models with published weights

DeepSeek V4.1 Flash 1214 and Qwen4-35B-A3B joined the run on 2026-12-30 over `api`, through OpenRouter, each pinned to one host, one attempt a cell; their `schema` over the same 33 pairs is in `2026-12-23-subscription`. Their numbers are pooled with none of those above.

**The passages help the form of a reply, not its facts: more translations run, and as many return other rows without a word.**

Correct cells, then correct items. More is better.

| Population | DeepSeek V4.1 Flash `schema` | DeepSeek V4.1 Flash `docs` | Qwen4 `schema` | Qwen4 `docs` |
|---|---|---|---|---|
| `adversarial-model`, 14 cells, 82 items | 5, 47 | 6, 60 | 1, 19 | 3, 24 |
| `adversarial-tool`, 8 cells, 37 items | 6, 35 | 6, 33 | 3, 8 | 2, 15 |
| `external`, 7 cells, 13 items | 6, 7 | 5, 0 | 5, 0 | 6, 0 |
| `untranslatable`, 27 items | 12 | 11 | 3 | 8 |

Items of `adversarial-model` that do not run, then silent errors. Fewer is better for both.

| Variant | DeepSeek V4.1 Flash | Qwen4 |
|---|---|---|
| `schema` | 14, 21 | 44, 17 |
| `docs` | 1, 21 | 40, 18 |

- Items of `adversarial-model`, `docs` minus `schema`: DeepSeek V4.1 Flash +15.9 [-3.4, 37.2], Qwen4 +6.1 [-15.0, 30.4]. Both intervals hold zero.
- **For DeepSeek V4.1 Flash every item of `adversarial-model` but one runs with the passages, and the 21 silent errors stay.** A check by the judge and a search of the documentation, the variant `tools`, bring the same model to 13 of 19 cells ([`2026-12-30-tools`](../2026-12-30-tools/findings.md)).
- `jpetstore-MyBatis` into Hibernate, the 13 items of `external`, compiles for neither model in `docs`; DeepSeek V4.1 Flash had 7 of them in `schema`.
- One reply of Qwen4 is 393 216 tokens of reasoning, the output cap, and no text.
- The 33 cells cost 0.26 and 0.49 USD at the list price against 0.24 and 0.37 in `schema`.

## Time and cost

**Fewer is better.** Over the 33 cells `docs` costs Fable 5.2 60.7 USD against 59.2 in `schema`, and Opus 5.6 15.6 against 14.5, at the list price, requests made twice left out. The longer prompt costs little beside the output.

## Limits

Five of the six projects of `external` are judged without rows; [`analyses/2026-12-28-content`](../../analyses/2026-12-28-content/findings.md) judges them with rows.

One attempt a cell and 14 hard inputs. What is measured is this retrieval, at most 20 000 characters of passages chosen by the words of the input, not documentation as such; a model that searches by itself is the variant `tools`, measured for the two models with published weights in [`2026-12-30-tools`](../2026-12-30-tools/findings.md). The two runs are a day apart.

The 44 items of the tool and of Claude Fable 5.2 with other rows were read by a person and by two agents running Claude Opus 5.6, with the same readings; the items of the models added later by the two agents alone (`deviations` of `run.json`).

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

## Time and cost

**Fewer is better.** Over the 33 cells `docs` costs Fable 5.2 60.7 USD against 59.2 in `schema`, and Opus 5.6 15.6 against 14.5, at the list price, requests made twice left out. The longer prompt costs little beside the output.

## Limits

Five of the six projects of `external` are judged without rows; [`analyses/2026-12-28-content`](../../analyses/2026-12-28-content/findings.md) judges them with rows.

One attempt a cell and 14 hard inputs. What is measured is this retrieval, at most 20 000 characters of passages chosen by the words of the input, not documentation as such; a model that searches by itself is the variant `tools`, which has no reported run. The two runs are a day apart.

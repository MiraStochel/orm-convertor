# Findings: three attempts of one cell

`adversarial-model` (19 cells, 111 items) and `untranslatable` (4 cells, 27 items) in `schema`, three attempts a cell of Claude Fable 5.2 and Claude Opus 5.6, one of the tool 2.5.1, which returns the same output for the same input. Intervals are 95 % bootstrap intervals over inputs, in percentage points.

**The two models are equal on hard inputs, 39 of 57 attempts each, and behind the tool. One attempt a cell is a coarse measure: the same model over the same prompts has between 11 and 15 correct cells of 19.**

## `adversarial-model`

| | Better is | Tool 2.5.1 | Fable 5.2 | Opus 5.6 |
|---|---|---|---|---|
| Correct attempts | more | 18/19 | 39/57 | 39/57 |
| by attempt number, of 19 | more | 18 | 13, 11, 15 | 11, 14, 14 |
| Cells correct in every attempt | more | 18 | 11 | 10 |
| Cells correct in some attempt | more | 18 | 15 | 16 |
| Correct items | more | 107/111 | 284/333 | 282/333 |
| **Silent errors** | **fewer** | 0 | 40 | 33 |
| Flagged errors | fewer, but better than silent | 0 | 0 | 4 |
| Rejected by the framework | fewer, but better than silent | 0 | 9 | 14 |

Correct attempts: tool minus Fable 5.2 +26.3 [3.5, 49.1], tool minus Opus 5.6 +26.3 [7.0, 45.6], Fable 5.2 minus Opus 5.6 0.0 [-15.8, 15.8].

- **The lead of Opus 5.6 in the single attempt of [`2026-12-23-subscription`](../2026-12-23-subscription/findings.md), 13 cells against 11, does not repeat.** A difference of two or three cells in a run of one attempt says nothing.
- **Most outcomes are stable.** The three attempts agree on whether the cell is right in 15 of 19 cells for Fable 5.2 and in 13 for Opus 5.6. What a model believes about a framework it believes each time.
- **Trying again does not cure the stable errors.** Wrong in all three attempts: for both models `Dapper-EclipseLink-M1` and `Hibernate-EclipseLink-M1`, whose `HAVING` EclipseLink computes over another column; for Fable 5.2 also `Hibernate-EclipseLink-M2` and `Hibernate-NHibernate-M1`; for Opus 5.6 also `Dapper-NHibernate-M1`.
- What a comparison of the three attempts with each other shows a user is analysis 2 of [`2026-12-27-tool-and-model`](../../analyses/2026-12-27-tool-and-model/findings.md).

## `untranslatable`

No attempt can be wholly correct by design; the bad answer is a silent error.

| | Better is | Tool 2.5.1 | Fable 5.2 | Opus 5.6 |
|---|---|---|---|---|
| Silent errors | fewer | 0/27 | 6/81 | 0/81 |
| Flagged errors | - | 0/27 | 31/81 | 43/81 |
| Items with the reference rows | - | 10/27 | 34/81 | 38/81 |

Opus 5.6 names what the input lacks every time. Fable 5.2 gives a guess as a fact in 6 items, which its single attempt of `2026-12-23-subscription` does not show.

## Time and cost

**Fewer is better.** Over the 69 attempts Fable 5.2 costs 95.89 USD at the list price and Opus 5.6 18.76, a fifth, for the same number of correct attempts.

## Limits

19 inputs chosen to be hard for models: the lead of the tool is one on these inputs. The 157 items with other rows were read by two agents running Opus 5.6, one of the measured models, and by no person.

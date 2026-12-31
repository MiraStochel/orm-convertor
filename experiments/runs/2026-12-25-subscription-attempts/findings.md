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

## Two models with published weights

DeepSeek V4.1 Flash 1214 and Qwen4-35B-A3B joined the run on 2026-12-30 over `api`, through OpenRouter, each pinned to one host, three attempts a cell under the same prompts. Their numbers are pooled with none of those above: another channel, another week.

**Three attempts confirm the one of `2026-12-23-subscription`: on hard inputs both are far behind the Claude models, DeepSeek V4.1 Flash by silent errors, Qwen4 by replies that do not run.**

| `adversarial-model` | Better is | DeepSeek V4.1 Flash | Qwen4 |
|---|---|---|---|
| Correct attempts | more | 15/57 | 6/57 |
| by attempt number, of 19 | more | 3, 7, 5 | 1, 2, 3 |
| Cells correct in every attempt | more | 3 | 1 |
| Cells correct in some attempt | more | 8 | 4 |
| Correct items | more | 198/333 | 73/333 |
| **Silent errors** | **fewer** | 77 | 46 |
| Flagged errors | fewer, but better than silent | 0 | 7 |
| Not compiled, rejected or not delivered | fewer, but better than silent | 58 | 207 |

Correct attempts: Fable 5.2 minus DeepSeek V4.1 Flash +42.1 [22.8, 61.4], Opus 5.6 minus DeepSeek V4.1 Flash +42.1 [22.8, 59.6], DeepSeek V4.1 Flash minus Qwen4 +15.8 [3.5, 29.8].

- **DeepSeek V4.1 Flash is wrong without saying so.** 77 of its 135 wrong items return other rows, twice the 40 and 33 of the Claude models, and none of the 77 is named in a report.
- **Qwen4 seldom gets as far as rows.** 30 of its 57 replies do not compile, and 207 of 333 items do not run; of the 126 that run, 46 are silent errors.
- **The outcome of a cell is as stable as with the Claude models.** The three attempts differ in 5 and in 3 of the 19 cells; 11 and 15 cells are wrong every time.

| `untranslatable`, 81 items | Better is | DeepSeek V4.1 Flash | Qwen4 |
|---|---|---|---|
| Silent errors | fewer | 10 | 4 |
| Flagged errors | - | 33 | 14 |
| Items with the reference rows | - | 35 | 15 |
| Not compiled, rejected or not delivered | - | 3 | 48 |

The 69 attempts cost 0.43 and 0.70 USD at the list price, in 2.11 and 2.52 hours of requests.

## Time and cost

**Fewer is better.** Over the 69 attempts Fable 5.2 costs 95.89 USD at the list price and Opus 5.6 18.76, a fifth, for the same number of correct attempts.

## Limits

19 inputs chosen to be hard for models: the lead of the tool is one on these inputs. The 157 items with other rows were read by two agents running Opus 5.6, one of the measured models, and by no person; so were the 191 of the two models with published weights.

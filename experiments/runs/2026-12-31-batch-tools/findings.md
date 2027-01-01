# Findings: Claude Opus 5.6 with a check by the judge and a search of the documentation

ORMorpher `2.5.1` and Claude Opus 5.6 translated the 32 cells of `adversarial-model`, `adversarial-tool` and `untranslatable`, one attempt a cell. The model ran over `api-batch` in three variants: `schema`, one request; `tools` (METHODOLOGY 4.3), where it could call a check of an answer by the judge and a search of the documentation of the target, ten calls an attempt together; and `repair`, one second request after the judging of `schema`. It is the first run of `tools` with a Claude model, and with [`2026-12-31-batch-further`](../2026-12-31-batch-further/findings.md) the first over the vendor's batches.

The same model has `schema`, `repair`, `caution`, its efforts and `after-tool` over these cells through Claude Code, in the subscription runs. They are another channel and other days, and stand here for orientation.

**With the check Opus 5.6 has every item of `adversarial-model` and `adversarial-tool` right, 153 of 153, where its one request leaves 14 items of `adversarial-model` wrong, 9 of them silently. One second request with the feedback of the judge does the same for less. Neither helps over `untranslatable`: no cell is wholly right, but every wrong item there is flagged.**

## Correctness

Correct is better when more. A silent error is worse than any other outcome: other rows, and nothing said.

Each cell holds correct items, then silent errors.

| Population | Items | Tool | Opus 5.6, `schema` | Opus 5.6, `tools` | Opus 5.6, `repair` |
|---|---|---|---|---|---|
| `adversarial-model` | 111 | 107, 0 | 97, 9 | 111, 0 | 111, 0 |
| `adversarial-tool` | 42 | 4, 0 | 42, 0 | 42, 0 | 42, 0 |
| `untranslatable` | 27 | 10, 0 | 14, 0 | 17, 0 | 16, 0 |

| Correct attempts (more is better) | Tool | Opus 5.6, `schema` | Opus 5.6, `tools` | Opus 5.6, `repair` |
|---|---|---|---|---|
| `adversarial-model` | 18/19 | 15/19 | 19/19 | 19/19 |
| `adversarial-tool` | 1/9 | 9/9 | 9/9 | 9/9 |
| `untranslatable` | 0/4 | 0/4 | 0/4 | 0/4 |

- **Over `adversarial-model` the tools add 21 percentage points of correct attempts**, 15 to 19 of 19, with a 95 % interval of the difference over inputs of 5 to 42 points. Four cells are gained and none is lost: `Dapper-EclipseLink-M1`, `Dapper-Hibernate-M1`, `Hibernate-EFCore-M1` and `Hibernate-EclipseLink-M1`.
- **The 14 wrong items of `schema` are 9 silent errors and 5 rejected.** The silent ones are three items in each of `Dapper-EclipseLink-M1`, `Hibernate-EclipseLink-M1` and `Hibernate-EFCore-M1`: the report calls the rewriting equivalent, or states a false fact about the framework.
- **`repair` reaches the same 19 of 19.** Eight first attempts got a second request, the four wrong cells of `adversarial-model` and the four of `untranslatable`; the other 24 are carried.
- **The tool is right where the model errs and the model where the tool errs.** The tool has 18 of the 19 cells of `adversarial-model` and 1 of the 9 of `adversarial-tool`; the model in `schema` 15 and 9.

## The loop

A check tells the model the level its answer reached and, for each item, whether it agrees, fails or returned other rows (METHODOLOGY 4.1). `schema` is the one request of the same run over the same cell.

| | `adversarial-model` | `adversarial-tool` | `untranslatable` |
|---|---|---|---|
| Attempts | 19 | 9 | 4 |
| Requests | 50 | 18 | 28 |
| Calls of `check`, of `search_documentation` | 31, 14 | 9, 1 | 26, 3 |
| Items that agree at the first check | 64 of 111 | 42 of 42 | 12 of 27 |
| Items that agree in `schema` | 97 | 42 | 14 |
| Items that agree in the reply | 111 | 42 | 17 |
| Attempts whose last check had every item agreeing | 19 | 9 | 0 |
| Output tokens of the first request, of `schema` | 113 000, 259 000 | 33 000, 54 000 | 15 000, 32 000 |

- **Every attempt checks its answer, and none answers below level 3.** No first check failed to read, compile or map.
- **With a check at hand the first answer is worse than the only answer.** Over `adversarial-model` the first checked answer has 64 of the 111 items right, against 97 in `schema`, and the first request writes less than half the output tokens. The whole attempt of `tools` writes as many as `schema`, 264 000 against 259 000.
- **One or two checks are enough where the answer exists.** Of the 19 attempts of `adversarial-model`, 9 have every item right at the first check, 8 at the second and 2 at the third. Every attempt whose last check had every item agreeing is correct.
- **The search is used little:** 18 calls in 32 attempts, against 66 checks. NHibernate has no corpus.

## `untranslatable`: the check stands for the missing fact

The inputs lack a fact, so no producer can be wholly correct. A query that refuses to run or is left out is safer than one that returns other rows with a warning, and both are better than a silent error.

| 27 items | Tool | Opus 5.6, `schema` | Opus 5.6, `tools` | Opus 5.6, `repair` |
|---|---|---|---|---|
| Correct | 10 | 14 | 17 | 16 |
| Other rows, flagged | 0 | 13 | 10 | 11 |
| Refused to run | 4 | 0 | 0 | 0 |
| Not delivered | 13 | 0 | 0 | 0 |
| Silent error (fewer is better) | 0 | 0 | 0 | 0 |

- **The model uses the check as an experiment.** Half of its checks here, 13 of 26, pass a reply without some of the queries, to try a guess of the fact the input does not hold. Two attempts use all ten calls. In three of the four attempts the reply is not the answer of the last check.
- **Three items more are right, and every other is flagged.** Both raters read the report as naming the cause for each of the 10 items with other rows, as for the 13 of `schema` and the 11 after `repair`.
- **The four cells take 1.82 USD, 27 % of the cost of `tools`,** for three items.

## Against the same model through Claude Code

Read from the subscription runs, over the same 19 cells of `adversarial-model`. More correct is better, fewer silent errors are better.

| Opus 5.6 over `adversarial-model` | Attempts | Correct attempts | Correct items | Silent errors |
|---|---|---|---|---|
| `schema`, `api-batch` (this run) | 19 | 15 | 97 of 111 | 9 |
| `schema`, Claude Code, [`2026-12-23-subscription`](../2026-12-23-subscription/findings.md) | 19 | 13 | 94 of 111 | 7 |
| `schema`, Claude Code, three attempts, [`2026-12-25-subscription-attempts`](../2026-12-25-subscription-attempts/findings.md) | 57 | 39 (11, 14, 14) | 282 of 333 | 33 |
| `caution`, Claude Code, three attempts, [`2026-12-27-subscription-caution`](../2026-12-27-subscription-caution/findings.md) | 57 | 44 | 299 of 333 | 18 |
| `repair`, Claude Code, `2026-12-23-subscription` | 19 | 19 | 111 of 111 | 0 |
| `repair`, `api-batch` (this run) | 19 | 19 | 111 of 111 | 0 |
| `tools`, `api-batch` (this run) | 19 | 19 | 111 of 111 | 0 |

- **The channel shows no difference.** One request over the API gives 15 of 19 and 9 silent errors, within what three attempts through Claude Code give (11 to 14 of 19, 11 silent errors an attempt). The four cells wrong here are wrong in two or three of the three attempts there.
- **Only the two ways that show the model a verdict remove the silent errors.** A prompt that asks for doubt halves them; the check and the second request leave none, in both channels.
- **The tool first and the model after it costs less than either.** In [`2026-12-27-subscription-after-tool`](../2026-12-27-subscription-after-tool/findings.md) the tool and Opus 5.6 have the same 153 items of the two populations right with 11 requests to the model, 1.84 USD as their list-price equivalent, against 9.92 USD for `tools` and 7.90 USD for `schema` with `repair` at the standard list price here.

## Cost

**Fewer is better.** Sums over the 32 cells at the batch list price, half of the standard one; a batch has no time of a request (METHODOLOGY 5.5).

| | Requests | Input tokens | Output tokens | USD, batch list price | USD a cell |
|---|---|---|---|---|---|
| `schema` | 32 | 0.17 million | 0.35 million | **3.79** | 0.12 |
| `tools` | 96 | 1.38 million | 0.40 million | **6.78** | 0.21 |
| `repair`, 8 second requests | 8 | 0.10 million | 0.06 million | **0.83** | 0.10 a request |

- **The loop costs 1.8 times `schema`**, three requests an attempt: the input grows eightfold, the output hardly. Without `untranslatable` it is 1.4 times, 4.96 against 3.44 USD.
- **`schema` with `repair` costs 4.62 USD**, two thirds of `tools`, for the same items but one of `untranslatable`.
- The Console showed 10.57 USD for the model, the cost of `schema` and `tools` in the ledger to the cent; the 0.83 USD of `repair` were not in it when it was read.
- The first round took 34 minutes for its ten batches, the checks between them included.

## Limits

- **One attempt a cell.** The spread between attempts is not measured here; three attempts of the same model in `schema` through Claude Code differ by up to 3 of 19 cells. The interval of the difference is over inputs within this run.
- 19, 9 and 4 cells. `adversarial-model` was chosen after trial attempts of Claude models (METHODOLOGY 11), and `external`, `benchmark` and `matrix` are not in the run.
- The check is the judge of the run: it runs the model's answer over the fixture of the input and compares with the reference rows. A user has such a check only where the source can be run over the same data.
- No rehearsal, and the run was frozen with changes in the working tree (`deviations` of `run.json`).
- The 79 items with other rows were read by two agents running Claude Opus 5.6, for 43 of them the model they read, with the same readings, and by no person. A reply of the tool that is the same in three variants was read once.

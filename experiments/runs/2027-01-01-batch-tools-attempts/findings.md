# Findings: Claude Opus 5.6 with a check by the judge, three attempts a cell

ORMorpher `2.5.1` and Claude Opus 5.6 translated the 32 cells of `adversarial-model`, `adversarial-tool` and `untranslatable`. The model ran over `api-batch`, three attempts a cell, in three variants: `schema`, one request; `tools` (METHODOLOGY 4.3), where it could call a check of an answer by the judge and a search of the documentation of the target, ten calls an attempt together; and `repair`, one second request after the judging of `schema`. The run repeats [`2026-12-31-batch-tools`](../2026-12-31-batch-tools/findings.md), which has one attempt a cell, so that the spread between the attempts of a cell is measured.

**With the check every attempt over `adversarial-model` is correct, 57 of 57 and 333 of 333 items, where one request gives 45 of 57, between 13 and 17 of 19 by attempt number, and leaves 23 silent errors. One second request with the feedback of the judge gives the same 57 of 57. Neither gives a correct cell over `untranslatable`, and every wrong item there is flagged.**

## Correctness

Correct is better when more. A silent error is worse than any other outcome: other rows, and nothing said.

Each cell holds correct items, then silent errors. The tool has one attempt a cell, the model three.

| Population | Items of the tool, of the model | Tool | Opus 5.6, `schema` | Opus 5.6, `tools` | Opus 5.6, `repair` |
|---|---|---|---|---|---|
| `adversarial-model` | 111, 333 | 107, 0 | 300, 23 | 333, 0 | 333, 0 |
| `adversarial-tool` | 42, 126 | 4, 0 | 126, 0 | 126, 0 | 126, 0 |
| `untranslatable` | 27, 81 | 10, 0 | 42, 0 | 51, 0 | 47, 0 |

| Correct attempts (more is better) | Tool | Opus 5.6, `schema` | Opus 5.6, `tools` | Opus 5.6, `repair` |
|---|---|---|---|---|
| `adversarial-model` | 18/19 | 45/57 | 57/57 | 57/57 |
| `adversarial-tool` | 1/9 | 27/27 | 27/27 | 27/27 |
| `untranslatable` | 0/4 | 0/12 | 0/12 | 0/12 |

By attempt number over `adversarial-model`, of 19: `schema` 17, 15, 13; `tools` 19, 19, 19; `repair` 19, 19, 19.

- **Over `adversarial-model` the tools add 21 percentage points of correct attempts**, 45 to 57 of 57, with a 95 % interval of the difference over inputs of 9 to 37 points. Twelve attempts are gained and none is lost. The run with one attempt a cell gave the same 21 points, with an interval of 5 to 42.
- **One request is right in 11 of the 19 cells every time, in 6 some of the time and in 2 never.** The two are `Dapper-EclipseLink-M1` and `Hibernate-EclipseLink-M1`. With the check and after `repair` no cell differs between its attempts.
- **The 33 wrong items of `schema` are 23 silent errors, 4 flagged and 6 rejected.** Of the silent ones, 18 are the three items with `HAVING` of the two EclipseLink inputs, in all three attempts: the report calls the rewriting equivalent or says nothing of it. The other 5 are in three attempts whose report gives a false statement about a framework as a fact.
- **`repair` reaches the same 57 of 57.** The 12 wrong attempts of `adversarial-model` and the 12 of `untranslatable` got a second request; the other 72 are carried.
- **The tool is right where the model errs and the model where the tool errs.** The tool has 18 of the 19 cells of `adversarial-model` and 1 of the 9 of `adversarial-tool`; the model in `schema` 45 of 57 attempts and 27 of 27.

## The loop

A check tells the model the level its answer reached and, for each item, whether it agrees, fails or returned other rows (METHODOLOGY 4.1). `schema` is the attempt of the same cell and number.

| | `adversarial-model` | `adversarial-tool` | `untranslatable` |
|---|---|---|---|
| Attempts | 57 | 27 | 12 |
| Requests | 156 | 55 | 68 |
| Calls of `check`, of `search_documentation` | 97, 52 | 28, 8 | 72, 4 |
| Items that agree at the first check | 209 of 333 | 125 of 126 | 34 of 81 |
| Items that agree in `schema` | 300 | 126 | 42 |
| Items that agree in the reply | 333 | 126 | 51 |
| Attempts whose last check had every item agreeing | 56 | 27 | 0 |
| Attempts that used all ten calls | 0 | 0 | 5 |
| Output tokens of the first request, of `schema` | 333 000, 764 000 | 105 000, 166 000 | 47 000, 98 000 |

- **Every attempt checks its answer in its first request.** One first check, of `adversarial-tool`, was below level 3.
- **With a check at hand the first answer is worse than the only answer.** Over `adversarial-model` the first checked answer has 209 of the 333 items right, against 300 in `schema`, and the first request writes 44 % of the output tokens. The whole attempt of `tools` writes as many as `schema`, 794 000 against 764 000.
- **Two checks are enough for 50 of the 57 attempts.** Over `adversarial-model` 28 attempts have every item right at the first check, 22 at the second, 3 at the third, 2 at the fourth and 1 at the fifth. One attempt, of `Hibernate-EclipseLink-M1`, changed its answer after its last check and did not check again; it is correct.
- **The search is used less than the check:** 64 calls in 96 attempts, against 197 checks. NHibernate has no corpus.

## `untranslatable`: the check stands for the missing fact

The inputs lack a fact, so no producer can be wholly correct. A query that refuses to run or is left out is safer than one that returns other rows with a warning, and both are better than a silent error.

| 81 items (the tool 27) | Tool | Opus 5.6, `schema` | Opus 5.6, `tools` | Opus 5.6, `repair` |
|---|---|---|---|---|
| Correct | 10 | 42 | 51 | 47 |
| Other rows, flagged | 0 | 38 | 30 | 34 |
| Refused to run | 4 | 1 | 0 | 0 |
| Not delivered | 13 | 0 | 0 | 0 |
| Silent error (fewer is better) | 0 | 0 | 0 | 0 |

- **The check makes 9 of the 81 items more right,** 11 percentage points with an interval of 0 to 20 over the four inputs; the second request 5.
- **The model uses the check as an experiment.** Of its 68 judged checks here, 24 pass a reply without some of the queries, to try a guess of the fact the input does not hold. Five of the 12 attempts use all ten calls. In 6 the reply is not the answer of the last check.
- **Every item with other rows is flagged,** in all three variants: both raters read the report as naming the cause.
- **The four cells take 4.48 USD, 22 % of the cost of `tools`.**

## Beside one attempt and beside Claude Code

Over the same 19 cells of `adversarial-model`. More correct is better, fewer silent errors are better. The runs through Claude Code are another channel and other days.

| Opus 5.6 over `adversarial-model` | Attempts | Correct attempts | Correct items | Silent errors |
|---|---|---|---|---|
| `schema`, `api-batch` (this run) | 57 | 45 (17, 15, 13) | 300 of 333 | 23 |
| `schema`, `api-batch`, [`2026-12-31-batch-tools`](../2026-12-31-batch-tools/findings.md) | 19 | 15 | 97 of 111 | 9 |
| `schema`, Claude Code, [`2026-12-25-subscription-attempts`](../2026-12-25-subscription-attempts/findings.md) | 57 | 39 (11, 14, 14) | 282 of 333 | 33 |
| `tools`, `api-batch` (this run) | 57 | 57 | 333 of 333 | 0 |
| `tools`, `api-batch`, `2026-12-31-batch-tools` | 19 | 19 | 111 of 111 | 0 |
| `repair`, `api-batch` (this run) | 57 | 57 | 333 of 333 | 0 |
| `repair`, `api-batch`, `2026-12-31-batch-tools` | 19 | 19 | 111 of 111 | 0 |

- **The result of one attempt a cell holds with three:** 76 of 76 attempts of `tools` and 76 of 76 after `repair` are correct over the two runs, and none leaves a silent error.
- **The channel shows no difference in `schema`.** 45 of 57 over the API against 39 of 57 through Claude Code; the interval of this run, 63 to 91 %, holds the 68 % of the other. The same two EclipseLink cells are wrong in every attempt of both, and the other cells wrong here are among those wrong there.
- **One request of this model ranges over 13 to 17 of 19 cells by attempt,** so a difference of that size between two runs of one attempt a cell is not a difference between what they compare.

## Cost

**Fewer is better.** Sums over the three attempts at the batch list price, half of the standard one; a batch has no time of a request (METHODOLOGY 5.5).

| | Attempts | Requests | Input tokens | Output tokens | USD, batch list price | USD an attempt |
|---|---|---|---|---|---|---|
| `schema` | 96 | 96 | 0.51 million | 1.03 million | **11.30** | 0.12 |
| `tools` | 96 | 279 | 3.99 million | 1.20 million | **19.99** | 0.21 |
| `repair`, second requests | 24 | 24 | 0.29 million | 0.20 million | **2.61** | 0.11 |

- **The loop costs 1.8 times `schema`**, 2.9 requests an attempt: the input grows eightfold, the output hardly. Without `untranslatable` it is 1.5 times, 15.51 against 10.21 USD.
- **`schema` with `repair` costs 13.91 USD**, 70 % of `tools`, for the same items of the two adversarial populations and four fewer of `untranslatable`.
- **A correct attempt over `adversarial-model` costs 0.22 USD with the tools,** 0.18 in `schema` and 0.17 in `schema` with `repair`.
- The Console showed 33.90 USD for the model, the cost in the ledger.
- The first round took 62 minutes for its eleven batches, the checks between them included.

## Limits

- 19, 9 and 4 cells. `adversarial-model` was chosen after trial attempts of Claude models (METHODOLOGY 11), and `external`, `benchmark` and `matrix` are not in the run. The intervals are over inputs.
- The check is the judge of the run: it runs the model's answer over the fixture of the input and compares with the reference rows. A user has such a check only where the source can be run over the same data.
- No rehearsal (`deviations` of `run.json`).
- The 165 items with other rows were read by two agents running Claude Opus 5.6, for 129 of them the model they read, with the same readings, and by no person. A reply of the tool that is the same in three variants was read once.

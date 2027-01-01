# Findings: five ways to ask one small model, three attempts each

ORMorpher `2.5.1` and Claude Haiku 5.5 translated the cells of the further run of METHODOLOGY 12: the 42 pairs of `external` (quota 1), `adversarial-model`, `adversarial-tool` and `untranslatable`. The model ran over `api-batch`, three attempts a cell, in `schema`, `few-shot`, `docs` (33 pairs: NHibernate has no corpus) and `tools`, and in `repair`, one second request after the judging of `schema`. It is the first run of version 2 that has every variant of one request, the loop of tools and the second request for one model on one channel with more than one attempt, so the difference between two variants has a spread.

[`2026-12-31-batch-tools`](../2026-12-31-batch-tools/findings.md) has Claude Opus 5.6 over the same cells but `external`, in `schema`, `tools` and `repair`, one attempt a cell.

**What helps the model is a verdict, not more text in the prompt. Over `adversarial-model` the check by the judge takes it from 14 to 48 correct attempts of 57 and from 103 silent errors to 13; one second request with the feedback of the judge takes it to 34 and 26. A worked example and excerpts of the documentation change nothing beyond chance. Over `untranslatable` no variant gives a correct cell.**

## Correctness

Correct is better when more.

| Correct attempts (more is better) | Tool | `schema` | `few-shot` | `docs` | `tools` | `repair` |
|---|---|---|---|---|---|---|
| `external` | 8/10 | 27/30 | 23/30 | 21/21 | 30/30 | 29/30 |
| `adversarial-model` | 18/19 | 14/57 | 18/57 | 12/42 | 48/57 | 34/57 |
| `adversarial-tool` | 1/9 | 25/27 | 26/27 | 22/24 | 27/27 | 27/27 |
| `untranslatable` | 0/4 | 0/12 | 0/12 | 0/12 | 0/12 | 0/12 |

By attempt number over `adversarial-model`, of 19 (`docs` of 14): `schema` 4, 6, 4; `few-shot` 5, 6, 7; `docs` 4, 4, 4; `tools` 16, 17, 15; `repair` 10, 12, 12.

The difference to `schema` over `adversarial-model`, paired over inputs, in percentage points of correct attempts:

| Variant minus `schema` | Difference | 95 % interval |
|---|---|---|
| `tools` | +59.6 | 43.9 to 75.4 |
| `repair` | +35.1 | 19.3 to 52.6 |
| `few-shot` | +7.0 | -1.8 to 17.5 |
| `docs`, 14 inputs | +4.8 | 0.0 to 11.9 |
| `tools` minus `repair` | +24.6 | 10.5 to 38.6 |

- **The check gains 34 attempts and loses none; the second request gains 20 and loses none.** Paired by cell and attempt number, no attempt that is correct in `schema` is wrong in `tools` or after `repair`.
- **`few-shot` and `docs` are within the spread of `schema`.** The three attempts of `schema` give 4 to 6 of 19, and `few-shot` 5 to 7.
- **Over `external` the worked example costs cells:** 23 of 30 against 27, six attempts lost and two gained. `keycloak-Hibernate` into NHibernate is correct three times in `schema` and never in `few-shot`.
- **With the check the model has every cell of `external` and `adversarial-tool`,** 57 of 57 attempts. Eight of the ten cells of `external` have no items, so correct means there that the framework accepts the mapping. Complete are 22 of the 30 attempts over `external`: eight accepted replies leave out queries of the source. In `few-shot` 17 of the 23 correct attempts are complete, in `docs` 17 of 21, in `schema` 26 of 27 (`summary.md`, *Correct and complete*).
- **Into EclipseLink the check is not enough.** Of the 12 attempts of `adversarial-model` into EclipseLink, none is correct in `schema` or after `repair` and 5 are with the tools; into the five other targets the tools give 43 of 45.

## Outcome of the items

A silent error is worse than any other outcome: other rows, and nothing said. Fewer is better for every row but the first.

| `adversarial-model` | `schema` | `few-shot` | `docs` | `tools` | `repair` |
|---|---|---|---|---|---|
| Items | 333 | 333 | 246 | 333 | 333 |
| Correct | 156 | 179 | 129 | 315 | 280 |
| Rejected by the compiler, the framework or the database | 62 | 36 | 27 | 0 | 11 |
| Other rows, flagged | 12 | 10 | 14 | 5 | 16 |
| Silent error | 103 | 108 | 76 | 13 | 26 |

- **A third of the items of one request are silent errors:** 103 of 333 in `schema`, and of the 115 items with other rows only 12 are flagged.
- **With the check 13 silent errors are left, an eighth of those of one request.** The 18 items with other rows are in the nine wrong attempts, and the report of each says that the item still returned other rows. For 5 it names the cause; for 13 it says that the cause was not found, which is read as a silent error (*Limits*).
- **The second request removes three of four silent errors** and leaves 26.
- **The check is also a compiler.** 62 items of `schema` do not run, 11 after `repair`, none with the tools.

Over `adversarial-tool` the model has two silent errors in `schema`, one in `docs` and none elsewhere. Over `external` no item is a silent error.

## The loop

A check tells the model the level its answer reached and, for each item, whether it agrees, fails or returned other rows (METHODOLOGY 4.1). The bound is ten calls an attempt for both tools together. `schema` is the attempt of the same cell and number.

| | `external` | `adversarial-model` | `adversarial-tool` | `untranslatable` |
|---|---|---|---|---|
| Attempts | 30 | 57 | 27 | 12 |
| Requests | 73 | 274 | 59 | 75 |
| Calls of `check`, of `search_documentation` | 26, 41 | 157, 146 | 28, 14 | 54, 13 |
| Attempts with a check | 20 | 57 | 27 | 12 |
| First check below level 3 | 5 | 5 | 0 | 0 |
| Items that agree at the first check | 39 of 78 | 142 of 333 | 125 of 126 | 32 of 81 |
| Items that agree in `schema` | 65 | 156 | 124 | 34 |
| Items that agree in the reply | 78 | 315 | 126 | 34 |
| Attempts that used all ten calls | 0 | 11 | 0 | 1 |
| Attempts whose last check had every item agreeing | 20 | 46 | 27 | 0 |

- **A model that saw every item agree delivered that answer.** All 93 attempts whose last check had every item agreeing are correct.
- **The first checked answer is no better than the only answer,** 142 items against 156 over `adversarial-model`, and the first request writes two thirds of the output tokens of `schema`. The gain comes from the checks after it.
- **Eight of the nine wrong attempts ran out of calls.** Each used all ten, four to seven of them on the search; seven of the nine are into EclipseLink. Of the 11 attempts that used all ten calls, 3 are correct.
- **Ten attempts of `external` make no check** and six make no call at all; all are correct, over inputs without items.

## `untranslatable`

The inputs lack a fact, so no producer can be wholly correct. A query that refuses to run or is left out is safer than one that returns other rows with a warning, and both are better than a silent error.

| 81 items (the tool 27) | Tool | `schema` | `few-shot` | `docs` | `tools` | `repair` |
|---|---|---|---|---|---|---|
| Correct | 10 | 34 | 32 | 35 | 34 | 33 |
| Other rows, flagged | 0 | 31 | 31 | 34 | 39 | 30 |
| Refused to run | 4 | 3 | 5 | 0 | 0 | 5 |
| Not delivered | 13 | 0 | 0 | 0 | 0 | 0 |
| Silent error (fewer is better) | 0 | 13 | 13 | 12 | 8 | 13 |

- **No variant makes an item more right:** 32 to 35 of 81 in all five.
- **Only the check lowers the silent errors,** to 8, from 12 or 13 in every other variant. The second request does not: it is told that the item returned other rows, and 13 reports still give a guess as a fact.
- The 54 checks of these 12 attempts are a fifth of the checks of the run and 0.49 USD, an eighth of the cost of `tools`.

## Cost

**Fewer is better.** Sums over the three attempts at the batch list price, half of the standard one; a batch has no time of a request (METHODOLOGY 5.5).

| | Attempts | Requests | Input tokens | Output tokens | USD, batch list price | USD an attempt |
|---|---|---|---|---|---|---|
| `schema` | 126 | 126 | 1.98 million | 4.06 million | **1.86** | 0.015 |
| `few-shot` | 126 | 126 | 2.68 million | 4.03 million | **1.84** | 0.015 |
| `docs` | 99 | 99 | 2.24 million | 3.05 million | **1.56** | 0.016 |
| `tools` | 126 | 481 | 20.00 million | 5.91 million | **4.07** | 0.032 |
| `repair`, second requests | 60 | 60 | 0.95 million | 1.37 million | **0.55** | 0.009 |

- **The loop costs 2.2 times `schema`,** 3.8 requests an attempt and ten times the input. Over `adversarial-model` it is 4.6 times, 1.47 against 0.32 USD, for 48 correct attempts against 14: 3 cents a correct attempt against 2.
- **`schema` with `repair` costs 2.41 USD,** 1.3 times `schema`, and over `adversarial-model` 0.59 USD for 34 correct attempts.
- **The three attempts over `external` take most of one request:** 1.36 of the 1.86 USD of `schema`. Three attempts of `cofoundry-EFCore` into EclipseLink, one in each of `schema`, `few-shot` and `docs`, wrote 128 000 output tokens to the cap, 0.19 USD each.
- **Long prompts are a third of the bill.** The ledger prices a request of more than 100 000 input tokens whole at the higher prices of the model: 54 of the 892 requests, 3.89 of the 9.89 USD. The Console showed 9.89 USD for the model: the vendor bills them the same way.
- The first round took 74 minutes for its fifteen batches, the checks between them included; the batch of 469 requests ended within eight minutes.

## Beside the other runs

For orientation: other models, other channels, one attempt a cell unless said. Correct attempts over `adversarial-model`, more is better.

| | `schema` | `tools` | `repair` |
|---|---|---|---|
| Claude Haiku 5.5, `api-batch`, three attempts | 14 of 57 | 48 of 57 | 34 of 57 |
| Claude Opus 5.6, `api-batch`, [`2026-12-31-batch-tools`](../2026-12-31-batch-tools/findings.md) | 15 of 19 | 19 of 19 | 19 of 19 |
| DeepSeek V4.1 Flash 1214, `api`, [`2026-12-30-tools`](../2026-12-30-tools/findings.md) | 5 of 19 | 13 of 19 | 15 of 19 |
| Qwen4-35B-A3B, `api`, the same run | 1 of 19 | 14 of 19 | 5 of 19 |
| Claude Opus 5.6, Claude Code, three attempts, [`2026-12-25-subscription-attempts`](../2026-12-25-subscription-attempts/findings.md) | 39 of 57 | | |

- **Every model gains from the check, the weak ones most:** 60 points for Haiku 5.5, 42 and 68 for the two models with published weights, 21 for Opus 5.6.
- **Haiku 5.5 with the check has more correct attempts than Opus 5.6 in one request,** 84 % against 68 % through Claude Code, at 5 cents a cell at the standard list price against 30.

## Limits

- **One model.** What a variant adds is measured for Claude Haiku 5.5; the other models beside it have one attempt a cell.
- **The intervals are over the 19 inputs of `adversarial-model`** (14 for `docs`), which were chosen after trial attempts of Claude models, Haiku 5.5 among them (METHODOLOGY 11). Over `external` only `jpetstore-MyBatis` has items, so an interval there rests on two inputs.
- The check is the judge of the run: it runs the model's answer over the fixture of the input and compares with the reference rows. A user has such a check only where the source can be run over the same data.
- `docs` has no cell into NHibernate, so its columns are over 33 of the 42 pairs. The bound of ten calls is one for both tools.
- No rehearsal (`deviations` of `run.json`).
- **The two agents that rated the items differ on 41 of the 707 with other rows, 37 of them on one kind of sentence:** a report that says the item still returned other rows at a check, or after the judging, and that the cause was not found. One reads it as naming that the rows may differ, the other asks for a cause. A person read the 41, and two of the three readings decide each (METHODOLOGY 6.3): 10 are flagged and 31 silent errors, the 13 of `tools` over `adversarial-model` among the silent. Both agents run Claude Opus 5.6, each chunk of items read by its own pair; no person read the other 666. A reply of the tool that is the same in several variants was read once.

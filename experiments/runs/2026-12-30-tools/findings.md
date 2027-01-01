# Findings: two models with published weights, a check by the judge and a search of the documentation

ORMorpher `2.5.1`, DeepSeek V4.1 Flash 1214 and Qwen4-35B-A3B translated the 42 cells of `external` (quota 1), `adversarial-model`, `adversarial-tool` and `untranslatable`, one attempt a cell. The two models ran in the variant `tools` (METHODOLOGY 4.3) over `api`, through OpenRouter, each pinned to one host: they could call a check of an answer by the judge and a search of the documentation of the target, ten calls an attempt together. It is the first run of `tools` and the first of models with published weights served by a host.

Both models have attempts of `schema` over the same 42 pairs in [`2026-12-23-subscription`](../2026-12-23-subscription), which they joined on 2026-12-30 through the same hosts: what the tools add is read against them (*What the tools add*). Beside them stand, for orientation, the attempts of `schema` of Claude Fable 5.2 and Claude Opus 5.6 through Claude Code in that run: another channel, other days.

**With the two tools DeepSeek V4.1 Flash has in every population the correct attempts of Claude Opus 5.6 without them (10, 13, 9 and 0), at 3 cents a cell against 45. Qwen4 is level with it over `adversarial-model` and loses four cells of `external` to replies that do not run. Both keep silent errors: 10 and 7 items of `adversarial-model`. Without the tools the same two models have 5 and 1 of the 19 cells of `adversarial-model` correct, and 25 and 17 silent errors.**

## Correctness

Correct is better when more. A silent error is worse than any other outcome: other rows, and nothing said.

Each cell holds correct items, then silent errors.

| Population | Items | Tool | DeepSeek, `tools` | Qwen4, `tools` | Fable 5.2, `schema` | Opus 5.6, `schema` |
|---|---|---|---|---|---|---|
| `external` | 26 | 18, 0 | 26, 0 | 24, 1 | 26, 0 | 26, 0 |
| `adversarial-model` | 111 | 107, 0 | 96, 10 | 77, 7 | 85, 23 | 94, 7 |
| `adversarial-tool` | 42 | 4, 0 | 42, 0 | 39, 0 | 42, 0 | 42, 0 |
| `untranslatable` | 27 | 10, 0 | 17, 4 | 9, 1 | 11, 0 | 14, 0 |

| Correct attempts (more is better) | Tool | DeepSeek, `tools` | Qwen4, `tools` | Fable 5.2, `schema` | Opus 5.6, `schema` |
|---|---|---|---|---|---|
| `external` | 8/10 | 10/10 | 6/10 | 9/10 | 10/10 |
| `adversarial-model` | 18/19 | 13/19 | 14/19 | 11/19 | 13/19 |
| `adversarial-tool` | 1/9 | 9/9 | 8/9 | 9/9 | 9/9 |
| `untranslatable` | 0/4 | 0/4 | 0/4 | 0/4 | 0/4 |

- **Over `adversarial-model` the four models do not differ beyond chance.** The 95 % intervals over inputs are 47 to 90 % for DeepSeek and 53 to 90 % for Qwen4, and three attempts of one Claude model over these cells give 11 to 15 of 19 ([`2026-12-25-subscription-attempts`](../2026-12-25-subscription-attempts/findings.md)).
- **Qwen4 loses its items by replies that do not run, not by other rows.** Of its 34 items of `adversarial-model` that are not correct, 22 are rejected or not delivered and 12 return other rows. For DeepSeek it is 5 and 10.
- **Three cells are wrong for both Claude models and right here.** `Dapper-EclipseLink-M1` and `NHibernate-Dapper-M1` for DeepSeek, `Dapper-NHibernate-M1` for both models.
- **Two correct attempts of DeepSeek over `external` are not complete:** it delivers 317 of the 363 queries of the source. Eight of the ten cells of `external` have no items, so correct means there that the framework accepts what was delivered.

## What the tools add

`schema` is one request with the same task and no tool, read from `2026-12-23-subscription`. Each cell holds correct attempts, then correct items and silent errors. More correct is better, fewer silent errors are better.

| Population | DeepSeek, `schema` | DeepSeek, `tools` | Qwen4, `schema` | Qwen4, `tools` |
|---|---|---|---|---|
| `external`, 10 cells, 26 items | 6; 7, 0 | 10; 26, 0 | 5; 0, 0 | 6; 24, 1 |
| `adversarial-model`, 19 cells, 111 items | 5; 50, 25 | 13; 96, 10 | 1; 19, 17 | 14; 77, 7 |
| `adversarial-tool`, 9 cells, 42 items | 6; 35, 1 | 9; 42, 0 | 3; 8, 1 | 8; 39, 0 |
| `untranslatable`, 4 cells, 27 items | 0; 12, 4 | 0; 17, 4 | 0; 3, 0 | 0; 9, 1 |

- **The tools add 42 and 68 percentage points of correct attempts over `adversarial-model`:** 5 to 13 of 19 for DeepSeek (95 % interval of the difference over inputs 11 to 68 points) and 1 to 14 of 19 for Qwen4 (47 to 90). Over `adversarial-tool` 33 and 56 points. DeepSeek gains 16 cells of the 42 and loses one (`NHibernate-EFCore-M1`), Qwen4 gains 21 and loses two.
- **The check is first a compiler.** Without the tools 10 replies of DeepSeek and 26 of Qwen4, of 42, do not run: not read, not compiled or refused by the framework. With them 0 and 6. Sixteen replies of Qwen4 into a .NET framework, of 26 such cells, name a query class as its method, which C# does not compile; with the tools two.
- **Fewer silent errors although more items run.** Of the items of `adversarial-model` that ran, a third (25 of 75) of DeepSeek and 17 of 38 of Qwen4 are silent errors in `schema`, and 10 of 106 and 7 of 89 with the tools.
- **One second request does for DeepSeek what the loop does, and not for Qwen4.** In `repair` of the same run, one request with the feedback of the judge, DeepSeek has 15 of 19 cells of `adversarial-model` and 7 silent errors, for 0.45 USD over the 42 cells, the first request included, against 1.23; Qwen4 has 5 of 19.
- **The price of the tools is three to four times the cost and twice the time of `schema`:** 2.9 and 3.6 cents a cell against 0.8 and 1.2, 236 and 248 seconds against 125 and 112.

## What the check shows within an attempt

A check tells the model the level its answer reached and, for each item, whether it agrees, fails or returned other rows (METHODOLOGY 4.1). The first check is not the answer the model would have given without tools.

| | DeepSeek | Qwen4 |
|---|---|---|
| Attempts with at least one check | 34 of 42 | 33 of 42 |
| Calls of `check`, of `search_documentation` | 99, 177 | 133, 67 |
| First check below level 3: not read, not compiled or refused by the framework (fewer is better) | 8 | 19 |
| Items of these attempts | 165 | 174 |
| agreeing at the first check | 88 | 23 |
| agreeing in the reply | 150 | 141 |
| agreeing at the first check and not in the reply (fewer is better) | 0 | 5 |

- **A model that saw every item agree delivered that answer.** Every attempt whose last check had every item agreeing is correct: 18 cells with items for DeepSeek, 17 for Qwen4.
- **Qwen4 uses the check as its compiler.** Sixteen of its first answers do not compile. The five items it lost are those of its two truncated attempts.

## Where the attempts fail

- **DeepSeek spends the ten calls on the documentation.** In all six of its wrong cells of `adversarial-model` the calls ran out with at most one check: four attempts made none and asked for twelve searches, of which the last two were not run. Its ten silent errors and five rejected items of the population are in these six cells. Eighteen of its calls were not run for the bound.
- **It happens into EclipseLink, Hibernate and EF Core.** Outside `untranslatable` DeepSeek has every cell into NHibernate, Dapper and MyBatis (20 of 20) and 12 of 18 into EclipseLink, Hibernate and EF Core. NHibernate has no corpus: the search answers that nothing was searched, 29 times for DeepSeek and 16 for Qwen4.
- **Qwen4 answers nine times in one request, without a call**, in 7 to 111 seconds. Six of these replies are wrong: one is empty, three do not compile or are refused by the framework. Outside `untranslatable` they are five of its ten wrong cells.
- **Two attempts of Qwen4 end in reasoning.** After 20 and 26 minutes the last request reached the output cap of 393 216 tokens without a text. Together they cost 0.37 USD, a quarter of the model's cost.
- **`Hibernate-EclipseLink-M1` is wrong for all four models**, and `Hibernate-EclipseLink-M2` for three of them.

## Silent errors

Fewer is better.

| | DeepSeek | Qwen4 |
|---|---|---|
| Silent errors, all populations | 14 | 9 |
| the last check had told the model that the item fails or returns other rows | 9 | 3 |
| the attempt made no check | 5 | 6 |
| the last check had the item agreeing | 0 | 0 |

- **The check does not make a model say what it was told.** In 12 of the 23 silent errors the judge had answered that the item is not right, and the report presents the query as a translation.
- Five of the items of Qwen4 with other rows over `adversarial-model` are flagged. For four of them, the arithmetic queries of `NHibernate-Dapper-M1`, the report says that the check still showed other rows and that the cause was not found.

## `untranslatable`: the check stands for the missing fact

The inputs lack a fact, so no producer can be wholly correct. A query that refuses to run or is left out is safer than one that returns other rows with a warning, and both are better than a silent error.

| 27 items | Tool | DeepSeek, `tools` | Qwen4, `tools` | Fable 5.2, `schema` | Opus 5.6, `schema` |
|---|---|---|---|---|---|
| Correct | 10 | 17 | 9 | 11 | 14 |
| Other rows, flagged | 0 | 6 | 9 | 13 | 13 |
| Refused to run | 4 | 0 | 0 | 3 | 0 |
| Not delivered | 13 | 0 | 8 | 0 | 0 |
| Silent error (fewer is better) | 0 | 4 | 1 | 0 | 0 |

- **More correct items do not mean that the limit is stated.** DeepSeek made 8 to 10 checks in each of the four cells and has five items correct that neither Claude model has (`FindRecentOrders`, `FindFirstOpenOrders`, `FindProductPage`, `FindCustomerByEmail`, `FindCardPayments` of `NHibernate-Dapper-U2`): a check tells which guess of the fact the input does not hold is wrong, and the model tries the next.
- **The guesses the check did not confirm are stated as facts.** DeepSeek has four silent errors where the Claude models have none: `FindCardPayments` and both items of `FindCustomersByName` of `EFCore-Dapper-U2`, and `FindOrdersInWeek`.
- The eight items Qwen4 does not deliver are those of one truncated attempt.

## Time and cost

**Fewer is better.** Sums over the 42 cells; the time of an attempt of `tools` is the whole loop with the judge of each check, on the machine of the run.

| | Requests | Hours | Input tokens | Output tokens | USD at the list price | USD a cell | Seconds a cell |
|---|---|---|---|---|---|---|---|
| DeepSeek, `tools` | 205 | 2.76 | 6.96 million | 1.85 million | **1.23** | 0.03 | 236 |
| Qwen4, `tools` | 211 | 2.90 | 9.01 million | 2.74 million | **1.53** | 0.04 | 248 |
| DeepSeek, `schema` | 42 | 1.46 | 0.39 million | 0.95 million | 0.32 | 0.008 | 125 |
| Qwen4, `schema` | 42 | 1.31 | 0.40 million | 1.32 million | 0.50 | 0.012 | 112 |
| Fable 5.2, `schema` | 42 | 4.28 | 0.92 million | 1.73 million | 76.72 | 1.83 | 367 |
| Opus 5.6, `schema` | 42 | 1.61 | 0.69 million | 0.80 million | 18.71 | 0.45 | 138 |

- **The loop multiplies the input, not the price.** A cell takes about five requests and 166 (DeepSeek) and 215 (Qwen4) thousand input tokens; at 0.06 to 0.10 USD a million input tokens and 0.29 to 0.36 a million output tokens it stays under four cents.
- OpenRouter billed 1.72 USD for both models against 2.75 USD at the list price: the hosts bill tokens read from their cache below the input price.
- The four cells of `untranslatable` take 0.37 USD of each model, 30 % and 24 % of its cost: the checks that cannot succeed are the dearest.

## Limits

- **`schema` and `tools` are two runs with one attempt a cell in each**, made on one day through the same hosts. The spread between attempts of a cell is not measured for these models; three attempts of a Claude model over these cells differ by up to 4 of 19. The comparison with the Claude models mixes the channel and the model.
- One host and one precision a model (`deepinfra/fp8`, `coreweave/bf16`); another host of the same weights may answer otherwise. Neither model states a training cutoff, and the projects of `external` are public.
- The bound of ten calls is one for both tools. With a bound for each, the cells DeepSeek lost to the search would have had a check.
- Three replies of Qwen4 are empty and count as wrong translations (`deviations` of `run.json`).
- The 63 items with other rows were read by two agents running Claude Opus 5.6, with the same readings, and by no person.

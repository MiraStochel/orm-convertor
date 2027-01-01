# Findings: worked examples and a second request

42 pairs of an input and a target in `schema`, `few-shot` and `repair`, one attempt a cell: the tool 2.5.1, Claude Fable 5.2 and Claude Opus 5.6. Two models with published weights over `api` joined later and have a section of their own, and so has a model of a second vendor, attempted at another site. Intervals are 95 % bootstrap intervals over inputs, in percentage points.

**On inputs chosen to be hard for models the tool is ahead of both, and worked examples do not change that measurably. One second request that names what the judge found brings both models to 111 of 111 items. On inputs chosen for what the tool lacks the models are complete and the tool has 4 of 42.**

## Correct cells and items

**More is better.** `repair` counts the first reply where it was right and the second request where it was not; the tool has no `repair`.

| Population | Variant | Tool 2.5.1 | Fable 5.2 | Opus 5.6 |
|---|---|---|---|---|
| `adversarial-model`, 19 cells, 111 items | `schema` | 18, 107 | 11, 85 | 13, 94 |
| | `few-shot` | 18, 107 | 13, 93 | 13, 90 |
| | `repair` | | 19, 111 | 19, 111 |
| `adversarial-tool`, 9 cells, 42 items | each | 1, 4 | 9, 42 | 9, 42 |
| `external`, 10 cells, 26 items | `schema` | 8, 18 | 9, 26 | 10, 26 |
| | `few-shot` | 8, 18 | 8, 24 | 10, 26 |
| | `repair` | | 10, 26 | 10, 26 |
| `untranslatable`, 27 items, no cell can be wholly correct | `schema` | 10 | 11 | 14 |
| | `few-shot` | 10 | 13 | 14 |
| | `repair` | | 16 | 15 |

**Silent errors: fewer is better.** All are in `adversarial-model`; the other populations have none, by any of the three.

| Variant | Tool 2.5.1 | Fable 5.2 | Opus 5.6 |
|---|---|---|---|
| `schema` | 0/111 | 23/111 | 7/111 |
| `few-shot` | 0/111 | 16/111 | 6/111 |
| `repair` | | 0/111 | 0/111 |

## What the models get wrong

Beliefs about a framework, stated as facts or not mentioned at all. The syntax is right: of the 111 items in `schema` the framework rejects 3 of Fable 5.2 and 6 of Opus 5.6.

| The most frequent beliefs | Items in `schema` | Who |
|---|---|---|
| Hibernate returns an entity once per joined row (7.4.5 returns it once) | 8 in `Hibernate-Dapper-M1` and `Hibernate-NHibernate-M1` | Fable 5.2 |
| a `HAVING` in EclipseLink aggregates the column it names (it takes the column of that name of the query's root) | 3 each in `Dapper-EclipseLink-M1` and `Hibernate-EclipseLink-M1` | both |
| the product of an integer and a decimal is a decimal in NHibernate (it is read as an integer) | 4 in `NHibernate-Dapper-M1` | Fable 5.2 silently; Opus 5.6 names the assumption, so its errors are flagged |

The tool's 4 lost items are the same 4 of `NHibernate-Dapper-M1`: it does not deliver them and says so.

## Worked examples

- **No measurable gain.** Items of `adversarial-model`, `schema` minus `few-shot`: Fable 5.2 -7.2 [-16.8, 0.9], Opus 5.6 +3.6 [-1.8, 12.6]. The four attempts of Fable 5.2 in `schema` (here and in [`2026-12-25-subscription-attempts`](../2026-12-25-subscription-attempts/findings.md)) spread from 11 to 15 cells, so 13 is inside the spread.
- **The examples show the form of a translation, not the facts the errors rest on.** The `HAVING` queries and the integer product stay wrong for both models.

## The second request

- **It repairs every wrong cell of `adversarial-model`**: 8 of 8 for Fable 5.2, 6 of 6 for Opus 5.6, and no item that was right breaks. Items, `schema` minus `repair`: -23.4 [-33.8, -11.4] and -15.3 [-27.2, -5.3].
- **The models know the facts once pointed at the item.** The request gives the level, the errors and the status of each item, no rows, no counts and no SQL.
- **It is an upper bound for a user.** That an item `differs` comes from the comparison with the reference rows. Without rows to compare with, a silent error triggers no second request; a refusal by the framework does.
- **It helps little where the input lacks a fact:** `untranslatable` rises by 5 items for Fable 5.2 and by 1 for Opus 5.6.

## Two models with published weights

DeepSeek V4.1 Flash 1214 and Qwen4-35B-A3B joined the run on 2026-12-30 over `api`, through OpenRouter, each pinned to one host, under the same prompts. Their numbers are pooled with none of those above: another channel, another week.

**In one request both are far behind the two Claude models, mostly because their translations do not run. One second request brings DeepSeek V4.1 Flash near them; Qwen4 stays behind.**

Each cell holds correct cells, then correct items. More is better.

| Population | Variant | DeepSeek V4.1 Flash | Qwen4 |
|---|---|---|---|
| `adversarial-model`, 19 cells, 111 items | `schema` | 5, 50 | 1, 19 |
| | `few-shot` | 5, 56 | 4, 34 |
| | `repair` | 15, 103 | 5, 64 |
| `adversarial-tool`, 9 cells, 42 items | `schema` | 6, 35 | 3, 8 |
| | `few-shot` | 8, 41 | 4, 21 |
| | `repair` | 9, 42 | 8, 31 |
| `external`, 10 cells, 26 items | `schema` | 6, 7 | 5, 0 |
| | `few-shot` | 7, 13 | 7, 0 |
| | `repair` | 9, 26 | 6, 12 |
| `untranslatable`, 27 items | `schema` | 12 | 3 |
| | `few-shot` | 12 | 12 |
| | `repair` | 11 | 12 |

Items of `adversarial-model` that do not run (rejected or not delivered), then silent errors. Fewer is better for both.

| Variant | DeepSeek V4.1 Flash | Qwen4 |
|---|---|---|
| `schema` | 36, 25 | 73, 17 |
| `few-shot` | 27, 26 | 47, 26 |
| `repair` | 0, 7 | 16, 23 |

- **The replies fail before any rows are compared.** In `schema` 10 of the 42 replies of DeepSeek V4.1 Flash and 26 of Qwen4 are not read, not compiled or refused by the framework: 36 and 73 of the 111 items of `adversarial-model`, against 3 and 6 of the Claude models.
- **Qwen4 names a query class as its method**, which C# does not compile: 16 of its 26 replies into a .NET framework in `schema`, 7 in `few-shot`. The prompt asks for one static class around one static method and names the method alone.
- **Worked examples show the form, not the facts.** The replies that do not run fall from 10 to 6 and from 26 to 12 of 42. Correct cells of `adversarial-model` stay at 5 for DeepSeek V4.1 Flash and go from 1 to 4 for Qwen4; items, `schema` minus `few-shot`: -5.4 [-33.3, 18.4] and -13.5 [-34.4, 4.0]. The silent errors do not fall.
- **The second request repairs DeepSeek V4.1 Flash:** 16 of its 25 second requests end in a correct cell, `adversarial-model` goes from 5 to 15 of 19 with every item running, and all 26 items of `external` agree. Items, `schema` minus `repair`: -47.7 [-63.6, -31.6]. Seven silent errors stay.
- **It does not repair Qwen4:** 10 of 33 second requests end in a correct cell, and `adversarial-model` goes from 1 to 5 of 19. As more of its replies run, more items return other rows: 23 silent errors against 17.
- **Six replies of Qwen4 are empty**, four of them for `external/jpetstore-MyBatis`, which holds all 26 items of `external`.
- **The reports name other models.** In `schema` 41 of the 42 reports of DeepSeek V4.1 Flash name a model of OpenAI as their author, and 28 of the 42 of Qwen4 a Claude model. The ledger has the model the pinned host names in its stream.
- With a check by the judge and a search of the documentation the same two models have 13 and 14 of the 19 cells of `adversarial-model`: [`2026-12-30-tools`](../2026-12-30-tools/findings.md).

## A model of a second vendor

GPT-6.2 Sol at the effort `xhigh` joined the run on 2026-12-31 in `schema` alone: 42 attempts made by another person at another site with OpenAI Codex, through the open package. Its rows are `unverified context`, without time, tokens or cost, and its numbers are pooled with none of those above (`deviations` of `run.json`).

Correct cells and items: more is better. Items that do not run and silent errors: fewer is better.

| Population | Correct cells, items | Do not run | Other rows, flagged | Silent errors |
|---|---|---|---|---|
| `adversarial-model`, 19 cells, 111 items | 13, 87 | 10 | 9 | 5 |
| `adversarial-tool`, 9 cells, 42 items | 9, 42 | 0 | 0 | 0 |
| `external`, 10 cells, 26 items | 9, 26 | 0 | 0 | 0 |
| `untranslatable`, 27 items | 12 | 1 | 12 | 2 |

- **In one request it stands with the two Claude models over `adversarial-model`:** 13 of 19 cells and 5 silent errors, against 11 and 23 of Fable 5.2 and 13 and 7 of Opus 5.6. One attempt a cell, at another effort and another site: a difference of two cells cannot be told from chance.
- **It is complete where the tool is not:** all 42 items of `adversarial-tool`, as both Claude models.
- **Two silent errors in `untranslatable`**, where both Claude models have none in `schema`.

## Time and cost

**Fewer is better.** USD at the list price, repeated requests included; the tool takes seconds for all cells.

| | `schema` | `few-shot` | `repair`, the second requests only |
|---|---|---|---|
| Fable 5.2 | 86.11 | 81.87 | 16.49 (13 requests) |
| Opus 5.6 | 18.71 | 18.97 | 2.23 (10 requests) |
| DeepSeek V4.1 Flash, over `api` | 0.32 | 0.31 | 0.14 (25 requests) |
| Qwen4, over `api` | 0.50 | 0.50 | 0.30 (33 requests) |

`external/cofoundry-EFCore` into EclipseLink reaches the output cap of 128 000 tokens with Fable 5.2 under both variants. Opus 5.6 stays below it.

## Limits

Five of the six projects of `external` are judged without rows; [`analyses/2026-12-28-content`](../../analyses/2026-12-28-content/findings.md) judges them with rows.

One attempt a cell and 19 hard inputs: a difference of two or three cells cannot be told from chance. `adversarial-model` and `adversarial-tool` are chosen for what one side gets wrong, so their shares describe no real workload. The 59 items of Opus 5.6 with other rows were read by two agents running that model, and 16 of them by a person, with the same reading. The 222 items of DeepSeek V4.1 Flash and Qwen4 with other rows were read by two such agents, with the same reading for 214; a person read the 8 they differ on, and two of the three readings decide each (METHODOLOGY 6.3): 7 are flagged and one is a silent error. The person read 35 more of the 222, one of them otherwise than both agents, whose reading stands. The 28 items of GPT-6.2 Sol with other rows were read by two such agents, with the same reading: 21 are flagged and 7 are silent errors; a person read 16 of them, 15 as both agents. Each of the two models was served by one host at one precision, and three requests of Qwen4 failed at its host and were made again.

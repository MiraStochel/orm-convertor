# Findings: worked examples and a second request

42 pairs of an input and a target in `schema`, `few-shot` and `repair`, one attempt a cell: the tool 2.5.1, Claude Fable 5.2 and Claude Opus 5.6. Intervals are 95 % bootstrap intervals over inputs, in percentage points.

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

**Silent errors: fewer is better.** All are in `adversarial-model`; the other populations have none, by any producer.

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

## Time and cost

**Fewer is better.** USD at the list price, repeated requests included; the tool takes seconds for all cells.

| | `schema` | `few-shot` | `repair`, the second requests only |
|---|---|---|---|
| Fable 5.2 | 86.11 | 81.87 | 16.49 (13 requests) |
| Opus 5.6 | 18.71 | 18.97 | 2.23 (10 requests) |

`external/cofoundry-EFCore` into EclipseLink reaches the output cap of 128 000 tokens with Fable 5.2 under both variants. Opus 5.6 stays below it.

## Limits

Five of the six projects of `external` are judged without rows; [`analyses/2026-12-28-content`](../../analyses/2026-12-28-content/findings.md) judges them with rows.

One attempt a cell and 19 hard inputs: a difference of two or three cells cannot be told from chance. `adversarial-model` and `adversarial-tool` are chosen for what one side gets wrong, so their shares describe no real workload. The 59 items of Opus 5.6 with other rows were read by two agents running that model and by no person.

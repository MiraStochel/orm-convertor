# Findings: the reasoning effort of Claude Opus 5.6

`low`, `medium` and `max`, three attempts a cell, against the same model at `high` over the same 23 cells and byte-identical prompts in [`2026-12-25-subscription-attempts`](../2026-12-25-subscription-attempts). Intervals are 95 % bootstrap intervals over inputs.

**From `low` to `high` more effort buys no measurable correctness. `max` removes the silent errors outside three EclipseLink queries, but costs six times as much as `high` and loses one reply in ten to the output cap, so it has no more correct attempts than `low`.**

## `adversarial-model`: 19 cells, 111 items, three attempts

| | Better is | `low` | `medium` | `high` | `max` |
|---|---|---|---|---|---|
| Correct attempts, of 57 | more | 40 | 36 | 39 | 40 |
| by attempt number, of 19 | more | 14, 14, 12 | 14, 10, 12 | 11, 14, 14 | 13, 14, 13 |
| Cells correct in some attempt, of 19 | more | 15 | 15 | 16 | 17 |
| Cells correct in every attempt, of 19 | more | 11 | 9 | 10 | 10 |
| Correct items, of 333 | more | 292 | 276 | 282 | 260 |
| **Silent errors** | **fewer** | 36 | 33 | 33 | 10 |
| Flagged errors | fewer, but better than silent | 1 | 9 | 4 | 9 |
| Rejected by the framework | fewer, but better than silent | 4 | 15 | 14 | 11 |
| Not delivered (reply cut) | fewer | 0 | 0 | 0 | 43 |

- **`low`, `medium` and `high` cannot be told apart.** Against `high`, correct attempts differ by +1.8 pp [-10.5, 14.0] at `low` and -5.3 pp [-17.5, 5.3] at `medium`, silent errors by +0.9 pp [-5.1, 8.0] and 0.0 pp [-5.1, 5.0]. The spread between the attempts of one setting is as large.
- **Effort helps where a rule of a framework has to be recalled.** The four arithmetic items of `NHibernate-Dapper-M1` rest on NHibernate reading the product of an integer and a decimal as an integer: correct in 0 of 3 attempts at `low` and at `medium`, 2 of 3 at `high`, 2 of 2 delivered at `max`.
- **A cell can also come out right by a habit.** `Dapper-Hibernate-M1` is correct in 3 of 3 attempts at `low` and in 1 of 3 at `medium` and at `high`. Its trap is a field with the name of an entity, which Hibernate then takes for the entity in a join. All three replies at `low` write the field in lower case and never meet the trap; those of `medium` and `high` that keep the name of the source are rejected. At `max` one reply that keeps the name qualifies the entity, as the rule asks.

### What `max` changes

- **Fewer silent errors, and not only because replies are missing.** With the cut replies and the three EclipseLink queries left out, `max` has 1 silent error in 268 items and `high` 15 in 315: -4.4 pp [-8.4, -0.9]. Of the drop from 33 to 10, 9 are items of cut replies.
- **The three EclipseLink queries stay wrong at every effort.** `findProductsWithCheapLines`, `findPremiumOrders` and `findProductsWithVaryingPrices`, from Dapper and from Hibernate, are silent errors in every attempt that delivered them, 63 of 63 over the four efforts. EclipseLink computes the aggregate of a `HAVING` over the column of the same name of the query's root, and no report mentions it. More reasoning did not bring the fact up.
- **Seven replies of 69 are cut at the output cap of 128 000 tokens**, the maximum of the model, all in `adversarial-model` and five of them into EclipseLink. Five hold no text at all: the whole cap went into reasoning. One ends in its third file. One lacks only the end of its report and is correct.
- Of the 50 attempts that ended by themselves 39 are correct. That share is no estimate of `max` without a cap: the five cut cells are among those in which every other effort has a wrong attempt.

## `untranslatable`: 4 cells, 27 items, three attempts

No attempt can be wholly correct by design; the bad answer is a silent error.

| | Better is | `low` | `medium` | `high` | `max` |
|---|---|---|---|---|---|
| Silent errors, of 81 | fewer | 1 | 0 | 0 | 1 |
| Flagged errors | - | 38 | 42 | 43 | 36 |
| Refused to run | - | 0 | 1 | 0 | 0 |
| Items with the reference rows | - | 42 | 38 | 38 | 44 |

Every effort names what the input lacks. Both silent errors are `FindCardPayments` of `EFCore-Dapper-U2`, where the report gives the default discriminator value as a fact.

## Time and cost

**Fewer is better.** Over the 69 attempts of an effort, cut ones included:

| | `low` | `medium` | `high` | `max` |
|---|---|---|---|---|
| Hours of requests | 1.32 | 1.40 | 1.82 | 11.17 |
| Median seconds an attempt | 64 | 69 | 91 | 509 |
| Output tokens an attempt, thousands | 9.1 | 9.7 | 12.4 | 80.3 |
| of them reasoning | 51 % | 53 % | 62 % | 94 % |
| USD at the list price | 14.21 | 15.04 | 18.76 | 114.85 |
| USD a correct attempt of `adversarial-model` | 0.31 | 0.37 | 0.42 | 2.61 |

The seven cut attempts take 3.0 hours and 32 USD of `max`; their seconds and tokens include the requests by which the client asks the model to go on.

[`2026-12-27-subscription-caution`](../2026-12-27-subscription-caution/findings.md) reaches the same drop of the silent errors outside the three queries at `high` with another prompt, for 21 USD and without a cut reply.

## Limits

- One model, 19 inputs chosen to be hard, three attempts: only large differences can be seen, and "no measurable difference" is not "no difference". Several comparisons are read from one set of inputs.
- The attempts at `high` are two days older.
- The items with other rows were read by two agents that run the measured model, and by no person. Their equal readings show that the rubric is applied consistently, not that it is applied rightly (`deviations` of `run.json`).

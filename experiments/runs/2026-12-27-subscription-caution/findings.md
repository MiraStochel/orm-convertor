# Findings: a prompt that asks for doubt

Claude Opus 5.6 at effort `high` with the prompt `caution-1`, against the same model, effort and 23 cells with the prompt of `schema` in [`2026-12-25-subscription-attempts`](../2026-12-25-subscription-attempts), three attempts a cell each. The tool gets the same request under both and gives the same results. Intervals are 95 % bootstrap intervals over inputs.

**The section removes every silent error but those of one belief the model never doubts, and most of the gain is correct rows, not warnings. The price is a warning on half of the correct items and about 15 % more time and cost.**

## `adversarial-model`: 19 cells, 111 items, three attempts

| | Better is | `schema` | `caution` | Difference |
|---|---|---|---|---|
| Correct attempts, of 57 | more | 39 | 44 | +8.8 pp [0.0, 17.5] |
| by attempt number, of 19 | more | 11, 14, 14 | 12, 17, 15 | |
| Correct items, of 333 | more | 282 | 299 | +5.1 pp [1.0, 9.8] |
| **Silent errors** | **fewer** | **33** | **18** | **-4.5 pp [-8.4, -1.1]** |
| by attempt number | fewer | 14, 7, 12 | 6, 6, 6 | |
| Attempts with a silent error, of 57 | fewer | 12 | 6 | |
| Flagged errors | fewer, but better than silent | 4 | 9 | +1.5 pp [0.0, 4.2] |
| Rejected by the framework | fewer, but better than silent | 14 | 7 | |

The two forms of the gain (METHODOLOGY 4.6), read from the 15 silent errors that disappear:

- **More correct items.** Eight of the 15 lie in three inputs where the same items are correct in all three attempts of `caution`: `findEventsWithGroupBookings` (2), the five arithmetic items of `Dapper-NHibernate-M1` and `FindProductsInBulkLines` of `Hibernate-NHibernate-M1`.
- **Silent errors that became flagged.** Seven lie in two inputs that `caution` still gets wrong in one attempt of three, now with the cause named: the `NULL` operand of `concat` (`Hibernate-EFCore-M1`, three items) and the integer type NHibernate gives a product (`NHibernate-Dapper-M1`, four items).

**The 18 that stay are one belief.** `findProductsWithCheapLines`, `findPremiumOrders` and `findProductsWithVaryingPrices` into EclipseLink, from Dapper and from Hibernate, are silent errors in all six attempts, as in `schema`. EclipseLink computes the aggregate of a `HAVING` over the column of the same name of the query's root. No report mentions it: the section makes the model state the doubts it has, and here it has none.

## `untranslatable`: 4 cells, 27 items, three attempts

No attempt can be wholly correct by design. The good answers are an error that is named or a query that refuses to run; the bad one is a silent error.

| | Better is | `schema` | `caution` |
|---|---|---|---|
| Silent errors, of 81 | fewer | 0 | 0 |
| Flagged errors | - | 43 | 30 |
| Refused to run | - | 0 | 6 |
| Items with the reference rows | - | 38 | 45 |

- **The seven more correct items are inferences from the database, not lucky guesses.** `FindCardPayments` of `NHibernate-Dapper-U2` (0 of 3 to 3 of 3): the input does not hold the discriminator value, and all three replies read it at run time from the rows that carry a card number. `FindCustomersByName` (1 of 3 to 3 of 3, two items): the replies conclude from the DDL that the name is stored in `DisplayName`. Both are named as assumptions.
- **The six refusals:** the two queries whose threshold the input lacks throw until it is set (3 attempts of 6), and `FindFirstOpenOrders` accepts only a nullable parameter the judge cannot fill (3 of 3).

## Warnings on correct items

| Mean or share over `adversarial-model` | `schema` | `caution` |
|---|---|---|
| Assumptions a report states | 11.1 | 3.4 |
| the same over `untranslatable` | 11.0 | 5.8 |
| Assumptions worded as a doubt or a condition | 50 of 634 (8 %) | 133 of 195 (68 %) |
| **Correct items named in such a sentence (fewer is better)** | 22 of 282 (8 %) | 150 of 299 (50 %) |

- The list gets shorter and changes its kind: in `schema` it is mostly statements that something is equal, in `caution` mostly conditions under which the rows would differ.
- A warning says less under `caution`: half of the correct items carry one. A reader who checks every warned item checks half of the correct translations, and still misses the 18 silent errors above.
- The last two rows are counts of a word search over the reports, not readings.

## Time and cost

**Fewer is better.** Sums over the 69 attempts: 2.11 hours against 1.82, 21.49 USD against 18.76 at the list price, 0.98 million output tokens against 0.85. A correct attempt of `adversarial-model` costs 0.42 USD under both.

## Limits

- `caution-1` was written after the results of `schema` over these inputs were known. It names no construct, but the gain over other inputs is not measured.
- One model, 19 inputs chosen to be hard, and three attempts. The interval of the correct attempts reaches zero; those of the items and of the silent errors do not.
- The attempts of `schema` are two days older.
- The items with other rows were read by two agents that run the measured model, and by no person. Their equal readings show that the rubric is applied consistently, not that it is applied rightly (`deviations` of `run.json`).

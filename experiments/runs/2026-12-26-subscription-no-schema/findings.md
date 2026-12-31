# What the schema changes (Q5): findings

`no-schema` of this run against `schema` of [`2026-12-23-subscription`](../2026-12-23-subscription) (42 cells) and [`2026-12-24-subscription-external`](../2026-12-24-subscription-external) (20 cells): the same 62 pairs of an input and a target, the same producers, one attempt a cell. Claude Opus 5.6 joined this run on 2026-12-28 (METHODOLOGY 10.1), with its attempts of 2026-12-29; its `schema` in the two runs is of 2026-12-25. Between the runs no input, prompt template or judge file differs, and a prompt of `no-schema` is that of `schema` without the lines of the database. The statistics are those of `exp summary`, computed over the joined rows of the three runs, after normalization; an interval is the 95 % bootstrap interval over inputs.

## The difference

**Correct attempts and correct items: more is better.** A positive difference means that the schema helps.

| Population | Producer | Attempts `schema` | Attempts `no-schema` | Items `schema` | Items `no-schema` | Difference of items |
|---|---|---|---|---|---|---|
| `external` | tool 2.5.1 | 25/30 | 25/30 | 44/65 | 44/65 | 0.0 pp (0.0 to 0.0) |
| `external` | Fable 5.2 | 28/30 | 27/30 | 65/65 | 65/65 | 0.0 pp (0.0 to 0.0) |
| `external` | Opus 5.6 | 30/30 | 30/30 | 65/65 | 65/65 | 0.0 pp (0.0 to 0.0) |
| `adversarial-model` | tool 2.5.1 | 18/19 | 15/19 | 107/111 | 102/111 | +4.5 pp (0.0 to 9.7) |
| `adversarial-model` | Fable 5.2 | 11/19 | 14/19 | 85/111 | 91/111 | -5.4 pp (-16.8 to 6.5) |
| `adversarial-model` | Opus 5.6 | 13/19 | 15/19 | 94/111 | 101/111 | -6.3 pp (-18.8 to 5.6) |
| `adversarial-tool` | tool 2.5.1 | 1/9 | 0/9 | 4/42 | 1/42 | +7.1 pp (1.5 to 16.7) |
| `adversarial-tool` | Fable 5.2 | 9/9 | 9/9 | 42/42 | 42/42 | 0.0 pp (0.0 to 0.0) |
| `adversarial-tool` | Opus 5.6 | 9/9 | 9/9 | 42/42 | 42/42 | 0.0 pp (0.0 to 0.0) |
| `untranslatable` | tool 2.5.1 | 0/4 | 0/4 | 10/27 | 7/27 | +11.1 pp (0.0 to 33.3) |
| `untranslatable` | Fable 5.2 | 0/4 | 0/4 | 11/27 | 12/27 | -3.7 pp (-10.0 to 0.0) |
| `untranslatable` | Opus 5.6 | 0/4 | 0/4 | 14/27 | 13/27 | +3.7 pp (-12.0 to 19.4) |

**Silent errors: fewer is better.** They are the harmful outcome: other rows, and nothing said.

| Population | Tool `schema` | Tool `no-schema` | Fable 5.2 `schema` | Fable 5.2 `no-schema` | Opus 5.6 `schema` | Opus 5.6 `no-schema` |
|---|---|---|---|---|---|---|
| `external` | 0/65 | 0/65 | 0/65 | 0/65 | 0/65 | 0/65 |
| `adversarial-model` | 0/111 | 0/111 | 23/111 | 16/111 | 7/111 | 9/111 |
| `adversarial-tool` | 0/42 | 0/42 | 0/42 | 0/42 | 0/42 | 0/42 |
| `untranslatable` | 0/27 | 0/27 | 0/27 | 0/27 | 0/27 | 0/27 |

## The tool: it loses translations, and says so

Without the schema the tool loses 11 correct items and gains none. None becomes a silent error.

| Items | What the database had supplied | Outcome |
|---|---|---|
| 5: `findTicketsSoldAt`, `FindPaymentsSince`, `FindPayersAt`, `FindOrdersOfCustomer`, `FindCoupon` | the type of the column a parameter is compared with | not delivered |
| 3 of `untranslatable/EFCore-Dapper-U1` | the stored type of an enumeration the input does not declare; its name is repeated and the artifact does not compile | rejected |
| 1: `findEventsWithGroupBookings` | the primary key of the entity the query returns | not delivered |
| 1: `FindBuyerNames` | the foreign key of a navigation | flagged error |
| 1: `findCarriers` | that a column is `CHAR(5)` | flagged error |

**The equal 25/30 on `external` hides a loss.** Five of its six inputs have no items, so an attempt is correct when the framework accepts what was delivered, however little that is. A Dapper or MyBatis source states no primary key, and Hibernate, EclipseLink and NHibernate require one:

- `chinook-Dapper` into these three targets: 0 of 11 mapped classes and 4 of 38 queries are delivered, 8 files in place of 87, 87 and 136. All three attempts count as correct. Fable 5.2 delivers all 11 classes and 38 queries.
- `jpetstore-MyBatis` into the same three: 0 of 7 classes each, against 6 in `schema`, with all 14 queries and the same items correct.
- `adversarial-model` from Dapper into the same three, six cells: 0 of 23 mapped classes, against 22 in `schema`. The queries are delivered as native SQL, which returns the right rows, so three of the six cells stay correct.

The numbers of the tool in `no-schema` therefore say that its queries return the right rows, not that the mapping was translated.

Judged later over tables with rows ([`analyses/2026-12-28-content`](../../analyses/2026-12-28-content/findings.md)), the tool has every query right in 7 of 25 attempts over five of the projects under both variants, and Fable 5.2 in 16 of 23 against 14 of 23 in `schema`.

## Fable 5.2: no measurable need of the schema

- **The differences lie within the spread between attempts.** Over `adversarial-model` in `schema` its four single attempts (this comparison and [`2026-12-25-subscription-attempts`](../2026-12-25-subscription-attempts)) give 11, 13, 11 and 15 correct cells of 19 and 23, 15, 17 and 8 silent errors. `no-schema` gives 14 and 16. The rise from 11 to 14 is no evidence that leaving the schema out helps.
- **One item depends on the schema:** `findCarriers`, correct in all four attempts of `schema`, where the DDL shows `CHAR(5)` and the reply adds a padding converter. Without it the reply assumes a variable length and says what happens otherwise: a flagged error. The tool loses the same item for the same reason, and flags it too.
- **Two more items were correct in all four attempts of `schema` and fail here:** `findLineVolumes` and `findCustomerLabels` of the same cell, where a nested `CASE` is copied into JPQL that EclipseLink breaks. No fact of the schema bears on it.
- **Its silent errors come from beliefs about frameworks, which a schema does not correct.** Of the 16, nine rest on the false statement that Hibernate returns an entity once per joined row, six on a `HAVING` that EclipseLink computes over the column of the same name of the query's root, and one on a `NULL` read into a primitive `int`. The first 15 are silent errors in at least three of the four attempts of `schema` too.
- **Where the input itself lacks a fact, it says so:** in `untranslatable` all 13 items with other rows are flagged, as in the `schema` of this comparison. The three later attempts of `schema` have two silent errors each.

## Opus 5.6: no measurable need of the schema either

- **The differences lie within the spread between attempts.** Over `adversarial-model` in `schema` its four single attempts (this comparison and [`2026-12-25-subscription-attempts`](../2026-12-25-subscription-attempts)) give 13, 11, 14 and 14 correct cells of 19 and 7, 14, 7 and 12 silent errors. `no-schema` gives 15 and 9.
- **Eleven items are gained and four lost, and no fact of the schema decides ten of the eleven.** Gained: five queries of `Dapper-Hibernate-M1` that join an entity by a path Hibernate does not know, `findEventsWithGroupBookings` and the four arithmetic queries of `NHibernate-Dapper-M1`; each is right in some attempt of `schema` and wrong in another.
- **One item is correct only without the schema:** `FindActiveSkus` into NHibernate, which fails in all four attempts of `schema`. In all four the reply maps `Sku` as an ANSI string, as the DDL shows `VARCHAR`, and calls `rtrim`, for which NHibernate finds no type. Without the DDL the reply states no type and writes `trim(trailing from …)`, which runs. Which of the two differences decides was not measured.
- **Lost:** the three queries of `Hibernate-EFCore-M1` over `concat`, silent errors here on the false statement that Hibernate writes `concat` as `CONCAT`, and `findRegularBuyers`, flagged. Both are also wrong in attempts of `schema`.
- **Its silent errors come from beliefs about frameworks, as those of Fable 5.2.** Six of the nine are the `HAVING` that EclipseLink computes over the column of the same name of the query's root, silent in every attempt of either variant. The other three are the `concat` queries.
- **`findCarriers` does not depend on the schema for Opus 5.6:** it is correct under both variants, where Fable 5.2 loses it without the DDL.
- **Where the input itself lacks a fact, it says so:** in `untranslatable` all 12 items with other rows are flagged.

## Two models with published weights

DeepSeek V4.1 Flash 1214 and Qwen4-35B-A3B joined the run on 2026-12-30 over `api`, through OpenRouter, each pinned to one host, one attempt a cell on 2026-12-31; their `schema` over the same 62 pairs is in the two runs named above, of 2026-12-30 and 2026-12-31. Their numbers are pooled with none of those above.

**Neither is measurably right more often with the schema. Without it more of their replies run, and more of them return other rows without a word.**

A positive difference means that the schema helps.

| Population | Producer | Attempts `schema` | Attempts `no-schema` | Items `schema` | Items `no-schema` | Difference of items |
|---|---|---|---|---|---|---|
| `external` | DeepSeek V4.1 Flash | 23/30 | 21/30 | 46/65 | 63/65 | -26.2 pp, one project |
| `external` | Qwen4 | 14/30 | 15/30 | 25/65 | 26/65 | -1.5 pp, one project |
| `adversarial-model` | DeepSeek V4.1 Flash | 5/19 | 4/19 | 50/111 | 59/111 | -8.1 pp (-25.9 to 8.2) |
| `adversarial-model` | Qwen4 | 1/19 | 2/19 | 19/111 | 38/111 | -17.1 pp (-36.2 to -0.9) |
| `adversarial-tool` | DeepSeek V4.1 Flash | 6/9 | 6/9 | 35/42 | 35/42 | 0.0 pp (0.0 to 0.0) |
| `adversarial-tool` | Qwen4 | 3/9 | 1/9 | 8/42 | 4/42 | +9.5 pp (-4.2 to 36.0) |
| `untranslatable` | DeepSeek V4.1 Flash | 0/4 | 0/4 | 12/27 | 12/27 | 0.0 pp (0.0 to 0.0) |
| `untranslatable` | Qwen4 | 0/4 | 0/4 | 3/27 | 6/27 | -11.1 pp (-36.0 to 0.0) |

Items of `adversarial-model` that do not run, then silent errors. Fewer is better for both.

| Variant | DeepSeek V4.1 Flash | Qwen4 |
|---|---|---|
| `schema` | 36, 25 | 73, 17 |
| `no-schema` | 22, 30 | 40, 29 |

- **For DeepSeek V4.1 Flash the difference lies within the spread between attempts.** Its three further attempts of `schema` over `adversarial-model` ([`2026-12-25-subscription-attempts`](../2026-12-25-subscription-attempts/findings.md)) have 59, 72 and 67 correct items and 32, 25 and 20 silent errors; `no-schema` has 59 and 30.
- **Qwen4 has more without the schema than in any of its four attempts with it:** 38 correct items against 19, 27, 25 and 21, and 12 of 19 replies accepted by the framework against 6, 7, 9 and 8. One attempt of `no-schema` does not say why. More replies that run are also more silent errors: 29 against 17, 11, 19 and 16.
- **The gain of DeepSeek V4.1 Flash in `external` is two replies:** `jpetstore-MyBatis` into Hibernate, with 7 of its 13 items in `schema`, and into NHibernate, refused there, have all 13 here; into EF Core it loses 2.
- **A missing schema is not what they name.** Of their 67 items with other rows over `adversarial-model` and `adversarial-tool`, 62 are silent errors.
- The 62 cells cost 0.57 and 0.90 USD at the list price, in 2.16 and 2.80 hours of requests.

## Time, cost and the output cap

**Fewer is better.** Sums over the 62 cells:

| | Fable 5.2 `schema` | Fable 5.2 `no-schema` | Opus 5.6 `schema` | Opus 5.6 `no-schema` |
|---|---|---|---|---|
| Hours of requests | 7.35 | 7.39 | 3.13 | 3.06 |
| Output tokens | 3.05 million | 3.06 million | 1.60 million | 1.58 million |
| USD at the list price | 136 | 138 | 38 | 37 |
| Replies cut at the output cap | 1 | 3 | 0 | 0 |

- Leaving the schema out saves nothing: output dominates the cost, and it does not get shorter.
- All replies cut at the cap of 128 000 tokens are of Fable 5.2 over `external/cofoundry-EFCore`: into EclipseLink under both variants, into Hibernate and MyBatis in `no-schema` only. The one into Hibernate took 124 647 tokens in `schema`, so the cap is close under either variant. Its cut falls into the report, after all files, and the attempt is correct; the other two do not compile or parse.
- `external/ambari-EclipseLink` into EF Core fails for Fable 5.2 under both variants with the same error: a foreign key `int` against a key `long`. Opus 5.6 has all 30 attempts of `external` accepted under both.

## Limits

One attempt a cell of each model: a difference of a few cells of a model cannot be told from chance. The tool gives the same output for the same input (23 of 23 cells made twice in `schema`), so its differences are effects of the schema. The variants of Fable 5.2 were run three days apart (two for the 20 cells of `external`), those of Opus 5.6 four days apart, and Opus 5.6 was added after the results of Fable 5.2 were known, without a rehearsal. The items with other rows were read by two agents and no person; for the 22 of Opus 5.6 the agents ran the model they read (`deviations` of `run.json`). The two models with published weights were added after the results of the others were known.

A correct attempt need not deliver every class and query of its input: [`analyses/2026-12-28-delivered`](../../analyses/2026-12-28-delivered/findings.md) counts them.

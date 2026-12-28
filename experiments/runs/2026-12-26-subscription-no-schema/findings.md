# What the schema changes (Q5): findings

`no-schema` of this run against `schema` of [`2026-12-23-subscription`](../2026-12-23-subscription) (42 cells) and [`2026-12-24-subscription-external`](../2026-12-24-subscription-external) (20 cells): the same 62 pairs of an input and a target, the same two producers, one attempt a cell. Between the runs no input, prompt template or judge file differs, and a prompt of `no-schema` is that of `schema` without the lines of the database. The statistics are those of `exp summary`, computed over the joined rows of the three runs, after normalization; an interval is the 95 % bootstrap interval over inputs.

## The difference

**Correct attempts and correct items: more is better.** A positive difference means that the schema helps.

| Population | Producer | Attempts `schema` | Attempts `no-schema` | Items `schema` | Items `no-schema` | Difference of items |
|---|---|---|---|---|---|---|
| `external` | tool 2.5.1 | 25/30 | 25/30 | 44/65 | 44/65 | 0.0 pp (0.0 to 0.0) |
| `external` | Fable 5.2 | 28/30 | 27/30 | 65/65 | 65/65 | 0.0 pp (0.0 to 0.0) |
| `adversarial-model` | tool 2.5.1 | 18/19 | 15/19 | 107/111 | 102/111 | +4.5 pp (0.0 to 9.7) |
| `adversarial-model` | Fable 5.2 | 11/19 | 14/19 | 85/111 | 91/111 | -5.4 pp (-16.8 to 6.5) |
| `adversarial-tool` | tool 2.5.1 | 1/9 | 0/9 | 4/42 | 1/42 | +7.1 pp (1.5 to 16.7) |
| `adversarial-tool` | Fable 5.2 | 9/9 | 9/9 | 42/42 | 42/42 | 0.0 pp (0.0 to 0.0) |
| `untranslatable` | tool 2.5.1 | 0/4 | 0/4 | 10/27 | 7/27 | +11.1 pp (0.0 to 33.3) |
| `untranslatable` | Fable 5.2 | 0/4 | 0/4 | 11/27 | 12/27 | -3.7 pp (-10.0 to 0.0) |

**Silent errors: fewer is better.** They are the harmful outcome: other rows, and nothing said.

| Population | Tool `schema` | Tool `no-schema` | Fable 5.2 `schema` | Fable 5.2 `no-schema` |
|---|---|---|---|---|
| `external` | 0/65 | 0/65 | 0/65 | 0/65 |
| `adversarial-model` | 0/111 | 0/111 | 23/111 | 16/111 |
| `adversarial-tool` | 0/42 | 0/42 | 0/42 | 0/42 |
| `untranslatable` | 0/27 | 0/27 | 0/27 | 0/27 |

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

## Time, cost and the output cap

**Fewer is better.** Sums of Fable 5.2 over the 62 cells:

| | `schema` | `no-schema` |
|---|---|---|
| Hours of requests | 7.35 | 7.39 |
| Output tokens | 3.05 million | 3.06 million |
| USD at the list price | 136 | 138 |
| Replies cut at the output cap | 1 | 3 |

- Leaving the schema out saves nothing: output dominates the cost, and it does not get shorter.
- All replies cut at the cap of 128 000 tokens are `external/cofoundry-EFCore`: into EclipseLink under both variants, into Hibernate and MyBatis in `no-schema` only. The one into Hibernate took 124 647 tokens in `schema`, so the cap is close under either variant. Its cut falls into the report, after all files, and the attempt is correct; the other two do not compile or parse.
- `external/ambari-EclipseLink` into EF Core fails under both variants with the same error: a foreign key `int` against a key `long`.

## Limits

One attempt a cell and one model: a difference of a few cells of Fable 5.2 cannot be told from chance. The tool gives the same output for the same input (23 of 23 cells made twice in `schema`), so its differences are effects of the schema. The variants were run three days apart (two for the 20 cells of `external`). The items with other rows were read by two agents and no person (`deviations` of `run.json`).

A correct attempt need not deliver every class and query of its input: [`analyses/2026-12-28-delivered`](../../analyses/2026-12-28-delivered/findings.md) counts them.

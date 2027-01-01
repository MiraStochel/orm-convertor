# Findings: Claude Haiku 5.5 and the tool over `matrix` and the adversarial populations, protocol 2

ORMorpher `2.5.1` and Claude Haiku 5.5 translated the headline list of METHODOLOGY 12: `matrix` at the quota 1, 232 pairs of 58 query categories in 30 directions, and `adversarial-model`, `adversarial-tool` and `untranslatable` whole, 32 pairs, each in `schema` and in `no-schema`. The model ran over `api-batch`, three attempts a cell; the tool once. The run repeats [`2026-12-17-headline`](../2026-12-17-headline/findings.md) under protocol 2: the tool at `2.5.1`, prompts of `matrix` that do not name the category, the judges of version 2. Its parts over `external` and `benchmark` are [`2027-01-01-batch-external`](../2027-01-01-batch-external/findings.md) and [`2027-01-01-batch-benchmark`](../2027-01-01-batch-benchmark/findings.md).

**The small model has 91 % of the ordinary queries right and a quarter of the cells chosen against models, where every third item is a silent error. The tool has every ordinary query with the schema and 92 % without it, and no silent error. The schema makes no measurable difference to the model.**

## Correctness

**More is better.** Correct attempts; in `matrix` a cell has one item, so an attempt is an item.

| Population | Tool `schema` | Tool `no-schema` | Haiku 5.5 `schema` | Haiku 5.5 `no-schema` |
|---|---|---|---|---|
| `matrix` | 232/232 | 213/232 | 636/696 | 642/696 |
| `adversarial-model` | 18/19 | 15/19 | 15/57 | 13/57 |
| `adversarial-tool` | 1/9 | 0/9 | 26/27 | 25/27 |
| `untranslatable` | 0/4 | 0/4 | 0/12 | 0/12 |

Correct items of the populations with more than one item a cell:

| Population | Tool `schema` | Tool `no-schema` | Haiku 5.5 `schema` | Haiku 5.5 `no-schema` |
|---|---|---|---|---|
| `adversarial-model` | 107/111 | 102/111 | 158/333 | 145/333 |
| `adversarial-tool` | 4/42 | 1/42 | 125/126 | 115/126 |
| `untranslatable` | 10/27 | 7/27 | 34/81 | 36/81 |

**Silent errors: fewer is better.** Other rows, and nothing said.

| Population | Tool `schema` | Tool `no-schema` | Haiku 5.5 `schema` | Haiku 5.5 `no-schema` |
|---|---|---|---|---|
| `matrix` | 0 | 0 | 2 | 5 |
| `adversarial-model` | 0 | 0 | 99 | 97 |
| `adversarial-tool` | 0 | 0 | 1 | 0 |
| `untranslatable` | 0 | 0 | 11 | 13 |

- **Over `matrix` with the schema the tool is 8.6 percentage points ahead,** with a 95 % interval over the 58 categories of 6.0 to 11.4; without the schema the two are level, -0.4 with -5.2 to 4.0.
- **Over `adversarial-model` the tool is 68 points of correct attempts ahead** in `schema`, 47 to 86 over the 19 inputs, and over `adversarial-tool` the model is 85 points ahead, 63 to 100. Each population is chosen against one of them.
- **The three attempts of the model agree as wholes and differ by cell:** 212, 215 and 209 of 232 in `matrix` with the schema. 195 cells are right every time, 29 some of the time and 8 never, so the best of three attempts has 224 of 232. Over `adversarial-model` the attempts give 5, 4 and 6 of 19.

## Without the schema

- **The tool loses 19 of the 232 cells of `matrix`,** 8.2 points with an interval of 4.3 to 12.5, none silently: it delivers no query there. All 19 have a source in Dapper, 10, or MyBatis, 9, which state no primary key. Over `adversarial-model` it loses 3 of 19 cells.
- **Of the 213 cells the tool keeps, 38 lack mapped classes of the source:** 175 of 232 attempts are correct and complete, against 232 with the schema (`summary.md`, *Correct and complete*; METHODOLOGY 6.6). The model delivers every class in both variants.
- **The model loses nothing measurable:** -0.9 points in `matrix`, -3.3 to 1.6, and +3.5 in `adversarial-model`, -3.5 to 10.5.

## Where the model fails in `matrix`

| | `schema` | `no-schema` |
|---|---|---|
| Wrong attempts | 60 of 696 | 54 of 696 |
| of them into NHibernate | 50 of 120 | 41 of 120 |
| of them: a composite-key class without `Equals`, which NHibernate refuses | 43 | 35 |
| Wrong attempts into the other five targets | 10 of 576 | 13 of 576 |
| Items with other rows | 7 | 8 |
| of them silent errors | 2 | 5 |
| Categories with every attempt right, of 58 | 27 | 29 |

- **The failures follow the target, not the category.** Four of five wrong attempts are into NHibernate, and most of those have one formal cause. No category falls below 8 of 12 attempts with the schema and 7 of 12 without it.
- **Nearly every failure is loud:** of the 114 wrong attempts of both variants, 98 are rejected by the compiler, the framework or the database and one delivers no query.
- **The 15 items with other rows are in six pairs.** `ConcatenationOverANullableColumn` from Hibernate into EF Core returns other rows in all six attempts. `QuantifiedComparisonOverAll` from EF Core into EclipseLink does in three; it is the one pair Claude Fable 5.2 has wrong in [`2026-12-25-subscription-matrix`](../2026-12-25-subscription-matrix/findings.md).

## Outcome of the items over the adversarial populations

Fewer is better for every row but the first.

| | `adversarial-model`, `schema` | `adversarial-model`, `no-schema` | `untranslatable`, `schema` | `untranslatable`, `no-schema` |
|---|---|---|---|---|
| Items | 333 | 333 | 81 | 81 |
| Correct | 158 | 145 | 34 | 36 |
| Rejected by the compiler, the framework or the database | 62 | 69 | 4 | 2 |
| Not delivered | 0 | 2 | 0 | 0 |
| Other rows, flagged | 14 | 20 | 32 | 30 |
| Silent error | 99 | 97 | 11 | 13 |

- **Over `adversarial-model` 30 % of the items are silent errors,** and of the 113 items with other rows in `schema` the report flags 14.
- **Over `untranslatable` the model flags most of what it cannot know:** 32 of 43 items with other rows in `schema`, 30 of 43 without it. The tool has no item with other rows there: 4 refused and 13 not delivered with the schema.

## Beside the earlier runs of the same model

Claude Haiku 5.5 in `schema`. More correct is better, fewer silent errors are better.

| Run | `matrix`, correct attempts | `adversarial-model`, correct items | `adversarial-model`, silent errors |
|---|---|---|---|
| this run, `api-batch`, protocol 2 | 636/696 | 158/333 | 99 |
| [`2026-12-31-batch-further`](../2026-12-31-batch-further/findings.md), `api-batch`, protocol 2 | | 156/333 | 103 |
| [`2026-12-17-headline`](../2026-12-17-headline/findings.md), `api`, protocol 1 | 644/696 | 157/333 | 102 |

- **Three runs of three attempts give the same figures within a few items,** over two channels and two versions of the protocol. Prompts of `matrix` that do not name the category cost the model nothing measurable, 636 against 644.
- **The tool without the schema has 213 of 232 cells of `matrix` at `2.5.1`, against 202 at `2.5.0`** in the run of protocol 1.
- Claude Fable 5.2 has 231 of 232 over the same cells of `matrix` in `schema`, one attempt a cell through Claude Code.

## Cost

**Fewer is better.** At the batch list price, half of the standard one; a batch has no time of a request (METHODOLOGY 5.5).

| | Attempts | Input tokens | Output tokens | USD, batch list price | USD an attempt |
|---|---|---|---|---|---|
| `schema` | 792 | 5.02 million | 11.25 million | **3.06** | 0.0039 |
| `no-schema` | 792 | 3.60 million | 10.83 million | **2.89** | 0.0036 |

- **`matrix` is 4.96 of the 5.95 USD,** 0.4 cent a correct translation.
- The Console showed 12.34 USD for the model, the cost in the ledgers of this run and of the two others of the day together.
- The 1 584 requests went in two batches, the first of 40 attempts, and both ended within ten minutes.

## Limits

- **One model,** where METHODOLOGY 12 gives the headline run three.
- `matrix` is the development set of the tool, and its cells share one schema: the interval says how a figure moves with the drawn categories, not with other schemas. `adversarial-model` was chosen after trial attempts of Claude models, Haiku 5.5 among them (METHODOLOGY 11).
- No rehearsal (`deviations` of `run.json`).
- The 358 items with other rows were read by two agents running Claude Opus 5.6, the items of each variant by its own pair, with the same reading for 357. On one item of `untranslatable` they differ; a person read it, as flagged (METHODOLOGY 6.3). No person read the other 357.

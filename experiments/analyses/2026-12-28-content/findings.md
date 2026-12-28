# Findings: do the translations of the external projects return the right rows?

Five of the six projects in `external` come with empty tables and no items, so "correct" meant that the framework accepts the translation. Here their tables have rows and every query of the source has at least one item. The replies are the stored ones of `schema` over all 25 directions: the tool 2.5.1, Claude Fable 5.2 and Claude Opus 5.6, one attempt a cell, from [`2026-12-24-subscription-external`](../../runs/2026-12-24-subscription-external/findings.md) (17 directions) and [`2026-12-23-subscription`](../../runs/2026-12-23-subscription/findings.md) (8). No model was asked again. *Other variants and models* judges the stored replies of five more runs the same way.

**All but two of these 75 attempts counted as correct. With rows, every ordinary query is right in 7 of 25 attempts of the tool, 15 of 25 of Fable 5.2 and 20 of 25 of Opus 5.6.**

## Result

More is better. An ordinary item calls a query with arguments of the kind an application passes; the others are under *Edge cases*.

| | Tool 2.5.1 | Fable 5.2 | Opus 5.6 |
|---|---|---|---|
| Attempts the runs count as correct | 25/25 | 23/25 | 25/25 |
| Attempts with every ordinary item right | **7/25** | **15/25** | **20/25** |
| Ordinary items right | 1 180/1 395 | 1 253/1 312 | 1 375/1 395 |

- The tool's numbers hold where its table names resolve (*Table names without a schema*). As judged in the runs' own setting it has 791 of the 1 395.
- Fable 5.2 has no items for `cofoundry-EFCore` into EclipseLink, a reply cut at the output cap, and one item fewer in Dapper, where it writes a constant of the source into the SQL.
- For NHibernate the tool writes HQL and a LINQ form. The table counts the HQL; the LINQ form has the same faults in ordinary items.

| Ordinary items right (more is better): tool, Fable 5.2, Opus 5.6 | Dapper | EF Core | NHibernate | Hibernate | EclipseLink | MyBatis |
|---|---|---|---|---|---|---|
| `chinook-Dapper`, 43 | | 42, 42, 43 | 42, 42, 43 | 42, 41, 42 | 42, 43, 43 | 42, 43, 43 |
| `chinook-EFCore`, 35 | 34, 35, 35 | | 34, 35, 35 | 23, 35, 35 | 34, 35, 35 | 34, 35, 35 |
| `ambari-EclipseLink`, 45 | 0, 45, 45 | 45, 0, 45 | 30, 45, 45 | 45, 45, 45 | | 45, 45, 45 |
| `keycloak-Hibernate`, 74 | 27, 72, 74 | 74, 72, 74 | 74, 72, 72 | | 74, 72, 72 | 74, 72, 72 |
| `cofoundry-EFCore`, 82 | 66, 81 of 81, 82 | | 59, 82, 82 | 66, 82, 82 | 66, cut, 69 | 66, 82, 82 |

## What goes wrong

Ordinary items, fewer is better. *Silent* is the worst: other rows or values, and nothing said.

| Cause | Tool | Fable 5.2 | Opus 5.6 | What the user is told |
|---|---|---|---|---|
| Columns stay empty in Dapper: `SELECT *` into properties whose names differ from the columns | 92 | 0 | 0 | in part: a `Loss` per property says the column name is dropped, not that the value never arrives |
| A projection, a projected member or an ordering key is dropped | 80 | 0 | 0 | yes, a `Loss` on the query |
| The mapping names the type of the column, the class has another (`Int16` for `int`, `AnsiChar` for `string`), NHibernate | 22 | 0 | 0 | no, but the query fails on the first row |
| A nullable foreign key becomes a mandatory reference, EF Core to Hibernate | 11 | 0 | 0 | no, but the query fails once a row has no parent |
| Two entities have a collection of the same name, and the query joins by the key of the other one | 5 | 0 | 0 | **silent** |
| "First row only" (`QueryFirstOrDefault`) is dropped | 5 | 3 | 0 | tool: **silent**; Fable 5.2: said in the report |
| Hibernate hands a repeated entity over once, the translation repeats it, or the other way round | 0 | 11 | 7 | **silent** |
| EclipseLink cuts the trailing blanks of `char(n)` | 0 | 0 | 13 | **silent** |
| EF Core refuses the mapping, so no query runs | 0 | 45 | 0 | no, but nothing runs |
| **Together** | **215** | **59** | **20** | |
| of them silent | 10 | 11 | 20 | |

- **The tool's errors are many and mostly visible; those of the models are few and mostly silent.** Of the 20 wrong items of Opus 5.6 none is announced.
- **The tool knows two framework facts the models do not.** It reads the query over a repeated entity as `select distinct` and it restores the blanks with a converter, each with a record.
- **A report can state the error as a fact.** On the repeated user of `keycloak-Hibernate`, Fable 5.2 writes for Dapper "one user row per matching attribute, as Hibernate does without distinct", and Opus 5.6 for MyBatis "a user appears once for each matching attribute row, as in the source". Hibernate 7.4.5 returns the user once. Opus 5.6 has it right in Dapper and EF Core, and wrong in the other three targets: the same model, the same source.
- **The most dangerous error of the tool is recorded:** without the ordering key that puts the draft first, `GetPageDetailsById` returns another version of the page. It looks right to whoever does not read the records.
- **Bugs of the source stay.** `Track.GetByArtistId` and `Invoice.GetByEmployeeId` of `chinook-EFCore` ignore their parameter and compare with 5. All three producers keep that.

## What it changes for the tool combined with a model

[`2026-12-27-subscription-after-tool`](../../runs/2026-12-27-subscription-after-tool/findings.md) carried the tool's translation of these 25 cells without asking the model, and counts them as correct. The replies are the ones judged here (three differ in constraint names that the server generates).

**18 of the 25 carried cells have a wrong ordinary item.** Seven of them have a `Loss` that names the lost fact, and the rule does not read a `Loss`. In the other eleven no record points to the error. The result over the 308 items of that run stands; that the rule misses no wrong item holds only for inputs whose tables have rows.

## Other variants and models

The same rows and items over the stored replies of five more runs: [`headline`](../../runs/2026-12-17-headline/findings.md), [`channels`](../../runs/2026-12-17-channels/findings.md), [`no-schema`](../../runs/2026-12-26-subscription-no-schema/findings.md), [`docs`](../../runs/2026-12-24-subscription-docs/findings.md) and the variants `few-shot` and `repair` of [`2026-12-23-subscription`](../../runs/2026-12-23-subscription/findings.md). More is better. *Judged* leaves out replies that end before the last query.

**The pattern holds for every model and variant: of 233 judged attempts that count as correct, 127 have every ordinary item right.**

| Variant | Producer | Attempts | Count as correct | of them judged | of those, every ordinary item right | Ordinary items right, all judged |
|---|---|---|---|---|---|---|
| `no-schema` | Tool 2.5.1 | 25 | 25 | 25 | **7** | 1 073/1 395 |
| `no-schema` | Fable 5.2 | 25 | 22 | 22 | **16** | 1 177/1 231 |
| `schema` | Haiku 5.5 | 75 | 64 | 56 | **31** | 2 689/3 279 |
| `no-schema` | Haiku 5.5 | 75 | 67 | 58 | **29** | 2 756/3 197 |
| `schema`, 8 directions | Sonnet 5.5 | 24 | 21 | 21 | **11** | 1 146/1 437 |
| `schema`, 8 directions | Opus 5.5 | 24 | 21 | 21 | **14** | 1 164/1 438 |
| `schema`, 3 directions | Fable 5.2 | 3 | 3 | 3 | **1** | 196/199 |
| `schema`, 2 directions | Qwen3.5-9B | 2 | 0 | 0 | 0 | 0/78 |
| `few-shot`, 8 directions | Fable 5.2 | 8 | 7 | 7 | **4** | 391/398 |
| `few-shot`, 8 directions | Opus 5.6 | 8 | 8 | 8 | **5** | 473/480 |
| `docs`, 6 directions | Fable 5.2 | 6 | 5 | 5 | **4** | 287/289 |
| `docs`, 6 directions | Opus 5.6 | 6 | 6 | 6 | **5** | 369/371 |
| `repair`, the one cell asked again | Fable 5.2 | 1 | 1 | 1 | **0** | 69/82 |

Rows with other directions are not comparable. Over the same directions, attempts with every ordinary item right:

| More is better | in the variant | in `schema`, same producer |
|---|---|---|
| Fable 5.2, `no-schema` | 16/23 | 14/23 |
| Tool 2.5.1, `no-schema` | 7/25 | 7/25 |
| Haiku 5.5, `no-schema`, all but `cofoundry-EFCore` | 29/60 | 31/60 |
| Fable 5.2, `few-shot` | 4/7 | 5/7 |
| Opus 5.6, `few-shot` | 5/8 | 5/8 |
| Fable 5.2, `docs` | 4/5 | 4/5 |
| Opus 5.6, `docs` | 5/6 | 4/6 |

- **No variant moves the result by more than two attempts**, which one attempt a cell cannot tell from chance.
- **The faults belong to the source and the target more than to the attempt.** The three attempts of Haiku 5.5 have 9, 12 and 10 of 20 directions right in `schema`, and 8, 11 and 10 in `no-schema`. In 33 of the 40 cells all three are right or all three are wrong.
- **By whole attempts the small model is close to the large one, by items it is not.** Over the 20 directions of the four smaller projects Haiku 5.5 has 31 of 60 attempts right and 83 % of the items, Fable 5.2 11 of 20 and 94 %, Opus 5.6 16 of 20 and 99 %, the tool 7 of 20 and 87 %. When Haiku 5.5 fails, it often loses the whole mapping.

### Causes in attempts that count as correct

Wrong ordinary items, fewer is better. The columns differ in the number of attempts, so each is read from top to bottom, not against its neighbour.

| Cause | Tool, `no-schema` | Fable 5.2, `no-schema` | Haiku 5.5, `schema` | Haiku 5.5, `no-schema` | Sonnet 5.5, `schema` | Opus 5.5, `schema` | What the user is told |
|---|---|---|---|---|---|---|---|
| Hibernate hands a repeated entity over once, the translation repeats it, or the other way round | 0 | 7 | 25 | 29 | 6 | 6 | **silent**, or the report states the wrong rule |
| EclipseLink cuts the trailing blanks of `char(n)` | 11 | 0 | 26 | 3 | 35 | 37 | models: **silent**; tool: in 5 of 11 a `Loss` names the dropped `IsCharType`, not what follows |
| EclipseLink returns one row of several | 0 | 0 | 2 | 0 | 0 | 0 | **silent** |
| A negation is left out: `ExcludeFromSitemap` for `ShowInSiteMap` | 0 | 0 | 6 | 2 | 0 | 0 | the report in one of four attempts, else **silent** |
| "First row only" is dropped | 2 | 2 | 11 | 8 | 1 | 0 | tool: **silent**; models: mostly in the report |
| The value of an enum is guessed, and wrong | 0 | 0 | 0 | 2 | 18 | 2 | the report, every time |
| A number stands for a boolean | 0 | 0 | 4 | 7 | 0 | 5 | the value has another type |
| Part of the row is left out, or the rows have another shape | 0 | 0 | 4 | 4 | 0 | 0 | the columns are others |
| The table `User`, a reserved word, is not quoted | 0 | 0 | 33 | 57 | 0 | 0 | the query fails |
| The class has another type than the column (`int` for `smallint`), EF Core | 15 | 0 | 0 | 45 | 0 | 0 | the query fails on the first row |
| The server refuses the query: `GROUP BY` of an entity, `ORDER BY` with `DISTINCT` | 0 | 0 | 3 | 0 | 9 | 2 | the query fails |
| The query is not delivered | 108 | 0 | 4 | 1 | 0 | 0 | tool: its records |
| Dropped projections, unmatched column names, mandatory references, collections of the same name (*What goes wrong*) | 186 | 0 | 0 | 0 | 0 | 0 | as there |
| **Together** | **322** | **9** | **118** | **158** | **69** | **52** | |

In `few-shot`, `docs`, `repair` and the three attempts of Fable 5.2 in `channels` only four causes occur: the repeated entity (14), the cut blanks (13, `repair`), one row of several (5, `few-shot`) and the first row (2).

- **Queries that always fail count as correct too.** Three of the causes are errors on the first call, and without items nothing calls the query.
- **A trap of EclipseLink 5.0.0 that no reply mentions:** `select t from Track t join Album a on t.AlbumId = a.Id where a.Id = :id` returns 1 of 3 rows, although the SQL it sends returns three. The comma form of the join, a join over the association, one more condition, `in (:id)` or `t.AlbumId = :id` return all of them. Fable 5.2 and Opus 5.6 write this form only in `few-shot`, whose example joins with `on`; Haiku 5.5 writes it in one attempt of six. The tool selects the columns and not the entity, and is not affected.
- **A model does not always use what it knows.** In `few-shot` and `docs` Opus 5.6 restores the cut blanks with a converter and says why; in `schema` it does neither. No prompt mentions the blanks. One attempt a cell does not tell whether the variant or chance decides.
- **The schema helps the tool and hurts it.** Without it 36 items of `chinook-Dapper` are missing in each of EclipseLink, Hibernate and NHibernate, the converter for `char(n)` is not written, and 15 items of `ambari-EclipseLink` fail in EF Core. The source states neither type, so no translation without the schema can know them. The same 15 are right in NHibernate only without it: with the schema the mapping names the type of the column and the class keeps its own.
- **Edge items** fail for the reasons below and, for Haiku 5.5, with the refused mappings. Haiku 5.5 has 375 of 635 right in `schema` and 413 of 630 in `no-schema`. `few-shot` costs Opus 5.6 seven items (85 of 92 instead of 92) and Fable 5.2 one.

## Edge cases

A null argument, an empty list, a letter outside code page 1252. More is better. The numbers are those of `schema`.

| | Tool 2.5.1 | Fable 5.2 | Opus 5.6 |
|---|---|---|---|
| Edge items right | 167/230 | 208/225 | 217/230 |
| wrong: empty list | 32 | 6 | 12 |
| wrong: null argument | 29 | 0 | 0 |
| wrong: parameter sent as `varchar` | 2 | 0 | 1 |
| wrong: mapping refused | 0 | 11 | 0 |

- **Empty list:** MyBatis and HQL in NHibernate write `IN ()`, which fails; the source returns no rows. The tool does not say so. The models say it, twice with a false reason about EclipseLink.
- **Null argument:** in EF Core `x == null` finds the rows with `NULL`, while the source finds none. The tool declares these parameters as not nullable and has no record.

## Table names without a schema

In 10 of the 25 cells (all of Dapper and MyBatis, and one query into Hibernate) the tool writes the table names as the source does, without a schema. The prompt asks for `{{schema}}` at every table, the tables of the judge stand in a schema of their own, and these queries fail with "Invalid object name". In an application whose login has the right default schema they run. So the tables above count them with the names resolved; `items.tsv` marks these cells. No record of the tool says that the schema is missing.

## Faults of two inputs

**Hibernate refuses 12 of the 47 named queries of `keycloak-Hibernate` as they stand in the input**: `link.USER_ID` and `m.GROUP_ID` are columns, not attributes of the entity. The notes of the input say the queries were changed when the excerpt was made. Every producer read them as `user.id` and `group.id`, and so does the reference here. The input is unchanged, because the runs made with it have to stay comparable.

**`cofoundry-EFCore` uses two enums whose values it does not hold.** `WorkFlowStatus` (`Draft` 1, `Published` 4) and `PublishStatusQuery` (`Latest` 1) stand in the queries, so a producer that writes SQL has to know or guess the numbers. Fable 5.2 and Opus 5.6 know them; Opus 5.5 has `Latest` wrong in two replies of six, Sonnet 5.5 a value in all six. Every reply with a wrong value says that it is assumed.

## How it was checked

- **Rows and items:** [`inputs/`](inputs) has for each project the rows (`.sql`, loaded after its `schema.sql`) and the items (`.json`: query, arguments, compared fields, reference SQL).
- **The source confirms every reference:** the code of the source was run in its own framework over the same rows by the same judges, and agrees with all 325 items. Its queries are unchanged but for the 12 above, and the two enums have the values of the project. The entities got the schema of the judge, and classes the excerpts lack were written as stubs.
- **The rows tell wrong queries apart:** in three projects a condition, an ordering or a limit was removed from the reference SQL one at a time. Of 373 such changes 369 give other rows in some item; the other four cannot, or differ in an order the server gives anyway. The two `chinook` projects had no such test.
- **Judged by** the judges of the runs, normalized. [`items.tsv`](items.tsv) has every item of every attempt with its verdict and cause; [`variants.tsv`](variants.tsv) has one row for each attempt of the other variants and models, with its wrong items by cause.
- **Weaker models name things less regularly**, so their queries were matched to the source by name and every kind of difference was read in the reply. Another column label of a single value, or another order of values without names, does not count as wrong. Two items were left out because the reply takes the page as its parameter where the source takes the directory.
- The tool's replies in `few-shot`, `docs` and `repair` are those of `schema`. Those of the tool 2.5.0 in the runs of 2026-12-17 were compared with 2.5.1 and not judged again: every line of them is in the replies of 2.5.1, which add imports and some entity classes.
- Four queries of `cofoundry-EFCore` return whole entities inside a row. There an added method calls the one of the reply and flattens its rows.

## Limits

- **Rows and items were written after the replies were known, by a model of the same family as two of the producers.** The run of the source guards the references, not the choice of the cases.
- Not judged: 23 of the 30 replies of Haiku 5.5 for `cofoundry-EFCore`, 17 of which count as correct, and four of Fable 5.2 (two in `no-schema`, one each in `few-shot` and `docs`). All end before the last query.
- Five projects, one attempt a cell but for the runs of 2026-12-17, which have three. The items of one project repeat the same cause, so the shares of items say less than the causes.
- Whether associations are loaded, and everything that writes, was not checked. A foreign key that a reply holds as an object is not compared.
- The repeated user is wrong for a caller that takes the result as a list. One that reads it as a stream gets the repeats from Hibernate too.
- A comparison in SQL Server ignores trailing blanks, so the cut `char(n)` shows only where the program compares the value.

# Findings: what the replies deliver, and what "correct" does not say

A count of the mapped classes and the queries of the source in every judged reply of the twelve reported runs: 4 884 replies over 296 inputs. An attempt counts as correct when its items return the reference rows, or, for an input without items, when the framework accepts what was delivered. Neither says that everything was delivered. No request and no judging was made for the count, and no input, prompt, judge or verdict changed.

**Everything a strong model has correct is also complete: 1 304 of 1 304 correct attempts. Where the gap opens it is the tool without a schema: 38 of its 202 correct cells of `matrix` and 7 of its 30 of `external`, at the release `2.5.0`, lack the mapping or most of the queries. The tool names everything it leaves out.**

## Where correct attempts are not complete

**Fewer is better in the last column.** An attempt is complete when no class and no query of the source is missing.

| Producer | Correct attempts | of them not complete |
|---|---|---|
| Claude Fable 5.2 | 713 | 0 |
| Claude Opus 5.6, every effort | 436 | 0 |
| Claude Opus 5.5 | 81 | 0 |
| Claude Sonnet 5.5 | 74 | 0 |
| Claude Haiku 5.5 | 1 528 | 18 |
| Tool 2.5.1 | 662 | 19 |
| Tool 2.5.0 | 557 | 58 |

Qwen3.5-9B has no correct attempt.

## The numbers that change

**More is better.** Only the rows with a difference are listed; the tool has one attempt a cell.

| Run | Population, variant | Producer | Correct | Correct and complete |
|---|---|---|---|---|
| `2026-12-17-headline` | `matrix`, `no-schema` | tool 2.5.0 | 202/232 | **164/232** |
| | `external`, `no-schema` | tool 2.5.0 | 30/30 | **23/30** |
| | `external`, `schema` | tool 2.5.0 | 30/30 | 26/30 |
| | `external`, `no-schema` | Haiku 5.5 | 80/90 | 71/90 |
| | `external`, `schema` | Haiku 5.5 | 77/90 | 68/90 |
| | `adversarial-model`, `no-schema` | tool 2.5.0 | 15/19 | 12/19 |
| `2026-12-17-channels` | `external`, `schema` | tool 2.5.0 | 10/10 | 8/10 |
| `2026-12-26-subscription-no-schema` | `external`, `no-schema` | tool 2.5.1 | 25/30 | 22/30 |
| | `adversarial-model`, `no-schema` | tool 2.5.1 | 15/19 | 12/19 |
| every run with these cells | `adversarial-model` but `no-schema` | tool | 18/19 (`docs` 13/14) | 17/19 (12/14) |
| | `adversarial-tool` but `no-schema` | tool | 1/9 (`docs` 1/8) | 0/9 (0/8) |

## The tool

- **Without a schema it does not translate the mapping of a Dapper or MyBatis source into Hibernate, EclipseLink or NHibernate.** These need a primary key, the source states none, and no class is generated. In all 38 cells of `matrix` it delivers 0 of 7 classes and the query as native SQL, which returns the right rows. So the schema is worth 68 cells of `matrix` to it, not the 30 the verdicts show.
- **`chinook-Dapper` is the plainest case:** 0 of 11 classes and 4 of 38 queries into each of the three, counted as correct.
- **With the schema it leaves out two classes:** `ShopPriceHistory`, whose table has no primary key, into Hibernate (2 inputs), and `Account` of `jpetstore-MyBatis`, whose key it does not find, into the same three frameworks. Of the queries of `jpetstore-MyBatis` it leaves out 7 of 14 into EF Core. The five projects without items it delivers whole.
- **It hides nothing.** Its records name every class and every query that is missing in its replies.

## The models

- **A strong model delivers all of it or is cut.** Of the 1 670 replies of the Claude models but Haiku 5.5, 12 are not complete and none of these is correct: 11 were cut at the output cap, and one of `after-tool` leaves out two queries of `untranslatable`.
- **Haiku 5.5 shortens the largest project.** 17 of its 18 are `cofoundry-EFCore`, 29 classes and 45 queries. 13 of them deliver 10 to 38 queries and say in the report that the rest is left out; four are two to four queries short, and one of these lists them; in the others the difference can be another split of the methods into queries.
- **One omission is silent:** Haiku 5.5 over `keycloak-Hibernate` into EF Core leaves out `userHasRole`, `userRoleMappings` and `userRoleMappingIds`, and its report does not mention them. The framework accepts the reply, so the verdict is correct.

## How it is counted

| | Expected, from the source files alone | Delivered |
|---|---|---|
| class | a class with a table: an entity, or a plain class of a Dapper or MyBatis source. Keys, embedded and owned values, contexts, configurations and repositories are none, because a target may write them otherwise | a class of that name in a file with an entity role |
| query | a query file, a `@NamedQuery`, a `<select>`, or a method that reads the database | where an item calls it: the judge found it, by the rule of `not delivered` (`METHODOLOGY.md` 6). In `external` without items: the number of query files, a query given both as HQL and as LINQ counted once |

[`expected.tsv`](expected.tsv) is the list, written by [`Expected.cs`](Expected.cs); [`Analysis.cs`](Analysis.cs) prints the counts of every population, variant and producer, and [`incomplete.tsv`](incomplete.tsv) lists the replies that lack a part. From `experiments/`:

```sh
dotnet run analyses/2026-12-28-delivered/Expected.cs > analyses/2026-12-28-delivered/expected.tsv
dotnet run analyses/2026-12-28-delivered/Analysis.cs
dotnet run analyses/2026-12-28-delivered/Analysis.cs --incomplete > analyses/2026-12-28-delivered/incomplete.tsv
```

## Limits

- **Delivered is not right.** The count reads names and files, not content. In `jpetstore-MyBatis` in `schema`, the one project with items, 21 items of the tool are wrong: it finds the 7 that are missing and not the 14 that return other rows.
- For the five projects without items the queries are counted, not matched, because each producer names them in its own way. A reply that splits one query into two can hide a missing one.
- A class counts as delivered when it is declared; whether it is mapped is what the framework checks.
- The list and the rules were written after the results were known. The rules read no reply, and the list is the same over the inputs of every run, but for the names of the queries of `matrix` in version 1.

# Findings: queries of published benchmarks

71 queries of FIBEN (39), LDBC SNB (22) and SEDE (10), written in Dapper, into the five other frameworks: 90 cells of one query each in `schema`, one attempt a cell. The queries were written by others and admitted by rules that look at no producer.

**The three producers cannot be told apart in correctness: 87, 87 and 89 of 90. Every error is loud. What differs is the price.**

| | Better is | Tool 2.5.1 | Fable 5.2 | Opus 5.6 |
|---|---|---|---|---|
| Correct cells, of 90 | more | 87 | 87 | 89 |
| Silent errors | fewer | 0 | 0 | 0 |
| Rejected by the framework | fewer | 1 | 3 | 1 |
| Not delivered | fewer | 2 | 0 | 0 |
| Hours of requests | fewer | 0.02 | 2.62 | 1.16 |
| USD at the list price | fewer | under 0.001 | 46.67 | 13.47 |

Differences in percentage points, with 95 % bootstrap intervals over inputs: tool minus Fable 5.2 0.0 [-5.7, 5.6], tool minus Opus 5.6 -2.2 [-6.9, 2.1], Fable 5.2 minus Opus 5.6 -2.2 [-5.7, 0.0].

## The errors

| Cell | Who | Cause |
|---|---|---|
| `fiben-q199` into Hibernate | both models | a join over the entity `POSTALADDRESS`, whose name is also an attribute; Hibernate resolves the attribute first |
| `fiben-q137` into NHibernate | Fable 5.2 | the type name `AnsiStringFixedLength`, which NHibernate does not know in a mapping and looks for as a class of the project |
| `ldbc-ic5` into EclipseLink | Fable 5.2 | JPQL that EclipseLink does not parse |
| `sede-s1083024` into NHibernate | tool | HQL that NHibernate refuses |
| `sede-s64855` into NHibernate, `sede-s691445` into MyBatis | tool | no query delivered |

- **No cell is wrong for the tool and for a model.** One of the two would have been right in all 90, and since every error is loud, a user sees which one to replace. [`2026-12-27-subscription-after-tool`](../2026-12-27-subscription-after-tool/findings.md) made that a process.
- **Two causes recur in inputs written by others.** The name that is both an attribute and an entity is the trap of `adversarial-model/Dapper-Hibernate-M1`, so that trap is not contrived. The same type name also stops five of six replies of Claude Haiku 5.5 at `cofoundry-EFCore` into NHibernate ([`2026-12-17-headline`](../2026-12-17-headline/findings.md)).
- **The tool's three errors are all in SEDE**, 3 of its 10 cells. It has all 80 cells of LDBC and FIBEN.

## Two models with published weights

DeepSeek V4.1 Flash 1214 and Qwen4-35B-A3B joined the run on 2026-12-30 over `api`, through OpenRouter, each pinned to one host, one attempt a cell. Their numbers are pooled with none of those above: another channel, another week.

**These two can be told apart from the three above: 69 and 46 of 90 against 87 to 89. They also make the first silent errors of the population, two each.**

| | Better is | DeepSeek V4.1 Flash | Qwen4 |
|---|---|---|---|
| Correct cells, of 90 | more | 69 | 46 |
| **Silent errors** | **fewer** | 2 | 2 |
| Not compiled, rejected or not delivered | fewer, but better than silent | 19 | 42 |
| FIBEN, of 50 | more | 45 | 30 |
| LDBC SNB, of 30 | more | 15 | 9 |
| SEDE, of 10 | more | 9 | 7 |
| Hours of requests | fewer | 1.49 | 4.48 |
| USD at the list price | fewer | 0.35 | 0.64 |

Correct cells, in percentage points: Fable 5.2 minus DeepSeek V4.1 Flash +20.0 [9.9, 30.6], Opus 5.6 minus DeepSeek V4.1 Flash +22.2 [12.1, 32.2], DeepSeek V4.1 Flash minus Qwen4 +25.6 [16.5, 34.9].

- **Three of the four silent errors are one query.** `fiben-q186` has a `NOT IN` whose subquery selects a column of the outer query; DeepSeek V4.1 Flash into NHibernate and Qwen4 into Hibernate and NHibernate select the inner one, 97 rows for 42, and both reports of Qwen4 state that the meaning is kept. The fourth is `fiben-q3` of DeepSeek V4.1 Flash into EF Core, grouped by a constant, which returns no row over an empty set where the source returns one.
- **Qwen4 names a query class as its method in 17 of its 45 replies into EF Core and NHibernate**, which C# does not compile; it has 2 of 19 cells into EF Core. Three more replies into EF Core are empty.
- **NHibernate is the weak target of both:** 15 and 6 of 26 cells, against 18 of 19 each into MyBatis.
- **LDBC is the hard set:** half of its 30 cells for DeepSeek V4.1 Flash, where the tool and the Claude models have all or all but one.

## Limits

One source framework, Dapper, and one query a cell: no mapping of relations and no second query to get wrong. The absence of silent errors is a result of these inputs; the same models make 23 and 7 of them in 111 hard items ([`2026-12-23-subscription`](../2026-12-23-subscription/findings.md)). The queries come from catalogs the tool itself serves as examples, which favours it (`inputs/README.md`). The queries are public.

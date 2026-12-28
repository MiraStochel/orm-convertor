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

## Limits

One source framework, Dapper, and one query a cell: no mapping of relations and no second query to get wrong. The absence of silent errors is a result of these inputs; the same models make 23 and 7 of them in 111 hard items ([`2026-12-23-subscription`](../2026-12-23-subscription/findings.md)). The queries come from catalogs the tool itself serves as examples, which favours it (`inputs/README.md`). The queries are public.

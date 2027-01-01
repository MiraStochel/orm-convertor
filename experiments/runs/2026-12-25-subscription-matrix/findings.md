# Findings: ordinary queries, one category at a time

187 inputs of 58 categories of queries, each from the source frameworks that can state it, 232 cells of one query each in `schema`, over all 30 directions, one attempt a cell: the tool 2.5.1 and Claude Fable 5.2.

**On ordinary queries both are complete: the tool 232 of 232, Fable 5.2 231 of 232. The one error is silent.**

| | Better is | Tool 2.5.1 | Fable 5.2 |
|---|---|---|---|
| Correct cells | more | 232/232 | 231/232 (99.6 %, interval 98.7 to 100 %) |
| Silent errors | fewer | 0 | 1 |
| Hours of requests | fewer | 0.06 | 5.94 |
| USD at the list price | fewer | under 0.001 | 111.41 |

- **The tool's full score is no surprise and no evidence of its reach.** The categories are those it claims to translate, and its own tests cover them. The informative number is the model's: the subset the tool was built for is one a strong model translates too.
- **Hardness is not in the constructs.** The same model has 39 of 57 attempts in `adversarial-model` ([`2026-12-25-subscription-attempts`](../2026-12-25-subscription-attempts/findings.md)). What separates the two populations is whether a framework behaves otherwise than its syntax suggests.
- **A smaller model is not complete here:** Claude Haiku 5.5 has 644 of 696 attempts over the same 232 pairs ([`2026-12-17-headline`](../2026-12-17-headline/findings.md)), under protocol version 1 and prompts that named the category.

## The error

`QuantifiedComparisonOverAll`, from EF Core into EclipseLink. The report states as a fact that EF Core adds no null compensation to `All(a < b)`, and the JPQL is written on it. The reference rows say otherwise: a row whose compared column is `NULL` falsifies the `All` in EF Core. The belief is stated clearly, and it is wrong, so a reader of the report is misled rather than warned. Claude Haiku 5.5 makes silent errors in the same cell.

## Time and cost by target

A median of 34 seconds into Dapper, 55 into EF Core, 63 into MyBatis, 92 into NHibernate, 112 into Hibernate and 121 into EclipseLink: a target that needs the mapping written out takes longer than one that takes SQL. A cell costs 0.48 USD on average.

## Limits

One attempt a cell and one query an input. The references are verified against stored expected results that predate the experiment. The queries were written for the tool's tests, over one small schema.

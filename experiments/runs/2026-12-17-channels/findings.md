# Findings: a range of models over the same cells

42 cells in `schema`: the tool 2.5.0, Claude Sonnet 5.5 over the API, Claude Opus 5.5 and Claude Fable 5.2 over a subscription, and Qwen3.5-9B on the measuring machine. Three attempts a cell, one of the tool and of Qwen3.5-9B. Protocol version 1, with its prompts and its looser rubric (see [`2026-12-17-headline`](../2026-12-17-headline/findings.md)). Intervals are 95 % bootstrap intervals over inputs, in percentage points.

**A larger model has more hard cells right, but none comes near the tool there, and most of their errors are silent. A model small enough for a laptop is no alternative.**

## The producers with every cell

**More is better** for correct attempts and items, **fewer** for silent errors.

| Population | | Tool 2.5.0 | Sonnet 5.5 | Opus 5.5 |
|---|---|---|---|---|
| `adversarial-model` | correct attempts | 18/19 | 21/57 | 27/57 |
| | correct items | 107/111 | 186/333 | 217/333 |
| | silent errors | 0/111 | 95/333 | 76/333 |
| `adversarial-tool` | correct attempts | 1/9 | 26/27 | 27/27 |
| `external`, to level 3 | correct attempts | 10/10 | 27/30 | 27/30 |
| `untranslatable` | silent errors | 0/27 | 8/81 | 8/81 |

Correct attempts in `adversarial-model`: tool minus Sonnet 5.5 +57.9 [36.8, 77.2], tool minus Opus 5.5 +47.4 [26.3, 68.4], Opus 5.5 minus Sonnet 5.5 +10.5 [-5.3, 28.1].

- **All six failures of Sonnet 5.5 and Opus 5.5 on real projects are one error.** Every attempt of both at `keycloak-Hibernate` into NHibernate gives the column `SALT` the type `Binary`, a name NHibernate does not know in a mapping and looks for as a class of the project. The whole mapping is refused. The run's verdicts hold no reason; a later judging of the same replies gives it. Two models and six attempts with one wrong name: a repeated attempt would not have shown it, the framework does at once.
- **The next generation is better on the same cells.** Opus 5.6 has 39 of 57 attempts in `adversarial-model` ([`2026-12-25-subscription-attempts`](../2026-12-25-subscription-attempts/findings.md)) against 27 of Opus 5.5. The prompts and the rubric changed between the runs, so the size of the step is not measured.

## Qwen3.5-9B, 36 cells

| | Better is | |
|---|---|---|
| Correct attempts | more | 0/36 |
| Correct items | more | 15/180 |
| Silent errors | fewer | 27/180 |
| Hours | fewer | 16.4 |

Most replies do not get as far as rows: the framework or the compiler refuses them. The 6 longest prompts do not fit the machine. It costs 0.10 USD of electricity and more time than any other producer.

## Fable 5.2, 20 of 126 attempts

19 of the 20 are correct, with 1 silent error. **They are no estimate of the model:** the usage window ended the run after 17 cells, 7 of `adversarial-model`. They were easier than the rest: Opus 5.5 has 14 of 21 attempts on them and 27 of 57 on all 19. Complete numbers of Fable 5.2 are in the runs of version 2.

## Time and cost

**Fewer is better.** Over the 126 attempts Sonnet 5.5 takes 3.1 hours and 23.45 USD, Opus 5.5 5.4 hours and 58.20 USD, at the list price.

## Limits

The hard inputs are chosen for what models get wrong. The channels differ: one model over the API, two through a client that adds a context of its own, so a difference between them is not one of the models alone. `external` had no items; judged later over tables with rows ([`analyses/2026-12-28-content`](../../analyses/2026-12-28-content/findings.md)), 11 of 21 correct attempts of Sonnet 5.5 and 14 of 21 of Opus 5.5 over five of the projects have every query right. The items with other rows were read by two agents running Opus 5.5, one of the measured models, and by no person.

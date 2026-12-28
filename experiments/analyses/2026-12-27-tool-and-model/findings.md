# Findings: the tool together with a model, and a model compared with itself

Two analyses of committed runs of version 2, chosen and computed after their results were known. No request was made for them. [`Analysis.cs`](Analysis.cs) prints every number of the first two tables from `items.tsv` and the normalized verdicts:

```sh
dotnet run analyses/2026-12-27-tool-and-model/Analysis.cs
```

The tool is ORMorpher `2.5.1`, the models are Claude Opus 5.6 and Claude Fable 5.2 through Claude Code at `high`, the variant is `schema`. The numbers carry no intervals.

## 1. The tool first, the model where the tool is wrong

An item is the tool's where the tool's is correct, and the model's otherwise. More correct items are better, fewer silent errors are better.

| Population (run) | Items | Tool alone: correct | Opus 5.6 alone: correct, silent | Tool, then Opus 5.6 | Fable 5.2 alone: correct, silent | Tool, then Fable 5.2 | Items taken from the model |
|---|---|---|---|---|---|---|---|
| `adversarial-model`, three attempts (`2026-12-25-subscription-attempts`) | 333 | 321 | 282, 33 | **329, 4** | 284, 40 | **333, 0** | 12 |
| `adversarial-model`, one attempt (`2026-12-23-subscription`) | 111 | 107 | 94, 7 | **107, 0** | 85, 23 | **107, 4** | 4 |
| `adversarial-tool` (`2026-12-23-subscription`) | 42 | 4 | 42, 0 | **42, 0** | 42, 0 | **42, 0** | 38 |
| `external` (`2026-12-23-subscription` and `2026-12-24-subscription-external`) | 65 | 44 | 65, 0 | **65, 0** | 65, 0 | **65, 0** | 21 |
| `benchmark` (`2026-12-24-subscription-benchmark`) | 90 | 87 | 89, 0 | **90, 0** | 87, 0 | **90, 0** | 3 |
| `untranslatable`, three attempts (`2026-12-25-subscription-attempts`) | 81 | 30 | 38, 0 | **38, 0** | 34, 6 | **34, 6** | 51 |

- **The two fail in different places.** The tool made no silent error in any of these runs, and a model translates what the tool refuses, except for the inputs that hold too little for anyone. The combination is at least as good as the better of the two in every row.
- **The gain over `adversarial-model` is the tool's.** The inputs were chosen for what models get wrong, and the tool translates 107 of the 111 items. All silent errors that remain are in the four items of `NHibernate-Dapper-M1` that the tool does not deliver.
- **It is an upper bound.** The items were picked by the verdict of the judge. A user sees a query that is missing or fails when it runs, and finds one that returns other rows only through the records of the tool. The parts never ran together either: the model translated the whole input, not a query to fit the classes the tool wrote. [`2026-12-27-subscription-after-tool`](../../runs/2026-12-27-subscription-after-tool/findings.md) made both as one process with Fable 5.2 and one attempt a cell, and reached the bound.

## 2. Three attempts of one model compared with each other

`2026-12-25-subscription-attempts`, three attempts a cell. A user without a reference can run the attempts and compare their rows. The question is how many silent errors this shows.

| `adversarial-model`, 111 items | Better is | Opus 5.6 | Fable 5.2 |
|---|---|---|---|
| Items whose attempts return different rows | - | 21 | 18 |
| of these, without any correct attempt | fewer | 0 | 2 |
| Silent errors in the three attempts | fewer | 33 | 40 |
| in items whose attempts differ: **the comparison shows them** | more | 15 (45 %) | 22 (55 %) |
| in items whose attempts agree: **it hides them** | fewer | 18 | 18 |
| Items on whose wrong rows all three attempts agree | fewer | 6 | 6 |
| Items correct in the majority of the attempts | more | 95 | 94 |
| Items correct in one attempt, mean of the three | more | 94.0 | 94.7 |

- **Comparing shows about half of the silent errors.** The rest is a wrong belief that every attempt holds: for Opus 5.6 the six `HAVING` queries into EclipseLink, for Fable 5.2 three of them and three queries of `Hibernate-NHibernate-M1`.
- **A majority vote gains nothing.** It gives 95 and 94 correct items against a mean of 94.0 and 94.7 for one attempt: where the attempts differ, the majority is right on 12 of 21 items of Opus 5.6 and on 7 of 18 of Fable 5.2. The comparison is a warning, not a repair.
- **It costs three times one attempt.** The variant `caution` removed 15 of the 33 silent errors of Opus 5.6 at about 15 % more cost ([`2026-12-27-subscription-caution`](../../runs/2026-12-27-subscription-caution/findings.md)).
- **It is no help over `untranslatable`.** All six silent errors of Fable 5.2 there are in items whose attempts agree.
- A user who can run the source compares with its rows instead, which shows every one of these errors.

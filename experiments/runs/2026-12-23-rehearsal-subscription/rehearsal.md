# Rehearsal 2026-12-23-rehearsal-subscription

Filled by hand once every row of the rehearsal is made and judged and `summary.md` is written. `exp run init --rehearsal` reads it before a reported run: the decision is `go` or `no-go`, the date has the form 2026-12-24, and no section stays as it is here.

The three sections were drafted by an assistant (Claude Opus 5.6) from the files of the run. The decision and its date are a person's.

| | |
|---|---|
| Decision | go |
| Date | 2026-12-23 |

## What was read

- The ledger: 8 rows, all `ok`, two of them after a refused request.
- The 16 verdicts and the status of every item. As received and after normalization they agree.
- The report of each of the four replies of Claude Fable 5.2, the feedback in the repair prompt, and the list of the excerpts in the prompt of `docs`. The code of the replies was not read.

## What was found

- **Producer file:** Claude Code 2.1.357 has another header than 2.1.353, and the suffix of its version differs between a prompt of the first round and a prompt of `repair` (`e57`, `90f`). Both hashes were missing, so two attempts were refused.
- No defect of a prompt, an input, a judge or a driver.
- `few-shot` (Dapper to NHibernate): 7 of 7 items agree. `docs` (Dapper to Hibernate): 1 of 1. `schema` (`untranslatable/EFCore-Dapper-U1`): 3 of 7, the four traps do not agree, as the population intends.
- `repair` of that cell: the same 3 of 7. `FindFirstOpenOrders` went from failed to other rows, and the report names the guesses.
- `docs`: several of the 15 excerpts share only words with the input (literals of dates, testing), as `METHODOLOGY.md` 11 says of the retrieval.
- Six requests, two of them refused: 23 minutes and 6.16 USD at the list price, about 2 % of the weekly window of Fable 5.2.
- Not rehearsed: `external`, the targets EFCore, EclipseLink and MyBatis, and an attempt long enough to meet a bound of a usage window.

## What was changed

The two hashes are in `measuredContext` of `producers/claude-fable-5-2-subscription.json`, and the two refused attempts were made again and accepted.

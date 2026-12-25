# Rehearsal 2026-12-25-rehearsal-subscription-opus

Filled by hand once every row of the rehearsal is made and judged and `summary.md` is written. `exp run init --rehearsal` reads it before a reported run: the decision is `go` or `no-go`, the date has the form 2026-12-24, and no section stays as it is here.

The three sections were drafted by an assistant (Claude Fable 5.2) from the files of the run. The decision and its date are a person's, given beforehand for a rehearsal in which every row is accepted and judged and no defect is found.

| | |
|---|---|
| Decision | go |
| Date | 2026-12-25 |

## What was read

- The ledger: 8 rows, all `ok`, one of them after the control request that measured the context; one row of `repair` carried for the tool.
- The 16 verdicts and the status of every item. As received and after normalization they agree.
- The report of each of the four replies of Claude Opus 5.6, the feedback in the repair prompt, and the captured request of every attempt, field by field. The code of the replies was not read.

## What was found

- No defect of a prompt, an input, a judge or a driver.
- **Producer file:** the context of Claude Code 2.1.357 beside a request for Claude Opus 5.6 is four blocks of 1935 characters. The header and its form beside a prompt of `repair` are those measured for Claude Fable 5.2; the block of the environment differs, because it names the model and its knowledge cutoff.
- `few-shot` (Dapper to NHibernate): 7 of 7 items agree. `docs` (Dapper to Hibernate): 1 of 1. `schema` (`untranslatable/EFCore-Dapper-U1`): 3 of 7, the four traps do not agree, as the population intends.
- `repair` of that cell: the same 3 of 7. `FindFirstOpenOrders` went from failed to other rows, and the report marks the guesses as unverified.
- Every report names, as context of the interface, a note on writing speed or on time estimates. No captured request holds such a text: `system` has the two measured blocks, `messages` the two measured blocks and the prompt. What reaches the model beyond the request of the client is outside the capture.
- Four requests and the control request: 4.6 minutes and 0.91 USD at the list price. An attempt took 34 to 67 seconds and wrote 4 800 to 9 200 output tokens. The usage windows the attempts report: `five_hour` and `seven_day`, the second at 51 %.
- Not rehearsed: `external`, `benchmark`, the targets EFCore, EclipseLink and MyBatis, and an attempt long enough to meet a bound of a usage window.

## What was changed

`measuredContext` of `producers/claude-opus-5-6-subscription.json` holds the five hashes: the header beside a prompt of the first round and beside one of `repair`, and the three other blocks. The refused control request was made again and accepted.

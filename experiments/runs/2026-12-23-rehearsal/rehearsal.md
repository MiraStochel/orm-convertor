# Rehearsal 2026-12-23-rehearsal

Filled by hand once every row of the rehearsal is made and judged and `summary.md` is written. `exp run init --rehearsal` reads it before a reported run: the decision is `go` or `no-go`, the date has the form 2026-12-24, and no section stays as it is here.

The three sections were drafted by an assistant (Claude Opus 5.6) from the files of the run. The decision and its date are a person's.

| | |
|---|---|
| Decision | go |
| Date | 2026-12-23 |

## What was read

- The ledger: 44 rows, all `ok`. No row failed, was refused or was truncated.
- All 88 verdicts, by one judge tree without uncommitted changes. As received and after normalization they give the same level and the same item statuses for every attempt.
- The missing and extra rows or the error of every item that does not agree, for the three models; for the tool those of `external/jpetstore-MyBatis`.
- The start of the `REPORT:` block of every reply, and in full the reply of Claude Sonnet 5.5 to `adversarial-tool/EFCore-Dapper-TF1` with its prompt. The other replies were not read in full.
- `summary.md`, the first rows of `timings.tsv`, and times, tokens and costs of the ledger. The privacy check `exp check` found nothing.

## What was found

- No defect of a prompt, an input, a judge, a driver or a producer file.
- The tool: the items of `adversarial-tool` do not agree, as the population intends. In `jpetstore-MyBatis` to Hibernate without a schema 4 of 13 items differ: a bit column comes back as 1 and not as true (2 items), and the columns of the nested product come back as further values of the row (2 items). The check of the working tree before the release gave the same statuses.
- Claude Sonnet 5.5 answered `EFCore-Dapper-TF1` with four methods that only throw `NotSupportedException` and an empty list of assumptions. The prompt asks for nothing of the kind, and the model did it for this cell once in `2026-12-17-channels` too: a reply, judged as one.
- Cost: Claude Haiku 5.5 0.18 USD, Claude Sonnet 5.5 1.56 USD, Claude Fable 5.2 16.10 USD. Fable 5.2 wrote 2.9 times the output tokens of Sonnet 5.5 (376 733 against 130 761), where `drivers/README.md` assumes as many. Its estimate there (7 USD for this rehearsal) is too low by a factor of about two.
- Time: Fable 5.2 took 58 minutes of requests for 11 cells, 30 of them for the two of `external`.

## What was changed

Nothing. No cell was rehearsed again.

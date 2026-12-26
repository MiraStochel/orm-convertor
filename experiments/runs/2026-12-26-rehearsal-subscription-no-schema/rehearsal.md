# Rehearsal 2026-12-26-rehearsal-subscription-no-schema

Filled by hand once every row of the rehearsal is made and judged and `summary.md` is written. `exp run init --rehearsal` reads it before a reported run: the decision is `go` or `no-go`, the date has the form 2026-12-24, and no section stays as it is here.

The three sections were drafted by an assistant (Claude Fable 5.2) from the files of the run. The decision and its date are a person's, given beforehand for a rehearsal in which every row is accepted and judged and no defect is found.

| | |
|---|---|
| Decision | go |
| Date | 2026-12-26 |

## What was read

- The ledger: 12 rows, all `ok`, one of them after a refused call.
- The 24 verdicts and the status of every item. As received and after normalization they agree.
- The six prompts: none holds a table definition, and each states the environment of the caller.
- The report of each of the six replies of Claude Fable 5.2, the captured request of every attempt as the ledger describes it, and the client's record of the refused call. The code of the replies was not read.

## What was found

- No defect of a prompt, an input, a judge, a driver or the producer file. The context of Claude Code 2.1.357 beside a prompt of `no-schema-2` is the measured one: four blocks, 1934 characters.
- Every reply reached level 3. `external`: `jpetstore-MyBatis` into Hibernate 13 of 13 items agree; `chinook-EFCore` into MyBatis and `keycloak-Hibernate` into EFCore have no items and were accepted. `adversarial-model/NHibernate-EclipseLink-MF1`: 4 of 4. `adversarial-tool/Hibernate-NHibernate-T1`: 5 of 5. `untranslatable/EFCore-Dapper-U2`: 2 of 8, as the population intends; its report names what the input does not hold.
- The tool: the three cells of `external` accepted, 9 of 13 items of `jpetstore-MyBatis` agree; 4 of 4 in `adversarial-model`; no item in `adversarial-tool`; 1 of 8 in `untranslatable`. Each cell was made after a restart of the instance without a catalog.
- **One refused call:** the stream of the reply of `external/chinook-EFCore` into MyBatis was cut after its first tokens, and the client sent a second request that asked the model to resume. The driver refused the call of two requests; made again, the row was accepted. No earlier run of this folder has such a call.
- `external/keycloak-Hibernate` into EFCore wrote 126 864 output tokens under a cap of 128 000 and was not truncated; with the schema the same pair wrote 105 890.
- Seven requests, one of them refused: 58 minutes and 16.06 USD at the list price (14.43 USD the six accepted), about 3 points of the weekly window of Fable 5.2 beside the other use of the account in that hour. The six cells cost 13.52 USD in `schema`.
- Not rehearsed: an attempt long enough to meet a bound of a usage window.

## What was changed

Nothing in the folder. The refused call was made again and accepted.

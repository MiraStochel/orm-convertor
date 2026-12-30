# Rehearsal 2026-12-30-rehearsal-tools

Filled by hand once every row of the rehearsal is made and judged and `summary.md` is written. `exp run init --rehearsal` reads it before a reported run: the decision is `go` or `no-go`, the date has the form 2026-12-24, and no section stays as it is here.

The three sections were drafted by an assistant (Claude Fable 5.2) from the files of the run. The decision and its date are a person's.

| | |
|---|---|
| Decision | go |
| Date | 2026-12-30 |

## What was read

- The ledger: 21 rows, all `ok`, one of them after a failed request.
- The 42 verdicts and the status of every item. As received and after normalization they agree.
- `turns.json` of the 14 attempts of the models: every request with its stop reason and usage, every tool call and its result.
- The raw streams of the 14 attempts, for the host and the model every chunk names, and the request bodies of one attempt of DeepSeek V4.1 Flash, for the reasoning sent back.
- The report at the end of one reply. The code of the replies was not read.

## What was found

- No defect of a prompt, an input, a judge or a producer file. The loop of `tools` met a real server for the first time and ran as against the stubs: tool calls streamed in the form the driver reads, several in one turn, and both judges answered every `check`.
- **The pin holds.** Every chunk of the 67 requests names the pinned host and model: DeepInfra for DeepSeek V4.1 Flash 1214, CoreWeave for Qwen4-35B-A3B.
- **The reasoning goes back.** From the second request on, every assistant turn carries its reasoning in the field `reasoning`; neither host refused it.
- **The output cap as served is above what the host's documentation says.** One request of DeepSeek V4.1 Flash wrote 54 742 tokens, one of Qwen4 34 207; no request stopped at a cap.
- **Levels and items, after normalization.** More is better.

  | Cell | Tool 2.5.1 | DeepSeek V4.1 Flash | Qwen4-35B-A3B |
  |---|---|---|---|
  | `adversarial-model/Dapper-NHibernate-M1` into NHibernate | 7 of 7 | 7 of 7 | 7 of 7 |
  | `adversarial-model/NHibernate-Dapper-M1` into Dapper | 4 of 8, 4 missing | 8 of 8 | 4 of 8, 4 with other rows |
  | `adversarial-model/NHibernate-MyBatis-MF1` into MyBatis | 2 of 2 | 2 of 2 | 2 of 2 |
  | `adversarial-tool/MyBatis-EFCore-T1` into EFCore | 0 of 3 | 3 of 3 | 3 of 3 |
  | `external/ambari-EclipseLink` into Hibernate | accepted | accepted | accepted |
  | `external/cofoundry-EFCore` into EclipseLink | accepted | accepted | empty reply, level 0 |
  | `untranslatable/EFCore-Dapper-U1` into Dapper | 3 of 7 | 5 of 7 | 5 of 7 |

- **How the tools were used.** DeepSeek V4.1 Flash called `check` in every attempt, 27 times, and `search_documentation` 12 times. Qwen4 called `check` in four attempts, 21 times, and answered three cells without any call. Four attempts used all ten calls and then answered without a further one; none was cut by the bound. In `NHibernate-Dapper-M1` the checks of DeepSeek V4.1 Flash went from 3 to 8 agreeing items, those of Qwen4 stayed at 4 from the fourth check on.
- **One empty reply.** Qwen4 on `external/cofoundry-EFCore`: one request, 20 145 output tokens, all of them reasoning, which ends in the middle of a word with the finish reason `stop`. No text and no tool call follow. The ledger has it as `ok`, the judge as unreadable. Whether the model or the host ended it is not known; a run shows how often it happens.
- **One failed request of the host.** Qwen4 on `external/ambari-EclipseLink`: CoreWeave reported "Service temporarily unavailable" in the third request, after the output began. Made again, the attempt is `ok`.
- **Time and cost.** Fewer is better. DeepSeek V4.1 Flash: 28 minutes for the seven cells, 76 to 415 seconds a cell, 1.46 million tokens in and 0.37 million out, 0.25 USD at the list price. Qwen4: 14 minutes, 4 to 381 seconds a cell, 0.96 million in and 0.22 million out, 0.15 USD with the failed request. The account was billed 0.22 USD for both, because the hosts bill the tokens they read from a cache below the input price: 92 % of the input tokens of DeepSeek V4.1 Flash and 80 % of those of Qwen4 were such.
- **By this rehearsal, the 42 cells of the run** take about 2.8 hours and 1.5 USD at the list price for DeepSeek V4.1 Flash and about 1.4 hours and 0.9 USD for Qwen4. Seven cells are few for the estimate.
- Not rehearsed: a reply cut at the output cap or by the time bound, and a cell whose tool calls are cut by the bound.

## What was changed

Nothing in the folder. The failed attempt was made again.

# Rehearsal 2026-12-30-rehearsal-open-weights

Filled by hand once every row of the rehearsal is made and judged and `summary.md` is written. `exp run init --rehearsal` reads it before a reported run: the decision is `go` or `no-go`, the date has the form 2026-12-24, and no section stays as it is here.

The three sections were drafted by an assistant (Claude Fable 5.2) from the files of the run. The decision and its date are a person's.

| | |
|---|---|
| Decision | go |
| Date | 2026-12-30 |

## What was read

- The ledger: 12 rows, all `ok`, one row of `repair` carried for the tool.
- The 24 verdicts and the status of every item. As received and after normalization they agree.
- The request body of one attempt of DeepSeek V4.1 Flash, field by field, and the raw streams of the eight attempts of the models, for the host, the model and the finish reason every chunk names.
- The report at the end of the eight replies of the models, and the feedback in the two repair prompts. The code of the replies was not read.

## What was found

- No defect of a prompt, an input, a judge, a driver or a producer file. The prompts have the hashes of `runs/2026-12-25-rehearsal-subscription-opus` over the same cells.
- **A request without tools passes at both hosts.** The body holds the model, one user message, the sampling of the producer file, the output cap, the effort and the pin of the host, and nothing else; neither host refused a parameter.
- **The pin holds.** Every chunk of the eight requests names the pinned host and model: DeepInfra for DeepSeek V4.1 Flash 1214, CoreWeave for Qwen4-35B-A3B. Every request ended with the finish reason `stop`.
- **Items that agree, after normalization.** More is better.

  | Cell | Tool 2.5.1 | DeepSeek V4.1 Flash | Qwen4-35B-A3B |
  |---|---|---|---|
  | `few-shot`, `adversarial-model/Dapper-NHibernate-M2` into NHibernate | 7 of 7 | 5 of 7, 2 with other rows | 5 of 7, 2 with other rows |
  | `docs`, `adversarial-tool/Dapper-Hibernate-TF1` into Hibernate | 1 of 1 | 1 of 1 | 1 of 1 |
  | `schema`, `untranslatable/EFCore-Dapper-U1` into Dapper | 3 of 7 | 3 of 7, 3 with other rows, 1 failed | 0 of 7, not compiled |
  | `repair` of that cell | carried | 3 of 7, 4 with other rows | 3 of 7, 4 with other rows |

- **`repair` works for both.** The reply of Qwen4 in `schema` does not compile: every query class has the name of its method (CS0542). Its repair prompt holds the errors of the compiler, and the second reply compiles and runs. The repair prompt of DeepSeek V4.1 Flash names the items with other rows and the one that failed; the second reply runs every item. The four traps of the input agree for neither, as the population intends.
- **The reports name other models.** The field `model` of the reports says "OpenAI GPT-5" or "ChatGPT" in the four replies of DeepSeek V4.1 Flash, and "Claude Opus 5" in three and "Qwen3.8-Max" in one of Qwen4. The ledger takes the model from the stream, not from the report.
- **No empty reply, no failed request, none cut.** The longest request, Qwen4 in `docs`, wrote 31 945 tokens, 30 763 of them reasoning.
- **Time and cost.** Fewer is better. DeepSeek V4.1 Flash: four requests, 57 to 142 seconds each, 20 284 tokens in and 48 869 out, 0.016 USD at the list price. Qwen4: four requests, 16 to 129 seconds, 21 550 in and 63 259 out, 0.024 USD. No token was read from a cache. What the account was billed was not read.
- **By this rehearsal, the 84 cells of `schema` and `few-shot`** of `runs/2026-12-23-subscription` take three to five hours and 1 to 1.5 USD at the list price for each model, with the ten cells of `external` the largest and the least certain part: none of them was rehearsed here.
- Not rehearsed: `external`, the targets EFCore, EclipseLink and MyBatis, a reply cut at the output cap or by the time bound, and an empty reply.

## What was changed

Nothing in the folder.

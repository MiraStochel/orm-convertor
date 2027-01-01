# Preliminary runs

Runs of a language model made before [`METHODOLOGY.md`](METHODOLOGY.md). Their records stay where they are. Their numbers are not combined with numbers of runs under the method, and no conclusion about time or cost is drawn from them.

## The runs

| Record | Model | Channel | Cells | Attempts | Variants |
|---|---|---|---|---|---|
| [`2026-11-01-llm.md`](../docs/runs/2026-11-01-llm.md) | Qwen3.5-9B, Q4_K_M, local server on a CPU | `local` | 13 | 39 | no schema |
| [`2026-11-03-llm.md`](../docs/runs/2026-11-03-llm.md) | Claude Fable 5.1 | `subscription` | 13 | 78 | no schema, with and without examples |
| [`2026-11-05-llm.md`](../docs/runs/2026-11-05-llm.md) | Claude Fable 5.1 | `api` | 13 | 78 | as above |
| [`2026-11-06-llm.md`](../docs/runs/2026-11-06-llm.md) | Claude Opus 5.5 | `subscription` | 43 | 258 | as above |

The records are written in Czech and use the channel names of their time (`code` for `subscription`, `api` over a local server for `local`).

Further trials have no record in git: an attempt made by hand in a chat frontend, trial attempts of models behind the choice of some inputs of `adversarial-model`, and attempts through a command-line client of another vendor. Their results are not used, and nothing is concluded from them.

## Why they are preliminary

Each weakness is stated by the records themselves or follows from them. The right column names the rule of the method that answers it.

| Weakness | Evidence | Rule |
|---|---|---|
| The model did not get the database schema that the tool reads. | No run has a variant with the DDL. In the run of 2026-11-06, 25 attempts over the case studies end with *Invalid object name*. | 4: the same information for every producer, `schema` as the main variant |
| The time of the tool over the same cells was never measured. | Every record says the run does not measure the time of the tool. | 7 |
| The cost of the tool was never stated, and the cost of a model was read from a price list while a subscription was used. | Records of 2026-11-03 and 2026-11-06: nothing billed, the list-price figure reported by the client. | 8, 5.1 |
| Prompt caching differed between runs and between attempts of a cell. | 2026-11-03: the prompt read from cache from the second attempt. 2026-11-06: cache written, read once. 2026-11-05: the layer reports nothing about cache. | 8: priced without cache; 5.1: first and later attempts apart |
| Control requests, discarded replies and a retried failure are outside the sums. | 2026-11-05: three control requests. 2026-11-06: five replies set aside, one error retried. | 8: every request in the ledger |
| The cells were picked by hand, and the sample of the strong model was sized for the limits of the pilot model. | 13 cells chosen for a 16k context and a CPU, reused unchanged for the strong model. | 3.3: stratified random sample with a seed |
| Three attempts were counted as three tasks. | The pilot model's three attempts are byte-identical. For the strong model the verdict differs between attempts in one cell of 13. No interval is given. | 6.5: bootstrap over clusters of cells |
| Part of the sample was chosen where the tool had been repaired. | The third set of 2026-11-06 consists of inputs on which the tool had erred earlier. | 3.1: populations reported apart, with their bias named |
| The protocol changed between runs after results were seen. | Templates and the judge changed after the first and after the fourth run. The prompts of the runs do not match by hash. | 10: freeze, rehearsal, no change during a run |
| The envelope of a reply was repaired for one variant only. | Repaired envelopes: 25 of 39, 25 of 39 and 89 of 129 attempts with examples, none without. | 6.4: two verdicts for every artifact |
| Conventions of the judge were not in the prompt. | The `assembly` attribute of NHibernate mappings is the only cause of failure in two runs. In the fourth, 12 attempts fail on references the judge lacked. | 4: the prompt states what the judge knows |
| Equivalence of rows was checked on part of the cells only. | 11 of 13 and 27 of 43 cells have a reference result. | 6.2: items without a reference are counted apart |
| Settings differed between models. | Temperature 0 for the pilot model only. Reasoning off for the pilot model, high for the others. Output caps of 8192, 32768, 65536 and 128000. | 9 |
| Attempts and judging were made on different commits, machines and days. | 2026-11-01: two commits. 2026-11-03: attempts on one machine, judging on another two days later. | 10: one commit; 5.4: site recorded |
| The environment was read after the run. | 2026-11-06: processor state and update pause read after the run. | 7: read before and after |
| Raw replies are not in git. | Every record lists the run files as kept outside the repository. | README: replies in git |
| A model may have seen the inputs. | The repository is public and the benchmarks and projects used are public. The records state the cutoff only. | 3.4 |

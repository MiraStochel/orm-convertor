# Drivers

| Folder | Content |
|---|---|
| `Exp/` | `exp`, the command line of the pipeline: inputs, cells, run folder, prompts, packages, judging, repair round, the variant `after-tool`, ratings, summary, privacy check |
| `Exp.Tests/` | its tests, over a fixture of two inputs |
| `Attempt/` | the drivers that make the attempts, one per channel, with the loop of tool calls of the variant `tools`. See [`Attempt/README.md`](Attempt/README.md). |
| `Attempt.Tests/` | its tests, against stub servers, a stub client and a stub of the judge |
| `Shared/` | the source files both programs compile: the feedback of a verdict, the start of a judge, and the corpus of the documentation (its manifest, passages, tokens and ranking) |

The two programs exchange only files, in the formats of [`../FORMATS.md`](../FORMATS.md), and share the source files of `Shared/`, compiled into both: `Feedback.cs`, the feedback of a verdict that a repair prompt and the tool `check` show (FORMATS 6.4), `JudgeStart.cs`, how a judge is started from `judge/judges.json`, and `Corpus.cs`, `CorpusPassages.cs`, `CorpusIndex.cs` and `CorpusQuery.cs`, the corpus of the documentation that a prompt of `docs` and the tool `search_documentation` show (FORMATS 4.1). `exp` makes no attempt and sends nothing to a model. It starts two programs: `git`, to read the commit, and the judge, and downloads only the files of the corpus (`exp corpus fetch`).

## Build and test

.NET SDK 10. `exp` uses no package beyond the framework. The tests use xUnit v3. Every project with packages restores from its committed `packages.lock.json`.

```sh
dotnet build experiments/drivers/Exp -c Release
dotnet test experiments/drivers/Exp.Tests -c Release
```

The program is `experiments/drivers/Exp/bin/Release/net10.0/exp` (`exp.exe` on Windows), or `dotnet run --project experiments/drivers/Exp -c Release -- <arguments>`. Below it is written `exp`.

Every command takes two more options:

| Option | Meaning |
|---|---|
| `--root <folder>` | the folder of the experiments. Without it: `EXPERIMENTS_ROOT`, or the first folder that holds `prompts/frameworks.json`, searched upwards from the run folder, from the current folder and from the program. |
| `--date <yyyy-mm-dd>` | the date written into a manifest. Default: today in UTC. |

Exit codes: `0` done, `1` the command found problems and lists them, `2` wrong use or unusable data.

## The commands in the order of a run

The steps are those of [`../METHODOLOGY.md`](../METHODOLOGY.md), section 10. Paths are given from the folder of the experiments.

### 1. Freeze

The runs of `METHODOLOGY.md` 12 and the runs made beside them, as the commands that draw their cells and freeze them. The seed is that of the runs of version 1, so a stratum whose inputs did not change keeps its draw. The runs made, with their folders, are in [`../README.md`](../README.md), *Runs*: of `$models` below Claude Haiku 5.5 was run, and the channels run of version 2 was not made.

```sh
exp inputs check
exp inputs units external/chinook-Dapper
exp corpus fetch
tool=orm-convertor-2-5-1-tool
models=claude-haiku-5-5-api-batch,claude-sonnet-5-5-api-batch,claude-fable-5-2-api-batch

# The lists of cells.
exp sample --populations matrix --all adversarial-model,adversarial-tool,untranslatable \
  --targets all --variants schema,no-schema --quota 1 --seed 20261218 --out work/headline.tsv
exp sample --all external --targets all --variants schema,no-schema --seed 20261218 --out work/external.tsv
exp sample --populations benchmark --targets all --variants schema --quota 5 --seed 20261218 --out work/benchmark.tsv
exp sample --populations external --all adversarial-model,adversarial-tool,untranslatable \
  --targets all --variants schema,few-shot,docs,tools --quota 1 --seed 20261218 --out work/further.tsv

# 1. Rehearsal of the first three runs: made, judged and summarized as below, then rehearsal.md is filled by hand.
exp sample --rehearsal-of work/headline.tsv,work/external.tsv,work/benchmark.tsv --out work/rehearsal.tsv
exp run init runs/<date>-rehearsal --cells work/rehearsal.tsv --protocol 2 --attempts 1 --producers $tool,$models --as-rehearsal

# 2. Headline run.
exp run init runs/<date>-headline --cells work/headline.tsv --protocol 2 --attempts 3 --producers $tool,$models \
  --attempts-of $tool=1 --rehearsal runs/<date>-rehearsal

# 3. External run: the open-source excerpts, jpetstore-MyBatis with its items among them.
exp run init runs/<date>-external --cells work/external.tsv --protocol 2 --attempts 3 --producers $tool,$models \
  --attempts-of $tool=1 --rehearsal runs/<date>-rehearsal

# 4. Benchmark run: needs the data sets (datasets/load.sh); judged while the server judges nothing else.
exp run init runs/<date>-benchmark --cells work/benchmark.tsv --protocol 2 --attempts 3 --producers $tool,$models \
  --attempts-of $tool=1 --rehearsal runs/<date>-rehearsal

# 5. Further variants, with a rehearsal of their own; exp repair after the first round is judged (5a).
exp sample --rehearsal-of work/further.tsv --out work/rehearsal-further.tsv
exp run init runs/<date>-rehearsal-further --cells work/rehearsal-further.tsv --protocol 2 --attempts 1 --producers $tool,$models --as-rehearsal
exp run init runs/<date>-further --cells work/further.tsv --protocol 2 --attempts 3 --producers $tool,$models \
  --attempts-of $tool=1 --rehearsal runs/<date>-rehearsal-further

# 6. Channels run: the cells of schema of the further run.
exp sample --populations external --all adversarial-model,adversarial-tool,untranslatable \
  --targets all --variants schema --quota 1 --seed 20261218 --out work/channels.tsv
exp run init runs/<date>-channels --cells work/channels.tsv --protocol 2 --attempts 3 \
  --producers $tool,qwen3-5-9b-local-64k,claude-fable-5-2-subscription,claude-opus-5-5-subscription,codex-subscription,chatgpt-web \
  --attempts-of $tool=1,qwen3-5-9b-local-64k=1,chatgpt-web=1 --rehearsal <a rehearsal with these producers>

# 7. Subscription runs: one attempt a cell through Claude Code, every variant but tools. docs is a run of its own,
# because the attempts go in random order and a usage window that ends a run leaves every variant of it in part.
exp sample --populations external --all adversarial-model,adversarial-tool,untranslatable \
  --targets all --variants schema,few-shot --quota 1 --seed 20261218 --out work/subscription-schema.tsv
exp sample --populations external --all adversarial-model,adversarial-tool,untranslatable \
  --targets all --variants docs --quota 1 --seed 20261218 --out work/subscription-docs.tsv
exp run init runs/<date>-subscription --cells work/subscription-schema.tsv --protocol 2 --attempts 1 \
  --producers $tool,claude-fable-5-2-subscription --rehearsal runs/2026-12-23-rehearsal-subscription
exp repair runs/<date>-subscription   # once its first round is judged; then attempt make and exp judge again
exp run init runs/<date>-subscription-docs --cells work/subscription-docs.tsv --protocol 2 --attempts 1 \
  --producers $tool,claude-fable-5-2-subscription --rehearsal runs/2026-12-23-rehearsal-subscription
# Another producer of the protocol client over the same cells joins each of these runs (10.1), after a rehearsal of its own.
exp run add-producer runs/<date>-subscription --producers claude-opus-5-6-subscription --attempts 1
exp repair runs/<date>-subscription --producers claude-opus-5-6-subscription   # once its first round is judged
# Three attempts a cell through Claude Code, for the spread between the attempts of a cell.
exp sample --all adversarial-model,untranslatable --targets all --variants schema --seed 20261218 --out work/subscription-attempts.tsv
exp run init runs/<date>-subscription-attempts --cells work/subscription-attempts.tsv --protocol 2 --attempts 3 \
  --producers $tool,claude-fable-5-2-subscription,claude-opus-5-6-subscription --attempts-of $tool=1 \
  --rehearsal runs/2026-12-23-rehearsal-subscription
# matrix through Claude Code, one attempt a cell.
exp sample --populations matrix --targets all --variants schema --quota 1 --seed 20261218 --out work/subscription-matrix.tsv
exp run init runs/<date>-subscription-matrix --cells work/subscription-matrix.tsv --protocol 2 --attempts 1 \
  --producers $tool,claude-fable-5-2-subscription --rehearsal runs/2026-12-23-rehearsal-subscription
# no-schema through Claude Code, one attempt a cell, over the pairs that have schema in the runs above; a rehearsal of its own.
exp sample --all external,adversarial-model,adversarial-tool,untranslatable --targets all --variants no-schema \
  --seed 20261218 --out work/subscription-no-schema.tsv
exp sample --rehearsal-of work/subscription-no-schema.tsv --out work/rehearsal-subscription-no-schema.tsv
exp run init runs/2026-12-26-rehearsal-subscription-no-schema --cells work/rehearsal-subscription-no-schema.tsv --protocol 2 \
  --attempts 1 --producers $tool,claude-fable-5-2-subscription --as-rehearsal
exp run init runs/<date>-subscription-no-schema --cells work/subscription-no-schema.tsv --protocol 2 --attempts 1 \
  --producers $tool,claude-fable-5-2-subscription --rehearsal runs/2026-12-26-rehearsal-subscription-no-schema
exp run add-producer runs/<date>-subscription-no-schema --producers claude-opus-5-6-subscription --attempts 1   # a second model (10.1)

# The effort of a model and the variant caution, three attempts a cell, over the cells of the run with three attempts, which holds
# Opus 5.6 at high in schema for both. Two runs, because every producer of a run gets all of its cells.
opus=claude-opus-5-6-subscription
exp sample --all adversarial-model,untranslatable --targets all --variants schema --seed 20261218 --out work/subscription-effort.tsv
exp sample --all adversarial-model,untranslatable --targets all --variants caution --seed 20261218 --out work/subscription-caution.tsv
exp run init runs/<date>-subscription-effort --cells work/subscription-effort.tsv --protocol 2 --attempts 3 \
  --producers $tool,$opus-low,$opus-medium,$opus-max --attempts-of $tool=1 --no-rehearsal "<reason>"
exp run init runs/<date>-subscription-caution --cells work/subscription-caution.tsv --protocol 2 --attempts 3 \
  --producers $tool,$opus --attempts-of $tool=1 --no-rehearsal "<reason>"

# The variant after-tool: the tool over the cells the subscription runs have in schema, then Fable 5.2 where the tool is not enough.
exp sample --all external,adversarial-model,adversarial-tool,untranslatable --populations benchmark --quota 5 --targets all --variants schema \
  --seed 20261218 --out work/subscription-after-tool.tsv
exp run init runs/<date>-subscription-after-tool --cells work/subscription-after-tool.tsv --protocol 2 --attempts 1 \
  --producers $tool --after-tool claude-fable-5-2-subscription --no-rehearsal "<reason>"
exp after-tool runs/<date>-subscription-after-tool   # once the tool's attempts are made and judged; then attempt make and exp judge again
# A second model of the variant joins the run (10.1) and gets the prompts the run holds.
exp run add-producer runs/<date>-subscription-after-tool --producers claude-opus-5-6-subscription --attempts 1 --after-tool
exp after-tool runs/<date>-subscription-after-tool   # then attempt make and exp judge

# A second vendor, to any of the runs, after a rehearsal of its own.
exp run add-producer runs/<date>-headline --producers gpt-6-2-sol-api --attempts 3
```

The inputs of a run are those of its commit, so the inputs are committed before `exp run init` (`treeClean` of `run.json`). The lists go to `work/`, which git does not hold: `exp run init` copies the cells into the run (`cells.tsv`) and the strata beside them into `sampling` of `run.json`. With one seed the lists share their cells: a stratum keeps its draw whatever the other strata, so the pairs `external` gives with the quota 1 are pairs of the whole of it.

**What the runs cost.** First an estimate in USD at the standard list price, made before the runs of `METHODOLOGY.md` 12; the producers of `api-batch` are billed half of it and wait for the vendor's batches in place of the hours of the last column. Of its three models Claude Haiku 5.5 was run: at the standard list price its headline, external and benchmark runs measured 12, 11 and 2 USD and its further run with `repair` 20, twice the batch costs given below. The columns of Sonnet 5.5 and Fable 5.2 stay estimates. The measured runs follow the table.

| Run | Cells | Attempts of a model | Haiku 5.5 | Sonnet 5.5 | Fable 5.2 | Hours of requests one after another, Haiku / Sonnet |
|---|---|---|---|---|---|---|
| rehearsal | 11 | 11 | 0.1 | 2 | 7 | under 1 |
| headline | 528 | 1 584 | 11 | 93 | 374 | 21 / 13 |
| external | 60 | 180 | 13 | 94 | 375 | 10 / 12 |
| benchmark | 90 | 270 | 2 | 15 | 60 | 3 / 2 |
| rehearsal of the further variants | 16 | 16 | 0.4 | 3 | 12 | under 1 |
| further, first round | 159 | 477 | 12 | 90 | 360 | 13 / 12 |
| further, `repair`, at most | 42 | 126 | 3 | 23 | 93 | 3 / 3 |
| together | | | 42 | 320 | 1 281 | |

- The basis is the ledgers of version 1, by population: Claude Haiku 5.5 wrote 17 800 output tokens an attempt over the headline list (12 400 over `matrix`, 60 000 over `external`, 15 000 to 19 200 over the others) and Claude Sonnet 5.5 15 300 over the channels list (43 600 over `external`, 4 800 to 7 200 over the others). The average of a list is made by its share of `external`, so each population is estimated on its own. The input is the rendered prompts at 2.5 characters a token, as both ledgers give.
- Not measured, and assumed: Sonnet 5.5 over `matrix` at 4 500 output tokens (the ratio of the two models over the adversarial populations), `benchmark` as `matrix`, Fable 5.2 and every other model as Sonnet 5.5, and an attempt of `tools` as one request, which its loop makes more. The rehearsal corrects the figures before the freeze: its ledger has the tokens of every producer.
- Fable 5.2 with one attempt a cell (`--attempts-of claude-fable-5-2-api-batch=1`) costs a third. GPT-6.2 Sol has the prices of Sonnet 5.5; its tokens are unknown.
- **Subscription runs of Fable 5.2**, one attempt a cell, measured in `runs/2026-12-23-subscription`: `schema` and `few-shot`, 84 cells, took 8.4 hours of requests and about 36 % of its weekly usage window, 150 USD at the list price for the attempts kept and 168 with the requests made again. A five-hour window holds about two and a half hours of requests. Its `repair`, 13 second requests, took 0.9 hours, about 3 % and 17 USD. `docs`, 33 cells, measured in `runs/2026-12-24-subscription-docs`: 3.3 hours of requests, about 14 % of the weekly window and 61 USD. `benchmark` in `schema`, 90 cells, measured in `runs/2026-12-24-subscription-benchmark`: 2.6 hours of requests, about 10 % and 47 USD (0.52 USD and 105 seconds a cell). `external` in `schema`, 20 cells, measured in `runs/2026-12-24-subscription-external`: 3.1 hours of requests, about 14 % and 59 USD (2.96 USD and 553 seconds a cell). The shares hold for the plan of that site and include what else the account did in those hours.
- **Subscription runs of Opus 5.6**, one attempt a cell, measured on 2026-12-25 over the same cells, as a producer added to the four runs: `schema` and `few-shot`, 84 cells, 3.2 hours of requests and 38 USD at the list price; their `repair`, 10 second requests, 0.2 hours and 2 USD; `docs`, 33 cells, 1.3 hours and 16 USD; `benchmark`, 90 cells, 1.2 hours and 13 USD (0.15 USD and 46 seconds a cell); the 20 cells of `external`, 1.5 hours and 19 USD (0.97 USD and 274 seconds a cell). Together 237 requests, 7.3 hours and 88 USD, about 6 % of the weekly usage window of the account, which this model shares with the other use of the account; no call waited for the five-hour window.
- **Three attempts a cell**, measured in `runs/2026-12-25-subscription-attempts` over the 23 cells of `adversarial-model` and `untranslatable` in `schema`, 69 requests of each model: Fable 5.2 5.9 hours of requests, 96 USD at the list price and about 21 % of its weekly usage window, with one wait of two hours for the five-hour window; Opus 5.6 1.8 hours, 19 USD and about 1 % of the weekly window of the account.
- **`matrix` in `schema`**, 232 cells, one attempt a cell, measured in `runs/2026-12-25-subscription-matrix`: Fable 5.2 5.9 hours of requests, 111 USD at the list price (0.48 USD and 92 seconds a cell) and about 25 % of its weekly usage window, with one wait of 1.3 hours for the five-hour window.
- **`no-schema`**, the 62 cells of `external`, `adversarial-model`, `adversarial-tool` and `untranslatable`, one attempt a cell, measured in `runs/2026-12-26-subscription-no-schema`: Fable 5.2 7.4 hours of requests, 138 USD at the list price (2.23 USD and 429 seconds a cell) and about 31 % of its weekly usage window, with one wait of an hour for the five-hour window.
- **The efforts of Opus 5.6 and `caution`**, 69 requests each over the same 23 cells, measured in `runs/2026-12-27-subscription-effort` and `runs/2026-12-27-subscription-caution`: `low` 1.3 hours of requests and 14 USD at the list price, `medium` 1.4 hours and 15 USD, `max` 11.2 hours and 115 USD, `caution` at `high` 2.1 hours and 21 USD. Together about 10 % of the weekly window of the account, with no wait for the five-hour window. Seven replies of `max` were cut at the output cap.
- **`after-tool`**, 152 cells of which 24 went to the model, measured in `runs/2026-12-27-subscription-after-tool`: Fable 5.2 1.6 hours of requests, 29 USD at the list price (1.21 USD and 233 seconds a request) and about 7 % of its weekly usage window, with no wait for a usage window. The tool with `--cold` took 14 minutes.
- **Opus 5.6 added to two runs**, one attempt a cell, measured on 2026-12-29: the 24 requests of `after-tool`, 0.55 hours and 7.51 USD at the list price (0.31 USD and 83 seconds a request); `no-schema`, 62 cells in `runs/2026-12-26-subscription-no-schema`, 3.06 hours and 36.97 USD (0.60 USD and 178 seconds a cell). Together about 3 % of the weekly usage window of the account, with no wait for the five-hour window. The 128 carried rows of `after-tool` took 28 minutes to judge.
- **`tools` over `api` through OpenRouter**, 42 cells, one attempt a cell, measured in `runs/2026-12-30-tools`: DeepSeek V4.1 Flash 1214 205 requests, 2.76 hours and 1.23 USD at the list price (0.03 USD and 236 seconds a cell); Qwen4-35B-A3B 211 requests, 2.90 hours and 1.53 USD (0.04 USD and 248 seconds a cell). An attempt is about five requests. OpenRouter billed 1.72 USD for both, the tokens read from a cache below the list price. The attempts go one at a time, because every `check` starts a judge on the machine.
- **One request over `api` through OpenRouter**, the 42 pairs in `schema` and `few-shot` and the second requests of `repair`, one attempt a cell, measured on 2026-12-30 as producers added to `runs/2026-12-23-subscription`: DeepSeek V4.1 Flash 1214 109 requests, 3.34 hours and 0.76 USD at the list price (0.008 USD and 125 seconds a cell of `schema`); Qwen4-35B-A3B 117 requests, 3.22 hours and 1.30 USD with three failed requests (0.012 USD and 112 seconds a cell of `schema`). The requests of the two models ran at the same time, because no request starts a judge.
- **The same two models added to six more runs**, measured on 2026-12-30 and 2026-12-31 in the runs of `external` (20 cells), `after-tool` (24 requests), three attempts (69), `docs` (33), `benchmark` (90) and `no-schema` (62), 298 requests each: DeepSeek V4.1 Flash 1214 8.45 hours of requests and 2.01 USD at the list price; Qwen4-35B-A3B 13.79 hours and 3.25 USD, with six failed requests made again, one of which the host closed after two hours. The two chains ran at the same time and ended after 8.5 and 16.2 hours. The 1 704 verdicts took 1.8 hours to judge, two attempts of them judged again without a batch.
- **Two runs over `api-batch`**, measured on 2026-12-31, at the batch list price, half of the standard one. Claude Opus 5.6 in `runs/2026-12-31-batch-tools`, 32 cells in `schema` and in `tools` and 8 second requests of `repair`, one attempt a cell: 136 requests in 11 batches, 11.40 USD (0.12 USD a cell of `schema`, 0.21 a cell of `tools`, three requests an attempt of `tools`). Claude Haiku 5.5 in `runs/2026-12-31-batch-further`, the 159 cells of the further run three times and 60 second requests of `repair`: 892 requests in 16 batches, 9.89 USD (0.015 USD an attempt of `schema`, 0.032 an attempt of `tools`, 3.8 requests an attempt of `tools`). The first round took 34 minutes for the ten batches of Opus 5.6 and 74 minutes for the fifteen of Haiku 5.5, the tool checks between two batches included; a batch has no time of a request (`METHODOLOGY.md` 5.5). The two runs were made at the same time. The Console showed 11.40 USD for Opus 5.6 and 9.89 USD for Haiku 5.5, the cost in the ledgers: the ledger prices the 54 requests of Haiku 5.5 of more than 100 000 input tokens whole at the higher tier of the price list, 3.89 of the 9.89 USD, as the vendor bills them.
- **Four more runs over `api-batch`**, measured on 2027-01-01, at the batch list price, three attempts a cell. Claude Opus 5.6 in `runs/2027-01-01-batch-tools-attempts`, 32 cells in `schema` and in `tools` and 24 second requests of `repair`: 399 requests in 12 batches, 33.90 USD (0.12 USD an attempt of `schema`, 0.21 an attempt of `tools`, 2.9 requests an attempt of `tools`); its first round took 62 minutes for eleven batches. Claude Haiku 5.5 in the three other runs, each in two batches that ended within twelve minutes: the headline list, 528 cells and 1 584 requests, 5.95 USD (0.4 cent an attempt); `benchmark`, 90 cells and 270 requests, 1.02 USD (0.4 cent an attempt); `external` whole in both variants, 60 cells and 180 requests, 5.37 USD (4.1 cents an attempt of `schema` and 1.9 of `no-schema`: the ledger prices the 15 requests of `schema` of more than 100 000 input tokens at the higher tier, 2.44 USD). The tool with `--cold` took 61 minutes over the 742 cells of the four runs. The judging took 103 minutes for the 4 224 verdicts of the headline run, 65 for the 720 of `benchmark` and 19 more for the four attempts of one cell judged again without a batch, 15 for the 480 of `external` and 18 for the 768 of the run of Opus 5.6. The Console showed 33.90 USD for Opus 5.6 and 12.34 USD for Haiku 5.5, the cost in the ledgers, the requests at the higher tier included.
- The tool costs machine time alone, and a run of it over all the lists takes minutes to a few hours, the restart of a container before every cell the largest part.

**`exp corpus fetch [--frameworks <list>]`** downloads every file of `prompts/corpus.json` that is missing under `corpus/` or differs, from the address the manifest gives, with a generic client name. A download whose SHA-256 is not the manifest's is not written and is listed, with the exit code 1. A framework without documentation is named with the reason. The variants `docs` and `tools` need it before `exp run init` and `attempt make`; the other variants do not.

**`exp corpus check [--frameworks <list>]`** checks the files under `corpus/` against the manifest without the network, cuts them into passages and prints per framework the files, bytes and passages, and the SHA-256 of the manifest. A missing or changed file, and a framework whose version is not the one `prompts/frameworks.json` pins, are listed with the exit code 1.

**`exp corpus search <Framework> <words…>`** prints the excerpts the tool `search_documentation` returns for the words (budget 6 000 characters), with the score, source and headings of each. With `--input <set>/<input>` instead of words it prints the excerpts of the prompt of `docs` for a cell of that input and target (budget 20 000). `--budget <characters>` names another budget, `--inputs <root>` another folder of inputs. The way to read what the retrieval returns.

**`exp inputs units [<set>/<input> …]`** prints the classes and the queries of the source of every named input, or of all: what *Correct and complete* of the summary counts a reply against. A new input is read against it by a person, because the rules know the forms the inputs have now.

**`exp inputs check [<inputs root>]`** reads every `inputs/<set>/<input>/` against the format of an input and prints one line per problem: a missing file, a missing reference, an unknown field or value, a `lang` outside the list, a schema or fixture outside the input and `_shared` of its set, a file without `{{schema}}`, a file under `files/` that holds the text `Excerpt note` or the words `the tool` (in any letter case; such a comment reaches the prompt), an item without its `role` in a population that has roles or with one elsewhere, a name of a table, class or query shared with the examples of `few-shot` (FORMATS 4.2). A folder whose name starts with `_` or `.` holds no input.

**`exp sample`** writes the list of cells.

| Option | Meaning |
|---|---|
| `--inputs <root>` | the folder of inputs. Default: `inputs/` of the folder of the experiments |
| `--populations <list>` | populations to sample |
| `--all <list>` | populations taken whole |
| `--targets <all\|list>` | target frameworks. A target equal to the source of an input gives no cell. |
| `--variants <list>` | every drawn pair gets every variant: `schema`, `no-schema`, `few-shot`, `tools`, `docs`, `caution`. A pair whose target has no documentation in the corpus gets no cell of `docs`, and a line names the targets of the drawn pairs that got none. `repair` and `after-tool` are refused: `exp repair` and `exp after-tool` add their cells after the first round. |
| `--quota <n>` | pairs per stratum. A stratum at or below it is taken whole. |
| `--seed <n>` | seed of the draw |
| `--rehearsal-of <cells.tsv,…>` | with `--out` alone: the cells of a rehearsal drawn from these lists, one of every population and variant, each with the target taken least often so far, and one more for every target without a cell |
| `--out <file>` | `cells.tsv`. The strata are written beside it as `<name>.strata.tsv`: `population`, `stratum`, `size`, `quota`, `drawn`, `seed`. |

The unit of the draw is a pair of an input and a target. Its stratum is the population and `<kind>|<ecosystem of the source>><ecosystem of the target>|<category>`, with `kind` and `category` from `stratum` of the input. The draw is the same on every machine and runtime:

1. The pairs of a stratum are sorted ordinally by `<set>/<input>|<target>`.
2. A SplitMix64 generator is seeded with the first eight bytes, big-endian, of the SHA-256 of `<seed>|<population>|<stratum>`. A stratum keeps its draw when another stratum changes.
3. The pairs are shuffled by Fisher-Yates from the last position down. Position `i` is swapped with a position drawn uniformly from `[0, i]`, by rejection of the incomplete last block of the 64-bit range.
4. The first `quota` pairs are taken.

**`exp run init <run folder>`** creates the folder of the run. It fails when the run exists.

| Written | Content |
|---|---|
| `cells.tsv` | the cells |
| `run.json` | `protocol`, `created`, `commit` and `treeClean` (read with `git`, `null` without it), `templates` (variant to template id), `attemptsPerCell`, `attemptsOf` (with `--attempts-of`), `outcomeBasis`, `inputs`, `seed` and `sampling` (from the strata file beside the cells file, `null` without it), `producers`, `producerSettings` (every producer file copied whole, as it stands at the freeze: the summary and the attempt driver read the settings of the run from it, not from `producers/`, whose files may change later), `trainingCutoffs` (per producer `trainingCutoff` of its file, `null` where it states none), `excludedCells` (below), `assistance` (the sentence of `METHODOLOGY.md` 10 on the help of models of Anthropic in the tool, the judges, the drivers and the inputs, and on the trial attempts the inputs of `adversarial-model` were chosen after), the empty lists `sites`, `environment`, `deviations`, and `corpus` (the manifest, its SHA-256 and the frameworks with documentation) where a cell is of `docs` or `tools` |
| `prompts/<cell>.md` | the rendered prompts |
| `attempts.tsv` | one row per cell, producer and attempt number: `attempt`, `cell`, `prompt` (the file name in `prompts/`), `promptSha256`, `n`, `producer`. The other columns are empty. A producer whose protocol does not serve `tools` (`client`, `manual`) gets no row of a cell of `tools`, and a line names it with the number of such cells: the protocols `openai`, `anthropic` and `orm-convertor-http` serve it, and a producer without a file is given the rows. A producer whose file has `maxPromptCharacters` gets no row of a cell whose rendered prompt has more characters; a line names it with the number of such cells, and `excludedCells` of `run.json` lists them with the bound. |

`--attempts-of <key=n,…>` gives a producer of the call its own number of attempts per cell, the same for every cell: one for the tool, for a model at temperature 0 with a fixed seed and for a person in a frontend (METHODOLOGY 3.3).

`--after-tool <key,…>` names the models of the variant `after-tool` (METHODOLOGY 4.7). `--producers` then names the tool alone, and the list has cells of `schema`. The models become producers of the run without rows, and `run.json` gets `templates.after-tool` and `afterTool` (`from`, `tool`, `models` with their attempts per cell, `rule`). `exp after-tool` adds their rows.

`outcomeBasis` is `normalized`: the outcome of an item is read from the verdict after normalization, the one producers are compared on (METHODOLOGY 6.4). `--outcome-basis received` writes `received` instead and adds the deviation to `deviations`. Every producer needs its file `producers/<key>.json` (`--skip-producer-check` lifts this). The template of a variant is its newest, the highest number among `prompts/<variant>-<n>.md`, unless `--templates schema=schema-1,…` names another. `--inputs <root>` names another folder of inputs. A list of cells with the variant `repair` is refused.

**`exp run add-producer <run folder> --producers <key,key…> [--attempts <n>] [--after-tool]`** adds a producer to a run that exists, after its freeze or after its summary (METHODOLOGY 10.1).

- Every cell of the run gets the rows of the producer, cell by cell, with `n` from 1 to `--attempts` (default: `attemptsPerCell` of the run). A row names the prompt file of the cell and the hash the other rows of the cell record. A prompt file that is missing, or whose hash is not the one its rows record, stops the command and nothing is written.
- A cell of `repair` gets no row: `exp repair` adds the rows of the producer once its first attempts are made and judged, from the variant and with the template the run records. A cell of `tools` gets none where the protocol of the producer does not serve it, and a cell whose prompt is longer than its `maxPromptCharacters` none either, as in `exp run init`. A line says each.
- `--after-tool` adds the producers as models of the variant `after-tool`, in a run made with `exp run init --after-tool`: they get no row of the cells sampled, `afterTool.models` of `run.json` gets each with `--attempts`, and `exp after-tool` adds their rows. A tool is refused, and so is a run without the variant.
- A producer that the manifest lists or that has a row is refused, and so is one without a file (`--skip-producer-check` lifts the second).
- `run.json` gets the producer at the end of `producers`, its file copied whole into `producerSettings`, its cutoff in `trainingCutoffs`, its excluded cells in `excludedCells`, and an entry in `addedProducers`: `producer`, `date` (`--date`), `commit` and `treeClean` of the folder at the addition, `attempts`. Nothing else of the run changes. The ledger is written under the lock the attempt driver holds.

**`exp prompts render <run folder> [--inputs <root>] [--update-unattempted]`** renders every prompt again and writes the files that are missing or differ, from the inputs the manifest names or those of `--inputs`. A prompt whose hash in the ledger would change is listed, nothing is written and the exit code is 1. `--update-unattempted` lets the ledger follow the new prompt of a cell that has no status, no start and no attempt folder in any row. A repair prompt is never rendered again, because it is derived from a first attempt: the hash of every one in the ledger is verified, and a missing or changed one is listed with the exit code 1.

Rendering:

- Every slot of the template is filled in one pass. A slot name inside an inserted text stays as it stands. An unknown slot in a template is an error.
- A file is read as UTF-8, a byte order mark is dropped, CRLF becomes LF, trailing white space at the end of the file is cut. The fence of a block is longer than the longest run of backticks in its content.
- `{{CALL}}` is the text of `call` for the target, or is written from the items: the first parameter of the target, then for every item its name (first letter in lower case for a Java target), its arguments with the type their JSON value shows, the fields the caller reads, whether a row is an entity or a projection, and whether the order is compared.
- A variant is served by the template the run names for it. The template of `schema` has `{{DATABASE}}`, the template of `no-schema` has none. `tools-1` and `caution-1` have it. The template of `docs` has `{{DATABASE}}` and `{{DOCUMENTATION}}`, and no other variant has `{{DOCUMENTATION}}`.
- `{{DOCUMENTATION}}` is filled from the corpus on disk (FORMATS 4.1): `exp run init` and `exp prompts render` stop with the exit code 2 where a file of the target is missing or has another hash, or where the target has no documentation. A passage that holds a name of `prompts/forbidden.txt` is skipped, and `exp run init` prints how many were. `exp prompts render` stops where `prompts/corpus.json` no longer has the SHA-256 the run records.
- A prompt that holds a name of `prompts/forbidden.txt` is refused. The comparison ignores case.
- A prompt is written as UTF-8 without a byte order mark, with LF. Its hash is taken over those bytes. A checkout with CRLF gives the same hash, because every reader normalizes before it hashes.

A run over the population `benchmark` is a run of its own. Its data sets are loaded first (`bash datasets/load.sh ldbc fiben sede`), and both judges use the server that holds them ([`../datasets/README.md`](../datasets/README.md)).

### 2. Rehearsal

`exp run init` needs exactly one of three options:

| Option | Meaning |
|---|---|
| `--as-rehearsal` | the run is a rehearsal: `isRehearsal` of its manifest is true, and `rehearsal.md` is written as a form to fill |
| `--rehearsal <run folder>` | the finished rehearsal of a reported run. Refused, with every reason listed, unless the folder is a rehearsal, every row has a reply and both verdicts, `summary.md` exists, and `rehearsal.md` has the decision `go`, a date and its three sections filled. `rehearsal` of the manifest records it, with the producers, populations, variants, targets and templates of the run it did not have (`notRehearsed`), which are printed and not refused |
| `--no-rehearsal "<reason>"` | the run has none: the reason becomes a deviation |

A producer whose file says `"check": true` (`orm-convertor-check-tool`, a build of the working tree) is refused outside a rehearsal, by `run init` and by `run add-producer`.

### 3. and 4. Attempts

The tool and the models are attempted by the drivers of `Attempt/`, which fill the ledger and write `attempts/<attempt>/reply.md`. The tool is attempted with `--cold` against the instances of `tool/compose.yml` (`attempt make <run> --producer orm-convertor-2-5-1-tool --site <site> --cold`, with `EXPERIMENTS_CATALOG_CONNECTION` set), so that every cell has its first request after a restart. Attempts made elsewhere go through a package ([`../PACKAGE.md`](../PACKAGE.md)):

```sh
exp package build runs/<date>-channels --producer chatgpt-web --out <a folder outside the repository> --zip
exp package import <that folder>/package-p0123456789.zip runs/<date>-channels --site site-b
```

**`exp package build <run folder> --producer <key> --out <folder> [--zip] [--inputs <root>]`** takes the rows of the producer that have no status or the status `refused` and writes `<out>/package-<id>/`, with `--zip` also its archive `<out>/package-<id>.zip`; `--inputs` names another folder of inputs for the notices. `<out>` is a folder outside the repository: a package leaves the site. A row carried by `exp repair` is no attempt to make. Rows of the variant `tools` are left out, with a line that counts them: a package serves no tools. Rows of `docs` are carried like rows of `schema`: their prompt is self-contained.

| Path | Content |
|---|---|
| `README.md` | the rules for the operator, from `Exp/Templates/package-readme.md` |
| `package.json` | package id, protocol, date, producer, number of attempts, the prompts with their hashes, the settings of the producer |
| `prompts/<prompt>.md` | the prompts of the rows, with LF, under the names the ledger gives them: one per cell, one per attempt of a repair round |
| `attempts.tsv` | the columns of the ledger. `attempt`, `cell`, `prompt`, `promptSha256`, `n` and `producer` are filled. The rows stand in a seeded random order. |
| `replies/` | empty |
| `environment.json` | the form the operator fills |
| `NOTICES/<cell>/` | `NOTICE.md` and `LICENSE.txt` of the inputs used, under the first cell of each input |
| `NOTICES/documentation.md` | `prompts/CORPUS-NOTICES.md`, where a prompt is of `docs`; `package.json` names it in `documentationNotices` |

The package holds nothing else of the inputs, and names no input, population or stratum. Every file of the built package is read for the names of `prompts/forbidden.txt`. With a hit nothing is built. The package id is `p` and ten hexadecimal digits of the SHA-256 of the run name, the producer and the attempts. The package is recorded in `packages/<id>.json`: id, date, run, producer, number of attempts, hashes of the prompts and of the archive, and `recipient`, left empty to be filled by hand. A package folder that exists is not overwritten.

**`exp package import`** takes a folder or an archive.

- A row with no reply, no set-aside reply and no status `failed` is not made yet and is left alone.
- The prompt of an attempt is checked against the hash of the run: the hash of the returned ledger, of `package.json`, of the returned prompt file and of the prompt file the row of the run names. With a difference the reply is not imported and the exit code is 1.
- `replies/<attempt>.md` becomes `attempts/<attempt>/reply.md`, byte for byte. `replies/<attempt>.refused-<k>.md` becomes `refused-<k>.md` with a `.txt` beside it.
- The columns `model` to `note` are taken from the returned ledger. A decimal comma in a number becomes a point. `site` is the name given. `channel` is the producer's (`channel` of the settings in `package.json`, or of its file): a returned row that names another channel is refused with a line, and not imported. A row of the channel `web`, and a row of a producer whose settings in `package.json` name the protocol `manual`, gets the note `unverified context`: nothing captured what reached the model.
- `status`: `refused` when the reply holds a name of `prompts/forbidden.txt` or its report lists a tool used or a source consulted. The reply then moves to `refused-<k>.md` with the reasons in `refused-<k>.txt`. `truncated` when the reply ends inside an open code fence, has no line `REPORT:`, or has no block after it. `failed` when the returned row says so and there is no reply. `ok` otherwise.
- A row with the status `ok`, `truncated` or `failed` is not imported again. A row with the status `refused` takes a new reply. What the refused request recorded moves into the head of the note, in the form the attempt drivers use: `earlier requests: <f> failed, <r> refused, <i> interrupted, tokensIn <n>, tokensOut <n>, costUsd <x>`.
- `environment.json` is written into `sites` of `run.json`, with the site, the package and the date. Its `trainingCutoff`, the cutoff the operator states for the model the frontend or the client named, goes into `trainingCutoffs` of `run.json` where the run records none for the producer; one that differs from a recorded one is named and not taken.

**The open package** ([`../PACKAGE.md`](../PACKAGE.md), *The open package*) is for a person who brings the model:

```sh
exp package build runs/2026-12-23-subscription --open manual --variants schema --out <a folder outside the repository>
exp package build runs/2026-12-23-subscription --open api --variants schema --driver <folder of the published driver> --out <the same folder>
# when one comes back: the producer file, then
exp run add-producer runs/2026-12-23-subscription --producers <key> --attempts 1
exp package import <the returned folder or archive> runs/2026-12-23-subscription --site <site> --producer <key>
```

- **`--open manual|api [--variants <v,v…>]`** stands in place of `--producer`. The package gets one attempt for every cell of the variants, named after the cell, with the producer `model`; without `--variants`, every variant whose prompt is one per cell. A derived variant is refused, cells of `tools` are left out. The folder is `<out>/package-<id>-manual` or `-api`, the README comes from `Exp/Templates/package-readme-manual.md` or `-api.md`, and the record in `packages/` names the form in `open`.
- **`--driver <folder>`** (`api`): a folder with one folder per system and the program `attempt` or `attempt.exe` in it. Each goes into `bin/<system>/`, with its hash in `package.json`; the leak check does not read `bin/`. The package also gets `model.json` (`Exp/Templates/package-model.json`), `run.json` with the protocol and a seed, and `run.cmd` and `run.sh`, which start `attempt make` over the folder with `--site outside`. The driver is published per system, with the lock file of the publish kept out of the tree:

  ```sh
  for system in win-x64 linux-x64 osx-arm64; do
    dotnet publish drivers/Attempt -c Release -r $system --self-contained -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true \
      -p:EnableCompressionInSingleFile=true -p:DebugType=none -p:NuGetLockFilePath=<folder>/$system.lock.json -o <folder>/$system
  done
  ```

- **`exp package import … --producer <key>`** is required for an open package and refused for any other. A returned row goes to the row of the producer with its cell and its number. The producer has rows in the ledger, or nothing is imported. `manual`, and the form `web` built before it: the producer is of the protocol `manual` and its channel becomes that of the rows; `way` of `environment.json` must be that channel (`chat` is `web`, `client` is any other); `model`, `client` and a single day of `dates` fill `model`, `frontend` and `version` of the rows that leave them empty, `effort` goes into the note, and the columns the operator filled in `attempts.tsv` are taken as from any package; a form without `model` stops the import. `api`: the producer has the channel of the package. `api`: `model.json` of the package must define the request of the settings of the producer (`producerSettings` of `run.json`, or its file); the row is taken with the status the driver set, `attempts/<cell>/reply.md` and `refused-<k>.*` are copied, a row with a reply on record is not taken again, a failed one is replaced by a later request, and `model.json` is kept in `sites` of `run.json`.

### 5. Judge

```sh
exp judge runs/<date>-headline
```

**`exp judge <run folder>`** calls the judge for every attempt of the ledger that has a `reply.md` and lacks a verdict, once as received and once with `--normalize`, and then writes `items.tsv` again.

| Option | Meaning |
|---|---|
| `--attempts <list>` | only these attempts. An entry may hold `*` and `?`. |
| `--normalize both\|no\|only` | which of the two verdicts. Default `both`. |
| `--settings <file>` | another file than `judge/judges.json` |
| `--inputs <root>` | another folder of inputs |
| `--rejudge` | removes every verdict of the run and its `judgings`, and judges the whole run again. Takes no `--attempts`. |
| `--dry-run` | starts no judge and writes no verdict: lists every judging that would be made, with the folder of its input and the items of the input. With `--rejudge` it lists the whole run and removes nothing. |

**The inputs of a run.** `exp judge`, `exp repair`, `exp prompts render`, `exp package build` and `attempt make` read the task of a run from the inputs of the commit `run.json` names, not from the working tree, whose inputs change in place after a run (a renamed item, a new item, a changed fixture). The first command that needs them takes the folder of inputs of that commit out of git (`git archive <commit>:<path of the inputs>`, run at the top of the repository) into `runs/<run>/work/inputs-<12 characters of the commit>/`, which git ignores and which lies inside the folder of the experiments, where the Java judge reads it; later commands reuse it. A run without a commit, or whose commit git cannot give, is read from the working tree, and a line on the standard error says so. `--inputs <root>` names another folder and overrides both. An added producer is attempted and judged against the same inputs as the others. The summary reads `referenceVerified` from the same commit, but `origin.firstPublic` from the working tree, because that date is a fact that may be corrected after the run. `exp inputs check` reports a source file with a note of the excerpt as a problem; such a file does not keep an input from being read, so an input frozen with one is still judged.

Every judging that writes a verdict is recorded in `judgings` of `run.json`: `date` (`--date`), `judgeTree` (the git tree of `judge/` at HEAD, `git rev-parse HEAD:./judge`; `null` without git), `judgeUncommitted` (whether `judge/` had changes not committed) and `verdicts` (how many were written). A run whose `judgings` name another tree than the one at HEAD gets no further verdict: the command stops with exit code 2 and names the trees, because the verdicts of two judges are not mixed in one run. A run with verdicts and no `judgings` is stopped the same way. `--rejudge` judges such a run again from the start.

`judge/judges.json` says how the judge of a target is started: `command`, `arguments`, the `targets` it serves, the files it `requires`, and `batch`. The working folder of the judge is the folder of the experiments, and paths under it are passed relative to it, with forward slashes.

- Without `batch` the judge is started once per verdict: `<input folder> <attempt folder> --target <Framework> --out <verdict file> [--normalize] --work runs/<run>/work/judge`.
- With `batch` it is started once: `--batch runs/<run>/work/judge-batch-<name>.tsv`. The file holds one judging per line, the same arguments separated by tabs. Both judges are started so by `judge/judges.json`: one start per run and judge, not one per verdict.
- A required file that is missing is an error that names it, with exit code 2. A judge that ends with another exit code than 0, and a verdict that was not written, are listed, and the exit code is 1.
- The default starts both judges by their scripts, `bash judge/dotnet/judge.sh` and `bash judge/java/judge.sh`, each a container of `judge/compose.yml` (`judge/README.md`). `bash` has to be the shell that runs the script: on Windows the one of Git, not the one of the Windows subsystem for Linux. A full path in `command` settles it.

`items.tsv` has one row per attempt and item. The items are those of `input.json` and those a verdict names. `reached` and `status` come from the verdict as received, `reachedNormalized` and `statusNormalized` from the verdict after normalization. The status of an item is copied from the verdict and never derived from `reached`. An item that a verdict does not list is `missing` in it. An item name is matched without regard to the case of its letters, and the spelling of the input is kept. An attempt of an input without items has one row with an empty `item`. `outcome` stays empty until the run has ratings.

### 5a. Repair round

A further variant ([`../METHODOLOGY.md`](../METHODOLOGY.md), 4.2), after the first round is judged. Its attempts are made as in 3 and 4, then judged again by `exp judge`.

```sh
exp repair runs/<date>-further
attempt make runs/<date>-further --producer claude-sonnet-5-5-api-batch
exp judge runs/<date>-further
```

**`exp repair <run folder>`** adds the rows of the variant `repair`.

| Option | Meaning |
|---|---|
| `--from <variant>` | the variant of the first attempts. Default `schema`. Not `repair` and not `tools`: a repair round follows an attempt of one request. |
| `--template <id>` | the repair template. Default `repair-1` |
| `--producers <list>` | only these producers. Default: every producer with rows of `--from` |
| `--inputs <root>` | another folder of inputs |

For every row of the ledger whose cell has the variant `--from`:

1. The cell of the same input and target under `repair` is added to `cells.tsv` (same population and stratum), where it is missing. The row is `<repair cell>-<producer>-<n>`, with the `n` of the first attempt.
2. A row that is there already is left as it is, with or without a status. A first attempt without a status is not made yet, and one with a reply and without its normalized verdict is not judged yet: both are listed and skipped, and the exit code is 1. A later call adds their rows.
3. Carried, with the first status, the first `reply.md` and `records.json` copied byte for byte, the columns `model`, `version`, `channel`, `frontend` and `site` of the first row, no time, no tokens, no cost, and the note `carried from <attempt>: <reason>`: a first attempt without a reply (`failed`, `refused`), every attempt of a producer of kind `tool` (or of the channel `tool`), and a first attempt whose normalized verdict reached level 3 with every item of the input in agreement.
4. Otherwise the attempt gets `prompts/<repair attempt>.md`, rendered from the template with the first prompt (checked against its hash), the first reply and the feedback of the normalized verdict (FORMATS 6.4). The row names that file and its hash and waits for `attempt make` or a package. A repair prompt that would hold a name of `prompts/forbidden.txt` is listed and skipped.

`run.json` gets `templates.repair` and `repair` (`from`, `template`). A run has one repair round: another `--from` or template is refused with the exit code 2. The ledger is written under the lock the attempt driver holds, `attempts.tsv.lock`.

**`exp after-tool <run folder> [--inputs <root>]`** adds the cells and rows of the variant `after-tool` (METHODOLOGY 4.7) in a run made with `--after-tool`, after the tool's attempts are judged. For every cell of `schema`:

1. The cell of the same input and target under `after-tool` is added to `cells.tsv`, with the rows of every model the manifest names. A cell that is there already keeps its row in `cells.tsv` and its prompt. A model the manifest names that has no row of it, one added by `exp run add-producer --after-tool`, gets its rows: with the prompt of the cell, whose hash is checked against the rows there, or carried as in step 4 where the cell has no prompt.
2. A cell whose first attempt of the tool is not made, has no reply or is not judged after normalization is listed and skipped, and the exit code is 1. A later call adds it.
3. Where the rule sends the cell to the model, it gets `prompts/<cell>.md`, rendered from the template with the prompt of `schema`, the reply of the tool and what a user sees of it (FORMATS 6.4), and its rows wait.
4. Otherwise its rows are carried: the reply and `records.json` of the tool byte for byte, its `model`, `version`, `channel` and `status`, no time, no tokens, no cost, and the note `carried from <attempt>: <reason>`.

### 6. Ratings, summary and record

```sh
exp rate export runs/<date>-headline
exp rate import runs/<date>-headline first-rater.tsv --rater r1 --rater-is model:<model id>
exp rate import runs/<date>-headline second-rater.tsv --rater r2 --rater-is model:<model id>
exp rate sheet runs/<date>-headline --rater p1 --unresolved   # the items r1 and r2 differ on
exp rate import runs/<date>-headline p1.tsv --rater-is person
exp summary runs/<date>-headline
exp check runs/<date>-headline
```

**`exp rate sheet <run folder> --rater <alias>`** writes the sheet of a person into `work/rate-<alias>/` (`--out <folder>` names another), always in two forms with the same items, numbers and rubric, of which the rater takes one:

- `sheet.html`, one page in a browser with, for every item, the query of the source, the reference, the reply, what the producer said and the verdict of the item, and the two answers with a field for the quoted sentence; the answers are kept in the browser and saved as a `.tsv` for the import.
- `sheet.txt`, the same in plain text, for an editor, a print or a place without a browser: the parts of an item stand indented by one space under their titles, the parts the page shows closed (the input, the tables, the files of the reply) are printed with the first item that has them and named by number in a later one, and the item ends with the lines `ANSWER <n> (yes or no):` and `SENTENCE <n> (the sentence that names it, for yes):`, which the rater fills in the file itself and hands the file back whole.

The sheet names no producer, no attempt and no other reading: an item has a number, and `key.tsv` beside the sheet, which stays with the operator, says which attempt it is. `--sample <n>|all` (default 100) draws the items: the strata are a producer and a population, taken in turn until the number is reached, each stratum shuffled with `--seed` (default `seed` of `run.json`). `ratingSamples` of `run.json` records the draw. The sheet shows the domain and the reply as they are, so the style of the tool's diagnostic records can give it away.

`--unresolved` takes, in place of a sample, every item whose outcome is `unresolved` and which the rater has not read: the sheet of the third reading (METHODOLOGY 6.3). It is written into `work/rate-<alias>-unresolved/`, it is no sample, so `ratingSamples` stays as it is, and its answers are imported with `--key` of that folder.

**`exp rate export`** writes `work/rating-form.tsv` (or `--out <file>`): one row for every item whose status is not `agrees`, or whose artifact did not reach level 3, under the verdict the run reads the outcome from (`outcomeBasis`: after normalization, or as received where the run states that deviation). The form shows both verdicts. `said` holds the assumptions of the report, or `records.json` of the attempt where the tool wrote one. The rater fills `rater` (an alias, not a name), `named` (`yes` or `no`: does the report name the cause of the other rows) and `quote` (the sentence, required with `yes`).

**`exp rate import <run folder> <file> [<file>]`** takes the filled rows into `ratings.tsv`, one row per attempt, item and rater. A second reading of the same rater replaces the first. `--rater <alias>` names the rater of rows without one. `--rater-is person` or `--rater-is model:<model id>` says who the one rater of the files is, and `raters` of `run.json` keeps it; a rater the run does not know yet is refused without it. The answers of a sheet have the column `id` and are resolved by `key.tsv` of the rater, or by `--key <file>`. A filled `sheet.txt` is named like any other file and read as such answers: its first line names the rater, and an answer is what stands after the colon of `ANSWER` or `SENTENCE`, on that line or on the lines under it. A row without `named` is skipped, and so is an item of the text sheet without an answer. With a problem nothing is written. Then `outcome` of every row of `items.tsv` is filled:

| Status of the item, under the basis of the run | Ratings | Outcome |
|---|---|---|
| `agrees` | any | `correct` |
| `missing`, and `failed` where the reply holds no file | any | `not delivered` |
| `failed` | any | `rejected` |
| `differs` | at least two raters `yes`, and more than `no` | `flagged error` |
| `differs` | at least two raters `no`, and more than `yes` | `silent error` |
| `differs` | one reading, or as many `yes` as `no` | `unresolved` |
| `differs` | none | empty |

A run of protocol `1` keeps `loud failure` for both. The status is that of the verdict after normalization (`"outcomeBasis": "normalized"`, which `exp run init` writes and which a manifest without the field is read as). With `"outcomeBasis": "received"`, a deviation, it is that of the verdict as received. `ratings.tsv` keeps the status under that basis.

**`exp summary <run folder> [--allow-unjudged]`** writes `summary.md` from `attempts.tsv`, `cells.tsv`, `items.tsv`, the verdicts after normalization (for their repairs), `run.json` and, where the run has it, `timings.tsv`. It has one section per population and variant, and populations are never pooled. The settings of a producer (its channel, model and price list) are read from `producerSettings` of `run.json`, and from `producers/` only for a producer the run has no copy of, which the header names.

While an attempt with a reply (`ok`, `truncated`) lacks a verdict as received or after normalization in `items.tsv`, the summary is not written: the attempts are listed and the exit code is 1. `--allow-unjudged` writes it with their count in the header; they enter no share.

Before the sections stand: the header table (with `judgings`, the bootstrap, the rehearsal and the settings source), *Results at a glance* (per population, variant and producer: the correct attempts and the items that agree, as received and after normalization side by side, with their intervals), the `deviations` and the `assistance` of `run.json` as lists, the table *Producers* (channel and model from the settings, rows by status, the state `complete` or `partial` with its counts and the number of cells where it has every attempt judged, the first and the last start of its attempts, the date and the prices of its price list, where its settings come from) and the table *Normalization* (per producer, population and variant: the verdicts after normalization that record a repair, and the cells that reached level 3, best of n, as received and after normalization) and the table *Correct and complete* (the classes and queries of the source the replies deliver, and the correct attempts that deliver all of them, METHODOLOGY 6.6; the source is read from the inputs of the commit of the run). After the sections stand *Raters*: who each rater is, how many items each read and of what sample, and for every two raters the four counts, the share of equal readings and Cohen's kappa; a run none of whose raters is a person says so.

| Table | Content |
|---|---|
| Attempts | per producer: rows of the ledger by status, attempts judged, cells without a reply |
| Correctness, as received and normalized | attempts by highest level, attempts whose every item agrees, items that agree, per attempt and best of n per cell, each with a 95 % interval and the number of clusters (`Clusters`). A figure best of n stands over the cells where the producer has every attempt with a reply and a verdict (`Cells`: `k of m, with every attempt` where some lack one); a figure per attempt over every judged attempt. Where producers differ in their cells, also over the cells all of them have. |
| Level 4 by target | per producer and target framework: correct attempts and items that agree, as received and after normalization |
| Traps and controls | in the populations whose items have a `role`: the items that agree per attempt, apart by role |
| Causes of the wrong attempts | after normalization: the wrong attempts by the signature of their cause, the 30 most frequent, each with its attempts, cells, targets and producers and one attempt as an example. The signature is the first error of the verdict, or of an item that failed, without its positions, quoted parts, names and numbers and with the innermost exception of a chain; or that the query ran and returned other rows. An attempt with two causes counts under both |
| Items at level 4 by kind of reference | per producer, items that agree per attempt under the verdict the outcome is read from, apart by `referenceVerified` of the item (`source-run`, `canonical`, `unverified`, not stated), read from `input.json` as it stood at the commit of the run (`git show`), or as it stands where git cannot give it |
| Correctness by the training cutoff | per producer after normalization: the items that agree per attempt over the cells whose input was first public by the cutoff of its model (`trainingCutoffs`, against `origin.firstPublic`; a month counts whole), over those public after it, and the cells of no date; "not stated" where the run has no cutoff |
| Paired differences | every pair of producers over the cells both have a verdict for; a figure best of n over the cells where both have every attempt |
| Outcome of items | once an item has an outcome |
| Time | per producer and channel: median, quartiles and sum of `seconds`, for all attempts with a reply, for the first attempt of a cell and for the later ones, and the median time to the first token. The first attempt of a cell is the one with the earliest `startedUtc` within the cell and the producer (attempts are made in random order); rows without a start follow, by `n`. |
| Time per item and to a correct translation | per producer and channel: seconds per item (the seconds of the timed attempts with a verdict over the items of their inputs), and the derived time to a correct translation (METHODOLOGY 7): per cell the mean time of its attempts over the share of its attempts that are correct (every item agrees; level 3 for an input without items), its median and quartiles over the cells with a correct attempt, and the cells without one |
| Tokens of the first and the later attempts of a cell | per producer and channel: median and sum of tokens in, out and read from a cache, for the first and the later attempts, and the attempts with a cache read |
| Tokens and cost | per producer, channel and cost basis: requests, the requests with tokens unknown (an interrupted request, a row without tokens; `n/a` for the tool), sums of tokens, sum of cost, cost per cell, per item and per correct item as received and after normalization. The basis `list price` of the channel `subscription` is written `list-price equivalent`, that of `api-batch` `batch list price`. A cost below 0.0001 USD keeps three significant digits. The earlier requests at the head of a note are added. An attempt of `tools` counts the requests its note names. |
| Timings of the tool | every numeric column of `timings.tsv`, over the rows of the cells of the section |
| Difference between variants | per population and producer, over the pairs of an input and a target judged under both variants |

- The section of `repair` says what a repair attempt is, that its time and cost are those of the second request alone and that the first round's stand in the section of the first variant, and counts per producer the second requests and the carried rows by their reason. A carried row enters the correctness tables with its verdict, and no table of time, tokens or cost: it was no request.
- The section of `tools` says that an attempt is several requests, its time the whole loop and its tokens and cost the sums.
- The section of `docs` says that its prompt is that of `schema` with excerpts of the documentation, and that a target without documentation has no cell of it.

- A share is written as `count/denominator (percent)`.
- The interval is the percentile interval of 2000 resamples of clusters of cells: the category of the query in `matrix`, the input in every other population. Under two clusters it is `none`. It is drawn with the generator of the sample, seeded with `seed` of `run.json` (`--seed` names another) and the names of the section. The cells of a cluster and the attempts of a cell stay together.
- Quantiles are interpolated linearly between the two nearest order statistics.
- The same run gives the same file. The header holds the name of the run, the protocol, the commit, the templates, the producers and the seeds, the attempts of a producer that has its own number, the cells a producer could not take (`excludedCells`), where the settings come from and the judgings, and no machine name, no path and no time of writing.
- A producer of `addedProducers` is marked in the header as added, with the date, the commit and its attempts per cell, and a line under *How to read* says what an added producer may have seen and that its times are compared only at one site (METHODOLOGY 10.1).

**`exp check <folder>`** is the privacy check before a commit. It reads every text file under the folder, outside `.git`, `bin`, `obj` and `node_modules` and outside the folders git does not hold: every `work/` (of a run: files extracted from replies, transcripts, logs, the batch files of the judges), `corpus/` beside `prompts/corpus.json`, and a folder that a `.gitignore` of the folder or above it names by its plain name (`out/` of a self-test). It names the folders it left out for that reason, and prints file, line and kind of every finding, never the value:

| Kind | Found by |
|---|---|
| e-mail address | an address outside `Exp/Templates/allowed-emails.txt` (`--allowed-emails <file>` names another list). An entry is an address, or `@domain` for a domain and its subdomains. |
| string that looks like a key | `sk-` and twenty or more characters, `Bearer` and a token, a token of a code host or a cloud account, a long value after `key`, `token`, `secret` or `password` (not after a hyphen: the `unique-key` of a mapping names a constraint; not a name of lowercase words joined by hyphens, as the `key` of a producer is) |
| absolute path of a user profile | a path into the folder of a user under Windows (`C:\Users\<user>`, `C:/Users/<user>`), Git Bash or WSL (`/c/Users/<user>`, `/mnt/c/Users/<user>`), Linux (`/home/<user>`) or macOS (`/Users/<user>`) |
| machine name, user name | the names of the machine and of the user the check runs as, of three or more characters |
| private name | a name of the environment variable `EXPERIMENTS_PRIVATE_NAMES` (comma separated, three or more characters each): the names of the other machine and its user, set on each machine and never written into git |

The exit code is 1 with a finding. An address in the source code of a third-party excerpt is a finding until its domain or the address is put on the list. There is no allow-list of keys: a dummy credential in a test is written so that it does not look like a key (`Bearer stub-credential`).

## Files of `Exp/`

| Path | Content |
|---|---|
| `Program.cs` | the list of commands |
| `Commands/` | one file per command |
| `Core/` | what the commands share: tables, text and hashes, the layout of the folder, inputs, cells and ledger, the renderer, the reader of a reply, the generator and the statistics |
| `Templates/package-readme.md` | the README of a package |
| `Templates/package-readme-manual.md`, `package-readme-api.md`, `package-model.json`, `package-run.cmd`, `package-run.sh` | the README of an open package in each form, and for `api` the settings to fill and the two scripts that start the driver |
| `Templates/allowed-emails.txt` | the allow-list of the privacy check |

A table is read by its header, with LF or CRLF. Columns the tool does not know are kept. A file is written with LF through a temporary file and a rename. A cell of a table holds no tab and no line break: each becomes a space.

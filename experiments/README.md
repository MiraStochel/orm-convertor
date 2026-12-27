# Experiments

Comparison of ORM translation by a language model with translation by a deterministic tool: correctness, time and money.

This folder is self-contained. It holds the method, the inputs, the prompts, the records of runs and the results. Nothing in a run reads `ORMConvertor/` or `docs/`, and nothing there depends on this folder. The one program that read the tool's test data is the import of the inputs, run once at a named commit and kept as provenance (`inputs/_import/`). The tool is one producer among others and is used only through its public interface (the HTTP API of a released version).

## Documents

| File | Content |
|---|---|
| [`METHODOLOGY.md`](METHODOLOGY.md) | the protocol: questions, inputs, producers, channels, correctness, time, cost, integrity, the runs of the version |
| [`FORMATS.md`](FORMATS.md) | the files the parts exchange: an input, cells, a prompt, a reply, a run folder, a verdict, a producer file, the interface of the judge |
| [`PACKAGE.md`](PACKAGE.md) | the attempt package: prompts handed to another person on another computer, and what comes back |
| [`PRELIMINARY.md`](PRELIMINARY.md) | the runs made before this method and why their numbers are not used |
| [`REPRODUCING.md`](REPRODUCING.md) | how a reviewer checks the committed runs and makes them again: the verdicts, the tool and the local model, new attempts of the models, the ratings |
| [`CHANGELOG.md`](CHANGELOG.md) | every change of the method, the inputs, the prompts and the code of this folder, by date |

Choices are not recorded as separate decision files. A change and its reason go into the changelog.

## Layout

```
experiments/
  README.md  METHODOLOGY.md  FORMATS.md  PACKAGE.md  PRELIMINARY.md  REPRODUCING.md  CHANGELOG.md
  inputs/<set>/<input>/       frozen input: source files, schema, fixture data, items, references
  inputs/_import/             the program that made the inputs, kept as provenance
  datasets/<set>/             where the data set of a benchmark comes from and the scripts that load it;
                              load.sh downloads it and loads it into the SQL Server of the judges
  prompts/                    prompt templates, one file per template id, never edited after use;
                              few-shot/ with the worked examples of the variant few-shot;
                              frameworks.json with the pinned versions; corpus.json, the manifest of
                              the documentation of the targets, and CORPUS-NOTICES.md
  corpus/<Framework>/         the documentation of a target as `exp corpus fetch` downloads it
                              (not in git)
  producers/                  one settings file per producer: model, channel, parameters, price list
                              with its date; examples/ per protocol; README with what is set at the freeze
  judge/dotnet/               judge of the targets Dapper, EFCore, NHibernate, run in a container
  judge/java/                 judge of the targets Hibernate, EclipseLink, MyBatis, run in a container
  judge/compose.yml           the SQL Server of the judges and the containers of both judges
  tool/compose.yml            the two instances of the tool, built from its release commit;
                              check.compose.yml builds the working tree, for a check
  drivers/Exp/                exp: cells, run folder, prompts, packages, judging, repair round, after-tool,
                              ratings, summary, privacy check
  drivers/Attempt/            attempt: makes the attempts, one protocol per channel, the loop of
                              tool calls, and the tool over its HTTP interface with its timings
  drivers/Shared/             source files both compile: the feedback of a verdict, the start of a
                              judge, the passages and the ranking of the corpus
  packages/                   records of the packages handed out (a package is built on demand)
  runs/<date>-<name>/         one run: manifest, cells, ledger, prompts, replies, verdicts, items,
                              timings, summary
  analyses/<date>-<name>/     what is computed over several runs after their results: the program and its
                              findings
  work/                       not in git: lists of cells before a run copies them, checks of the
                              inputs, scratch
```

A package is built outside the repository (`exp package build --out <folder>`): it leaves the site, and only its record in `packages/` stays.

A folder appears with its first content.

## What is in git

| In git | Not in git |
|---|---|
| the method and the changelog | operating notes: how a particular machine or assistant starts and watches a run |
| inputs, reference rows, prompt templates, the manifest of the corpus of the documentation and its notices, the description and the load scripts of every data set (`datasets/`) | the data sets of the population `benchmark`, of gigabytes: `datasets/load.sh` downloads them again and checks them against `dataset.json`; build output, caches, container logs, the files of the corpus of the documentation (`corpus/`: `exp corpus fetch` downloads them again and checks them against the manifest) |
| producer settings and price lists | model weights (pinned by file hash) |
| per run: manifest, list of cells, attempt ledger, rendered prompts and repair prompts, replies as received, the turns and tool results of an attempt of the variant `tools` (`turns.json`), verdict rows, tool timings, summary | files extracted from a reply (the import reproduces them), the scratch attempts of the tool `check` (`work/tools/`) |
| the code of the judge and of the drivers | raw client or API transcripts that carry account data |
| | API keys, account e-mail addresses, user profile paths |

The rule: git holds everything that defines a run and everything that cannot be produced again. A reply of a model cannot be produced again, so it is in git. What a command produces from git stays out.

Before a run folder is committed, its files are checked for account e-mail addresses, keys and absolute user paths (`exp check`). Git ignores every folder named `work/` (the one of a run, `work/` of this folder, those of the judges), `corpus/`, and the build output of the Java judge.

## Earlier runs

Runs of a language model recorded elsewhere in this repository predate this method. They are preliminary. Their numbers are not combined with the numbers of runs made under `METHODOLOGY.md`.

## State

| Part | State |
|---|---|
| method, formats, package format | protocol version 2 (`METHODOLOGY.md`); the runs below follow version 1 and are read with the text of the commit their manifest names. A change of how a run is made or judged is a new protocol version, a change of a prompt a new template id. The questions of models, sample, attempts and the channel of the headline numbers are answered (`METHODOLOGY.md` 12). |
| inputs | `matrix` (query categories from every source framework that states them, each item named `FindResult` so that no prompt names the category) and `external` (excerpts of open-source projects cut to what the tool reads, judged to level 3, and `jpetstore-MyBatis` to level 4 by 13 items; the notes of the changes are in `NOTICE.md`, not in the files or the scripts). References of `matrix` are verified against stored expected results, none yet by running the source. The biases of every population are stated in `METHODOLOGY.md` 3.1 and 11 and in `inputs/README.md`. |
| adversarial inputs | `adversarial-model`, `adversarial-tool` and `untranslatable`: hand-written, each for one target, each with hand-written replies judged by both judges that show what the input is chosen for. The inputs `…-MF1` and `…-TF1` trap on facts of the mapping, read through queries. The membership of `adversarial-tool` was checked against the tool of 2026-12-16 (the working tree after commit `9e10655` with the fixes of that day): the items it translated in both variants moved to `adversarial-model`. Three inputs whose source methods were all named `Query` had them renamed after their items, and the check was repeated over them: the one item the tool translated in both variants is a control, which stays (`inputs/README.md`). On 2026-12-17 the membership was checked against the tree that carries `2.5.0`, before the tag, with instances published from the working tree: two items of `Dapper-Hibernate-TF1` moved to a new input `adversarial-model/Dapper-Hibernate-MF1`. It was confirmed against the tag by `runs/2026-12-17-headline`, whose instances were built from the tag: the one item the tool translates there in both variants is the control `FindProductsBySku` of `EFCore-Dapper-T2`, which stays. |
| benchmark inputs | `benchmark`: 452 queries of LDBC SNB, FIBEN and SEDE as inputs in Dapper, one query each, taken from the catalogs the release `2.5.0` of the tool serves and admitted by rules that look at no producer ([`inputs/README.md`](inputs/README.md)). Their data sets are not in git: [`datasets/`](datasets/README.md) downloads each from its publisher, checks it and loads it into the SQL Server of the judges, where the fixture of an input names its tables by synonyms. A rehearsal took the tool over one pair per stratum in both variants through both judges. [`runs/2026-12-24-subscription-benchmark`](runs/2026-12-24-subscription-benchmark) reads 90 of them, the quota 5 a stratum, with the tool and one model. |
| prompt templates | `schema-2`, `no-schema-2`, and for the further variants `few-shot-1`, `repair-1`, `tools-1`, `docs-1`, `caution-1` and `after-tool-1`; each but `repair-1` and `after-tool-1` states the settings of the caller's environment. `schema-1` and `no-schema-1` are those of the runs of version 1. The worked examples of `few-shot` agree at level 4 for each of the six frameworks. `schema-2`, `no-schema-2`, `few-shot-1`, `docs-1` and `repair-1` have attempts of models in the rehearsals of version 2, `schema-2`, `few-shot-1` and `repair-1` also in its first run and `docs-1` in its second; `caution-1` has attempts in `runs/2026-12-27-subscription-caution`, which had no rehearsal; `tools-1` and `after-tool-1` have none |
| corpus of the documentation | the documentation of five targets at their pinned versions, from the projects' repositories (`prompts/corpus.json`); none of NHibernate, whose reference documentation is under a licence a prompt cannot meet. Fetched and checked; its retrieval was read over the prompts of `docs` of a scratch run and returns passages on the constructs of the input for most cells, mixed with passages that only share words. |
| judges | both run a reply in a container on the internal network of `judge/compose.yml`, which reaches the SQL Server of the judges and nothing else, and both pass their self-tests there; the .NET judge of the runs below ran on the host (protocol version 1). Both judge on the pinned SQL Server 2022 and compare values by one rule (`judge/values-parity.tsv`); a reply that ends a judge gets a verdict at level 0, and an item that changes the fixture is noted and the fixture loaded again. A rehearsal took the tool's artifacts of every cell of the three adversarial populations and of a stratified sample of `matrix` and `external` (quota 1, both variants) through both. Both judge a run in batches; the .NET judge judged the 580 verdicts of the .NET cells of that rehearsal in about 70 seconds, against about 7 seconds per verdict with a process for each, and wrote the verdicts a process for each writes. |
| drivers | `exp` and `attempt` pass their tests. The tool's driver ran against two instances of the tool, over the cells of that rehearsal and, with `--cold`, against the containers of `tool/compose.yml`, over cells of `tools` and `docs` and through `exp repair`; with the templates of version 2 a rehearsal of 16 cells of `schema`, `few-shot`, `docs`, `tools` and `repair` went from `exp sample` to a reported run frozen against it. The driver of the protocol `anthropic` made the attempts of the runs below; the protocol `client` made the attempts of the two subscription producers of the channels run through Claude Code, each with its request captured and accepted; the protocol `openai` made the attempts of `qwen3-5-9b-local` against a llama.cpp server. The loop of tool calls of the variant `tools` ran against stub servers, a stub of the judge and a test corpus only. The prompts of `docs` were rendered over the real corpus in a scratch run and for `runs/2026-12-24-subscription-docs`. `exp repair` ran over a scratch run with hand-written replies, the .NET judge and a package. |
| producer settings | a file for every method tried before and for each model the method names: the tool at `2.5.0` and `2.5.1`, four models of Anthropic and one of OpenAI over `api`, three through Claude Code, one of them (Claude Opus 5.6) also at the efforts `low`, `medium` and `max`, Codex and ChatGPT through packages, Qwen3.5-9B on `local` in two settings (`qwen3-5-9b-local`, `qwen3-5-9b-local-64k`). The driver reads and checks each of them; `claude-haiku-5-5-api`, `claude-sonnet-5-5-api`, `claude-fable-5-2-api`, `claude-fable-5-2-subscription`, `claude-opus-5-5-subscription`, `claude-opus-5-6-subscription` at its four efforts, `qwen3-5-9b-local` and the tool have attempts in the runs below, the others sent no request. What is set, read or measured at the freeze is listed in `producers/README.md`. A producer can join a run after its freeze (`exp run add-producer`). |
| analyses | [`analyses/2026-12-27-tool-and-model`](analyses/2026-12-27-tool-and-model/findings.md), over four subscription runs: what the tool and a model would reach together, an upper bound chosen by the verdicts, and how many silent errors a comparison of three attempts of one model shows |
| runs | Two runs of version 2 with three attempts a cell of Claude Opus 5.6 through Claude Code and the tool `2.5.1` once, over the 23 cells of `adversarial-model` and `untranslatable`, read against the same model at `high` in `schema` in `runs/2026-12-25-subscription-attempts`. Every attempt is made and judged; neither run had a rehearsal. [`runs/2026-12-27-subscription-effort`](runs/2026-12-27-subscription-effort): the efforts `low`, `medium` and `max`. Correct attempts over `adversarial-model` are 40, 36 and 40 of 57 against 39 at `high`; silent errors, where fewer is better, 36, 33 and 10 against 33. `max` costs six times as much as `high`, and seven of its 69 replies are cut at the output cap ([`findings.md`](runs/2026-12-27-subscription-effort/findings.md)). [`runs/2026-12-27-subscription-caution`](runs/2026-12-27-subscription-caution): the variant `caution` at `high`. 44 of 57 correct attempts against 39 and 18 silent errors against 33; half of the correct items carry a warning, against 8 % ([`findings.md`](runs/2026-12-27-subscription-caution/findings.md)). The 216 and 57 items with other rows were read by two agents running Claude Opus 5.6, the model the runs measure, with the same readings, and by no person (`deviations` of each `run.json`). One run of version 2 with three attempts a cell of two models: [`runs/2026-12-25-subscription-attempts`](runs/2026-12-25-subscription-attempts), the 23 cells of `adversarial-model` and `untranslatable` in `schema`, under the prompts `runs/2026-12-23-subscription` has for them, with the tool `2.5.1` once and Claude Fable 5.2 and Claude Opus 5.6 through Claude Code three times a cell, both frozen with the run. Every attempt is made and judged, none truncated. Over `adversarial-model` each model has 39 of 57 correct attempts: by attempt number 13, 11 and 15 of 19 for Fable 5.2 and 11, 14 and 14 for Opus 5.6, and the three attempts of a cell differ in 4 and in 6 of the 19 cells. Its 157 items with other rows were read by two agents running Claude Opus 5.6, a model the run measures, with the same readings, and by no person (`deviations` of its `run.json`). Six runs of version 2, all with one attempt a cell, the tool `2.5.1` and Claude Fable 5.2 through Claude Code. [`runs/2026-12-26-subscription-no-schema`](runs/2026-12-26-subscription-no-schema): `no-schema` over the 62 pairs of `external`, `adversarial-model`, `adversarial-tool` and `untranslatable` that the runs of 2026-12-23 and 2026-12-24 have in `schema`, without Claude Opus 5.6. Every attempt is made and judged, three of Fable 5.2 truncated at the output cap. Without the schema the tool loses 11 of its correct items, none of them silently, and the mapped classes of a source that states no key; Fable 5.2 shows no difference beyond the spread between its attempts ([`findings.md`](runs/2026-12-26-subscription-no-schema/findings.md)). Its 58 items with other rows were read by two agents running Claude Opus 5.6, with the same readings, and by no person (`deviations` of its `run.json`). [`runs/2026-12-25-subscription-matrix`](runs/2026-12-25-subscription-matrix): `matrix` at the quota 1 in `schema`, 232 cells of 58 query categories in 30 directions, without Claude Opus 5.6. Every attempt is made and judged, none truncated: 232 of 232 correct attempts of the tool, 231 of 232 of Fable 5.2. The one item with other rows, `matrix/QuantifiedComparisonOverAll-EFCore` into EclipseLink, was read by two agents running Claude Opus 5.6, with the same reading, and by no person. Frozen with changes in the working tree (`deviations` of its `run.json`). Claude Opus 5.6 through Claude Code joined the four runs of 2026-12-23 and 2026-12-24 on 2026-12-25 by `exp run add-producer`, with every attempt made and judged and none truncated; its items with other rows, 59 in `runs/2026-12-23-subscription` and 21 in `runs/2026-12-24-subscription-docs`, were read by two agents running Claude Opus 5.6, the model it measures, with the same readings, and by no person (`deviations` of each `run.json`). [`runs/2026-12-24-subscription-benchmark`](runs/2026-12-24-subscription-benchmark): `benchmark` at the quota 5 in `schema`, 90 cells. Every attempt is made and judged; no item returned other rows, so it has no rater. One attempt of the tool has its verdicts from a judging without a batch (`deviations` of its `run.json`). [`runs/2026-12-24-subscription-external`](runs/2026-12-24-subscription-external): the 20 cells of `external` whole in `schema` that `runs/2026-12-23-subscription` does not hold, so the two runs together have `external` whole in `schema`. Every attempt is made and judged; the 6 items with other rows, all of the tool, were read by two agents running Claude Opus 5.6, with the same readings. [`runs/2026-12-24-subscription-docs`](runs/2026-12-24-subscription-docs): the cells of the further run in `docs`, 33 cells, none for NHibernate, which has no corpus. Every attempt is made and judged, one truncated at the output cap. The 44 items with other rows were read by `p1` and by two agents running Claude Opus 5.6, with the same readings. Frozen with changes in the working tree (`deviations` of its `run.json`). [`runs/2026-12-23-subscription`](runs/2026-12-23-subscription), the cells of the further run in `schema`, `few-shot` and `repair`. Every attempt is made and judged, two of them truncated at the output cap. Its items were rated by two agents running Claude Opus 5.6; the sheet of 100 items drawn for a person is answered by `p1`, with the same readings (`deviations` of its `run.json`). Four rehearsals of version 2, not reported: [`runs/2026-12-23-rehearsal`](runs/2026-12-23-rehearsal) (the models over `api`, `schema` and `no-schema`), [`runs/2026-12-23-rehearsal-subscription`](runs/2026-12-23-rehearsal-subscription) (Claude Fable 5.2 through Claude Code, `schema`, `few-shot`, `docs` and `repair`), [`runs/2026-12-25-rehearsal-subscription-opus`](runs/2026-12-25-rehearsal-subscription-opus) (Claude Opus 5.6 through Claude Code over the same cells) and [`runs/2026-12-26-rehearsal-subscription-no-schema`](runs/2026-12-26-rehearsal-subscription-no-schema) (Claude Fable 5.2 through Claude Code, `no-schema`). Three of protocol version 1, all from the commit of the tag `2.5.0` at one site, each with its manifest, ledger, replies, verdicts and `summary.md`. [`runs/2026-12-17-rehearsal`](runs/2026-12-17-rehearsal): ten cells through every step, the tool and Claude Haiku 5.5; not reported. [`runs/2026-12-17-headline`](runs/2026-12-17-headline): the headline list (`matrix` at the quota 1, the other populations whole, `schema` and `no-schema`), the tool and Claude Haiku 5.5 over `api` with three attempts. [`runs/2026-12-17-channels`](runs/2026-12-17-channels): the channels list (`schema`), the tool and Claude Sonnet 5.5 over `api` with three attempts; Claude Code with Claude Opus 5.5 and with Claude Fable 5.2 (`subscription`) joined it on 2026-12-19 by `exp run add-producer`, Opus 5.5 with every attempt made and judged, Fable 5.2 with the attempts its weekly usage window allowed, 20 of 126, over a part of the cells; its other rows stay unmade, and Fable 5.2 is measured again in a run of version 2; Qwen3.5-9B on `local` joined it on 2026-12-21 with one attempt over each of the 36 cells its context admits, all made and judged, after a rehearsal of its server (`producers/README.md`). The producers of `METHODOLOGY.md` 12 are measured in runs of version 2, which are new folders. Every item of the three runs that returned other rows was rated on 2026-12-20 by two raters, agents running Claude Opus 5.5, against the rubric of `METHODOLOGY.md` 6.3 (`ratings.tsv`); they agree on 645 of 650, and on all 37 items of Qwen3.5-9B, rated on 2026-12-22 the same way; every summary has the outcomes of its items. What a run departs from the method in is in `deviations` of its `run.json`. All three were judged again whole on 2026-12-22 by one judge tree, the last of version 1, with the same verdicts as before. The judges of version 2 are another tree, so `exp judge` adds no verdict to them, and they are not judged again. |

## Setting up a machine

What a run needs once on a computer, before the commands of [`drivers/README.md`](drivers/README.md). The judges and the tool run in Docker; the two drivers run on the host, because they call `git`, start the judges and the client of a subscription, and write the many small files of a run.

Prerequisites: Docker with Compose, the .NET SDK 10 for the drivers, git, a `bash` (Git Bash on Windows, which `exp` starts for the scripts of the judges), and the network for the first build. The commands run from this folder in that `bash`; on Git Bash a `docker` command that names a path inside a container needs `MSYS_NO_PATHCONV=1`.

| Step | Command |
|---|---|
| 1. the SQL Server of the judges | `docker compose -f judge/compose.yml up -d --wait sqlserver` |
| 2. the two judges | `docker compose -f judge/compose.yml --profile judge build` |
| 3. the drivers | `dotnet build drivers/Exp -c Release` and `dotnet build drivers/Attempt -c Release` |
| 4. the self-tests | `bash judge/dotnet/selftest/selftest.sh` and `bash judge/java/selftest/selftest.sh` |
| 5. the inputs, and the corpus for the variants `docs` and `tools` | `exp inputs check`, `exp corpus fetch` |
| 6. the data sets, for the population `benchmark` only | `bash datasets/load.sh ldbc fiben sede`: about 620 MB downloaded and checked against `dataset.json`, about 6.4 GB loaded; a database that already holds its set is left as it is |
| 7. the catalog database of the tool | `MSYS_NO_PATHCONV=1 docker compose -f judge/compose.yml exec -T sqlserver /opt/mssql-tools18/bin/sqlcmd -C -S localhost -U sa -P Experiments_123 -Q "IF DB_ID('ExperimentsCatalog') IS NULL CREATE DATABASE ExperimentsCatalog"` |
| 8. the two instances of the tool | `export EXPERIMENTS_TOOL_COMMIT=<the full commit of the release tag>` and `docker compose -f tool/compose.yml up -d --build --wait`: the image is built from the release commit of the public repository (`producers/README.md`, *The build of the instances*). `tool-schema` on port 5072 reads its catalog from the database of step 7, `tool-no-schema` on port 5073 has none. The driver records the state of the catalog per attempt in `note` of the ledger: `Reached` or `Unused` for `schema`, `NotConfigured` for `no-schema` |
| 9. the local model, for `qwen3-5-9b-local-64k` only | the server of `producers/README.md`, *The local server*, with the weight file its hash names |

The variables, set in the shell that runs the step:

| Variable | Needed by | Value |
|---|---|---|
| `EXPERIMENTS_CATALOG_CONNECTION` | `attempt make` of the tool | the database of step 7: `Server=localhost,1450;Database=ExperimentsCatalog;User ID=sa;Password=Experiments_123;TrustServerCertificate=true` |
| `EXPERIMENTS_TOOL_COMMIT`, `EXPERIMENTS_TOOL_VERSION` | `tool/compose.yml` | the full commit of the release tag, `git rev-parse 2.5.1^0`: no default, every command of the file needs it. The version unset: `2.5.1` |
| `ANTHROPIC_API_KEY`, `OPENAI_API_KEY` | `attempt make` of the producers of `api` (`apiKeyVariable` of their files) | the key |
| `EXPERIMENTS_CLIENT_FOLDER` | `attempt make` of the producers of `subscription` | an empty folder outside any repository, with no instruction file in it or above it |
| `EXPERIMENTS_PRIVATE_NAMES` | `exp check` | names that must not stand in a run folder, such as another machine and its user |
| `EXPERIMENTS_SQL_PORT`, `EXPERIMENTS_SA_PASSWORD` | `judge/compose.yml`; the password also `tool/compose.yml` | unset: port 1450 and the password of `judge/compose.yml` |
| `EXPERIMENTS_JUDGE_PARALLEL`, `EXPERIMENTS_BATCH_SIZE`, `EXPERIMENTS_QUERY_TIMEOUT`, `EXPERIMENTS_KEEP_SCHEMA` | the judges | unset: the defaults of `judge/README.md` |
| `EXPERIMENTS_ROOT` | `exp`, the tool `check` of `attempt` | unset: found from the run folder |

A reply reaches none of them: both judges run it in a container on the internal network of `judge/compose.yml`, which reaches the SQL Server of the judges and nothing else, and the container gets only the variables `compose.yml` names.

## Order of work

[`drivers/README.md`](drivers/README.md) gives the commands in the order of a run. [`judge/README.md`](judge/README.md) says how each judge is built and started.

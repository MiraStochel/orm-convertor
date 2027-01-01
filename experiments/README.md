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

A package is built outside the repository (`exp package build --out <folder>`): it leaves the site, and only its record in `packages/` stays. An open package (`--open manual` or `--open api`) names no model: the person who makes its attempts brings one, and may leave the folder to an agent.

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
| method, formats, package format | protocol version 2 (`METHODOLOGY.md`). The three runs of 2026-12-17 follow version 1 and are read with the text of the commit their manifest names. A change of how a run is made or judged is a new protocol version, a change of a prompt a new template id. |
| inputs | six populations, each with its biases in [`inputs/README.md`](inputs/README.md) and `METHODOLOGY.md` 3.1 and 11. `matrix`: the query categories from every source framework that states them; its references are verified against stored expected results, none by running the source. `external`: excerpts of open-source projects cut to what the tool reads, judged to level 3, and `jpetstore-MyBatis` to level 4. `adversarial-model`, `adversarial-tool` and `untranslatable`: hand-written, each for one target, each with hand-written replies judged by both judges that show what the input is chosen for; the membership of `adversarial-tool` is confirmed against each measured release of the tool, `2.5.0` by `runs/2026-12-17-headline` and `2.5.1` by `runs/2027-01-01-batch-headline`. `benchmark`: 452 queries of LDBC SNB, FIBEN and SEDE as inputs in Dapper, taken from the catalogs the release `2.5.0` of the tool serves and admitted by rules that look at no producer; [`datasets/`](datasets/README.md) downloads, checks and loads their data sets. |
| prompt templates | `schema-2`, `no-schema-2`, `few-shot-1`, `repair-1`, `tools-1`, `docs-1`, `caution-1` and `after-tool-1`, each with attempts of models in the runs below; `schema-1` and `no-schema-1` are those of the runs of version 1. |
| corpus of the documentation | the documentation of five targets at their pinned versions, from the projects' repositories (`prompts/corpus.json`); none of NHibernate, whose reference documentation is under a licence a prompt cannot meet. |
| judges | both run a reply in a container on the internal network of `judge/compose.yml`, which reaches the SQL Server of the judges and nothing else. Both judge on the pinned SQL Server 2022, compare values by one rule (`judge/values-parity.tsv`) and pass their self-tests. The .NET judge of the runs of version 1 ran on the host. |
| drivers | `exp` and `attempt` pass their tests. Every protocol of `attempt` made attempts of the runs below: `orm-convertor-http` (the tool), `anthropic`, `anthropic-batch`, `openai` (a llama.cpp server, and two hosts through OpenRouter), `client` (Claude Code), and `manual` through a package. The open package (`PACKAGE.md`) came back once, made by hand with a command-line client; its form `api` made attempts against a stub of an endpoint alone, and its program for macOS was not run. |
| producer settings | a file for the tool at `2.5.0` and `2.5.1` and for every model and channel the method names; [`producers/README.md`](producers/README.md) lists them and what is set, read or measured at the freeze. A producer can join a run after its freeze (`exp run add-producer`). |
| analyses | [`analyses/2026-12-27-tool-and-model`](analyses/2026-12-27-tool-and-model/findings.md): what the tool and a model would reach together, and how many silent errors a comparison of three attempts of one model shows. [`analyses/2026-12-28-delivered`](analyses/2026-12-28-delivered/findings.md): which classes and queries of the source the replies deliver, and which correct attempts are not complete. [`analyses/2026-12-28-content`](analyses/2026-12-28-content/findings.md): whether the translated queries of the external projects without items return the right rows. |

## Runs

What a run shows is in its `findings.md`, every number in its `summary.md`, and what it departs from the method in is in `deviations` of its `run.json`. Every run has the tool as a producer, once a cell: `2.5.0` in the runs of version 1, `2.5.1` in those of version 2. A producer after "joined" was added by `exp run add-producer` after the freeze.

| Run | Pairs of an input and a target | Variants | Models, attempts a cell |
|---|---|---|---|
| [`2026-12-17-headline`](runs/2026-12-17-headline) ([findings](runs/2026-12-17-headline/findings.md)), version 1 | the headline list, 294: `matrix` at the quota 1, the other populations whole | `schema`, `no-schema` | Claude Haiku 5.5 over `api`, 3 |
| [`2026-12-17-channels`](runs/2026-12-17-channels) ([findings](runs/2026-12-17-channels/findings.md)), version 1 | the channels list, 42: `external` at the quota 1, `adversarial-model`, `adversarial-tool`, `untranslatable` | `schema` | Claude Sonnet 5.5 over `api`, 3; joined: Claude Opus 5.5 through Claude Code, 3; Claude Fable 5.2 through Claude Code, the 20 attempts of 126 its weekly usage window allowed; Qwen3.5-9B on `local`, 1 over the 36 cells its context admits |
| [`2026-12-23-subscription`](runs/2026-12-23-subscription) ([findings](runs/2026-12-23-subscription/findings.md)) | the further run, the same 42 | `schema`, `few-shot`, then `repair` | Claude Fable 5.2 through Claude Code, 1; joined: Claude Opus 5.6 through Claude Code, DeepSeek V4.1 Flash 1214 and Qwen4-35B-A3B over `api`, 1 each; GPT-6.2 Sol at `xhigh` in `schema` alone, 1, made at another site through the open package |
| [`2026-12-24-subscription-docs`](runs/2026-12-24-subscription-docs) ([findings](runs/2026-12-24-subscription-docs/findings.md)) | the further run without the target NHibernate, 33 | `docs` | as above without GPT-6.2 Sol |
| [`2026-12-24-subscription-external`](runs/2026-12-24-subscription-external) ([findings](runs/2026-12-24-subscription-external/findings.md)) | the 20 cells of `external` the run of 2026-12-23 does not hold | `schema` | the same |
| [`2026-12-24-subscription-benchmark`](runs/2026-12-24-subscription-benchmark) ([findings](runs/2026-12-24-subscription-benchmark/findings.md)) | `benchmark` at the quota 5, 90 | `schema` | the same |
| [`2026-12-25-subscription-matrix`](runs/2026-12-25-subscription-matrix) ([findings](runs/2026-12-25-subscription-matrix/findings.md)) | `matrix` at the quota 1, 232 | `schema` | Claude Fable 5.2 through Claude Code, 1 |
| [`2026-12-25-subscription-attempts`](runs/2026-12-25-subscription-attempts) ([findings](runs/2026-12-25-subscription-attempts/findings.md)) | `adversarial-model` and `untranslatable`, 23 | `schema` | Claude Fable 5.2 and Claude Opus 5.6 through Claude Code, 3; joined: DeepSeek V4.1 Flash 1214 and Qwen4-35B-A3B over `api`, 3 |
| [`2026-12-26-subscription-no-schema`](runs/2026-12-26-subscription-no-schema) ([findings](runs/2026-12-26-subscription-no-schema/findings.md)) | `external` whole and the three hand-written populations, 62 | `no-schema` | Claude Fable 5.2 through Claude Code, 1; joined: Claude Opus 5.6 through Claude Code, DeepSeek V4.1 Flash 1214 and Qwen4-35B-A3B over `api`, 1 each |
| [`2026-12-27-subscription-effort`](runs/2026-12-27-subscription-effort) ([findings](runs/2026-12-27-subscription-effort/findings.md)) | `adversarial-model` and `untranslatable`, 23 | `schema` | Claude Opus 5.6 through Claude Code at the efforts `low`, `medium` and `max`, 3 each; `high` is in the run of 2026-12-25 |
| [`2026-12-27-subscription-caution`](runs/2026-12-27-subscription-caution) ([findings](runs/2026-12-27-subscription-caution/findings.md)) | the same 23 | `caution` | Claude Opus 5.6 through Claude Code, 3 |
| [`2026-12-27-subscription-after-tool`](runs/2026-12-27-subscription-after-tool) ([findings](runs/2026-12-27-subscription-after-tool/findings.md)) | `external`, the three hand-written populations and `benchmark` at the quota 5, 152; a model gets the 24 where a user of the tool sees that its translation is not complete | `schema` (the tool), `after-tool` | Claude Fable 5.2 through Claude Code, 1; joined: Claude Opus 5.6 through Claude Code, DeepSeek V4.1 Flash 1214 and Qwen4-35B-A3B over `api`, 1 each |
| [`2026-12-30-tools`](runs/2026-12-30-tools) ([findings](runs/2026-12-30-tools/findings.md)) | the further run, 42 | `tools` | DeepSeek V4.1 Flash 1214 and Qwen4-35B-A3B over `api`, 1 |
| [`2026-12-31-batch-further`](runs/2026-12-31-batch-further) ([findings](runs/2026-12-31-batch-further/findings.md)) | the further run, 42; `docs` over 33 | `schema`, `few-shot`, `docs`, `tools`, then `repair` | Claude Haiku 5.5 over `api-batch`, 3 |
| [`2026-12-31-batch-tools`](runs/2026-12-31-batch-tools) ([findings](runs/2026-12-31-batch-tools/findings.md)) | the three hand-written populations, 32 | `schema`, `tools`, then `repair` | Claude Opus 5.6 over `api-batch`, 1 |
| [`2027-01-01-batch-tools-attempts`](runs/2027-01-01-batch-tools-attempts) ([findings](runs/2027-01-01-batch-tools-attempts/findings.md)) | the same 32 | `schema`, `tools`, then `repair` | Claude Opus 5.6 over `api-batch`, 3 |
| [`2027-01-01-batch-headline`](runs/2027-01-01-batch-headline) ([findings](runs/2027-01-01-batch-headline/findings.md)) | `matrix` at the quota 1 and the three hand-written populations whole, 264 | `schema`, `no-schema` | Claude Haiku 5.5 over `api-batch`, 3 |
| [`2027-01-01-batch-external`](runs/2027-01-01-batch-external) ([findings](runs/2027-01-01-batch-external/findings.md)) | `external` whole, 30 | `schema`, `no-schema` | Claude Haiku 5.5 over `api-batch`, 3 |
| [`2027-01-01-batch-benchmark`](runs/2027-01-01-batch-benchmark) ([findings](runs/2027-01-01-batch-benchmark/findings.md)) | `benchmark` at the quota 5, 90 | `schema` | Claude Haiku 5.5 over `api-batch`, 3 |

The rehearsals are not reported: [`2026-12-17-rehearsal`](runs/2026-12-17-rehearsal) of version 1, and of version 2 [`2026-12-23-rehearsal`](runs/2026-12-23-rehearsal) (the models over `api`), [`2026-12-23-rehearsal-subscription`](runs/2026-12-23-rehearsal-subscription) and [`2026-12-25-rehearsal-subscription-opus`](runs/2026-12-25-rehearsal-subscription-opus) (Claude Fable 5.2 and Claude Opus 5.6 through Claude Code), [`2026-12-26-rehearsal-subscription-no-schema`](runs/2026-12-26-rehearsal-subscription-no-schema), [`2026-12-30-rehearsal-tools`](runs/2026-12-30-rehearsal-tools) and [`2026-12-30-rehearsal-open-weights`](runs/2026-12-30-rehearsal-open-weights) (the two models over OpenRouter). The runs of 2026-12-27, of 2026-12-31 and of 2027-01-01 had none, which their `deviations` state.

The items that returned other rows are rated under the rubric of `METHODOLOGY.md` 6.3; the readers of each run are in its `deviations`.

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
| `ANTHROPIC_API_KEY`, `OPENAI_API_KEY` | `attempt make` of the producers of `api` and `api-batch` (`apiKeyVariable` of their files) | the key |
| `EXPERIMENTS_CLIENT_FOLDER` | `attempt make` of the producers of `subscription` | an empty folder outside any repository, with no instruction file in it or above it |
| `EXPERIMENTS_PRIVATE_NAMES` | `exp check` | names that must not stand in a run folder, such as another machine and its user |
| `EXPERIMENTS_SQL_PORT`, `EXPERIMENTS_SA_PASSWORD` | `judge/compose.yml`; the password also `tool/compose.yml` | unset: port 1450 and the password of `judge/compose.yml` |
| `EXPERIMENTS_JUDGE_PARALLEL`, `EXPERIMENTS_BATCH_SIZE`, `EXPERIMENTS_QUERY_TIMEOUT`, `EXPERIMENTS_KEEP_SCHEMA` | the judges | unset: the defaults of `judge/README.md` |
| `EXPERIMENTS_ROOT` | `exp`, the tool `check` of `attempt` | unset: found from the run folder |

A reply reaches none of them: both judges run it in a container on the internal network of `judge/compose.yml`, which reaches the SQL Server of the judges and nothing else, and the container gets only the variables `compose.yml` names.

## Order of work

[`drivers/README.md`](drivers/README.md) gives the commands in the order of a run. [`judge/README.md`](judge/README.md) says how each judge is built and started.

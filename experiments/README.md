# Experiments

Comparison of ORM translation by a language model with translation by a deterministic tool: correctness, time and money.

This folder is self-contained. It holds the method, the inputs, the prompts, the records of runs and the results. Nothing in a run reads `ORMConvertor/` or `docs/`, and nothing there depends on this folder. The one program that read the tool's test data is the import of the inputs, run once at a named commit and kept as provenance (`inputs/_import/`). The tool is one producer among others and is used only through its public interface (the HTTP API of a released version).

## Documents

| File | Content |
|---|---|
| [`METHODOLOGY.md`](METHODOLOGY.md) | the protocol: questions, inputs, producers, channels, correctness, time, cost, integrity, the questions answered before the freeze |
| [`FORMATS.md`](FORMATS.md) | the files the parts exchange: an input, cells, a prompt, a reply, a run folder, a verdict, a producer file, the interface of the judge |
| [`PACKAGE.md`](PACKAGE.md) | the attempt package: prompts handed to another person on another computer, and what comes back |
| [`PRELIMINARY.md`](PRELIMINARY.md) | the runs made before this method and why their numbers are not used |
| [`CHANGELOG.md`](CHANGELOG.md) | every change of the method, the inputs, the prompts and the code of this folder, by date |

Choices are not recorded as separate decision files. A change and its reason go into the changelog.

## Layout

```
experiments/
  README.md  METHODOLOGY.md  FORMATS.md  PACKAGE.md  PRELIMINARY.md  CHANGELOG.md
  inputs/<set>/<input>/       frozen input: source files, schema, fixture data, items, references
  inputs/_import/             the program that made the inputs, kept as provenance
  datasets/<set>/             where the data set of a benchmark comes from and the scripts that load it;
                              load.sh downloads it and loads it into the SQL Server of the judges
  prompts/                    prompt templates, one file per template id, never edited after use;
                              frameworks.json with the pinned versions; corpus.json, the manifest of
                              the documentation of the targets, and CORPUS-NOTICES.md
  corpus/<Framework>/         the documentation of a target as `exp corpus fetch` downloads it
                              (not in git)
  producers/                  one settings file per producer: model, channel, parameters, price list
                              with its date; examples/ per protocol; README with what is set at the freeze
  judge/dotnet/               judge of the targets Dapper, EFCore, NHibernate
  judge/java/                 judge of the targets Hibernate, EclipseLink, MyBatis, run in a container
  judge/compose.yml           the SQL Server and the container of the Java judge
  drivers/Exp/                exp: cells, run folder, prompts, packages, judging, repair round,
                              ratings, summary, privacy check
  drivers/Attempt/            attempt: makes the attempts, one protocol per channel, the loop of
                              tool calls, and the tool over its HTTP interface with its timings
  drivers/Shared/             source files both compile: the feedback of a verdict, the start of a
                              judge, the passages and the ranking of the corpus
  packages/                   records of the packages handed out (a package is built on demand)
  runs/<date>-<name>/         one run: manifest, cells, ledger, prompts, replies, verdicts, items,
                              timings, summary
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
| method, formats, package format | written, and frozen for the runs below: a change is a new protocol version or a new template id. The questions of models, sample, attempts and the channel of the headline numbers are answered (`METHODOLOGY.md` 12). |
| inputs | `matrix` (query categories from every source framework that states them, each item named `FindResult` so that no prompt names the category) and `external` (excerpts of open-source projects cut to what the tool reads, judged to level 3, and `jpetstore-MyBatis` to level 4 by 13 items; the notes of the changes are in `NOTICE.md`, not in the files or the scripts). References of `matrix` are verified against stored expected results, none yet by running the source. The biases of every population are stated in `METHODOLOGY.md` 3.1 and 11 and in `inputs/README.md`. |
| adversarial inputs | `adversarial-model`, `adversarial-tool` and `untranslatable`: hand-written, each for one target, each with hand-written replies judged by both judges that show what the input is chosen for. The inputs `…-MF1` and `…-TF1` trap on facts of the mapping, read through queries. The membership of `adversarial-tool` was checked against the tool of 2026-12-16 (the working tree after commit `9e10655` with the fixes of that day): the items it translated in both variants moved to `adversarial-model`. Three inputs whose source methods were all named `Query` had them renamed after their items, and the check was repeated over them: the one item the tool translated in both variants is a control, which stays (`inputs/README.md`). On 2026-12-17 the membership was checked against the tree that carries `2.5.0`, before the tag, with instances published from the working tree: two items of `Dapper-Hibernate-TF1` moved to a new input `adversarial-model/Dapper-Hibernate-MF1`. It was confirmed against the tag by `runs/2026-12-17-headline`, whose instances were built from the tag: the one item the tool translates there in both variants is the control `FindProductsBySku` of `EFCore-Dapper-T2`, which stays. |
| benchmark inputs | `benchmark`: 452 queries of LDBC SNB, FIBEN and SEDE as inputs in Dapper, one query each, taken from the catalogs the release `2.5.0` of the tool serves and admitted by rules that look at no producer ([`inputs/README.md`](inputs/README.md)). Their data sets are not in git: [`datasets/`](datasets/README.md) downloads each from its publisher, checks it and loads it into the SQL Server of the judges, where the fixture of an input names its tables by synonyms. A rehearsal took the tool over one pair per stratum in both variants through both judges. No model has made an attempt over them, and no run under `runs/` reads them. |
| prompt templates | `schema-1`, `no-schema-1`, and for the further variants `repair-1`, `tools-1` and `docs-1` |
| corpus of the documentation | the documentation of five targets at their pinned versions, from the projects' repositories (`prompts/corpus.json`); none of NHibernate, whose reference documentation is under a licence a prompt cannot meet. Fetched and checked; its retrieval was read over the prompts of `docs` of a scratch run and returns passages on the constructs of the input for most cells, mixed with passages that only share words. |
| judges | both pass their self-tests. Both judge on the pinned SQL Server 2022 and compare values by one rule (`judge/values-parity.tsv`); a reply that ends a judge gets a verdict at level 0, and an item that changes the fixture is noted and the fixture loaded again. A rehearsal took the tool's artifacts of every cell of the three adversarial populations and of a stratified sample of `matrix` and `external` (quota 1, both variants) through both. Both judge a run in batches; the .NET judge judged the 580 verdicts of the .NET cells of that rehearsal in about 70 seconds, against about 7 seconds per verdict with a process for each, and wrote the verdicts a process for each writes. |
| drivers | `exp` and `attempt` pass their tests. The tool's driver ran against two instances of the tool, over the cells of that rehearsal and, on a few cells, with `--cold`, over cells of `tools` and `docs` and through `exp repair`. The driver of the protocol `anthropic` made the attempts of the runs below; the protocol `client` made the attempts of the two subscription producers of the channels run through Claude Code, each with its request captured and accepted; the protocol `openai` ran against stub servers only. The loop of tool calls of the variant `tools` ran against stub servers, a stub of the judge and a test corpus only. The prompts of `docs` were rendered over the real corpus in a scratch run. `exp repair` ran over a scratch run with hand-written replies, the .NET judge and a package. |
| producer settings | a file for every method tried before and for each model the method names: the tool at `2.5.0`, four models of Anthropic over `api`, two through Claude Code, Codex and ChatGPT through packages, Qwen3.5-9B on `local`. The driver reads and checks each of them; `claude-haiku-5-5-api`, `claude-sonnet-5-5-api`, `claude-fable-5-2-subscription`, `claude-opus-5-5-subscription`, `qwen3-5-9b-local` and the tool have attempts in the runs below, the others sent no request. What is set, read or measured at the freeze is listed in `producers/README.md`. A producer can join a run after its freeze (`exp run add-producer`). |
| runs | Three, all from the commit of the tag `2.5.0` at one site, each with its manifest, ledger, replies, verdicts and `summary.md`. [`runs/2026-12-17-rehearsal`](runs/2026-12-17-rehearsal): ten cells through every step, the tool and Claude Haiku 5.5; not reported. [`runs/2026-12-17-headline`](runs/2026-12-17-headline): the headline list (`matrix` at the quota 1, the other populations whole, `schema` and `no-schema`), the tool and Claude Haiku 5.5 over `api` with three attempts. [`runs/2026-12-17-channels`](runs/2026-12-17-channels): the channels list (`schema`), the tool and Claude Sonnet 5.5 over `api` with three attempts; Claude Code with Claude Opus 5.5 and with Claude Fable 5.2 (`subscription`) joined it on 2026-12-19 by `exp run add-producer`, Opus 5.5 with every attempt made and judged, Fable 5.2 with the attempts its weekly usage window allowed, over a part of the cells, the others waiting; Qwen3.5-9B on `local` joined it on 2026-12-21 with one attempt over each of the 36 cells its context admits, all made and judged, after a rehearsal of its server (`producers/README.md`), and the whole run was judged again on 2026-12-22 by the judges of the audit, which gave the other producers the verdicts they had. The other producers of `METHODOLOGY.md` 12 join the same way. Every item of the three runs that returned other rows was rated on 2026-12-20 by two raters, agents running Claude Opus 5.5, against the rubric of `METHODOLOGY.md` 6.3 (`ratings.tsv`); they agree on 645 of 650, and on all 37 items of Qwen3.5-9B, rated on 2026-12-22 the same way; every summary has the outcomes of its items. What a run departs from the method in is in `deviations` of its `run.json`. |

## Order of work

[`drivers/README.md`](drivers/README.md) gives the commands in the order of a run. [`judge/README.md`](judge/README.md) says how each judge is built and started.

# Experiments

Comparison of ORM translation by a language model with translation by a deterministic tool: correctness, time and money.

This folder is self-contained. It holds the method, the inputs, the prompts, the records of runs and the results. It reads nothing from `ORMConvertor/` and `docs/`, and nothing there depends on it. The tool is one producer among others and is used only through its public interface (the HTTP API of a released version).

## Documents

| File | Content |
|---|---|
| [`METHODOLOGY.md`](METHODOLOGY.md) | the protocol: questions, inputs, producers, channels, correctness, time, cost, integrity, open questions |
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
  prompts/                    prompt templates, one file per template id, never edited after use;
                              frameworks.json with the pinned versions
  producers/                  one settings file per producer: model, channel, parameters, price list
                              with its date; examples/ per protocol
  judge/dotnet/               judge of the targets Dapper, EFCore, NHibernate
  judge/java/                 judge of the targets Hibernate, EclipseLink, MyBatis, run in a container
  judge/compose.yml           the SQL Server and the container of the Java judge
  drivers/Exp/                exp: cells, run folder, prompts, packages, judging, ratings, summary,
                              privacy check
  drivers/Attempt/            attempt: makes the attempts, one protocol per channel, and the tool
                              over its HTTP interface with its timings
  packages/                   records of the packages handed out (a package is built on demand)
  runs/<date>-<name>/         one run: manifest, cells, ledger, prompts, replies, verdicts, items,
                              timings, summary
```

A folder appears with its first content.

## What is in git

| In git | Not in git |
|---|---|
| the method and the changelog | operating notes: how a particular machine or assistant starts and watches a run |
| inputs, reference rows, prompt templates | build output, caches, container logs |
| producer settings and price lists | model weights (pinned by file hash) |
| per run: manifest, list of cells, attempt ledger, rendered prompts, replies as received, verdict rows, tool timings, summary | files extracted from a reply (the import reproduces them) |
| the code of the judge and of the drivers | raw client or API transcripts that carry account data |
| | API keys, account e-mail addresses, user profile paths |

The rule: git holds everything that defines a run and everything that cannot be produced again. A reply of a model cannot be produced again, so it is in git. What a command produces from git stays out.

Before a run folder is committed, its files are checked for account e-mail addresses, keys and absolute user paths (`exp check`). `runs/<run>/work/` is ignored by git.

## Earlier runs

Runs of a language model recorded elsewhere in this repository predate this method. They are preliminary. Their numbers are not combined with the numbers of runs made under `METHODOLOGY.md`.

## State

| Part | State |
|---|---|
| method, formats, package format | written, open to change until the first run |
| inputs | `matrix` (query categories from every source framework that states them) and `external` (excerpts of open-source projects, judged to level 3). References of `matrix` are verified against stored expected results, none yet by running the source. |
| adversarial inputs | `adversarial-model`, `adversarial-tool` and `untranslatable`: hand-written, each for one target, each with hand-written replies judged by both judges that show what the input is chosen for. |
| inputs not in the folder | query sets of public benchmarks, which need databases of gigabytes. |
| prompt templates | `schema-1`, `no-schema-1` |
| judges | both pass their self-tests. A rehearsal took the tool's artifacts of a few cells per target through both. |
| drivers | `exp` and `attempt` pass their tests. The tool's driver ran against two instances of the tool. The drivers of the model channels ran against stub servers and a stub client only: no request has been sent to a model. |
| producer settings | examples only |
| runs | none |

## Order of work

[`drivers/README.md`](drivers/README.md) gives the commands in the order of a run. [`judge/README.md`](judge/README.md) says how each judge is built and started.

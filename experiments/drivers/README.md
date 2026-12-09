# Drivers

| Folder | Content |
|---|---|
| `Exp/` | `exp`, the command line of the pipeline: inputs, cells, run folder, prompts, packages, judging, ratings, summary, privacy check |
| `Exp.Tests/` | its tests, over a fixture of two inputs |
| `Attempt/` | the drivers that make the attempts, one per channel. See [`Attempt/README.md`](Attempt/README.md). |

The two programs share only files, in the formats of [`../FORMATS.md`](../FORMATS.md). `exp` makes no attempt and sends nothing to a model. It starts two programs: `git`, to read the commit, and the judge.

## Build and test

.NET SDK 10. No package beyond the framework. The tests use xUnit v3.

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

```sh
exp inputs check
exp sample --inputs inputs --populations matrix,external --targets all --variants schema,no-schema --quota 2 --seed 20261209 --out runs/cells.tsv
exp run init runs/2026-12-09-first --cells runs/cells.tsv --producers tool,model-a --attempts 3 --protocol 1
```

**`exp inputs check [<inputs root>]`** reads every `inputs/<set>/<input>/` against the format of an input and prints one line per problem: a missing file, a missing reference, an unknown field or value, a `lang` outside the list, a schema or fixture outside the input and `_shared` of its set, a file without `{{schema}}`. A folder whose name starts with `_` or `.` holds no input.

**`exp sample`** writes the list of cells.

| Option | Meaning |
|---|---|
| `--populations <list>` | populations to sample |
| `--all <list>` | populations taken whole |
| `--targets <all\|list>` | target frameworks. A target equal to the source of an input gives no cell. |
| `--variants <list>` | every drawn pair gets every variant |
| `--quota <n>` | pairs per stratum. A stratum at or below it is taken whole. |
| `--seed <n>` | seed of the draw |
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
| `run.json` | `protocol`, `created`, `commit` and `treeClean` (read with `git`, `null` without it), `templates` (variant to template id), `attemptsPerCell`, `inputs`, `seed` and `sampling` (from the strata file beside the cells file, `null` without it), `producers`, and the empty lists `sites`, `environment`, `deviations` |
| `prompts/<cell>.md` | the rendered prompts |
| `attempts.tsv` | one row per cell, producer and attempt number: `attempt`, `cell`, `prompt` (the file name in `prompts/`), `promptSha256`, `n`, `producer`. The other columns are empty. |

Every producer needs its file `producers/<key>.json` (`--skip-producer-check` lifts this). The template of a variant is `<variant>-1` unless `--templates schema=schema-2,…` names another. `--inputs <root>` names another folder of inputs.

**`exp prompts render <run folder>`** renders every prompt again and writes the files that are missing or differ. A prompt whose hash in the ledger would change is listed, nothing is written and the exit code is 1. `--update-unattempted` lets the ledger follow the new prompt of a cell that has no status, no start and no attempt folder in any row.

Rendering:

- Every slot of the template is filled in one pass. A slot name inside an inserted text stays as it stands. An unknown slot in a template is an error.
- A file is read as UTF-8, a byte order mark is dropped, CRLF becomes LF, trailing white space at the end of the file is cut. The fence of a block is longer than the longest run of backticks in its content.
- `{{CALL}}` is the text of `call` for the target, or is written from the items: the first parameter of the target, then for every item its name (first letter in lower case for a Java target), its arguments with the type their JSON value shows, the fields the caller reads, whether a row is an entity or a projection, and whether the order is compared.
- A template with `{{DATABASE}}` serves the variant `schema` and no other.
- A prompt that holds a name of `prompts/forbidden.txt` is refused. The comparison ignores case.
- A prompt is written as UTF-8 without a byte order mark, with LF. Its hash is taken over those bytes. A checkout with CRLF gives the same hash, because every reader normalizes before it hashes.

### 2. Rehearsal

The same commands over ten cells and a run folder of its own.

### 3. and 4. Attempts

The tool and the models are attempted by the drivers of `Attempt/`, which fill the ledger and write `attempts/<attempt>/reply.md`. Attempts made elsewhere go through a package ([`../PACKAGE.md`](../PACKAGE.md)):

```sh
exp package build runs/2026-12-09-first --producer model-a --out ../packages-out --zip
exp package import ../packages-out/package-p0123456789.zip runs/2026-12-09-first --site site-b
```

**`exp package build`** takes the rows of the producer that have no status or the status `refused` and writes `<out>/package-<id>/`:

| Path | Content |
|---|---|
| `README.md` | the rules for the operator, from `Exp/Templates/package-readme.md` |
| `package.json` | package id, protocol, date, producer, number of attempts, the prompts with their hashes, the settings of the producer |
| `prompts/<cell>.md` | the prompts of the run, with LF |
| `attempts.tsv` | the columns of the ledger. `attempt`, `cell`, `prompt`, `promptSha256`, `n` and `producer` are filled. The rows stand in a seeded random order. |
| `replies/` | empty |
| `environment.json` | the form the operator fills |
| `NOTICES/<cell>/` | `NOTICE.md` and `LICENSE.txt` of the inputs used, under the first cell of each input |

The package holds nothing else of the inputs, and names no input, population or stratum. Every file of the built package is read for the names of `prompts/forbidden.txt`. With a hit nothing is built. The package id is `p` and ten hexadecimal digits of the SHA-256 of the run name, the producer and the attempts. The package is recorded in `packages/<id>.json`: id, date, run, producer, number of attempts, hashes of the prompts and of the archive, and `recipient`, left empty to be filled by hand. A package folder that exists is not overwritten.

**`exp package import`** takes a folder or an archive.

- A row with no reply, no set-aside reply and no status `failed` is not made yet and is left alone.
- The prompt of an attempt is checked against the hash of the run: the hash of the returned ledger, of `package.json`, of the returned prompt file and of the prompt file of the run. With a difference the reply is not imported and the exit code is 1.
- `replies/<attempt>.md` becomes `attempts/<attempt>/reply.md`, byte for byte. `replies/<attempt>.refused-<k>.md` becomes `refused-<k>.md` with a `.txt` beside it.
- The columns `model` to `note` are taken from the returned ledger. A decimal comma in a number becomes a point. `site` is the name given. A row of the channel `web` gets the note `unverified context`.
- `status`: `refused` when the reply holds a name of `prompts/forbidden.txt` or its report lists a tool used or a source consulted. The reply then moves to `refused-<k>.md` with the reasons in `refused-<k>.txt`. `truncated` when the reply ends inside an open code fence, has no line `REPORT:`, or has no block after it. `failed` when the returned row says so and there is no reply. `ok` otherwise.
- A row with the status `ok`, `truncated` or `failed` is not imported again. A row with the status `refused` takes a new reply. What the refused request recorded moves into the head of the note, in the form the attempt drivers use: `earlier requests: <f> failed, <r> refused, <i> interrupted, tokensIn <n>, tokensOut <n>, costUsd <x>`.
- `environment.json` is written into `sites` of `run.json`, with the site, the package and the date.

### 5. Judge

```sh
exp judge runs/2026-12-09-first
```

**`exp judge <run folder>`** calls the judge for every attempt of the ledger that has a `reply.md` and lacks a verdict, once as received and once with `--normalize`, and then writes `items.tsv` again.

| Option | Meaning |
|---|---|
| `--attempts <list>` | only these attempts. An entry may hold `*` and `?`. |
| `--normalize both\|no\|only` | which of the two verdicts. Default `both`. |
| `--settings <file>` | another file than `judge/judges.json` |
| `--inputs <root>` | another folder of inputs |

`judge/judges.json` says how the judge of a target is started: `command`, `arguments`, the `targets` it serves, the files it `requires`, and `batch`. The working folder of the judge is the folder of the experiments, and paths under it are passed relative to it, with forward slashes.

- Without `batch` the judge is started once per verdict: `<input folder> <attempt folder> --target <Framework> --out <verdict file> [--normalize] --work runs/<run>/work/judge`.
- With `batch` it is started once: `--batch runs/<run>/work/judge-batch-<name>.tsv`. The file holds one judging per line, the same arguments separated by tabs.
- A required file that is missing is an error that names it, with exit code 2. A judge that ends with another exit code than 0, and a verdict that was not written, are listed, and the exit code is 1.
- The default starts the .NET judge with `dotnet` from its build output, and the Java judge with `bash judge/java/judge.sh`. `bash` has to be the shell that runs the script: on Windows the one of Git, not the one of the Windows subsystem for Linux. A full path in `command` settles it.

`items.tsv` has one row per attempt and item. The items are those of `input.json` and those a verdict names. `reached` and `status` come from the verdict as received, `reachedNormalized` and `statusNormalized` from the verdict after normalization. The status of an item is copied from the verdict and never derived from `reached`. An item that a verdict does not list is `missing` in it. An item name is matched without regard to the case of its letters, and the spelling of the input is kept. An attempt of an input without items has one row with an empty `item`. `outcome` stays empty until the run has ratings.

### 6. Ratings, summary and record

```sh
exp rate export runs/2026-12-09-first
exp rate import runs/2026-12-09-first first-rater.tsv second-rater.tsv
exp summary runs/2026-12-09-first
exp check runs/2026-12-09-first
```

**`exp rate export`** writes `work/rating-form.tsv` (or `--out <file>`): one row for every item whose status under either verdict is not `agrees`, or whose artifact did not reach level 3. `said` holds the assumptions of the report, or `records.json` of the attempt where the tool wrote one. The rater fills `rater` (an alias, not a name), `named` (`yes` or `no`: does the report name the cause of the other rows) and `quote` (the sentence, required with `yes`).

**`exp rate import <run folder> <file> [<file>]`** takes the filled rows into `ratings.tsv`, one row per attempt, item and rater. A second reading of the same rater replaces the first. `--rater <alias>` names the rater of rows without one. A row without `named` is skipped. With a problem nothing is written. Then `outcome` of every row of `items.tsv` is filled:

| Status of the item | Ratings | Outcome |
|---|---|---|
| `agrees` | any | `correct` |
| `failed`, `missing` | any | `loud failure` |
| `differs` | every rater `yes` | `flagged error` |
| `differs` | every rater `no` | `silent error` |
| `differs` | raters disagree | `unresolved` |
| `differs` | none | empty |

The status is that of the verdict as received. With `"outcomeBasis": "normalized"` in `run.json` it is that of the verdict after normalization.

**`exp summary <run folder>`** writes `summary.md` from `attempts.tsv`, `cells.tsv`, `items.tsv` and, where the run has it, `timings.tsv`. It has one section per population and variant, and populations are never pooled.

| Table | Content |
|---|---|
| Attempts | per producer: rows of the ledger by status, attempts judged, cells without a reply |
| Correctness, as received and normalized | attempts by highest level, attempts whose every item agrees, items that agree, per attempt and best of n per cell, each with a 95 % interval. Where producers differ in their cells, also over the cells all of them have. |
| Paired differences | every pair of producers over the cells both have a verdict for |
| Outcome of items | once an item has an outcome |
| Time | per producer and channel: median, quartiles and sum of `seconds`, for all attempts with a reply, for the first attempt of a cell and for the later ones, and the median time to the first token |
| Tokens and cost | per producer, channel and cost basis: requests, sums of tokens, sum of cost, cost per cell, per item and per correct item. The earlier requests at the head of a note are added. |
| Timings of the tool | every numeric column of `timings.tsv`, over the rows of the cells of the section |
| Difference between variants | per population and producer, over the pairs of an input and a target judged under both variants |

- A share is written as `count/denominator (percent)`.
- The interval is the percentile interval of 2000 resamples of cells, drawn with the generator of the sample, seeded with `seed` of `run.json` (`--seed` names another) and the names of the section. Attempts of one cell stay together.
- Quantiles are interpolated linearly between the two nearest order statistics.
- The same run gives the same file. The header holds the name of the run, the protocol, the commit, the templates, the producers and the seeds, and no machine name, no path and no time of writing.

**`exp check <folder>`** is the privacy check before a commit. It reads every text file under the folder, outside `.git`, `bin`, `obj` and `node_modules`, and prints file, line and kind of every finding, never the value:

| Kind | Found by |
|---|---|
| e-mail address | an address outside `Exp/Templates/allowed-emails.txt` (`--allowed-emails <file>` names another list). An entry is an address, or `@domain` for a domain and its subdomains. |
| string that looks like a key | `sk-` and twenty or more characters, `Bearer` and a token, a token of a code host or a cloud account, a long value after `key`, `token`, `secret` or `password` |
| absolute path of a user profile | a path into the folder of a user under Windows, Linux or macOS |
| machine name, user name | the names of the machine and of the user the check runs as, of three or more characters |

The exit code is 1 with a finding. An address in the source code of a third-party excerpt is a finding until its domain or the address is put on the list.

## Files of `Exp/`

| Path | Content |
|---|---|
| `Program.cs` | the list of commands |
| `Commands/` | one file per command |
| `Core/` | what the commands share: tables, text and hashes, the layout of the folder, inputs, cells and ledger, the renderer, the reader of a reply, the generator and the statistics |
| `Templates/package-readme.md` | the README of a package |
| `Templates/allowed-emails.txt` | the allow-list of the privacy check |

A table is read by its header, with LF or CRLF. Columns the tool does not know are kept. A file is written with LF through a temporary file and a rename. A cell of a table holds no tab and no line break: each becomes a space.

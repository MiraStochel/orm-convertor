# Reproducing the experiments

How a reviewer on another computer checks the runs under [`runs/`](runs/) and makes them again. The checks go from the cheapest to the most expensive. Each says what it needs, what it should give, and what it cannot give.

| Check | Needs | Should give |
|---|---|---|
| 1. the verdicts of a committed run | Docker, the .NET SDK, no model, no key, no money | every level and item status of the run, from its committed replies |
| 2. the tool and the local model again | Docker; for the model a machine with 16 GB and a day or two | the same replies, byte for byte, with the exceptions named below |
| 3. new attempts of the models of a vendor | a key or a subscription, money | new replies: correctness to compare by its intervals, not reply by reply |
| 4. the ratings | a person | the split of wrong items into flagged and silent errors, read by someone else |

Times are not reproduced. A time holds for the machine and the hours it was measured in (`METHODOLOGY.md` 5.4, 7). A reviewer's own times are a second site, compared as such.

## What a computer needs

[`README.md`](README.md), *Setting up a machine*, lists the steps of the current protocol and the variables. Beside them:

| Part | Size |
|---|---|
| Docker | a VM of at least 8 GB for the judges and the tool; 12 GB with the local model beside them (its server takes 6.6 GiB at a context of 32 768 tokens, 7.6 GiB at 65 536) |
| disk | about 15 GB: the images of SQL Server, of the .NET SDK, of Maven and of llama.cpp, the data sets of `benchmark` (620 MB downloaded, 6.4 GB loaded), the weight file of the local model (5.7 GB) |
| software on the host | the .NET SDK 10 for the drivers, git, a `bash` (Git Bash on Windows) |
| network | for the first build of the images, the data sets, the corpus of the documentation and the weight file. The judges run without it |

Make clones and copies in a folder of your own, not in the working copy of someone else's run, and keep run copies under `work/` of the folder `experiments/`, which git ignores and which the Java judge can read.

## The runs

[`README.md`](README.md), *Runs*, lists them with their cells, variants and producers. The examples below use `2026-12-17-channels`; every other run is checked the same way.

A run is read with the text of the commit its `run.json` names (`commit`), and its verdicts come from the tree of `judge/` that `judgings` records (`judgeTree`). The runs record two trees: one for the three runs of protocol 1 and one for every run of protocol 2. The three runs of protocol 1 were made with the tool published on the host from the tag `2.5.0`, the catalog database on SQL Server LocalDB, the .NET judge on the host and the Java judge in a container. Protocol 2, the current text, runs both judges and the tool in containers.

What a run departs from the method in is in `deviations` of its `run.json`, and its numbers are in its `summary.md`.

## 1. The verdicts of a committed run

The replies of every producer are in git (`runs/<run>/attempts/<attempt>/reply.md`), so the verdicts can be made again without any model.

1. **Take the judge.** Clone the repository and work from `experiments/` of the clone, at its newest commit. The tree of its judges is the one every run of protocol 2 records:

   ```sh
   git rev-parse HEAD:experiments/judge      # equals judgeTree in judgings of run.json
   ```

   A run of protocol 1 records another tree, and its run folder is judged here by the judges of protocol 2, which gave it the committed levels, repairs and item statuses (below). The run folders are taken from the newest commit in either case: producers and ratings joined some runs after the commit that froze them. The tree of protocol 1 itself is at the commit this loop prints; its .NET judge is built on the host (`dotnet build judge/dotnet/Judge/Judge.csproj --configuration Release`) and runs a reply in its own process, so `exp judge` is started there from a shell that holds no key or secret.

   ```sh
   tree=<judgeTree of the run>
   for c in $(git rev-list HEAD -- experiments/judge); do
     [ "$(git rev-parse "$c:experiments/judge")" = "$tree" ] && echo "$c" && break
   done
   ```
2. **Set up the judges**: the SQL Server (`docker compose -f judge/compose.yml up -d --wait sqlserver`), the judges (`docker compose -f judge/compose.yml --profile judge build`), the drivers (`dotnet build drivers/Exp -c Release`), and the self-tests of `judge/dotnet/README.md` and `judge/java/README.md`.
3. **Judge a copy of the run again.**

   ```sh
   cp -r runs/2026-12-17-channels work/check-channels
   rm -rf work/check-channels/work
   exp judge work/check-channels --rejudge
   ```

   The copy takes the inputs of the run's commit out of git by itself.
4. **Compare.** `items.tsv` holds the level and the status of every item of every attempt, both as received and after normalization, and the outcome from the ratings the copy carries:

   ```sh
   diff runs/2026-12-17-channels/items.tsv work/check-channels/items.tsv
   ```

   No output: every verdict agrees. `exp summary work/check-channels` writes a summary to compare with the committed one; it differs in the line *Judgings*.

On the measuring machine (a notebook with an Intel Core i7-1065G7), a copy of `2026-12-17-channels` judged again gave all 700 verdicts the levels, repairs and item statuses of the committed ones, also with the judges of protocol 2. Judging it took about 19 minutes, the 4 704 verdicts of `2026-12-17-headline` about two and a half hours.

## 2. The tool and the local model again

Both are deterministic: the tool by construction, the local model by its fixed seed. A reproduction is a new run folder over the cells of a committed run, with the inputs of its commit, so that every prompt is the one the run sent.

```sh
run=runs/2026-12-17-channels
exp run init work/repro --cells $run/cells.tsv --protocol 2 --attempts 1 --templates schema=schema-1 \
  --no-rehearsal "a reproduction" --producers orm-convertor-2-5-0-tool --inputs $run/work/inputs-<12 characters of its commit>
```

`$run/work/inputs-…` exists once a command of the drivers has read the run (step 1 above, or `exp judge $run --dry-run`). `--templates` names the templates of the run (`templates` of its `run.json`; for the headline list also `no-schema=no-schema-1`): without it a run takes the newest. The prompt hashes of the new ledger (`promptSha256`) equal those of the run; for the 42 cells of the channels list they did.

### The tool

Start the SQL Server of the judges, create the catalog database and start the two instances (*Setting up a machine*, steps 1, 7 and 8; the image is built from the release commit of the public repository, here the one of `2.5.0`), then:

```sh
export EXPERIMENTS_TOOL_VERSION=2.5.0 EXPERIMENTS_TOOL_COMMIT=dbdc23c4176efa76b687d096f7a4a1d954e396ad
docker compose -f tool/compose.yml up -d --build --wait
export EXPERIMENTS_CATALOG_CONNECTION='Server=localhost,1450;Database=ExperimentsCatalog;User ID=sa;Password=Experiments_123;TrustServerCertificate=true'
attempt make work/repro --producer orm-convertor-2-5-0-tool --site <your site> --cold --inputs $run/work/inputs-<…>
for a in work/repro/attempts/*/; do cmp -s "$a/reply.md" "$run/attempts/$(basename "$a")/reply.md" || echo "differs: $a"; done
```

Over the 42 cells of the channels list, 41 replies were byte-identical to the committed ones. The one that differed (`cf08d97c986`, the excerpt `ambari-EclipseLink` to Hibernate) differs only in the names SQL Server generates for a unique constraint the schema declares without a name, which the tool copies from the catalog; its verdicts are the committed ones. A reply of a cell whose schema has such constraints differs so on every server.

### The local model

Qwen3.5-9B runs on a llama.cpp server on the CPU (`producers/README.md`, *The local server*).

1. **The weight file**, from the revision of the repository it was taken from, checked by its hash:

   ```sh
   curl -L -o Qwen3.5-9B-Q4_K_M.gguf \
     https://huggingface.co/unsloth/Qwen3.5-9B-GGUF/resolve/3885219b6810b007914f3a7950a8d1b469d598a5/Qwen3.5-9B-Q4_K_M.gguf
   sha256sum Qwen3.5-9B-Q4_K_M.gguf   # 03b74727a860a56338e042c4420bb3f04b2fec5734175f4cb9fa853daf52b7e8
   ```

2. **The server**, the image by its digest, with the flags of the producer being reproduced (`qwen3-5-9b-local` of the channels run: `-c 32768`; `qwen3-5-9b-local-64k`: `-c 65536`). `--cache-ram 0` keeps the memory of the server from growing with every request; the cache it turns off only serves a prompt the server has seen before:

   ```sh
   docker run -d --name llm_server -p 127.0.0.1:8080:8080 -v "<folder of the weight file>:/models:ro" \
     ghcr.io/ggml-org/llama.cpp:server@sha256:e67d88af487390098c76d7982b1761484339fa147b7e41d3c64ae1318759f78b \
     -m /models/Qwen3.5-9B-Q4_K_M.gguf --host 0.0.0.0 --port 8080 -c 32768 -t 4 --load-mode none --jinja --cache-ram 0
   curl -s http://127.0.0.1:8080/health    # {"status":"ok"} once the model is loaded, about a minute
   ```

3. **The attempts**: `exp run init` as above with `--producers qwen3-5-9b-local`, then `attempt make work/repro --producer qwen3-5-9b-local --site <your site>`, and the replies compared as for the tool. Nothing else should run on the machine meanwhile.

On the measuring machine two attempts of one cell gave byte-identical replies. Whether another processor or another build of the server gives the same bytes was not checked: the arithmetic of a CPU backend can differ between instruction sets. The 36 attempts of the channels run took 16.5 hours.

## 3. New attempts of the models of a vendor

A model of a vendor is not deterministic: none of the Anthropic models takes a seed, and their default sampling runs with a temperature. New attempts are new samples. They are compared with a run by the shares and the intervals of its `summary.md` (bootstrap over clusters of cells, `METHODOLOGY.md` 6.5; the committed summaries of protocol 1 have it over cells), never reply by reply.

- **`api`**: a new run folder over the cells of a run (`exp run init … --cells runs/<run>/cells.tsv`, or a list of your own drawn by `exp sample` with the seed of `drivers/README.md`), the producer files of `producers/`, the key in the variable the file names, then a rehearsal, `attempt make`, `exp judge`, `exp summary` (`drivers/README.md`, with an estimate of the cost of each run of version 2). A vendor may serve another snapshot under the same model id: the ledger records what the API names. The price list of a file holds for its date.
- **`subscription`**: Claude Code with the version the run pins; its context is measured again for another version (`attempt make <run> --producer <key> --measure-context`). The attempts depend on the usage windows of the account.
- **`web` and Codex**: a person makes the attempts from a package (`PACKAGE.md`); they count for correctness only.

What the runs of protocol 1 cost and took, at list prices:

| Run, producer | Attempts | Cost | Duration |
|---|---|---|---|
| headline, Claude Haiku 5.5 (`api`) | 1 764 | 23.99 USD | 31.5 hours of requests one after another |
| channels, Claude Sonnet 5.5 (`api`) | 126 | 23.45 USD | about 3 hours |
| channels, Claude Opus 5.5 (`subscription`) | 126 | within the subscription | 5.4 hours of calls |
| channels, Qwen3.5-9B (`local`) | 36 | machine time only | 16.5 hours |
| the tool, any list | one per cell | machine time only | minutes |

## 4. The ratings

A wrong item, one whose rows differ from the reference, is a flagged error where the producer's report names the cause and a silent one where it does not (`METHODOLOGY.md` 6.3). Two readings of every committed run were made by agents, running Claude Opus 5.5 in the runs of protocol 1 and Claude Opus 5.6 in those of protocol 2, both measured models; a person read the items the two differ on in the runs of protocol 2, and more in two of them (`deviations` of each `run.json`). A person repeats them:

```sh
exp rate sheet work/check-channels --rater <your alias>     # 100 items; --sample all for every one
exp rate import work/check-channels <the answers the sheet saves>.tsv --rater-is person
exp summary work/check-channels                              # the section Raters has the agreement
```

The sheet is a page in the browser that shows each item's input, reference, reply, report and verdict and names no producer; the rubric is `METHODOLOGY.md` 6.3. A copy of the run keeps the committed ratings beside yours; `ratings.tsv` names who read what. The outcome of an item is the answer at least two raters share, so beside two equal committed readings yours changes no outcome: the section *Raters* of the summary shows where you read otherwise.

## What a reproduction does not change

These hold for the runs whatever is repeated, and are stated in `METHODOLOGY.md` 3.1 and 11:

- `matrix` is the development set of the tool, and the data sets of `benchmark` are data the tool was developed against.
- The excerpts of `external` are real code cut to what the tool reads and run over empty tables, so they are judged to level 3. `jpetstore-MyBatis` got items for level 4 after the runs of protocol 1, which therefore have none of them.
- The references of `benchmark` are the benchmark's own query texts, not verified by running a source.
- Most attempts are of the models of one vendor. Beside them stand three models with published weights and one model of a second vendor, whose attempts another person made at another site.
- One SQL dialect: every item runs on the pinned SQL Server 2022.

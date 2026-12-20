# Methodology

Protocol version: 1. A run names the version it follows. The population `benchmark` (3.1, 3.2) was added to this version on 2026-12-19: it changes no cell, prompt or rule of a run made before it, and no such run reads it.

## 1. Questions

| | Question | Measure |
|---|---|---|
| Q1 | How often does a producer give a correct translation? | share of items and of cells per verification level |
| Q2 | How often does it give a wrong translation without saying so? | share of silent errors (6.3) |
| Q3 | How long does a user wait for the translation? | seconds per cell, per query, per entity |
| Q4 | What does the translation cost? | USD per cell, per item, per correct item |
| Q5 | What does the database schema change? | difference between a run with the schema and a run without it, for every producer |

## 2. Terms

| Term | Meaning |
|---|---|
| producer | whoever makes a translation: the tool at a named version, or a model through a named channel with named settings |
| input | the code of one source framework with its schema, data, items and reference rows. One folder on disk ([`FORMATS.md`](FORMATS.md)) |
| cell | one translation task: an input, a target framework, a variant |
| item | one checkable part of a cell: a query, or a mapping fact with a query that shows it |
| attempt | one request for the translation of one cell and its one reply. An attempt of the variant `tools` is several requests with one final reply (4.3) |
| artifact | the files of one reply |
| channel | the way an attempt reaches a model (5) |
| site | the machine and network a step of a run is made on |
| run | attempts of named producers over a named list of cells, with their judging and summary |

## 3. Inputs

### 3.1 Populations

Numbers of different populations are never pooled.

| Population | Content | Selection bias | Use |
|---|---|---|---|
| `matrix` | query categories and mapping scenarios in every direction between the six frameworks | written during the development of the tool | coverage of directions |
| `external` | excerpts of open-source projects | none known, written by others | the headline numbers |
| `benchmark` | the queries of public benchmark query sets (LDBC SNB, FIBEN, SEDE), each over the data set of its benchmark | the queries are written by others, and a query enters by rules that look at no producer (`inputs/README.md`); the three sets are data the tool was developed against | queries others wrote, over data of real size |
| `adversarial-model` | inputs chosen because a model is expected to err | against models | limits of models |
| `adversarial-tool` | inputs chosen because the tool refuses or loses them | against the tool | limits of the tool |
| `untranslatable` | inputs whose translation needs information the input does not hold | none | whether a producer states the limit |

### 3.2 An input on disk

An input is a folder of plain files: the source files as a project has them, `schema.sql` (tables, keys, foreign keys, no rows), fixture data, the list of items with their arguments and row fields, and the reference of each item. One input serves every target. The folder is frozen: after the first run that used it, a change is a new input.

- A source file carries no comment that names the difficulty.
- An adversarial input shows beforehand that its data tell a wrong translation from a right one: the reference and one typical wrong translation return different rows.
- That an input is translatable is shown by one hand-written translation whose every item agrees. That it is untranslatable is shown by naming the information that is missing from the input.
- The licence and the notice of every third-party excerpt stay with the cell.

### 3.3 Sample

- `matrix`, `external` and `benchmark`: a stratified random sample with a recorded seed, or the population whole (12 takes `external` whole). Strata: kind of input, pair of ecosystems, category. A stratum smaller than its quota is taken whole.
- The adversarial populations and `untranslatable`: every cell, each with the reason of its choice.
- The list of cells and the seed are frozen before the first attempt.
- The tool is deterministic and gets one attempt per cell. A model gets the same number of attempts for every cell. Attempts of one cell are not independent tasks.
- More precision comes from more cells, not from more attempts per cell.
- Every producer of a run gets the same cells, with two exceptions, both stated in the producer's file and recorded in the run. `tools` is served only by the channels `api` and `local` and by the tool (4.3): a client and a person get no cell of it, and the variant compares the producers that have its cells. A producer whose context holds a prompt of at most so many characters (`maxPromptCharacters`) gets no cell whose prompt is longer (5.3): the excluded cells are listed in the run manifest, and every producer is also compared over the cells all of them have.
- The number of attempts is the run's, or a producer's own where the run names one for it (`attemptsOf`). A model whose channel samples at temperature 0 with a fixed seed repeats its first request, so it gets one attempt per cell.
- Two runs may share their cells. A cell is named by its input, target and variant, and its prompt by the template, so a run whose list is part of another's list is compared with it paired over the common cells.

### 3.4 Contamination

A run records the training cutoff of every model and the date each input was first public: the cutoff the vendor states is in the producer file and goes into the run manifest, the date is `origin.firstPublic` of the input. Results are reported separately for inputs public by the cutoff and after it, and a model whose vendor states no cutoff is reported as such. For a model a person operates, the operator records the cutoff of the model the frontend or the client names. An input not yet public is attempted before it is pushed.

A producer added after the run was pushed (10.1) may have seen the inputs, the replies of the other producers and their verdicts, all of them in git. It is reported with the date of its attempts beside the date the inputs and the run were first public, and its results are never read as those of a model that could not have seen them.

## 4. Information given to a producer

Every producer gets the same information. A prompt states everything the judge knows about the environment of the artifact: the database and its dialect, the schema placeholder, the pinned version of the target framework, the form of the answer, what the caller supplies and how it calls each query.

| Variant | Tool | Model |
|---|---|---|
| `schema` (main) | connected to the database that holds the tables of the cell | the DDL of the same tables in the prompt |
| `no-schema` (ablation, Q5) | no database connected | no DDL in the prompt |
| `repair` (further) | carried: the tool has no second round, its row keeps the first reply | after a first attempt of `schema` that left something to repair, a new single request: the first prompt, the first reply and what the judge found in it |
| `tools` (further) | as `schema`: the same request to the instance with the database | the prompt of `schema` and tools the model calls on its own: a check of an answer by the judge, and a search of the documentation of the target |
| `docs` (further) | as `schema`: the same request to the instance with the database | the DDL and excerpts of the documentation of the target, retrieved for the input |

- A prompt never carries the reference rows, the list of difficulties, an artifact of another producer, or the name of the tool or of its repository.
- The attempts of one cell and variant get a byte-identical prompt. Its SHA-256 is in the ledger. A repair prompt is derived from one first attempt, so it is one per attempt, with its own hash.
- A template used by a run is never edited. A change is a new template id.
- Further variants are added as new variant names with their own templates. They do not enter the numbers of `schema` and `no-schema`. Every producer has their cells, but for `tools` (3.3, 4.3).

### 4.1 What a check shows

A repair round and the tool `check` show a producer what a user who has the judge would see of an artifact, and nothing of the reference: the word of the verdict, the level reached, the errors of the compiler and the framework, and for every item its status, with the error of a failed item. For an item with other rows they say only that it returned other rows than the source: no rows, no row counts, no SQL of the reference. The schema the judge filled in is written back as `{{schema}}`. The text is built from the verdict after normalization, the verdict producers are compared on (6.4).

### 4.2 `repair`

- A repair attempt is one new request with a self-contained prompt, so every channel serves it, packages included. The answer has the same form as the first: every file again, not a change.
- It is made once per attempt of the first variant (`schema` unless the run names another variant of one request), with the same number. A run has one repair round.
- A first attempt whose every item agrees at level 3 after normalization, every attempt of the tool, and a first attempt without a reply are carried: the row keeps the first status and the first reply, with no time and no cost. So `repair` has the cells and the denominators of its first variant, and the two are compared paired.
- The time and cost of `repair` are those of the second request alone. The first round's stand with the first variant.

### 4.3 `tools`

- The request declares tools of the driver. The model calls them on its own, and the driver runs each call and returns its result, until the model answers without a call. That text is the reply. The tool `check` judges an answer the model passes to it and returns 4.1. The tool `search_documentation` returns the passages of the documentation of the target that rank best for the words the model passes to it (4.4), within a smaller budget than a prompt of `docs`.
- The calls of one attempt are bounded. Past the bound the attempt ends with what the model last wrote, as `truncated`.
- An attempt is several requests. Its time is the whole loop, the tools included, its tokens and cost the sums over its requests.
- Only the channels `api` and `local` serve it: a client and a person in a frontend cannot be given the driver's tools.

### 4.4 `docs` and the corpus of the documentation

- The corpus is the official documentation of each target framework at its pinned version, taken from the project's own repository at the release tag or at a commit, limited to mapping and querying. `prompts/corpus.json` names every file with its address, SHA-256, format and licence. The files are downloaded, not kept in git, and every reader checks their hashes. A run that uses the corpus records the SHA-256 of the manifest.
- A source is used only where its licence allows excerpts with attribution to be redistributed, because the prompts of a run are kept in git. The attributions are in `prompts/CORPUS-NOTICES.md`. A target without such a source has no corpus: it has no cell of `docs`, and the tool `search_documentation` says that no documentation is available for it.
- Retrieval uses no model and gives the same passages on every machine: the sources are cut into passages, and the passages are ranked by BM25 over a stated tokenizer (`FORMATS.md` 4.1).
- The prompt of `docs` is the prompt of `schema` with the best passages for the cell, up to a budget of characters, each with its source and headings. The query is built from the cell alone: the text of the input's source files and the name of the target. The prompt says that the excerpts were chosen automatically and may be irrelevant. A passage that holds a name a prompt must not hold is skipped.
- The tool takes a cell of `docs` as one of `schema`, and every channel serves the variant: it is one request with a self-contained prompt.
- The retrieval is part of the variant: what the excerpts hold is measured with it, not tuned per cell. A difference between `docs` and `schema` is a difference made by these excerpts, not by documentation as such.

## 5. Channels

A model can be reached four ways. Each channel is allowed. A summary never mixes channels in one number, and each channel has limits on what its numbers support.

| Channel | An attempt is | Time | Cost |
|---|---|---|---|
| `api` | one request to the vendor's API under an API key, made by a driver | driver clock around the request, time to first token separately | tokens × price list. The billed amount is read from the vendor's console |
| `local` | one request to a server running open weights on the site's hardware | driver clock, tokens per second | machine time × machine rate (8) |
| `subscription` | one non-interactive call of a vendor's client under a flat-rate subscription | driver clock around the client process | list-price equivalent only, labelled so |
| `web` | one new conversation in a chat frontend or a console, made by a person | operator's clock, labelled manual | console: tokens × price list. Chat frontend: none |

### 5.1 Pitfalls of `subscription`

| Pitfall | Rule |
|---|---|
| The subscription bills no tokens. | The cost is the list-price equivalent computed from the reported tokens. It is never called a billed cost and never summed with billed costs. |
| The client adds context the prompt does not hold: system blocks, the account's e-mail address, the working directory, the date. | The driver captures every request. An attempt counts only when the request holds the prompt and the context measured beforehand. The size of that context is in the run manifest. |
| The captured request carries account data. | The capture stays out of git. The ledger keeps the token counts and the checks. |
| The client starts a process for every attempt. | The time includes the start-up. It is compared within the channel. Against the tool it is shown with the channel named. |
| The client caches the prompt between attempts of a cell. | First and later attempts are reported separately, in time and in tokens. |
| Usage windows stop a run and are shared with other use of the account. | The driver stops below a set share of the window and resumes. The ledger carries the start of every attempt. The order of attempts is random, so a pause does not fall on one stratum. |
| Temperature and seed cannot be set. | Recorded as `default`. |
| The client updates itself and a model name without a date can move. | The client version is pinned for the run and recorded per attempt. The model identifier and the date of the attempts are in the manifest. |
| The terms of a subscription may limit automated use. | The operator checks the terms of the plan before the run. |
| No driver serves a client: its output or its requests are not in the form the driver reads. | A person runs it through a package, by the rules for a client (`PACKAGE.md`). Nothing captures the request: the rows are marked `unverified context` and support correctness, not time or cost. |

### 5.2 Pitfalls of `web`

| Pitfall | Rule |
|---|---|
| The frontend adds memory, custom instructions, projects, search and tools. | All are switched off before every attempt. A frontend whose search cannot be switched off is not used. A reply that shows a trace of search or of the tool's name is refused and the attempt is repeated. |
| Nothing captures what the frontend sent. | The row is marked `unverified context`. |
| The frontend streams and renders the reply. | Its time supports no comparison with the tool. |
| Copying changes the reply: rendered Markdown, lost code fences. | The reply is taken with the frontend's copy button as Markdown. A reply that cannot be read is a result of the attempt, not a reason to edit. |
| A chat frontend shows no tokens. | Tokens and cost stay empty. An estimate is never written as a measurement. |
| The operator can help the model. | One prompt, one reply, no follow-up, no "continue". A truncated reply is the result. |
| The frontend refuses a prompt for its length. | The prompt is never shortened or split. The row is `failed` with the reason in `note`, and the cell has no reply. |

### 5.3 Pitfalls of `local`

| Pitfall | Rule |
|---|---|
| Speed depends on hardware, quantization and thread count. | The manifest names the hardware, the hash of the weight file, the server build and its flags. |
| Other load on the machine changes the time. | Nothing else runs. The processor state is read before and after. |
| A small context window excludes large cells. | The producer file states the longest prompt the context holds (`maxPromptCharacters`, 3.3), set from the context the server is started with. The excluded cells are listed in the run manifest, and every producer is also compared over the cells all of them received. |
| A repetition loop runs to the output cap. | The capped reply is the result. Its share of time and tokens is reported. |

### 5.4 Running elsewhere

A step of a run can be made at another site: by another person through a package ([`PACKAGE.md`](PACKAGE.md)), or by the same driver on another machine.

| What | Portable between sites |
|---|---|
| correctness | yes, when the judge runs from the same commit with the same pinned images |
| tokens and cost | yes |
| time | no. Time of a model and time of the tool are compared only when both were measured at one site, or the comparison is labelled cross-site |

## 6. Correctness

### 6.1 Verification levels

| Level | Check |
|---|---|
| 1 read | every file parses in its language |
| 2 compile | the files compile against the pinned target framework |
| 3 accept | the target framework accepts the mapping and builds every query |
| 4 agree | every item returns the reference rows over the fixture data |

- The verdict is given by running the artifact. Reading an artifact decides nothing about its correctness.
- One judge, the same for every producer. It knows no producer.
- A file that fails does not fail the items that do not depend on it.
- Rows compare as a multiset, and in order where the query fixes the order.

### 6.2 Reference rows

The reference of an item is the rows its source returns when the source runs in the source framework over the fixture data. Where the source cannot be run, the reference is written by hand and marked `unverified`. A reference is never taken from the artifact of a producer under comparison. An item without a reference does not enter the shares of level 4, and its count stands beside them.

### 6.3 Outcome of an item

The same four outcomes for the tool and for a model, read from the verdict after normalization (6.4).

| Outcome | Tool | Model |
|---|---|---|
| correct | reference rows | reference rows |
| loud failure | refuses the unit, or the target rejects the artifact | the target rejects the artifact, or the report states the limit and gives no wrong translation |
| flagged error | other rows, and a diagnostic record on that unit names the loss | other rows, and the report names the assumption that causes them |
| silent error | other rows, no record | other rows, nothing in the report |

Whether a report names the limit is read against a fixed rubric, with the sentence quoted, by two independent raters. It is the only judgment made by reading. Rated are the items that do not agree, or whose artifact did not reach level 3, under the verdict the outcome is read from.

### 6.4 Two verdicts

Every artifact of every producer and variant gets two verdicts: as received, and after normalization. Normalization is a closed list of mechanical repairs of the file envelope: a missing import or using directive, a missing wrapper class around a bare method (for MyBatis the interface the namespace of the reply's own mapper document of its statement names), the file extension of the role, one file per public Java type, the namespace of a MyBatis mapper document set to the reply's single mapper interface. It never touches a mapping fact, a type or a query text. Each judge documents its list exactly. Both verdicts are reported, with the repairs made.

Producers are compared on the normalized verdict, and the outcome of an item (6.3) is read from it. The verdict as received shows how much of a result depends on the repairs: the tool, for one, returns a query as a bare method that its own consumer wraps, and such a file does not parse as received. A run that reads the outcomes from the verdict as received instead states it as a deviation in its manifest.

### 6.5 Statistics

- Shares per item and per cell, per attempt and best-of-n.
- Confidence intervals by bootstrap over cells. Attempts of one cell are not independent.
- The difference between two producers is computed over the same cells, paired.
- An absolute count and its denominator stand beside every percentage.

## 7. Time

What is compared is the time until a user at the site has the translation.

| Producer | Measured |
|---|---|
| tool | the HTTP conversion request to a running instance of the released version: the first request of the cell, the median of repeated requests (warm, at least three and at least one second in total), and the first request after a restart of the instance (cold), where the driver can restart it. The time the tool spends reading the database is reported separately. |
| model | per channel, as the table in 5 |

- The tool is timed over the same cells as the models, at the site whose model times it is compared with.
- The headline times of a model are those of the channel `api`: a driver's clock around one request, with no client around it. The times of `local` stand beside them as the measurement a reviewer can repeat, with the hardware named. The times of `subscription` are compared within the channel and include the start of the client. The times of `web` enter no comparison.
- A timing site records its hardware, and its processor state before and after the run.
- Attempts go in random order across cells and variants, on at least two days. The ledger carries the start of every attempt.
- The output cap is the maximum of the model. A reply cut at the cap is the result of the attempt.
- Derived: time to a correct translation = time of an attempt / share of correct attempts of the cell. It is labelled derived.
- The time a person needs to check a translation is not measured.
- A vendor's model runs on the vendor's hardware and the tool on the site's. The comparison is of what a user waits, not of computation.

## 8. Cost

| Item | Basis |
|---|---|
| model, `api` | tokens × price list of the day of the attempt, without cache discounts. Input, output and reasoning tokens separately. The billed amount of the run's key stands beside it. |
| model, `subscription` | list-price equivalent, labelled |
| model, `web` | console: as `api`. Chat frontend: none |
| model, `local` | machine time × machine rate |
| tool | machine time of the conversion × the same machine rate |

- The headline cost of a model is that of the channel `api`: tokens × price list, with the billed amount beside it. The cost of `local` stands beside it as machine time × machine rate, the same basis as the tool's. The cost of `subscription` is a list-price equivalent, labelled so and never summed with the others. `web` has none.
- The machine rate is power draw × price of electricity. Both values are in the run manifest. The cost of the tool is computed, not assumed zero.
- A price list is a file in git: prices per million tokens, the date, the address it was read from.
- Every request that was sent is in the sum: refused and repeated attempts, control requests, failed requests.
- Units: USD per cell, per query, per entity, per correct item.
- Not in the comparison, and stated as a limit: the cost of developing the tool, the cost of extending it to a new construct, the cost of training a model, the price of a subscription.

## 9. Producers and settings

Fixed and written into `producers/` before the first attempt: the exact identifier of the model, the channel, the temperature (0 where the model accepts it, otherwise the default, named), the reasoning effort, the output cap, and for the variant `tools` the bound of tool calls. No system prompt, and no tools outside the variant `tools`. The tool is named by its released version.

- One reasoning effort for every model of a vendor that takes it: `high` for the models of Anthropic. A model that does not take a level, or whose reasoning is a mode of its own, runs at its default, named: Qwen3.5-9B with its reasoning as its model card sets it.
- The set of producers is open. A file is written for a new model, channel or protocol whenever one is to be measured (`producers/README.md`, *Adding a method*), and the producer joins a run before its freeze, or after it by 10.1.
- A model a person operates (a frontend, a client no driver serves) has a file of the protocol `manual`, with the operator's rules in it. The model identifier and its version are what the frontend or the client names at the time of the attempt, in the ledger.

## 10. Order of a run and integrity

1. **Freeze.** Protocol version, version of the tool, templates, list of cells with the seed, producer settings, price lists. One commit.
2. **Rehearsal.** Ten cells through every step. Its results are not reported. It is the last point at which the protocol changes.
3. **Tool.** Conversion and timing over the cells.
4. **Models.** Attempts by the drivers, or by packages. Every request is accounted for in the ledger: a row per attempt, an attempt of `tools` with the number of its requests. A repair round follows the judging of the first round, and its attempts are judged in turn.
5. **Judge.** Every artifact of every producer, from the commit of step 1.
6. **Summary and record.** Deviations from the protocol are listed in the run's manifest.

- The measured version of the tool is not repaired during a run. A defect found by a run is reported. A repair is a new version and a new run of every producer.
- An attempt of a model is always a clean request. An assistant with knowledge of this repository never stands for the measured model.
- Where the tool or the judge was written with the help of a model of a measured vendor, the manifest says so (`assistance`). The tool, the judges and the drivers of this folder were written with the help of models of Anthropic, whose models are measured: every manifest says it, and so does every summary.

### 10.1 A producer added later

A producer may join a run after its freeze, after its judging or after its summary: a model released later, a channel that was not at hand. `exp run add-producer` gives it the cells of the run with the prompts and hashes of the run, under the same templates, and records the addition in the manifest with its date and the commit of the folder at that time.

- Its attempts are judged from the commit of step 1 with the same pinned images, so its correctness is compared with the other producers' paired over the same cells (5.4).
- Its times are compared only with times measured at the same site, and with those of the tool only where the tool was timed there.
- It is reported with the date of its attempts and marked as added in the summary. It may have seen what the run published (3.4).
- A repair round that exists gets its rows through `exp repair` once its first attempts are judged, from the same variant with the same template. A protocol that does not serve `tools` gets no row of it.
- Nothing of the run changes: no cell, no prompt, no row of another producer.

## 11. Limits

- One database dialect.
- A sample, not the whole population, for the models.
- `matrix` is the development set of the tool.
- The latency of a vendor's API depends on the vendor's load.
- Prices and models change. A number holds for its date.
- The corpus of the documentation is retrieved by words, not by meaning: an excerpt can share words with the input and concern something else, most of all where the source and the target are written in different languages. NHibernate has no corpus, because its reference documentation is licensed under terms a prompt cannot meet.

## 12. Questions answered before the freeze

The questions the draft of this protocol left open, as they were answered before version 1 was frozen. The commands are in `drivers/README.md`, the producers in `producers/README.md`, the counts and the estimate of the cost behind the answers in `CHANGELOG.md` (2026-12-17). Where a run departs from an answer, `deviations` of its `run.json` says so.

| Question | Answer | Reason |
|---|---|---|
| Which models are measured. | **Headline run:** the tool, and over `api` Claude Fable 5.2, Claude Sonnet 5.5 and Claude Haiku 5.5, with Claude Opus 5.5 where the budget allows; Qwen3.5-9B on `local` over the cells its context admits (5.3). **Channels run:** the tool, Claude Code with Fable 5.2 and with Opus 5.5 (`subscription`), OpenAI Codex (`subscription`, through a package) and ChatGPT in its frontend (`web`). The set stays open: a producer is added by 9 and 10.1. | The strongest, a middle and the cheapest model of the vendor whose API the drivers serve, so a result is not one model's. A model with open weights lets a reviewer repeat the run without an account. The channels a user has without an API key are measured too, for correctness, apart from the headline numbers. |
| Size of the sample and attempts per cell. | **Headline list:** `matrix` by stratum with the quota 1, `external`, the adversarial populations and `untranslatable` whole, the variants `schema` and `no-schema`. **Channels list:** a part of it: `external` with the quota 1 and the adversarial populations and `untranslatable` whole, the variant `schema` alone. **Further variants** (`repair`, `docs`, `tools`): a run of their own over the channels list, for the producers of `api` and the tool, after the headline run. Attempts: three per cell for every model over `api` and `subscription`; one for the tool, for `local` (3.3) and for `web`. | `external` is the population of the headline numbers (3.1) and small enough to be taken whole. `matrix` is the development set of the tool: one pair per stratum covers every direction and category. A person makes the attempts of `web` and of Codex by hand, so their list is short, and it is part of the headline list, so their cells are compared paired with the headline producers (3.3). The further variants cost several times what `schema` costs per cell. |
| Which channel carries the headline numbers of time and cost. | `api`. `local` stands beside it, with the cost of machine time. `subscription` gives a list-price equivalent, labelled, and times within its channel. `web` gives neither (7, 8). | `api` gives a billed cost and a time with no client around the request; `local` gives both on hardware a reviewer can name. |
| Content of the adversarial populations and of `untranslatable`. | The content of `inputs/`. The membership of `adversarial-tool` was checked on 2026-12-17 against the tree that carries `2.5.0`, before the tag, and confirmed against instances built from the tag by `runs/2026-12-17-headline` (`inputs/README.md`). | An item goes to `adversarial-tool` by what the measured release does with it. |

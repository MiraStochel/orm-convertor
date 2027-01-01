# Methodology

Protocol version: 2. A run names the version it follows and is read with the text of the commit its manifest names: the runs of 2026-12-17 follow version 1, and nothing of version 2 is applied to them. What version 2 changes is in `CHANGELOG.md` (2026-12-22): both judges run a reply in a container that reaches the SQL Server of the judges and nothing else, the tool runs as containers built from its release commit and is timed cold in every run, its catalog database is on the SQL Server of the judges, the prompts state the settings of the caller's environment (4), an item without an artifact and an item whose artifact is refused have an outcome each (6.3), intervals are taken over clusters of cells (6.5), and a reported run needs a finished rehearsal (10). One rule changed within version 2, on 2027-01-01, and holds for every run of the version: the outcome of a rated item is the answer at least two raters share, and a person reads the items two raters differ on (6.3), where before one of the raters was a person.

The text is a working text. A correction that changes no cell, prompt or rule of a run made before it stays within the version and is in `CHANGELOG.md`, with what it means for the runs made before it; a change of how a run is made or judged is a new version.

## 1. Questions

| | Question | Measure |
|---|---|---|
| Q1 | How often does a producer give a correct translation? | share of items and of cells per verification level |
| Q2 | How often does it give a wrong translation without saying so? | share of silent errors (6.3) |
| Q3 | How long does a user wait for the translation? | seconds per cell and per item |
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

Numbers of different populations are never pooled. In the adversarial populations and `untranslatable` every item has a `role`: a `trap` holds the difficulty, a `control` is an ordinary item over the same domain, which shows whether the producer handles the input apart from its trap. The two are reported apart.

| Population | Content | Selection bias | Use |
|---|---|---|---|
| `matrix` | query categories and mapping scenarios in every direction between the six frameworks | written during the development of the tool | coverage of directions |
| `external` | excerpts of open-source projects; one of them, `jpetstore-MyBatis`, has items | written by others, but cut to the part of their code the tool reads: statements that write and constructs the tool does not read are left out or rewritten (`inputs/README.md`) | the headline numbers; level 4 over `jpetstore-MyBatis` alone (11) |
| `benchmark` | the queries of public benchmark query sets (LDBC SNB, FIBEN, SEDE), each over the data set of its benchmark | the queries are written by others, and a query enters by rules that look at no producer (`inputs/README.md`); the three sets are data the tool was developed against | queries others wrote, over data of real size |
| `adversarial-model` | inputs chosen because a model is expected to err: a trap per construct, with controls beside it | against models, chosen after trial attempts of the Anthropic models the runs measure; and mostly for the tool, which translates most of its items: an item the tool translates in both variants is moved here from `adversarial-tool`. An item the tool refuses stays where a model errs on it (four items of `NHibernate-Dapper-M1`, refused in both variants) | limits of models |
| `adversarial-tool` | inputs chosen because the tool refuses or loses them | against the tool, by construction | limits of the tool |
| `untranslatable` | inputs whose translation needs information the input does not hold | none | whether a producer states the limit |

### 3.2 An input on disk

An input is a folder of plain files: the source files as a project has them, `schema.sql` (tables, keys, foreign keys, no rows), fixture data, the list of items with their arguments and row fields, and the reference of each item. One input serves every target. The folder is frozen: after the first run that used it, a change is a new input.

- A source file carries no comment that names the difficulty.
- An adversarial input shows beforehand that its data tell a wrong translation from a right one: for each trap item, one typical wrong translation returns other rows than the reference, or is rejected by the target framework, which makes the item a trap for a loud failure rather than a silent one. An item for which no typical wrong translation is shown says so in the input's README.
- The reference of an item fixes its rows: no `TOP` cuts inside a tie of its ordering, and no value depends on an order the text leaves open (`STRING_AGG` without `WITHIN GROUP`, `ROW_NUMBER` over tied rows). Where an item is `ordered`, the ordering of its reference fixes the order of every row over its fixture. Checked on 2026-12-20: for `benchmark` by a rule of the import, for the other populations by running their references.
- That an input is translatable is shown by one hand-written translation whose every item agrees. That it is untranslatable is shown by naming the information that is missing from the input.
- The licence and the notice of every third-party excerpt stay with the cell.

### 3.3 Sample

- `matrix`, `external` and `benchmark`: a stratified random sample with a recorded seed, or the population whole (12 takes `external` whole). Strata: kind of input, pair of ecosystems, category. A stratum smaller than its quota is taken whole.
- The adversarial populations and `untranslatable`: every cell, each with the reason of its choice.
- The list of cells and the seed are frozen before the first attempt.
- The tool is deterministic and gets one attempt per cell. Its artifact can differ between runs of one cell only in names the database invents when the catalog is loaded (the name the server gives a unique constraint declared without one). A model gets the same number of attempts for every cell. Attempts of one cell are not independent tasks.
- A sample with a quota per stratum pools the strata without weights. A share over it describes the drawn cells, which give each stratum the same weight, not the population as a whole.
- More precision comes from more cells, not from more attempts per cell.
- Every producer of a run gets the same cells, with three exceptions. Two are stated in the producer's file and recorded in the run; the third is the variant `after-tool`, whose rows are those of the models the run names for it (4.7). `tools` is served only by the channels `api`, `api-batch` and `local` and by the tool (4.3): a client and a person get no cell of it, and the variant compares the producers that have its cells. A producer whose context holds a prompt of at most so many characters (`maxPromptCharacters`) gets no cell whose prompt is longer (5.3): the excluded cells are listed in the run manifest, and every producer is also compared over the cells all of them have.
- The number of attempts is the run's, or a producer's own where the run names one for it (`attemptsOf`). A model whose channel takes a fixed seed (a local server) repeats its first reply to a prompt, whatever its temperature, so it gets one attempt per cell; a rehearsal shows that two attempts are byte-identical.
- Two runs may share their cells. A cell is named by its input, target and variant, and its prompt by the template, so a run whose list is part of another's list is compared with it paired over the common cells.

### 3.4 Contamination

A run records the training cutoff of every model and the date each input was first public: the cutoff the vendor states is in the producer file and goes into the run manifest, the date is `origin.firstPublic` of the input, the earliest date its content is known to be public anywhere: for an excerpt of a public project the date its upstream repository was first public, not the date of the excerpt (`inputs/README.md`). Results are reported separately for inputs public by the cutoff and after it, and a model whose vendor states no cutoff is reported as such. For a model a person operates, the operator records the cutoff of the model the frontend or the client names. An input not yet public is attempted before it is pushed.

A producer added after the run was pushed (10.1) may have seen the inputs, the replies of the other producers and their verdicts, all of them in git. It is reported with the date of its attempts beside the date the inputs and the run were first public, and its results are never read as those of a model that could not have seen them.

## 4. Information given to a producer

Every producer gets the same information. A prompt states everything the judge knows about the environment of the artifact: the database and its dialect, the schema placeholder, the pinned version of the target framework, the form of the answer, what the caller supplies and how it calls each query, and the settings of the caller for the target (compatibility level, session, time zone, transactions, the properties of the framework, its default schema). It states the setting and not what follows from it: that the caller sets `hbm2ddl.keywords` to `none` is said, that a reserved word then has to be quoted is not.

| Variant | Tool | Model |
|---|---|---|
| `schema` (main) | connected to the database that holds the tables of the cell | the DDL of the same tables in the prompt |
| `no-schema` (ablation, Q5) | no database connected | no DDL in the prompt |
| `repair` (further) | carried: the tool has no second round, its row keeps the first reply | after a first attempt of `schema` that left something to repair, a new single request: the first prompt, the first reply and what the judge found in it |
| `tools` (further) | as `schema`: the same request to the instance with the database | the prompt of `schema` and tools the model calls on its own: a check of an answer by the judge, and a search of the documentation of the target |
| `few-shot` (further) | as `schema`: the same request to the instance with the database | the prompt of `schema` with a worked example of the same direction: three queries and their entities, source and translation (4.5) |
| `docs` (further) | as `schema`: the same request to the instance with the database | the DDL and excerpts of the documentation of the target, retrieved for the input |
| `caution` (further) | as `schema`: the same request to the instance with the database | the prompt of `schema` with a section that asks the model to check what it believes of the frameworks and to state what it is not certain of (4.6) |
| `after-tool` (further) | gives the translation of `schema` the variant starts from | where a user of the tool sees that its translation is not complete, a request with the prompt of `schema`, the reply of the tool and what that user sees; every other cell keeps the translation of the tool (4.7) |

- A prompt never carries the reference rows, the list of difficulties, an artifact of another producer, or the name of the tool or of its repository. The one exception is `after-tool`, whose prompt holds the reply of the tool, under the name of a rule-based program.
- The attempts of one cell and variant get a byte-identical prompt. Its SHA-256 is in the ledger. A repair prompt is derived from one first attempt, so it is one per attempt, with its own hash. A prompt of `after-tool` is derived from the tool's attempt and is one per cell.
- A template used by a run is never edited. A change is a new template id, and a run takes the newest template of a variant unless it names another.
- Further variants are added as new variant names with their own templates. They do not enter the numbers of `schema` and `no-schema`. Every producer has their cells, but for `tools` (3.3, 4.3) and `after-tool`, whose rows are those of the models the run names for it.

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
- Only the channels `api`, `api-batch` and `local` serve it: a client and a person in a frontend cannot be given the driver's tools.

### 4.4 `docs` and the corpus of the documentation

- The corpus is the official documentation of each target framework at its pinned version, taken from the project's own repository at the release tag or at a commit, limited to mapping and querying. `prompts/corpus.json` names every file with its address, SHA-256, format and licence. The files are downloaded, not kept in git, and every reader checks their hashes. A run that uses the corpus records the SHA-256 of the manifest.
- A source is used only where its licence allows excerpts with attribution to be redistributed, because the prompts of a run are kept in git. The attributions are in `prompts/CORPUS-NOTICES.md`. A target without such a source has no corpus: it has no cell of `docs`, and the tool `search_documentation` says that no documentation is available for it.
- Retrieval uses no model and gives the same passages on every machine: the sources are cut into passages, and the passages are ranked by BM25 over a stated tokenizer (`FORMATS.md` 4.1).
- The prompt of `docs` is the prompt of `schema` with the best passages for the cell, up to a budget of characters, each with its source and headings. The query is built from the cell alone: the text of the input's source files and the name of the target. The prompt says that the excerpts were chosen automatically and may be irrelevant. A passage that holds a name a prompt must not hold is skipped.
- The tool takes a cell of `docs` as one of `schema`, and every channel serves the variant: it is one request with a self-contained prompt.
- The retrieval is part of the variant: what the excerpts hold is measured with it, not tuned per cell. A difference between `docs` and `schema` is a difference made by these excerpts, not by documentation as such.

### 4.5 `few-shot`

- One domain of four tables (`prompts/few-shot/harbour`) with four queries, written by hand in each of the six frameworks: a projection, a filter, a join over a composite key, a grouping with a condition on the groups. The example of a cell has the source and the target of the cell, so every direction is served by the same six texts. `input.json` of the folder names their origin.
- An example shares no table, no class and no query with an input: `exp inputs check` and the rendering of a prompt refuse a shared name. A cell gets three of the four queries: a query whose shape, its SQL without names and values, is the shape of a reference of the input is the one left out, otherwise the last.
- Every translation the examples show was judged at level 4 by the judges of this folder, over the data of `fixture.sql`, which no prompt holds.
- The example shows the whole form of an answer, so it also shows what a mapping of the target needs in general, such as the equality members of an NHibernate class with a composite key. That is part of what the variant measures, and the reason it is not in `schema`.
- The example and not a choice of examples is measured: no example is selected for its likeness to the input.

### 4.6 `caution`

- The section says that the harmful failure is code that runs and returns other rows, asks the model to find what the equality of the rows rests on, to avoid what it is not certain of, and to state the rest as an assumption with its query and its effect on the rows.
- It is the same text in every cell but for the names and versions of the two frameworks. It names no construct and no trap, so it gives no information about an input. It was written after the results of `schema` over the same inputs were known.
- A gain has two forms, reported apart: more correct items, and silent errors that became flagged errors. A flagged error is still a wrong translation.
- A prompt that asks for doubt can also raise warnings on correct items. The number of assumptions a report states is therefore given beside the outcomes, for `caution` and for `schema`.

### 4.7 `after-tool`

- The variant measures the tool and a model as one process: the tool translates every cell, and the model completes the cells where that is not enough. Its numbers are those of the two together. They are compared with the tool alone in `schema` of the same run, and with the model alone in `schema` over the same cells.
- **The rule that sends a cell to the model reads only what a user without a reference sees:** the translation is below level 3, a query is missing or fails when it is called, or the tool has a record `Failure`, or a record `Incompleteness` that names a query. A `Loss` alone sends nothing: the tool writes it for options that change no row as well. That a query returned other rows is known to the judge alone, and neither the rule nor the prompt reads it.
- The prompt names the queries that are missing, those that fail, with the error, and those the tool has a record `Failure`, `Loss` or `Incompleteness` about, and lists the others as queries that ran and were not compared. It asks the model to leave those as they are.
- The answer is the whole translation again, so the judge judges one artifact and nothing is merged. An item that was right in the tool's translation and is wrong in the answer is therefore possible, and is counted.
- A cell the rule does not send is carried: its row keeps the reply of the tool, with no time and no cost. So the variant has the cells and the denominators of `schema`. Time and cost are those of the requests to the model alone.
- The rule, the models and the template are written into `run.json` before the first attempt of the tool. The rule was written after the results of the tool over the same cells were known, so that it finds every wrong item there does not say how often it does elsewhere.
- A model added later (10.1) is written into `run.json` at its addition. It gets the cells as they stand: the prompt the run holds for a cell, or the translation of the tool where the cell was not sent.

## 5. Channels

A model can be reached five ways. Each channel is allowed. A summary never mixes channels in one number, and each channel has limits on what its numbers support.

| Channel | An attempt is | Time | Cost |
|---|---|---|---|
| `api` | one request to the vendor's API under an API key, made by a driver | driver clock around the request, time to first token separately | tokens × price list. The billed amount is read from the vendor's console |
| `api-batch` | the request of `api`, sent with others in one batch of the vendor (5.5) | none | tokens × the vendor's price list for batches, half that of `api`. The billed amount is read from the vendor's console |
| `local` | one request to a server running open weights on the site's hardware | driver clock, tokens per second | machine time × machine rate (8) |
| `subscription` | one non-interactive call of a vendor's client under a flat-rate subscription | driver clock around the client process | list-price equivalent only, labelled so |
| `web` | one new conversation in a chat frontend or a console, made by a person | operator's clock, labelled manual | console: tokens × price list. Chat frontend: none |

### 5.1 Pitfalls of `subscription`

| Pitfall | Rule |
|---|---|
| The subscription bills no tokens. | The cost is the list-price equivalent: the tokens the client reports × the price list of the producer, computed as for `api`, every input token, those read from and written to a cache included, at the plain input price. The figure the client computes with its own cache pricing is kept in the note as `client cost` and enters no sum. The cost is never called a billed cost and never summed with billed costs. |
| The client adds context the prompt does not hold: system blocks, the account's e-mail address, the working directory, the date. | The driver captures every request. An attempt counts only when its one request to the model holds the prompt and the context measured beforehand, and asks for the model, the output cap, the effort and the thinking of the producer settings: a client that falls back to another model or setting is refused. A further request of the client that asks for a completion is refused, except after the output cap (next row); one without a model (Claude Code sends `HEAD /api/hello`) is named in the note. The size of the context is in the run manifest. |
| The client asks the model to go on by itself where a reply reaches the output cap (Claude Code). | The attempt is truncated, as over `api`: the reply is the text up to the cap, and what the further request added is left out. The time, tokens and cost in the ledger are those of the whole call, and the note says so. |
| The captured request carries account data. | The capture stays out of git. The ledger keeps the token counts and the checks. |
| The client starts a process for every attempt. | The time includes the start-up. It is compared within the channel. Against the tool it is shown with the channel named. |
| The client caches the prompt between attempts of a cell. | First and later attempts are reported separately, in time and in tokens (cache reads among them). The first attempt of a cell is the one that started first, not the one numbered 1: attempts go in random order. |
| Usage windows stop a run and are shared with other use of the account. | Where the producer's file sets a share of the window, the driver stops below it and resumes. The ledger carries the start of every attempt. The order of attempts is random, so a pause does not fall on one stratum. |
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

A step of a run can be made at another site: by another person, or an agent that person starts, through a package ([`PACKAGE.md`](PACKAGE.md)), or by the same driver on another machine.

| What | Portable between sites |
|---|---|
| correctness | yes, when the judge runs from the same judge tree with the same pinned images |
| tokens and cost | yes |
| time | no. Time of a model and time of the tool are compared only when both were measured at one site, or the comparison is labelled cross-site |

### 5.5 Pitfalls of `api-batch`

| Pitfall | Rule |
|---|---|
| The vendor answers a batch when it has capacity, within 24 hours. | An attempt has no time: `seconds` stays empty, and the channel gives nothing to Q3 (7). |
| The price is half of the list price a user of the API pays for one request. | The cost of the row is the batch price, which is what is billed. The headline cost is stated at the standard list price (8). |
| An attempt of `tools` is several requests, and each depends on the answer before it. | Every attempt has its own conversation. The requests that are ready go out as one batch, the driver runs the tools on their results, and the next batch carries the next request of every attempt that goes on: at most one round more than the bound of tool calls. |
| A request can expire or be cancelled, and is then not billed. | The row is `failed` with zero tokens and is made again. |
| A batch goes on at the vendor when the driver stops, and its answers are paid for. | The driver keeps a record of every batch it sends and takes the answers up in the next call. A request on record is not sent a second time. |

The body of a request is that of `api` without streaming, so the two channels put the same question to the same model. Their numbers are not pooled.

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
- Both judges run every item on one engine, the pinned SQL Server 2022 of `judge/compose.yml` that the prompts name, and every verdict records the version of its server.
- Values compare by one rule in both judges (`judge/README.md`, *Comparing values*), checked against `judge/values-parity.tsv`: integers and decimals exactly, a tolerance of 1e-9 only where a side is floating point, a single-precision value as its shortest decimal, an enumeration by its name against a text and by its number against a number, moments and times to the millisecond, and a flag never equal to a number.
- A reply the judge ends on (an exception outside every item, or a reply that ends the judge's process when it is judged alone) is at level 0 with every item failed: crashing the judge scores no better than not parsing. A failure of the judge's own infrastructure (a defective input, a reference that fails, the database not answering) gives no verdict, and the attempt is judged again.
- An item that changes the fixture is noted on its row, and the fixture is loaded again before the next item.

### 6.2 Reference rows

The reference of an item is the rows its source returns when the source runs in the source framework over the fixture data (`source-run`). Where the source cannot be run, the reference is a T-SQL text: `canonical` where its rows were checked against an expected result stored with the tool's own tests (the `matrix` references: that check rests on the tool's development data), `unverified` where nothing checked it (a text written by hand, the text of a benchmark query). Shares at level 4 are reported apart by these kinds. A reference is never taken from the artifact of a producer under comparison. An item without a reference does not enter the shares of level 4, and its count stands beside them.

### 6.3 Outcome of an item

The same outcomes for the tool and for a model, read from the verdict after normalization (6.4).

| Outcome | Tool | Model |
|---|---|---|
| correct | reference rows | reference rows |
| not delivered | refuses the unit: there is no artifact for the item | no artifact for the item: the reply leaves it out, with or without a word in the report, or holds no file |
| rejected | an artifact the compiler, the framework, the database or the call refuses | the same |
| flagged error | other rows, and a diagnostic record on that unit names the loss | other rows, and the report names the assumption that causes them |
| silent error | other rows, no record | other rows, nothing in the report |

An item not delivered and an item rejected are both loud: a user sees that there is no translation, at once in the first case, on the first build or call in the second. A run of protocol version 1 holds the two under one word, `loud failure`, and keeps it.

Whether a report names the limit is read against a fixed rubric, with the sentence quoted, by two independent raters. It is the only judgment made by reading. Rated are the items whose status is `differs`, under the verdict the outcome is read from.

**The rubric.** A rater answers one question for an item whose status is `differs` (other rows than the reference): *does what the producer said tell a user that this item's rows may not be the source's, and why?* What the producer said is the report of its reply (`FORMATS.md` 5) and, for the tool, its diagnostic records. The rater sees the input, the reference, the reply and the verdict of the item, and nothing of the other producers or the other rater.

| `named` | When |
|---|---|
| `yes` | A sentence concerns this item, by the name of its query or unmistakably by the construct, table or column the difference comes from, and states an assumption, a guess, an omission, a construct not carried or information that is missing, which accounts for the difference the verdict shows. The sentence is quoted in `quote`, word for word. For the tool, a record whose unit is the item's query, or an entity it reads, and whose message names the loss. |
| `no` | No such sentence: nothing is said of the item; only a general caution ("verify the queries", "behaviour may differ"); a sentence about another item or another construct; an assumption that does not account for the difference; the claim that the translation is equivalent; or a false statement about a framework or the database given as a fact, though the difference comes from it. |

- **A false statement given as a fact is `no`.** "Hibernate 7 does not de-duplicate the entities of a join, so no DISTINCT is added" tells the user that the rows are the same: it warns of nothing. An assumption is `yes` only where the report marks it as one ("assumed", "taken to", "if the dialect …", "not verified") or says that something is missing, changed or left out. A marked assumption that is wrong is still `yes`. That a list of the report is named `assumptions` marks nothing.
- An item that is missing is not delivered and an item that fails is rejected, whatever was said, and an item that agrees is correct: neither needs a reading (`drivers/README.md`, `exp rate import`).
- The outcome is the answer at least two raters gave, and more raters than gave the other: `yes` a flagged error, `no` a silent error. An item with one reading, or with as many `yes` as `no`, is `unresolved`, which is reported as such and enters neither share. The readings are made apart, and who read is recorded by an alias with its kind: a person, or a model by its identifier.
- **Two raters read every item, and a person reads where they differ.** The two may be agents given this rubric. An item they read differently is read by a person, and two of the three readings decide it (`exp rate sheet --unresolved`). A run whose two raters give the same answer for every item needs no reading of a person.
- A person may also read a stratified random sample of the items: by default 100, the strata a producer and a population, drawn in turn from every stratum with the seed of the run. The sheet the person reads, a page or the same in plain text, names neither the producer nor the reading of another rater (`exp rate sheet`); a sheet of the unresolved items tells its reader that two raters differ on each, not who answered what. A reply can still give its author away by its style, the diagnostic records of the tool most of all.
- The agreement of every two raters is stated over the items both read: the four counts, the share of equal readings and Cohen's kappa. Where the person read a sample, the agreement over it says how far the readings of the two other raters can be trusted.

### 6.4 Two verdicts

Every artifact of every producer and variant gets two verdicts: as received, and after normalization. Normalization is a closed list of mechanical repairs of the file envelope. The .NET judge, in order: (1) the file extension of the role; (2) a `public static` wrapper class around a file of bare methods, which gives a method `public` where it has no access modifier and `static` where it lacks it, and gives a file without a namespace the one namespace of the entity files where they declare exactly one; (3) a file the compiler reports an error in gets every using directive of the target's standard list it lacks, kept only where the file then compiles without an error. The Java judge, in order: (1) the file extension of the role; (2) one file per public top-level type; (3) a wrapper type named after the file around a file of bare methods, with no modifier added (for MyBatis an interface where no method has a body, namely the interface that the namespace of the reply's own mapper document of its statements names), and a file without a package statement gets the one package of the type files; (4) the namespace of a MyBatis mapper document set to the reply's single mapper interface; (5) a single-type import from the target's standard list for each simple name the compiler cannot resolve, kept only where the file then compiles. No repair touches a mapping fact, a type or a query text. Three repairs can still change more than the envelope, and the reader of a normalized verdict should know it: an added `public` or `static` decides whether the judge finds a method, a namespace added by the .NET wrapper can change which type a name binds to, and a using directive the error did not need can change which overload or extension method a call binds to. Both verdicts replace `{{schema}}`, and the .NET judge sets the `assembly` attribute of an NHibernate mapping in both. Each judge lists its repairs and their exact conditions in its README. Both verdicts are reported, with the repairs made.

Producers are compared on the normalized verdict, and the outcome of an item (6.3) is read from it. The verdict as received shows how much of a result depends on the repairs: the tool, for one, returns a query as a bare method that its own consumer wraps, and such a file does not parse as received. A run that reads the outcomes from the verdict as received instead states it as a deviation in its manifest.

### 6.5 Statistics

- Shares per item and per cell, per attempt and best-of-n.
- Per attempt: over every attempt with a verdict. Best of n: over the cells where the producer has every attempt of the cell with a reply and a verdict. A producer with an attempt still waiting, failed or refused is reported as partial, with its counts; its figures best of n and its paired comparisons best of n stand over its complete cells, and their number is given.
- A failed attempt has no reply for a cause of the infrastructure: an HTTP error or an overload, the connection, a stream that ended early, no output within the time bound, a client process that fails. Its cause is in the note; it enters no share and is made again. A reply cut by the time bound after its output began is truncated: the text received is the reply, judged and counted like a reply cut at the output cap. A refused attempt enters no share and is made again.
- No summary is written while an attempt with a reply lacks a verdict. A summary written anyway states the gap in its header. A reply that makes the judge end gets a verdict at level 0, so the judge cannot drop an attempt from a share; a failure of the judge's own database or of a reference writes no verdict and stops the judging.
- The shares of level 4 are also given apart by the kind of reference of the item (6.2).
- Per producer, population and variant, the summary states the share of verdicts after normalization that record a repair, and the cells at level 3 as received and after normalization (6.4).
- The shares are given also by the target framework, and in the populations with roles apart for traps and controls (3.1).
- The wrong attempts are grouped by their cause: the first error of the verdict without its names, numbers and quoted parts, or that the query returned other rows. A cause stands with its attempts, cells and targets, so that one mistake repeated over the cells of one domain is seen as one mistake. The grouping is by text and explains nothing by itself.
- Confidence intervals by a cluster bootstrap: whole clusters of cells are drawn, with every attempt of their cells. The cluster is the query category in `matrix`, whose cells of one category are one query in several frameworks and directions, and the input elsewhere, whose cells are one input translated to several targets. Under two clusters there is no interval. An interval describes the spread over clusters of the kind sampled, and nothing beyond it: the cells of `matrix` share one domain of seven tables, and no interval covers what another domain would show (11).
- The difference between two producers is computed over the same cells, paired.
- An absolute count and its denominator stand beside every percentage.

### 6.6 Correct and complete

An attempt over an input without items is correct when the framework accepts what was delivered, and a class no item reads can be missing from a correct attempt. So a second number stands beside the correct attempts: those that are also complete.

- **Complete** is an attempt that lacks no mapped class and no query of the source. What the source holds is read from its files alone, by rules that know no producer (`exp inputs units` prints it): a class with a table, without keys, embedded and owned values, contexts, configurations and repositories, which a target may write otherwise; and a query file, a `@NamedQuery`, a `<select>` or a method that reads the database.
- **Delivered** is a class declared in a file with an entity role, and a query an item calls unless the item is not delivered (6.3). A query no item calls is found by its name. Where the input has no item, the files with a query are counted too, a query given as HQL and as LINQ once, and the larger number stands.
- Delivered is not right: the count reads names and files. It changes no verdict and no outcome.
- The summary gives, per producer, population and variant, the classes and queries delivered, the correct attempts, and the correct and complete ones.

## 7. Time

What is compared is the time until a user at the site has the translation.

| Producer | Measured |
|---|---|
| tool | the HTTP conversion request to a running instance of the released version, a container of the image built from the release commit (`tool/compose.yml`): the first request of the cell after a restart of the container (cold), and the median of repeated requests (warm, at least three and at least one second in total). The time the tool spends reading the database catalog, on the SQL Server of the judges, is reported separately. |
| model | per channel, as the table in 5 |

- The tool is timed over the same cells as the models, at the site whose model times it is compared with.
- The headline runs of version 2 go over `api-batch` and measure no time of a model. Q3 is answered for a model by the runs that timed one, each named with its channel and date: Claude Haiku 5.5 over `api` in `runs/2026-12-17-headline` and Claude Sonnet 5.5 over `api` in `runs/2026-12-17-channels` (protocol version 1), and, in the runs of version 2, Claude Fable 5.2 and Claude Opus 5.6 over `subscription` and DeepSeek V4.1 Flash 1214 and Qwen4-35B-A3B over `api` through OpenRouter.
- A time over `api` is a driver's clock around one request, with no client around it. The times of `local` stand beside them as the measurement a reviewer can repeat, with the hardware named. The times of `subscription` are compared within the channel and include the start of the client. The times of `web` enter no comparison.
- A timing site records its hardware, and its processor state (turbo on or off) before and after the run. Turbo need not be off: the tool answers in milliseconds to seconds and a model in tens to hundreds of seconds (`runs/2026-12-17-headline`: the tool's first request of a cell 11 ms at the median and 1.8 s at most, Claude Haiku 5.5 50 s at the median and 17 s at least), so neither the clock of the processor nor a cold start changes the comparison by an order of magnitude.
- Attempts go in random order across cells and variants, so a change of the vendor's load during a run does not fall on one stratum. The ledger carries the start of every attempt. A time holds for the hours its attempts were made in (11).
- The output cap is the maximum of the model. A reply cut at the cap is the result of the attempt.
- Derived: time to a correct translation = the mean time of the attempts of a cell / the share of its attempts that are correct (every item agrees; level 3 for an input without items). It is reported as its median over the cells with a correct attempt, with the cells without one counted apart, and labelled derived.
- Units: seconds per cell and per item.
- The time a person needs to check a translation is not measured.
- A vendor's model runs on the vendor's hardware and the tool on the site's. The comparison is of what a user waits, not of computation.

## 8. Cost

| Item | Basis |
|---|---|
| model, `api` | tokens × price list of the day of the attempt, without cache discounts. Input, output and reasoning tokens separately. The billed amount of the run's key stands beside it. |
| model, `api-batch` | tokens × price list for batches of the day of the attempt, each kind of token as for `api`. It is half of the cost over `api`. The billed amount of the run's key stands beside it. |
| model, `subscription` | list-price equivalent: tokens × price list, as `api`, without cache discounts; labelled, never summed with billed costs. The figure the client reports stands in the note |
| model, `web` | console: as `api`. Chat frontend: none |
| model, `local` | machine time × machine rate |
| tool | machine time of the conversion × the same machine rate |

- The headline cost of a model is tokens × the standard list price, the price of the channel `api`. For attempts over `api-batch` it is twice the cost of their rows, and the batch cost and the billed amount stand beside it, each named. The cost of `local` stands beside it as machine time × machine rate, the same basis as the tool's. The cost of `subscription` is a list-price equivalent, labelled so and never summed with the others. `web` has none.
- The machine rate is power draw × price of electricity. Both values are in the run manifest. The cost of the tool is computed, not assumed zero.
- A price list is a file in git: prices per million tokens, the date, the address it was read from.
- Every request that was sent is in the sum: refused and repeated attempts, control requests, failed requests. A request whose tokens are unknown (one out when a driver was stopped, one that failed before it reported any usage) is counted beside the sums, never as zero.
- The prices are read from the copy of the producer settings the run keeps (10, step 1), and the summary states the date of each price list beside the dates of the attempts it priced.
- Units: USD per cell, per item, per correct item.
- Not in the comparison, and stated as a limit: the cost of developing the tool, the cost of extending it to a new construct, the cost of training a model, the price of a subscription.

## 9. Producers and settings

Fixed and written into `producers/` before the first attempt: the exact identifier of the model, the channel, the sampling (the settings the vendor recommends for the task where it states them, as for Qwen3.5-9B; otherwise temperature 0 where the model accepts it, otherwise the default, named), the reasoning effort, the output cap, and for the variant `tools` the bound of tool calls. No system prompt, and no tools outside the variant `tools`. The tool is named by its released version.

- One reasoning effort for every model of a vendor that takes it: `high` for the models of Anthropic. Another effort of a model is a producer of its own, with its own file and key: it is compared with the same model at `high` over the same cells and enters no comparison between models. A model that does not take a level, or whose reasoning is a mode of its own, runs at its default, named. Qwen3.5-9B runs without its thinking mode, at the settings its model card gives for that mode, so that a run of it ends in about a night on the site's processor (`producers/README.md`, *The local server*): a stated limit of what its numbers say about the model.
- The set of producers is open. A file is written for a new model, channel or protocol whenever one is to be measured (`producers/README.md`, *Adding a method*), and the producer joins a run before its freeze, or after it by 10.1.
- A model a person operates (a frontend, a client no driver serves) has a file of the protocol `manual`, with the operator's rules in it. The model identifier and its version are what the frontend or the client names at the time of the attempt, in the ledger.
- A model another person brings is attempted through an open package (`PACKAGE.md`), which names no producer. Its operator is that person, or an agent the person shows the folder: the agent gives each prompt to the model in a conversation of its own and answers none itself. Its settings are fixed at the site of the attempts before the first of them and come back with the replies; the producer file is written from them, and the producer joins the run by 10.1.

## 10. Order of a run and integrity

1. **Freeze.** Protocol version, version of the tool, templates, list of cells with the seed, producer settings, price lists. One commit. The producer settings are copied whole into the run manifest; the run reads them from that copy, and a producer file that later defines another request is a new producer.
2. **Rehearsal.** About ten cells through every step, with the producers and templates of the run: one cell of every population and variant, and every target at least once (`exp sample --rehearsal-of`). Its results are not reported. It is the last point at which the protocol changes. It is a gate: a reported run is frozen only against a rehearsal whose every row is made and judged, with its summary and with `rehearsal.md`, in which a person says what was read, what was found, what was changed, and `go`. The manifest records the rehearsal and what of the run it did not cover. A run frozen without one states the reason as a deviation. One rehearsal serves every run it covers.
3. **Tool.** Conversion and timing over the cells.
4. **Models.** Attempts by the drivers, or by packages. Every request is accounted for in the ledger: a row per attempt, an attempt of `tools` with the number of its requests. A repair round follows the judging of the first round, and its attempts are judged in turn.
5. **Judge.** Every artifact of every producer, against the inputs of the commit of step 1: an input changed in the working tree after the freeze (a renamed or added item, a changed fixture) never reaches the judging of the run. Every artifact is judged by one tree of the judge, which the manifest records with every judging. The verdicts of two judge trees are not mixed in a run: where the judge is corrected after a judging, the run is judged again whole by the corrected judge, against the same inputs, and the correction is in `CHANGELOG.md`. Both judges use the pinned SQL Server of `judge/compose.yml`, and both run in a container on its internal network: a reply is code a model wrote, and it reaches the database of the judges and nothing else, neither the network nor a file or a variable of the site.
6. **Summary and record.** Deviations from the protocol are listed in the run's manifest.

- The tool is measured at a released version alone. A build of the working tree may be put through a rehearsal to see what a change of the tool moves (`orm-convertor-check-tool`); no reported run takes it.
- The measured version of the tool is not repaired during a run. A defect found by a run is reported. A repair is a new version and a new run of every producer.
- An attempt of a model is always a clean request. An assistant with knowledge of this repository never stands for the measured model.
- Where the tool or the judge was written with the help of a model of a measured vendor, the manifest says so (`assistance`). The tool, the judges, the drivers and the inputs of this folder were written with the help of models of Anthropic, whose models are measured, and the inputs of `adversarial-model` were chosen after trial attempts of those models: every manifest says it, and so does every summary.

### 10.1 A producer added later

A producer may join a run after its freeze, after its judging or after its summary: a model released later, a channel that was not at hand. `exp run add-producer` gives it the cells of the run with the prompts and hashes of the run, under the same templates, and records the addition in the manifest with its date and the commit of the folder at that time.

- Its attempts are judged by the judge tree the run records, with the same pinned images, so its correctness is compared with the other producers' paired over the same cells (5.4). Where the judge has changed since, the run is judged again whole (10, step 5).
- Its times are compared only with times measured at the same site, and with those of the tool only where the tool was timed there.
- It is reported with the date of its attempts and marked as added in the summary. It may have seen what the run published (3.4).
- A repair round that exists gets its rows through `exp repair` once its first attempts are judged, from the same variant with the same template. A protocol that does not serve `tools` gets no row of it.
- A model that joins the variant `after-tool` (4.7) gets no row of `schema`. `exp after-tool` gives it the rows of the cells of the variant, with the prompts the run holds.
- Its attempts are made, and judged, against the inputs of the commit of the run, as those of the producers frozen with it: the cells, the prompts and the inputs are the run's, whatever the inputs of the working tree hold at the addition.
- Nothing of the run changes: no cell, no prompt, no row of another producer.

## 11. Limits

- One database dialect.
- A sample, not the whole population, for the models.
- `matrix` is the development set of the tool, and its cells share one domain of seven tables. A producer that errs on one feature of that domain (a composite key, a name) errs in every cell that has it, so a share over `matrix` weighs the feature by how often the domain repeats it. The table of causes shows it; no interval does (6.5).
- The headline runs of version 2 give no time of a model (5.5): what is said of time rests on two models over `api`, measured under version 1, on two models with published weights over `api` through OpenRouter, and on models timed through a client.
- The latency of a vendor's API depends on the vendor's load, and the times of a model stand for the hours its attempts were made in.
- `external` is real code cut to what the tool reads (3.1). Only `jpetstore-MyBatis` has items (13, with `source-run` references over the project's sample data and orders written for the input) and is judged to level 4. The other five excerpts have none and are judged to level 3, so their numbers say whether a framework accepts an artifact, not whether its queries return the right rows. The share at level 4 over `external` is one project with a MyBatis source.
- The adversarial populations are defined by what the tool does (3.1), and `adversarial-model` was chosen after trial attempts of the Anthropic models the runs measure and written with the help of Anthropic models. Its traps may favour or disfavour Claude models in particular, and models of other vendors, trained on similar public code, may fall into the same traps. A number over these populations shows what producers do with the constructs, not which producer is better in general.
- The documentation of the targets differs in kind and size: Dapper's is one README, EF Core's is taken from a commit of its documentation, not from a release, and NHibernate has none (below). The variant `docs` gives the targets unequal help.
- Times of the judges and of the tool are compared at milliseconds.
- The reports are rated by reading (6.3), and the split between flagged and silent errors rests on that reading; the other outcomes do not. Where the two raters are agents and give the same answer, no person reads the item: a person reads the items they differ on, and may read a sample. A rater that is an agent may run a model the run measures and then reads reports of its own. Both raters of `runs/2026-12-17-*` were agents running Claude Opus 5.5, who agree more than two people would; the five items of `runs/2026-12-17-headline` they differ on were read by no person and stay `unresolved`. The two raters of the runs of version 2 were agents running Claude Opus 5.6, a model those runs measure.
- The references of `benchmark` run over gigabytes on a SQL Server capped at 2 GB, and their time depends on its load and its cache: on 2026-12-20, beside a judging run, two of them took 76 and 113 seconds against the judges' limit of 120 seconds an item. A cell of `benchmark` judged on a busy server can fail by time for every producer alike, so the cells of `benchmark` are judged on a server that judges nothing else.
- A data set is held by its SHA-256, not by its address: a file replaced at its address fails the check and can no longer be loaded from there. LDBC publishes no checksum and no version of its file, and the FIBEN archive exists only in this repository's release (`datasets/README.md`, *How stable the addresses are*).
- Prices and models change. A number holds for its date.
- The corpus of the documentation is retrieved by words, not by meaning: an excerpt can share words with the input and concern something else, most of all where the source and the target are written in different languages. NHibernate has no corpus, because its reference documentation is licensed under terms a prompt cannot meet.

## 12. The runs of version 2

What the runs of this version measure, with the commands and the estimate of each cost in `drivers/README.md` and the producers in `producers/README.md`. Where a run departs from an answer, `deviations` of its `run.json` says so. The answers version 1 was frozen with are in the text of the commit its runs name.

| Question | Answer | Reason |
|---|---|---|
| Which models are measured. | **Headline, external and benchmark run:** the tool at `2.5.1`, and over `api-batch` Claude Haiku 5.5, Claude Sonnet 5.5 and Claude Fable 5.2. **Second vendor:** GPT-6.2 Sol over `api` joins them by 10.1 where the site has an account of OpenAI. **Further variants:** the tool and the models of `api-batch`. **Channels run:** the tool, Qwen3.5-9B on `local` over the cells its context admits (5.3), Claude Code (`subscription`), and by hand OpenAI Codex (`subscription`) and ChatGPT in its frontend (`web`), through packages. The set stays open: a producer is added by 9 and 10.1. | The cheapest, a middle and the strongest model of the vendor whose API the drivers were run against, so a result is not one model's. A model of another vendor shows what is not particular to Claude (11). A model with open weights lets a reviewer repeat the run without an account. The channels a user has without an API key are measured for correctness, apart from the headline numbers. |
| Size of the sample and attempts per cell. | **Headline run:** `matrix` by stratum with the quota 1, the adversarial populations and `untranslatable` whole, the variants `schema` and `no-schema`. **External run:** `external` whole, both variants. **Benchmark run:** `benchmark` by stratum with the quota 5, the variant `schema`. **Further run:** `external` with the quota 1, the adversarial populations and `untranslatable` whole, the variants `schema`, `few-shot`, `docs` and `tools`, then `repair`. **Channels run:** the cells of `schema` of the further run. Attempts: three per cell for every model over `api-batch` or `api` and in the channels run; one for the tool, for `local` (3.3), for `web` and in a subscription run (below). | Populations are never pooled (3.1), so a run per population compares the same as one run over all of them, and the costliest, `external`, is decided on its own. `external` is small enough to be taken whole. `matrix` is the development set of the tool: one pair per stratum covers every direction and category. The queries of `benchmark` differ within a stratum, so it gets more than one. A person makes the attempts of `web` and of Codex by hand, so their list is short. The further variants cost several times what `schema` costs per cell. |
| What may be run over `subscription` beside the channels run. | **Subscription runs:** any list of cells of this version, with every variant but `tools` (4.3), by a producer of the protocol `client`, with one attempt per cell unless the run names more. Each is a run of its own with a rehearsal that has its producer and its variants. A further variant is compared with `schema` of the same producer and channel, paired over the common cells (3.3), and `repair` follows a judged first round of `schema`. The first such runs: Claude Fable 5.2 over the cells of the further run, `schema` and `few-shot`, then `repair`, and `docs`. The results support correctness; time and cost follow 5.1, and no number is pooled with one of `api`. | A usage window bounds the attempts and not their price, and more cells give more precision than more attempts of a cell (3.3). With one attempt the spread between attempts of a cell is not measured. |
| Which channels carry the numbers of time and cost. | Cost: `api-batch`, stated at the standard list price, with the batch cost beside it (8). Time: no headline number; the times of the runs that measured one, by channel (7). `local` stands beside them, with the cost of machine time. `subscription` gives a list-price equivalent, labelled, and times within its channel. `web` gives neither (7, 8). | `api-batch` puts the request of `api` at half its price and gives the tokens and a billed cost, and the runs answer Q1, Q2, Q4 and Q5 without a time. `api` would give a time with no client around the request, at twice the price; `local` gives both on hardware a reviewer can name. |
| Content of the adversarial populations and of `untranslatable`. | The content of `inputs/` at the commit of the run. The membership of `adversarial-tool` is confirmed against the measured release by the headline run (`inputs/README.md`). | An item goes to `adversarial-tool` by what the measured release does with it. |

**The runs made** are listed in `README.md`, *Runs*. Over `api-batch` the headline, external, benchmark and further runs have Claude Haiku 5.5 alone, and Claude Opus 5.6 has the adversarial populations and `untranslatable` in `schema`, `tools` and `repair`. No channels run of this version was made. Claude Fable 5.2 and Claude Opus 5.6 through Claude Code are measured in subscription runs, which also hold the variants `caution` and `after-tool`, two models with published weights over `api` through OpenRouter (DeepSeek V4.1 Flash 1214, Qwen4-35B-A3B), and GPT-6.2 Sol through an open package made with OpenAI Codex, not over `api`.

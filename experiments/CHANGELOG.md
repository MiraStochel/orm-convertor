# Changelog

Every change of the method, the inputs, the prompts and the code of this folder. Newest first. An entry is brief: what changed and why, in a sentence or two. The results and the numbers of a run are in its folder, not here.

## 2027-01-01

- `METHODOLOGY.md` 6.3, `exp rate import`, `exp rate sheet --unresolved`: the outcome of an item with other rows is the answer at least two raters share, and a person reads the items two raters differ on; one reading alone decides nothing. Reason: the operator's decision; the items two agents differ on stayed unresolved. The runs rated before keep the entry of `deviations` that no person read.
- A person read the items the two agents differ on in `runs/2026-12-23-subscription`, `runs/2026-12-27-subscription-after-tool`, `runs/2026-12-31-batch-further` and `runs/2027-01-01-batch-headline`; their `summary.md`, `findings.md` and `deviations` and `README.md` (*State*) follow. The 28 items of GPT-6.2 Sol in the first were read by two agents running Claude Opus 5.6.
- `runs/2027-01-01-batch-tools-attempts`: the cells and the variants of `runs/2026-12-31-batch-tools` with three attempts a cell of Claude Opus 5.6 over `api-batch`, with its `findings.md`. Reason: what the variant `tools` gives this model stood on one attempt a cell.
- `runs/2027-01-01-batch-headline`, `runs/2027-01-01-batch-external` and `runs/2027-01-01-batch-benchmark`: the headline, external and benchmark runs of `METHODOLOGY.md` 12 with the tool `2.5.1` and Claude Haiku 5.5 over `api-batch`, three attempts a cell, each with its `findings.md`. Reason: the runs `METHODOLOGY.md` 12 plans over `api-batch` had no attempt but those of the further run, and the earlier numbers of this model over an API are those of protocol 1 and of the tool at `2.5.0`.
- The billed amounts of the two runs of 2026-12-31 were read from the Console again: they equal the ledgers, so `billed` of each `run.json`, the two `findings.md` and `drivers/README.md` no longer say that the pricing of long requests is not known. Reason: the first reading was taken before the Console had the whole day.
- None of the four has a rehearsal, by the operator's decision (`deviations` of each `run.json`). `README.md` (*State*) and `drivers/README.md` have their results and their measured cost.

## 2026-12-31

- `runs/2026-12-31-batch-tools`: `schema` and `tools`, then `repair`, over the 32 cells of `adversarial-model`, `adversarial-tool` and `untranslatable`, with the tool `2.5.1` and Claude Opus 5.6 over `api-batch`, one attempt a cell, with its `findings.md`. Reason: the variant `tools` had no attempt of a Claude model, and Opus 5.6 has the other variants over these cells through Claude Code.
- `runs/2026-12-31-batch-further`: the further run of `METHODOLOGY.md` 12 (`schema`, `few-shot`, `docs` and `tools`, then `repair`, 42 pairs) with the tool `2.5.1` and Claude Haiku 5.5 over `api-batch`, three attempts a cell, with its `findings.md`. Reason: the runs of version 2 that compare the variants have one attempt a cell, so the difference between two variants had no spread.
- Neither run has a rehearsal, by the operator's decision; the first requests of the protocol `anthropic-batch` to the vendor's API are theirs (`deviations` of each `run.json`). `README.md` (*State*) and `drivers/README.md` have their results and their measured cost.
- Producer `claude-opus-5-6-api-batch`: Claude Opus 5.6 over `api-batch`, with the settings of `claude-opus-5-6-subscription` and the prices for batches. Reason: only a channel of an API serves the variant `tools`.
- DeepSeek V4.1 Flash 1214 and Qwen4-35B-A3B over `api` joined six more runs, those of `external`, `after-tool`, three attempts, `docs`, `benchmark` and `no-schema`, with the attempts each run gives a cell; each `findings.md`, `README.md` (*State*) and `drivers/README.md` have their results and their measured cost. Reason: the two models had `schema`, `few-shot`, `repair` and `tools` alone, so every other variant and population compared models of one vendor.
- GPT-6.2 Sol at the effort `xhigh` joined `runs/2026-12-23-subscription` in `schema`, one attempt a cell, as the producer `gpt-6-2-sol-subscription-xhigh`: the first open package that came back, made at another site with OpenAI Codex in place of a chat. Reason: a model of a second vendor over the cells of the subscription run. What the operator did otherwise than the rules ask is in `deviations` of its `run.json`.
- The open package made by hand has one form, `manual` (`exp package build --open manual`), in place of `web`: for a chat or a command-line client, operated by a person or by an agent that is shown the folder, with the rules of both ways in its README, the measured values of an attempt in `attempts.tsv`, and the way, the effort, the command and the operator in `environment.json` (`PACKAGE.md`, *The open package*; `METHODOLOGY.md` 5.4 and 9). Reason: the first package came back made with a client, a way its README did not describe, without its tokens and with the context of the client in every attempt.
- `exp package import --producer`: an open package of `web` is taken for a producer of the protocol `manual` in another channel, and its rows get that channel (`PACKAGE.md`, *The open package*). Reason: the form of a chat came back filled with a command-line client, whose attempts are of the channel `subscription`.

## 2026-12-30

- The open package (`PACKAGE.md`, `METHODOLOGY.md` 9; `exp package build --open web|api`, `exp package import --producer`): a package that names no producer, with a one-page README, made by hand in a chat or by the driver it carries as a program. Reason: attempts by other people, who have a model and not this repository; a package was built for one named producer and held no program.
- DeepSeek V4.1 Flash 1214 and Qwen4-35B-A3B over `api` joined `runs/2026-12-23-subscription` in `schema`, `few-shot` and `repair`, one attempt a cell; its `findings.md` and that of `runs/2026-12-30-tools`, `README.md` (*State*) and `drivers/README.md` have their results and their measured cost. Reason: the two models had attempts of `tools` alone, so what the tools add was not measured.
- `runs/2026-12-30-rehearsal-open-weights`: the rehearsal of DeepSeek V4.1 Flash 1214 and Qwen4-35B-A3B over `api` in `schema`, `few-shot`, `docs` and `repair`, three cells; not reported. Reason: their rehearsal had the variant `tools` alone, and they join the subscription runs.
- `runs/2026-12-30-tools`: the variant `tools` over the 42 cells of `external` (quota 1), `adversarial-model`, `adversarial-tool` and `untranslatable`, with the tool `2.5.1`, DeepSeek V4.1 Flash 1214 and Qwen4-35B-A3B over `api`, one attempt a cell, with its `findings.md`. Reason: the variant had no attempt of a model, and the one model with published weights measured so far runs on a laptop.
- `README.md` (*State*) and `drivers/README.md`: that run, its rehearsal and its measured cost.
- Producers `deepseek-v4-1-flash-1214-api` and `qwen4-35b-a3b-api`: two models with published weights over `api` through OpenRouter, each pinned to one host at the precision of its weights (`producers/README.md`, *Published weights over an API*). Reason: the one model with open weights measured so far is small enough for a laptop, and the variant `tools` has no attempt of a model. No request was sent with either file.
- `extra.reasoningField` of the protocol `openai`: the reasoning of a turn goes back in the next request of a loop of `tools`, in the field the producer file names. Reason: a model that reasons between its tool calls expects it, and the vendor's own API of one of the two rejects a request without it. A file without the field sends what it sent before.

## 2026-12-29

- `exp run add-producer --after-tool` and `exp after-tool` (`METHODOLOGY.md` 4.7 and 10.1): a model joins the variant `after-tool` of a run that exists and gets the prompts the run holds. Reason: an added producer got rows of `schema` alone, so a second model could not complete the same translations of the tool.
- Claude Opus 5.6 through Claude Code joined `runs/2026-12-27-subscription-after-tool` and `runs/2026-12-26-subscription-no-schema`, one attempt a cell; both `findings.md`, `README.md` (*State*) and `drivers/README.md` have its results and its measured usage. Reason: each of the two comparisons rested on one model.
- `exp run add-producer` reads the state of the tree before it takes the lock of the ledger. Reason: git counted the lock file as a change, so the two additions above record `treeClean: false` over a clean tree (`deviations` of each `run.json`).

## 2026-12-28

- The channel `api-batch` (protocol `anthropic-batch` of `attempt`, three producer files, `METHODOLOGY.md` 5.5, 7, 8 and 12): the runs of version 2 over the API go through the vendor's batches, at half the price and without a time of the model. Reason: the operator's choice; correctness and tokens need no clock. No run made before is concerned.
- `analyses/2026-12-28-content`: rows and items for the five external projects without them, and the stored replies of the reported runs judged over them, in every variant but `after-tool`; the findings of the runs concerned link to it. Reason: there "correct" meant only that the framework accepts the translation. The inputs are unchanged. The privacy check allows the reserved domain `.example`, which their rows use.
- `METHODOLOGY.md` 6.6, `exp summary` (*Correct and complete*) and `exp inputs units`: the correct attempts that also deliver every class and query of the source. Reason: the analysis of the same day found correct attempts that lack a part. No verdict changes, and the summaries of the runs made before are not written again.
- `analyses/2026-12-28-delivered`: the classes and queries of every input, listed from its source files, and which of them each reply of the reported runs delivers. Reason: an input without items is correct when the framework accepts what was delivered, which does not say that everything was.
- `findings.md` of the eight reported runs that had none (`runs/2026-12-17-headline` and `-channels`, the six subscription runs of 2026-12-23 to 2026-12-25), linked from `README.md` (*State*). Reason: what a run shows, and against which other run it is read, stood in no one place. The rehearsals get none, because their results are not reported.
- `runs/2026-12-27-subscription-after-tool`: the variant `after-tool` with the tool `2.5.1` and Claude Fable 5.2 through Claude Code, with its `findings.md`. Reason: whether the tool and a model reach as one process what the analysis of 2026-12-27 computed.
- `README.md` (*State*), `drivers/README.md` and the analysis: that run and its measured usage.

## 2026-12-27

- The variant `after-tool` (`prompts/after-tool-1.md`, `METHODOLOGY.md` 4.7, `exp run init --after-tool`, `exp after-tool`): a model completes the translation of the tool where a user of the tool sees that it is not enough. Reason: the two fail in different places, and what they reach as one process was computed only, from attempts made apart.
- `analyses/2026-12-27-tool-and-model`: two analyses over committed runs, the tool together with a model and three attempts of a model compared with each other. Reason: both need no new attempt and no summary of one run holds them.
- `producers/claude-fable-5-2-subscription.json` states no bound of the usage window. Reason: the operator's choice.
- `runs/2026-12-27-subscription-effort`: Claude Opus 5.6 at `low`, `medium` and `max` over `adversarial-model` and `untranslatable`, three attempts a cell, with its `findings.md`. Reason: whether `high`, the effort of every comparison, decides the result.
- `runs/2026-12-27-subscription-caution`: the variant `caution` over the same cells at `high`, with its `findings.md`. Reason: whether the prompt lowers the silent errors.
- `README.md` (*State*) and `drivers/README.md`: both runs and their measured usage.
- The variant `caution` (`prompts/caution-1.md`, `METHODOLOGY.md` 4.6, both drivers): the prompt of `schema` with a request to check and state what the translation rests on. Reason: both models of version 2 make silent errors over `adversarial-model`.
- `claude-opus-5-6-subscription-low`, `-medium` and `-max`; `METHODOLOGY.md` 9 makes another effort a producer of its own. Reason: every Claude model was measured at `high` alone, while the default of Opus 5.6 is `medium`.
- `runs/2026-12-26-subscription-no-schema`: `no-schema` over the pairs the subscription runs have in `schema`, one attempt a cell, the tool `2.5.1` and Claude Fable 5.2 through Claude Code. Reason: no run of version 2 had that variant (Q5).
- `findings.md` of that run: the difference between the variants across the runs, which `exp summary` computes within one run only. `FORMATS.md` names the file.
- `README.md` (*State*) and `drivers/README.md`: that run and its measured usage.

## 2026-12-26

- `runs/2026-12-25-subscription-matrix`: `matrix` at the quota 1 in `schema`, one attempt a cell, the tool `2.5.1` and Claude Fable 5.2 through Claude Code. Reason: no run of version 2 had a cell of `matrix`.
- `README.md` (*State*) and `drivers/README.md`: that run, its commands and its measured usage.
- `runs/2026-12-26-rehearsal-subscription-no-schema`: the rehearsal of `no-schema` through Claude Code, six cells, the tool `2.5.1` and Claude Fable 5.2; not reported. Reason: no subscription rehearsal had a cell of `no-schema`, and no run of version 2 has that variant for the producer (Q5).
- `drivers/README.md`: the commands of that rehearsal and of the run of `no-schema` over the pairs the subscription runs have in `schema`. `README.md` (*State*): the rehearsal.
- The entries of this changelog are shortened to what changed and why, as its header asks. The earlier wording, with the measurements it quoted, is in the history of the file.

## 2026-12-25

- `producers/claude-opus-5-6-subscription.json`: Claude Opus 5.6 through Claude Code, with the settings of `claude-opus-5-5-subscription` and a measured context of its own. Reason: the operator's choice of the model for the subscription runs; the vendor lists Claude Opus 5.5 among its legacy models.
- `runs/2026-12-25-rehearsal-subscription-opus`: the rehearsal of that producer; not reported.
- Claude Opus 5.6 joined the four subscription runs by `exp run add-producer`, one attempt a cell. Its items with other rows were read by two agents running the same model and by no person, and most of its reports name a note on writing speed that no captured request holds; `deviations` of each run state both.
- `runs/2026-12-25-subscription-attempts`: three attempts a cell of Claude Fable 5.2 and Claude Opus 5.6 over `adversarial-model` and `untranslatable` in `schema`. Reason: one attempt a cell does not measure the spread between the attempts of a cell (`METHODOLOGY.md` 12).
- `drivers/README.md`, `producers/README.md` and `README.md` (*State*): the producer, the commands of the addition and of the run, and their measured usage.
- `stopAtUtilization` of the three subscription producers is 0.97 in place of 0.95 and `stopAtUtilizationOf.five_hour` 0.9 in place of 0.85. Reason: the operator's choice.

## 2026-12-24

- `runs/2026-12-24-subscription-benchmark` and `runs/2026-12-24-subscription-external`: `benchmark` at the quota 5 a stratum and the cells of `external` that `runs/2026-12-23-subscription` does not hold, in `schema`, one attempt a cell, the tool `2.5.1` and Claude Fable 5.2 through Claude Code.
- Judged in a batch, the .NET judge runs out of memory on a reply that returns half a million rows and gives it level 0. The judge is not changed: the benchmark run holds the verdict of a judging without a batch and says so in `deviations`.
- `exp rate sheet` writes the sheet of a person also as plain text (`sheet.txt`), and `exp rate import` takes the filled file (`drivers/README.md`, `FORMATS.md`). Reason: the operator's wish; the page needs a browser and keeps the answers in it.
- `runs/2026-12-24-subscription-docs`: the variant `docs` over the list of the subscription run, without the target NHibernate, the same two producers. Its items with other rows were read by a person and by two agents.
- `runs/2026-12-23-subscription` is finished: the open rows, the repair round, the verdicts of one judge tree, and the readings of two agents and of a person over a drawn sheet.
- `METHODOLOGY.md` 6.3 and the sheet of a person: a false statement about a framework or the database given as a fact is `no`, and an assumption is `yes` only where the report marks it as one. Reason: the rubric did not say which holds, and raters read it in opposite ways. The items of that run were read again under it; the readings of the runs of 2026-12-17 stay.
- `drivers/README.md`: the measured usage of these runs.

## 2026-12-23

- `runs/2026-12-23-subscription`: the first subscription run, `schema` and `few-shot` with `repair` after them, one attempt a cell, the tool `2.5.1` and Claude Fable 5.2 through Claude Code.
- A reply at the output cap over `subscription` is `truncated` (`METHODOLOGY.md` 5.1, `drivers/Attempt/README.md`): where Claude Code asks the model to go on by itself, the driver keeps the text up to the cap and leaves out what the further request added. Reason: the driver refused such an attempt, which left the longest replies out of the shares, while `api` judges them as truncated.
- `stopAtUtilizationOf.five_hour` of the subscription producers is 0.85 in place of 0.9. Reason: an attempt started near the bound used up the window and failed.
- `drivers/README.md`: the usage of the subscription runs as measured. Reason: the estimate from version 1 was about twice too high.
- Subscription runs (`METHODOLOGY.md` 12): any list of cells and every variant but `tools` may be run through a client of a subscription, as a run of its own with one attempt a cell, its numbers apart from those of `api`. Reason: the operator's decision; a flat rate makes the further variants affordable for the strongest model. No cell, prompt or rule of an earlier run changes, so the protocol stays version 2.
- `measuredContext` of `claude-fable-5-2-subscription` holds the header of Claude Code 2.1.357, once for the first round and once for `repair`. Reason: the rehearsal had an attempt of each refused under the header of the earlier client.
- `runs/2026-12-23-rehearsal-subscription`: the rehearsal of these runs; not reported.

## 2026-12-22

The changes from here to *Protocol version 2* answer a list of twenty points of the folder and the tool made the same day, and belong to protocol version 2.

- Prompt templates `schema-2` and `no-schema-2` state the environment of the caller as the hosts of the judges set it; `few-shot-1`, `tools-1` and `docs-1` have the same section, and `FORMATS.md` 8 asks for it. Reason: `METHODOLOGY.md` 4 promises that a prompt states everything the judge knows about the environment, and `schema-1` left out settings a translation fails on.
- Variant `few-shot` (`METHODOLOGY.md` 4.5, `FORMATS.md` 4.2): the prompt of `schema` with a worked example of the direction of the cell, taken from the hand-written translations in the test data of the tool and renamed to a domain no input has. Reason: the assignment asks for a comparison with example-based prompting.
- Outcomes: `loud failure` is split into `not delivered` and `rejected`. Reason: a tool that refuses a query and a model whose code does not compile leave a user with different work.
- Summary: the verdict as received and after normalization side by side, level 4 by target, traps and controls apart, the wrong attempts grouped by cause, the agreement of the raters. Reason: these could be read only from the files of a run.
- Intervals by a cluster bootstrap: the cluster is the query category in `matrix` and the input elsewhere (`METHODOLOGY.md` 6.5, 11). Reason: cells of one query or one input are not independent, and a bootstrap over cells gave intervals too narrow. The summaries of protocol 1 are not rewritten.
- The rehearsal is a gate: `exp run init` needs `--rehearsal <run folder>`, `--as-rehearsal` or `--no-rehearsal "<reason>"`. Reason: the method asked for a rehearsal and nothing checked it.
- Raters: at least one is a person, over every item or a stratified sample with a recorded seed, by `exp rate sheet` and `exp rate import`. Reason: the split of flagged and silent errors rested on two agents running a measured model.
- `METHODOLOGY.md` 3.1 and `inputs/README.md` say that the tool translates most and not all items of `adversarial-model`; 12 states the runs of version 2. Reason: the texts said "by construction" and described the runs of version 1.
- Producer `orm-convertor-2-5-1-tool`, which asks for whole files (`extra.wholeFiles`); `tool/compose.yml` takes the release commit and the version from variables. Reason: every query of `2.5.0` failed as received, because a bare method is no file.
- `tool/check.compose.yml` and the producer `orm-convertor-check-tool` run the tool of the working tree for a check and stay out of every reported run. Reason: a change of the tool could be seen in the cells only after its release.
- Producer `gpt-6-2-sol-api` of a second vendor, with `extra.outputCapField` and `servesTools` for it; no request was sent. Reason: every measured model but the local one is of one vendor.
- `drivers/README.md` has the commands of the runs of version 2 with an estimate of their costs, and `REPRODUCING.md` names what a reproduction of a run of version 1 needs.
- Both judges write the reason of every verdict but `ran` into `errors`, down to the innermost exception. Reason: the chain went to the items alone, so an input without items lost it.
- The .NET judge reads the fingerprint of the tables over a connection pool of its own. Reason: the isolation level of the fingerprint stayed on the pooled connection, so the items ran uncommitted, against the environment a prompt states.
- Every item of `adversarial-model`, `adversarial-tool` and `untranslatable` states its `role`, `trap` or `control` (`FORMATS.md` 2). Reason: the role stood in prose alone, so no summary could report the traps apart from the controls.
- `untranslatable`: the hidden definitions and the fixtures of nine items changed (the page, the discriminators, the thresholds, the week, the tenant, the unshipped shipments). Reason: a trap a usual guess meets shows nothing, and in the runs of 2026-12-17 some guesses agreed.
- `producers/README.md`, *The machine rate*: the draw of the processor under load is measured, and 30 W is named as an upper bound. Reason: the cost of the tool and of the local model rested on a number nobody had measured. The rate stays, so the runs stay comparable.
- `REPRODUCING.md`: how a reviewer checks the committed runs and makes them again. Reason: the folder had the commands of a run but no account of what a reproduction by someone else should give.
- Protocol version 2 (`METHODOLOGY.md`, header, 7 and 10). The runs of version 1 stay as they are and are read with the text of their commit.
  - Both judges run in a container on a network that reaches the SQL Server and nothing else. Reason: the .NET judge ran a reply in its own process on the host, with the environment of the shell, which held an API key.
  - The tool runs as containers built from its release commit and restarted before the first request of a cell. Reason: anyone builds the same instances from the public repository, and the cold time is measured.
  - The catalog database of the tool is on the SQL Server of the judges. Reason: a machine with Docker has every database, on the pinned engine the prompts name.
- `runs/2026-12-17-rehearsal` and `runs/2026-12-17-headline` are judged again whole by the judge tree of `runs/2026-12-17-channels`, with no verdict changed. Reason: the verdicts of the three runs of version 1 come from one judge tree.
- The waiting rows of `claude-fable-5-2-subscription` in `runs/2026-12-17-channels` are not made. Reason: Míra's decision; a run of version 2 does not continue one of version 1.
- `README.md`, *Setting up a machine*: the steps from the SQL Server of the judges to the two instances of the tool. Reason: a person on another computer found the commands of a run but not how to set the computer up.
- Producer `qwen3-5-9b-local-64k`: the model and sampling of `qwen3-5-9b-local` with a larger context, output cap and time bound, and the server flag `--cache-ram 0`. Reason: in the attempts of `qwen3-5-9b-local` the cap cut complete replies, six cells did not fit, and the server's cache of prompts filled the memory. That producer and its attempts stay.
- `runs/2026-12-17-channels` has the attempts of `qwen3-5-9b-local`, judged and rated by two agents. Reason: `METHODOLOGY.md` 12 puts the model with open weights into the channels run.
- The whole channels run is judged again by one judge tree, with no verdict of the other producers changed. Reason: the verdicts of two judge trees are not mixed in one run.

## 2026-12-21

- `qwen3-5-9b-local` has `maxPromptCharacters` 86 000 in place of 73 000, and `producers/README.md` has *The rehearsal of the local server*. Reason: the server's tokenizer gives more characters a token than assumed, so more cells fit its context. The producer had no attempt when its file changed.

## 2026-12-20

The changes below follow Míra's answers to the audit below, the same day.

- The items of the three runs are rated (`METHODOLOGY.md` 6.3) by two agents running Claude Opus 5.5, and `items.tsv` of each has its `outcome`. Reason: no item had been rated, so the questions of silent errors and of `untranslatable` were unanswered. `deviations` and `METHODOLOGY.md` 11 state that the raters run a measured model.
- The billed amount of the API key, read from the Console, stands beside the computed cost in `deviations` of the three runs. Reason: `METHODOLOGY.md` 8 sets the two side by side.
- `qwen3-5-9b-local` runs in the non-thinking mode of its model card with the card's sampling, a fixed seed and a smaller output cap, and joins the channels run, not the headline run (`METHODOLOGY.md` 3.3, 9, 12). Reason: with thinking the headline list would take weeks, and at temperature 0 without reasoning the pilot looped to its cap.
- The time rule of the import of `benchmark` is measured once: the command `benchmarks-timing` runs every query with a cold cache and writes `slow.tsv`, which the import reads. Reason: a time measured at every import depended on the load and the cache of the server, so a query passed in one import and not in another.
- A run is attempted and judged against the inputs of its own commit (`METHODOLOGY.md` 10, `FORMATS.md` 6, `drivers/Shared/RunInputs.cs`). Reason: the inputs change in place, and a rejudge would have judged old replies against renamed and added items.
- `external/jpetstore-MyBatis` is judged to level 4: an item per `<select>` with a reference confirmed by running the source, over a fixture from the project's sample data. Reason: `external` is the population of the headline numbers and had no items.
- The notes that opened `schema.sql` and `fixture.sql` of the inputs of `external` moved to `NOTICE.md` of each. Reason: the DDL is the database section of a prompt, so the notes reached the prompts.

The changes below answer an audit of the folder made the same day. Version 1 of the method stays; inputs and method files that the three runs used were changed in place, and each entry says what that means for those runs.

- The comments that marked the changes of the excerpts in `inputs/external` moved into `NOTICE.md` of each input, and `exp inputs check` reports such a comment. Reason: they reached the prompts, and some named the tool or quoted the original text of a rewritten query. The prompts of the two runs keep them.
- `origin.firstPublic` of an `external` input is the day its upstream repository was created, and the date of the excerpt moved to `origin.excerptFirstPublic` (`METHODOLOGY.md` 3.4). Reason: the field put code public for years after the training cutoff of every model.
- The item of every input of `matrix` is named `FindResult`, and so are its files. Reason: the names stated the category and so told a model the difficulty, against `METHODOLOGY.md` 4. The prompts of the two runs keep the old names.
- The values of `ShipmentStatus` that `untranslatable/EFCore-Dapper-U1` hides are no longer 1 to 5. Reason: a model could guess them and state nothing.
- `METHODOLOGY.md` 3.2 admits a trap whose typical wrong translation is rejected, and asks an item without a wrong translation shown to say so. Reason: it asked for other rows only, while the `wrong` replies of the inputs also fail or agree.
- `METHODOLOGY.md` and `inputs/README.md` state the biases of the populations: `external` is cut to what the tool reads, both adversarial populations are defined by what the tool does, and `adversarial-model` was chosen after trial attempts of the measured models. Reason: the tables named the bias, not how it came about.
- `METHODOLOGY.md` 6.2 names the three kinds of reference (`source-run`, `canonical`, `unverified`) and asks the shares at level 4 apart by them. Reason: the references of `matrix` are of a kind it did not name.
- `METHODOLOGY.md` 7 no longer asks for attempts on two days or for turbo off, and the cold time of the tool is measured only where the driver can restart the instance. Reason: random order keeps a change of load off a stratum, and the times of the tool and of a model differ by orders of magnitude.
- `METHODOLOGY.md` 1 and 8 measure time and cost per cell and per item. Reason: no input counts entities.
- `METHODOLOGY.md` 3.3 and 11 state limits that were true and unstated: names the database invents in an artifact of the tool, strata pooled without weights, and the limits of `external`, of the adversarial populations and of the times.
- `inputs/README.md` counts the adversarial populations as its own table does, and names `exp inputs check` as the check of the folder against `FORMATS.md`. Reason: the counts were old, and the check it named fails over inputs that are right.
- Checked, nothing changed: the lists of cells of the runs drawn again from the seed, and the cost of every row of `api` against tokens × the price list.
- `METHODOLOGY.md` 6.3 holds the rubric of the reading. Reason: 6.3 asked for a fixed rubric and no document held one.
- Both judges compare values by one rule (`judge/README.md`, *Comparing values*, checked against `judge/values-parity.tsv`): an enumeration by name, a `float` by its shortest decimal, integers and decimals exactly. Reason: the two judges must give one verdict for one value.
- A reply the judge ends on gets a verdict at level 0 with every item failed. Reason: an attempt without a verdict left every denominator, so crashing the judge scored better than failing.
- After every item both judges read a fingerprint of the tables of the attempt's schema and load the fixture again where it changed. Reason: the items ran one after another over one loaded fixture without isolation.
- The default server of the .NET judge is the pinned SQL Server 2022, where it was LocalDB, and every verdict records its server. Reason: the prompts name SQL Server 2022 and the Java judge ran on it.
- The READMEs of the judges list every repair of normalization, and `METHODOLOGY.md` 6.4 takes the list. Reason: 6.4 called the list closed and named fewer repairs than the .NET judge makes.
- The drivers apply the rules of the audit (`METHODOLOGY.md` 5.1, 6.5, 7, 8, 10; `FORMATS.md` 6): `failed` is a cause of the infrastructure and a reply cut by the time bound is `truncated`; no summary while a reply lacks a verdict; the cost of `client` is tokens × the price list; the capture check compares the request with the producer settings; a reply with a forbidden name is refused; `run.json` holds `producerSettings` and `judgings`, and verdicts of two judge trees are not mixed. Reason: a run counted only judged attempts, retried a slow reply, took the client's cache-priced cost, trusted the client's model and read settings changed after it.
- The import of `benchmark` leaves out a query whose rows depend on an order the text leaves open (`TOP`, `STRING_AGG`, window functions over ties). Reason: a reference whose rows the plan chooses among tied rows lets a right translation fail and a wrong one pass.
- `dataset.json` records what the publisher states of its archive, and `METHODOLOGY.md` 11 says that a data set is held by its SHA-256 and that a busy server can fail a cell of `benchmark` by time.

The entries below were made earlier the same day.

- `METHODOLOGY.md` names its version: 1, the text of commit `dbdc23c` with the population `benchmark` added. Reason for one version: the addition changes no cell, prompt or rule of the three runs.
- The membership of `adversarial-tool` is confirmed against the tag `2.5.0`, read from `runs/2026-12-17-headline`; no item moved.
- The protocol `client` does not stop a call for a usage window its requests do not draw on (`usageScopes.others`). Reason: a call of Opus 5.5 was stopped at the bound for the weekly window of Fable 5.2.
- The protocol `client` takes a bound for a window by its name (`extra.stopAtUtilizationOf`): 0.9 of the five-hour window, 0.95 of every other. Reason: the operator's choice; a weekly window has no reset to wait for within a run.
- `claude-fable-5-2-subscription` and `claude-opus-5-5-subscription` joined `runs/2026-12-17-channels` with three attempts a cell; Fable 5.2 stopped at the bound of its weekly window with a part of its attempts made. Reason: `METHODOLOGY.md` 12 names both producers.

## 2026-12-19

- The protocol `client` ran against the real client, and `measuredContext` of the two subscription producers holds the blocks Claude Code adds beside the prompt. Reason: an attempt of `subscription` counts only with the context measured for the pinned client (`METHODOLOGY.md` 5.1).
- The subscription producers ask the client for `--output-format stream-json --verbose`. Reason: with `json` the client prints the closing event alone, which states no usage window, so `stopAtUtilization` could never stop a call.
- `stopAtUtilization` of the subscription producers is 0.9, not 0.8. Reason: the operator's choice.
- A new population, `benchmark` (`inputs/README.md`, `METHODOLOGY.md` 3.1): the queries of LDBC SNB, FIBEN and SEDE as inputs in Dapper, one query and one item each, from the catalogs the release `2.5.0` of the tool serves, left out by rules that look at no producer. Reason: queries written by others over data of real size, which no other population has.
- `datasets/`: the description of each data set and `load.sh`, which downloads its archive, checks it and loads it into the SQL Server of the judges. Reason: a fixture cannot hold gigabytes, and how the data are obtained has to be a command.
- The fixture of an input of `benchmark` makes a synonym for each table of the data set in the schema of the attempt (`FORMATS.md` 2 and 8); neither judge changed. Reason: one mechanism for every input.
- The first runs under the method, from the commit of the tag `2.5.0`: `runs/2026-12-17-rehearsal`, `runs/2026-12-17-headline` with the tool and Claude Haiku 5.5, and `runs/2026-12-17-channels` with the tool and Claude Sonnet 5.5, both models over `api` with three attempts. Reason for the two models: the budget; the others join by `exp run add-producer`.
- The estimate of 2026-12-17 assumed 8 000 output tokens an attempt, and the runs measured about twice that. An estimate for a further producer starts from the ledgers.
- Read at the freeze: `max_tokens` of `claude-haiku-5-5` is 128 000. What else stayed open (no `--cold`, no machine rate, no billed amount) is in `deviations` of the runs.
- `exp check` reports the names of unique constraints in replies of the tool as strings that look like a key. None is a credential.
- `orm-convertor-2-5-0-tool` and `qwen3-5-9b-local` carry `machine`: 30 W and 0.2 USD per kWh. Reason: the cost of the tool and of the local model is machine time × machine rate (`METHODOLOGY.md` 8). The three runs were made before it and keep their rows without a cost.
- The `check/` replies of `adversarial-tool/Hibernate-NHibernate-T1` lost the files of two queries that no item names. Reason: the tool translates both constructs, so they are no trap.

## 2026-12-17

- `exp run add-producer`: a producer joins a run that exists, under the prompt files and hashes the run records (`METHODOLOGY.md` 10.1, 3.4). Reason: a model released later, or a channel not at hand at the freeze, could only be measured in a new run of every producer.
- A producer whose protocol does not serve `tools` (`client`, `manual`) gets no row of a cell of `tools`. Reason: `attempt make` of a client stopped at the first of them.
- `exp run init --attempts-of`: a producer's own number of attempts a cell. Reason: the tool and a model with a fixed seed get one attempt, the models of `api` and `subscription` three.
- `run.json` carries `assistance`: the tool, the judges and the drivers were written with the help of models of Anthropic, whose models are measured. Reason: `METHODOLOGY.md` 10 asks the manifest to say so.
- `exp package import` marks a row of a producer of the protocol `manual` `unverified context`, whatever its channel. Reason: nothing captured the request of a client run by hand either.
- The protocol `client` takes the working directory from an environment variable (`extra.workingDirectoryVariable`). Reason: a producer file in git must not hold a path of the operator's machine.
- `attempt make --dry-run` checks the producer file as its channel reads it, without the key, the client or the server. Reason: a producer file could be checked only by a call that sends.
- Producer files for every method tried before and for the models the method names (`producers/README.md`, *The producers*), with the values read from the vendor's documentation. Reason: `producers/` held examples alone, and a run names producers by their files.
- OpenAI Codex is a producer of the protocol `manual` through a package. Reason: Codex is not installed at the site, so a channel for it could not be tried.
- `METHODOLOGY.md` 12, the open questions, became the questions answered: the headline run over `api` and `local`, a channels run and the further variants over a part of the headline list, three attempts a cell for the models of `api` and `subscription` and one for the others. Reason: the cost of each list by model, estimated from the prompts of the day.
- `drivers/README.md` gives the commands of the three runs, and `drivers/Attempt/README.md` the tool's rule for a statement `id` that two mapper namespaces declare.

The changes below answer a review of the folder made the same day.

- `origin.firstPublic` of every hand-written input is the date of the commit that first added it, and `exp inputs check` requires the field. Reason: `METHODOLOGY.md` 3.4 needs the date of every input.
- `trainingCutoff` in a producer file, copied into `run.json`, and the table *Correctness by the training cutoff* of the summary. Reason: `METHODOLOGY.md` 3.4 asked a run to record the cutoff and to report apart by it, and nothing held or used it.
- Qwen3.5-9B runs with its reasoning at the default of the model. Reason: `METHODOLOGY.md` 9 runs a model at its default where a setting is not the method's.
- `maxPromptCharacters` in a producer file: the producer gets no row of a cell whose prompt is longer, and `run.json` lists the cells (`METHODOLOGY.md` 3.3, 5.3). Reason: no mechanism excluded the cells a small context cannot take.
- `wrong` replies for three inputs of `adversarial-tool`. Reason: `METHODOLOGY.md` 3.2 asks an adversarial input to show that its data tell a wrong translation from a right one.
- `exp package import` takes the channel of a row from its producer. Reason: a row of `web` written as `api` would enter the numbers of `api`.
- A price list may carry one higher tier (`prices.above`), applied per request. Reason: Claude Haiku 5.5 is priced by the length of the prompt.
- `PACKAGE.md`, `PRELIMINARY.md` and the READMEs follow the code and the method where they said something else; `PRELIMINARY.md` says that further trials have no record in git and are not used.
- The documented commands write the lists of cells to `work/` and a package outside the repository. Reason: they wrote where git would have listed them.
- The driver, test and import projects restore with a committed `packages.lock.json`. Reason: their transitive packages were resolved anew at every restore.
- The membership of `adversarial-tool` was checked against the tree of `2.5.0`: two items the tool now translates moved to a new input `adversarial-model/Dapper-Hibernate-MF1`, and `FindCoupon` became a trap of the tool. Reason: the tool changed that day, and a run measures the release.
- The Java judge wraps a bare method of a MyBatis reply in the interface the mapper documents of the reply name (`METHODOLOGY.md` 6.4, repair 3). Reason: with two queries in one reply each method got an interface named after its file, and both items failed though the reply says which interface each statement belongs to.

## 2026-12-16

- Two further variants of `METHODOLOGY.md` 4, `repair` and `tools`, with the templates `repair-1` and `tools-1`; they do not enter the numbers of `schema` and `no-schema`. Reason: the method named both and the folder could make neither.
- `repair` is a new self-contained request made by `exp repair` after the first round is judged, with one prompt per attempt. Reason: a second turn of a conversation would need every channel to hold one, packages included.
- A first attempt with nothing to repair, and every attempt of the tool, is carried into `repair` without time or cost. Reason: so `repair` has the cells and the denominators of the variant it comes from.
- The feedback of a verdict shows what a user with the judge would see and nothing of the reference: the verdict, the level, the errors and the status of every item; no rows, counts or SQL. Reason: the reference rows are what a producer is judged against.
- `tools`: the model calls the driver's tools `check` and `search_documentation` on its own, up to `extra.maxToolCalls` calls, over the protocols `openai` and `anthropic`; an attempt is one row with its `turns.json`. Reason: a model with tools would look up what it does not know, and the turns cannot be produced again.
- A variant is served by the template the run names for it. Reason: `tools-1` holds the DDL as `schema-1` does.
- `exp package build` and `exp package import` take the prompt of a row by the file the row names, and never a carried row. Reason: a repair prompt is per attempt.
- Inputs of mapping facts, `…-MF1` in `adversarial-model` and `…-TF1` in `adversarial-tool`: each item is a read query that shows a fact of the mapping, and an item the tool translated in both variants went to `adversarial-model`. Reason: the adversarial inputs trapped only on what a query means.
- The further variant `docs` (`METHODOLOGY.md` 4.4, template `docs-1`): the prompt of `schema` with excerpts of the documentation of the target at its pinned version. Reason: a model given the documentation is a fairer opponent on what the target framework accepts.
- The corpus of the documentation: `prompts/corpus.json` names every file with its address, SHA-256 and licence, `exp corpus fetch`, `check` and `search` read it, and a run records the hash of the manifest. Reason: the prompts of a run are in git, so the excerpts must be redistributable and the same wherever a step of a run is made.
- NHibernate has no corpus and no cell of `docs`. Reason: its reference documentation is under the GNU Free Documentation License 1.1, which does not allow excerpts in a prompt with attribution alone.
- Retrieval without a model (`FORMATS.md` 4.1): passages by section, BM25 over a stated tokenizer, a bound on the excerpts of a prompt; a passage with a forbidden name is skipped. Reason: the same passages on every machine, by a rule a reader can follow.
- The driver of the tool names a repeated artifact file `<name>2`, not `<name>-2`. Reason: a judge wraps a bare method in a class named after its file, and a name with a hyphen is no class name.
- The .NET judge makes the EF Core context as the reply's own project would: the context the reply declares, or its own over the entity classes without owned, complex and unmapped types; the templates say so. Reason: the judge registered every class of an entity file as an entity type, which failed owned types and lost the configuration of a reply's context.
- `inputs/check.sh` reads every status from a verdict file and fails where one is missing. Reason: `--write` kept the stored statuses without a word when a judge did not start.
- A rehearsal of the whole pipeline with the tool as the producer; not reported. From it:
  - The .NET judge wraps the bare methods of a file that also declares types, and the Java judge imports `org.eclipse.persistence.config` for EclipseLink. Reason: the native queries of the tool failed after normalization.
  - `exp summary` gives the cost per correct item after normalization beside the one as received.
  - Eight items of mapping facts moved from `adversarial-tool` to `adversarial-model`, and four inputs left without an item were removed. Reason: the tool translated them in both variants.
  - The .NET judge takes `--batch`, with the state of a judging kept apart. Reason: a process per verdict took an hour and a half for the rehearsal.
  - `outcomeBasis` is `normalized` unless a run states otherwise. Reason: the method compares producers on the verdict after normalization.
  - The source methods named `Query` in three adversarial inputs carry the name of their item's query. Reason: the tool names a query after the source method, so the judge found no item.
  - `attempt make --cold` starts the instance detached from the output of the driver, and `exp check` does not read the folders git does not hold.
  - `producers/README.md`, *The build of the instances*: the operator checks the commit of the published assembly against the tag. Reason: the tool reports its version number without the commit.

## 2026-12-15

- `inputs/adversarial-model/`, `inputs/adversarial-tool/` and `inputs/untranslatable/`: the first content of the three populations, written by hand. Reason: the method takes every cell of these populations and the folder held none.
- An input may name its `targets`. Reason: an adversarial input is made for one direction, and a cell for another target would measure something the input was not checked for.
- An item may name its `query`. Reason: a statement that builds its text from its arguments shows what it does only when it is called more than once.
- `check/` of an input and `inputs/check.sh`. Reason: the method asks that an adversarial input show beforehand that its data tell a wrong translation from a right one.
- The single-query rule of the judges reads "the items of the input call one query" instead of "the input has one item".
- References of items whose source binds a moment as `datetime` state `CAST(@p AS datetime)`. Reason: a judge binds a moment as `datetime2`, and against a `datetime` column the two return other rows.
- The inputs of `adversarial-tool` hold what the tool refused or lost that day; the trial attempts of models behind the choice of `adversarial-model` are preliminary and are not in the folder.

## 2026-12-09

- `FORMATS.md`: the files the parts exchange. Written first, so that the judges, the drivers and the inputs could be built apart.
- `PRELIMINARY.md`: the earlier runs and the weakness of each, with the rule of the method that answers it.
- An input is one folder for every target, and a cell is an input, a target and a variant. The method said "cell" for both.
- `inputs/`: `matrix` and `external`, made once by `inputs/_import/` from the test data of the tool, without the opening comments that named the difficulty of a category or the tool.
- `prompts/`: the templates `schema-1` and `no-schema-1` and `frameworks.json`. Each shape states the build of the caller.
- `judge/dotnet/`, `judge/java/`, `judge/compose.yml`: the two judges with one interface and their self-tests.
- `drivers/Exp/` and `drivers/Attempt/`: the steps of a run and the attempts, with the protocols `openai`, `anthropic`, `client` and `orm-convertor-http`.
- Rules added after a rehearsal of the tool: where the input has one item and the reply one query, that query is the item's, whatever its name; producers are compared on the normalized verdict, because the tool returns a query as a bare method; the wrapper of a bare method goes into the namespace or package of the entity files.
- The author addresses in the headers of the open-source excerpts stay and are allowed in the privacy check: they are public in the upstream projects.

## 2026-12-08

- The folder `experiments/` is created, self-contained and separate from the tool, which is a producer used through its public interface.
- `METHODOLOGY.md`, draft protocol. Reasons for its main rules:
  - Every producer gets the same information, with `schema` as the main variant. Earlier runs gave the database schema to the tool and not to the model.
  - The tool is timed and priced over the same cells as the models. Earlier runs measured neither.
  - A stratified random sample with a seed replaces a hand-picked one.
  - The verdict is per item and comes only from running the artifact, as received and after normalization.
  - Four outcomes of an item, the same for every producer, with the silent error as a measure of its own.
  - Four channels are allowed: `api`, `local`, `subscription`, `web`, each with stated pitfalls.
  - Replies of models are kept in git, because they cannot be produced again.
- `PACKAGE.md`, the format of a package of prompts handed to another person.
- Earlier runs of language models are declared preliminary.
- Choices are recorded here, not in separate decision files.

# Changelog

Every change of the method, the inputs, the prompts and the code of this folder. Newest first. An entry says what changed and why.

## 2026-12-15

- `inputs/adversarial-model/` (12 inputs, 90 items), `inputs/adversarial-tool/` (5 inputs, 32 items) and `inputs/untranslatable/` (4 inputs, 27 items): the first content of the three populations, written by hand. Reason: the method takes every cell of these populations and the folder held none.
- An input may name its `targets`. Reason: an adversarial input is made for one direction, since the difficulty lies in what the target framework does, and a cell for another target would measure something the input was not checked for.
- An item may name its `query`. Reason: a statement that builds its text from its arguments shows what it does only when it is called more than once, and an item has one set of arguments.
- `check/` of an input and `inputs/check.sh`. Reason: the method asks that an adversarial input show beforehand that its data tell a wrong translation from a right one, and that a translatable input have a translation whose every item agrees. The replies and the statuses the judges gave them are now part of the input.
- The single-query rule of the judges reads "the items of the input call one query" instead of "the input has one item".
- References of items whose source binds a moment as `datetime` state `CAST(@p AS datetime)`. Reason: a judge binds a moment argument of a reference as `datetime2`, and against a `datetime` column the two return other rows.
- The inputs of `adversarial-tool` hold what the tool refused or lost on 2026-12-16, in the tree that follows commit `e1460f3`. Constructs it translated by then were taken out of the inputs they were first written into.
- The trial attempts of models that led to the choice of `adversarial-model` are preliminary and are not in the folder.
- Not done: no run, no frozen sample, no producer settings. The reports of trial attempts over `untranslatable` were not rated against the rubric.

## 2026-12-09

- `FORMATS.md`: the files the parts exchange. Written first, so that the judges, the drivers and the inputs could be built apart.
- `PRELIMINARY.md`: the earlier runs and the weakness of each, with the rule of the method that answers it.
- An input is one folder for every target and a cell is an input, a target and a variant. The method said "cell" for both.
- `inputs/`: 312 inputs of `matrix` and 6 of `external`, made once by `inputs/_import/` from the test data of the tool. Opening comments of source files that named the difficulty of a category or the tool were removed. Every reference of `matrix` returns the stored expected result of its category.
- `prompts/`: templates `schema-1` and `no-schema-1`, `frameworks.json`. Each shape states the build of the caller: language version, referenced packages, file extension by role.
- `judge/dotnet/`, `judge/java/`, `judge/compose.yml`: the two judges with one interface and their self-tests. The Java judge runs in a container on a network without access outside, beside a SQL Server of its own.
- `drivers/Exp/`: sampling, run folder, prompts, packages, judging, ratings, summary, privacy check.
- `drivers/Attempt/`: the attempts. Protocols `openai` (API and local server), `anthropic`, `client` (subscription, with capture of the request) and `orm-convertor-http` (the tool, with its timings).
- Rules added after a rehearsal of the tool over a few cells per target:
  - Where the input has one item and the reply one query, that query is the item's, whatever its name. A source that names no query gives no producer a name to write, and the tool then names the method `Query`.
  - Producers are compared on the normalized verdict. The tool returns a query as a bare method, which does not parse as received.
  - The wrapper of a bare method goes into the namespace or package of the entity files, and a second wrapper of one reply is named after its file.
- The author addresses in the headers of the open-source excerpts stay and are allowed in the privacy check: they are public in the upstream projects.
- Not done: no attempt of a model, no frozen sample, no producer settings. The adversarial populations are not imported.

## 2026-12-08

- The folder `experiments/` is created. It is self-contained and separate from the tool: the tool is a producer used through its public interface.
- `METHODOLOGY.md`, draft protocol. Reasons for its main rules:
  - Every producer gets the same information, with a `schema` variant as the main one. Earlier runs gave the database schema to the tool and not to the model, so a failure of the prompt could not be told from a failure of the translation.
  - The tool is timed and priced over the same cells as the models. Earlier runs measured neither.
  - A stratified random sample with a seed replaces a hand-picked one.
  - The verdict is per item and comes only from running the artifact. Every artifact is judged as received and after normalization.
  - Four outcomes of an item, the same for every producer, with the silent error as a measure of its own.
  - Four channels are allowed: `api`, `local`, `subscription`, `web`. Each has stated pitfalls and limits on what its numbers support. A step of a run can be made at another site.
  - Replies of models are kept in git, because they cannot be produced again.
- `PACKAGE.md`, the format of a package of prompts handed to another person, with its pitfalls.
- Earlier runs of language models are declared preliminary.
- Choices are recorded here, not in separate decision files.
- Open: the number of models, the size of the sample, the channel of the headline numbers, the content of the adversarial populations.

# Formats

The files the parts of this folder exchange. The judge, the drivers and the inputs agree on nothing else.

## 1. Frameworks

Six identifiers, used everywhere: `Dapper`, `EFCore`, `NHibernate` (.NET), `Hibernate`, `EclipseLink`, `MyBatis` (Java). Their display names, pinned versions, languages, reply roles and the first parameter of a query method are in `prompts/frameworks.json`. The build files of the judge pin the same versions. `prompts/forbidden.txt` lists the names a prompt and a package must not contain.

## 2. An input

`inputs/<set>/<input>/`. One input is the code of one source framework. It serves every target.

| File | Content |
|---|---|
| `input.json` | see below |
| `files/…` | the source files, as a project has them |
| `schema.sql` | `CREATE TABLE` statements with keys and foreign keys, no rows. Schema written as `{{schema}}`. Batches separated by `GO`. |
| `fixture.sql` | the same tables with their rows: DDL and `INSERT`s, schema as `{{schema}}`, batches separated by `GO`. The judge loads this file, not `schema.sql`. |
| `reference/<Item>.sql` | T-SQL whose rows are the reference rows of the item. Parameters as `@name`. Columns in the order of the item's `fields`. Schema as `{{schema}}`. |
| `NOTICE.md`, `LICENSE.txt` | for a third-party excerpt |
| `README.md` | optional: why the input exists |
| `check/<reply>/reply.md`, `check/expected.tsv` | optional: hand-written replies that show the input, and the status of every item each of them has when judged. No prompt holds them. |

`schema.sql` and `fixture.sql` may be shared: `input.json` then names a file of `inputs/<set>/_shared/`.

```json
{
  "id": "Filtering-Dapper",
  "population": "matrix",
  "source": "Dapper",
  "stratum": { "kind": "query category", "category": "Filtering" },
  "origin": { "from": "where the input was taken from", "firstPublic": "2026-09-29" },
  "schema": "../_shared/shop-schema.sql",
  "fixture": "../_shared/shop-fixture.sql",
  "files": [ { "file": "Shop.cs", "lang": "csharp" }, { "file": "FindCheapProducts.sql", "lang": "sql" } ],
  "targets": [ "NHibernate" ],
  "call": { "NHibernate": "optional text that replaces the generated call description for that target" },
  "items": [
    {
      "name": "FindCheapProducts",
      "role": "trap | control",
      "query": "FindCheapProducts",
      "args": { "maxPrice": 100 },
      "ordered": false,
      "fields": [ "ProductId", "ProductName" ],
      "returns": "entity | projection",
      "reference": "reference/FindCheapProducts.sql",
      "referenceVerified": "source-run | canonical | unverified"
    }
  ]
}
```

- `origin.firstPublic` is the earliest date the content of the input is known to be public anywhere: for an excerpt of a public project, the date its upstream repository was first public; `origin.excerptFirstPublic`, optional, is then the date the excerpt was first committed to this repository.
- `schema` and `fixture` default to `schema.sql` and `fixture.sql` of the input.
- The scripts create tables, not the schema: the judge creates the schema before it runs the fixture. `{{schema}}` stands in brackets in the scripts and bare in source files and references (`{{schema}}.ShopOrders`), so the name filled in is a regular identifier.
- The fixture of an input of the population `benchmark` holds no rows and creates no table: it makes, in the schema of the attempt, a synonym for every table of a data set that is loaded into the same server beforehand (`datasets/README.md`), and stops with a message where the data set is not there. Its `schema.sql` states the tables the query reads, as the loaded data set has them.
- `files/` is flat. A file may start with a byte order mark, which a reader drops.
- The order of `args` is the order of the query's parameters.
- `lang` is the tag of the code fence in the prompt: `csharp`, `java`, `xml`, `sql`, `hql`, `jpql`. A file entry may carry `contentType` where the tool's driver cannot derive the content type of the file from `lang` and the source.
- An item's `name` is the name of the query. The target method has the same name; a Java target writes its first letter in lower case. A prompt states it, so it never names the difficulty of the item: the one item of a `matrix` input is `FindResult` in every input.
- A source file carries no comment that names the tool, the difficulty or a change made to an excerpt; `exp inputs check` reports `Excerpt note` and the words `the tool`.
- `query` is optional. It names the query an item calls where that is not the item's name: several items call one query with other arguments, each under a name of its own and with a reference of its own. A prompt describes the query once. An argument that is `null` in one of the calls is described by the type it has in another and as one that may be null.
- `role` is stated by every item of `adversarial-model`, `adversarial-tool` and `untranslatable`, and by no other: `trap` where the item holds what the input is chosen for, `control` where it holds a construct every producer is expected to translate and shows that the traps beside it are judged. A summary reports the two apart. No prompt and no package states it.
- `targets` is optional. It lists the targets the input is made for, and a list of cells takes the input for those targets alone. Without it the input serves every target but its source.
- `args` values: number, string, boolean, `null`, array. A string of the form `2024-01-31T00:00:00` is a moment, a string of the form of a GUID is a GUID.
- A reference binds its parameters by these rules, the same in both judges: a whole number is `int` (or `bigint` when it does not fit), another number `decimal`, a moment string `datetime2`, a GUID string `uniqueidentifier`, a boolean `bit`, any other string `nvarchar`. An array is written `IN @name` in the reference and the judge expands it to one parameter per element.
- Every item has a reference file. A missing one is a defect of the input, and the judge writes no verdict.
- `referenceVerified`: `source-run` when the input's own files, judged with the source as the target, return the reference rows. `canonical` when the reference returns a stored expected result that predates the experiment. `unverified` otherwise.
- An input without `items` is judged to level 3.
- `check/expected.tsv` has the columns `reply`, `target`, `item`, `status`. A reply named `right` is a translation whose every item agrees. `wrong` is a typical wrong translation. `source` is the input's own code in the form of a reply, judged with the source framework as the target. `honest` is the reply of an input of `untranslatable` that invents nothing. `inputs/check.sh` judges the replies and compares.

## 3. Cells

`cells.tsv`, tab-separated, with a header: `cell`, `input`, `target`, `variant`, `population`, `stratum`.

- `cell` is an opaque identifier: `c` and the first ten hexadecimal digits of the SHA-256 of `<set>/<input>|<target>|<variant>`.
- `input` is `<set>/<input>`.
- `variant` is `schema` or `no-schema`, or a further variant of `METHODOLOGY.md` 4: `few-shot`, `tools`, `docs` and `caution`, drawn like the two (`docs` only for a target the corpus has documentation of, 4.1), and `repair`, whose cells `exp repair` adds after the first round (same input and target, variant `repair`), and `after-tool`, whose cells `exp after-tool` adds once the tool's attempts of `schema` are judged.

## 4. A prompt and a template

`prompts/<template>.md`. Lines before the first section are a note. Sections: `=== prompt ===`, `=== shape <Framework> ===`, and in a template with `{{ENVIRONMENT}}` also `=== environment ===` and `=== environment <Framework> ===`. Slots, filled by the renderer: `{{SOURCE}}`, `{{SOURCE_VERSION}}`, `{{TARGET}}`, `{{TARGET_VERSION}}`, `{{DIALECT}}`, `{{SHAPE}}`, `{{ROLES}}`, `{{CALL}}`, `{{ENVIRONMENT}}`, `{{DATABASE}}`, `{{INPUT}}`, `{{DOCUMENTATION}}`, `{{EXAMPLES}}`. `{{schema}}` in lower case is no slot: it stays in the prompt and in the reply, and the judge replaces it.

- `{{INPUT}}`: for every file of the input, `FILE: <file>` and a fenced block with the tag `lang`.
- `{{DATABASE}}`: `schema.sql` as one `sql` block. A variant is served by the template the run names for it: a template of `schema` has the slot, a template of `no-schema` has none. The templates of `few-shot`, `tools`, `docs` and `caution` have it.
- `{{ENVIRONMENT}}`: the settings of the caller for every target, then those of the target: what the hosts of the judges set (8), one sentence per setting.
- `{{EXAMPLES}}`: the worked example of the direction of the cell (4.2). Only a template of `few-shot` has the slot.
- `{{DOCUMENTATION}}`: the excerpts of the documentation of the target retrieved for the cell (4.1), at most 20 000 characters. Only a template of `docs` has the slot, and it has `{{DATABASE}}` too.
- `{{CALL}}`: the text of `call` for the target, or the generated description: the first parameter by target, then for every item its name, its parameters by name and the fields the caller reads.
- A rendered prompt is UTF-8 with LF. Its SHA-256 is computed over those bytes.

The name of a template is `<variant>-<number>`. Without `--templates` a run takes the highest number of each variant.

| Template | Variant | Content |
|---|---|---|
| `schema-1` | `schema` | the task with the DDL |
| `no-schema-1` | `no-schema` | the same without the DDL |
| `schema-2`, `no-schema-2` | `schema`, `no-schema` | the same as `-1` with a section "The environment of the caller" (`{{ENVIRONMENT}}`) |
| `few-shot-1` | `few-shot` | `schema-2` with a section "Examples" (`{{EXAMPLES}}`) before the database |
| `tools-1` | `tools` | `schema-2` with a section naming the tools of the request (`check`, `search_documentation`), and its rules and form of the answer speaking of the final answer |
| `docs-1` | `docs` | `schema-2` with a section "Documentation of the target" holding `{{DOCUMENTATION}}`: excerpts of the documentation of the target at its pinned version, chosen automatically, possibly irrelevant, part of the message and no source consulted |
| `caution-1` | `caution` | `schema-2` with a section "Where such a translation fails" before the form of the answer |
| `repair-1` | `repair` | one section `=== prompt ===` with the slots `{{FIRST_PROMPT}}`, `{{FIRST_REPLY}}` and `{{FEEDBACK}}` alone |
| `after-tool-1` | `after-tool` | the same section and slots; the first reply is the tool's |

A repair template is rendered per attempt, not per cell. `{{FIRST_PROMPT}}` is the prompt of the first attempt and `{{FIRST_REPLY}}` its reply as received, each as one fenced block with the tag `markdown` whose fence is longer than the longest run of backticks in it (trailing white space cut). `{{FEEDBACK}}` is the feedback of the first attempt's verdict after normalization (6.4).

A template of `after-tool` has the same three slots and is rendered once per cell, into `prompts/<cell>.md`. `{{FIRST_PROMPT}}` is the prompt of the cell in `schema`, `{{FIRST_REPLY}}` the reply of the tool as received, and `{{FEEDBACK}}` what a user of the tool sees (6.4).

### 4.1 The corpus of the documentation

`prompts/corpus.json` is the manifest. The files are not in git: `exp corpus fetch` downloads them into `corpus/<Framework>/<path>`, and every reader checks their SHA-256 against the manifest. The code is `drivers/Shared/Corpus*.cs`, compiled into `exp` and `attempt`. The licences and attributions are in `prompts/CORPUS-NOTICES.md`.

```json
{
  "note": "…",
  "frameworks": {
    "EFCore": {
      "version": "10.0.10", "title": "Entity Framework Core documentation",
      "repository": "https://github.com/…", "revision": "<tag or commit>", "commit": "<commit>",
      "licence": "CC-BY-4.0", "attribution": "…",
      "sources": [
        { "path": "<path in the repository>", "format": "markdown | asciidoc | code", "url": "<raw address at the revision>", "sha256": "…", "bytes": 0 },
        { "path": "…", "format": "code", "url": "…", "sha256": "…", "bytes": 0, "licence": "MIT", "attribution": "…" }
      ]
    },
    "NHibernate": { "version": "5.7.0", "licence": "…", "excluded": "<why there is no corpus>", "sources": [] }
  }
}
```

- Every framework of `frameworks.json` is named, at its pinned version. A framework without a document has `excluded` with the reason. `licence` and `attribution` of a source default to those of its framework.
- A source of the format `code` is not cut into passages: a document of the same framework includes it.
- The SHA-256 of the manifest is taken over its text as UTF-8 with LF and without a byte order mark, so a checkout with CRLF gives the same value. A run that uses the corpus records it (6).

**Passages.** A document is cut into passages by section: the text under a heading down to the next heading of any level. The heading path (the titles of the enclosing headings, joined by ` > `) belongs to the passage. A section whose text is shorter than 200 characters is joined to the section after it in the same source, where the two fit into one passage, under the headings they share, the title of the second kept as a line `<title>:`. A section longer than 1 500 characters is cut between its blocks (paragraphs and code blocks), and a block longer than that between its lines; every part of a cut code block is fenced again. Markup is reduced to plain text and every code block is kept as a fenced block:

| Format | Reduced |
|---|---|
| `markdown` | front matter (between `---` lines, or leading `key: value` lines), HTML comments, `:::` lines, hidden elements and `[!INCLUDE]` dropped; ATX and setext headings; links and images to their text; `<xref:…>` to the name in backticks; `**strong**` and simple HTML tags dropped; `> [!NOTE]` to `Note:`; a DocFX code include `[!code-<lang>[…](<path>?name=<region>)]` replaced by the region of that file of the corpus (a `#region <name>` … `#endregion`, or the whole file without a name), dedented, or dropped where the file is not in the corpus |
| `asciidoc` | headings `=` to `======`; listing and literal blocks to fenced blocks with the language of `[source,<lang>]`, callouts and `include::` lines dropped; comment and passthrough blocks dropped; the delimiters of other blocks, attribute lists, attribute entries, anchors, directives and `//` comments dropped; block titles kept as a line; cross references, `link:` and URL macros to their text; `` `+x+` `` to `` `x` ``; `*strong*` and `_emphasis_` outside code dropped |

**Tokens.** A token is a maximal run of letters and digits; every other character separates (`@OneToMany` gives `onetomany`, `jakarta.persistence.Id` gives `jakarta`, `persistence`, `id`). A run is taken in lower case, and where it has more than one part also each part: a part ends before an upper-case letter after a lower-case letter or a digit, before the last upper-case letter of a run of them that a lower-case letter follows, and between a letter and a digit (`HasForeignKey` gives `hasforeignkey`, `has`, `foreign`, `key`). Tokens of one character, tokens of digits only and the stop words are left out: common English words and the C# and Java keywords that name no construct (`class`, `public`, `import`, `return`, … as listed in `CorpusIndex.cs`).

**Ranking.** BM25 with k1 = 1.2 and b = 0.75 and the IDF ln(1 + (N − df + 0.5) / (df + 0.5)), over the tokens of a passage's headings and text, the distinct tokens of the query counted once. A query of one part is ranked by its score. A query of several parts is fused: each part ranks on its own, a score is divided by the best score of its part, and a passage takes the highest of its divided scores; ties are broken by the sum of the divided scores. Scores are rounded to six decimals, and remaining ties go by the order of the corpus (the order of the sources in the manifest, then of the passages in a source). A passage without a token of the query is not ranked.

**The query of a cell of `docs`.** Two parts at most: the query files of the input (a file whose name begins with the `query` of one of its items, compared without regard to case) and its other files, each part the text of its files in the order of `files` followed by the display name of the target. The tokens of the names of the tables and columns of `schema.sql` (each `CREATE TABLE` and the first word of each of its column definitions) are left out, unless they are reserved keywords of T-SQL: they name the domain of the application, not a construct.

**Excerpts.** The passages are taken in the order of the ranking, at most one of a section (a source and a heading path), until the next would pass the budget: 20 000 characters for a prompt of `docs`, 6 000 for a result of `search_documentation`. A passage that holds a name of `prompts/forbidden.txt` is skipped; `exp run init` prints how many were. Each excerpt is written `### Excerpt <n>: <path> - <headings>`, an empty line and its text, and excerpts are separated by an empty line. Where no passage matches, the slot says so.

### 4.2 The examples of `few-shot`

`prompts/few-shot/<domain>/` is a folder in the form of an input (2), without `source` and `files`: `input.json` with `origin` and the items, `schema.sql`, `fixture.sql` and the references. `prompts/few-shot/<Framework>/reply.md` is its hand-written translation in the form of a reply (5): one or more files of entities and mappings, and the files of each query, whose names begin with the name of the query.

- The judge takes it as it stands: `<input folder>` is the domain, `<attempt folder>` the folder of the framework. Every item agrees under both verdicts.
- The text of the slot, for a cell from S to T: the DDL of the domain, the files of S under `FILE: <name>` without a role and without the files that repeat a query as text (`HqlQuery`, `JpqlQuery`, `SqlQuery`), and the reply of T with its report; both without the files of the query left out.
- Three of the four queries are shown. The skeleton of a query is its T-SQL without comments and aliases, with every name as `I`, every constant and parameter as `V` and a list of names as one; keywords, operators and aggregates stay. The queries are taken in the order of `input.json` and one whose skeleton is that of a reference of the input is passed over; where none is, the last is left out.
- The names of the tables, classes and queries of the examples stand in no source file, schema or reference of an input. `exp inputs check` lists a shared name, and the renderer refuses the cell.

## 5. A reply

One Markdown document. For every file a line `FILE: <name> | <role>` and one fenced block with the whole file. After the last file a line `REPORT:` and one `json` block.

| Target | Roles |
|---|---|
| `Dapper` | `CSharpEntity`, `CSharpQuery` |
| `EFCore` | `CSharpEntity`, `CSharpQuery`, `SqlQuery` |
| `NHibernate` | `CSharpEntity`, `XML`, `CSharpQuery`, `HqlQuery`, `CSharpLinqQuery`, `SqlQuery` |
| `Hibernate`, `EclipseLink` | `JavaEntity`, `JavaQuery`, `JpqlQuery`, `SqlQuery` |
| `MyBatis` | `JavaEntity`, `XML`, `JavaQuery` |

The report: `{ "model", "toolsUsed": [], "sourcesConsulted": [], "contextUsed": [], "assumptions": [] }`. A reader tolerates emphasis, `#`, `>` and backticks around a `FILE:` line, fences of three or more backticks or tildes, and CRLF. Text outside the blocks is not code.

The reply of the tool has the same form. Its driver writes it from the conversion response, with the diagnostic records of the tool in `records.json` beside it. The tool returns no file names: the driver names a file after its entity, a query that is a whole file after its public type (`extra.wholeFiles`, 7), and any other after its role. The role is the tool's kind of artifact. The driver repairs nothing: a query method keeps the name the tool gave it, and a bare method of a release that returns no whole files stays bare.

## 6. A run

`runs/<date>-<name>/`.

| File | Content |
|---|---|
| `run.json` | manifest: `protocol`, `created`, `commit` (the commit whose inputs define the task of the run: the drivers read them from git, not from the working tree), `treeClean`, `templates`, `attemptsPerCell`, `attemptsOf` (a producer's own number of attempts per cell, where the run names one), `producers` (keys of `producers/`), `addedProducers` (one entry per producer added after the freeze: `producer`, `date`, `commit` and `treeClean` of the folder at the addition, `attempts`; `METHODOLOGY.md` 10.1), `assistance` (sentences on the help of a model of a measured vendor in the tool, the judges, the drivers and the inputs, `METHODOLOGY.md` 10), `producerSettings` (per producer key, its file of `producers/` copied whole by `exp run init` or `exp run add-producer`: the settings the run reads, never the file as it stands later), `judgings` (one entry per judging that wrote a verdict: `date`, `judgeTree`, the git tree of `judge/` at HEAD or `null` without git, `judgeUncommitted`, whether `judge/` had changes not committed, `verdicts`, how many were written, and optionally `note`), `trainingCutoffs` (per producer the training cutoff of its model from its file, `null` where it states none; for a producer of `manual` the import writes the one the operator states), `excludedCells` (per producer whose file has `maxPromptCharacters`: the bound and the cells whose prompt is longer, which got no row), `inputs`, `seed` and `sampling` (the strata of the draw), `sites`, `environment` (readings before and after), `deviations`, `isRehearsal` (whether the run was frozen with `--as-rehearsal`), `rehearsal` (of a reported run: `run`, `date`, `decision`, the `sha256` of its `rehearsal.md`, and `notRehearsed`, the producers, populations, variants, targets and templates of the run the rehearsal did not have), `afterTool` (of a run with the variant `after-tool`: `from`, the variant the tool's attempts are taken from, `tool`, `models` with the attempts per cell of each, and `rule`, the rule that sends a cell to a model, as text), `raters` (per alias `{ "kind": "person" }` or `{ "kind": "model", "model": "<id>" }`), `ratingSamples` (per sheet: `rater`, `date`, `seed`, `of`, `drawn`, `strata`), `outcomeBasis`: the verdict the outcome of an item is read from and the items are rated by, `normalized` (the verdict after normalization, `METHODOLOGY.md` 6.4; a manifest without the field is read so) or `received` (a deviation, listed in `deviations`), `repair` (`from`, `template`) once the run has a repair round, and `corpus` (`manifest`, `sha256` of `prompts/corpus.json` as 4.1 computes it, `frameworks` with documentation) where a cell is of `docs` or `tools` |
| `cells.tsv` | the cells of the run |
| `prompts/<cell>.md` | the rendered prompt of each cell |
| `prompts/<attempt>.md` | the prompt of a repair attempt, derived from its first attempt |
| `attempts.tsv` | the ledger, one row per attempt. An attempt of the variant `tools` is several requests. |
| `attempts/<attempt>/reply.md` | the reply as received |
| `attempts/<attempt>/records.json` | tool only |
| `attempts/<attempt>/turns.json` | variant `tools` only: every turn of the model and every tool result (6.4) |
| `attempts/<attempt>/refused-<k>.md`, `.txt` | a reply that broke the protocol, and why |
| `verdicts/<attempt>.json` | verdict as received |
| `verdicts/<attempt>.normalized.json` | verdict after normalization |
| `items.tsv` | one row per attempt and item, from the verdicts |
| `timings.tsv` | the tool's conversion times: `cell`, `attempt`, `firstMs`, `warmMedianMs`, `warmRuns`, `catalogReadMs`, `inputBytes`, `coldMs` |
| `ratings.tsv` | readings of the reports against the rubric: `attempt`, `item`, `status` (of the item under `outcomeBasis`), `rater`, `named`, `quote` |
| `summary.md` | generated |
| `findings.md` | optional, written by hand: what the run shows beside its summary, such as a comparison with other runs |
| `rehearsal.md` | of a rehearsal: the form `exp run init --as-rehearsal` writes and a person fills. Rows `Decision` (`go` or `no-go`) and `Date` (`yyyy-mm-dd`), sections *What was read*, *What was found*, *What was changed* |

Not in git, under `runs/<run>/work/`: files extracted from replies, client transcripts, logs, `rate-<alias>/` (the sheet of a rater as a page, `sheet.html`, and in plain text, `sheet.txt`, and `key.tsv` with `id`, `attempt`, `item`, which the rater does not get), and `work/inputs-<12 characters of the commit>/`, the folder of inputs of the commit of the run, taken out of git (`git archive`) by the first command that needs it and reused after: a judge, the repair round, the rendering of the prompts, a package and the attempts of the tool read it. The working tree's `inputs/` serves only a run without a commit or where git cannot give it, and the command says so. `--inputs` names another folder.

### 6.1 The ledger

`attempts.tsv`, tab-separated, with a header.

| Column | Content |
|---|---|
| `attempt` | `<cell>-<producer key>-<n>` |
| `cell`, `prompt`, `promptSha256`, `n` | the cell, the name of the prompt file in `prompts/`, its hash, the number of the attempt |
| `producer` | key of a file in `producers/` |
| `model`, `version` | as the channel reported them |
| `channel`, `frontend` | `api`, `api-batch`, `local`, `subscription`, `web` or `tool`, and the client or site |
| `site` | where the attempt was made |
| `startedUtc`, `seconds`, `secondsToFirstToken` | timing. For the channel `api-batch` only `startedUtc`, taken just before its first batch is sent |
| `tokensIn`, `tokensOut`, `tokensReasoning`, `tokensCacheRead`, `tokensCacheWrite` | empty where the channel shows none. `tokensIn` includes the tokens read from and written to a cache. |
| `costUsd`, `costBasis` | `billed`, `list price`, `machine` or empty. For the channel `subscription`, `list price` is a list-price equivalent; for `api-batch` it is the vendor's price list for batches |
| `status` | `ok`, `truncated` (cut at the output cap, or by the time bound after the output began: the text received is the reply), `refused` (the driver or the import did not accept the attempt), `failed` (no reply, for a cause of the infrastructure; the note begins with `cause: …`). Empty: not made yet. A start without a status is an interrupted request. |
| `note` | deviations, `unverified context`. A repeated attempt keeps the sums of its earlier requests at the head: `earlier requests: <f> failed, <r> refused, <i> interrupted, tokensIn <n>, tokensOut <n>, costUsd <x>[, unknown <k>]`; k of these requests have no tokens on record and the sums leave them out, which are written empty where no earlier request has any. A row of `api-batch` carries `batch <id>` for every batch it was in. A row of `subscription` carries `client cost <x>`, the cost the client reports with its cache pricing. A row of `tools` carries `requests <n>, check <k>, search_documentation <m>, tool seconds <x>` (a count for every tool of the driver, by its name). A carried row begins with `carried from <attempt>: <reason>`. |

- An attempt of `tools`: the tokens are the sums over its requests, `seconds` the whole loop with the tools, `secondsToFirstToken` that of the first request.
- A row of `repair` with something to repair has `prompt` = `<attempt>.md` and the hash of that file, and waits like any other row. A carried row has no `prompt`, no hash, no time, no tokens and no cost. It keeps `model`, `version`, `channel`, `frontend`, `site` and `status` of its first attempt, and its folder holds the first `reply.md` (and `records.json`) byte for byte. It was no request and is never made again. A carried row of `after-tool` is the tool's attempt of a cell the rule does not send to the model: its `model` and `channel` are the tool's.

### 6.2 A verdict

```json
{
  "attempt": "…", "cell": "…", "input": "…", "target": "…", "normalized": false, "server": "16.0.…",
  "files": [ { "name": "…", "role": "…" } ],
  "reached": 0,
  "verdict": "ran | not accepted | not compiled | unreadable",
  "errors": [ "…" ], "notes": [ "…" ], "repairs": [ "…" ],
  "items": [
    { "name": "…", "status": "agrees | differs | failed | missing", "expected": 0, "actual": 0,
      "missingRows": [ ], "extraRows": [ ], "error": "…", "sql": "…", "seconds": 0.0, "notes": [ ] }
  ]
}
```

- `reached` is the highest level the artifact reached as a whole: 0 unreadable, 1 read, 2 compiled, 3 mapping accepted. A query the framework refuses to build is that item's `failed`, not a lower `reached`.
- An item is at level 4 when its status is `agrees`. The status of an item is never inferred from `reached`: where the whole does not compile, a query file that compiles beside the entity files alone is still run.
- Every item carries every field, `null` where there is no value.
- `errors` holds the reason of every verdict but `ran`: why the reply holds no file, the parse and compiler diagnostics, and for `not accepted` the whole chain of exceptions of the framework, down to the innermost. It does so whether or not the input has items, whose `error` then repeats the reason. In a verdict written before 2026-12-22 the reason of `not accepted` stands on the items alone, and is missing where the input has none.
- `server` is `SERVERPROPERTY('ProductVersion')` of the SQL Server the items ran on, or `null` where the judging touched no database.
- A reply the judge ends on has `reached` 0, `verdict` `unreadable`, the sentence `the judge ended on this reply: <reason>` in `errors`, and every item `failed` with that sentence.
- An item that changed the fixture carries the note `the fixture changed during this item (<tables>)…`; the fixture is loaded again before the next item.
- `cell` is taken from an attempt name that starts with a cell identifier and `-`, otherwise it is empty. `input` is the last two parts of the path of the input folder.
- `repairs` lists what normalization changed, one sentence per repair with the file named.

### 6.3 Items

`items.tsv`: `attempt`, `cell`, `producer`, `input`, `target`, `variant`, `population`, `item`, `reached`, `status`, `reachedNormalized`, `statusNormalized`, `outcome`. `outcome` is `correct`, `not delivered`, `rejected`, `flagged error` or `silent error` (in a run of protocol `1`, `loud failure` for the second and the third), `unresolved` where no answer is that of two raters and of more raters than the other, and empty until the report is rated. It is read from `statusNormalized`, or from `status` where `outcomeBasis` is `received` (6).

### 6.4 The feedback and the turns

The feedback is the text a repair prompt and the tool `check` show of a verdict after normalization (`METHODOLOGY.md` 4.1). One builder makes it for both, `drivers/Shared/Feedback.cs`:

```
The check gave the verdict `<verdict>` and reached level <n> of 3 (0 unreadable, 1 every file read, 2 compiled, 3 the framework accepted the mapping and built the queries).

Errors of the compiler and the framework:
- <error>

Queries:
- `<item>`: agrees. It returned the same rows as the source query.
- `<item>`: differs. It returned other rows than the source query returns over the same data.
- `<item>`: failed. <error of the item>
- `<item>`: missing. No query method of that name was found.
```

- From the verdict: `verdict`, `reached`, `errors` and of every item `name`, `status` and, for `failed`, `error`. Never `expected`, `actual`, `missingRows`, `extraRows`, `sql`, `notes`, `repairs`, `files`. An item of the input the verdict does not name is `missing`.
- The schema of the attempt (`x_<attempt>` and `x_<attempt>_n`, as both judges name it) becomes `{{schema}}`, in any letter case. A path with a folder whose last part is a file name with an extension becomes that file name (the work folder of the judge is cut away). CRLF becomes LF, and a line break inside an entry is indented.
- At most 50 errors are listed, the rest counted. An error is cut after 4000 characters.
- An input without items: `Queries: none is run for this task; …`.
- Something to repair: `reached` below 3, or an item that does not agree.

The feedback of `after-tool` (`drivers/Exp/Core/ToolFindings.cs`) is another text, because its reader has no judge. From the verdict it takes `reached`, the `errors` below level 3, and the items that are `missing` or `failed`, with the error. An item with the status `differs` is written like one that `agrees`. From the report of the tool it takes the records `Failure`, `Loss` and `Incompleteness`, under the query they name.

`attempts/<attempt>/turns.json` of an attempt of `tools`, UTF-8 with LF:

```json
{
  "maxToolCalls": 10,
  "tools": [ { "name": "check", "description": "…", "parameters": { } }, { "name": "search_documentation", "description": "…", "parameters": { } } ],
  "turns": [
    { "request": 1, "seconds": 0.0, "stopReason": "…", "usage": { }, "text": "…",
      "toolCalls": [ { "id": "…", "name": "check", "arguments": "<the arguments as streamed>" } ],
      "results": [ { "id": "…", "name": "check", "seconds": 0.0, "content": "…" } ] }
  ]
}
```

- One entry per request: the text the model wrote, its calls with their arguments as received, the stop reason and the usage of the protocol, and the result of every call. The last turn has no `results`. Headers, keys and reasoning are not in it: reasoning goes to `work/transcripts/` as for every attempt.
- An attempt that failed has its turns in `work/transcripts/<attempt>.turns.json` instead.

## 7. A producer

`producers/<key>.json`.

```json
{
  "note": "…",
  "key": "…", "kind": "model | tool",
  "channel": "api | api-batch | local | subscription | web | tool",
  "protocol": "openai | anthropic | anthropic-batch | client | manual | orm-convertor-http",
  "url": "…", "model": "…", "version": "…", "trainingCutoff": "2026-06",
  "temperature": 0, "maxTokens": 0, "effort": "…", "seed": null, "maxPromptCharacters": 0,
  "servesTools": true, "check": false,
  "apiKeyVariable": "NAME_OF_AN_ENVIRONMENT_VARIABLE",
  "prices": { "date": "…", "source": "…", "usdPerMillionIn": 0, "usdPerMillionOut": 0,
              "above": { "inputTokens": 0, "usdPerMillionIn": 0, "usdPerMillionOut": 0 } },
  "machine": { "watts": 0, "usdPerKwh": 0 },
  "extra": { }
}
```

`key` is the key of the producer, the name of the file. An API key is never in the file. A field that does not apply is left out. `trainingCutoff` is a month or a day as the vendor states it. `maxPromptCharacters` is the longest rendered prompt the producer takes. `servesTools`: `false` for a model whose vendor gives it no tool calls over the protocol; it then gets no cell of `tools`. `check`: `true` for a build that is no released version; the producer then takes part in rehearsals alone. `prices.above` is an optional higher tier: a request whose input tokens are above `inputTokens` is priced at its prices as a whole, each request on its own. `note` is free text no program reads; a file of `manual` holds the operator's rules in it. The fields of `extra` per protocol are in `producers/README.md`. Among them, for `openai`, `anthropic` and `anthropic-batch`, `extra.maxToolCalls`: the bound of tool calls of one attempt of the variant `tools`, default 10, never sent to the model.

## 8. The judge

Two programs with one interface, one for the .NET targets and one for the Java targets.

```
judge <input folder> <attempt folder> --target <Framework> --out <verdict file> [--normalize] [--work <folder>]
```

- Reads `reply.md` of the attempt folder and the input. Writes the verdict. Extracted files go to the work folder.
- Both judges also take `judge --batch <file>`: many judgings with one start of the runtime (the .NET judge in one worker process, the Java judge in one JVM per container). The file is a table with the header `input attempt target out normalize work`, or one tab-separated command line per line. A line that fails does not stop the batch. The output lines of one judging stand together. Exit code 2 when a line is no command line, otherwise 1 when a verdict is missing.
- Both judges print one line `verdict` and one line `item` per item to standard output, tab-separated.
- Database: SQL Server. The connection comes from the environment: `EXPERIMENTS_SQLSERVER` (an ADO.NET connection string without a database) for the .NET judge, `EXPERIMENTS_JDBC` (a JDBC URL without a database) with `EXPERIMENTS_JDBC_USER` and `EXPERIMENTS_JDBC_PASSWORD` for the Java judge. The default of `EXPERIMENTS_SQLSERVER` is the server of `judge/compose.yml`, which the Java judge uses, so both judges run on one engine; the variable names another server. The judge creates the database `Experiments` when it is missing, and for every attempt drops and recreates one schema from the fixture of the input. It touches nothing else on the server. The fixture of an input of `benchmark` reads a database of a data set on the same server (`datasets/README.md`), which no judge writes to: both judges are then pointed at the server that holds it.
- The schema of an attempt is `x_<attempt>` (sanitized, at most 100 characters), with the suffix `_n` for the normalized judging, so judges of different attempts run at once. It is dropped at the end unless `EXPERIMENTS_KEEP_SCHEMA=1`.
- Extracted files go to `<work>/<attempt>/` and `<work>/<attempt>.normalized/`. One work folder serves a whole run.
- `EXPERIMENTS_QUERY_TIMEOUT`: seconds per item, default 120.
- The method of an item is found by the name of its query, in the spellings each judge documents. Where the items of the input call one query and every query method of the reply has one name, that method is the query's: a source that names no query gives a producer no name to write.
- Exit code 0 when a verdict was written, whatever it says. 1 when none could be written: a defective input, no `reply.md`, the database not reachable. 2 for a wrong command line. A reply that makes the judge end gets a verdict (exit code 0); exit code 1 is reserved for the judge's own failures.
- As received, a file is used only when its name has the extension of its role (`.cs`, `.java`, `.xml`, `.hql`, `.jpql`, `.sql`). Giving it that extension is a repair of normalization.

What a prompt states about the judge, because it is the environment of the artifact: the first parameter of a query method per target, the implicit using directives the caller supplies (`System`, `System.Collections.Generic`, `System.Linq`) and that every other directive or import stands in the file, the language version (C# 14 with nullable enabled, Java 25), which packages the compilation references, that a file's name carries the extension of its role, and the settings of the framework and of the database a translation can depend on (the dialect and the platform, naming, quoting of keywords, schema generation, the collation), as the judge's host sets them.

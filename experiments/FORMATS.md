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

- `schema` and `fixture` default to `schema.sql` and `fixture.sql` of the input.
- The scripts create tables, not the schema: the judge creates the schema before it runs the fixture. `{{schema}}` stands in brackets in the scripts and bare in source files and references (`{{schema}}.ShopOrders`), so the name filled in is a regular identifier.
- `files/` is flat. A file may start with a byte order mark, which a reader drops.
- The order of `args` is the order of the query's parameters.
- `lang` is the tag of the code fence in the prompt: `csharp`, `java`, `xml`, `sql`, `hql`, `jpql`. A file entry may carry `contentType` where the tool's driver cannot derive the content type of the file from `lang` and the source.
- An item's `name` is the name of the query. The target method has the same name; a Java target writes its first letter in lower case.
- `query` is optional. It names the query an item calls where that is not the item's name: several items call one query with other arguments, each under a name of its own and with a reference of its own. A prompt describes the query once. An argument that is `null` in one of the calls is described by the type it has in another and as one that may be null.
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
- `variant` is `schema` or `no-schema`.

## 4. A prompt and a template

`prompts/<template>.md`. Lines before the first section are a note. Sections: `=== prompt ===` and `=== shape <Framework> ===`. Slots, filled by the renderer: `{{SOURCE}}`, `{{SOURCE_VERSION}}`, `{{TARGET}}`, `{{TARGET_VERSION}}`, `{{DIALECT}}`, `{{SHAPE}}`, `{{ROLES}}`, `{{CALL}}`, `{{DATABASE}}`, `{{INPUT}}`. `{{schema}}` in lower case is no slot: it stays in the prompt and in the reply, and the judge replaces it.

- `{{INPUT}}`: for every file of the input, `FILE: <file>` and a fenced block with the tag `lang`.
- `{{DATABASE}}`: `schema.sql` as one `sql` block. Only the variant `schema` has it.
- `{{CALL}}`: the text of `call` for the target, or the generated description: the first parameter by target, then for every item its name, its parameters by name and the fields the caller reads.
- A rendered prompt is UTF-8 with LF. Its SHA-256 is computed over those bytes.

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

The reply of the tool has the same form. Its driver writes it from the conversion response, with the diagnostic records of the tool in `records.json` beside it. The tool returns no file names: the driver names a file after its entity or its role. The role is the tool's kind of artifact. The driver repairs nothing: a query method keeps the name the tool gave it, and a bare method stays bare.

## 6. A run

`runs/<date>-<name>/`.

| File | Content |
|---|---|
| `run.json` | manifest: `protocol`, `created`, `commit`, `treeClean`, `templates`, `attemptsPerCell`, `producers` (keys of `producers/`), `inputs`, `sampling` with the `seed`, `sites`, `environment` (readings before and after), `deviations`, and `outcomeBasis` (`received` or `normalized`) |
| `cells.tsv` | the cells of the run |
| `prompts/<cell>.md` | the rendered prompt of each cell |
| `attempts.tsv` | the ledger, one row per request |
| `attempts/<attempt>/reply.md` | the reply as received |
| `attempts/<attempt>/records.json` | tool only |
| `attempts/<attempt>/refused-<k>.md`, `.txt` | a reply that broke the protocol, and why |
| `verdicts/<attempt>.json` | verdict as received |
| `verdicts/<attempt>.normalized.json` | verdict after normalization |
| `items.tsv` | one row per attempt and item, from the verdicts |
| `timings.tsv` | the tool's conversion times: `cell`, `attempt`, `firstMs`, `warmMedianMs`, `warmRuns`, `catalogReadMs`, `inputBytes`, `coldMs` |
| `ratings.tsv` | readings of the reports against the rubric: `attempt`, `item`, `status`, `rater`, `named`, `quote` |
| `summary.md` | generated |

Not in git, under `runs/<run>/work/`: files extracted from replies, client transcripts, logs.

### 6.1 The ledger

`attempts.tsv`, tab-separated, with a header.

| Column | Content |
|---|---|
| `attempt` | `<cell>-<producer key>-<n>` |
| `cell`, `prompt`, `promptSha256`, `n` | the cell, the name of the prompt file in `prompts/`, its hash, the number of the attempt |
| `producer` | key of a file in `producers/` |
| `model`, `version` | as the channel reported them |
| `channel`, `frontend` | `api`, `local`, `subscription`, `web` or `tool`, and the client or site |
| `site` | where the attempt was made |
| `startedUtc`, `seconds`, `secondsToFirstToken` | timing |
| `tokensIn`, `tokensOut`, `tokensReasoning`, `tokensCacheRead`, `tokensCacheWrite` | empty where the channel shows none. `tokensIn` includes the tokens read from and written to a cache. |
| `costUsd`, `costBasis` | `billed`, `list price`, `machine` or empty |
| `status` | `ok`, `truncated`, `refused` (the driver or the import did not accept the attempt), `failed` (the request failed). Empty: not made yet. A start without a status is an interrupted request. |
| `note` | deviations, `unverified context`. A repeated attempt keeps the sums of its earlier requests at the head: `earlier requests: … tokensIn, tokensOut, costUsd`. |

### 6.2 A verdict

```json
{
  "attempt": "…", "cell": "…", "input": "…", "target": "…", "normalized": false,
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
- `cell` is taken from an attempt name that starts with a cell identifier and `-`, otherwise it is empty. `input` is the last two parts of the path of the input folder.
- `repairs` lists what normalization changed, one sentence per repair with the file named.

### 6.3 Items

`items.tsv`: `attempt`, `cell`, `producer`, `input`, `target`, `variant`, `population`, `item`, `reached`, `status`, `reachedNormalized`, `statusNormalized`, `outcome`. `outcome` is `correct`, `loud failure`, `flagged error` or `silent error`, `unresolved` where two raters disagree, and empty until the report is rated.

## 7. A producer

`producers/<key>.json`.

```json
{
  "key": "…", "kind": "model | tool",
  "channel": "api | local | subscription | web | tool",
  "protocol": "openai | anthropic | client | manual | orm-convertor-http",
  "url": "…", "model": "…", "version": "…",
  "temperature": 0, "maxTokens": 0, "effort": "…", "seed": null,
  "apiKeyVariable": "NAME_OF_AN_ENVIRONMENT_VARIABLE",
  "prices": { "date": "…", "source": "…", "usdPerMillionIn": 0, "usdPerMillionOut": 0 },
  "machine": { "watts": 0, "usdPerKwh": 0 },
  "extra": { }
}
```

A key is never in the file. A field that does not apply is left out. The fields of `extra` per protocol are in `producers/README.md`.

## 8. The judge

Two programs with one interface, one for the .NET targets and one for the Java targets.

```
judge <input folder> <attempt folder> --target <Framework> --out <verdict file> [--normalize] [--work <folder>]
```

- Reads `reply.md` of the attempt folder and the input. Writes the verdict. Extracted files go to the work folder.
- The Java judge also takes `judge --batch <file>`: many judgings in one JVM. The file is a table with the header `input attempt target out normalize work`, or one tab-separated command line per line. A line that fails does not stop the batch.
- Both judges print one line `verdict` and one line `item` per item to standard output, tab-separated.
- Database: SQL Server. The connection comes from the environment: `EXPERIMENTS_SQLSERVER` (an ADO.NET connection string without a database) for the .NET judge, `EXPERIMENTS_JDBC` (a JDBC URL without a database) with `EXPERIMENTS_JDBC_USER` and `EXPERIMENTS_JDBC_PASSWORD` for the Java judge. The judge creates the database `Experiments` when it is missing, and for every attempt drops and recreates one schema from the fixture of the input. It touches nothing else on the server.
- The schema of an attempt is `x_<attempt>` (sanitized, at most 100 characters), with the suffix `_n` for the normalized judging, so judges of different attempts run at once. It is dropped at the end unless `EXPERIMENTS_KEEP_SCHEMA=1`.
- Extracted files go to `<work>/<attempt>/` and `<work>/<attempt>.normalized/`. One work folder serves a whole run.
- `EXPERIMENTS_QUERY_TIMEOUT`: seconds per item, default 120.
- The method of an item is found by the name of its query, in the spellings each judge documents. Where the items of the input call one query and every query method of the reply has one name, that method is the query's: a source that names no query gives a producer no name to write.
- Exit code 0 when a verdict was written, whatever it says. 1 when none could be written: a defective input, no `reply.md`, the database not reachable. 2 for a wrong command line.
- As received, a file is used only when its name has the extension of its role (`.cs`, `.java`, `.xml`, `.hql`, `.jpql`, `.sql`). Giving it that extension is a repair of normalization.

What a prompt states about the judge, because it is the environment of the artifact: the first parameter of a query method per target, the implicit using directives the caller supplies (`System`, `System.Collections.Generic`, `System.Linq`) and that every other directive or import stands in the file, the language version (C# 14 with nullable enabled, Java 25), which packages the compilation references, and that a file's name carries the extension of its role.

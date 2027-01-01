# The import

A console program that wrote the populations `matrix` and `external` of [`../`](../README.md) from the test data of the tool in this repository. It is provenance, not a part of a run.

- The frozen inputs are what it wrote on 2026-12-08 over commit `a2d23c02006a9274973b5dc833ac61c88e920a1d`, changed in place since: the items of `matrix` renamed, the notes of `external` moved to `NOTICE.md`, the items of `jpetstore-MyBatis` added ([`../README.md`](../README.md)). The program does not make those changes, so an import today would undo them: it is not run again.
- It reads the test data of the tool under `ORMConvertor/`. When that data changes, it may stop or write other inputs.
- An experiment uses the frozen files it wrote. Nothing in a run starts this program, and nothing else in `experiments/` reads `ORMConvertor/`.

## Commands

From the repository root. Needs the .NET 10 SDK and `git`. `--verify` needs a SQL Server.

```sh
# Import: deletes <output root>/matrix and <output root>/external, writes them again, then checks them.
dotnet run --project experiments/inputs/_import -- <repository root> <output root> [--verify "<connection string>"]

# Check only: reads the output root and nothing else.
dotnet run --project experiments/inputs/_import -- check <output root> [--verify "<connection string>"]
```

- The connection string names a server without a database, for example `Server=(localdb)\MSSQLLocalDB;Integrated Security=true;TrustServerCertificate=true`. The program creates the database `ExperimentsImport` when it is missing, and for every check a schema `import_<n>`, which it drops again.
- Without `--verify` no reference is run and every item is written as `unverified`. The frozen inputs were written with it.
- The import stops when a path it reads differs from the commit, because the commit goes into `origin.from` of every input.
- Exit code 0 when the check has no finding and no reference differed from its stored result.
- Every file is written as UTF-8 with CRLF. A second import over the same commit writes the same bytes.
- `dotnet run` puts its build output into `bin/` and `obj/` beside the project. Git ignores both.

## The population `benchmark`

A third command writes `benchmark`, on its own and from other sources: it reads no file of the tool.

```sh
dotnet run --project experiments/inputs/_import -c Release -- benchmarks <output root> --tool <address> --release <version> \
  --verify "<connection string>" [--sets <ldbc,fiben,sede>]
```

| Read | From | Used for |
|---|---|---|
| the catalog of a set: its queries with their arguments and its entity classes | an instance of the tool at `--tool`, over HTTP (`/ldbc`, `/fiben`, `/sede`), or a folder at `--tool` holding `<set>.json` as such an instance served it; `--release` is the release the instance was published from, written into `origin.from` | the query file, the entity files, `args`, the stratum, the notice |
| the tables of a set with their columns, keys and foreign keys | the database of the data set on the server of `--verify` (`datasets/<set>/dataset.json` names it; `datasets/README.md` loads it) | `schema.sql` of an input, `_shared/<set>-fixture.sql` |
| the columns and the rows of every query | the query run over that database | `fields`, and whether the query is an input at all |
| the licence texts | `benchmarks/` beside the program | `LICENSE.txt` |
| the one measurement of the time rule | `benchmarks/timing.tsv` and `benchmarks/slow.tsv` of this folder, written by `benchmarks-timing` (below) | whether a query is left out for its time |

- A text names its tables without a schema. The import parses it (ScriptDom) and writes every table as `{{schema}}.Table`; a name of a common table expression is left alone.
- One query is one input with one item. Its reference is the text of the query, and its files are the text and the entity classes of the tables it reads.
- A query is left out, with the reason printed, where it does not parse, is not one `SELECT`, reads something that is no table of the data set, calls a function whose value changes between two calls, fails over the data with its arguments, is named in `benchmarks/slow.tsv` (over 30 seconds with a cold cache), returns a column without a name that is an identifier or two columns of one name, returns no row, returns other rows in a second run, or returns rows that depend on an order the text leaves open. None of the rules looks at what a producer does with the query.
- The last rule runs variants of the text, each of which returns the rows of the text where the text fixes them: every `TOP` widened (`WITH TIES` under an ordering, no `TOP` without one; a `TOP` that returns nothing but its ordering key is left as it is), every `STRING_AGG` without `WITHIN GROUP` ordered by its value ascending and once descending, every `ROW_NUMBER`, `NTILE`, `LAG`, `LEAD`, `FIRST_VALUE`, `LAST_VALUE` or aggregate over a `ROWS` frame with its ordering broken by the grouping of its query (or `CHECKSUM(*)`) ascending and once descending. A variant that returns other rows, or fails, leaves the query out. A text with `OFFSET … FETCH` is left out unchecked; no catalog has one. The data are read-only, so the outcome depends on the data and not on the plan; A run of the import stops at 120 seconds, the judges' limit of an item; nothing else in it is timed.
- The inputs of a set are deleted and written again. The import ends with nothing checked: `check` above does that, and with `--verify` it runs every reference over the data sets.
- A second run is compared with the first as the judges compare rows: integers and decimals exactly, approximate numbers at nine significant digits (the judges allow 1e-9 relative), moments at milliseconds. So a parallel plan that adds floating-point values in another order does not leave a query out.
- Two imports must not run over one server at once: each drops the schemas of the other.

### The time rule

A query is left out where it takes more than 30 seconds over its data set. That is measured once, not at every import, because a time depends on the load of the server and on what it holds in memory: the SQL Server of the judges has 2 GB for data sets of 6.3 GB.

```sh
dotnet experiments/inputs/_import/bin/Release/net10.0/Import.dll benchmarks-timing experiments/inputs --tool <address or folder> \
  --verify "<connection string>" [--sets <ldbc,fiben,sede>]
```

- Every query of the catalogs that the rules before the first run admit (text, schema, entity classes, arguments) and whose columns are readable is run once with its arguments, after `CHECKPOINT` and `DBCC DROPCLEANBUFFERS`, so that it reads its data from disk, with a limit of 120 seconds.
- `benchmarks/timing.tsv` holds every query of the catalogs with its time, `timeout`, `fails: …` or `not timed: …`, and its row count; `benchmarks/slow.tsv` the queries over 30 seconds or past the limit. Both begin with the date and the version of the server.
- `benchmarks` leaves out what `slow.tsv` names and times nothing. A query that reaches the rule without a time in `timing.tsv` stops the import: the catalog is not the one that was timed.
- Run it on a server that runs nothing else: no system stack of the tool, no judge, no other import. It needs `sysadmin` (`DBCC DROPCLEANBUFFERS`). Rows go to `benchmarks/timing.partial.tsv` first, so a pass that stops resumes where it stopped; the two files are written once all three sets are timed.

## What it reads

| Path under `ORMConvertor/` | Used for |
|---|---|
| `Tests/Database/QueryShapes/categories.txt` | which source frameworks state a category, and with which query units |
| `Tests/Database/QueryShapes/<Category>/<framework>/` | the query units: `files/` of an input. The unit of the Dapper source is the reference of the category |
| `Tests/Database/QueryShapes/entities/<framework>/` | the entity units: `files/` of an input |
| `Tests/Database/QueryShapes/FixtureData.sql` | `matrix/_shared/shop-fixture.sql` and, without the batches that write rows, `shop-schema.sql` |
| `Tests/Database/Differential/matrix.txt` | per category: `fields`, `returns` (key `shape`), `ordered` (key `orderingKey`), `args` (key `arguments`), and the precision the stored result is written at |
| `Tests/Database/Differential/results/<Category>.txt` | the stored result a reference is compared with |
| `SampleData/ThirdParty/<project>/` | the excerpts: code files, `schema.sql`, the licence, the description in `README.md`, the project's NOTICE file |

Two facts of the mapping are in compiled code of the tool and not in its data. The import carries them and names the place:

| Fact | In the import | Taken from |
|---|---|---|
| which entity units a source framework sends, and in which order | `Matrix.cs`, `EntityUnits` | `Tests/Combined/QueryShapeInputs.cs`, `MappingUnits` and `JpaEntities` |
| which folders of an excerpt form the input of which source framework | [`external.json`](external.json), every entry with its lines | `ORMConvertorAPI/Data/Examples.cs` |

## Hand-written tables

| File | Content |
|---|---|
| [`external.json`](external.json) | project, source framework and folders of every input of `external` |
| [`items/NativeSqlInCode.json`](items/NativeSqlInCode.json) | the reference of the one category Dapper does not state. Its four sources hand the SQL over inside code, so no unit is a T-SQL text. The table holds the SQL with the file and line it was copied from. The import compares the copy with that line and stops when they differ |

No other value of an input is written by hand. `args`, `fields`, `ordered` and `returns` are read from `matrix.txt`.

## What it changes

| In | Change | Why |
|---|---|---|
| source files of `matrix` | the comment a file opens with is removed. The import stops when another comment is left | the comments name decisions of the tool, its test suites and the construct a category is about |
| `shop-schema.sql`, `shop-fixture.sql` | every comment line is removed | the comments list, category by category, which rows tell a wrong translation from a right one |
| files of `external`, their `schema.sql` and description | the mark `ORMConvertor:` of an excerpt note becomes `Excerpt note:`, and a reference to a numbered decision in parentheses is removed | no file of an input names the tool or a record of its repository |
| description of an excerpt | written into `NOTICE.md` under a fixed opening, headings one level down, links to the licence pointed at `LICENSE.txt`, the project's NOTICE file appended | one notice per input |
| every file | line endings | the repository checks text out with CRLF |

Not changed: the file names, the schema placeholder `{{schema}}`, the text of a query, a byte order mark at the start of a third-party file.

## How a reference is verified

Per category, once:

1. The shared fixture is loaded into a new schema.
2. The reference runs with the arguments of the category, bound by the rules of `../../FORMATS.md`, section 2: a whole number as `int` or `bigint`, another number as `decimal`, a moment as `datetime2`, a GUID as `uniqueidentifier`, a boolean as `bit`, another string as `nvarchar`. A parameter bound to an array is written as a parenthesized list of scalar parameters, so `IN @ids` runs as `IN (@ids_0, @ids_1)`.
3. Its columns must carry the names of `fields`, in their order.
4. Its rows are rendered in the text form of the stored results (`Database.cs`, `StoredResult`, after `Tests/Differential/ResultRow.cs` of the tool): one line per row, fields separated by a tab, a decimal at the scale `matrix.txt` states, a moment with three fractional digits, a string in quotes. A result without an ordering is sorted by line. An ordered one keeps its order.
5. The lines are compared with `results/<Category>.txt`. Equal: `canonical`. No stored result: `unverified`. Different, or the reference does not run: the category is left out and listed in the output.

## The check

Per input: `input.json` has the keys of `../../FORMATS.md`, section 2, and no other. Its id is the folder name and its population the set name. Every listed file exists and every file under `files/` is listed. The schema and the fixture exist, in the input or in `_shared/` of the set, and the schema writes no rows. Every item has a name, fields, `ordered`, `returns`, a reference `reference/<name>.sql` that exists, and a known value of `referenceVerified`. An input of `external` has `NOTICE.md` and `LICENSE.txt`.

With `--verify`: the schema and the fixture load and create the same tables and columns. Every reference runs over the fixture and returns the columns of `fields`.

Over all files outside this folder: none names the tool, its repository, their authors, a numbered decision or a user path. `origin.from` of an `input.json` is exempt, because it names the paths the input was taken from. A source file of `matrix` and a shared script carry no comment.

## What it does not do

It does not run a source in its framework, so it writes no `source-run`. That value needs the judge: the files of an input as a reply, judged with the source as the target. The source files of `matrix` do not have the shape a judge calls (`../README.md`, *References*), and the import does not rewrite them.

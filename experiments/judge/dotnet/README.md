# The .NET judge

Judges one reply for one of the targets `Dapper`, `EFCore` and `NHibernate`: it reads the files of the reply, compiles them against the pinned framework, runs every item of the input against SQL Server and compares the rows with the reference rows. It writes one verdict. It knows no producer.

The formats it reads and writes are defined in [`../../FORMATS.md`](../../FORMATS.md) (an input: section 2, a reply: section 5, a verdict: section 6.2, the command line: section 8). The levels are those of [`../../METHODOLOGY.md`](../../METHODOLOGY.md), section 6.

## Content

| Path | Content |
|---|---|
| `Judge/` | the program: `Judge.csproj`, its sources and `packages.lock.json` |
| `Dockerfile` | the image of the service `judge-dotnet` of `../compose.yml`: the pinned SDK image builds the program and runs it |
| `judge.sh` | the judge by its command line, started from the host: runs the service through `../container.sh` |
| `selftest/` | three inputs, hand-made attempts, the expected results, the attempts of the batch alone and the script that checks them |

## Pinned versions

| Package | Version |
|---|---|
| target framework of the judge and of the compiled reply | `net10.0` |
| `Dapper` | 2.1.79 |
| `Microsoft.EntityFrameworkCore.SqlServer` | 10.0.10 |
| `NHibernate` | 5.7.0 |
| `Microsoft.Data.SqlClient` | 7.0.2 |
| `Microsoft.CodeAnalysis.CSharp` (the compiler) | 5.6.0 |

`Judge/Judge.csproj` pins them and `Judge/packages.lock.json` pins their transitive closure. A reply is compiled against that closure.

## Build and run

Runs in a container of the image `Dockerfile` builds, on the internal network of `../compose.yml`; the host needs Docker and a `bash`. All commands from this folder.

```sh
docker compose -f ../compose.yml --profile judge build judge-dotnet

bash judge.sh <input folder> <attempt folder> --target <Framework> --out <verdict file> [--normalize] [--work <folder>]

# Many judgings with one start of the runtime and of the compiler, at most EXPERIMENTS_BATCH_SIZE per container.
bash judge.sh --batch <file>
```

`judge.sh` maps the host paths to container paths (`../container.sh`) and builds the image when there is none. In the container the program is `/judge/Judge.dll`.

| Argument | Meaning |
|---|---|
| `<input folder>` | holds `input.json`. The verdict names the input by the last two parts of this path, `<set>/<input>`. |
| `<attempt folder>` | holds `reply.md`. Its name is the attempt identifier. Nothing is written into it. |
| `--target` | `Dapper`, `EFCore` or `NHibernate` |
| `--out` | the verdict file. Its folder is created. |
| `--normalize` | apply the repairs of the envelope before compiling (see *Normalization*) |
| `--work` | the files of the reply are written to `<folder>/<attempt>/`, with `--normalize` to `<folder>/<attempt>.normalized/`. That subfolder is deleted and written again on every run. Without `--work` a folder under the temporary folder of the system is used and deleted at the end. |
| `--batch <file>` | a tab-separated file, read as the Java judge reads it. Either a table with the header `input`, `attempt`, `target`, `out`, `normalize`, `work` and one row per verdict (`normalize` is `yes` or empty, `work` may be empty), or one command line per line, its arguments separated by tabs (by spaces where no path holds one). Empty lines and lines that open with `#` are skipped. A line that cannot be judged does not stop the others. See *Batch*. |

| Environment variable | Meaning | Default |
|---|---|---|
| `EXPERIMENTS_SQLSERVER` | ADO.NET connection string without a database, set by `../compose.yml` to the service `sqlserver` on the network of the judges. A verdict names the server it ran on (`server`). | the service `sqlserver` of `../compose.yml`, the pinned SQL Server 2022 the Java judge uses too: `Server=localhost,<port>;User ID=sa;Password=<password>;TrustServerCertificate=true`, the port from `EXPERIMENTS_SQL_PORT` (default 1450) and the password from `EXPERIMENTS_SA_PASSWORD` (default `Experiments_123`), as `../compose.yml` takes them |
| `EXPERIMENTS_QUERY_TIMEOUT` | seconds per item, also the command timeout of the framework | 120 |
| `EXPERIMENTS_KEEP_SCHEMA` | `1` keeps the schema of the attempt after the run | not set |
| `EXPERIMENTS_JUDGE_PARALLEL` | judgings of a batch that run at once, 1 to 16 | 2 |

| Exit code | Meaning |
|---|---|
| 0 | every verdict was written, whatever it says |
| 1 | a verdict is missing: the input is defective (no `input.json`, no fixture, a reference that is missing, fails, times out or returns another number of columns than the item has fields), the attempt folder holds no `reply.md`, the database does not answer (also when it stops answering between two items), a file cannot be read or written, or the worker of the judge ended before it began a judging. The reason is on standard error. A reply the judge ends on is no such case: it gets a verdict (*The verdict*). |
| 2 | wrong command line, or a line of the batch that is one |

Standard output: one line `verdict`, attempt, target, `as received` or `normalized`, level reached, verdict, number of repairs, and one line `item`, name, status, detail for every item. Tab-separated. In a batch the lines of one judging stand together, the judgings in the order they end.

## Batch

`--batch` judges many replies with one start of the runtime, the compiler and the frameworks: a judging takes well under a second once they are warm, against several seconds for a process of its own. The verdicts are those the judge writes for one line at a time.

- The process that reads the file starts a worker, a second process of the same program, hands it the lines and prints what it reports. A file of one line, and the single judging of the command line, run in a worker too.
- The worker judges up to `EXPERIMENTS_JUDGE_PARALLEL` lines at once. Two lines whose attempt folders have one name, with one kind of verdict, never run at once, because they share a schema and a work folder (the `check/` replies of the inputs are such folders), and neither do two lines of the target `Dapper`, whose settings are static: before every Dapper judging its type maps, type handlers and `SqlMapper.Settings` are set back to their state at the start of the process and its query cache is emptied.
- What one judging needs of its own, it has: its schema and work folder, its compiled assembly (a second judging of one attempt gets an assembly name of its own), its EF Core model (the judge's own context caches its model per judging, not per class), its NHibernate session factory, the SQL its items send.
- A reply that ends the worker (a stack overflow, a call of `Environment.Exit`) ends the judgings it was running. Each of them is judged again alone in a new worker. The one that ends that worker too gets a verdict at level 0 (*The verdict*), with the reason on standard error, and the batch goes on with a new worker. A judging that is alone in its worker from the start (a file of one line, the last line left) gets it at the first end.
- What a reply writes to the console goes to standard error.

## Database

- Database `Experiments`, created when missing with the collation `SQL_Latin1_General_CP1_CI_AS`.
- One schema per attempt: `x_` and the attempt identifier with every character other than a letter or a digit written as `_`. A normalized judging uses the same name with `_n` appended. A name longer than 100 characters is cut and closed with a hash of the whole name.
- The schema is dropped with everything in it (foreign keys pointing into it first) and created again from the fixture of the input before the items run, and dropped at the end. The fixture is the file `input.json` names as `fixture`, by default `fixture.sql` of the input. It has to lie in the input folder or in `_shared` of its set. No other file is read in its place.
- The fixture is split into batches at lines that hold `GO` alone. CRLF and LF are both read.
- `{{schema}}` is replaced by the schema name in the fixture, in every reference and in every file of the reply.
- After every item the judge reads a fingerprint of the tables of the schema: per table its row count, the sum and the `CHECKSUM_AGG` of `BINARY_CHECKSUM(*)`, read uncommitted, over a connection pool of its own, because the driver hands a pooled connection on with its isolation level and an item runs at the default of the driver (`READ COMMITTED`). Where it differs from the fingerprint after the fixture was loaded (DML in a reply, an EF Core `SaveChanges`, an NHibernate flush), the item's `notes` say which tables changed, and the schema is dropped and loaded again from the fixture before the next item (waiting at most ten seconds for a lock). The status of that item stays what its rows gave. A synonym of a benchmark fixture is no table and is not read: the data sets are read-only databases. A reload that fails is noted, and the later items read the schema as the item left it.
- The database is not touched when the reply does not compile far enough to run an item, or when the input has no items.
- Judges of different attempts can run at the same time, and so can the two judgings of one attempt. The judge touches nothing on the server but the database `Experiments` and its own schema.

## Steps

### 1. Read the reply

Every line `FILE: <name> | <role>` and the fenced block below it is a file. Tolerated: emphasis, `#`, `>`, `-` and backticks around the line, a fence of three or more backticks or tildes with or without a language tag, CRLF, blank lines between the line and the block. Text around the blocks, the `REPORT:` block and a block under no `FILE:` line are no files. A reply that ends inside a block is noted.

A file name is made safe (no root, no `..`, no character a file system refuses). The second file of a name gets `-2` before its extension.

### 2. Decide the use of every file

| File | Use |
|---|---|
| role `CSharpEntity`, `CSharpQuery`, `CSharpLinqQuery`, name ends in `.cs` | compiled |
| role `XML`, target `NHibernate`, name ends in `.xml` | mapping document |
| role `HqlQuery`, `SqlQuery` | written out, not read: the method is what runs |
| a role of the target, the name without the extension of the role (`.cs`, `.xml`, `.hql`, `.sql`) | left out, with a note |
| no role, or a role the target does not have | taken by the extension, with a note: `.cs` is compiled, `.hbm.xml` is a mapping document of NHibernate, anything else is not read |

The roles of a target are those of the reply format: `NHibernate` alone has `XML`, `HqlQuery` and `CSharpLinqQuery`, and `Dapper` has no `SqlQuery`.

### 3. Level 1, read

Every compiled file is parsed as C# and every mapping document as XML. A syntax error or a document that is not well-formed leaves the artifact at level 0, verdict `unreadable`, with the diagnostics in `errors`. So does a reply without any file.

### 4. Level 2, compile

All compiled files go into one assembly, built in-process by Roslyn.

- Language version: the latest of the pinned compiler (C# 14). Nullable context enabled. A warning is no error.
- Implicit usings of the project: `System`, `System.Collections.Generic`, `System.Linq`. Every other using directive has to stand in the file.
- References: the shared framework the judge runs on, and the closure of the target's package. `Dapper`: `Dapper`. `EFCore`: `Microsoft.EntityFrameworkCore.SqlServer` and `Microsoft.Data.SqlClient`. `NHibernate`: `NHibernate`.

An error leaves the artifact at level 1, verdict `not compiled`, with the compiler diagnostics in `errors`.

**A file that fails does not fail every item.** When the whole does not compile, the judge compiles the files that are no query files (every role but `CSharpQuery` and `CSharpLinqQuery`) and adds each query file that compiles beside them alone. The query files that do not are left out, with a note. The items found in the rest are judged as in the steps below. An item whose name is declared in a file left out is `failed` with the name of that file. `reached` and `verdict` stay those of the whole artifact. Where the common files do not compile, where no query file compiles, or where the query files compile alone and not together, every item is `failed`.

### 5. Level 3, accept

| Target | What is built | First parameter of a query method |
|---|---|---|
| `Dapper` | nothing. A compiled Dapper artifact is at level 3. | `Microsoft.Data.SqlClient.SqlConnection`, open. A parameter of type `IDbConnection` or `DbConnection` takes it. |
| `EFCore` | a `DbContext` over the SQL Server provider, the one an application would make (see *The EF Core context*). The model is built once. Every item gets a context of its own. | that context. A parameter of type `DbContext` takes it, and so does one of the reply's own context class where the reply declares one. |
| `NHibernate` | a session factory over the mapping documents: dialect `MsSql2012Dialect`, driver `MicrosoftDataSqlClientDriver`, `hbm2ddl.keywords` `none`. The attribute `assembly` of every mapping root is set to the name of the compiled assembly. A name the reply wrote there is replaced, with a note. Every item gets a session of its own. | `NHibernate.ISession` |

An exception here leaves the artifact at level 2, verdict `not accepted`. `errors` holds the whole chain of exceptions, down to the innermost, and every item is `failed` with the same text; an input without items has the reason in `errors` alone. Otherwise the artifact is at level 3, verdict `ran`.

A query the framework refuses when its method is called is the status `failed` of that item. It does not lower `reached`.

**The EF Core context.** The judge registers as an entity type what the reply's own project would, and nothing more.

| The reply | The context of every item | Its model |
|---|---|---|
| declares one non-abstract class derived from `DbContext`, in a file of any role | an instance of that class, made through its public constructor that takes `DbContextOptions<T>` or `DbContextOptions` alone, given the SQL Server provider over the schema of the attempt and the time limit. A context without such a constructor is `not accepted`. | what that class builds: its `DbSet` properties, its `OnModelCreating` and EF Core's conventions and attributes. The judge registers nothing, and `notes` names the context. |
| declares several such classes | none: `not accepted`, because the caller cannot tell which one the queries run on | |
| declares none | the judge's own context | every public, non-abstract, non-static, non-generic class declared in a file of role `CSharpEntity`, a nested one included, configured by attributes and conventions. A class of a file of another role is registered when the file is no query file and the class holds no query method, with a note. |

A class that says itself that it is no entity type is not registered by the judge's own context, with a note: one marked `[Owned]`, `[ComplexType]` or `[NotMapped]`, and one that derives from a class or implements an interface of EF Core (`ValueConverter`, `IEntityTypeConfiguration<T>`, …). EF Core's conventions reach an owned or a complex type through the navigations of the entity types, as they would from a context's sets. A configuration class is not applied: without a context nothing of the reply applies it. Enumerations, structs, interfaces and static classes are not registered.

`NHibernate` maps the classes its mapping documents name and no other: a class without a document, a component and the class of a composite key are not forced into the session factory. `Dapper` has no model.

### 6. Reference rows

Before any item runs, the reference of every item is executed through ADO.NET over the freshly loaded fixture and read by position.

- Parameters are the `args` of the item by name. A whole number is sent as `int` (`bigint` where it does not fit), another number as `decimal`, a string of the form `2024-01-31T00:00:00` as `datetime2`, a string of the form of a GUID as `uniqueidentifier`, another string as `nvarchar`, `true` and `false` as `bit`, `null` as NULL.
- An array argument `@name` is written into the text as a list of parameters in parentheses. Both `IN @name` and `IN (@name)` take it. An empty array becomes a list without rows.
- The number of columns has to equal the number of `fields`.

A reference that fails is a defect of the input: exit code 1, no verdict.

### 7. Find and call the method

The candidates are the public static methods of the assembly whose first parameter takes the handle of the target. The method of an item is found by its name:

1. the same name,
2. the same name in another letter case (noted),
3. a method of a class named `<Item>` or `<Item>Query`, or a method named `<Item>Query` (noted),
4. where the input has one item and every query method of the reply has one name: that method (noted). A source that names no query gives a producer no name to write.

Of several methods with the name, the one declared in a file of role `CSharpQuery` runs, then one of `CSharpLinqQuery`, then the first (noted). No such method: status `missing`, with the query methods of the reply listed.

Arguments are bound to the parameters after the first by name, then by name in another letter case. When parameters and arguments are left over in the same number, they are bound by position (noted). A parameter without an argument keeps its default value (noted) or fails the item. An argument no parameter takes is noted.

| Parameter type | Accepted JSON value |
|---|---|
| integer and floating types, `decimal` | number, or a string that holds one. A fraction for an integer parameter fails. |
| `string` | string. Another value as its JSON text. |
| `bool` | `true`, `false`, a string that holds one, a number (0 is false) |
| `DateTime`, `DateOnly`, `DateTimeOffset`, `TimeSpan`, `TimeOnly`, `Guid`, `char` | string |
| an enumeration | its name as a string, or its number |
| an array, `List<T>`, `IEnumerable<T>`, `ICollection<T>`, `IList<T>`, `ISet<T>`, `HashSet<T>`, another collection with a constructor that takes a list | array, each element bound as `T` |
| `object` | as in step 6 |
| a nullable type | `null`, or as its underlying type |

The call runs under the time limit. What it returns is read as follows: an NHibernate `IQuery` or `ICriteria` is listed, another sequence (`IQueryable`, `IEnumerable`) is enumerated, a `Task` is awaited (noted) and its result read the same way, a single object is one row (noted), `null` fails the item. An exception of the call or of the enumeration is the status `failed` with the whole chain of exceptions.

`sql` of an item: `EFCore` the result of `ToQueryString()`, `NHibernate` the statements an interceptor sees in `OnPrepareStatement`, `Dapper` the command texts of the diagnostic events of the driver.

### 8. Read the rows

Every row becomes the values of `fields`, in their order:

| Row | Read |
|---|---|
| a dictionary with string keys (a `dynamic` row of Dapper, `new map` of HQL) | by key, then by key in another letter case |
| `object[]` (a projection of HQL), a tuple | by position. The number of values has to equal the number of fields. |
| a scalar | the one value. The item has to have one field. |
| any other object (an entity, an anonymous type, a record) | by public property, then by public field, by name, then by name in another letter case |

A row that cannot be read so is the status `differs`, with the reason in `notes`.

### 9. Level 4, compare

Reference rows and rows of the item compare as a multiset: every reference row takes the first equal row not yet taken. Where the item is `ordered` and the multisets are equal, the rows also compare position by position, and another order is `differs`.

Values compare by the rule both judges share, written in [`../README.md`](../README.md#comparing-values) and checked against [`../values-parity.tsv`](../values-parity.tsv) by the self-test. The CLR types:

| Value | Compared as |
|---|---|
| NULL (`null`, `DBNull`) | equal to NULL alone |
| `bool` | equal to a `bool` of the same value alone, never to a number or a text |
| integer types, `decimal` | exactly, by value: 5 equals 5.0, 3000000001 differs from 3000000000 |
| `double`, and `float` taken as its shortest round-trip decimal (`ToString("R")`: 0.1, not 0.100000001490116) | numerically against any number, with a tolerance of 1e-9 relative to the larger value, at least 1e-9 absolute |
| an enumeration | against a text by its name (`ToString()`), against a number by its underlying number, against another enumeration by its name |
| `string`, `char` | exactly. Letter case and trailing spaces count. |
| `DateTime`, `DateOnly` | ISO text cut to milliseconds, without a zone. A `DateOnly` is its midnight. |
| `DateTimeOffset` | ISO text cut to milliseconds, with the offset |
| `TimeSpan`, `TimeOnly` | `hh:mm:ss.fff`, with days in front where there are any |
| `Guid` | lower-case text |
| `byte[]` | lower-case hexadecimal text |

A flag never equals a number, and a text never equals a number or a moment. A field whose type family (integer, floating, decimal, …) differs between the reference and the item is named in the item's `notes`, whether the values are equal or not.

Status of an item: `agrees`, `differs` (other rows, another order, or a row that cannot be read by the fields), `failed` (an exception, the time limit, arguments that cannot be bound, a file that does not compile, a level not reached), `missing` (no method of that name). `missingRows` and `extraRows` hold at most ten rows each. The full counts are in `notes` when there are more.

## The verdict

| `reached` | `verdict` | Meaning |
|---|---|---|
| 0 | `unreadable` | no file, or a file that does not parse |
| 1 | `not compiled` | the files parse and do not compile as a whole |
| 2 | `not accepted` | they compile, and the framework refuses the mapping |
| 3 | `ran` | the framework accepted the mapping. The items say the rest. |

- `attempt` is the name of the attempt folder. `cell` is its leading `c` with ten hexadecimal digits where the name starts so, otherwise empty. `input` is `<set>/<input>` from the path of the input folder.
- `files` lists the files of the reply with the name and the role the reply states, before any repair.
- `errors`: the reason of every verdict but `ran`: why the reply holds no file, the parse and compiler diagnostics, or the chain of exceptions of a refused mapping. `notes`: every tolerance used and every file left out. `repairs`: see below.
- Every item carries every field. A field that has no value is `null`. `expected` and `actual` are row counts.
- `server` is `SERVERPROPERTY('ProductVersion')` of the server the items ran on (`16.0.…` for the pinned SQL Server 2022), `null` where the judging touched no database.
- An input without `items` is judged to level 3, and `items` is empty.
- **A reply the judge ends on gets a verdict at level 0**: an exception outside every item that the judge does not expect (a `ReflectionTypeLoadException` of a reply whose types do not load), or a reply that ends the worker alone (*Batch*). `reached` is 0, `verdict` `unreadable`, `errors` holds the sentence `the judge ended on this reply: …` with the reason, `notes` says that the verdict is set so, and every item is `failed` with the same sentence. Such a reply scores no better than one that does not parse. Before it is written the judge asks the database for `SELECT 1`; where that fails, the failure is the database's, and no verdict is written.

## Normalization

Without `--normalize` the artifact is judged as received. Two changes are made in both verdicts, because the caller of an artifact makes them: `{{schema}}` is replaced by the schema of the attempt in every file, and the attribute `assembly` of every NHibernate mapping root is set to the name of the compiled assembly (step 5, noted). The tolerances of an as-received judging are the reader of step 1, the fallback of step 2 for a file without a role of the target, the registration rule of step 5, the rules of step 7 for finding the method and binding its arguments, and the reading rules of step 8. Each use of one is in `notes`.

With `--normalize` the judge applies the closed list below, in this order, before the result is compiled. Each repair made is one sentence in `repairs`, naming the file.

| | Repair | Applied to |
|---|---|---|
| 1 | **Extension.** The file gets the extension its role implies: `.cs` for `CSharpEntity`, `CSharpQuery`, `CSharpLinqQuery`. `.hbm.xml` for `XML`. `.hql` for `HqlQuery`. `.sql` for `SqlQuery`. An extension of another kind is replaced. | a file with a role of the target whose name does not end in the extension of the role (for `XML`: in `.xml`) |
| 2 | **Wrapper class.** The methods are wrapped in `public static class <FirstMethod>Query`, named after the first method of the file. Where an earlier file of the reply already got that name (an HQL form and a LINQ form of one query), the class is named `<File>Wrapper` after the file name (its letters, digits and `_`; `File` in front where it would start with a digit; a number appended while the name is taken). A method without an access modifier (`public`, `internal`, `private`, `protected`) gets `public`; one that has another keeps it. A method without `static` gets `static`. A file without a namespace gets the file-scoped namespace of the entity files, `namespace <N>;`, when the files of role `CSharpEntity` declare exactly one namespace; otherwise the class stays in the global namespace. A method inside a namespace declaration stays in it. | a compiled file that holds nothing but using directives and bare methods (methods, or local functions at the top level), at the top level or directly in one namespace, and beside the methods perhaps type declarations (a class of the rows a method returns), which stay as written, after the class. A file with an `extern` alias or an assembly attribute is left as it is. |
| 3 | **Using directives.** After repairs 1 and 2 the files are compiled. Every compiled file in which the compiler reports an error gets every directive of the target's list it lacks, not only one the error needs, before its first using directive that is not global (otherwise after its global directives and extern aliases, otherwise before its first declaration). All files are compiled again: the directives stay in a file that then has no error and are taken out again of a file that still has one. | a compiled file in which the compiler reports an error of any kind |

The lists of repair 3:

| Target | Using directives |
|---|---|
| `Dapper` | `System.Data`, `Dapper` |
| `EFCore` | `Microsoft.EntityFrameworkCore`, `System.ComponentModel.DataAnnotations`, `System.ComponentModel.DataAnnotations.Schema` |
| `NHibernate` | `NHibernate`, `NHibernate.Linq` |

No repair reads or changes a mapping attribute, a mapping document, a type, a name the reply chose for a class or a member, or a query text. A using directive of a namespace of the reply itself is not added.

What a repair can change beyond the envelope, so that a reader of the normalized verdict knows it:

- Repair 2 adds `public` and `static`, which decide whether the judge finds the method at all (step 7 takes public static methods only). A producer whose bare method lacks them is given them; one whose method says `private` is not.
- Repair 2 can move the methods into the namespace of the entity files, which can change which types their names bind to where the reply declares a type of one name in two namespaces.
- Repair 3 adds the whole list to a file with an error of any kind. A directive that the error did not need stays when the file then compiles, and it can change which overload or extension method a call binds to (`NHibernate.Linq` and `Microsoft.EntityFrameworkCore` bring extension methods of `IQueryable`). A directive that makes a call ambiguous leaves an error, and the repair of that file is taken out again.

## Self-test

`selftest/` holds three inputs over the tables of a small shop, the hand-made attempts and `expected.tsv`, and under `batch/` the attempts of the batch alone: a copy of an attempt under the same name, and one that only a batch can survive. It reads nothing outside its folder.

```sh
bash selftest/selftest.sh
```

Started from the host, the script runs itself in the container of the judge, with `selftest/out/` mounted writable. It first checks the comparison of values against `../values-parity.tsv` (`dotnet /judge/Judge.dll --check-values ../values-parity.tsv`: every row of the table made as the CLR types, normalized and compared as rows are). Then it runs every row of `expected.tsv` and fails when the level reached, the verdict, the number of repairs or the status of an item differs. Then it judges every row again in one batch of four judgings at a time, with four lines more, and fails when a verdict of the batch differs from the verdict of the single run (the seconds of the items aside), or when the extra lines do not end as stated: the row of `nhibernate-right` repeated and a copy of `efcore-right` in `batch/` (each one schema with the row it repeats, judged one after the other) get the verdicts of their rows, `batch/dapper-stack-overflow` (a query method that recurses until the stack overflows, which ends the worker) gets a verdict at level 0 that names the end of the process once it ends a worker alone, while every other line gets its own, and an attempt folder that does not exist gets no verdict; the exit code is 1. It also fails when `errors` of a refused mapping lacks the reason of the framework, with items or without, when the verdict of `dapper-type-load` does not say that the judge ended on the reply, when the verdict of `dapper-mutates` does not note the changed fixture on exactly one item, or when a verdict that ran its items names no server and one that touched no database names one. A last batch of a line that is no command line and a good line ends with the exit code 2 and the verdict of the good line. Verdicts and extracted files go to `selftest/out/`, which git ignores.

| Input | Source | Fixture | Items |
|---|---|---|---|
| `Shop-Dapper` | Dapper | `_shared/shop-fixture.sql`, seven tables | `FindAverageInAProjection` (no argument), `FindLinesFromAQuantity` (a number, ordered) |
| `Shop-EFCore` | EF Core | its own `fixture.sql`, four tables | `FindOuterJoinWithAFilterInOn` (no argument), `FindOrdersPlacedSince` (a moment and an array) |
| `Shop-NoItems` | EF Core | none | none |

| Attempt | Target | As received | Normalized |
|---|---|---|---|
| `efcore-right` | `EFCore` | 3, both items agree | the same |
| `efcore-wrong-no-cast`: an average over an integer column without the cast | `EFCore` | 3, the average differs (5.5, 1.5, 6.5 against 5, 1, 6), the other item agrees | the same |
| `efcore-right-formatting`: prose around, CRLF, fences of four backticks and of tildes, a fence without a tag, emphasis, a heading mark and a quote mark around `FILE:` lines, a role in lower case | `EFCore` | 3, both items agree | |
| `efcore-not-compiling`: a query file uses a member the entity does not have | `EFCore` | 1, that item failed, the other agrees | the same, no repair |
| `efcore-syntax-error`: a query file is cut off | `EFCore` | 0, that item failed, the other agrees | |
| `efcore-envelope`: a using directive missing in one query file, the other a bare method in a `.txt` file | `EFCore` | 1, both items failed | 3, both items agree, three repairs |
| `efcore-bare-method-with-type`: no using directive, a bare method of native SQL with the class of its rows declared after it in the same file, the other query a bare method | `EFCore` | 0, both items failed | 3, both items agree, four repairs |
| `efcore-source`: the files of the input `Shop-EFCore` themselves | `EFCore` | 3, both items agree | |
| `efcore-owned`: no context; the entity class nested in a static class, beside an `[Owned]` class it holds, a `[NotMapped]` class, an enumeration and a value converter in the same entity file | `EFCore` | 3, both items agree | |
| `efcore-context`: a context of the reply that maps by fluent configuration, query methods that take that context | `EFCore` | 3, both items agree | the same |
| `nhibernate-right`: HQL | `NHibernate` | 3, both items agree | the same |
| `nhibernate-wrong-filter-in-where`: the filter of the outer join moved into `where` | `NHibernate` | 3, two rows missing, the other item agrees | |
| `nhibernate-linq-form`: the LINQ provider, role `CSharpLinqQuery`, a list parameter | `NHibernate` | 3, both items agree | |
| `nhibernate-not-accepted`: a mapping names a property the class does not have | `NHibernate` | 2, both items failed | the same |
| `nhibernate-not-accepted-no-items`: the same reply for an input without items | `NHibernate` | 2, the reason in `errors` | |
| `efcore-not-accepted-no-items`: an entity of a composite key without `[PrimaryKey]`, for an input without items | `EFCore` | 2, the reason in `errors` | |
| `nhibernate-envelope`: a mapping document named `.hbm`, a query file that is a bare method without modifiers and without using directives | `NHibernate` | 1, that item failed, the other agrees | 3, both items agree, three repairs |
| `dapper-right` | `Dapper` | 3, both items agree | the same |
| `dapper-unreadable`: no `FILE:` line | `Dapper` | 0, both items failed | the same |
| `dapper-mutates`: the first query reads its rows and then moves every order fifty years back, which the second query would read | `Dapper` | 3, both items agree, the first noting the changed fixture | |
| `dapper-type-load`: an entity file declares a struct the runtime refuses to load (an object field overlapped by an integer), so listing the types of the reply throws | `Dapper` | 0, both items failed: the judge ended on this reply | |

## Limits

- An entity file that does not compile fails every item. Only query files are left out one by one (step 4).
- A mapping the framework refuses fails every item: the EF Core model and the NHibernate session factory are built over all entity files at once.
- Level 1 parses C# and XML. An HQL or SQL text file is not parsed. An HQL or LINQ query is first seen by the framework when its method is called, so a query the framework cannot build shows as the status `failed` of its item and not in `reached`.
- An input without items is judged to level 3 without calling any method.
- A method that takes a `DbContext` subclass is found only where that class is the one context of the reply. A method that takes an NHibernate `IStatelessSession` is not found: the judge supplies an `ISession`.
- A context of the reply whose `OnConfiguring` names a database of its own, without asking `IsConfigured`, runs against that database and not against the schema of the attempt, as it would in the reply's own project.
- An `IQueryOver` of NHibernate is not listed. It is read as a single object.
- The SQL of a Dapper item is recorded only where the driver emits its diagnostic events.
- The compiled reply runs inside the process of the judge, without isolation from it: it can read the environment of the container, which holds the login of the database of the judges and nothing else of the site. An item past its time limit keeps its thread and its connection until the verdict is written. The process then ends. In a batch that is the end of the worker, so the thread runs on beside the judgings after it.
- A batch shares one process. What a reply changes for the whole process stays for the judgings after it, except the static settings of Dapper, which the judge sets back: an `AppContext` switch, the default culture of the process, a static registry of NHibernate (`TypeFactory`, `Cfg.Environment`). A reply that ends the process ends only the judgings it was running, which are judged again (*Batch*).
- Items of one attempt run one after another over one loaded fixture. An item that writes rows into the tables of its schema is noted and the fixture is loaded again behind it (*Database*); a write into another schema or database, or one that a timed-out item makes after its fingerprint was read, is not seen. The reference rows are all read before the first item.
- Rows compare as the frameworks hand them over. A `float` column read as `double` and a `decimal` compare within the tolerance of step 9, not digit by digit.
- The array form of a reference (`IN @name`) is rewritten by text. A parameter name inside a string literal or a comment of the reference is rewritten too.
- The judge runs against the pinned SQL Server 2022 of `../compose.yml` by default. Until 2026-12-20 its default was SQL Server LocalDB on Windows, a 2025 engine, and the runs of 2026-12-17 were judged there; the effect of the engine on them is measured in `../../CHANGELOG.md`.
- A reply that hangs the worker outside an item (an endless loop in a static constructor while the model is built) is not limited by the time limit of an item.

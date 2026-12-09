# The .NET judge

Judges one reply for one of the targets `Dapper`, `EFCore` and `NHibernate`: it reads the files of the reply, compiles them against the pinned framework, runs every item of the input against SQL Server and compares the rows with the reference rows. It writes one verdict. It knows no producer.

The formats it reads and writes are defined in [`../../FORMATS.md`](../../FORMATS.md) (an input: section 2, a reply: section 5, a verdict: section 6.2, the command line: section 8). The levels are those of [`../../METHODOLOGY.md`](../../METHODOLOGY.md), section 6.

## Content

| Path | Content |
|---|---|
| `Judge/` | the program: `Judge.csproj`, its sources and `packages.lock.json` |
| `judge.sh` | builds the program when it is not built, then runs it with the arguments given |
| `selftest/` | two inputs, hand-made attempts, the expected results and the script that checks them |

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

Needs the .NET SDK 10 and a SQL Server the judge may create a database on. All commands from this folder.

```sh
dotnet build Judge/Judge.csproj --configuration Release

dotnet Judge/bin/Release/net10.0/Judge.dll <input folder> <attempt folder> --target <Framework> --out <verdict file> [--normalize] [--work <folder>]

bash judge.sh <input folder> <attempt folder> --target <Framework> --out <verdict file> [--normalize] [--work <folder>]
```

| Argument | Meaning |
|---|---|
| `<input folder>` | holds `input.json`. The verdict names the input by the last two parts of this path, `<set>/<input>`. |
| `<attempt folder>` | holds `reply.md`. Its name is the attempt identifier. Nothing is written into it. |
| `--target` | `Dapper`, `EFCore` or `NHibernate` |
| `--out` | the verdict file. Its folder is created. |
| `--normalize` | apply the repairs of the envelope before compiling (see *Normalization*) |
| `--work` | the files of the reply are written to `<folder>/<attempt>/`, with `--normalize` to `<folder>/<attempt>.normalized/`. That subfolder is deleted and written again on every run. Without `--work` a folder under the temporary folder of the system is used and deleted at the end. |

| Environment variable | Meaning | Default |
|---|---|---|
| `EXPERIMENTS_SQLSERVER` | ADO.NET connection string without a database | `Server=(localdb)\MSSQLLocalDB;Integrated Security=true;TrustServerCertificate=true` |
| `EXPERIMENTS_QUERY_TIMEOUT` | seconds per item, also the command timeout of the framework | 120 |
| `EXPERIMENTS_KEEP_SCHEMA` | `1` keeps the schema of the attempt after the run | not set |

| Exit code | Meaning |
|---|---|
| 0 | a verdict was written, whatever it says |
| 1 | no verdict: the input is defective (no `input.json`, no fixture, a reference that is missing, fails or returns another number of columns than the item has fields), the attempt folder holds no `reply.md`, or the database does not answer. The reason is on standard error. |
| 2 | wrong command line |

Standard output: one line `verdict`, attempt, target, `as received` or `normalized`, level reached, verdict, number of repairs, and one line `item`, name, status, detail for every item. Tab-separated.

## Database

- Database `Experiments`, created when missing with the collation `SQL_Latin1_General_CP1_CI_AS`.
- One schema per attempt: `x_` and the attempt identifier with every character other than a letter or a digit written as `_`. A normalized judging uses the same name with `_n` appended. A name longer than 100 characters is cut and closed with a hash of the whole name.
- The schema is dropped with everything in it (foreign keys pointing into it first) and created again from the fixture of the input before the items run, and dropped at the end. The fixture is the file `input.json` names as `fixture`, by default `fixture.sql` of the input. It has to lie in the input folder or in `_shared` of its set. No other file is read in its place.
- The fixture is split into batches at lines that hold `GO` alone. CRLF and LF are both read.
- `{{schema}}` is replaced by the schema name in the fixture, in every reference and in every file of the reply.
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
| `EFCore` | a `DbContext` over the SQL Server provider. Its model registers every public, non-abstract, non-static class declared in a file of role `CSharpEntity`, configured by attributes and conventions alone. A class of a file of another role is registered when the file is no query file and the class holds no query method, with a note. The model is built once. Every item gets a context of its own. | that context. A parameter of type `DbContext` takes it. |
| `NHibernate` | a session factory over the mapping documents: dialect `MsSql2012Dialect`, driver `MicrosoftDataSqlClientDriver`, `hbm2ddl.keywords` `none`. The attribute `assembly` of every mapping root is set to the name of the compiled assembly. A name the reply wrote there is replaced, with a note. Every item gets a session of its own. | `NHibernate.ISession` |

An exception here leaves the artifact at level 2, verdict `not accepted`. Every item is `failed` with the whole chain of exceptions. Otherwise the artifact is at level 3, verdict `ran`.

A query the framework refuses when its method is called is the status `failed` of that item. It does not lower `reached`.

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

| Value | Compared as |
|---|---|
| NULL | equal to NULL alone |
| boolean | itself |
| integer types, enumerations | exactly, as whole numbers |
| a number against a number where one is `decimal`, `double` or `float` | numerically: 5 equals 5.0, 5 differs from 5.5. Tolerance 1e-9 relative to the larger value, at least 1e-9 absolute. |
| string, `char` | exactly. Letter case and trailing spaces count. |
| `DateTime`, `DateOnly` | ISO text with milliseconds, without a zone |
| `DateTimeOffset` | ISO text with milliseconds and offset |
| `TimeSpan`, `TimeOnly` | `hh:mm:ss.fff`, with days in front where there are any |
| `Guid` | lower-case text |
| `byte[]` | hexadecimal text |

A boolean never equals a number, and a string never equals a number or a moment. A field whose type family (integer, floating, decimal, …) differs between the reference and the item is named in the item's `notes`, whether the values are equal or not.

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
- `errors`: parse and compiler diagnostics, or why the reply holds no file. `notes`: every tolerance used and every file left out. `repairs`: see below.
- Every item carries every field. A field that has no value is `null`. `expected` and `actual` are row counts.
- An input without `items` is judged to level 3, and `items` is empty.

## Normalization

Without `--normalize` the artifact is judged as received: nothing is changed in any file but `{{schema}}`. The tolerances of an as-received judging are the reader of step 1, the fallback of step 2 for a file without a role of the target, the replaced `assembly` attribute and the registration rule of step 5, and the rules of step 7 for finding the method and binding its arguments. Each use of one is in `notes`.

With `--normalize` the judge applies the closed list below, in this order, before the result is compiled. Each repair made is one sentence in `repairs`, naming the file.

| | Repair | Applied to |
|---|---|---|
| 1 | **Extension.** The file gets the extension its role implies: `.cs` for `CSharpEntity`, `CSharpQuery`, `CSharpLinqQuery`. `.hbm.xml` for `XML`. `.hql` for `HqlQuery`. `.sql` for `SqlQuery`. An extension of another kind is replaced. | a file with a role of the target whose name does not end in the extension of the role (for `XML`: in `.xml`) |
| 2 | **Wrapper class.** The methods are wrapped in `public static class <FirstMethod>Query`. Where an earlier file of the reply already got that name (an HQL form and a LINQ form of one query), the class is named `<File>Wrapper` after the file. A method without an access modifier gets `public`, a method without `static` gets `static`. A file without a namespace gets the namespace of the entity files, when the files of role `CSharpEntity` declare exactly one. | a compiled file that holds nothing but using directives and bare methods, at the top level or directly in one namespace |
| 3 | **Using directives.** The file gets every directive of the target's list it lacks, before its first using directive. The repair is kept only when the file compiles without an error afterwards. | a compiled file in which the compiler reports an error |

The lists of repair 3:

| Target | Using directives |
|---|---|
| `Dapper` | `System.Data`, `Dapper` |
| `EFCore` | `Microsoft.EntityFrameworkCore`, `System.ComponentModel.DataAnnotations`, `System.ComponentModel.DataAnnotations.Schema` |
| `NHibernate` | `NHibernate`, `NHibernate.Linq` |

No repair reads or changes a mapping attribute, a mapping document, a type, a name the reply chose for a class or a member, or a query text. A using directive of a namespace of the reply itself is not added.

## Self-test

`selftest/` holds two inputs over the tables of a small shop, the hand-made attempts and `expected.tsv`. It reads nothing outside its folder.

```sh
bash selftest/selftest.sh
```

The script builds the judge, runs every row of `expected.tsv` and fails when the level reached, the verdict, the number of repairs or the status of an item differs. Verdicts and extracted files go to `selftest/out/`, which git ignores.

| Input | Source | Fixture | Items |
|---|---|---|---|
| `Shop-Dapper` | Dapper | `_shared/shop-fixture.sql`, seven tables | `FindAverageInAProjection` (no argument), `FindLinesFromAQuantity` (a number, ordered) |
| `Shop-EFCore` | EF Core | its own `fixture.sql`, four tables | `FindOuterJoinWithAFilterInOn` (no argument), `FindOrdersPlacedSince` (a moment and an array) |

| Attempt | Target | As received | Normalized |
|---|---|---|---|
| `efcore-right` | `EFCore` | 3, both items agree | the same |
| `efcore-wrong-no-cast`: an average over an integer column without the cast | `EFCore` | 3, the average differs (5.5, 1.5, 6.5 against 5, 1, 6), the other item agrees | the same |
| `efcore-right-formatting`: prose around, CRLF, fences of four backticks and of tildes, a fence without a tag, emphasis, a heading mark and a quote mark around `FILE:` lines, a role in lower case | `EFCore` | 3, both items agree | |
| `efcore-not-compiling`: a query file uses a member the entity does not have | `EFCore` | 1, that item failed, the other agrees | the same, no repair |
| `efcore-syntax-error`: a query file is cut off | `EFCore` | 0, that item failed, the other agrees | |
| `efcore-envelope`: a using directive missing in one query file, the other a bare method in a `.txt` file | `EFCore` | 1, both items failed | 3, both items agree, three repairs |
| `efcore-source`: the files of the input `Shop-EFCore` themselves | `EFCore` | 3, both items agree | |
| `nhibernate-right`: HQL | `NHibernate` | 3, both items agree | the same |
| `nhibernate-wrong-filter-in-where`: the filter of the outer join moved into `where` | `NHibernate` | 3, two rows missing, the other item agrees | |
| `nhibernate-linq-form`: the LINQ provider, role `CSharpLinqQuery`, a list parameter | `NHibernate` | 3, both items agree | |
| `nhibernate-not-accepted`: a mapping names a property the class does not have | `NHibernate` | 2, both items failed | the same |
| `nhibernate-envelope`: a mapping document named `.hbm`, a query file that is a bare method without modifiers and without using directives | `NHibernate` | 1, that item failed, the other agrees | 3, both items agree, three repairs |
| `dapper-right` | `Dapper` | 3, both items agree | the same |
| `dapper-unreadable`: no `FILE:` line | `Dapper` | 0, both items failed | the same |

## Limits

- An entity file that does not compile fails every item. Only query files are left out one by one (step 4).
- A mapping the framework refuses fails every item: the EF Core model and the NHibernate session factory are built over all entity files at once.
- Level 1 parses C# and XML. An HQL or SQL text file is not parsed. An HQL or LINQ query is first seen by the framework when its method is called, so a query the framework cannot build shows as the status `failed` of its item and not in `reached`.
- An input without items is judged to level 3 without calling any method.
- An EF Core reply that declares its own `DbContext` subclass in an entity file gets that class registered as an entity, and the model fails.
- A method that takes a `DbContext` subclass of the reply, or an NHibernate `IStatelessSession`, is not found: the judge supplies its own context and an `ISession`.
- An `IQueryOver` of NHibernate is not listed. It is read as a single object.
- The SQL of a Dapper item is recorded only where the driver emits its diagnostic events.
- The compiled reply runs inside the process of the judge, without isolation. An item past its time limit keeps its thread and its connection until the verdict is written. The process then ends.
- Items of one attempt run one after another over one loaded fixture. An item that writes rows changes what the later items read. The reference rows are all read before the first item.
- Rows compare as the frameworks hand them over. A `float` column read as `double` and a `decimal` compare within the tolerance of step 9, not digit by digit.
- The array form of a reference (`IN @name`) is rewritten by text. A parameter name inside a string literal or a comment of the reference is rewritten too.
- The judge was run against SQL Server LocalDB 17 on Windows. Another edition and another operating system are not tried.

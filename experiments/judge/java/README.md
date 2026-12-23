# The Java judge

Judges one reply for one of the targets `Hibernate`, `EclipseLink` and `MyBatis`: it reads the files of the reply, compiles the Java files against the pinned framework, runs every item of the input against SQL Server and compares the rows with the reference rows. It writes one verdict. It knows no producer.

The formats it reads and writes are defined in [`../../FORMATS.md`](../../FORMATS.md) (an input: section 2, a reply: section 5, a verdict: section 6.2, the command line: section 8). The levels are those of [`../../METHODOLOGY.md`](../../METHODOLOGY.md), section 6. The .NET judge in [`../dotnet/`](../dotnet/) has the same interface and writes verdicts of the same shape.

Everything Java runs in a container. The host needs Docker and a shell (Git Bash on Windows, any shell on Linux). No JDK and no Maven are needed on the host.

## Content

| Path | Content |
|---|---|
| `pom.xml`, `src/` | the program, Maven artifact `experiments-judge-java`, package `experiments.judge` |
| `libs/<target>/pom.xml` | the class path a reply of that target is compiled against |
| `Dockerfile` | the image: every dependency resolved and the judge built at image build |
| `../compose.yml` | the service `sqlserver` (the database of both judges) and the service `judge-java` |
| `judge.sh` | the judge by its command line, started from the host |
| `selftest/` | two inputs, hand-made attempts, the expected results and the script that checks them |

## Pinned versions

| Component | Version |
|---|---|
| image of the judge | `maven:3.9.11-eclipse-temurin-25-noble` (JDK 25) |
| Hibernate ORM (`org.hibernate.orm:hibernate-core`) | 7.4.5.Final |
| EclipseLink (`org.eclipse.persistence:eclipselink`) | 5.0.0 |
| MyBatis (`org.mybatis:mybatis`) | 3.5.19 |
| Jakarta Persistence | the version both JPA providers bring (3.2) |
| `com.microsoft.sqlserver:mssql-jdbc` | 13.4.0.jre11 |
| SQL Server | `2022-CU27-GDR1-ubuntu-22.04`, pinned by digest in `../compose.yml` |

`pom.xml` and `libs/*/pom.xml` pin them. The class path the judge runs on (`lib/`) holds all three frameworks and the driver. A reply is compiled against the closure of its target alone (`lib-hibernate/`, `lib-eclipselink/`, `lib-mybatis/`).

## Build and run

All commands from the folder `experiments/`.

```sh
# The database: started once, kept between runs in a named volume.
docker compose -f judge/compose.yml up -d --wait sqlserver

# The image of the judge. This step needs the network (Maven Central). A run does not.
docker compose -f judge/compose.yml --profile judge build judge-java

# One judging.
bash judge/java/judge.sh <input folder> <attempt folder> --target <Framework> --out <verdict file> [--normalize] [--work <folder>]

# Many judgings in one container and one JVM.
bash judge/java/judge.sh --batch <file>

# Stop the database. Its volume stays.
docker compose -f judge/compose.yml stop sqlserver
```

`judge.sh` starts `sqlserver` when it is not up and builds the image when there is none.

| Argument | Meaning |
|---|---|
| `<input folder>` | holds `input.json`. The verdict names the input by the last two parts of this path, `<set>/<input>`. |
| `<attempt folder>` | holds `reply.md`. Its name is the attempt identifier. Nothing is written into it. |
| `--target` | `Hibernate`, `EclipseLink` or `MyBatis` |
| `--out` | the verdict file. Its folder is created. |
| `--normalize` | apply the repairs of the envelope before compiling (see *Normalization*) |
| `--work` | the files of the reply are written to `<folder>/<attempt>/`, with `--normalize` to `<folder>/<attempt>.normalized/`. That subfolder is deleted and written again on every run. Without `--work` a folder inside the container is used and lost with it. |
| `--batch <file>` | a tab-separated file. Either a table with the header `input`, `attempt`, `target`, `out`, `normalize`, `work` and one row per verdict (`normalize` is `yes` or empty, `work` may be empty), or one command line per line, its arguments separated by tabs (by spaces where no path holds one). Empty lines and lines that open with `#` are skipped. A line that cannot be judged does not stop the others. |

Relative paths are read from the current folder. In the container the judge (`Main`) is a supervisor: it starts a worker JVM with its own options and class path, hands it the judgings one after another and prints what it reports. A reply that ends the worker (`System.exit`, a crash of the JVM, an exhausted heap under `-XX:+ExitOnOutOfMemoryError`) ends only the judging it was in: that one is judged again alone in a new worker, the judgings after it go on in another, and the one that ends a worker alone gets a verdict at level 0 (*The verdict*). `judge.sh` maps the paths into the container: a folder under `experiments/` is read through the read-only mount `/experiments`, another folder gets a read-only mount of its own whose path ends in the last two parts of the folder's path, so that the attempt, its schema and the input keep their names, and the folders of `--out` and `--work` are mounted writable. A batch runs in containers of at most `EXPERIMENTS_BATCH_SIZE` judgings (default 40), each with one JVM.

| Environment variable | Read by | Meaning | Default |
|---|---|---|---|
| `EXPERIMENTS_JDBC` | the judge | JDBC URL of the server, without a database | set by `compose.yml` to the service `sqlserver` |
| `EXPERIMENTS_JDBC_USER`, `EXPERIMENTS_JDBC_PASSWORD` | the judge | the login. Without a user the URL has to carry it. | `sa` and the password of `sqlserver` |
| `EXPERIMENTS_QUERY_TIMEOUT` | the judge | seconds per item, also the statement timeout given to the framework | 120 |
| `EXPERIMENTS_KEEP_SCHEMA` | the judge | `1` keeps the schema of the attempt after the run | not kept |
| `EXPERIMENTS_SA_PASSWORD` | `compose.yml` | the `sa` password of `sqlserver` | `Experiments_123` |
| `EXPERIMENTS_SQL_PORT` | `compose.yml` | the host port of `sqlserver` | 1450 |
| `EXPERIMENTS_OUT` | `compose.yml` | the host folder mounted at `/out`, for a judge started without `judge.sh` | `judge/java/work` |
| `EXPERIMENTS_BATCH_SIZE` | `judge.sh` | judgings per container | 40 |

`compose.yml` presets the three JDBC variables to its own `sqlserver` and passes `EXPERIMENTS_QUERY_TIMEOUT` and `EXPERIMENTS_KEEP_SCHEMA` on from the shell.

| Exit code | Meaning |
|---|---|
| 0 | every verdict was written, whatever it says |
| 1 | a verdict is missing: the input is defective (no `input.json`, no fixture, a reference that is missing, fails, times out or returns another number of columns than the item has fields), the attempt folder holds no `reply.md`, the database or Docker does not answer (also when the database stops answering between two items), a file cannot be read or written, or a worker JVM ended before it began a judging. The reason is on standard error. A reply the judge ends on is no such case: it gets a verdict (*The verdict*). |
| 2 | wrong command line |

Standard output: one line `verdict`, attempt, target, `as received` or `normalized`, level reached, verdict, number of repairs, and one line `item`, name, status, detail for every item. Tab-separated.

### Without `judge.sh`

The service takes container paths. `/experiments` is the folder `experiments/`, read-only. `/out` is the folder `EXPERIMENTS_OUT` names.

```sh
docker compose -f judge/compose.yml run --rm -T judge-java \
  /experiments/inputs/<set>/<input> /experiments/runs/<run>/attempts/<attempt> \
  --target Hibernate --out /out/<attempt>.json --work /out/work
```

## Container and network

- `compose.yml` has the project name `experiments` and shares nothing with any other compose project.
- `sqlserver` keeps its data in the volume `experiments_sqlserver-data`, is limited to 2 GB of memory and publishes its port on the host (1450), where the driver of the tool reaches its catalog database.
- `judge-java` is limited to 2 GB of memory (the JVM to a 1 GB heap), does not restart and is removed after every run.
- A reply is untrusted code, and the judge runs it. `judge-java` joins one network only, `judge`, which is internal: the container reaches `sqlserver` and nothing else, not the host and not the internet. `sqlserver` is also on a second network, which carries its published port.
- The reply reads `experiments/` and cannot write it. It writes the folders of `--out` and `--work` and the schema of its attempt.

## Database

- Database `Experiments`, created when missing with the collation `SQL_Latin1_General_CP1_CI_AS`.
- One schema per attempt: `x_` and the attempt identifier with every character other than a letter or a digit written as `_`. A normalized judging uses the same name with `_n` appended. A name longer than 100 characters is cut and closed with a hash of the whole name.
- The schema is dropped with everything in it (foreign keys pointing into it first) and created again from the fixture of the input before the items run, and dropped at the end. The fixture is the file `input.json` names as `fixture`, by default `fixture.sql` of the input. It has to lie in the input folder or in `_shared` of its set. No other file is read in its place.
- The fixture is split into batches at lines that hold `GO` alone. CRLF and LF are both read, in every file the judge reads.
- `{{schema}}` is replaced by the schema name in the fixture, in every reference and in every file of the reply.
- After every item the judge reads a fingerprint of the tables of the schema: per table its row count and `CHECKSUM_AGG(BINARY_CHECKSUM(*))`, read uncommitted. Where it differs from the fingerprint after the fixture was loaded (DML in a reply, a flush, an `executeUpdate`), the item's `notes` say which tables changed, and the schema is dropped and loaded again from the fixture before the next item (waiting at most ten seconds for a lock). The status of that item stays what its rows gave. A synonym of a benchmark fixture is no table and is not read: the data sets are read-only databases. A reload that fails is noted, and the later items read the schema as the item left it.
- The schema is not created when the reply does not compile far enough to run an item. For an input without items the judge creates the database and no schema, because a JPA provider connects when it builds its factory.
- Judges of different attempts can run at the same time, and so can the two judgings of one attempt. The judge touches nothing on the server but the database `Experiments` and its own schema.

## Steps

### 1. Read the reply

Every line `FILE: <name> | <role>` and the fenced block below it is a file. Tolerated: emphasis, `#`, `>`, `-` and backticks around the line, a fence of three or more backticks or tildes with or without a language tag, CRLF, blank lines between the line and the block. Text around the blocks, the `REPORT:` block and a block under no `FILE:` line are no files. A reply that ends inside a block is noted.

A file name is made safe (no root, no `..`, no character a file system refuses). The second file of a name gets `-2` before its extension.

### 2. Decide the use of every file

| File | Use |
|---|---|
| role `JavaEntity`, `JavaQuery`, name ends in `.java` | compiled |
| role `XML`, target `MyBatis`, name ends in `.xml` | mapper document |
| role `JpqlQuery`, `SqlQuery` | written out, not read: the method is what runs |
| a role of the target, the name without the extension of the role (`.java`, `.xml`, `.jpql`, `.sql`) | left out, with a note |
| no role, or a role the target does not have | taken by the extension, with a note: `.java` is compiled, `.xml` is a mapper document of MyBatis, anything else is not read |

The roles of a target are those of the reply format: `Hibernate` and `EclipseLink` have `JavaEntity`, `JavaQuery`, `JpqlQuery` and `SqlQuery`, `MyBatis` has `JavaEntity`, `XML` and `JavaQuery`.

### 3. Level 1, read

Every compiled file is parsed by the Java compiler and every mapper document as XML, its document type not fetched. A syntax error or a document that is not well-formed leaves the artifact at level 0, verdict `unreadable`, with the diagnostics in `errors`. So does a reply without any file.

### 4. Level 2, compile

All compiled files are compiled together, in-process, by the compiler of the JDK (`javax.tools`).

- Language level: Java 25. Options `-parameters -proc:none`. A warning is no error.
- The compiler sees every file under the name the reply gave it, so a public type has to stand in the file of its name.
- No import is implicit beyond `java.lang`. Every other import has to stand in the file.
- Class path: the closure of the target's artifact alone. A Hibernate reply does not see EclipseLink or MyBatis.

An error leaves the artifact at level 1, verdict `not compiled`, with the compiler diagnostics in `errors`.

**A file that fails does not fail every item.** When the whole does not compile, the judge compiles the files that are no query files (every role but `JavaQuery`) and adds each query file that compiles beside them alone. The query files that do not are left out, with a note. The items found in the rest are judged as in the steps below. An item whose name stands in a file left out, as a type or before a parenthesis, is `failed` with the name of that file. `reached` and `verdict` stay those of the whole artifact. Where the common files do not compile, where no query file compiles, or where the query files compile alone and not together, every item is `failed`.

### 5. Level 3, accept

The classes of the reply are loaded by a class loader of their own, one per judging.

| Target | What is built | A query method |
|---|---|---|
| `Hibernate` | an entity manager factory, by `HibernatePersistenceProvider.createContainerEntityManagerFactory` over a persistence unit made in code. It lists every class of the reply that carries `@Entity`, `@Embeddable`, `@MappedSuperclass` or `@Converter`, nested classes included, and nothing else. Dialect `SQLServerDialect`, no schema generation, shared cache mode `NONE`. | public static, its first parameter takes the `EntityManager` |
| `EclipseLink` | the same unit through `org.eclipse.persistence.jpa.PersistenceProvider`. Platform `SQLServer`, no weaving, no shared cache (shared cache mode `NONE`, `eclipselink.cache.shared.default` `false`): an item reads what the database holds, also after the fixture was loaded again. The first entity manager is opened at once, so a mapping EclipseLink refuses at deployment is refused here. | the same |
| `MyBatis` | a `Configuration` made in code with default settings (`mapUnderscoreToCamelCase` off, no type alias registered). Every mapper document of the reply is parsed, every interface of the reply is added as a mapper, and every statement is built at once. | a method of a registered mapper interface that is not static |

An exception here leaves the artifact at level 2, verdict `not accepted`. `errors` holds the whole chain of exceptions, down to the innermost, and every item is `failed` with the same text; an input without items has the reason in `errors` alone. Otherwise the artifact is at level 3, verdict `ran`. The classes a persistence unit lists are named in `notes`.

A query the framework refuses when its method is called is the status `failed` of that item. It does not lower `reached`.

### 6. Reference rows

Before any item runs, the reference of every item is executed over plain JDBC on the freshly loaded fixture and read by position.

- Parameters are the `args` of the item by name, each `@name` of the text becoming a parameter marker. A whole number is sent as `int` (`bigint` where it does not fit), another number as `decimal`, a string of the form `2024-01-31T00:00:00` as `datetime2`, a string of the form of a GUID as `uniqueidentifier`, another string as `nvarchar`, `true` and `false` as `bit`, `null` as NULL. A name that is no argument stays in the text.
- An array argument has to stand after `IN`, as `IN @name` or `IN (@name)`. It becomes one marker per element. An empty array becomes a list without rows.
- The number of columns has to equal the number of `fields`.
- Columns of the types `uniqueidentifier`, `date`, `time`, `datetime`, `datetime2`, `smalldatetime` and `datetimeoffset` are read as `UUID` and the `java.time` types.

A reference that fails is a defect of the input: exit code 1, no verdict.

### 7. Find and call the method

The method of an item is found among the query methods of step 5 by its name:

1. the name with its first letter in lower case,
2. the name as the item writes it (noted),
3. the name in any letter case (noted),
4. a method of a class named `<Item>` or `<Item>Query`, or a method named `<Item>Query` (noted),
5. where the input has one item and every query method of the reply has one name: that method (noted). A source that names no query gives a producer no name to write.

Of several methods with the name, the one declared in a file of role `JavaQuery` runs, otherwise the first (noted). No such method: status `missing`, with the query methods of the reply listed.

Arguments are bound to the parameters by name (`Hibernate`, `EclipseLink`: the parameters after the first, by the name the class file keeps. `MyBatis`: by `@Param`, otherwise by the name the class file keeps), then by name in another letter case. When parameters and arguments are left over in the same number, they are bound by position (noted). A parameter without an argument fails the item. An argument no parameter takes is noted.

| Parameter type | Accepted JSON value |
|---|---|
| `int`, `long`, `short`, `byte`, `double`, `float` and their classes, `BigDecimal`, `BigInteger` | number, a string that holds one, a boolean (1 or 0). A fraction for an integer parameter fails. |
| `String`, `CharSequence` | string. Another value as its JSON text. |
| `boolean`, `Boolean` | `true`, `false`, a string that holds one, a number (0 is false) |
| `LocalDateTime`, `LocalDate`, `LocalTime`, `OffsetDateTime`, `Instant`, `java.sql.Timestamp`, `java.sql.Date`, `java.util.Date`, `Duration`, `UUID`, `char` | string |
| an enumeration | its name as a string, or its ordinal |
| an array, `Collection<T>`, `List<T>`, `Set<T>`, `Iterable<T>`, another collection class with a constructor without parameters | array, each element bound as `T` |
| `Object`, `Number`, `Comparable`, `Serializable` | as in step 6: `Integer`, `Long`, `BigDecimal`, `LocalDateTime`, `UUID`, `String`, `Boolean`, a list |
| a class type | `null`. A primitive parameter refuses it. |

The call runs on a worker thread under the time limit. What it returns is read as follows.

- `Hibernate`, `EclipseLink`: a `Query` or `TypedQuery` gets the hint `jakarta.persistence.query.timeout` and is listed by `getResultList()`. Another object with a `getResultList()` is listed by it (noted). Anything else is read as it is (noted): a collection, a stream, an iterator, an array, an `Optional`, or a single object as one row.
- `MyBatis`: the method is called through `SqlSession.getMapper`. A list is its rows. A `Cursor` is read to its end. A map returned under `@MapKey` gives its values as rows (noted), another map is one row (noted).

An exception of the call is the status `failed` with the whole chain of exceptions.

`sql` of an item: `Hibernate` the statements its statement inspector sees, `EclipseLink` the entries of its log category `sql` (with the bound values), `MyBatis` the statements a plugin sees on `StatementHandler.prepare`. It is recorded for a failed item too.

### 8. Read the rows

Every row becomes the values of `fields`, in their order:

| Row | Read |
|---|---|
| a `Map` | by key, then by key in another letter case |
| `Object[]`, a `jakarta.persistence.Tuple` | by position. The number of values has to equal the number of fields. |
| a scalar (number, string, boolean, date and time types, `UUID`, `byte[]`, an enumeration) | the one value. The item has to have one field. |
| a record | by component, by name, then by name in another letter case |
| any other object (an entity, a domain class) | by public getter `getX` or `isX`, then by field `x` of the class or a superclass, whatever its visibility, by name in any letter case. Methods of `Object` are not getters. |

A row that cannot be read so is the status `differs`, with the reason in `notes`.

### 9. Level 4, compare

Reference rows and rows of the item compare as a multiset: every reference row takes the first equal row not yet taken. Where the item is `ordered` and the multisets are equal, the rows also compare position by position, and another order is `differs`.

Values compare by the rule both judges share, written in [`../README.md`](../README.md#comparing-values) and checked against [`../values-parity.tsv`](../values-parity.tsv) by the self-test. The Java types:

| Value | Compared as |
|---|---|
| NULL | equal to NULL alone |
| `Boolean` | equal to a `Boolean` of the same value alone, never to a number or a text |
| `Byte`, `Short`, `Integer`, `Long`, `BigInteger`, `BigDecimal` and another `Number` | exactly, by value: 5 equals 5.0, 3000000001 differs from 3000000000 |
| `Double`, and `Float` taken as its shortest round-trip decimal (`Float.toString`: 0.1, not 0.100000001490116) | numerically against any number, with a tolerance of 1e-9 relative to the larger value, at least 1e-9 absolute |
| an enumeration | against a string by its name, against a number by its ordinal, against another enumeration by its name |
| `String`, `Character`, `char[]` | exactly. Letter case and trailing spaces count. |
| `LocalDateTime`, `LocalDate`, `java.sql.Timestamp`, `java.sql.Date`, `java.util.Date` (in the zone of the JVM), `Instant` (in UTC) | ISO text cut to milliseconds, without a zone. A `LocalDate` is its midnight. |
| `OffsetDateTime`, `ZonedDateTime` | ISO text cut to milliseconds, with the offset |
| `LocalTime`, `java.sql.Time`, `Duration` | `hh:mm:ss.fff`, with days in front where there are any |
| `UUID` | lower-case text |
| `byte[]` | lower-case hexadecimal text |

A flag never equals a number, and a text never equals a number or a moment. A field whose type family (integer, floating, decimal, …) differs between the reference and the item is named in the item's `notes`, whether the values are equal or not.

Status of an item: `agrees`, `differs` (other rows, another order, or a row that cannot be read by the fields), `failed` (an exception, the time limit, arguments that cannot be bound, a file that does not compile, a level not reached), `missing` (no method of that name). `missingRows` and `extraRows` hold at most ten rows each. The full counts are in `notes` when there are more.

## Reading rules of the Java targets

Each is noted in the item's `notes` when it is used.

- **MyBatis leaves a NULL column out of a map row** (`callSettersOnNulls` is off by default). A key that is absent from one row and present in another is read as NULL. A key absent from every row is `differs`, also where every value would be NULL.
- **A field named after a Java keyword** (`Class`, `Default`) cannot be a bean property under that name. Where no member has the name, the one getter or field whose name contains it is read (`getBadgeClass()`, `class_`). A name that does not contain it is not found.
- **A parameter name is taken from the class file.** The reply is compiled with `-parameters`, so the names are there.

## The verdict

| `reached` | `verdict` | Meaning |
|---|---|---|
| 0 | `unreadable` | no file, or a file that does not parse |
| 1 | `not compiled` | the files parse and do not compile as a whole |
| 2 | `not accepted` | they compile, and the framework refuses the mapping |
| 3 | `ran` | the framework accepted the mapping. The items say the rest. |

- `attempt` is the name of the attempt folder. `cell` is its leading `c` with ten hexadecimal digits where the name starts so and a `-` follows, otherwise empty. `input` is `<set>/<input>` from the path of the input folder.
- `files` lists the files of the reply with the name and the role the reply states, before any repair.
- `errors`: the reason of every verdict but `ran`: why the reply holds no file, the parse and compiler diagnostics, or the chain of exceptions of a refused mapping. `notes`: every tolerance used and every file left out. `repairs`: see below.
- Every item carries every field. A field that has no value is `null`. `expected` and `actual` are row counts.
- `server` is `SERVERPROPERTY('ProductVersion')` of the server the items ran on (`16.0.…` for the pinned SQL Server 2022), `null` where the judging touched no schema.
- An input without `items` is judged to level 3, and `items` is empty.
- **A reply the judge ends on gets a verdict at level 0**: an exception outside every item that the judge does not expect, or a reply that ends the worker JVM alone (*Build and run*). `reached` is 0, `verdict` `unreadable`, `errors` holds the sentence `the judge ended on this reply: …` with the reason, `notes` says that the verdict is set so, and every item is `failed` with the same sentence. Such a reply scores no better than one that does not parse. Before it is written the judge asks the database for `SELECT 1`; where that fails, the failure is the database's, and no verdict is written.

## Normalization

Without `--normalize` the artifact is judged as received: nothing is changed in any file but `{{schema}}`, which is replaced by the schema of the attempt in both verdicts. The tolerances of an as-received judging are the reader of step 1, the fallback of step 2 for a file without a role of the target, and the rules of steps 7 and 8 for finding the method, binding its arguments and reading its rows. Each use of one is in `notes`.

With `--normalize` the judge applies the closed list below, in this order. Each repair made is one sentence in `repairs`, naming the file.

| | Repair | Applied to |
|---|---|---|
| 1 | **Extension.** The file gets the extension its role implies: `.java` for `JavaEntity` and `JavaQuery`, `.xml` for `XML`, `.jpql` for `JpqlQuery`, `.sql` for `SqlQuery`. It is appended, or it replaces an extension no role of the target implies. | a file with a role of the target whose name does not end in the extension of the role. A file that carries the extension of another role of the target is left as it is, with a note. |
| 2 | **One file per public type.** The file becomes one file per public top-level type, named after the type, each with the package statement and the imports of the original. A type that is not public stays with the public type before it. | a compiled file that declares two or more public top-level types |
| 3 | **Wrapper type.** The methods are wrapped in `public class <File>`, named after the file, as they stand: no modifier is added, so a JPA query method has to say `public static` itself to be found (step 7; the .NET judge adds `public` and `static`). A file without a package statement gets the package of the files that declare types, where they state exactly one. For `MyBatis`, where no method has a body, in `public interface <File>`; where every method of the file is the `id` of a statement of mapper documents of the reply that name one namespace, in the interface that namespace names instead, in its package, and the file takes its name (`<Interface>.java`). That interface is the one the reply says its statements belong to; the rule is left for the one of the file name where the name is no identifier, the file states another package, or the reply holds that type or a file of that name. The package statement and the imports stay in front. | a compiled file that declares no type and holds, after its package statement and its imports, at least one parenthesis |
| 4 | **Mapper namespace** (`MyBatis`). The attribute `namespace` of the root element is set to the full name of the interface. | a mapper document that holds a statement (`select`, `insert`, `update`, `delete`) and whose namespace is not that interface, where the reply declares exactly one interface |
| 5 | **Imports.** The file gets a single-type import for every simple name the compiler reports as a class it cannot find in that file, where the standard list of the target holds a type of that name; of several, the first in the order of the list. The imports go after the package statement. The repair is kept only for a file that compiles without an error afterwards, and taken out again of one that does not. | a compiled file, every file of it parsed, in which the compiler reports such a name. The compilation is repeated, at most five times. |

The standard list of repair 5, asked in this order:

| Target | Types |
|---|---|
| every target | `java.io.Serializable`. `java.math.BigDecimal`, `BigInteger`. `java.time.Duration`, `Instant`, `LocalDate`, `LocalDateTime`, `LocalTime`, `OffsetDateTime`, `ZonedDateTime`. `java.util.ArrayList`, `Collection`, `Collections`, `HashMap`, `HashSet`, `LinkedHashMap`, `List`, `Map`, `Objects`, `Optional`, `Set`, `UUID`. `java.util.stream.Collectors`. |
| `Hibernate` | every public type of the package `jakarta.persistence`, then of `org.hibernate.annotations`, at the pinned versions |
| `EclipseLink` | every public type of the package `jakarta.persistence`, then of `org.eclipse.persistence.annotations`, then of `org.eclipse.persistence.config` (`QueryHints`, `HintValues`, …), at the pinned versions |
| `MyBatis` | every public type of the package `org.apache.ibatis.annotations`, at the pinned version |

Repairs 1 to 4 work on the outline of a file: its package statement, its imports and its top-level type declarations, found with comments and literals blanked. No repair reads or changes a mapping annotation, a mapper statement, a type, a name the reply chose for a class or a member, or a query text. An import is added only for a name the compiler could not resolve, so a file that compiles is never changed by repair 5.

## Self-test

`selftest/` holds an input over the tables of a small shop (`inputs/shop/lines-Dapper`, fixture and schema in `inputs/shop/_shared/`) and one without items (`inputs/shop/no-items-Dapper`), the hand-made attempts and `expected.tsv`. It reads nothing outside its folder.

```sh
bash judge/java/selftest/selftest.sh
```

The script judges every row of `expected.tsv` in one batch and fails when the level reached, the verdict, the number of repairs or the status of an item differs. It also fails when the verdict of `hibernate-exit` does not name the end of the JVM, when `errors` of a refused mapping lacks the reason of the framework, with items or without, when the verdict of `hibernate-mutates` does not note the changed fixture on exactly one item, when a verdict that ran its items names no server or one that touched no schema names one, and when the comparison of values does not hold for every row of `../values-parity.tsv` (`judge-java --check-values /experiments/judge/values-parity.tsv`). The rows after `hibernate-exit` show that the judgings after a reply that ends the JVM go on. Verdicts and extracted files go to `selftest/work/`, which git ignores.

The items of `lines-Dapper`: `FindFiltering` (no argument, returns entities), `FindLinesOfProducts` (an array, a projection), `FindCheapProducts` (a number, a projection, ordered).

| Attempt | Target | As received | Normalized |
|---|---|---|---|
| `hibernate-right` | `Hibernate` | 3, every item agrees | the same, no repair |
| `eclipselink-right`: prose around, fences of four backticks and of tildes, a fence without a tag, emphasis, a heading mark, a quote mark and backticks around `FILE:` lines, a role in lower case, a block that is no file | `EclipseLink` | 3, every item agrees | |
| `mybatis-right` | `MyBatis` | 3, every item agrees | the same, no repair |
| `jpa-mapping-kinds`: an `@EmbeddedId` of an `@Embeddable` class, columns of a `@MappedSuperclass`, a `@Converter`, an enumeration and a class without any annotation | `Hibernate`, `EclipseLink` | 3, every item agrees | |
| `mybatis-two-documents`: a result map and a fragment that only a second mapper document declares, a domain interface that is no mapper | `MyBatis` | 3, every item agrees | |
| `hibernate-wrong`: a filter lost in one query, the order turned round in another | `Hibernate` | 3, one item has a row too many, one has the rows in another order, one agrees | |
| `eclipselink-not-compiled`: a query file calls a method the entity manager does not have | `EclipseLink` | 1, that item failed, the others agree | the same, no repair |
| `eclipselink-not-accepted`: an entity without an identifier | `EclipseLink` | 2, every item failed | |
| `eclipselink-not-accepted-no-items`: the same reply for the input without items | `EclipseLink` | 2, the reason in `errors` | |
| `mybatis-not-accepted-no-items`: a mapper document whose `resultType` names no class, for the input without items | `MyBatis` | 2, the reason in `errors` | |
| `hibernate-right-no-items`: a right reply for the input without items | `Hibernate` | 3, no item | |
| `mybatis-partial`: one query is not in the reply | `MyBatis` | 3, that item missing, the others agree | |
| `hibernate-envelope`: two public classes in one file, a query file named `.txt`, imports left out of three classes | `Hibernate` | 1, every item failed | 3, every item agrees, five repairs |
| `eclipselink-bare-method`: a query file that holds its imports and a bare method | `EclipseLink` | not in `expected.tsv`: the parser of Java 25 reads a file without a class as a compact source file, and whether it stops at level 0 or 1 is not fixed here | 3, every item agrees, one repair |
| `eclipselink-native-hint`: a bare method without imports that hands native SQL to `createNativeQuery` with the hint `QueryHints.PARAMETER_DELIMITER`, as the query of a query file | `EclipseLink` | not in `expected.tsv`, as `eclipselink-bare-method` | 3, every item agrees, three repairs |
| `mybatis-envelope`: imports left out of the domain class and of the mapper interface, a mapper document whose namespace names no interface | `MyBatis` | 1, every item failed | 3, every item agrees, three repairs |
| `mybatis-bare-methods`: three bare query methods in files named `JavaQuery`, `JavaQuery2`, `JavaQuery3`, each with a mapper document whose namespace names an interface after its query, as the tool writes them | `MyBatis` | 1, every item failed | 3, every item agrees, six repairs: three wrappers in the interfaces the namespaces name, three imports |
| `unreadable`: no `FILE:` line | `Hibernate` | 0, every item failed | |
| `hibernate-exit`: the first query calls `System.exit(3)` | `Hibernate` | 0, every item failed: the judge ended on this reply | |
| `hibernate-mutates`: the first query reads its rows, then changes every description of the order lines in a transaction of its own, which the second query would read | `Hibernate` | 3, every item agrees, the first noting the changed fixture | |

## Limits

- An entity file that does not compile fails every item. Only query files are left out one by one (step 4).
- A mapping the framework refuses fails every item: the factory is built over all classes at once.
- Level 1 parses Java and XML. A JPQL or SQL text file is not parsed. A query is first seen by the framework when its method is called, so a query the framework cannot build shows as the status `failed` of its item and not in `reached`.
- An input without items is judged to level 3 without calling any method.
- The reference of an item is required. An array argument can stand only after `IN`. A GUID argument of a reference is bound as `uniqueidentifier` through the type code of the driver. Where the driver refuses that, its text is bound instead.
- `orm.xml` and `hbm.xml` mapping files of a JPA reply are not read. The reply format asks for annotations.
- A MyBatis mapper document whose namespace names no interface of the reply contributes statements no method reaches, unless a bare method of the reply is wrapped in that interface (repair 3) or the reply has one interface (repair 4). The item is `failed` with the binding error of MyBatis, or `missing` where the reply has no such method.
- A mapper document with a document type other than the one of MyBatis makes the parser of MyBatis fetch it. The container has no network, so the document is refused.
- The compiled reply runs inside the JVM of the judge, without isolation from it. It can read the environment of the judge, including the login of the database, which is a server that holds nothing else. The container is what contains it.
- The JVM of the judge has all three frameworks on its class path, the compiler has not. A reply cannot name a class of another framework, but a service lookup of a provider could find one.
- An item past its time limit keeps its thread and its connection until the JVM ends. In a batch that is the end of the container. Its schema is then dropped with a lock timeout of ten seconds and may stay behind.
- Items of one attempt run one after another over one loaded fixture. An item that writes rows into the tables of its schema is noted and the fixture is loaded again behind it (*Database*); a write into another schema or database, or one that a timed-out item makes after its fingerprint was read, is not seen. The reference rows are all read before the first item.
- A reply that hangs the worker outside an item (an endless loop in a static initializer while the factory is built) is not limited by the time limit of an item.
- In a batch every judging has a class loader of its own, and the frameworks keep static state between them. `judge.sh` limits a container to `EXPERIMENTS_BATCH_SIZE` judgings for that reason.
- Warnings of EclipseLink go to standard error, not into the verdict.
- The outline reader of normalization is no parser: it finds type declarations by their keyword outside every brace. A file whose annotations hold braces around a type keyword is read wrongly.
- On Linux the container runs as the calling user. On Windows the files it writes belong to the user of Docker Desktop.
- An input folder outside `experiments/` is mounted alone, without its set: a fixture in `_shared` of the set is then not found, and the judgings of that input get no verdict. Inputs are judged from under `experiments/` (`exp judge --inputs` naming a folder elsewhere meets this).
- Two judgings that drop their schemas at the same moment can deadlock on the catalog; the loser leaves its schema behind with a message on standard error, which the next judging of that attempt drops.

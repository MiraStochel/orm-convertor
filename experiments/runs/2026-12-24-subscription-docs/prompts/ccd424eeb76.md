You are given the data-access code of an application written for Dapper 2.1.79. Translate it into Hibernate ORM 7.4.5.Final, so that the translated code maps the same tables and its queries return the same rows from the same database.

## Rules

1. Work only from this message and from what you already know. Do not search the web, do not open links, do not open any repository on GitHub or on any other code host, do not run code, do not read or write files on any computer - the one your interface runs on included - and do not use any other tool. Do not try to find out where this task comes from. If your interface searched or used a tool by itself, say so in the report.
2. Use nothing from outside this conversation: no memory of other conversations, no saved facts about the user, no custom instructions, no project, no attached or uploaded file. If your interface supplied any such context, ignore it and name it in the report.
3. Answer in this one reply. There will be no follow-up message and no answer to a question: where something is unclear, decide, and write the assumption into the report.
4. The database is Microsoft SQL Server 2022, and the SQL is its T-SQL. Its tables already exist and stay as they are; the translated code creates, alters and drops nothing. Every table of the input lives in the schema `{{schema}}` of that database: write `{{schema}}` as the schema of every table - in a table annotation, a mapping attribute or an SQL text -, whether or not the input writes it. It is replaced with the real schema before the code is compiled.
5. Translate every input file. Keep the names of the classes, of their properties, of the queries and of their parameters as the input has them, unless Hibernate ORM requires another spelling.
6. Your reply is one document in the form given at the end of this message, and nothing else: no greeting, no explanation, no summary, no question, no text before the first `FILE:` line and none after the report. Everything you want to say goes into the report.
7. Each file carries every using directive or import it needs; the caller supplies only the implicit usings its shape names below, and nothing else.

## What the answer contains

- **Entity classes**, role `JavaEntity`: one public class per file, the file named after the class, all classes in one package (`package Shop;` - the namespace of the input where it has one), mapped with `jakarta.persistence` annotations (`@Entity`, `@Table`, `@Id`, `@IdClass`, `@Column`, …), with a getter and a setter for every mapped field; each file imports what it uses.
- **One query file per query**, role `JavaQuery`: a complete Java source file - the package of the entity classes (`package Shop;`), its imports (`jakarta.persistence.EntityManager`, `jakarta.persistence.TypedQuery`, …) and one public class, named after the file, holding one public static method `public static TypedQuery<TEntity> methodName(EntityManager em, …)`, or `Query` where the query returns a projection, which returns `em.createQuery(jpql, TEntity.class)` (or `em.createQuery(jpql)`) with every parameter set and does not run it; beside it the JPQL text alone as a file of role `JpqlQuery` (`MethodName.jpql`). The caller compiles the file as it is, together with the entity classes, on a class path that holds Hibernate ORM and Jakarta Persistence; every import stands in the file, and any type outside the package is imported or written with its full name.
- Where you write a query as native SQL (`em.createNativeQuery`), add its SQL statement as one more file of role `SqlQuery`.
- **The build of the caller**: the files are compiled as Java 25 on a class path that holds `org.hibernate.orm:hibernate-core` of the version named above with its dependencies - Jakarta Persistence among them - and nothing else. The name of every file ends in the extension of its role: `.java` for `JavaEntity` and `JavaQuery`, `.jpql` for `JpqlQuery`, `.sql` for `SqlQuery`.
- Nothing else: no `persistence.xml`, no configuration, no connection string.

## How the query is called

Each `.sql` file is one query of the application, run by `connection.Query<T>(sql, args)` where `T` is the class whose properties the select list names; the target method is named after the file with a lower-case first letter (`FindPriceHistory.sql` becomes `findPriceHistory`). Each query method takes the entity manager (`EntityManager em`) first and then one parameter for each parameter of its SQL, under that name (`FindPricesOf` takes `productId`, a 32-bit integer). A query returns one row per row of the source query: an object of a domain class whose properties carry the names of the columns of the select list, or an `Object[]` whose elements stand in the order of the select list. The caller compiles the translation, runs every query and compares its rows, value by value, with the rows the source query returns over the same data.

## The environment of the caller

The caller supplies this environment, and the translation neither configures nor changes it:

- The code runs against Microsoft SQL Server 2022, database compatibility level 160, collation `SQL_Latin1_General_CP1_CI_AS`.
- The session has the defaults of the driver: language `us_english`, `DATEFIRST 7`, `DATEFORMAT mdy`; `ANSI_NULLS`, `QUOTED_IDENTIFIER`, `ANSI_WARNINGS`, `ANSI_PADDING` and `CONCAT_NULL_YIELDS_NULL` on, `ARITHABORT` off; isolation level `READ COMMITTED`.
- The default schema of the login is `dbo`, and the tables of the input are not in it.
- The process and the server run in the time zone UTC. The culture of a .NET process is the invariant culture, the locale of a Java process is `en_US`.
- Every query runs in a connection, context, session or entity manager of its own, and the caller begins no transaction. The command timeout is 120 seconds.
- The caller creates and validates no table: no schema generation, no migration, no schema validation.
- The persistence unit is built in code from the classes of the answer marked `@Entity`, `@Embeddable`, `@MappedSuperclass` or `@Converter`. There is no `persistence.xml` and no `orm.xml`, and a `package-info` is not listed.
- Its properties: `hibernate.dialect` = `org.hibernate.dialect.SQLServerDialect`, which takes the version 16.0 from the connection; `hibernate.hbm2ddl.auto` = `none`; `jakarta.persistence.schema-generation.database.action` = `none`; shared cache mode `NONE`; validation mode `NONE`; transaction type `RESOURCE_LOCAL`. Every other property has its default: the default implicit and physical naming strategies; `hibernate.globally_quoted_identifiers`, `hibernate.auto_quote_keyword` and `hibernate.use_nationalized_character_data` off; no query cache.
- The classes are not enhanced, neither at build time nor at load time.
- The JDBC driver is `com.microsoft.sqlserver.jdbc.SQLServerDriver` with its default properties (`sendStringParametersAsUnicode` = `true`).

## The database

The tables of the input are these, in the schema `{{schema}}`; the translation maps them and creates none of them:

```sql
CREATE TABLE [{{schema}}].[ShopPriceHistory] (
    [ProductId]  INT            NOT NULL,
    [ValidFrom]  DATETIME2(0)   NULL,
    [Price]      DECIMAL(10,2)  NOT NULL,
    CONSTRAINT [UQ_ShopPriceHistory] UNIQUE ([ProductId], [ValidFrom])
);
GO

CREATE TABLE [{{schema}}].[ShopCoupons] (
    [Code]      VARCHAR(10)   NOT NULL,
    [Discount]  DECIMAL(5,2)  NOT NULL,
    CONSTRAINT [UQ_ShopCoupons_Code] UNIQUE ([Code])
);
GO
```

## Documentation of the target

The excerpts below are taken from the documentation of Hibernate ORM 7.4.5.Final. They were chosen automatically, by a search of that documentation for the words of the input, and they are part of this message. Some of them may be irrelevant to the task, and the documentation may also describe other versions of Hibernate ORM. Where an excerpt conflicts with this message, this message wins.

### Excerpt 1: documentation/src/main/asciidoc/introduction/Introduction.adoc - Introduction > Hello, Hibernate

Before we get deeper into the weeds, we'll quickly present a basic example program that will help you get started if you don't already have Hibernate integrated into your project.

We begin with a simple Gradle build file:

`build.gradle`

```groovy
plugins {
    id 'java'
}

group = 'org.example'
version = '1.0-SNAPSHOT'

repositories {
    mavenCentral()
}

dependencies {
    // the GOAT ORM
    implementation 'org.hibernate.orm:hibernate-core:{fullVersion}'

    // Hibernate Processor
    annotationProcessor 'org.hibernate.orm:hibernate-processor:{fullVersion}'

    // Hibernate Validator
    implementation 'org.hibernate.validator:hibernate-validator:9.0.1.Final'
    implementation 'org.glassfish.expressly:expressly:6.0.0'

    // Agroal connection pool
    runtimeOnly 'org.hibernate.orm:hibernate-agroal:{fullVersion}'

    // logging via Log4j
    runtimeOnly 'org.apache.logging.log4j:log4j-core:2.24.3'

    // H2 database
    runtimeOnly 'com.h2database:h2:2.3.232'
}
```

Only the first of these dependencies is absolutely required to run Hibernate.

Next, we'll add a logging configuration file for log4j:

`log4j2.properties`

### Excerpt 2: documentation/src/main/asciidoc/introduction/Entities.adoc - Entities > Version attributes

An entity may have an attribute which is used by Hibernate for optimistic lock verification.
A version attribute is usually of type `Integer`, `Short`, `Long`, `LocalDateTime`, `OffsetDateTime`, `ZonedDateTime`, or `Instant`.

```java
@Version
int version;
```

```java
@Version
LocalDateTime lastUpdated;
```

A version attribute is automatically assigned by Hibernate when an entity is made persistent, and automatically incremented or updated each time the entity is updated.

If the version attribute is numeric, then an entity is, by default, assigned the version number `0` when it's first made persistent.
It's easy to specify that the initial version should be assigned the number `1` instead:

```java
@Version
int version = 1; // the initial version number
```

If the version attribute is an `Instant` or datetime, the value assigned to the attribute is generated in the JVM by default.

If the datetime value should be generated by the database, the `@Version` annotation may be used in conjunction with a generator annotation, for example:

```java
@CurrentTimestamp @Version
LocalDateTime lastUpdated;
```

Almost every entity which is frequently updated should have a version attribute.

### Excerpt 3: documentation/src/main/asciidoc/introduction/Entities.adoc - Entities > Basic attributes

A basic attribute of an entity is a field or property which maps to a single column of the associated database table.
The JPA specification defines a quite limited set of basic types:

JPA-standard basic attribute types

| Classification | Package | Types

| Primitive types | | `boolean`, `int`, `double`, etc
| Primitive wrappers | `java.lang` | `Boolean`, `Integer`, `Double`, etc
| Strings | `java.lang` | `String`
| Arbitrary-precision numeric types | `java.math` | `BigInteger`, `BigDecimal`
| UUIDs | `java.util` | `UUID`
| Date/time types | `java.time` | `LocalDate`, `LocalTime`, `LocalDateTime`, `OffsetDateTime`, `Instant`, `Year`
| Deprecated date/time types 💀 | `java.util` | `Date`, `Calendar`
| Deprecated JDBC date/time types 💀 | `java.sql` | `Date`, `Time`, `Timestamp`
| Binary and character arrays | | `byte[]`, `char[]`
| Binary and character wrapper arrays 💀 | `java.lang` | `Byte[]`, `Character[]`
| Enumerated types | | Any `enum`
| Serializable types | | Any type which implements `java.io.Serializable`

We're begging you to use types from the `java.time` package instead of anything which inherits `java.util.Date`.

The use of `Byte[]` and `Character[]` as basic types was deprecated by Jakarta Persistence 3.2.
Hibernate does not allow `null` elements in such arrays.
Use `byte[]` or `char[]` instead.

### Excerpt 4: documentation/src/main/asciidoc/introduction/Introduction.adoc - Introduction > Testing persistence logic

```java
configuration.property(PersistenceConfiguration.SCHEMAGEN_DATABASE_ACTION,
                          Action.SPEC_ACTION_DROP_AND_CREATE);
```

Alternatively, we may use the new `SchemaManager` API to export the schema, just as we did above.
This option is especially convenient when writing tests.

```java
sessionFactory.getSchemaManager().create(true);
```

Since executing DDL statements is very slow on many databases, we don't want to do this before every test.
Instead, to ensure that each test begins with the test data in a well-defined state, we need to do two things before each test:

1. clean up any mess left behind by the previous test, and then
2. reinitialize the test data.

We may truncate all the tables, leaving an empty database schema, using the `SchemaManager`.

```java
sessionFactory.getSchemaManager().truncate();
```

After truncating tables, we might need to initialize our test data.
We may specify test data in a SQL script, for example:

/import.sql

```sql
insert into Books (isbn, title) values ('9781932394153', 'Hibernate in Action')
insert into Books (isbn, title) values ('9781932394887', 'Java Persistence with Hibernate')
insert into Books (isbn, title) values ('9781617290459', 'Java Persistence with Hibernate, Second Edition')
```

If we name this file `import.sql`, and place it in the root classpath, that's all we need to do.

### Excerpt 5: documentation/src/main/asciidoc/introduction/Introduction.adoc - Introduction

1. Data is stored in normalized tables.
2. The process of efficiently reading data from tables denormalizes the data with joins.
3. In an object-oriented program, we often want to work with data in something quite close to its original normalized form.

Therefore, the principal task of object/relational mapping is to renormalize the data after reading it from the database. This need exists even if the classes in our program are identical to the database tables.

A perennial question is: should I use ORM, or plain SQL?
The answer is usually: use both.
JPA and Hibernate were designed to work in conjunction with handwritten SQL.
You see, most programs with nontrivial data access logic will benefit from the use of ORM at least somewhere.
But if Hibernate is making things more difficult, for some particularly tricky piece of data access logic, the only sensible thing to do is to use something better suited to the problem!
Just because you're using Hibernate for persistence doesn't mean you have to use it for everything.

Let's underline the important point here: the goal of ORM is not to hide SQL or the relational model.
After all, Hibernate's query language is nothing more than an object-oriented dialect of ANSI SQL.

Is Hibernate a "leaky abstraction"?

### Excerpt 6: documentation/src/main/asciidoc/introduction/Querying.adoc - Executing queries > Native SQL queries

HQL is a powerful language which helps reduce the verbosity of SQL, and significantly increases portability of queries between databases.
But ultimately, the true value of ORM is not in avoiding SQL, but in alleviating the pain involved in dealing with SQL result sets once we get them back to our Java program.
As we said right up front, Hibernate's generated SQL is meant to be used in conjunction with handwritten SQL, and native SQL queries are one of the facilities we provide to make that easy.

Executing SQL

| Kind | `Session` method | `EntityManager` method | `Query` execution method

| Selection | `createNativeQuery(String | `createNativeQuery(String,Class)` | `getResultList()`, `getSingleResult()`, or `getSingleResultOrNull()`
| Mutation | `createNativeMutationQuery(String)` | `createNativeQuery(String)` | `executeUpdate()`
| Stored procedure | `createStoredProcedureCall(String)` | `createStoredProcedureQuery(String)` | `execute()`

For the most simple cases, Hibernate can infer the shape of the result set:

```java
Book book =
        session.createNativeQuery("select * from Books where isbn = ?1", Book.class)
            .setParameter(1, isbn)
            .getSingleResult();

String title =
        session.createNativeQuery("select title from Books where isbn = ?1", String.class)
            .setParameter(1, isbn)
            .getSingleResult();
```

### Excerpt 7: documentation/src/main/asciidoc/introduction/Mapping.adoc - Object/relational mapping > Mapping entities to tables

By default, an entity maps to a single table, which may be specified using `@Table`:

```java
@Entity
@Table(name="People")
class Person { ... }
```

However, the `@SecondaryTable` annotation allows us to spread its attributes across multiple secondary tables.

```java
@Entity
@Table(name="Books")
@SecondaryTable(name="Editions")
class Book { ... }
```

The `@Table` annotation can do more than just specify a name:

`@Table` annotation members

| Annotation member | Purpose

| `name` | The name of the mapped table
| `schema` 💀 | The schema to which the table belongs
| `catalog` 💀 | The catalog to which the table belongs
| `uniqueConstraints` | One or more `@UniqueConstraint` annotations declaring multi-column unique constraints
| `indexes` | One or more `@Index` annotations each declaring an index
| `check` | One or more `@CheckConstraint` annotations declaring multi-column check constraints
| `comment` | A DDL comment

It only makes sense to explicitly specify the `schema` in annotations if the domain model is spread across multiple schemas.

Otherwise, it's a bad idea to hardcode the schema (or catalog) in a `@Table` annotation.
Instead:

- set the configuration property `hibernate.default_schema` (or `hibernate.default_catalog`), or
- simply specify the schema in the JDBC connection URL.

The `@SecondaryTable` annotation is even more interesting:

`@SecondaryTable` annotation members

| Annotation member | Purpose

### Excerpt 8: documentation/src/main/asciidoc/introduction/Interacting.adoc - Interacting with the database > What to do when things go wrong

Object/relational mapping has been called the "Vietnam of computer science".
The person who made this analogy is American, and so one supposes that he meant to imply some kind of unwinnable war.
This is quite ironic, since at the very moment he made this comment, Hibernate was already on the brink of winning the war.

Today, Vietnam is a peaceful country with exploding per-capita GDP, and ORM is a solved problem.
That said, Hibernate is complex, and ORM still presents many pitfalls for the inexperienced, even occasionally for the experienced.
Sometimes things go wrong.

In this section we'll quickly sketch some general strategies for avoiding "quagmires".

### Excerpt 9: documentation/src/main/asciidoc/introduction/Mapping.adoc - Object/relational mapping

Given a domain model—that is, a collection of entity classes decorated with all the fancy annotations we just met in the previous chapter—Hibernate will happily go away and infer a complete relational schema, and even export it to your database if you ask politely.

The resulting schema will be entirely sane and reasonable, though if you look closely, you'll find some flaws.
For example, by default, every `VARCHAR` column will have the same length, `VARCHAR(255)`.

But the process I just described—which we call top down mapping—simply doesn't fit the most common scenario for the use of O/R mapping.
It's only rarely that the Java classes precede the relational schema.
Usually, we already have a relational schema, and we're constructing our domain model around the schema.
This is called bottom up mapping.

Developers often refer to a pre-existing relational database as "legacy" data.
This tends to conjure images of bad old "legacy apps" written in COBOL or something.
But legacy data is valuable, and learning to work with it is important.

Especially when mapping bottom up, we often need to customize the inferred object/relational mappings.
This is a somewhat tedious topic, and so we don't want to spend too many words on it.
Instead, we'll quickly skim the most important mapping annotations.

Hibernate SQL case convention

### Excerpt 10: documentation/src/main/asciidoc/querylanguage/Expressions.adoc - Expressions > Functions > Functions for working with dates and times > Formatting dates and times

The `format()` function formats a date, time, or datetime according to a pattern.

- Its first argument is an expression that evaluates to a date, time, or datetime.
- Its second argument is a formatting pattern, given as a string.

The pattern must be written in a subset of the pattern language defined by Java's `java.time.format.DateTimeFormatter`.

```hql
select format(local datetime as 'yyyy-MM-dd HH:mm:ss')
```

For a full list of `format()` pattern elements, see the Javadoc for `Dialect.appendDatetimeFormat`.

### Excerpt 11: documentation/src/main/asciidoc/querylanguage/Expressions.adoc - Expressions > Literals > Date and time literals

| Date | `LocalDate` | `{yyyy-mm-dd}` | `date yyyy-mm-dd` | ✖
| Time | `LocalTime` | `{hh:mm}` | `time hh:mm` | ✖
| Time with seconds | `LocalTime` | `{hh:mm:ss}` | `time hh:mm:ss` | ✖
| Datetime | `LocalDateTime` | `{yyyy-mm-dd hh:mm:ss}` | `datetime yyyy-mm-dd hh:mm:ss` | ✖
| Datetime with milliseconds | `LocalDateTime` | `{yyyy-mm-dd hh:mm:ss.millis}` | `datetime yyyy-mm-dd hh:mm:ss.millis` | ✖
| Datetime with an offset | `OffsetDateTime` | `{yyyy-mm-dd hh:mm:ss +hh:mm}` | `datetime yyyy-mm-dd hh:mm:ss +hh:mm` | ✖
| Datetime with a time zone | `OffsetDateTime` | `{yyyy-mm-dd hh:mm:ss GMT}` | `datetime yyyy-mm-dd hh:mm:ss GMT` | ✖

Literals referring to the current date and time are also available.

| Date/time type | Java type | Syntax | JPA standard

| Date | `java.time.LocalDate` | `local date` | ✔
| Time | `java.time.LocalTime` | `local time` | ✔
| Datetime | `java.time.LocalDateTime` | `local datetime` | ✔
| Offset datetime | `java.time.OffsetDateTime` | `offset datetime` | ✖
| Instant | `java.time.Instant` | `instant` | ✖

The following are deprecated in JPA 3.2.
We include them here only for completeness:

| Date/time type | Java type | JPA syntax ✔ | HQL syntax ✖ | JPA standard

| JDBC date | `java.sql.Date` 💀| `current_date` | `current date` | 💀
| JDBC time | `java.sql.Time` 💀| `current_time` | `current time` | 💀
| JDBC timestamp | `java.sql.Timestamp` 💀| `current_timestamp` | `current timestamp` | 💀

### Excerpt 12: documentation/src/main/asciidoc/querylanguage/Expressions.adoc - Expressions > Functions > Types and typecasts > General typecasts

The function `cast()` has a similar syntax, but is used to narrow basic types.

- Its first argument is usually an attribute of an entity, or a more complex expression involving entity attributes.
- Its second argument is the target type given as an unqualified Java class name:
`String`, `Long`, `Integer`, `Double`, `Float`, `Character`, `Byte`, `BigInteger`, `BigDecimal`, `LocalDate`, `LocalTime`, `LocalDateTime`, etc.

```hql
select cast(id as String) from Order
```

### Excerpt 13: documentation/src/main/asciidoc/querylanguage/Relational.adoc - Selection, projection, and aggregation > Projection > Aggregate functions

It's common to have aggregate functions like `count()`, `sum()`, and `max()` in a select list.
Aggregate functions are special functions that reduce the size of the result set.

The standard aggregate functions defined in both ANSI SQL and JPQL are these ones:

| Aggregate function | Argument type | Result type | JPA standard / ANSI SQL standard

| `count()`, including `count(distinct)`, `count(all)`, and `count(*)` | Any | `Long` | ✔/✔
| `avg()` | Any numeric type | `Double` | ✔/✔
| `median()` | Any numeric type | `Double` | ✖/✖
| `min()` | Any numeric type, or string | Same as the argument type | ✔/✔
| `max()` | Any numeric type, or string | Same as the argument type | ✔/✔
| `sum()` | Any numeric type | See table below | ✔/✔
| `var_pop()`, `var_samp()` | Any numeric type | `Double` | ✖/✔
| `stddev_pop()`, `stddev_samp()` | Any numeric type | `Double` | ✖/✔

The `median()` function is not supported on MySQL or Sybase ASE.

```hql
select count(distinct item.book)
from Item as item
where year(item.order.dateTime) = :year
```

```hql
select sum(item.quantity) as totalSales
from Item as item
where item.book.isbn = :isbn
```

```hql
select
    year(item.order.dateTime) as year,
    sum(item.quantity) as yearlyTotal
from Item as item
where item.book.isbn = :isbn
group by year(item.order.dateTime)
```

```hql
select
    month(item.order.dateTime) as month,
    avg(item.quantity) as monthlyAverage
from Item as item
where item.book.isbn = :isbn
group by month(item.order.dateTime)
```

### Excerpt 14: documentation/src/main/asciidoc/introduction/Entities.adoc - Entities > Date and time types, and time zones

Dates and times should always be represented using the types defined in `java.time`.

Never use the legacy types `java.sql.Date`, `java.sql.Time`, `java.sql.Timestamp`, or `java.util.Date`.
At our urging, support for these types has even been officially deprecated in JPA 3.2.
Eventually, we hope to completely remove support for these types from the JPA spec and from Hibernate.

Some of the types in `java.time` map naturally to an ANSI SQL column type.
A source of confusion is that some databases still don't follow the ANSI standard naming here.
Also, as you're probably aware, the `DATE` type on Oracle is not an ANSI SQL `DATE`.
In fact, Oracle doesn't have `DATE` or `TIME` types--every date or time must be stored as a timestamp.

Type mappings from `java.time` to ANSI SQL

| `java.time` class | ANSI SQL type | MySQL | SQL Server | Oracle

| `LocalDate` | `DATE` | `DATE` | `DATE` | `DATE` 💀
| `LocalTime` | `TIME` | `TIME` | `TIME` | `TIMESTAMP` 💀
| `LocalDateTime` | `TIMSTAMP` | `DATETIME` | `DATETIME2` | `TIMESTAMP`
| `OffsetDateTime`, `ZonedDateTime` | `TIMESTAMP WITH TIME ZONE` | `TIMESTAMP` 🙄 | `DATETIMEOFFSET` | `TIMESTAMP WITH TIME ZONE`

On the other hand, there are no perfectly natural mappings for `Instant` and `Duration` on most databases.
By default:

- `Duration` is mapped to a column of type `NUMERIC(21)` holding the length of the duration in nanoseconds, and
- `Instant` is mapped to a column of type `TIMESTAMP` (`DATETIME` on MySQL).

### Excerpt 15: documentation/src/main/asciidoc/querylanguage/Expressions.adoc - Expressions > Functions > Functions for working with dates and times > Truncating a date or time type

The `truncate()` function truncates the precision of a date, time, or datetime to the temporal unit specified by field type.

- Its first argument is an expression that evaluates to a date, time, or datetime.
- Its second argument is a date/time field type, specifying the precision of the truncated value.

Supported temporal units are: `year`, `month`, `day`, `hour`, `minute` or `second`.

```hql
select trunc(local datetime, hour)
```

Truncating a date, time or datetime value means obtaining a value of the same type in which all temporal units smaller than `field` have been pruned.
For hours, minutes, and seconds this means setting them to `00`. For months and days, this means setting them to `01`.

## The input

FILE: Shop.cs
```csharp
namespace Shop;

public class ShopPriceHistory
{
    public int ProductId { get; set; }
    public DateTime? ValidFrom { get; set; }
    public decimal Price { get; set; }
}

public class ShopCoupon
{
    public string Code { get; set; } = "";
    public decimal Discount { get; set; }
}
```

FILE: FindPriceHistory.sql
```sql
SELECT h.ProductId, h.ValidFrom, h.Price
FROM {{schema}}.ShopPriceHistory AS h
```

FILE: FindPricesOf.sql
```sql
SELECT h.ProductId, h.ValidFrom, h.Price
FROM {{schema}}.ShopPriceHistory AS h
WHERE h.ProductId = @productId
```

## The form of the answer

The whole reply is the document below and nothing else - it begins with the first `FILE:` line and ends with the closing fence of the report; a reader takes every character outside the blocks as a breach of the form. Write every file of the translation into the reply itself: no attachment, no file to download, no canvas or artifact panel. For each file write one line

FILE: <file name> | <role>

and directly below it one fenced code block with the whole content of the file. The roles are `JavaEntity`, `JavaQuery`, `JpqlQuery` and `SqlQuery`. Nothing outside these blocks is read as code.

After the last file write the line

REPORT:

and directly below it one fenced `json` block in this form:

```json
{
  "model": "<the name and version of the model you are>",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": []
}
```

In the report, name the model you are. List every tool you or your interface used, every source you consulted and every piece of context your interface supplied beyond this message - a memory, a saved fact about the user, a custom instruction, a project, a file -, and leave all three lists empty if there were none. The excerpts of the documentation are part of this message and no source you consulted. List the assumptions you made.

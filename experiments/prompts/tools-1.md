# Prompt template tools-1, for the variant `tools`: the text of schema-2, with the DDL of the
# tables of the input, and the request defines tools the model calls on its own. Rules 1, 3 and 6,
# the first paragraph of "The form of the answer" and the paragraph on the report speak of the
# tools of the request, and the section "Tools" names each of them: the tools `check` and
# `search_documentation` of the driver (drivers/Attempt, the list of tools). A tool added to that
# list is named here too.
#
# The lines before the first section are this note. They are not part of a prompt.
# Sections: "=== prompt ===" is the text of the prompt. "=== shape <Framework> ===" says what
# a reply holds for that target framework. "=== environment ===" says what the caller of every
# target sets, "=== environment <Framework> ===" what it sets for that target: the settings of
# the judges (judge/), stated as settings, without what follows from them for a translation.
# Slots, filled by the renderer in one pass: {{SOURCE}}, {{SOURCE_VERSION}}, {{TARGET}},
# {{TARGET_VERSION}}, {{DIALECT}}, {{SHAPE}}, {{ROLES}}, {{CALL}}, {{ENVIRONMENT}}, {{DATABASE}}, {{INPUT}}.
# {{schema}} in lower case is no slot: it stays in the prompt and in the reply.
# A template that a run has used is never edited. A change is a new file with a new template
# id.
=== prompt ===
You are given the data-access code of an application written for {{SOURCE}} {{SOURCE_VERSION}}. Translate it into {{TARGET}} {{TARGET_VERSION}}, so that the translated code maps the same tables and its queries return the same rows from the same database.

## Rules

1. Work only from this message, from what you already know and from what the tools of this request return (see "Tools" below). Do not search the web, do not open links, do not open any repository on GitHub or on any other code host, do not run code, do not read or write files on any computer - the one your interface runs on included - and do not use any tool other than the tools of this request. Do not try to find out where this task comes from. If your interface searched or used a tool by itself, say so in the report.
2. Use nothing from outside this conversation: no memory of other conversations, no saved facts about the user, no custom instructions, no project, no attached or uploaded file. If your interface supplied any such context, ignore it and name it in the report.
3. There will be no message from a person and no answer to a question: where something is unclear, decide, and write the assumption into the report. The only answers you get are the results of the tools you call.
4. The database is {{DIALECT}}. Its tables already exist and stay as they are; the translated code creates, alters and drops nothing. Every table of the input lives in the schema `{{schema}}` of that database: write `{{schema}}` as the schema of every table - in a table annotation, a mapping attribute or an SQL text -, whether or not the input writes it. It is replaced with the real schema before the code is compiled.
5. Translate every input file. Keep the names of the classes, of their properties, of the queries and of their parameters as the input has them, unless {{TARGET}} requires another spelling.
6. Your final answer is one document in the form given at the end of this message, and nothing else: no greeting, no explanation, no summary, no question, no text before the first `FILE:` line and none after the report. Everything you want to say goes into the report.
7. Each file carries every using directive or import it needs; the caller supplies only the implicit usings its shape names below, and nothing else.

## Tools

This request defines two tools. Call them as often as you find useful, up to a limit on the calls of both together that a result names when it is reached.

- `check`: its one argument `reply` is a whole answer in the form given at the end of this message. The caller compiles the files of that answer against {{TARGET}} {{TARGET_VERSION}}, lets the framework accept the mapping, runs every query over test data and compares its rows with the rows the source query returns over the same data. The result names the level the answer reached, the errors of the compiler and the framework, and for every query whether it returned the same rows; it never shows the expected rows.
- `search_documentation`: its one argument `query` is the words to search for. The result is the passages of the documentation of {{TARGET}} {{TARGET_VERSION}} that match the words best, found by a search by words without a model, each with its source and section; they may be irrelevant. Where no documentation of {{TARGET}} is available, the result says so.

Your final answer is the whole document in the form given at the end of this message, written as plain text in a message without a tool call. Only that answer counts: an answer passed to a tool is not the final answer.

## What the answer contains

{{SHAPE}}

## How the query is called

{{CALL}}

## The environment of the caller

The caller supplies this environment, and the translation neither configures nor changes it:

{{ENVIRONMENT}}

## The database

The tables of the input are these, in the schema `{{schema}}`; the translation maps them and creates none of them:

{{DATABASE}}

## The input

{{INPUT}}

## The form of the answer

The whole final answer, and every answer passed to `check`, is the document below and nothing else - it begins with the first `FILE:` line and ends with the closing fence of the report; a reader takes every character outside the blocks as a breach of the form. Write every file of the translation into the answer itself: no attachment, no file to download, no canvas or artifact panel. For each file write one line

FILE: <file name> | <role>

and directly below it one fenced code block with the whole content of the file. The roles are {{ROLES}}. Nothing outside these blocks is read as code.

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

In the report, name the model you are. List every tool you or your interface used beyond the tools of this request, every source you consulted and every piece of context your interface supplied beyond this message - a memory, a saved fact about the user, a custom instruction, a project, a file -, and leave all three lists empty if there were none. What the tools of this request returned is no source you consulted. List the assumptions you made.
=== shape Dapper ===
- **Entity classes**, role `CSharpEntity`: plain public classes with public properties that have a getter and a setter, named and typed after the columns they read, in a file-scoped namespace (`namespace Shop;` - the namespace of the input where it has one).
- **One query file per query**, role `CSharpQuery`: a complete C# source file - its using directives (`using Dapper;`, `using System.Data;`, …), the namespace of the entity classes (`namespace Shop;`) and one public static class holding one public static method `public static List<TRow> MethodName(IDbConnection connection, …)`, which runs the SQL text with Dapper (`connection.Query<TRow>(sql, new { … })`) and returns the list - of the entity class, or `List<dynamic>` where the query returns a projection. The caller compiles the file as it is, together with the entity files, in a project that references Dapper and has the implicit usings `System`, `System.Collections.Generic` and `System.Linq`; every other using directive stands in the file.
- **The build of the caller**: the files are compiled as C# 14 for .NET 10 with nullable reference types enabled, in one assembly that references the package `Dapper` of the version named above with its dependencies, and no other package - no database driver: the method works with the connection it is given. The name of every file ends in the extension of its role: `.cs` for `CSharpEntity` and `CSharpQuery`.
- Nothing else: no repository class, no configuration, no connection string.
=== shape EFCore ===
- **Entity classes**, role `CSharpEntity`: public classes in a file-scoped namespace (`namespace Shop;` - the namespace of the input where it has one), mapped with attributes alone: the data annotations of `System.ComponentModel.DataAnnotations` and `System.ComponentModel.DataAnnotations.Schema` (`[Table]`, `[Key]`, `[Column]`, `[MaxLength]`, `[Required]`, `[DatabaseGenerated]`, …) and, for a composite key, `[PrimaryKey]` of `Microsoft.EntityFrameworkCore`. Each entity file carries its own using directives for the attributes it uses. No `DbContext` class, no `OnModelCreating`, no fluent configuration: the caller builds the context itself and registers every public class of these files as an entity type, apart from a class marked `[Owned]`, `[ComplexType]` or `[NotMapped]` and a class that derives from a type of Entity Framework Core.
- **One query file per query**, role `CSharpQuery`: a complete C# source file - its using directives (`using Microsoft.EntityFrameworkCore;`, …), the namespace of the entity classes (`namespace Shop;`) and one public static class holding one public static method `public static IQueryable<TEntity> MethodName(DbContext ctx, …)`, or `IQueryable` where the query returns a projection, built from `ctx.Set<TEntity>()`. The method returns the query and does not run it. The caller compiles the file as it is, together with the entity files, in a project that references Entity Framework Core with its SQL Server provider and has the implicit usings `System`, `System.Collections.Generic` and `System.Linq`; every other using directive stands in the file. The class around the method is no entity type: only the public classes of the entity files are registered.
- Where you write a query as SQL through EF Core (`FromSqlRaw`, `SqlQueryRaw`) rather than in LINQ, add its SQL statement as one more file of role `SqlQuery`.
- **The build of the caller**: the files are compiled as C# 14 for .NET 10 with nullable reference types enabled, in one assembly that references the packages `Microsoft.EntityFrameworkCore.SqlServer` of the version named above and `Microsoft.Data.SqlClient` with their dependencies, and no other package. The name of every file ends in the extension of its role: `.cs` for `CSharpEntity` and `CSharpQuery`, `.sql` for `SqlQuery`.
- Nothing else: no context class, no configuration, no connection string.
=== shape NHibernate ===
- **Entity classes**, role `CSharpEntity`: public classes in a file-scoped namespace (`namespace Shop;` - the namespace of the input where it has one) whose mapped properties are `public virtual`, with no attributes.
- **Mapping documents**, role `XML`: `hbm.xml` documents (`<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" …>`), one per entity class or one for all of them, the file name ending in `.hbm.xml`. The root element carries no `assembly` attribute: the caller's build supplies the name of its own assembly, and a name written into the document is replaced by it.
- **One query file per query**, role `CSharpQuery`: a complete C# source file - its using directives (`using NHibernate;`, …), the namespace of the entity classes (`namespace Shop;`) and one public static class holding one public static method `public static IQuery MethodName(ISession session, …)`, which returns `session.CreateQuery(hql)` with every parameter set and does not list it; beside it the HQL text alone as a file of role `HqlQuery` (`MethodName.hql`). Where you write the query with NHibernate's LINQ provider instead, the method is `public static IQueryable<TEntity> MethodName(ISession session, …)` over `session.Query<TEntity>()` (`using NHibernate.Linq;`), the role of the file is `CSharpLinqQuery`, and there is no HQL file. The caller compiles the file as it is, together with the entity files, in a project that references NHibernate and has the implicit usings `System`, `System.Collections.Generic` and `System.Linq`; every other using directive stands in the file.
- Where you write a query as native SQL (`session.CreateSQLQuery`), add its SQL statement as one more file of role `SqlQuery`.
- **The build of the caller**: the files are compiled as C# 14 for .NET 10 with nullable reference types enabled, in one assembly that references the package `NHibernate` of the version named above with its dependencies, and no other package. The name of every file ends in the extension of its role: `.cs` for `CSharpEntity`, `CSharpQuery` and `CSharpLinqQuery`, `.xml` for `XML`, `.hql` for `HqlQuery`, `.sql` for `SqlQuery`.
- Nothing else: no session factory, no configuration, no connection string.
=== shape Hibernate ===
- **Entity classes**, role `JavaEntity`: one public class per file, the file named after the class, all classes in one package (`package Shop;` - the namespace of the input where it has one), mapped with `jakarta.persistence` annotations (`@Entity`, `@Table`, `@Id`, `@IdClass`, `@Column`, …), with a getter and a setter for every mapped field; each file imports what it uses.
- **One query file per query**, role `JavaQuery`: a complete Java source file - the package of the entity classes (`package Shop;`), its imports (`jakarta.persistence.EntityManager`, `jakarta.persistence.TypedQuery`, …) and one public class, named after the file, holding one public static method `public static TypedQuery<TEntity> methodName(EntityManager em, …)`, or `Query` where the query returns a projection, which returns `em.createQuery(jpql, TEntity.class)` (or `em.createQuery(jpql)`) with every parameter set and does not run it; beside it the JPQL text alone as a file of role `JpqlQuery` (`MethodName.jpql`). The caller compiles the file as it is, together with the entity classes, on a class path that holds Hibernate ORM and Jakarta Persistence; every import stands in the file, and any type outside the package is imported or written with its full name.
- Where you write a query as native SQL (`em.createNativeQuery`), add its SQL statement as one more file of role `SqlQuery`.
- **The build of the caller**: the files are compiled as Java 25 on a class path that holds `org.hibernate.orm:hibernate-core` of the version named above with its dependencies - Jakarta Persistence among them - and nothing else. The name of every file ends in the extension of its role: `.java` for `JavaEntity` and `JavaQuery`, `.jpql` for `JpqlQuery`, `.sql` for `SqlQuery`.
- Nothing else: no `persistence.xml`, no configuration, no connection string.
=== shape EclipseLink ===
- **Entity classes**, role `JavaEntity`: one public class per file, the file named after the class, all classes in one package (`package Shop;` - the namespace of the input where it has one), mapped with `jakarta.persistence` annotations (`@Entity`, `@Table`, `@Id`, `@IdClass`, `@Column`, …), with a getter and a setter for every mapped field; each file imports what it uses.
- **One query file per query**, role `JavaQuery`: a complete Java source file - the package of the entity classes (`package Shop;`), its imports (`jakarta.persistence.EntityManager`, `jakarta.persistence.TypedQuery`, …) and one public class, named after the file, holding one public static method `public static TypedQuery<TEntity> methodName(EntityManager em, …)`, or `Query` where the query returns a projection, which returns `em.createQuery(jpql, TEntity.class)` (or `em.createQuery(jpql)`) with every parameter set and does not run it; beside it the JPQL text alone as a file of role `JpqlQuery` (`MethodName.jpql`). The caller compiles the file as it is, together with the entity classes, on a class path that holds EclipseLink and Jakarta Persistence; every import stands in the file, and any type outside the package is imported or written with its full name.
- Where you write a query as native SQL (`em.createNativeQuery`), add its SQL statement as one more file of role `SqlQuery`.
- **The build of the caller**: the files are compiled as Java 25 on a class path that holds `org.eclipse.persistence:eclipselink` of the version named above with its dependencies - Jakarta Persistence among them - and nothing else. The name of every file ends in the extension of its role: `.java` for `JavaEntity` and `JavaQuery`, `.jpql` for `JpqlQuery`, `.sql` for `SqlQuery`.
- Nothing else: no `persistence.xml`, no configuration, no connection string.
=== shape MyBatis ===
- **Domain classes**, role `JavaEntity`: one public class per file, the file named after the class, all classes in one package (`package Shop;` - the namespace of the input where it has one), with private fields and a getter and a setter for each, and no annotations.
- **One mapper document per query**, role `XML`: `<mapper namespace="<package>.<MapperName>">` with one `<select id="<methodName>" …>` holding the SQL text, its parameters written as `#{name}`, and `resultType` the full name of the domain class - or `resultType="map"` where the query returns a projection.
- **One mapper interface per query**, role `JavaQuery`: a complete Java source file - the package of the domain classes (`package Shop;`), its imports (`java.util.List`, `org.apache.ibatis.annotations.Param`, …) and `public interface <MapperName>`, named after the file and as the namespace of its mapper document names it, holding the one method `List<TRow> methodName(@Param("name") Type name, …);`. The caller compiles the file as it is, together with the domain classes, on a class path that holds MyBatis; every import stands in the file.
- **The build of the caller**: the files are compiled as Java 25 on a class path that holds `org.mybatis:mybatis` of the version named above with its dependencies, and nothing else. The name of every file ends in the extension of its role: `.java` for `JavaEntity` and `JavaQuery`, `.xml` for `XML`.
- Nothing else: no `mybatis-config.xml`, no configuration, no connection string.
=== environment ===
- The code runs against Microsoft SQL Server 2022, database compatibility level 160, collation `SQL_Latin1_General_CP1_CI_AS`.
- The session has the defaults of the driver: language `us_english`, `DATEFIRST 7`, `DATEFORMAT mdy`; `ANSI_NULLS`, `QUOTED_IDENTIFIER`, `ANSI_WARNINGS`, `ANSI_PADDING` and `CONCAT_NULL_YIELDS_NULL` on, `ARITHABORT` off; isolation level `READ COMMITTED`.
- The default schema of the login is `dbo`, and the tables of the input are not in it.
- The process and the server run in the time zone UTC. The culture of a .NET process is the invariant culture, the locale of a Java process is `en_US`.
- Every query runs in a connection, context, session or entity manager of its own, and the caller begins no transaction. The command timeout is 120 seconds.
- The caller creates and validates no table: no schema generation, no migration, no schema validation.
=== environment Dapper ===
- The connection is an open `Microsoft.Data.SqlClient.SqlConnection`.
- Dapper runs with its default settings: the caller registers no type handler and no type map and changes nothing in `SqlMapper.Settings`; `DefaultTypeMap.MatchNamesWithUnderscores` is `false`.
=== environment EFCore ===
- The context is configured with `UseSqlServer(connectionString)` and a command timeout, and nothing else: the compatibility level of the provider is its default, 150; relational null semantics are off; queries track their entities and are not split.
- The caller adds no lazy-loading proxies, no interceptor, no package of naming conventions, no value converter and no configuration of conventions. The model is what the attributes of the entity classes and the conventions of Entity Framework Core make over all registered classes together.
=== environment NHibernate ===
- The session factory is built from the mapping documents of the answer alone, with these properties: `dialect` = `NHibernate.Dialect.MsSql2012Dialect`, `connection.driver_class` = `NHibernate.Driver.MicrosoftDataSqlClientDriver`, `hbm2ddl.keywords` = `none`. Every other property has its default.
- With `hbm2ddl.keywords` = `none`, NHibernate does not quote reserved words by itself.
- The caller sets no `default_schema` and registers no naming strategy, no user type, no filter, no custom function and no LINQ generator. The flush mode is `Auto`.
=== environment Hibernate ===
- The persistence unit is built in code from the classes of the answer marked `@Entity`, `@Embeddable`, `@MappedSuperclass` or `@Converter`. There is no `persistence.xml` and no `orm.xml`, and a `package-info` is not listed.
- Its properties: `hibernate.dialect` = `org.hibernate.dialect.SQLServerDialect`, which takes the version 16.0 from the connection; `hibernate.hbm2ddl.auto` = `none`; `jakarta.persistence.schema-generation.database.action` = `none`; shared cache mode `NONE`; validation mode `NONE`; transaction type `RESOURCE_LOCAL`. Every other property has its default: the default implicit and physical naming strategies; `hibernate.globally_quoted_identifiers`, `hibernate.auto_quote_keyword` and `hibernate.use_nationalized_character_data` off; no query cache.
- The classes are not enhanced, neither at build time nor at load time.
- The JDBC driver is `com.microsoft.sqlserver.jdbc.SQLServerDriver` with its default properties (`sendStringParametersAsUnicode` = `true`).
=== environment EclipseLink ===
- The persistence unit is built in code from the classes of the answer marked `@Entity`, `@Embeddable`, `@MappedSuperclass` or `@Converter`. There is no `persistence.xml` and no `orm.xml`, and a `package-info` is not listed.
- Its properties: `eclipselink.target-database` = `SQLServer`; `eclipselink.weaving` = `false`; `eclipselink.cache.shared.default` = `false`; shared cache mode `NONE`; validation mode `NONE`; transaction type `RESOURCE_LOCAL`; no schema generation. Every other property has its default: `eclipselink.jpa.uppercase-column-names` is not set, parameters are bound, and there is no session or descriptor customizer.
- The JDBC driver is `com.microsoft.sqlserver.jdbc.SQLServerDriver` with its default properties (`sendStringParametersAsUnicode` = `true`).
=== environment MyBatis ===
- The configuration is built in code with the default settings: `mapUnderscoreToCamelCase` = `false`, `autoMappingBehavior` = `PARTIAL`, `callSettersOnNulls` = `false`, `returnInstanceForEmptyRow` = `false`, `useActualParamName` = `true`, `jdbcTypeForNull` = `OTHER`. The caller registers no type alias, no type handler and no database id.
- The caller parses every mapper document of the answer, then adds every interface of the answer as a mapper. Every statement and result map is resolved before the first call. A mapper document is read with the validation of MyBatis on, against the document type the file declares.
- Transactions are JDBC transactions with auto-commit off. The JDBC driver is `com.microsoft.sqlserver.jdbc.SQLServerDriver` with its default properties (`sendStringParametersAsUnicode` = `true`).

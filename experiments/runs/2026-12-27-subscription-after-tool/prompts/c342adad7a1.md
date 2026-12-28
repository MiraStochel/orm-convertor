You are given the data-access code of an application written for Dapper 2.1.79. Translate it into NHibernate 5.7.0, so that the translated code maps the same tables and its queries return the same rows from the same database.

## Rules

1. Work only from this message and from what you already know. Do not search the web, do not open links, do not open any repository on GitHub or on any other code host, do not run code, do not read or write files on any computer - the one your interface runs on included - and do not use any other tool. Do not try to find out where this task comes from. If your interface searched or used a tool by itself, say so in the report.
2. Use nothing from outside this conversation: no memory of other conversations, no saved facts about the user, no custom instructions, no project, no attached or uploaded file. If your interface supplied any such context, ignore it and name it in the report.
3. Answer in this one reply. There will be no follow-up message and no answer to a question: where something is unclear, decide, and write the assumption into the report.
4. The database is Microsoft SQL Server 2022, and the SQL is its T-SQL. Its tables already exist and stay as they are; the translated code creates, alters and drops nothing. Every table of the input lives in the schema `{{schema}}` of that database: write `{{schema}}` as the schema of every table - in a table annotation, a mapping attribute or an SQL text -, whether or not the input writes it. It is replaced with the real schema before the code is compiled.
5. Translate every input file. Keep the names of the classes, of their properties, of the queries and of their parameters as the input has them, unless NHibernate requires another spelling.
6. Your reply is one document in the form given at the end of this message, and nothing else: no greeting, no explanation, no summary, no question, no text before the first `FILE:` line and none after the report. Everything you want to say goes into the report.
7. Each file carries every using directive or import it needs; the caller supplies only the implicit usings its shape names below, and nothing else.

## What the answer contains

- **Entity classes**, role `CSharpEntity`: public classes in a file-scoped namespace (`namespace Shop;` - the namespace of the input where it has one) whose mapped properties are `public virtual`, with no attributes.
- **Mapping documents**, role `XML`: `hbm.xml` documents (`<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" …>`), one per entity class or one for all of them, the file name ending in `.hbm.xml`. The root element carries no `assembly` attribute: the caller's build supplies the name of its own assembly, and a name written into the document is replaced by it.
- **One query file per query**, role `CSharpQuery`: a complete C# source file - its using directives (`using NHibernate;`, …), the namespace of the entity classes (`namespace Shop;`) and one public static class holding one public static method `public static IQuery MethodName(ISession session, …)`, which returns `session.CreateQuery(hql)` with every parameter set and does not list it; beside it the HQL text alone as a file of role `HqlQuery` (`MethodName.hql`). Where you write the query with NHibernate's LINQ provider instead, the method is `public static IQueryable<TEntity> MethodName(ISession session, …)` over `session.Query<TEntity>()` (`using NHibernate.Linq;`), the role of the file is `CSharpLinqQuery`, and there is no HQL file. The caller compiles the file as it is, together with the entity files, in a project that references NHibernate and has the implicit usings `System`, `System.Collections.Generic` and `System.Linq`; every other using directive stands in the file.
- Where you write a query as native SQL (`session.CreateSQLQuery`), add its SQL statement as one more file of role `SqlQuery`.
- **The build of the caller**: the files are compiled as C# 14 for .NET 10 with nullable reference types enabled, in one assembly that references the package `NHibernate` of the version named above with its dependencies, and no other package. The name of every file ends in the extension of its role: `.cs` for `CSharpEntity`, `CSharpQuery` and `CSharpLinqQuery`, `.xml` for `XML`, `.hql` for `HqlQuery`, `.sql` for `SqlQuery`.
- Nothing else: no session factory, no configuration, no connection string.

## How the query is called

Each query method takes the open session (`ISession session`) first and then one parameter for each parameter of its source query, under the name the source gives it. The caller compiles the translation, runs every query below and compares its rows with the rows the source query returns over the same data.

- `LdbcBi10`: The caller passes the open session (`ISession session`) first and then exactly these arguments, in this order: `personId` (an integer), `country` (a string) and `tagClass` (a string). It reads every row of the result by these fields, in this order: `ExpertCandidatePersonId`, `TagName`, `MessageCount`. The query returns a projection: in HQL the `select` clause lists these fields in this order and each row comes back as an array of them; in the LINQ form each element is an object whose members carry these names. The order of the rows is not compared.

## The environment of the caller

The caller supplies this environment, and the translation neither configures nor changes it:

- The code runs against Microsoft SQL Server 2022, database compatibility level 160, collation `SQL_Latin1_General_CP1_CI_AS`.
- The session has the defaults of the driver: language `us_english`, `DATEFIRST 7`, `DATEFORMAT mdy`; `ANSI_NULLS`, `QUOTED_IDENTIFIER`, `ANSI_WARNINGS`, `ANSI_PADDING` and `CONCAT_NULL_YIELDS_NULL` on, `ARITHABORT` off; isolation level `READ COMMITTED`.
- The default schema of the login is `dbo`, and the tables of the input are not in it.
- The process and the server run in the time zone UTC. The culture of a .NET process is the invariant culture, the locale of a Java process is `en_US`.
- Every query runs in a connection, context, session or entity manager of its own, and the caller begins no transaction. The command timeout is 120 seconds.
- The caller creates and validates no table: no schema generation, no migration, no schema validation.
- The session factory is built from the mapping documents of the answer alone, with these properties: `dialect` = `NHibernate.Dialect.MsSql2012Dialect`, `connection.driver_class` = `NHibernate.Driver.MicrosoftDataSqlClientDriver`, `hbm2ddl.keywords` = `none`. Every other property has its default.
- With `hbm2ddl.keywords` = `none`, NHibernate does not quote reserved words by itself.
- The caller sets no `default_schema` and registers no naming strategy, no user type, no filter, no custom function and no LINQ generator. The flush mode is `Auto`.

## The database

The tables of the input are these, in the schema `{{schema}}`; the translation maps them and creates none of them:

```sql
CREATE TABLE [{{schema}}].[Message] (
    [Id] BIGINT NOT NULL,
    [CreationDate] DATETIME2(3) NOT NULL,
    [LocationIp] VARCHAR(40) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [BrowserUsed] VARCHAR(40) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [Content] NVARCHAR(2000) COLLATE Latin1_General_100_BIN2 NULL,
    [ImageFile] VARCHAR(256) COLLATE Latin1_General_100_BIN2 NULL,
    [Length] INT NOT NULL,
    [CreatorPersonId] BIGINT NOT NULL,
    [LocationCountryId] BIGINT NOT NULL,
    [ParentMessageId] BIGINT NULL,
    [RootPostId] BIGINT NOT NULL,
    [ContainerForumId] BIGINT NOT NULL,
    [RootPostLanguage] VARCHAR(40) COLLATE Latin1_General_100_BIN2 NULL,
    CONSTRAINT [PK_Message] PRIMARY KEY ([Id])
);
GO
CREATE TABLE [{{schema}}].[Message_hasTag_Tag] (
    [MessageId] BIGINT NOT NULL,
    [TagId] BIGINT NOT NULL,
    CONSTRAINT [PK_Message_hasTag_Tag] PRIMARY KEY ([MessageId], [TagId])
);
GO
CREATE TABLE [{{schema}}].[Person] (
    [Id] BIGINT NOT NULL,
    [FirstName] NVARCHAR(80) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [LastName] NVARCHAR(80) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [Gender] VARCHAR(10) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [Birthday] DATE NOT NULL,
    [CreationDate] DATETIME2(3) NOT NULL,
    [LocationIp] VARCHAR(40) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [BrowserUsed] VARCHAR(40) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [LocationCityId] BIGINT NOT NULL,
    CONSTRAINT [PK_Person] PRIMARY KEY ([Id])
);
GO
CREATE TABLE [{{schema}}].[Person_knows_Person] (
    [Person1Id] BIGINT NOT NULL,
    [Person2Id] BIGINT NOT NULL,
    [CreationDate] DATETIME2(3) NOT NULL,
    CONSTRAINT [PK_Person_knows_Person] PRIMARY KEY ([Person1Id], [Person2Id])
);
GO
CREATE TABLE [{{schema}}].[Place] (
    [Id] BIGINT NOT NULL,
    [Name] NVARCHAR(256) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [Url] NVARCHAR(256) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [Type] VARCHAR(12) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [PartOfPlaceId] BIGINT NULL,
    CONSTRAINT [PK_Place] PRIMARY KEY ([Id])
);
GO
CREATE TABLE [{{schema}}].[Tag] (
    [Id] BIGINT NOT NULL,
    [Name] NVARCHAR(256) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [Url] NVARCHAR(256) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [TypeTagClassId] BIGINT NOT NULL,
    CONSTRAINT [PK_Tag] PRIMARY KEY ([Id])
);
GO
CREATE TABLE [{{schema}}].[TagClass] (
    [Id] BIGINT NOT NULL,
    [Name] NVARCHAR(256) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [Url] NVARCHAR(256) COLLATE Latin1_General_100_BIN2 NOT NULL,
    [SubclassOfTagClassId] BIGINT NULL,
    CONSTRAINT [PK_TagClass] PRIMARY KEY ([Id])
);
GO
ALTER TABLE [{{schema}}].[Message] ADD CONSTRAINT [FK_Message_CreatorPerson] FOREIGN KEY ([CreatorPersonId]) REFERENCES [{{schema}}].[Person] ([Id]);
GO
ALTER TABLE [{{schema}}].[Message] ADD CONSTRAINT [FK_Message_LocationCountry] FOREIGN KEY ([LocationCountryId]) REFERENCES [{{schema}}].[Place] ([Id]);
GO
ALTER TABLE [{{schema}}].[Message] ADD CONSTRAINT [FK_Message_ParentMessage] FOREIGN KEY ([ParentMessageId]) REFERENCES [{{schema}}].[Message] ([Id]);
GO
ALTER TABLE [{{schema}}].[Message] ADD CONSTRAINT [FK_Message_RootPost] FOREIGN KEY ([RootPostId]) REFERENCES [{{schema}}].[Message] ([Id]);
GO
ALTER TABLE [{{schema}}].[Message_hasTag_Tag] ADD CONSTRAINT [FK_Message_hasTag_Tag_Message] FOREIGN KEY ([MessageId]) REFERENCES [{{schema}}].[Message] ([Id]);
GO
ALTER TABLE [{{schema}}].[Message_hasTag_Tag] ADD CONSTRAINT [FK_Message_hasTag_Tag_Tag] FOREIGN KEY ([TagId]) REFERENCES [{{schema}}].[Tag] ([Id]);
GO
ALTER TABLE [{{schema}}].[Person] ADD CONSTRAINT [FK_Person_LocationCity] FOREIGN KEY ([LocationCityId]) REFERENCES [{{schema}}].[Place] ([Id]);
GO
ALTER TABLE [{{schema}}].[Person_knows_Person] ADD CONSTRAINT [FK_Person_knows_Person_Person1] FOREIGN KEY ([Person1Id]) REFERENCES [{{schema}}].[Person] ([Id]);
GO
ALTER TABLE [{{schema}}].[Person_knows_Person] ADD CONSTRAINT [FK_Person_knows_Person_Person2] FOREIGN KEY ([Person2Id]) REFERENCES [{{schema}}].[Person] ([Id]);
GO
ALTER TABLE [{{schema}}].[Place] ADD CONSTRAINT [FK_Place_PartOfPlace] FOREIGN KEY ([PartOfPlaceId]) REFERENCES [{{schema}}].[Place] ([Id]);
GO
ALTER TABLE [{{schema}}].[Tag] ADD CONSTRAINT [FK_Tag_TypeTagClass] FOREIGN KEY ([TypeTagClassId]) REFERENCES [{{schema}}].[TagClass] ([Id]);
GO
ALTER TABLE [{{schema}}].[TagClass] ADD CONSTRAINT [FK_TagClass_SubclassOfTagClass] FOREIGN KEY ([SubclassOfTagClassId]) REFERENCES [{{schema}}].[TagClass] ([Id]);
GO
```

## The input

FILE: Message.cs
```csharp
namespace LdbcSnb;

public class Message
{
    public long Id { get; set; }

    public DateTime CreationDate { get; set; }

    public string LocationIp { get; set; } = "";

    public string BrowserUsed { get; set; } = "";

    public string? Content { get; set; }

    public string? ImageFile { get; set; }

    public int Length { get; set; }

    public long CreatorPersonId { get; set; }

    public long LocationCountryId { get; set; }

    public long? ParentMessageId { get; set; }

    public long RootPostId { get; set; }

    public long ContainerForumId { get; set; }

    public string? RootPostLanguage { get; set; }
}
```

FILE: Message_hasTag_Tag.cs
```csharp
namespace LdbcSnb;

public class Message_hasTag_Tag
{
    public long MessageId { get; set; }

    public long TagId { get; set; }
}
```

FILE: Person.cs
```csharp
namespace LdbcSnb;

public class Person
{
    public long Id { get; set; }

    public string FirstName { get; set; } = "";

    public string LastName { get; set; } = "";

    public string Gender { get; set; } = "";

    public DateOnly Birthday { get; set; }

    public DateTime CreationDate { get; set; }

    public string LocationIp { get; set; } = "";

    public string BrowserUsed { get; set; } = "";

    public long LocationCityId { get; set; }
}
```

FILE: Person_knows_Person.cs
```csharp
namespace LdbcSnb;

public class Person_knows_Person
{
    public long Person1Id { get; set; }

    public long Person2Id { get; set; }

    public DateTime CreationDate { get; set; }
}
```

FILE: Place.cs
```csharp
namespace LdbcSnb;

public class Place
{
    public long Id { get; set; }

    public string Name { get; set; } = "";

    public string Url { get; set; } = "";

    public string Type { get; set; } = "";

    public long? PartOfPlaceId { get; set; }
}
```

FILE: Tag.cs
```csharp
namespace LdbcSnb;

public class Tag
{
    public long Id { get; set; }

    public string Name { get; set; } = "";

    public string Url { get; set; } = "";

    public long TypeTagClassId { get; set; }
}
```

FILE: TagClass.cs
```csharp
namespace LdbcSnb;

public class TagClass
{
    public long Id { get; set; }

    public string Name { get; set; } = "";

    public string Url { get; set; } = "";

    public long? SubclassOfTagClassId { get; set; }
}
```

FILE: LdbcBi10.sql
```sql
SELECT TOP (100) e.Id AS ExpertCandidatePersonId, t.Name AS TagName, COUNT(DISTINCT m.Id) AS MessageCount
FROM {{schema}}.Person AS e
JOIN {{schema}}.Place AS ci ON ci.Id = e.LocationCityId
JOIN {{schema}}.Place AS co ON co.Id = ci.PartOfPlaceId
JOIN {{schema}}.Message AS m ON m.CreatorPersonId = e.Id
JOIN {{schema}}.Message_hasTag_Tag AS mt ON mt.MessageId = m.Id
JOIN {{schema}}.Tag AS t ON t.Id = mt.TagId
WHERE co.Name = @country
  AND e.Id <> @personId
  AND (e.Id IN (SELECT k3.Person2Id FROM {{schema}}.Person_knows_Person AS k1
                JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
                JOIN {{schema}}.Person_knows_Person AS k3 ON k3.Person1Id = k2.Person2Id
                WHERE k1.Person1Id = @personId)
       OR e.Id IN (SELECT k4.Person2Id FROM {{schema}}.Person_knows_Person AS k1
                   JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
                   JOIN {{schema}}.Person_knows_Person AS k3 ON k3.Person1Id = k2.Person2Id
                   JOIN {{schema}}.Person_knows_Person AS k4 ON k4.Person1Id = k3.Person2Id
                   WHERE k1.Person1Id = @personId))
  AND e.Id NOT IN (SELECT k1.Person2Id FROM {{schema}}.Person_knows_Person AS k1 WHERE k1.Person1Id = @personId)
  AND e.Id NOT IN (SELECT k2.Person2Id FROM {{schema}}.Person_knows_Person AS k1
                   JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
                   WHERE k1.Person1Id = @personId)
  AND EXISTS (
      SELECT ct.TagId FROM {{schema}}.Message_hasTag_Tag AS ct
      JOIN {{schema}}.Tag AS ctt ON ctt.Id = ct.TagId
      JOIN {{schema}}.TagClass AS tc ON tc.Id = ctt.TypeTagClassId
      WHERE ct.MessageId = m.Id AND tc.Name = @tagClass)
GROUP BY e.Id, t.Name
ORDER BY MessageCount DESC, t.Name ASC, e.Id ASC
```

## The form of the answer

The whole reply is the document below and nothing else - it begins with the first `FILE:` line and ends with the closing fence of the report; a reader takes every character outside the blocks as a breach of the form. Write every file of the translation into the reply itself: no attachment, no file to download, no canvas or artifact panel. For each file write one line

FILE: <file name> | <role>

and directly below it one fenced code block with the whole content of the file. The roles are `CSharpEntity`, `XML`, `CSharpQuery`, `HqlQuery`, `CSharpLinqQuery` and `SqlQuery`. Nothing outside these blocks is read as code.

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

In the report, name the model you are. List every tool you or your interface used, every source you consulted and every piece of context your interface supplied beyond this message - a memory, a saved fact about the user, a custom instruction, a project, a file -, and leave all three lists empty if there were none. List the assumptions you made.

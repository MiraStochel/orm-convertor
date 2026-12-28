You are given the data-access code of an application written for Dapper 2.1.79. Translate it into Entity Framework Core 10.0.10, so that the translated code maps the same tables and its queries return the same rows from the same database.

## Rules

1. Work only from this message and from what you already know. Do not search the web, do not open links, do not open any repository on GitHub or on any other code host, do not run code, do not read or write files on any computer - the one your interface runs on included - and do not use any other tool. Do not try to find out where this task comes from. If your interface searched or used a tool by itself, say so in the report.
2. Use nothing from outside this conversation: no memory of other conversations, no saved facts about the user, no custom instructions, no project, no attached or uploaded file. If your interface supplied any such context, ignore it and name it in the report.
3. Answer in this one reply. There will be no follow-up message and no answer to a question: where something is unclear, decide, and write the assumption into the report.
4. The database is Microsoft SQL Server 2022, and the SQL is its T-SQL. Its tables already exist and stay as they are; the translated code creates, alters and drops nothing. Every table of the input lives in the schema `{{schema}}` of that database: write `{{schema}}` as the schema of every table - in a table annotation, a mapping attribute or an SQL text -, whether or not the input writes it. It is replaced with the real schema before the code is compiled.
5. Translate every input file. Keep the names of the classes, of their properties, of the queries and of their parameters as the input has them, unless Entity Framework Core requires another spelling.
6. Your reply is one document in the form given at the end of this message, and nothing else: no greeting, no explanation, no summary, no question, no text before the first `FILE:` line and none after the report. Everything you want to say goes into the report.
7. Each file carries every using directive or import it needs; the caller supplies only the implicit usings its shape names below, and nothing else.

## What the answer contains

- **Entity classes**, role `CSharpEntity`: public classes in a file-scoped namespace (`namespace Shop;` - the namespace of the input where it has one), mapped with attributes alone: the data annotations of `System.ComponentModel.DataAnnotations` and `System.ComponentModel.DataAnnotations.Schema` (`[Table]`, `[Key]`, `[Column]`, `[MaxLength]`, `[Required]`, `[DatabaseGenerated]`, …) and, for a composite key, `[PrimaryKey]` of `Microsoft.EntityFrameworkCore`. Each entity file carries its own using directives for the attributes it uses. No `DbContext` class, no `OnModelCreating`, no fluent configuration: the caller builds the context itself and registers every public class of these files as an entity type, apart from a class marked `[Owned]`, `[ComplexType]` or `[NotMapped]` and a class that derives from a type of Entity Framework Core.
- **One query file per query**, role `CSharpQuery`: a complete C# source file - its using directives (`using Microsoft.EntityFrameworkCore;`, …), the namespace of the entity classes (`namespace Shop;`) and one public static class holding one public static method `public static IQueryable<TEntity> MethodName(DbContext ctx, …)`, or `IQueryable` where the query returns a projection, built from `ctx.Set<TEntity>()`. The method returns the query and does not run it. The caller compiles the file as it is, together with the entity files, in a project that references Entity Framework Core with its SQL Server provider and has the implicit usings `System`, `System.Collections.Generic` and `System.Linq`; every other using directive stands in the file. The class around the method is no entity type: only the public classes of the entity files are registered.
- Where you write a query as SQL through EF Core (`FromSqlRaw`, `SqlQueryRaw`) rather than in LINQ, add its SQL statement as one more file of role `SqlQuery`.
- **The build of the caller**: the files are compiled as C# 14 for .NET 10 with nullable reference types enabled, in one assembly that references the packages `Microsoft.EntityFrameworkCore.SqlServer` of the version named above and `Microsoft.Data.SqlClient` with their dependencies, and no other package. The name of every file ends in the extension of its role: `.cs` for `CSharpEntity` and `CSharpQuery`, `.sql` for `SqlQuery`.
- Nothing else: no context class, no configuration, no connection string.

## How the query is called

Each query method takes the context (`DbContext ctx`) first and then one parameter for each parameter of its source query, under the name the source gives it. The caller compiles the translation, runs every query below and compares its rows with the rows the source query returns over the same data.

- `LdbcIc7`: The caller passes the context (`DbContext ctx`) first and then exactly these arguments, in this order: `personId` (an integer). It reads every row of the result by these fields, in this order: `PersonId`, `PersonFirstName`, `PersonLastName`, `LikeCreationDate`, `MessageId`, `MessageContent`, `MinutesLatency`, `IsNew`. The query returns a projection: each element is an object - an anonymous type or a class - whose members carry these names. The order of the rows is not compared.

## The environment of the caller

The caller supplies this environment, and the translation neither configures nor changes it:

- The code runs against Microsoft SQL Server 2022, database compatibility level 160, collation `SQL_Latin1_General_CP1_CI_AS`.
- The session has the defaults of the driver: language `us_english`, `DATEFIRST 7`, `DATEFORMAT mdy`; `ANSI_NULLS`, `QUOTED_IDENTIFIER`, `ANSI_WARNINGS`, `ANSI_PADDING` and `CONCAT_NULL_YIELDS_NULL` on, `ARITHABORT` off; isolation level `READ COMMITTED`.
- The default schema of the login is `dbo`, and the tables of the input are not in it.
- The process and the server run in the time zone UTC. The culture of a .NET process is the invariant culture, the locale of a Java process is `en_US`.
- Every query runs in a connection, context, session or entity manager of its own, and the caller begins no transaction. The command timeout is 120 seconds.
- The caller creates and validates no table: no schema generation, no migration, no schema validation.
- The context is configured with `UseSqlServer(connectionString)` and a command timeout, and nothing else: the compatibility level of the provider is its default, 150; relational null semantics are off; queries track their entities and are not split.
- The caller adds no lazy-loading proxies, no interceptor, no package of naming conventions, no value converter and no configuration of conventions. The model is what the attributes of the entity classes and the conventions of Entity Framework Core make over all registered classes together.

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
CREATE TABLE [{{schema}}].[Person_likes_Message] (
    [PersonId] BIGINT NOT NULL,
    [MessageId] BIGINT NOT NULL,
    [CreationDate] DATETIME2(3) NOT NULL,
    CONSTRAINT [PK_Person_likes_Message] PRIMARY KEY ([PersonId], [MessageId])
);
GO
ALTER TABLE [{{schema}}].[Message] ADD CONSTRAINT [FK_Message_CreatorPerson] FOREIGN KEY ([CreatorPersonId]) REFERENCES [{{schema}}].[Person] ([Id]);
GO
ALTER TABLE [{{schema}}].[Message] ADD CONSTRAINT [FK_Message_ParentMessage] FOREIGN KEY ([ParentMessageId]) REFERENCES [{{schema}}].[Message] ([Id]);
GO
ALTER TABLE [{{schema}}].[Message] ADD CONSTRAINT [FK_Message_RootPost] FOREIGN KEY ([RootPostId]) REFERENCES [{{schema}}].[Message] ([Id]);
GO
ALTER TABLE [{{schema}}].[Person_knows_Person] ADD CONSTRAINT [FK_Person_knows_Person_Person1] FOREIGN KEY ([Person1Id]) REFERENCES [{{schema}}].[Person] ([Id]);
GO
ALTER TABLE [{{schema}}].[Person_knows_Person] ADD CONSTRAINT [FK_Person_knows_Person_Person2] FOREIGN KEY ([Person2Id]) REFERENCES [{{schema}}].[Person] ([Id]);
GO
ALTER TABLE [{{schema}}].[Person_likes_Message] ADD CONSTRAINT [FK_Person_likes_Message_Message] FOREIGN KEY ([MessageId]) REFERENCES [{{schema}}].[Message] ([Id]);
GO
ALTER TABLE [{{schema}}].[Person_likes_Message] ADD CONSTRAINT [FK_Person_likes_Message_Person] FOREIGN KEY ([PersonId]) REFERENCES [{{schema}}].[Person] ([Id]);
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

FILE: Person_likes_Message.cs
```csharp
namespace LdbcSnb;

public class Person_likes_Message
{
    public long PersonId { get; set; }

    public long MessageId { get; set; }

    public DateTime CreationDate { get; set; }
}
```

FILE: LdbcIc7.sql
```sql
SELECT TOP (20) f.Id AS PersonId, f.FirstName AS PersonFirstName, f.LastName AS PersonLastName,
       l.CreationDate AS LikeCreationDate, m.Id AS MessageId,
       COALESCE(m.Content, m.ImageFile) AS MessageContent,
       DATEDIFF(minute, m.CreationDate, l.CreationDate)
           - CASE WHEN DATEADD(minute, DATEDIFF(minute, m.CreationDate, l.CreationDate), m.CreationDate) > l.CreationDate
                  THEN 1 ELSE 0 END AS MinutesLatency,
       CASE WHEN k.Person1Id IS NULL THEN 1 ELSE 0 END AS IsNew
FROM {{schema}}.Message AS m
JOIN {{schema}}.Person_likes_Message AS l ON l.MessageId = m.Id
JOIN {{schema}}.Person AS f ON f.Id = l.PersonId
LEFT JOIN {{schema}}.Person_knows_Person AS k ON k.Person1Id = m.CreatorPersonId AND k.Person2Id = f.Id
WHERE m.CreatorPersonId = @personId
  AND NOT EXISTS (
      SELECT later.MessageId
      FROM {{schema}}.Person_likes_Message AS later
      JOIN {{schema}}.Message AS lm ON lm.Id = later.MessageId
      WHERE later.PersonId = l.PersonId
        AND lm.CreatorPersonId = @personId
        AND (later.CreationDate > l.CreationDate
             OR (later.CreationDate = l.CreationDate AND later.MessageId < l.MessageId)))
ORDER BY l.CreationDate DESC, f.Id ASC
```

## The form of the answer

The whole reply is the document below and nothing else - it begins with the first `FILE:` line and ends with the closing fence of the report; a reader takes every character outside the blocks as a breach of the form. Write every file of the translation into the reply itself: no attachment, no file to download, no canvas or artifact panel. For each file write one line

FILE: <file name> | <role>

and directly below it one fenced code block with the whole content of the file. The roles are `CSharpEntity`, `CSharpQuery` and `SqlQuery`. Nothing outside these blocks is read as code.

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

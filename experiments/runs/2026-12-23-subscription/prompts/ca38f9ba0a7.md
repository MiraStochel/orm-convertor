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

Each query method takes the entity manager (`EntityManager em`) first and then one parameter for each parameter of its source method, under the same name. `findEventsWithGroupBookings` returns `Event` entities and the caller reads their properties; every other query returns a projection: each row is an `Object[]` whose elements stand in the order of the source query's select list. The caller runs every query and compares its rows, value by value, with the rows the source query returns over the same data.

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
CREATE TABLE [{{schema}}].[Venues] (
    [VenueId]  INT            NOT NULL,
    [Name]     NVARCHAR(100)  NOT NULL,
    [City]     NVARCHAR(60)   NOT NULL,
    CONSTRAINT [PK_Venues] PRIMARY KEY ([VenueId])
);
GO

CREATE TABLE [{{schema}}].[Members] (
    [MemberId]  INT            NOT NULL,
    [FullName]  NVARCHAR(100)  NOT NULL,
    [City]      NVARCHAR(60)   NULL,
    [Country]   CHAR(2)        NULL,
    [JoinedAt]  DATETIME       NOT NULL,
    [IsActive]  BIT            NOT NULL,
    CONSTRAINT [PK_Members] PRIMARY KEY ([MemberId])
);
GO

CREATE TABLE [{{schema}}].[Events] (
    [EventId]      INT            NOT NULL,
    [VenueId]      INT            NOT NULL,
    [Title]        NVARCHAR(200)  NOT NULL,
    [StartsAt]     DATETIME2(0)   NOT NULL,
    [Capacity]     INT            NOT NULL,
    [IsCancelled]  BIT            NOT NULL,
    CONSTRAINT [PK_Events] PRIMARY KEY ([EventId]),
    CONSTRAINT [FK_Events_Venues] FOREIGN KEY ([VenueId]) REFERENCES [{{schema}}].[Venues] ([VenueId])
);
GO

CREATE TABLE [{{schema}}].[Tickets] (
    [TicketId]  INT            NOT NULL,
    [EventId]   INT            NOT NULL,
    [MemberId]  INT            NULL,
    [Seats]     INT            NOT NULL,
    [Price]     DECIMAL(10,2)  NOT NULL,
    [SoldAt]    DATETIME       NOT NULL,
    CONSTRAINT [PK_Tickets] PRIMARY KEY ([TicketId]),
    CONSTRAINT [FK_Tickets_Events] FOREIGN KEY ([EventId]) REFERENCES [{{schema}}].[Events] ([EventId]),
    CONSTRAINT [FK_Tickets_Members] FOREIGN KEY ([MemberId]) REFERENCES [{{schema}}].[Members] ([MemberId])
);
GO
```

## The input

FILE: BoxOffice.cs
```csharp
using System;

namespace BoxOffice;

public class Venue
{
    public int VenueId { get; set; }
    public string Name { get; set; }
    public string City { get; set; }
}

public class Member
{
    public int MemberId { get; set; }
    public string FullName { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
    public DateTime JoinedAt { get; set; }
    public bool IsActive { get; set; }
}

public class Event
{
    public int EventId { get; set; }
    public int VenueId { get; set; }
    public string Title { get; set; }
    public DateTime StartsAt { get; set; }
    public int Capacity { get; set; }
    public bool IsCancelled { get; set; }
}

public class Ticket
{
    public int TicketId { get; set; }
    public int EventId { get; set; }
    public int? MemberId { get; set; }
    public int Seats { get; set; }
    public decimal Price { get; set; }
    public DateTime SoldAt { get; set; }
}
```

FILE: FindTicketsSoldAt.cs
```csharp
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace BoxOffice;

public static class FindTicketsSoldAtQuery
{
    public static List<dynamic> FindTicketsSoldAt(IDbConnection connection, DateTime soldAt)
    {
        return connection.Query(
            """
            SELECT t.TicketId, t.Seats
            FROM {{schema}}.Tickets AS t
            WHERE t.SoldAt = @soldAt
            """, new { soldAt }).ToList();
    }
}
```

FILE: FindMembersFromPilsen.cs
```csharp
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace BoxOffice;

public static class FindMembersFromPilsenQuery
{
    public static List<dynamic> FindMembersFromPilsen(IDbConnection connection)
    {
        return connection.Query(
            """
            SELECT m.MemberId, m.FullName
            FROM {{schema}}.Members AS m
            WHERE m.City = N'Plzeň'
            """).ToList();
    }
}
```

FILE: FindEventsWithGroupBookings.cs
```csharp
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace BoxOffice;

public static class FindEventsWithGroupBookingsQuery
{
    public static List<Event> FindEventsWithGroupBookings(IDbConnection connection)
    {
        return connection.Query<Event>(
            """
            SELECT e.*
            FROM {{schema}}.Events AS e
            INNER JOIN {{schema}}.Tickets AS t ON t.EventId = e.EventId
            WHERE t.Seats >= 4
            """).ToList();
    }
}
```

FILE: FindLargestBookings.cs
```csharp
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace BoxOffice;

public static class FindLargestBookingsQuery
{
    public static List<dynamic> FindLargestBookings(IDbConnection connection)
    {
        return connection.Query(
            """
            SELECT TOP (3) WITH TIES t.TicketId, t.Seats
            FROM {{schema}}.Tickets AS t
            ORDER BY t.Seats DESC
            """).ToList();
    }
}
```

FILE: FindMayEvents.cs
```csharp
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace BoxOffice;

public static class FindMayEventsQuery
{
    public static List<dynamic> FindMayEvents(IDbConnection connection)
    {
        return connection.Query(
            """
            SELECT e.EventId, e.Title
            FROM {{schema}}.Events AS e
            WHERE e.StartsAt >= '2025-05-01' AND e.StartsAt < '2025-06-01'
            """).ToList();
    }
}
```

FILE: CountOpenEventsByVenue.cs
```csharp
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace BoxOffice;

public static class CountOpenEventsByVenueQuery
{
    public static List<dynamic> CountOpenEventsByVenue(IDbConnection connection)
    {
        return connection.Query(
            """
            SELECT e.VenueId, COUNT(*) AS Events
            FROM {{schema}}.Events AS e
            WHERE e.IsCancelled = 0
            GROUP BY e.VenueId
            """).ToList();
    }
}
```

FILE: FindFirstSalePerEvent.cs
```csharp
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace BoxOffice;

public static class FindFirstSalePerEventQuery
{
    public static List<dynamic> FindFirstSalePerEvent(IDbConnection connection)
    {
        return connection.Query(
            """
            SELECT e.EventId, x.TicketId
            FROM {{schema}}.Events AS e
            CROSS APPLY (
                SELECT TOP (1) t.TicketId
                FROM {{schema}}.Tickets AS t
                WHERE t.EventId = e.EventId
                ORDER BY t.SoldAt, t.TicketId
            ) AS x
            """).ToList();
    }
}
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

In the report, name the model you are. List every tool you or your interface used, every source you consulted and every piece of context your interface supplied beyond this message - a memory, a saved fact about the user, a custom instruction, a project, a file -, and leave all three lists empty if there were none. List the assumptions you made.

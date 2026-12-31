FILE: Message.cs | CSharpEntity

```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LdbcSnb;

[Table("{{schema}}.Message")]
public class Message
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long Id { get; set; }

    public DateTime CreationDate { get; set; }

    [MaxLength(40)]
    public string LocationIp { get; set; } = "";

    [MaxLength(40)]
    public string BrowserUsed { get; set; } = "";

    [MaxLength(2000)]
    public string? Content { get; set; }

    [MaxLength(256)]
    public string? ImageFile { get; set; }

    public int Length { get; set; }

    public long CreatorPersonId { get; set; }

    public long LocationCountryId { get; set; }

    public long? ParentMessageId { get; set; }

    public long RootPostId { get; set; }

    public long ContainerForumId { get; set; }

    [MaxLength(40)]
    public string? RootPostLanguage { get; set; }
}
```

FILE: Person.cs | CSharpEntity

```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LdbcSnb;

[Table("{{schema}}.Person")]
public class Person
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long Id { get; set; }

    [MaxLength(80)]
    public string FirstName { get; set; } = "";

    [MaxLength(80)]
    public string LastName { get; set; } = "";

    [MaxLength(10)]
    public string Gender { get; set; } = "";

    public DateOnly Birthday { get; set; }

    public DateTime CreationDate { get; set; }

    [MaxLength(40)]
    public string LocationIp { get; set; } = "";

    [MaxLength(40)]
    public string BrowserUsed { get; set; } = "";

    public long LocationCityId { get; set; }
}
```

FILE: Person_knows_Person.cs | CSharpEntity

```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LdbcSnb;

[Table("{{schema}}.Person_knows_Person")]
[PrimaryKey(new[] { "Person1Id", "Person2Id" })]
public class Person_knows_Person
{
    public long Person1Id { get; set; }

    public long Person2Id { get; set; }

    public DateTime CreationDate { get; set; }
}
```

FILE: Person_likes_Message.cs | CSharpEntity

```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LdbcSnb;

[Table("{{schema}}.Person_likes_Message")]
[PrimaryKey(new[] { "PersonId", "MessageId" })]
public class Person_likes_Message
{
    public long PersonId { get; set; }

    public long MessageId { get; set; }

    public DateTime CreationDate { get; set; }
}
```

FILE: LdbcIc7.cs | CSharpQuery

```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace LdbcSnb;

public static class LdbcIc7Query
{
    public static IQueryable LdbcIc7(DbContext ctx, int personId)
    {
        var message = ctx.Set<Message>();
        var like = ctx.Set<Person_likes_Message>();
        var person = ctx.Set<Person>();
        var knows = ctx.Set<Person_knows_Person>();

        // Server side part: joins, filters, ordering and TOP (20).
        var top =
            (from m in message
             join l in like on m.Id equals l.MessageId
             join f in person on l.PersonId equals f.Id
             where m.CreatorPersonId == personId
                 && !like.Any(x => x.PersonId == l.PersonId
                     && (x.CreationDate > l.CreationDate
                         || (x.CreationDate == l.CreationDate && x.MessageId < l.MessageId))
                     && message.Any(lm => lm.Id == x.MessageId
                         && lm.CreatorPersonId == personId))
             orderby l.CreationDate descending, f.Id ascending
             select new
             {
                 PersonId = f.Id,
                 PersonFirstName = f.FirstName,
                 PersonLastName = f.LastName,
                 LikeCreationDate = l.CreationDate,
                 MessageId = m.Id,
                 MessageContent = m.Content ?? m.ImageFile,
                 MessageCreationDate = m.CreationDate,
                 IsNew = knows.Any(k => k.Person1Id == m.CreatorPersonId && k.Person2Id == f.Id) ? 0 : 1
             })
            .Take(20);

        // Client side part: MinutesLatency, which is
        //   DATEDIFF(minute, m.CreationDate, l.CreationDate)
        //   - CASE WHEN DATEADD(minute, DATEDIFF(minute, m.CreationDate, l.CreationDate), m.CreationDate)
        //             > l.CreationDate THEN 1 ELSE 0 END
        // which is exactly floor((l.CreationDate - m.CreationDate) in whole minutes).
        return top.AsEnumerable()
            .Select(x => new
            {
                x.PersonId,
                x.PersonFirstName,
                x.PersonLastName,
                x.LikeCreationDate,
                x.MessageId,
                x.MessageContent,
                MinutesLatency = (int)Math.Floor((x.LikeCreationDate - x.MessageCreationDate).TotalMinutes),
                x.IsNew
            })
            .AsQueryable();
    }
}
```

REPORT:

```json
{
  "model": "Anthropic Claude (the assistant model behind this interface); the interface did not disclose an exact version name to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The literal text {{schema}} is written verbatim inside every [Table] attribute so the caller's schema substitution applies to it; no other file or code refers to a schema.",
    "Column names in the database are identical to the CLR property names, so no [Column] name mappings are needed; only sizes are annotated with [MaxLength] matching the DDL (nvarchar/varchar lengths). The Latin1_General_100_BIN2 column collations cannot be expressed with data annotations and are irrelevant here, because no string column takes part in a predicate, join or ordering in this query.",
    "Keys are annotated explicitly ([Key] on Id, [PrimaryKey] for the two link tables) and marked [DatabaseGenerated(DatabaseGeneratedOption.None)] because the DDL declares no IDENTITY columns. No navigation properties are added, so EF Core builds no relationships; the tables and their constraints are untouched.",
    "Person.Birthday keeps its DateOnly type, which EF Core maps to SQL Server date.",
    "The query is written in LINQ (no raw SQL), so no SqlQuery file is produced. The server-side part reproduces the source SQL: inner joins, WHERE m.CreatorPersonId = @personId, ORDER BY l.CreationDate DESC, f.Id ASC and TOP (20) expressed as orderby ... Take(20).",
    "The source LEFT JOIN to Person_knows_Person is expressed as CASE WHEN EXISTS (...) THEN 0 ELSE 1 for IsNew. This is equivalent because (Person1Id, Person2Id) is the primary key of Person_knows_Person, so at most one row can match and the left join cannot multiply rows; Person1Id is NOT NULL, so 'k.Person1Id IS NULL' is exactly 'no match'.",
    "The source NOT EXISTS subquery joins Person_likes_Message to Message with an inner join on lm.Id = later.MessageId; this is expressed as a correlated Any over Message. It is equivalent because FK_Person_likes_Message_Message guarantees a Message row for every MessageId, so the inner join can neither drop nor duplicate rows.",
    "MinutesLatency cannot be translated from LINQ (EF Core 10 has no DATEDIFF/DATEADD function I can rely on with attributes-only configuration), so it is computed after the server-side projection. Derivation: DATEDIFF(minute, a, b) = M(b) - M(a) where M(x) is x truncated to the minute, and DATEADD(minute, M(b) - M(a), a) > b holds exactly when the sub-minute part of a exceeds that of b; in both cases the source expression equals floor((b - a) expressed in whole minutes). The .NET computation floor((l.CreationDate - m.CreationDate).TotalMinutes) reproduces it exactly: the exact value is a multiple of 1/60000 minute, so a double (relative error ~1e-16) can never cross an integer boundary for DATETIME2(3) values.",
    "The intermediate projection carries the extra member MessageCreationDate only so that MinutesLatency can be derived; the returned elements are new anonymous objects with exactly the eight required members (PersonId, PersonFirstName, PersonLastName, LikeCreationDate, MessageId, MessageContent, MinutesLatency, IsNew), of matching types (long, string, string, DateTime, long, string?, int, int).",
    "The method returns a non-generic IQueryable (anonymous type as element), which the task allows for projections; nothing is executed by the method itself - the single SQL command is issued when the caller enumerates the result.",
    "The query file name was chosen as LdbcIc7.cs (the source is LdbcIc7.sql) and the containing class as LdbcIc7Query; the method keeps the source name LdbcIc7 and the parameter name personId."
  ]
}
```
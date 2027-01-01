FILE: Message.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LdbcSnb;

[Table("Message", Schema = "{{schema}}")]
public class Message
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long Id { get; set; }

    [Column(TypeName = "datetime2(3)")]
    public DateTime CreationDate { get; set; }

    [Required]
    [MaxLength(40)]
    [Column(TypeName = "varchar(40)")]
    public string LocationIp { get; set; } = "";

    [Required]
    [MaxLength(40)]
    [Column(TypeName = "varchar(40)")]
    public string BrowserUsed { get; set; } = "";

    [MaxLength(2000)]
    [Column(TypeName = "nvarchar(2000)")]
    public string? Content { get; set; }

    [MaxLength(256)]
    [Column(TypeName = "varchar(256)")]
    public string? ImageFile { get; set; }

    public int Length { get; set; }

    public long CreatorPersonId { get; set; }

    public long LocationCountryId { get; set; }

    public long? ParentMessageId { get; set; }

    public long RootPostId { get; set; }

    public long ContainerForumId { get; set; }

    [MaxLength(40)]
    [Column(TypeName = "varchar(40)")]
    public string? RootPostLanguage { get; set; }
}
```

FILE: Person.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LdbcSnb;

[Table("Person", Schema = "{{schema}}")]
public class Person
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long Id { get; set; }

    [Required]
    [MaxLength(80)]
    [Column(TypeName = "nvarchar(80)")]
    public string FirstName { get; set; } = "";

    [Required]
    [MaxLength(80)]
    [Column(TypeName = "nvarchar(80)")]
    public string LastName { get; set; } = "";

    [Required]
    [MaxLength(10)]
    [Column(TypeName = "varchar(10)")]
    public string Gender { get; set; } = "";

    [Column(TypeName = "date")]
    public DateOnly Birthday { get; set; }

    [Column(TypeName = "datetime2(3)")]
    public DateTime CreationDate { get; set; }

    [Required]
    [MaxLength(40)]
    [Column(TypeName = "varchar(40)")]
    public string LocationIp { get; set; } = "";

    [Required]
    [MaxLength(40)]
    [Column(TypeName = "varchar(40)")]
    public string BrowserUsed { get; set; } = "";

    public long LocationCityId { get; set; }
}
```

FILE: Person_knows_Person.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LdbcSnb;

[Table("Person_knows_Person", Schema = "{{schema}}")]
[PrimaryKey(nameof(Person1Id), nameof(Person2Id))]
public class Person_knows_Person
{
    public long Person1Id { get; set; }

    public long Person2Id { get; set; }

    [Column(TypeName = "datetime2(3)")]
    public DateTime CreationDate { get; set; }
}
```

FILE: Person_likes_Message.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LdbcSnb;

[Table("Person_likes_Message", Schema = "{{schema}}")]
[PrimaryKey(nameof(PersonId), nameof(MessageId))]
public class Person_likes_Message
{
    public long PersonId { get; set; }

    public long MessageId { get; set; }

    [Column(TypeName = "datetime2(3)")]
    public DateTime CreationDate { get; set; }
}
```

FILE: LdbcIc7.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace LdbcSnb;

public static class LdbcIc7Queries
{
    public static IQueryable LdbcIc7(DbContext ctx, long personId)
    {
        var query =
            from m in ctx.Set<Message>()
            join l in ctx.Set<Person_likes_Message>() on m.Id equals l.MessageId
            join f in ctx.Set<Person>() on l.PersonId equals f.Id
            join k0 in ctx.Set<Person_knows_Person>()
                on new { P1 = m.CreatorPersonId, P2 = f.Id } equals new { P1 = k0.Person1Id, P2 = k0.Person2Id }
                into knows
            from k in knows.DefaultIfEmpty()
            where m.CreatorPersonId == personId
                && !(from later in ctx.Set<Person_likes_Message>()
                     join lm in ctx.Set<Message>() on later.MessageId equals lm.Id
                     where later.PersonId == l.PersonId
                         && lm.CreatorPersonId == personId
                         && (later.CreationDate > l.CreationDate
                             || (later.CreationDate == l.CreationDate && later.MessageId < l.MessageId))
                     select later).Any()
            orderby l.CreationDate descending, f.Id ascending
            select new
            {
                PersonId = f.Id,
                PersonFirstName = f.FirstName,
                PersonLastName = f.LastName,
                LikeCreationDate = l.CreationDate,
                MessageId = m.Id,
                MessageContent = m.Content ?? m.ImageFile,
                MinutesLatency = (int)EF.Functions.DateDiffMinute(m.CreationDate, l.CreationDate)
                    - (m.CreationDate.AddMinutes((int)EF.Functions.DateDiffMinute(m.CreationDate, l.CreationDate)) > l.CreationDate ? 1 : 0),
                IsNew = k == null ? 1 : 0
            };

        return query.Take(20);
    }
}
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace LdbcSnb of the input is kept as file-scoped namespace in all files.",
    "Every table is written as [Table(..., Schema = \"{{schema}}\")]; the DDL's table names are used unchanged.",
    "Column types are declared with TypeName from the DDL (datetime2(3), varchar, nvarchar, date); collations are not mapped because no comparison of strings is made in the query.",
    "Single-column keys (Id of Message and Person) carry DatabaseGenerated(None) so that EF Core does not treat them as identity columns; the caller creates no tables, so this only affects inserts, not the queries.",
    "Composite keys of Person_knows_Person and Person_likes_Message are declared with [PrimaryKey] on the class.",
    "No navigation properties are added, because the input has none and the queries use explicit joins; the foreign keys of the database are therefore not mapped as relationships.",
    "The input LdbcIc7.sql is translated to LINQ, so no SqlQuery file is produced; the query file is named LdbcIc7.cs.",
    "The static class is named LdbcIc7Queries because a member cannot carry the name of its enclosing type; the method keeps the name LdbcIc7.",
    "The method returns the non-generic IQueryable, because its elements are an anonymous type (a projection).",
    "personId is a long, matching the BIGINT key columns; an int argument is accepted by implicit conversion.",
    "The join to Person_knows_Person is a GroupJoin on a composite anonymous key, which is a left join; its key is unique, so no rows are duplicated.",
    "The NOT EXISTS is a correlated Any() over a join of Person_likes_Message and Message.",
    "EF.Functions.DateDiffMinute is assumed to return a nullable int, so it is cast to int; DateTime.AddMinutes is assumed to be translated by the SQL Server provider to DATEADD(minute, ...), with the int argument implicitly converted to double.",
    "The CASE WHEN k IS NULL is written as k == null on the left-joined entity, which EF Core translates to a null check on its key columns.",
    "Take(20) is applied after the ordering and the projection, which produces TOP (20) with the same ordering."
  ]
}
```
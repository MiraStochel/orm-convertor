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
    [Column(TypeName = "bigint")]
    public long Id { get; set; }

    [Column(TypeName = "datetime2(3)")]
    public DateTime CreationDate { get; set; }

    [Required]
    [Column(TypeName = "varchar(40)")]
    public string LocationIp { get; set; } = "";

    [Required]
    [Column(TypeName = "varchar(40)")]
    public string BrowserUsed { get; set; } = "";

    [Column(TypeName = "nvarchar(2000)")]
    public string? Content { get; set; }

    [Column(TypeName = "varchar(256)")]
    public string? ImageFile { get; set; }

    [Column(TypeName = "int")]
    public int Length { get; set; }

    [Column(TypeName = "bigint")]
    public long CreatorPersonId { get; set; }

    [Column(TypeName = "bigint")]
    public long LocationCountryId { get; set; }

    [Column(TypeName = "bigint")]
    public long? ParentMessageId { get; set; }

    [Column(TypeName = "bigint")]
    public long RootPostId { get; set; }

    [Column(TypeName = "bigint")]
    public long ContainerForumId { get; set; }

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
    [Column(TypeName = "bigint")]
    public long Id { get; set; }

    [Required]
    [Column(TypeName = "nvarchar(80)")]
    public string FirstName { get; set; } = "";

    [Required]
    [Column(TypeName = "nvarchar(80)")]
    public string LastName { get; set; } = "";

    [Required]
    [Column(TypeName = "varchar(10)")]
    public string Gender { get; set; } = "";

    [Column(TypeName = "date")]
    public DateOnly Birthday { get; set; }

    [Column(TypeName = "datetime2(3)")]
    public DateTime CreationDate { get; set; }

    [Required]
    [Column(TypeName = "varchar(40)")]
    public string LocationIp { get; set; } = "";

    [Required]
    [Column(TypeName = "varchar(40)")]
    public string BrowserUsed { get; set; } = "";

    [Column(TypeName = "bigint")]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column(TypeName = "bigint")]
    public long Person1Id { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column(TypeName = "bigint")]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column(TypeName = "bigint")]
    public long PersonId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column(TypeName = "bigint")]
    public long MessageId { get; set; }

    [Column(TypeName = "datetime2(3)")]
    public DateTime CreationDate { get; set; }
}
```

FILE: LdbcIc7.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace LdbcSnb;

public static class LdbcIc7Query
{
    public static IQueryable LdbcIc7(DbContext ctx, long personId)
    {
        var query =
            from m in ctx.Set<Message>()
            join l in ctx.Set<Person_likes_Message>() on m.Id equals l.MessageId
            join f in ctx.Set<Person>() on l.PersonId equals f.Id
            where m.CreatorPersonId == personId
                && !ctx.Set<Person_likes_Message>().Any(later =>
                    later.PersonId == l.PersonId
                    && (later.CreationDate > l.CreationDate
                        || (later.CreationDate == l.CreationDate
                            && later.MessageId < l.MessageId))
                    && ctx.Set<Message>().Any(lm =>
                        lm.Id == later.MessageId
                        && lm.CreatorPersonId == personId))
            let diff = EF.Functions.DateDiffMinute(m.CreationDate, l.CreationDate)
            let adjustment =
                EF.Functions.DateAddMinute(diff, m.CreationDate) > l.CreationDate
                    ? 1
                    : 0
            orderby l.CreationDate descending, f.Id ascending
            select new
            {
                PersonId = f.Id,
                PersonFirstName = f.FirstName,
                PersonLastName = f.LastName,
                LikeCreationDate = l.CreationDate,
                MessageId = m.Id,
                MessageContent = m.Content ?? m.ImageFile,
                MinutesLatency = (diff ?? 0) - adjustment,
                IsNew = ctx.Set<Person_knows_Person>().Any(k =>
                    k.Person1Id == m.CreatorPersonId
                    && k.Person2Id == f.Id) ? 0 : 1
            };

        return query.Take(20);
    }
}
```

REPORT:

```json
{
  "model": "OpenAI GPT-5 (exact version not exposed by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "personId is typed as long to match the BIGINT columns; an integer argument widens implicitly.",
    "IsNew is computed with a correlated EXISTS over Person_knows_Person instead of a LEFT JOIN; this is equivalent because its composite primary key permits at most one matching row.",
    "The SQL Server DATEDIFF/DATEADD adjustment is reproduced with EF.Functions.DateDiffMinute and DateAddMinute. The nullable function result is coalesced to zero only for typing; both source date columns are non-nullable, so the database result is unchanged.",
    "Column type facets are specified with mapping attributes, while collations come from the existing database columns because collation cannot be expressed by the allowed mapping attributes."
  ]
}
```
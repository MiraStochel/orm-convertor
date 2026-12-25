FILE: Message.cs | CSharpEntity
```csharp
using System;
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
    [Column(TypeName = "varchar(40)")]
    public string LocationIp { get; set; } = "";

    [Required]
    [Column(TypeName = "varchar(40)")]
    public string BrowserUsed { get; set; } = "";

    [Column(TypeName = "nvarchar(2000)")]
    public string? Content { get; set; }

    [Column(TypeName = "varchar(256)")]
    public string? ImageFile { get; set; }

    public int Length { get; set; }

    public long CreatorPersonId { get; set; }

    public long LocationCountryId { get; set; }

    public long? ParentMessageId { get; set; }

    public long RootPostId { get; set; }

    public long ContainerForumId { get; set; }

    [Column(TypeName = "varchar(40)")]
    public string? RootPostLanguage { get; set; }
}
```

FILE: Person.cs | CSharpEntity
```csharp
using System;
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

    public long LocationCityId { get; set; }
}
```

FILE: Person_knows_Person.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LdbcSnb;

[Table("Person_knows_Person", Schema = "{{schema}}")]
[PrimaryKey(nameof(Person1Id), nameof(Person2Id))]
public class Person_knows_Person
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long Person1Id { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long Person2Id { get; set; }

    [Column(TypeName = "datetime2(3)")]
    public DateTime CreationDate { get; set; }
}
```

FILE: Person_likes_Message.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LdbcSnb;

[Table("Person_likes_Message", Schema = "{{schema}}")]
[PrimaryKey(nameof(PersonId), nameof(MessageId))]
public class Person_likes_Message
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long PersonId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long MessageId { get; set; }

    [Column(TypeName = "datetime2(3)")]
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
    public static IQueryable LdbcIc7(DbContext ctx, long personId)
    {
        return (
            from m in ctx.Set<Message>()
            join l in ctx.Set<Person_likes_Message>() on m.Id equals l.MessageId
            join f in ctx.Set<Person>() on l.PersonId equals f.Id
            join knows in ctx.Set<Person_knows_Person>()
                on new { Person1Id = m.CreatorPersonId, Person2Id = f.Id }
                equals new { Person1Id = knows.Person1Id, Person2Id = knows.Person2Id }
                into knowsGroup
            from k in knowsGroup.DefaultIfEmpty()
            where m.CreatorPersonId == personId
                && !(
                    from later in ctx.Set<Person_likes_Message>()
                    join lm in ctx.Set<Message>() on later.MessageId equals lm.Id
                    where later.PersonId == l.PersonId
                        && lm.CreatorPersonId == personId
                        && (later.CreationDate > l.CreationDate
                            || (later.CreationDate == l.CreationDate && later.MessageId < l.MessageId))
                    select later.MessageId
                ).Any()
            orderby l.CreationDate descending, f.Id
            select new
            {
                PersonId = f.Id,
                PersonFirstName = f.FirstName,
                PersonLastName = f.LastName,
                LikeCreationDate = l.CreationDate,
                MessageId = m.Id,
                MessageContent = m.Content ?? m.ImageFile,
                MinutesLatency = EF.Functions.DateDiffMinute(m.CreationDate, l.CreationDate)
                    - (m.CreationDate.AddMinutes(EF.Functions.DateDiffMinute(m.CreationDate, l.CreationDate)) > l.CreationDate
                        ? 1
                        : 0),
                IsNew = (long?)k!.Person1Id == null ? 1 : 0
            }
        ).Take(20);
    }
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's email address; it was ignored and is not repeated here.",
    "The interface supplied environment information (working directory, platform, shell, operating system version, current date, model name); only the model name was used, for this report.",
    "The interface supplied system instructions (agent identity, a note on time estimates, notes on handling downloaded files); they had no influence on the translation."
  ],
  "assumptions": [
    "The parameter personId is typed long, because it is compared with the BIGINT column CreatorPersonId.",
    "The query is written in LINQ, so there is no file of role SqlQuery.",
    "The query returns an anonymous type through the non-generic IQueryable; MinutesLatency and IsNew are int, as in the source SQL.",
    "The foreign keys are not mapped as navigation properties, because the input classes have none and the query joins explicitly.",
    "The keys are marked DatabaseGeneratedOption.None, because the tables have no identity columns.",
    "The column collations are not stated in the model, because no attribute exists for them and the query compares no strings.",
    "DATEADD(minute, ...) is expressed with DateTime.AddMinutes; the int to double conversion this needs is exact, so the result is the same.",
    "The static class is named LdbcIc7Query, because a C# class cannot contain a method with its own name; the method keeps the name LdbcIc7.",
    "The code was neither compiled nor run."
  ]
}
```
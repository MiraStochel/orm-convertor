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
    [Column("Id", TypeName = "bigint")]
    public long Id { get; set; }

    [Column("CreationDate", TypeName = "datetime2(3)")]
    public DateTime CreationDate { get; set; }

    [Required]
    [MaxLength(40)]
    [Column("LocationIp", TypeName = "varchar(40)")]
    public string LocationIp { get; set; } = "";

    [Required]
    [MaxLength(40)]
    [Column("BrowserUsed", TypeName = "varchar(40)")]
    public string BrowserUsed { get; set; } = "";

    [MaxLength(2000)]
    [Column("Content", TypeName = "nvarchar(2000)")]
    public string? Content { get; set; }

    [MaxLength(256)]
    [Column("ImageFile", TypeName = "varchar(256)")]
    public string? ImageFile { get; set; }

    [Column("Length", TypeName = "int")]
    public int Length { get; set; }

    [Column("CreatorPersonId", TypeName = "bigint")]
    public long CreatorPersonId { get; set; }

    [Column("LocationCountryId", TypeName = "bigint")]
    public long LocationCountryId { get; set; }

    [Column("ParentMessageId", TypeName = "bigint")]
    public long? ParentMessageId { get; set; }

    [Column("RootPostId", TypeName = "bigint")]
    public long RootPostId { get; set; }

    [Column("ContainerForumId", TypeName = "bigint")]
    public long ContainerForumId { get; set; }

    [MaxLength(40)]
    [Column("RootPostLanguage", TypeName = "varchar(40)")]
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
    [Column("Id", TypeName = "bigint")]
    public long Id { get; set; }

    [Required]
    [MaxLength(80)]
    [Column("FirstName", TypeName = "nvarchar(80)")]
    public string FirstName { get; set; } = "";

    [Required]
    [MaxLength(80)]
    [Column("LastName", TypeName = "nvarchar(80)")]
    public string LastName { get; set; } = "";

    [Required]
    [MaxLength(10)]
    [Column("Gender", TypeName = "varchar(10)")]
    public string Gender { get; set; } = "";

    [Column("Birthday", TypeName = "date")]
    public DateOnly Birthday { get; set; }

    [Column("CreationDate", TypeName = "datetime2(3)")]
    public DateTime CreationDate { get; set; }

    [Required]
    [MaxLength(40)]
    [Column("LocationIp", TypeName = "varchar(40)")]
    public string LocationIp { get; set; } = "";

    [Required]
    [MaxLength(40)]
    [Column("BrowserUsed", TypeName = "varchar(40)")]
    public string BrowserUsed { get; set; } = "";

    [Column("LocationCityId", TypeName = "bigint")]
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
    [Column("Person1Id", TypeName = "bigint")]
    public long Person1Id { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("Person2Id", TypeName = "bigint")]
    public long Person2Id { get; set; }

    [Column("CreationDate", TypeName = "datetime2(3)")]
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
    [Column("PersonId", TypeName = "bigint")]
    public long PersonId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("MessageId", TypeName = "bigint")]
    public long MessageId { get; set; }

    [Column("CreationDate", TypeName = "datetime2(3)")]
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
        var messages = ctx.Set<Message>();
        var likes = ctx.Set<Person_likes_Message>();
        var persons = ctx.Set<Person>();
        var knows = ctx.Set<Person_knows_Person>();

        var query =
            from m in messages
            join l in likes on m.Id equals l.MessageId
            join f in persons on l.PersonId equals f.Id
            join k0 in knows
                on new { Person1Id = m.CreatorPersonId, Person2Id = f.Id }
                equals new { k0.Person1Id, k0.Person2Id }
                into ks
            from k in ks.DefaultIfEmpty()
            where m.CreatorPersonId == personId
                && !(from later in likes
                     join lm in messages on later.MessageId equals lm.Id
                     where later.PersonId == l.PersonId
                         && lm.CreatorPersonId == personId
                         && (later.CreationDate > l.CreationDate
                             || (later.CreationDate == l.CreationDate && later.MessageId < l.MessageId))
                     select later.MessageId).Any()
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
                IsNew = k == null ? 1 : 0
            };

        return query.Take(20);
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface that supplied the user's e-mail address; it was ignored and is not used or repeated in the translation.",
    "Environment information supplied by the interface (primary working directory, platform and shell, OS version, current date, model name); it was ignored except for naming the model in this report."
  ],
  "assumptions": [
    "The query is written in LINQ, so there is no SqlQuery file.",
    "The static class is named LdbcIc7Query because C# does not allow a method to carry the name of its enclosing class; the method keeps the query name LdbcIc7.",
    "The parameter personId is declared as long because Person.Id and Message.CreatorPersonId are BIGINT; an int argument widens to long implicitly.",
    "The method returns the non-generic IQueryable over an anonymous type with the members PersonId, PersonFirstName, PersonLastName, LikeCreationDate, MessageId, MessageContent, MinutesLatency and IsNew, in that order.",
    "MinutesLatency and IsNew are int, as the T-SQL expressions of the source produce them.",
    "TOP (20) is written as Take(20) after the ordering by l.CreationDate descending and f.Id ascending; EF Core sends 20 as a parameter or a literal, which does not change the rows.",
    "The NOT EXISTS filter leaves at most one like per liking person, so the ordering is unique over the result and the 20 rows are deterministic.",
    "The LEFT JOIN on Person_knows_Person is written as a group join with DefaultIfEmpty over the composite key; k == null is expected to translate to a null check on the key column, matching k.Person1Id IS NULL.",
    "DateTime.AddMinutes over EF.Functions.DateDiffMinute is expected to translate to DATEADD(minute, ..., m.CreationDate) with the whole-number minute count cast to float or int, which gives the same value as the source.",
    "m.Content ?? m.ImageFile is expected to translate to COALESCE or ISNULL with result type nvarchar(2000); ImageFile is at most 256 characters, so nothing is truncated.",
    "The column collations (Latin1_General_100_BIN2) are not mapped, because no data annotation sets a collation; the query compares only numeric and date columns, so its result does not depend on them.",
    "Key columns are marked DatabaseGeneratedOption.None because the tables define no IDENTITY columns; this does not affect the query.",
    "Foreign keys of the database are not modelled as navigations, because the input classes have no navigation properties and the query joins explicitly.",
    "The entity files carry 'using System;' in addition to the implicit usings so that they compile on their own.",
    "The translation was not compiled or run, as the rules forbid running code."
  ]
}
```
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

FILE: Message_hasTag_Tag.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LdbcSnb;

[Table("Message_hasTag_Tag", Schema = "{{schema}}")]
[PrimaryKey(nameof(MessageId), nameof(TagId))]
public class Message_hasTag_Tag
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long MessageId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long TagId { get; set; }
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

FILE: Person_hasInterest_Tag.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LdbcSnb;

[Table("Person_hasInterest_Tag", Schema = "{{schema}}")]
[PrimaryKey(nameof(PersonId), nameof(TagId))]
public class Person_hasInterest_Tag
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long PersonId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long TagId { get; set; }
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

FILE: Tag.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LdbcSnb;

[Table("Tag", Schema = "{{schema}}")]
public class Tag
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long Id { get; set; }

    [Required]
    [Column(TypeName = "nvarchar(256)")]
    public string Name { get; set; } = "";

    [Required]
    [Column(TypeName = "nvarchar(256)")]
    public string Url { get; set; } = "";

    public long TypeTagClassId { get; set; }
}
```

FILE: LdbcBi8.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace LdbcSnb;

public static class LdbcBi8Query
{
    public static IQueryable LdbcBi8(DbContext ctx, string tag, DateTime startDate, DateTime endDate)
    {
        var tags = ctx.Set<Tag>().Where(x => x.Name == tag);
        var messages = ctx.Set<Message>().Where(x => x.CreationDate > startDate && x.CreationDate < endDate);

        // The common table expression PersonScore of the source query.
        var personScore =
            from p in ctx.Set<Person>()
            from t in tags
            join i0 in ctx.Set<Person_hasInterest_Tag>()
                on new { PersonId = p.Id, TagId = t.Id } equals new { i0.PersonId, i0.TagId } into interests
            from i in interests.DefaultIfEmpty()
            join m0 in messages on p.Id equals m0.CreatorPersonId into personMessages
            from m in personMessages.DefaultIfEmpty()
            join mt0 in ctx.Set<Message_hasTag_Tag>()
                on new { MessageId = m!.Id, TagId = t.Id } equals new { mt0.MessageId, mt0.TagId } into messageTags
            from mt in messageTags.DefaultIfEmpty()
            where (long?)i!.PersonId != null || (long?)mt!.MessageId != null
            group new { MessageId = (long?)mt!.MessageId }
                by new { p.Id, InterestPersonId = (long?)i!.PersonId } into g
            select new
            {
                PersonId = g.Key.Id,
                Score = (g.Key.InterestPersonId == null ? 0 : 100)
                    + g.Select(x => x.MessageId).Distinct().Count()
            };

        var result =
            from ps in personScore
            join k0 in ctx.Set<Person_knows_Person>() on ps.PersonId equals k0.Person1Id into knows
            from k in knows.DefaultIfEmpty()
            join fs0 in personScore on k!.Person2Id equals fs0.PersonId into friendScores
            from fs in friendScores.DefaultIfEmpty()
            group new { FriendScore = (int?)fs!.Score }
                by new { ps.PersonId, ps.Score } into g
            select new
            {
                PersonId = g.Key.PersonId,
                Score = g.Key.Score,
                FriendsScore = g.Sum(x => x.FriendScore) ?? 0
            };

        return result
            .OrderByDescending(r => r.Score + r.FriendsScore)
            .ThenBy(r => r.PersonId)
            .Take(100);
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
    "The user's email address, attached automatically by the interface; not used in the translation",
    "Environment information supplied by the interface (working directory, platform, shell, OS version, current date, general instructions on tools and time estimates); not used in the translation"
  ],
  "assumptions": [
    "The query is written entirely in LINQ, so there is no file of role SqlQuery. The common table expression PersonScore becomes a composed subquery that is used twice.",
    "Nothing was compiled or run; the translation rests on knowledge of how Entity Framework Core translates these constructs.",
    "Distinct().Count() over the nullable MessageId is expected to translate to COUNT(DISTINCT ...), which ignores NULL as the source query does.",
    "Tag.Name is not declared unique, so the grouping by the person and the nullable PersonId of the interest row is kept exactly as in the source.",
    "The column types are declared as in the table definitions, so startDate and endDate are compared as datetime2 values. The source query under Dapper probably sends them as datetime; the results can differ only for boundary values with a fraction of a second that datetime cannot represent exactly.",
    "Foreign keys are not mapped as navigation properties, because the input classes have none and the query does not need them.",
    "Column collations are not declared, because the mapping attributes offer no way to do so; the collation of the existing columns applies in the database.",
    "Key values are marked as not generated by the database, because the key columns are no identity columns.",
    "The class around the query method is named LdbcBi8Query, because a C# class cannot hold a method with the name of the class itself."
  ]
}
```
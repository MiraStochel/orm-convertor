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
    [Column("MessageId", TypeName = "bigint")]
    public long MessageId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("TagId", TypeName = "bigint")]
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
    [Column("PersonId", TypeName = "bigint")]
    public long PersonId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("TagId", TypeName = "bigint")]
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
    [Column("Person1Id", TypeName = "bigint")]
    public long Person1Id { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("Person2Id", TypeName = "bigint")]
    public long Person2Id { get; set; }

    [Column("CreationDate", TypeName = "datetime2(3)")]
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
    [Column("Id", TypeName = "bigint")]
    public long Id { get; set; }

    [Required]
    [MaxLength(256)]
    [Column("Name", TypeName = "nvarchar(256)")]
    public string Name { get; set; } = "";

    [Required]
    [MaxLength(256)]
    [Column("Url", TypeName = "nvarchar(256)")]
    public string Url { get; set; } = "";

    [Column("TypeTagClassId", TypeName = "bigint")]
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
        // JOIN Tag AS t ON t.Name = @tag (no correlation with Person: a cross join with the filtered tags)
        var tags = ctx.Set<Tag>().Where(x => x.Name == tag);

        // The date conditions of the LEFT JOIN on Message, applied to the joined side
        var messages = ctx.Set<Message>().Where(x => x.CreationDate > startDate && x.CreationDate < endDate);

        // CTE PersonScore
        var personScore =
            from p in ctx.Set<Person>()
            from t in tags
            join i0 in ctx.Set<Person_hasInterest_Tag>()
                on new { PersonId = p.Id, TagId = t.Id } equals new { i0.PersonId, i0.TagId } into interests
            from i in interests.DefaultIfEmpty()
            join m0 in messages
                on p.Id equals m0.CreatorPersonId into personMessages
            from m in personMessages.DefaultIfEmpty()
            join mt0 in ctx.Set<Message_hasTag_Tag>()
                on new { MessageId = m!.Id, TagId = t.Id } equals new { mt0.MessageId, mt0.TagId } into messageTags
            from mt in messageTags.DefaultIfEmpty()
            where (long?)i!.PersonId != null || (long?)mt!.MessageId != null
            group new { MessageId = (long?)mt!.MessageId }
                by new { PersonId = p.Id, InterestPersonId = (long?)i!.PersonId } into g
            select new
            {
                PersonId = g.Key.PersonId,
                Score = (g.Key.InterestPersonId == null ? 0 : 100)
                    + g.Where(x => x.MessageId != null).Select(x => x.MessageId).Distinct().Count()
            };

        // Main query: PersonScore AS ps LEFT JOIN Person_knows_Person AS k LEFT JOIN PersonScore AS fs
        var query =
            (from ps in personScore
             join k0 in ctx.Set<Person_knows_Person>()
                 on ps.PersonId equals k0.Person1Id into knows
             from k in knows.DefaultIfEmpty()
             join fs0 in personScore
                 on k!.Person2Id equals fs0.PersonId into friendScores
             from fs in friendScores.DefaultIfEmpty()
             group new { Score = (int?)fs!.Score }
                 by new { ps.PersonId, ps.Score } into g
             select new
             {
                 PersonId = g.Key.PersonId,
                 Score = g.Key.Score,
                 FriendsScore = g.Sum(x => x.Score) ?? 0
             })
            .OrderByDescending(r => r.Score + r.FriendsScore)
            .ThenBy(r => r.PersonId)
            .Take(100);

        return query;
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system prompt from the interface describing the local environment (working directory, platform, shell, OS version, current date) and the model identity; only the model identity was used, to fill the 'model' field of this report.",
    "An automatically attached system reminder containing the user's e-mail address; ignored and not used."
  ],
  "assumptions": [
    "The translation was not compiled or run (no tools used); it relies on EF Core 10 translating the LINQ shape as described below.",
    "The query is written in LINQ, so there is no SqlQuery file. The method is LdbcSnb.LdbcBi8Query.LdbcBi8(DbContext ctx, string tag, DateTime startDate, DateTime endDate); the class has a different name because a C# member cannot carry the name of its enclosing type.",
    "The method returns a non-generic IQueryable whose elements are of an anonymous type with the members PersonId (long), Score (int) and FriendsScore (int), matching the SQL types bigint, int and int.",
    "The CTE PersonScore is a LINQ subquery used twice; EF Core is expected to inline it twice as a derived table instead of emitting a CTE, which returns the same rows.",
    "The date conditions in the ON clause of the LEFT JOIN on Message are a filter on the joined Message set (a left join to a filtered subquery), which is equivalent.",
    "COUNT(DISTINCT mt.MessageId) is written as a non-null filter followed by Select/Distinct/Count inside the grouping, so NULLs are not counted, as in T-SQL.",
    "The grouping keys (p.Id, i.PersonId) and (ps.PersonId, ps.Score) are kept exactly, so the result matches the source even if several tags share the same name.",
    "The ordering (Score + FriendsScore descending, PersonId ascending) and TOP (100) are kept as OrderByDescending/ThenBy/Take(100), because they decide which rows are returned.",
    "Dapper sends DateTime parameters as datetime by default, while EF Core sends them as datetime2(3) to match the mapped column. The startDate and endDate values are assumed to be representable identically in both types (for example whole seconds), so both comparisons give the same result.",
    "The tag argument is assumed to be non-null. The comparison with Tag.Name uses the BIN2 collation of the existing column, as in the source, because the parameter has no collation of its own.",
    "Column collations cannot be expressed with mapping attributes and are not needed, because the tables already exist; column types and lengths are given through [Column(TypeName = ...)] and [MaxLength].",
    "All key columns are marked DatabaseGeneratedOption.None because the tables have no identity columns. No navigation properties were added, so EF Core conventions create no relationships and the class and property names stay as in the input.",
    "The explicit 'using System;' directives duplicate the caller's implicit usings on purpose, so each file is self-contained; this produces no error."
  ]
}
```
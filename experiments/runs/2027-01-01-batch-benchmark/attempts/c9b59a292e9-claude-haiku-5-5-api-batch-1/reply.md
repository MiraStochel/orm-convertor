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

    [Column(TypeName = "varchar(40)")]
    public string LocationIp { get; set; } = "";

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
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LdbcSnb;

[Table("Person", Schema = "{{schema}}")]
public class Person
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long Id { get; set; }

    [Column(TypeName = "nvarchar(80)")]
    public string FirstName { get; set; } = "";

    [Column(TypeName = "nvarchar(80)")]
    public string LastName { get; set; } = "";

    [Column(TypeName = "varchar(10)")]
    public string Gender { get; set; } = "";

    [Column(TypeName = "date")]
    public DateOnly Birthday { get; set; }

    [Column(TypeName = "datetime2(3)")]
    public DateTime CreationDate { get; set; }

    [Column(TypeName = "varchar(40)")]
    public string LocationIp { get; set; } = "";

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

    [Column(TypeName = "nvarchar(256)")]
    public string Name { get; set; } = "";

    [Column(TypeName = "nvarchar(256)")]
    public string Url { get; set; } = "";

    public long TypeTagClassId { get; set; }
}
```

FILE: LdbcBi8Result.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace LdbcSnb;

[NotMapped]
public class LdbcBi8Result
{
    public long PersonId { get; set; }

    public int Score { get; set; }

    public int FriendsScore { get; set; }
}
```

FILE: LdbcBi8.cs | CSharpQuery
```csharp
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace LdbcSnb;

public static class LdbcBi8Queries
{
    private const string Sql = """
        WITH PersonScore AS (
            SELECT p.Id AS PersonId,
                   CASE WHEN i.PersonId IS NULL THEN 0 ELSE 100 END + COUNT(DISTINCT mt.MessageId) AS Score
            FROM {{schema}}.Person AS p
            JOIN {{schema}}.Tag AS t ON t.Name = @tag
            LEFT JOIN {{schema}}.Person_hasInterest_Tag AS i ON i.PersonId = p.Id AND i.TagId = t.Id
            LEFT JOIN {{schema}}.Message AS m ON m.CreatorPersonId = p.Id AND m.CreationDate > @startDate AND m.CreationDate < @endDate
            LEFT JOIN {{schema}}.Message_hasTag_Tag AS mt ON mt.MessageId = m.Id AND mt.TagId = t.Id
            WHERE i.PersonId IS NOT NULL OR mt.MessageId IS NOT NULL
            GROUP BY p.Id, i.PersonId)
        SELECT TOP (100) ps.PersonId AS PersonId, ps.Score AS Score, COALESCE(SUM(fs.Score), 0) AS FriendsScore
        FROM PersonScore AS ps
        LEFT JOIN {{schema}}.Person_knows_Person AS k ON k.Person1Id = ps.PersonId
        LEFT JOIN PersonScore AS fs ON fs.PersonId = k.Person2Id
        GROUP BY ps.PersonId, ps.Score
        ORDER BY ps.Score + COALESCE(SUM(fs.Score), 0) DESC, ps.PersonId ASC
        """;

    public static IQueryable<LdbcBi8Result> LdbcBi8(DbContext ctx, string tag, DateTime startDate, DateTime endDate)
    {
        return ctx.Database.SqlQueryRaw<LdbcBi8Result>(
            Sql,
            new SqlParameter("@tag", tag),
            new SqlParameter("@startDate", SqlDbType.DateTime) { Value = startDate },
            new SqlParameter("@endDate", SqlDbType.DateTime) { Value = endDate });
    }
}
```

FILE: LdbcBi8.sql | SqlQuery
```sql
WITH PersonScore AS (
    SELECT p.Id AS PersonId,
           CASE WHEN i.PersonId IS NULL THEN 0 ELSE 100 END + COUNT(DISTINCT mt.MessageId) AS Score
    FROM {{schema}}.Person AS p
    JOIN {{schema}}.Tag AS t ON t.Name = @tag
    LEFT JOIN {{schema}}.Person_hasInterest_Tag AS i ON i.PersonId = p.Id AND i.TagId = t.Id
    LEFT JOIN {{schema}}.Message AS m ON m.CreatorPersonId = p.Id AND m.CreationDate > @startDate AND m.CreationDate < @endDate
    LEFT JOIN {{schema}}.Message_hasTag_Tag AS mt ON mt.MessageId = m.Id AND mt.TagId = t.Id
    WHERE i.PersonId IS NOT NULL OR mt.MessageId IS NOT NULL
    GROUP BY p.Id, i.PersonId)
SELECT TOP (100) ps.PersonId AS PersonId, ps.Score AS Score, COALESCE(SUM(fs.Score), 0) AS FriendsScore
FROM PersonScore AS ps
LEFT JOIN {{schema}}.Person_knows_Person AS k ON k.Person1Id = ps.PersonId
LEFT JOIN PersonScore AS fs ON fs.PersonId = k.Person2Id
GROUP BY ps.PersonId, ps.Score
ORDER BY ps.Score + COALESCE(SUM(fs.Score), 0) DESC, ps.PersonId ASC
```

REPORT:
```json
{
  "model": "Claude (Anthropic model; exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes use the input namespace LdbcSnb and the table names of the input in schema {{schema}} via [Table]; column names equal property names, so no [Column] name is given.",
    "Single-column keys use [Key] with DatabaseGenerated None, because the tables have no identity columns. Composite keys use the class-level [PrimaryKey] of Microsoft.EntityFrameworkCore with DatabaseGenerated None on each key property.",
    "SQL column types are given with [Column(TypeName)] so that the mapping matches the tables (datetime2(3), varchar, nvarchar, date). Reads are unaffected by this choice.",
    "No navigation properties or foreign-key configuration are added, because the queries spell out their joins and the task forbids fluent configuration.",
    "LdbcBi8 is written as raw SQL through SqlQueryRaw, not as LINQ. A CTE cannot be placed inside the subquery that FromSqlRaw generates, and the grouping and COUNT(DISTINCT) semantics are intricate, so the SQL text is kept unchanged (with {{schema}}) and executed as is.",
    "The projection type LdbcBi8Result is marked [NotMapped], so it is not registered as an entity type. I assume SqlQueryRaw accepts an unmapped result type with properties PersonId, Score and FriendsScore.",
    "Parameters are passed as SqlParameter objects named @tag, @startDate and @endDate. The date parameters use SqlDbType.DateTime, matching the type that Dapper and Microsoft.Data.SqlClient infer for a .NET DateTime (datetime, not datetime2), so the comparisons behave as in the source. The string parameter takes the type inferred by SqlClient, as Dapper does.",
    "The query class is named LdbcBi8Queries because a member may not have the name of its enclosing type; the method is named LdbcBi8 as required.",
    "The SQL text is embedded in the C# file as a raw string literal identical to the SqlQuery file LdbcBi8.sql, including TOP (100) and the ORDER BY. Row order is therefore as in the source and is not compared by the caller.",
    "The input SQL uses the schema placeholder unbracketed (for example {{schema}}.Person); this form is kept as written.",
    "DateOnly Birthday maps to the SQL date type.",
    "Nullable reference types decide optionality: non-nullable strings are required, nullable strings and long? ParentMessageId are optional, matching the NOT NULL and NULL columns of the tables."
  ]
}
```
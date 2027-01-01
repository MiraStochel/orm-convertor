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

    [MaxLength(2000)]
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
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace LdbcSnb;

[Table("Message_hasTag_Tag", Schema = "{{schema}}")]
[PrimaryKey(nameof(MessageId), nameof(TagId))]
public class Message_hasTag_Tag
{
    public long MessageId { get; set; }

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

    [MaxLength(80)]
    public string FirstName { get; set; } = "";

    [MaxLength(80)]
    public string LastName { get; set; } = "";

    [Column(TypeName = "varchar(10)")]
    public string Gender { get; set; } = "";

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
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace LdbcSnb;

[Table("Person_hasInterest_Tag", Schema = "{{schema}}")]
[PrimaryKey(nameof(PersonId), nameof(TagId))]
public class Person_hasInterest_Tag
{
    public long PersonId { get; set; }

    public long TagId { get; set; }
}
```

FILE: Person_knows_Person.cs | CSharpEntity
```csharp
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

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

    [MaxLength(256)]
    public string Name { get; set; } = "";

    [MaxLength(256)]
    public string Url { get; set; } = "";

    public long TypeTagClassId { get; set; }
}
```

FILE: LdbcBi8Row.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace LdbcSnb;

[NotMapped]
public class LdbcBi8Row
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

public static class LdbcBi8Query
{
    private const string Sql = @"SELECT TOP (100) ps.PersonId AS PersonId, ps.Score AS Score, COALESCE(SUM(fs.Score), 0) AS FriendsScore
FROM (
    SELECT p.Id AS PersonId,
           CASE WHEN i.PersonId IS NULL THEN 0 ELSE 100 END + COUNT(DISTINCT mt.MessageId) AS Score
    FROM {{schema}}.Person AS p
    JOIN {{schema}}.Tag AS t ON t.Name = @tag
    LEFT JOIN {{schema}}.Person_hasInterest_Tag AS i ON i.PersonId = p.Id AND i.TagId = t.Id
    LEFT JOIN {{schema}}.Message AS m ON m.CreatorPersonId = p.Id AND m.CreationDate > @startDate AND m.CreationDate < @endDate
    LEFT JOIN {{schema}}.Message_hasTag_Tag AS mt ON mt.MessageId = m.Id AND mt.TagId = t.Id
    WHERE i.PersonId IS NOT NULL OR mt.MessageId IS NOT NULL
    GROUP BY p.Id, i.PersonId) AS ps
LEFT JOIN {{schema}}.Person_knows_Person AS k ON k.Person1Id = ps.PersonId
LEFT JOIN (
    SELECT p.Id AS PersonId,
           CASE WHEN i.PersonId IS NULL THEN 0 ELSE 100 END + COUNT(DISTINCT mt.MessageId) AS Score
    FROM {{schema}}.Person AS p
    JOIN {{schema}}.Tag AS t ON t.Name = @tag
    LEFT JOIN {{schema}}.Person_hasInterest_Tag AS i ON i.PersonId = p.Id AND i.TagId = t.Id
    LEFT JOIN {{schema}}.Message AS m ON m.CreatorPersonId = p.Id AND m.CreationDate > @startDate AND m.CreationDate < @endDate
    LEFT JOIN {{schema}}.Message_hasTag_Tag AS mt ON mt.MessageId = m.Id AND mt.TagId = t.Id
    WHERE i.PersonId IS NOT NULL OR mt.MessageId IS NOT NULL
    GROUP BY p.Id, i.PersonId) AS fs ON fs.PersonId = k.Person2Id
GROUP BY ps.PersonId, ps.Score
ORDER BY ps.Score + COALESCE(SUM(fs.Score), 0) DESC, ps.PersonId ASC";

    public static IQueryable LdbcBi8(DbContext ctx, string tag, DateTime startDate, DateTime endDate)
    {
        return ctx.Database.SqlQueryRaw<LdbcBi8Row>(
            Sql,
            new SqlParameter("@tag", tag),
            new SqlParameter("@startDate", SqlDbType.DateTime) { Value = startDate },
            new SqlParameter("@endDate", SqlDbType.DateTime) { Value = endDate });
    }
}
```

FILE: LdbcBi8.sql | SqlQuery
```sql
SELECT TOP (100) ps.PersonId AS PersonId, ps.Score AS Score, COALESCE(SUM(fs.Score), 0) AS FriendsScore
FROM (
    SELECT p.Id AS PersonId,
           CASE WHEN i.PersonId IS NULL THEN 0 ELSE 100 END + COUNT(DISTINCT mt.MessageId) AS Score
    FROM {{schema}}.Person AS p
    JOIN {{schema}}.Tag AS t ON t.Name = @tag
    LEFT JOIN {{schema}}.Person_hasInterest_Tag AS i ON i.PersonId = p.Id AND i.TagId = t.Id
    LEFT JOIN {{schema}}.Message AS m ON m.CreatorPersonId = p.Id AND m.CreationDate > @startDate AND m.CreationDate < @endDate
    LEFT JOIN {{schema}}.Message_hasTag_Tag AS mt ON mt.MessageId = m.Id AND mt.TagId = t.Id
    WHERE i.PersonId IS NOT NULL OR mt.MessageId IS NOT NULL
    GROUP BY p.Id, i.PersonId) AS ps
LEFT JOIN {{schema}}.Person_knows_Person AS k ON k.Person1Id = ps.PersonId
LEFT JOIN (
    SELECT p.Id AS PersonId,
           CASE WHEN i.PersonId IS NULL THEN 0 ELSE 100 END + COUNT(DISTINCT mt.MessageId) AS Score
    FROM {{schema}}.Person AS p
    JOIN {{schema}}.Tag AS t ON t.Name = @tag
    LEFT JOIN {{schema}}.Person_hasInterest_Tag AS i ON i.PersonId = p.Id AND i.TagId = t.Id
    LEFT JOIN {{schema}}.Message AS m ON m.CreatorPersonId = p.Id AND m.CreationDate > @startDate AND m.CreationDate < @endDate
    LEFT JOIN {{schema}}.Message_hasTag_Tag AS mt ON mt.MessageId = m.Id AND mt.TagId = t.Id
    WHERE i.PersonId IS NOT NULL OR mt.MessageId IS NOT NULL
    GROUP BY p.Id, i.PersonId) AS fs ON fs.PersonId = k.Person2Id
GROUP BY ps.PersonId, ps.Score
ORDER BY ps.Score + COALESCE(SUM(fs.Score), 0) DESC, ps.PersonId ASC
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The tables are mapped with [Table] in the schema {{schema}}; no navigation properties and no foreign-key configuration are added, since the queries do not need them.",
    "Keys use [Key] with [DatabaseGenerated(DatabaseGeneratedOption.None)] for single keys and [PrimaryKey] for composite keys, so EF Core does not treat the keys as identity columns.",
    "Column types follow the DDL: DATETIME2(3) as datetime2(3), VARCHAR(n) as varchar(n) via TypeName, NVARCHAR(n) as nvarchar(n) via MaxLength; DATE maps to DateOnly as date by default. Collations are not set by EF Core; the database column collations apply.",
    "Non-nullable reference properties are required by the nullable-reference-type convention; nullable ones are NULL-able columns.",
    "LdbcBi8 is written as raw SQL (SqlQueryRaw) rather than LINQ, because the source combines a CTE used twice, COUNT(DISTINCT), LEFT JOINs with NULL-sensitive filters, TOP 100 and ordering by an aggregate expression.",
    "The CTE PersonScore is rewritten as two identical derived tables (ps and fs) in the same single SELECT. The result is the same, and it avoids a WITH clause inside the subquery that EF Core wraps around raw SQL. The .sql file and the string constant in LdbcBi8.cs contain this same text.",
    "The row type LdbcBi8Row is a [NotMapped] class in its own entity file, so the caller does not register it as an entity type; it is used as the result type of SqlQueryRaw, which EF Core 8 and later accept for types outside the model.",
    "The query class is named LdbcBi8Query because a member cannot have the same name as its enclosing type; the method keeps the name LdbcBi8.",
    "The method returns the non-generic IQueryable, as the projection rule allows; the caller reads the fields PersonId, Score and FriendsScore by name.",
    "The parameters @tag, @startDate and @endDate are passed as SqlParameter objects. The dates are sent as SqlDbType.DateTime, because Dapper maps DateTime parameters to DbType.DateTime (datetime), and the source comparisons therefore use that type.",
    "The tag parameter is sent as nvarchar, which matches the source; the comparison to Tag.Name uses that column's BIN2 collation.",
    "The caller passes date values that behave the same under datetime and datetime2(3) comparisons, as in the source."
  ]
}
```
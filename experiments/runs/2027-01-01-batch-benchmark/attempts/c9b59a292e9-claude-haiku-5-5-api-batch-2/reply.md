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

    [MaxLength(40)]
    [Column(TypeName = "varchar(40)")]
    public string LocationIp { get; set; } = "";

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

FILE: Message_hasTag_Tag.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LdbcSnb;

[Table("Message_hasTag_Tag", Schema = "{{schema}}")]
[PrimaryKey("MessageId", "TagId")]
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
    [Column(TypeName = "nvarchar(80)")]
    public string FirstName { get; set; } = "";

    [MaxLength(80)]
    [Column(TypeName = "nvarchar(80)")]
    public string LastName { get; set; } = "";

    [MaxLength(10)]
    [Column(TypeName = "varchar(10)")]
    public string Gender { get; set; } = "";

    [Column(TypeName = "date")]
    public DateOnly Birthday { get; set; }

    [Column(TypeName = "datetime2(3)")]
    public DateTime CreationDate { get; set; }

    [MaxLength(40)]
    [Column(TypeName = "varchar(40)")]
    public string LocationIp { get; set; } = "";

    [MaxLength(40)]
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
[PrimaryKey("PersonId", "TagId")]
public class Person_hasInterest_Tag
{
    public long PersonId { get; set; }

    public long TagId { get; set; }
}
```

FILE: Person_knows_Person.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LdbcSnb;

[Table("Person_knows_Person", Schema = "{{schema}}")]
[PrimaryKey("Person1Id", "Person2Id")]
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
    [Column(TypeName = "nvarchar(256)")]
    public string Name { get; set; } = "";

    [MaxLength(256)]
    [Column(TypeName = "nvarchar(256)")]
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
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace LdbcSnb;

public static class LdbcBi8Query
{
    private const string Sql = """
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
        """;

    public static IQueryable LdbcBi8(DbContext ctx, string tag, DateTime startDate, DateTime endDate)
    {
        return ctx.Database.SqlQueryRaw<LdbcBi8Row>(
            Sql,
            new SqlParameter("@tag", tag),
            new SqlParameter("@startDate", startDate),
            new SqlParameter("@endDate", endDate));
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
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity namespace is LdbcSnb, the namespace of the input files.",
    "Entity classes carry scalar properties only, no navigation properties, since the query does not need them and the caller adds no configuration.",
    "Composite keys use the class-level [PrimaryKey] attribute with string property names, which avoids nameof resolution issues in class-level attributes.",
    "Column types are set with [Column(TypeName)] matching the SQL Server types of the tables (datetime2(3), varchar, nvarchar, date); key columns use DatabaseGeneratedOption.None because the tables have no identity.",
    "LdbcBi8 is translated as raw SQL executed through Database.SqlQueryRaw<LdbcBi8Row> with SqlParameter arguments named @tag, @startDate and @endDate, because the query is a CTE-based SQL statement with TOP and ORDER BY that a LINQ translation would not reproduce exactly.",
    "EF Core wraps raw SQL in a derived table, and SQL Server rejects a WITH clause inside a derived table; therefore the CTE PersonScore is inlined as two identical derived tables (ps and fs). This is a semantic no-op because the CTE is non-recursive and referenced only by name.",
    "The result type LdbcBi8Row is a public class marked [NotMapped], so the caller does not register it as an entity type; it has properties PersonId (long), Score (int) and FriendsScore (int), matching the SQL column types.",
    "The LdbcBi8 method returns the non-generic IQueryable as the form for a projection; elements are LdbcBi8Row objects.",
    "The query class is named LdbcBi8Query because a class named LdbcBi8 cannot hold a method named LdbcBi8.",
    "The SQL text is repeated as a raw string literal in LdbcBi8.cs; the {{schema}} placeholder inside that literal is replaced together with the other files.",
    "The Tag.Name comparison relies on the column's binary collation Latin1_General_100_BIN2 as in the source; no collation is set in the C# code.",
    "Composite-key entity files and the row class use no DataAnnotations beyond what they need, and every file carries its own using directives."
  ]
}
```
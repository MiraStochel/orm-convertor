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
FILE: Message_hasTag_Tag.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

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
FILE: Person_hasInterest_Tag.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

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
using System;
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
    [MaxLength(256)]
    [Column(TypeName = "nvarchar(256)")]
    public string Name { get; set; } = "";

    [Required]
    [MaxLength(256)]
    [Column(TypeName = "nvarchar(256)")]
    public string Url { get; set; } = "";

    public long TypeTagClassId { get; set; }
}
```
FILE: LdbcBi8.cs | CSharpQuery
```csharp
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace LdbcSnb;

public static class LdbcBi8Query
{
    public static IQueryable LdbcBi8(DbContext ctx, string tag, DateTime startDate, DateTime endDate)
    {
        const string sql = """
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

        return ctx.Database.SqlQueryRaw<Row>(
            sql,
            new SqlParameter("@tag", SqlDbType.NVarChar, 4000) { Value = tag },
            new SqlParameter("@startDate", SqlDbType.DateTime) { Value = startDate },
            new SqlParameter("@endDate", SqlDbType.DateTime) { Value = endDate });
    }

    public sealed class Row
    {
        public long PersonId { get; set; }

        public int Score { get; set; }

        public int FriendsScore { get; set; }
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
  "model": "OpenAI assistant (exact model name and version not exposed in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The literal text {{schema}} is written as the schema everywhere required and is expected to be replaced before compilation.",
    "The complex query is executed through EF Core SqlQueryRaw so that its CTE, grouping, DISTINCT count, TOP, and ordering retain the source T-SQL semantics exactly.",
    "The raw query result is materialized into a public nested projection class with PersonId, Score, and FriendsScore; the method returns it as IQueryable.",
    "SqlParameter uses NVarChar for tag and DateTime for the two date parameters to match Dapper's default parameter mappings.",
    "Foreign-key columns are mapped as scalar properties only; no navigations or relationships are added because the existing tables are queried directly and no schema is generated or validated.",
    "Column type names and lengths are taken from the supplied database definition; collation is left to the existing database columns.",
    "The supplied input query has no explicit parameter declarations, so startDate and endDate are treated as System.DateTime parameters."
  ]
}
```
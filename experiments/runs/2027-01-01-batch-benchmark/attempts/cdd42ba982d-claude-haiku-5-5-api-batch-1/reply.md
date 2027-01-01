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

FILE: LdbcIc7Row.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace LdbcSnb;

[NotMapped]
public class LdbcIc7Row
{
    public long PersonId { get; set; }

    public string PersonFirstName { get; set; } = "";

    public string PersonLastName { get; set; } = "";

    public DateTime LikeCreationDate { get; set; }

    public long MessageId { get; set; }

    public string? MessageContent { get; set; }

    public int MinutesLatency { get; set; }

    public int IsNew { get; set; }
}
```

FILE: LdbcIc7.cs | CSharpQuery
```csharp
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace LdbcSnb;

public static class LdbcIc7Queries
{
    public static IQueryable<LdbcIc7Row> LdbcIc7(DbContext ctx, long personId)
    {
        const string sql = """
            SELECT TOP (20) f.Id AS PersonId, f.FirstName AS PersonFirstName, f.LastName AS PersonLastName,
                   l.CreationDate AS LikeCreationDate, m.Id AS MessageId,
                   COALESCE(m.Content, m.ImageFile) AS MessageContent,
                   DATEDIFF(minute, m.CreationDate, l.CreationDate)
                       - CASE WHEN DATEADD(minute, DATEDIFF(minute, m.CreationDate, l.CreationDate), m.CreationDate) > l.CreationDate
                              THEN 1 ELSE 0 END AS MinutesLatency,
                   CASE WHEN k.Person1Id IS NULL THEN 1 ELSE 0 END AS IsNew
            FROM [{{schema}}].[Message] AS m
            JOIN [{{schema}}].[Person_likes_Message] AS l ON l.MessageId = m.Id
            JOIN [{{schema}}].[Person] AS f ON f.Id = l.PersonId
            LEFT JOIN [{{schema}}].[Person_knows_Person] AS k ON k.Person1Id = m.CreatorPersonId AND k.Person2Id = f.Id
            WHERE m.CreatorPersonId = @personId
              AND NOT EXISTS (
                  SELECT later.MessageId
                  FROM [{{schema}}].[Person_likes_Message] AS later
                  JOIN [{{schema}}].[Message] AS lm ON lm.Id = later.MessageId
                  WHERE later.PersonId = l.PersonId
                    AND lm.CreatorPersonId = @personId
                    AND (later.CreationDate > l.CreationDate
                         OR (later.CreationDate = l.CreationDate AND later.MessageId < l.MessageId)))
            ORDER BY l.CreationDate DESC, f.Id ASC
            """;

        return ctx.Database.SqlQueryRaw<LdbcIc7Row>(sql, new SqlParameter("@personId", personId));
    }
}
```

FILE: LdbcIc7.sql | SqlQuery
```sql
SELECT TOP (20) f.Id AS PersonId, f.FirstName AS PersonFirstName, f.LastName AS PersonLastName,
       l.CreationDate AS LikeCreationDate, m.Id AS MessageId,
       COALESCE(m.Content, m.ImageFile) AS MessageContent,
       DATEDIFF(minute, m.CreationDate, l.CreationDate)
           - CASE WHEN DATEADD(minute, DATEDIFF(minute, m.CreationDate, l.CreationDate), m.CreationDate) > l.CreationDate
                  THEN 1 ELSE 0 END AS MinutesLatency,
       CASE WHEN k.Person1Id IS NULL THEN 1 ELSE 0 END AS IsNew
FROM [{{schema}}].[Message] AS m
JOIN [{{schema}}].[Person_likes_Message] AS l ON l.MessageId = m.Id
JOIN [{{schema}}].[Person] AS f ON f.Id = l.PersonId
LEFT JOIN [{{schema}}].[Person_knows_Person] AS k ON k.Person1Id = m.CreatorPersonId AND k.Person2Id = f.Id
WHERE m.CreatorPersonId = @personId
  AND NOT EXISTS (
      SELECT later.MessageId
      FROM [{{schema}}].[Person_likes_Message] AS later
      JOIN [{{schema}}].[Message] AS lm ON lm.Id = later.MessageId
      WHERE later.PersonId = l.PersonId
        AND lm.CreatorPersonId = @personId
        AND (later.CreationDate > l.CreationDate
             OR (later.CreationDate = l.CreationDate AND later.MessageId < l.MessageId)))
ORDER BY l.CreationDate DESC, f.Id ASC
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace of the input, LdbcSnb, is used for all files, in file-scoped form.",
    "LdbcIc7 is written as raw SQL through Database.SqlQueryRaw, because the DATEADD(minute, ...) comparison in MinutesLatency has no direct LINQ translation. The SQL is in LdbcIc7.sql and is the same text as the constant in LdbcIc7.cs, with the parameter @personId passed as a SqlParameter.",
    "The query class is named LdbcIc7Queries, because a method cannot have the same name as its enclosing class.",
    "The result type LdbcIc7Row is in its own entity file and is marked [NotMapped], so the caller does not register it as an entity type. Its properties match the eight output column names in order.",
    "personId is typed as long, because the column it is compared with, CreatorPersonId, is BIGINT. An integer argument from the caller converts implicitly.",
    "The schema placeholder is written in square brackets in the SQL, as [{{schema}}].[Table], and in the [Table] attributes as Schema = \"{{schema}}\".",
    "Composite keys are declared with the [PrimaryKey] attribute on the class. Single keys use [Key] with DatabaseGenerated None, because the input has no identity on those columns.",
    "Column types are set with TypeName to match the SQL Server types in the input (datetime2(3), varchar, nvarchar, date). Collations are left to the database.",
    "No navigation properties are added, because the input has none and the query does not need them.",
    "The ordering is total: the NOT EXISTS condition leaves at most one row per liking person, and f.Id is unique per person, so TOP 20 selects the same rows regardless of tie handling.",
    "The translation has not been compiled or run; the correctness of the mapping is reasoned from the EF Core behaviour I know."
  ]
}
```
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

public static class LdbcIc7Query
{
    public static IQueryable<LdbcIc7Row> LdbcIc7(DbContext ctx, long personId)
    {
        return ctx.Database.SqlQueryRaw<LdbcIc7Row>("""
            SELECT TOP (20) f.Id AS PersonId, f.FirstName AS PersonFirstName, f.LastName AS PersonLastName,
                   l.CreationDate AS LikeCreationDate, m.Id AS MessageId,
                   COALESCE(m.Content, m.ImageFile) AS MessageContent,
                   DATEDIFF(minute, m.CreationDate, l.CreationDate)
                       - CASE WHEN DATEADD(minute, DATEDIFF(minute, m.CreationDate, l.CreationDate), m.CreationDate) > l.CreationDate
                              THEN 1 ELSE 0 END AS MinutesLatency,
                   CASE WHEN k.Person1Id IS NULL THEN 1 ELSE 0 END AS IsNew
            FROM {{schema}}.Message AS m
            JOIN {{schema}}.Person_likes_Message AS l ON l.MessageId = m.Id
            JOIN {{schema}}.Person AS f ON f.Id = l.PersonId
            LEFT JOIN {{schema}}.Person_knows_Person AS k ON k.Person1Id = m.CreatorPersonId AND k.Person2Id = f.Id
            WHERE m.CreatorPersonId = @personId
              AND NOT EXISTS (
                  SELECT later.MessageId
                  FROM {{schema}}.Person_likes_Message AS later
                  JOIN {{schema}}.Message AS lm ON lm.Id = later.MessageId
                  WHERE later.PersonId = l.PersonId
                    AND lm.CreatorPersonId = @personId
                    AND (later.CreationDate > l.CreationDate
                         OR (later.CreationDate = l.CreationDate AND later.MessageId < l.MessageId)))
            ORDER BY l.CreationDate DESC, f.Id ASC
            """, new SqlParameter("personId", personId));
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
FROM {{schema}}.Message AS m
JOIN {{schema}}.Person_likes_Message AS l ON l.MessageId = m.Id
JOIN {{schema}}.Person AS f ON f.Id = l.PersonId
LEFT JOIN {{schema}}.Person_knows_Person AS k ON k.Person1Id = m.CreatorPersonId AND k.Person2Id = f.Id
WHERE m.CreatorPersonId = @personId
  AND NOT EXISTS (
      SELECT later.MessageId
      FROM {{schema}}.Person_likes_Message AS later
      JOIN {{schema}}.Message AS lm ON lm.Id = later.MessageId
      WHERE later.PersonId = l.PersonId
        AND lm.CreatorPersonId = @personId
        AND (later.CreationDate > l.CreationDate
             OR (later.CreationDate = l.CreationDate AND later.MessageId < l.MessageId)))
ORDER BY l.CreationDate DESC, f.Id ASC
```

REPORT:
```json
{
  "model": "Claude (Anthropic), exact version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "LdbcIc7 is translated as raw SQL through DatabaseFacade.SqlQueryRaw<LdbcIc7Row> rather than LINQ. The query uses DATEDIFF/DATEADD arithmetic, a correlated NOT EXISTS with an OR of date comparisons, TOP with ORDER BY and COALESCE; the SQL text is kept verbatim so the returned rows are the same as the source query's rows. The same SQL is also supplied as LdbcIc7.sql.",
    "The SQL keeps the input's unbracketed {{schema}}.Table form; the placeholder is replaced before compilation.",
    "personId is a long parameter, matching the BIGINT columns it is compared with; it is passed as a SqlParameter named personId, matching @personId in the SQL.",
    "The result class LdbcIc7Row is marked [NotMapped] so the caller does not register it as an entity type; SqlQueryRaw is assumed to accept an unmapped result type in EF Core 10.",
    "Result column types follow the SQL: MinutesLatency and IsNew are int (DATEDIFF and CASE yield int), MessageContent is string? (nullable COALESCE result), LikeCreationDate is DateTime.",
    "Entity key columns of BIGINT type are marked DatabaseGenerated None so that EF Core does not treat them as identity columns; the tables already exist and are not altered.",
    "Composite keys use [PrimaryKey] with the property names in key order: (Person1Id, Person2Id) and (PersonId, MessageId).",
    "DATETIME2(3) columns are mapped with TypeName datetime2(3), DATE with date, and VARCHAR/NVARCHAR columns with their lengths and TypeName, so the model matches the schema; no collation is set on the entities.",
    "Foreign keys are not mapped as navigation properties, so no relationships are added to the model; the scalar foreign key columns are plain properties.",
    "Entity classes are in namespace LdbcSnb, the namespace of the input, and the query class is in the same namespace.",
    "Only the four table entities are registered as entity types; the row class is excluded by [NotMapped]."
  ]
}
```
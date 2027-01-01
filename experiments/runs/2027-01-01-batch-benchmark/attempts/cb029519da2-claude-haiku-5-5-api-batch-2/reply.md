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

FILE: LdbcIs4.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace LdbcSnb;

public static class LdbcIs4Query
{
    public static IQueryable LdbcIs4(DbContext ctx, long messageId)
    {
        return ctx.Set<Message>()
            .Where(m => m.Id == messageId)
            .Select(m => new
            {
                MessageCreationDate = m.CreationDate,
                MessageContent = m.Content ?? m.ImageFile
            });
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace LdbcSnb of the input is kept as a file-scoped namespace in both files.",
    "The schema placeholder {{schema}} is written as the schema in the [Table] annotation of Message.",
    "Message has a single-column primary key Id, declared with [Key] and DatabaseGenerated(None), because the table defines no identity column.",
    "Column types are fixed with TypeName (datetime2(3), varchar, nvarchar) and lengths with MaxLength so that the mapping matches the table definition. The column collation Latin1_General_100_BIN2 cannot be expressed through attributes; the comparison m.Id == messageId is numeric and is unaffected, and any string comparison uses the collation defined on the database column.",
    "The input has no navigation properties, so the two self-referencing foreign keys are not modeled in the entity class; only scalar properties are mapped.",
    "The source parameter @messageId is an integer compared with the BIGINT column Id; it is translated as long.",
    "The projection is an anonymous type, so the method returns the non-generic IQueryable, because an anonymous element type cannot be named in a public signature.",
    "COALESCE(m.Content, m.ImageFile) is written as m.Content ?? m.ImageFile, which Entity Framework Core translates to COALESCE on SQL Server.",
    "The query is written in LINQ, so no SqlQuery file is produced for LdbcIs4.sql.",
    "The query class LdbcIs4Query is a static class in the query file; it is not an entity type and is not registered."
  ]
}
```
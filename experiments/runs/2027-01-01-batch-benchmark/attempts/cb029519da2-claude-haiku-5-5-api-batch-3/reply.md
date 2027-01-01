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

FILE: LdbcIs4Row.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace LdbcSnb;

[NotMapped]
public class LdbcIs4Row
{
    public DateTime MessageCreationDate { get; set; }

    public string? MessageContent { get; set; }
}
```

FILE: LdbcIs4.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace LdbcSnb;

public static class LdbcIs4Queries
{
    public static IQueryable<LdbcIs4Row> LdbcIs4(DbContext ctx, long messageId)
    {
        return ctx.Set<Message>()
            .Where(m => m.Id == messageId)
            .Select(m => new LdbcIs4Row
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
  "model": "Claude (Anthropic large language model; exact version not available to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace LdbcSnb of the input is kept for all C# files.",
    "The query result is a projection, and an anonymous type cannot be the element type of a public method's IQueryable return type, so a named result class LdbcIs4Row is used; it carries [NotMapped] so it is not registered as an entity type and has no key.",
    "LdbcIs4Row is placed in its own entity-role file because the caller registers only public classes of entity files, and [NotMapped] excludes it from registration.",
    "The query class is named LdbcIs4Queries, because a static class cannot share its name with the method LdbcIs4 inside it.",
    "The query is written in LINQ, so no SqlQuery file is produced; the source LdbcIs4.sql is translated, not copied.",
    "The COALESCE of Content and ImageFile is expressed as the null-coalescing operator, which Entity Framework Core translates to COALESCE.",
    "Message.Id is mapped with DatabaseGeneratedOption.None, because the table's Id column has no IDENTITY property.",
    "Column types are stated explicitly (datetime2(3), varchar(40), varchar(256), nvarchar(2000)) to match the database; the Latin1_General_100_BIN2 collations are not mapped because the query does not depend on them.",
    "The self-referencing foreign keys ParentMessageId and RootPostId have no navigation properties, since the input has none, so no relationship is configured.",
    "The parameter messageId is typed long, matching the BIGINT column Id.",
    "The table is mapped with the placeholder {{schema}} in its Table attribute, as required."
  ]
}
```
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

FILE: LdbcIs4.cs | CSharpQuery
```csharp
using System.Linq;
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
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The messageId parameter is mapped to long because Message.Id is BIGINT; this also accepts an int argument through implicit conversion.",
    "The C# null-coalescing expression m.Content ?? m.ImageFile is used as the EF Core equivalent of SQL Server COALESCE(m.Content, m.ImageFile).",
    "The schema placeholder is written literally as {{schema}} in the table annotation, as required."
  ]
}
```
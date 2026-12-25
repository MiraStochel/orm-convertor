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

FILE: LdbcIs4.cs | CSharpQuery
```csharp
using System;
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's email address; it was not used in the translation.",
    "The interface supplied environment information (agent SDK identity, working directory, platform, shell, OS version, current date, model name) and general handling instructions; only the model name was used, for this report."
  ],
  "assumptions": [
    "The parameter messageId is typed as long, because it is compared with the BIGINT column Message.Id; an int argument converts implicitly in a direct call.",
    "Message.Id is not an identity column in the given DDL, so it is mapped with DatabaseGeneratedOption.None.",
    "The self-referencing foreign keys (ParentMessageId, RootPostId) are kept as scalar properties without navigation properties, as in the input class.",
    "The query class is named LdbcIs4Query, since a C# class cannot contain a method with its own name; the method keeps the query name LdbcIs4.",
    "The query is written in LINQ, where the ?? operator translates to COALESCE, so no SqlQuery file is included."
  ]
}
```
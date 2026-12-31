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
    [Column("Id")]
    public long Id { get; set; }

    [Column("CreationDate")]
    public DateTime CreationDate { get; set; }

    [Column("LocationIp")]
    [MaxLength(40)]
    public string LocationIp { get; set; } = "";

    [Column("BrowserUsed")]
    [MaxLength(40)]
    public string BrowserUsed { get; set; } = "";

    [Column("Content")]
    [MaxLength(2000)]
    public string? Content { get; set; }

    [Column("ImageFile")]
    [MaxLength(256)]
    public string? ImageFile { get; set; }

    [Column("Length")]
    public int Length { get; set; }

    [Column("CreatorPersonId")]
    public long CreatorPersonId { get; set; }

    [Column("LocationCountryId")]
    public long LocationCountryId { get; set; }

    [Column("ParentMessageId")]
    public long? ParentMessageId { get; set; }

    [Column("RootPostId")]
    public long RootPostId { get; set; }

    [Column("ContainerForumId")]
    public long ContainerForumId { get; set; }

    [Column("RootPostLanguage")]
    [MaxLength(40)]
    public string? RootPostLanguage { get; set; }
}
```

FILE: LdbcIs4.cs | CSharpQuery

```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace LdbcSnb;

/// <summary>
/// Row shape of the source query: MessageCreationDate, MessageContent.
/// It is a plain result shape, never a mapped entity type.
/// </summary>
[NotMapped]
public class LdbcIs4Row
{
    public DateTime MessageCreationDate { get; set; }

    public string? MessageContent { get; set; }
}

public static class LdbcIs4Queries
{
    public static IQueryable<LdbcIs4Row> LdbcIs4(DbContext ctx, int messageId)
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
  "model": "Claude (Anthropic); the exact model version string is not surfaced to me from within this run, so I can only name the family and vendor.",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query is expressed in LINQ (no FromSqlRaw), so no .sql file is produced; EF Core translates 'm.Content ?? m.ImageFile' into COALESCE([m].[Content], [m].[ImageFile]) and the WHERE into an equality on [Id].",
    "The holder class around the method is named 'LdbcIs4Queries' because C# forbids a member having the same name as its enclosing type (CS0542); the method itself keeps the source query name 'LdbcIs4' and the parameter name 'messageId'.",
    "The projection is a public class 'LdbcIs4Row' with members MessageCreationDate (DateTime) and MessageContent (string?), marked [NotMapped] so that it is not registered as an entity type even if every public class of the file set were registered.",
    "'messageId' is declared as int, exactly as the caller passes it; it is compared against the bigint [Id], which SQL Server and EF Core handle by implicit conversion, giving the same rows as the source query.",
    "The source query has no ORDER BY, so none is added; it returns at most one row because [Id] is the primary key.",
    "Column names, nullability and lengths are taken from the given DDL: varchar/nvarchar lengths are expressed with [MaxLength] only (no explicit TypeName), which affects only generated DDL, not the SELECT, so no behaviour differs.",
    "The FK columns (ParentMessageId, RootPostId, CreatorPersonId, LocationCountryId, ContainerForumId) are mapped as plain scalar columns with no navigation properties, as the input declares none; the existing database constraints are untouched by the model.",
    "The primary key is marked [DatabaseGenerated(DatabaseGeneratedOption.None)] because [Id] is supplied by the application rather than generated; this has no effect on the read.",
    "'{{schema}}' is written literally as the Table attribute's schema, to be replaced before compilation, as instructed.",
    "No tool was used by me or by my interface, no external source was consulted, and no context beyond this message was supplied."
  ]
}
```
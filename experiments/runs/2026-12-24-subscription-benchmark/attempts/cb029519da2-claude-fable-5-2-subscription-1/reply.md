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
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder containing the user's email address; it was ignored and not used in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "The parameter messageId is declared as long because the column Message.Id is BIGINT; an int argument converts implicitly to long.",
    "The query is written in LINQ, so no SqlQuery file is included.",
    "COALESCE(m.Content, m.ImageFile) is expressed as m.Content ?? m.ImageFile, which EF Core translates to COALESCE on SQL Server.",
    "The projection is an anonymous type with the members MessageCreationDate (DateTime) and MessageContent (string?), and the method returns the non-generic IQueryable.",
    "The static class holding the query method is named LdbcIs4Query, because a C# class may not have a member with the same name as the class; the method keeps the query name LdbcIs4.",
    "The entity has no navigation properties, as in the input; the self-referencing foreign keys ParentMessageId and RootPostId are mapped as plain scalar columns.",
    "Id is marked DatabaseGeneratedOption.None because the table defines no IDENTITY on the column.",
    "The column collation Latin1_General_100_BIN2 is not declared in the mapping, since no data annotation exists for it and it does not affect this read-only query."
  ]
}
```
FILE: Message.cs | CSharpEntity
```csharp
namespace LdbcSnb;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Message", Schema = "{{schema}}")]
public class Message
{
    [Key]
    [Column(TypeName="bigint")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required long Id { get; set; }

    [Column(TypeName="datetime2")]
    [Precision(3)]
    public required DateTime CreationDate { get; set; }

    [Column(TypeName="varchar")]
    [MaxLength(40)]
    public string LocationIp { get; set; } = "";

    [Column(TypeName="varchar")]
    [MaxLength(40)]
    public string BrowserUsed { get; set; } = "";

    [Column(TypeName="nvarchar")]
    [MaxLength(2000)]
    public string? Content { get; set; }

    [Column(TypeName="varchar")]
    [MaxLength(256)]
    public string? ImageFile { get; set; }

    [Column(TypeName="int")]
    public required int Length { get; set; }

    [Column(TypeName="bigint")]
    public required long CreatorPersonId { get; set; }

    [Column(TypeName="bigint")]
    public required long LocationCountryId { get; set; }

    [Column(TypeName="bigint")]
    public long? ParentMessageId { get; set; }

    [Column(TypeName="bigint")]
    public required long RootPostId { get; set; }

    [Column(TypeName="bigint")]
    public required long ContainerForumId { get; set; }

    [Column(TypeName="varchar")]
    [MaxLength(40)]
    public string? RootPostLanguage { get; set; }

}
```

FILE: LdbcIs4Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace LdbcSnb;

public static class LdbcIs4Query
{
public static IQueryable LdbcIs4(DbContext ctx, long messageId)
{
    return ctx.Set<Message>()
        .Where(m => m.Id == messageId)
        .Select(m => new { MessageCreationDate = m.CreationDate, MessageContent = (m.Content ?? m.ImageFile) });
}
}
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Supplied (Message): Table name 'Message' supplied by the database catalog.",
    "Supplied (Message): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Message.Id): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.CreationDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.CreationDate): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.CreationDate): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.LocationIp): Database type VarChar supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.LocationIp): Length 40 supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.LocationIp): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.BrowserUsed): Database type VarChar supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.BrowserUsed): Length 40 supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.BrowserUsed): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.Content): Database type VarChar supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.Content): Length 2000 supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.Content): Nullability (NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ImageFile): Database type VarChar supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ImageFile): Length 256 supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ImageFile): Nullability (NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.Length): Database type Integer supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.Length): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.CreatorPersonId): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.CreatorPersonId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.LocationCountryId): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.LocationCountryId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ParentMessageId): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ParentMessageId): Nullability (NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.RootPostId): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.RootPostId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ContainerForumId): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ContainerForumId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.RootPostLanguage): Database type VarChar supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.RootPostLanguage): Length 40 supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.RootPostLanguage): Nullability (NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message): Primary key (Id) supplied by the database catalog from '{{schema}}.Message'.",
    "Incompleteness (Message): The catalog states the foreign key FK_Message_ParentMessage towards 'Message', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Message): The catalog states the foreign key FK_Message_RootPost towards 'Message', but the entity has no navigation property of that type; the relation is not generated."
  ]
}
```

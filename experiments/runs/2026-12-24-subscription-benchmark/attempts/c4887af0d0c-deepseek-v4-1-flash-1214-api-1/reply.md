FILE: Posts.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sede;

[Table("Posts", Schema = "{{schema}}")]
public class Posts
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int Id { get; set; }

    public byte? PostTypeId { get; set; }

    public int? AcceptedAnswerId { get; set; }

    public int? ParentId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreationDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DeletionDate { get; set; }

    public int? Score { get; set; }

    public int? ViewCount { get; set; }

    [Column(TypeName = "nvarchar(max)")]
    public string? Body { get; set; }

    public int? OwnerUserId { get; set; }

    [MaxLength(40)]
    public string? OwnerDisplayName { get; set; }

    public int? LastEditorUserId { get; set; }

    [MaxLength(40)]
    public string? LastEditorDisplayName { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LastEditDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LastActivityDate { get; set; }

    [MaxLength(250)]
    public string? Title { get; set; }

    [MaxLength(4000)]
    public string? Tags { get; set; }

    public int? AnswerCount { get; set; }

    public int? CommentCount { get; set; }

    public int? FavoriteCount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ClosedDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CommunityOwnedDate { get; set; }

    [Column(TypeName = "varchar(30)")]
    public string? ContentLicense { get; set; }
}
```

FILE: Sede185132.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Sede;

public static class Sede185132Query
{
    public static IQueryable Sede185132(DbContext ctx)
    {
        return ctx.Set<Posts>()
            .Where(p => p.ClosedDate != null
                && p.Score >= -10
                && p.Score <= 10)
            .GroupBy(p => p.Score)
            .Select(g => new
            {
                Score = g.Key,
                count = g.Count()
            })
            .OrderBy(x => x.Score);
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
    "The literal schema placeholder {{schema}} is used in the Table attribute's Schema property as required.",
    "The query method is named Sede185132, matching the query name; the containing static class is named Sede185132Query because a C# class cannot contain a member with the same name as the class.",
    "The projection uses an anonymous type with members Score and count, and the method returns non-generic IQueryable because an anonymous projection type cannot be named in the method signature.",
    "g.Count() is equivalent to count(b.Score) here because the filter excludes NULL Score values.",
    "The entity column annotations mirror the existing SQL Server column types and lengths; no schema creation or validation is relied upon."
  ]
}
```
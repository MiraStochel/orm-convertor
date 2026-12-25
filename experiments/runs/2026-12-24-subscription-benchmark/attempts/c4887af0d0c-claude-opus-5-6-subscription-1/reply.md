FILE: Posts.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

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

    [MaxLength(30)]
    [Unicode(false)]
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
            .Where(p => p.ClosedDate != null && p.Score >= -10 && p.Score <= 10)
            .GroupBy(p => p.Score)
            .Select(g => new { Score = g.Key, count = g.Count() })
            .OrderBy(r => r.Score);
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
    "The interface supplied a system prompt with environment details (working directory, platform, shell, OS version, current date, model name) and general instructions on time estimates and file handling; only the model name was used, for this report."
  ],
  "assumptions": [
    "The method is named Sede185132 after the query; its enclosing class is named Sede185132Query because a C# member cannot have the name of its enclosing type.",
    "count(b.Score) is translated as g.Count(), i.e. COUNT(*): the filter on Score between -10 and 10 excludes NULL scores, so both give the same int value.",
    "BETWEEN is written as the equivalent inclusive pair of comparisons >= -10 and <= 10.",
    "Id is mapped as not database-generated, because the table declares it without IDENTITY.",
    "The self-referencing foreign key on AcceptedAnswerId is left as a plain scalar property without a navigation, because the input class has none and the query does not need it.",
    "The ORDER BY Score of the source is kept, although the caller does not compare the row order."
  ]
}
```
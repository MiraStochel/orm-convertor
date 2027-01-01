FILE: Posts.cs | CSharpEntity
```csharp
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

    [Column(TypeName = "nvarchar(40)")]
    public string? OwnerDisplayName { get; set; }

    public int? LastEditorUserId { get; set; }

    [Column(TypeName = "nvarchar(40)")]
    public string? LastEditorDisplayName { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LastEditDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LastActivityDate { get; set; }

    [Column(TypeName = "nvarchar(250)")]
    public string? Title { get; set; }

    [Column(TypeName = "nvarchar(4000)")]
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
  "model": "Claude (Anthropic), exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace Sede of the input is kept for the entity and query files, as the input has it.",
    "The query class is named Sede185132Query because a C# member cannot carry the name of its enclosing class; the public static method is named Sede185132 as the query is.",
    "The projection is returned as non-generic IQueryable over an anonymous type with members Score and count, which the caller reads by name.",
    "The Sede185132 query is translated to LINQ, not to FromSqlRaw, so no SqlQuery file is written.",
    "The SQL predicate 'Score between -10 and 10' is translated as Score >= -10 && Score <= 10; both exclude NULL scores, so the result equals the source.",
    "count(b.Score) counts only non-null scores; the filter already excludes nulls, so G.Count() (COUNT(*)) returns the same values.",
    "Posts.Id is mapped with DatabaseGeneratedOption.None because the column is NOT NULL without IDENTITY.",
    "The DATETIME columns are mapped with TypeName datetime, because EF Core would otherwise default DateTime to datetime2; this affects only schema matching, not the query results.",
    "The string and varchar columns are mapped with explicit TypeName values matching their declared lengths, so the mapping matches the table.",
    "The self-referencing foreign key FK_Posts_AcceptedAnswerId has no navigation property in the input, so no relationship is configured; the database constraint remains in place.",
    "Table names are written with the placeholder {{schema}} in the Table attribute, as the rules require."
  ]
}
```
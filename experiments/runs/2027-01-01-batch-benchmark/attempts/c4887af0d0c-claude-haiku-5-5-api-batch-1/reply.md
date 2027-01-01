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
using Microsoft.EntityFrameworkCore;

namespace Sede;

public static class Sede185132Queries
{
    public static IQueryable Sede185132(DbContext ctx)
    {
        return ctx.Set<Posts>()
            .Where(p => p.ClosedDate != null && p.Score >= -10 && p.Score <= 10)
            .GroupBy(p => p.Score)
            .Select(g => new { Score = g.Key, count = g.Count() })
            .OrderBy(x => x.Score);
    }
}
```

REPORT:

```json
{
  "model": "Claude, Anthropic large language model (exact version not reliably known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace Sede of the input is kept as the file-scoped namespace of the entity and query files.",
    "The schema placeholder {{schema}} is written in the Table annotation as Schema = \"{{schema}}\".",
    "Posts.Id is marked DatabaseGenerated None because the table column is not an identity column; the key is declared with [Key].",
    "The self-referencing foreign key AcceptedAnswerId has no navigation properties, because the input declares none and the query does not use them.",
    "DateTime? properties are mapped to the SQL type datetime with TypeName, matching the table; the nvarchar lengths are mapped with MaxLength, and ContentLicense is mapped to varchar(30) with TypeName.",
    "Sede185132 is translated to LINQ, so no SqlQuery file is needed.",
    "The query method returns the non-generic IQueryable because the result is an anonymous projection with the members Score and count.",
    "The CTE is translated to Where, GroupBy and Select. The filter ClosedDate != null gives IS NOT NULL and the BETWEEN range gives two comparisons; because Score is non-null after the filter, g.Count() gives the same value as count(b.Score).",
    "The ordering by Score ascending is kept; the order of rows is not compared by the caller.",
    "The static class holding the query method is named Sede185132Queries, so that it does not share the name of its method."
  ]
}
```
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
    [MaxLength(30)]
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
  "model": "Claude, Anthropic model (exact version not stated)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity class Posts keeps namespace Sede, as in the input.",
    "Posts is mapped to [{{schema}}].[Posts] with [Table(\"Posts\", Schema = \"{{schema}}\")]; all column names equal the property names, so no [Column] name attributes are needed.",
    "Id is the primary key. It is marked DatabaseGenerated None because the table defines no IDENTITY on Id.",
    "Column types are stated where the default EF Core mapping differs from the table: DATETIME is mapped as datetime (EF Core defaults to datetime2), and ContentLicense as varchar(30). String lengths are given with MaxLength to match the NVARCHAR sizes; these do not change reads.",
    "The self-referencing foreign key AcceptedAnswerId -> Id has no navigation properties in the input, so none are added; EF Core therefore configures no relationship for it. The column is mapped as a plain property.",
    "The input SQL file Sede185132.sql is translated to LINQ, not to FromSqlRaw/SqlQueryRaw, so no SqlQuery file is produced.",
    "The static class holding the method is named Sede185132Queries, because a member cannot carry the name of its enclosing class in C#; the method keeps the name Sede185132.",
    "The method returns a non-generic IQueryable, since the projection is an anonymous type that cannot be named in a public signature. Its members are Score and count.",
    "The SQL filter 'Score between -10 and 10' is translated as Score >= -10 AND Score <= 10. Both forms exclude NULL scores, so the result is the same.",
    "count(b.Score) in SQL counts non-NULL scores; the LINQ g.Count() is used because the WHERE clause already guarantees a non-NULL Score in every group, so both give the same values.",
    "The ORDER BY Score ASC of the source is translated as OrderBy on Score. The row order is not compared by the caller.",
    "The Score key of the projection has the nullable type int?, because the Score column is nullable in the entity. Its values are the same as the non-null values of the SQL result.",
    "No navigation properties, indexes, or owned or complex types are added, because the input has none and the translation must only map the existing table."
  ]
}
```
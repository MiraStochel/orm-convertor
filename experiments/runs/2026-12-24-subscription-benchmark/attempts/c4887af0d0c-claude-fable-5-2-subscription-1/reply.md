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
    [Column("Id")]
    public int Id { get; set; }

    [Column("PostTypeId")]
    public byte? PostTypeId { get; set; }

    [Column("AcceptedAnswerId")]
    public int? AcceptedAnswerId { get; set; }

    [Column("ParentId")]
    public int? ParentId { get; set; }

    [Column("CreationDate", TypeName = "datetime")]
    public DateTime? CreationDate { get; set; }

    [Column("DeletionDate", TypeName = "datetime")]
    public DateTime? DeletionDate { get; set; }

    [Column("Score")]
    public int? Score { get; set; }

    [Column("ViewCount")]
    public int? ViewCount { get; set; }

    [Column("Body")]
    public string? Body { get; set; }

    [Column("OwnerUserId")]
    public int? OwnerUserId { get; set; }

    [Column("OwnerDisplayName")]
    [MaxLength(40)]
    public string? OwnerDisplayName { get; set; }

    [Column("LastEditorUserId")]
    public int? LastEditorUserId { get; set; }

    [Column("LastEditorDisplayName")]
    [MaxLength(40)]
    public string? LastEditorDisplayName { get; set; }

    [Column("LastEditDate", TypeName = "datetime")]
    public DateTime? LastEditDate { get; set; }

    [Column("LastActivityDate", TypeName = "datetime")]
    public DateTime? LastActivityDate { get; set; }

    [Column("Title")]
    [MaxLength(250)]
    public string? Title { get; set; }

    [Column("Tags")]
    [MaxLength(4000)]
    public string? Tags { get; set; }

    [Column("AnswerCount")]
    public int? AnswerCount { get; set; }

    [Column("CommentCount")]
    public int? CommentCount { get; set; }

    [Column("FavoriteCount")]
    public int? FavoriteCount { get; set; }

    [Column("ClosedDate", TypeName = "datetime")]
    public DateTime? ClosedDate { get; set; }

    [Column("CommunityOwnedDate", TypeName = "datetime")]
    public DateTime? CommunityOwnedDate { get; set; }

    [Column("ContentLicense", TypeName = "varchar(30)")]
    public string? ContentLicense { get; set; }
}
```

FILE: Sede185132.cs | CSharpQuery
```csharp
using System;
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
            .OrderBy(x => x.Score);
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "An automatically attached context note from the interface containing the user's account e-mail address; ignored and not used in the translation.",
    "Environment information supplied by the interface (working directory, platform, shell, OS version, current date, model name); only the model name was used, to fill the 'model' field of this report."
  ],
  "assumptions": [
    "The query method is named Sede185132 after the query; because a C# member cannot have the name of its enclosing type, the static class around it is named Sede185132Query.",
    "The query is written in LINQ, so no SqlQuery file is added.",
    "The projection is an anonymous type with the members Score (int?) and count (int), in this order; the member 'count' is kept in lower case as the source names it.",
    "count(b.Score) is translated as g.Count() (COUNT(*)): the filter Score BETWEEN -10 AND 10 removes every row with a NULL Score, so both counts are equal for every group.",
    "BETWEEN -10 AND 10 is written as Score >= -10 && Score <= 10, which is its definition and excludes NULL in the same way.",
    "The ORDER BY of the source is kept as OrderBy on Score although the order of the rows is not compared.",
    "The self-referencing foreign key FK_Posts_AcceptedAnswerId is not modelled as a navigation, because the input class has none and the query does not need it; AcceptedAnswerId stays a plain scalar property.",
    "Id is marked DatabaseGeneratedOption.None because the column is not an IDENTITY column.",
    "The DATETIME columns are mapped with TypeName = \"datetime\" and ContentLicense with TypeName = \"varchar(30)\" so that the model matches the existing column types; Body is left as the default nvarchar(max)."
  ]
}
```
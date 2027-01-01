FILE: LISTEDSECURITY.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("LISTEDSECURITY", Schema = "{{schema}}")]
public class LISTEDSECURITY
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("LISTEDSECURITYID")]
    public long LISTEDSECURITYID { get; set; }

    [Column("HASLASTTRADEDVALUE")]
    public long? HASLASTTRADEDVALUE { get; set; }

    [Column("HASLISTINGDATE", TypeName = "datetime2(6)")]
    public DateTime? HASLISTINGDATE { get; set; }

    [MaxLength(1024)]
    [Column("HASTICKERSYMBOL", TypeName = "nvarchar(1024)")]
    public string? HASTICKERSYMBOL { get; set; }

    [MaxLength(1024)]
    [Column("HASLEGALNAME", TypeName = "nvarchar(1024)")]
    public string? HASLEGALNAME { get; set; }
}
```

FILE: MONETARYAMOUNT.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("MONETARYAMOUNT", Schema = "{{schema}}")]
public class MONETARYAMOUNT
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("MONETARYAMOUNTID")]
    public long MONETARYAMOUNTID { get; set; }

    [Column("HASCURRENCY")]
    public long? HASCURRENCY { get; set; }

    [Column("HASAMOUNT")]
    public double? HASAMOUNT { get; set; }
}
```

FILE: Fiben3Result.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[NotMapped]
public class Fiben3Result
{
    public int AggResult1 { get; set; }
}
```

FILE: Fiben3.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben3Queries
{
    private const string Fiben3Sql = "SELECT COUNT(oListedSecurity.HASLEGALNAME) AS AggResult1 FROM {{schema}}.LISTEDSECURITY oListedSecurity INNER JOIN {{schema}}.MONETARYAMOUNT oMonetaryAmount ON oListedSecurity.HASLASTTRADEDVALUE=oMonetaryAmount.MONETARYAMOUNTID WHERE oMonetaryAmount.HASAMOUNT<=1";

    public static IQueryable Fiben3(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Fiben3Result>(Fiben3Sql);
    }
}
```

FILE: Fiben3.sql | SqlQuery
```sql
SELECT COUNT(oListedSecurity.HASLEGALNAME) AS AggResult1
FROM {{schema}}.LISTEDSECURITY oListedSecurity
INNER JOIN {{schema}}.MONETARYAMOUNT oMonetaryAmount ON oListedSecurity.HASLASTTRADEDVALUE=oMonetaryAmount.MONETARYAMOUNTID
WHERE oMonetaryAmount.HASAMOUNT<=1
```

REPORT:
```json
{
  "model": "Claude, Anthropic large language model (exact version not confirmed by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace Fiben of the input is kept in all files.",
    "Fiben3 is written as raw SQL through Database.SqlQueryRaw, because a COUNT without GROUP BY always returns exactly one row (0 on an empty match), which a LINQ GroupBy over the join cannot reproduce (it returns no row on an empty match). The SQL is the same as the input, with the schema placeholder on every table.",
    "The result class Fiben3Result is marked [NotMapped], so the caller does not register it as an entity type; SqlQueryRaw is assumed to accept an unmapped result type with properties matched by column name, as EF Core 8 and later allow.",
    "Fiben3Result.AggResult1 is int, because COUNT returns a non-null int.",
    "Both primary keys are declared [DatabaseGenerated(DatabaseGeneratedOption.None)], since the DDL has no IDENTITY.",
    "Column types are declared as datetime2(6) for HASLISTINGDATE and nvarchar(1024) for the two string columns, matching the DDL. The column collation is not declared, since no string comparison is made in the code.",
    "No navigation properties or relationship configuration are added to the entity classes, because the input has none and the query uses an explicit join.",
    "The SQL text in the query file is the same text as the SqlQuery file, with the schema placeholder left for replacement before compilation.",
    "The query class is named Fiben3Queries, and its method Fiben3 takes only the context, as the caller specifies."
  ]
}
```
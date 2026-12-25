FILE: LISTEDSECURITY.cs | CSharpEntity
```csharp
using System;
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

    [Column("HASTICKERSYMBOL")]
    [MaxLength(1024)]
    public string? HASTICKERSYMBOL { get; set; }

    [Column("HASLEGALNAME")]
    [MaxLength(1024)]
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

FILE: Fiben3.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben3Query
{
    public class Fiben3Result
    {
        public int AggResult1 { get; set; }
    }

    public static IQueryable Fiben3(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Fiben3Result>(
            """
            SELECT COUNT(oListedSecurity.HASLEGALNAME) AS AggResult1
            FROM [{{schema}}].[LISTEDSECURITY] oListedSecurity
            INNER JOIN [{{schema}}].[MONETARYAMOUNT] oMonetaryAmount ON oListedSecurity.HASLASTTRADEDVALUE = oMonetaryAmount.MONETARYAMOUNTID
            WHERE oMonetaryAmount.HASAMOUNT <= 1
            """);
    }
}
```

FILE: Fiben3.sql | SqlQuery
```sql
SELECT COUNT(oListedSecurity.HASLEGALNAME) AS AggResult1
FROM [{{schema}}].[LISTEDSECURITY] oListedSecurity
INNER JOIN [{{schema}}].[MONETARYAMOUNT] oMonetaryAmount ON oListedSecurity.HASLASTTRADEDVALUE = oMonetaryAmount.MONETARYAMOUNTID
WHERE oMonetaryAmount.HASAMOUNT <= 1
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's email address; it was ignored and not used in the translation.",
    "The interface supplied environment information (working directory, platform, shell, operating system, model name, current date) and general agent instructions; only the model name was used, for this report."
  ],
  "assumptions": [
    "Fiben3 is an aggregate without GROUP BY and always returns exactly one row, with 0 when nothing matches. A LINQ GroupBy over a constant returns no row over an empty input, and Count() runs the query at once instead of returning an IQueryable, so the query is written as SQL through Database.SqlQueryRaw.",
    "The result class Fiben3Result is nested in the static query class, so that the file has one top-level class; it is a projection type and must not be registered as an entity.",
    "COUNT returns INT in T-SQL, so AggResult1 is an int.",
    "The key columns are not IDENTITY columns in the given DDL, so they are marked DatabaseGeneratedOption.None.",
    "The foreign key from LISTEDSECURITY.HASLASTTRADEDVALUE to MONETARYAMOUNT is kept as a scalar property without a navigation property, because the input classes have none.",
    "The binary collation of the string columns is not mapped, because it cannot be expressed with the allowed attributes and does not affect the query.",
    "The code was not compiled or run."
  ]
}
```
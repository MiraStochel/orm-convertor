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
    public long LISTEDSECURITYID { get; set; }

    public long? HASLASTTRADEDVALUE { get; set; }

    public DateTime? HASLISTINGDATE { get; set; }

    [MaxLength(1024)]
    public string? HASTICKERSYMBOL { get; set; }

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
    public long MONETARYAMOUNTID { get; set; }

    public long? HASCURRENCY { get; set; }

    public double? HASAMOUNT { get; set; }
}
```

FILE: Fiben84.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben84Query
{
    public static IQueryable Fiben84(DbContext ctx)
    {
        return
            from oListedSecurity in ctx.Set<LISTEDSECURITY>()
            join oMonetaryAmount in ctx.Set<MONETARYAMOUNT>()
                on oListedSecurity.HASLASTTRADEDVALUE equals (long?)oMonetaryAmount.MONETARYAMOUNTID
            group oMonetaryAmount.HASAMOUNT by new
            {
                oListedSecurity.HASTICKERSYMBOL,
                oListedSecurity.HASLEGALNAME
            } into g
            select new
            {
                AggResult1 = g.Min(x => x),
                oListedSecurity_hasTickerSymbol = g.Key.HASTICKERSYMBOL,
                oListedSecurity_hasLegalName = g.Key.HASLEGALNAME
            };
    }
}
```

REPORT:

```json
{
  "model": "OpenAI GPT-5.2",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The literal schema placeholder {{schema}} is retained in every table mapping as required.",
    "The query class is named Fiben84Query, while the required public static query method retains the name Fiben84.",
    "The primary-key properties map to non-generated database columns because the supplied table definitions contain no IDENTITY specification.",
    "Nullable CLR types are used to match the nullable columns, and double? maps by EF Core convention to SQL Server float.",
    "No navigation properties are introduced; the query explicitly reproduces the source inner join and grouping."
  ]
}
```
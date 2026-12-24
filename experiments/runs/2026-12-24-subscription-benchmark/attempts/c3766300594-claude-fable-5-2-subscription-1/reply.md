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
using System;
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

FILE: Fiben84.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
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
            group oMonetaryAmount by new
            {
                oListedSecurity.HASTICKERSYMBOL,
                oListedSecurity.HASLEGALNAME
            }
            into g
            select new
            {
                AggResult1 = g.Min(x => x.HASAMOUNT),
                oListedSecurity_hasTickerSymbol = g.Key.HASTICKERSYMBOL,
                oListedSecurity_hasLegalName = g.Key.HASLEGALNAME
            };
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
    "An automatically attached system note with the user's account email address; ignored and not used in the translation.",
    "System-prompt environment information from the interface (working directory, platform, shell, OS version, current date, model name); ignored except for naming the model in this report."
  ],
  "assumptions": [
    "The query is written in LINQ, so no SqlQuery file is included.",
    "The static class is named Fiben84Query because a C# member cannot carry the name of its enclosing type; the method keeps the query name Fiben84.",
    "The method returns the non-generic IQueryable over an anonymous type whose members are AggResult1 (double?), oListedSecurity_hasTickerSymbol (string?) and oListedSecurity_hasLegalName (string?), in that order.",
    "The foreign key LISTEDSECURITY.HASLASTTRADEDVALUE -> MONETARYAMOUNT.MONETARYAMOUNTID is not modelled as a navigation, because the input classes have no navigation properties; the join is written explicitly on the key columns.",
    "The primary keys are not identity columns, so they are marked DatabaseGeneratedOption.None.",
    "The column collation Latin1_General_100_BIN2 is not expressed in the mapping, because no data-annotation attribute exists for it; the GROUP BY runs on the server over the columns and therefore uses their own collation, as in the source query.",
    "The LINQ GroupBy over the two nullable string columns translates to a server-side GROUP BY that puts NULL keys into one group, as in the source SQL.",
    "MIN over the nullable float column translates to SQL MIN and returns NULL for a group whose amounts are all NULL, as in the source.",
    "HASLISTINGDATE is mapped with TypeName datetime2(6) and the string columns with MaxLength(1024) to match the given table definition."
  ]
}
```
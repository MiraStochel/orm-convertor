FILE: LISTEDSECURITY.cs | CSharpEntity
```csharp
namespace Fiben;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("LISTEDSECURITY", Schema = "{{schema}}")]
public class LISTEDSECURITY
{
    [Key]
    [Column(TypeName="bigint")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required long LISTEDSECURITYID { get; set; }

    [Column(TypeName="bigint")]
    public long? HASLASTTRADEDVALUE { get; set; }

    [Column(TypeName="datetime2")]
    [Precision(6)]
    public DateTime? HASLISTINGDATE { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASTICKERSYMBOL { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASLEGALNAME { get; set; }

}
```

FILE: MONETARYAMOUNT.cs | CSharpEntity
```csharp
namespace Fiben;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("MONETARYAMOUNT", Schema = "{{schema}}")]
public class MONETARYAMOUNT
{
    [Key]
    [Column(TypeName="bigint")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required long MONETARYAMOUNTID { get; set; }

    [Column(TypeName="bigint")]
    public long? HASCURRENCY { get; set; }

    [Column(TypeName="float")]
    public double? HASAMOUNT { get; set; }

}
```

FILE: Fiben84Query.cs | CSharpQuery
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
    return ctx.Set<LISTEDSECURITY>()
        .Join(ctx.Set<MONETARYAMOUNT>(), oListedSecurity => oListedSecurity.HASLASTTRADEDVALUE, oMonetaryAmount => oMonetaryAmount.MONETARYAMOUNTID, (oListedSecurity, oMonetaryAmount) => new { oListedSecurity, oMonetaryAmount })
        .GroupBy(t => new { t.oListedSecurity.HASTICKERSYMBOL, t.oListedSecurity.HASLEGALNAME })
        .Select(g => new { AggResult1 = g.Min(t => t.oMonetaryAmount.HASAMOUNT), oListedSecurity_hasTickerSymbol = g.Key.HASTICKERSYMBOL, oListedSecurity_hasLegalName = g.Key.HASLEGALNAME });
}
}
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Supplied (LISTEDSECURITY): Table name 'LISTEDSECURITY' supplied by the database catalog.",
    "Supplied (LISTEDSECURITY): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (LISTEDSECURITY.LISTEDSECURITYID): Database type BigInt supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.LISTEDSECURITYID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLASTTRADEDVALUE): Database type BigInt supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLASTTRADEDVALUE): Nullability (NULL) supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLISTINGDATE): Database type Timestamp supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLISTINGDATE): Precision and scale (6, ) supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLISTINGDATE): Nullability (NULL) supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASTICKERSYMBOL): Database type VarChar supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASTICKERSYMBOL): Length 1024 supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASTICKERSYMBOL): Nullability (NULL) supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLEGALNAME): Database type VarChar supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLEGALNAME): Length 1024 supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLEGALNAME): Nullability (NULL) supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY): Primary key (LISTEDSECURITYID) supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (MONETARYAMOUNT): Table name 'MONETARYAMOUNT' supplied by the database catalog.",
    "Supplied (MONETARYAMOUNT): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (MONETARYAMOUNT.MONETARYAMOUNTID): Database type BigInt supplied by the database catalog from '{{schema}}.MONETARYAMOUNT'.",
    "Supplied (MONETARYAMOUNT.MONETARYAMOUNTID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.MONETARYAMOUNT'.",
    "Supplied (MONETARYAMOUNT.HASCURRENCY): Database type BigInt supplied by the database catalog from '{{schema}}.MONETARYAMOUNT'.",
    "Supplied (MONETARYAMOUNT.HASCURRENCY): Nullability (NULL) supplied by the database catalog from '{{schema}}.MONETARYAMOUNT'.",
    "Supplied (MONETARYAMOUNT.HASAMOUNT): Database type DoublePrecision supplied by the database catalog from '{{schema}}.MONETARYAMOUNT'.",
    "Supplied (MONETARYAMOUNT.HASAMOUNT): Nullability (NULL) supplied by the database catalog from '{{schema}}.MONETARYAMOUNT'.",
    "Supplied (MONETARYAMOUNT): Primary key (MONETARYAMOUNTID) supplied by the database catalog from '{{schema}}.MONETARYAMOUNT'.",
    "Incompleteness (LISTEDSECURITY): The catalog states the foreign key FK_LISTEDSECURITY_HASLASTTRADEDVALUE_MONETARYAMOUNT towards 'MONETARYAMOUNT', but the entity has no navigation property of that type; the relation is not generated."
  ]
}
```

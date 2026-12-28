FILE: FINANCIALSERVICEACCOUNT.cs | CSharpEntity
```csharp
namespace Fiben;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("FINANCIALSERVICEACCOUNT", Schema = "{{schema}}")]
public class FINANCIALSERVICEACCOUNT
{
    [Key]
    [Column(TypeName="bigint")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required long FINANCIALSERVICEACCOUNTID { get; set; }

    [Column(TypeName="bigint")]
    public long? ISOWNEDBY { get; set; }

    [Column(TypeName="bigint")]
    public long? ISMANAGEDBY { get; set; }

    [Column(TypeName="int")]
    public int? HASACCOUNTNUMBER { get; set; }

    [Column(TypeName="datetime2")]
    [Precision(6)]
    public DateTime? HASSTARTDATE { get; set; }

}
```

FILE: HOLDING.cs | CSharpEntity
```csharp
namespace Fiben;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("HOLDING", Schema = "{{schema}}")]
public class HOLDING
{
    [Key]
    [Column(TypeName="bigint")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required long HOLDINGID { get; set; }

    [Column(TypeName="bigint")]
    public long? ISHELDBY { get; set; }

    [Column(TypeName="bigint")]
    public long? REFERSTO { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASDESCRIPTION { get; set; }

    [Column(TypeName="float")]
    public double? HASCOUNT { get; set; }

}
```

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

FILE: PERSON.cs | CSharpEntity
```csharp
namespace Fiben;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("PERSON", Schema = "{{schema}}")]
public class PERSON
{
    [Key]
    [Column(TypeName="bigint")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required long PERSONID { get; set; }

    [Column(TypeName="bigint")]
    public long? HASPLACEOFBIRTH { get; set; }

    [Column(TypeName="bigint")]
    public long? HASCITIZENSHIP { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASGENDER { get; set; }

    [Column(TypeName="datetime2")]
    [Precision(6)]
    public DateTime? HASDATEOFBIRTH { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASPERSONNAME { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASLASTNAME { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASFIRSTNAME { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASMIDDLENAMEORINITIAL { get; set; }

}
```

FILE: Fiben211Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben211Query
{
public static IQueryable Fiben211(DbContext ctx)
{
    return ctx.Set<HOLDING>()
        .Join(ctx.Set<LISTEDSECURITY>(), oHolding => oHolding.REFERSTO, oListedSecurity => oListedSecurity.LISTEDSECURITYID, (oHolding, oListedSecurity) => new { oHolding, oListedSecurity })
        .Join(ctx.Set<FINANCIALSERVICEACCOUNT>(), t => t.oHolding.ISHELDBY, FinancialServiceAccount1 => FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID, (t, FinancialServiceAccount1) => new { t.oHolding, t.oListedSecurity, FinancialServiceAccount1 })
        .Join(ctx.Set<PERSON>(), t => t.FinancialServiceAccount1.ISMANAGEDBY, oPerson => oPerson.PERSONID, (t, oPerson) => new { t.oHolding, t.oListedSecurity, t.FinancialServiceAccount1, oPerson })
        .Where(t => t.oListedSecurity.HASLEGALNAME == "International Business Machines Corporation")
        .GroupBy(t => t.oPerson.HASPERSONNAME)
        .Where(g => (g.Count(t => t.oHolding.HASCOUNT != null) > 0 ? (double?)g.Sum(t => t.oHolding.HASCOUNT) : null) > ctx.Set<HOLDING>().Join(ctx.Set<LISTEDSECURITY>(), oInnerHolding => oInnerHolding.REFERSTO, oInnerListedSecurity => oInnerListedSecurity.LISTEDSECURITYID, (oInnerHolding, oInnerListedSecurity) => new { oInnerHolding, oInnerListedSecurity }).Join(ctx.Set<FINANCIALSERVICEACCOUNT>(), row => row.oInnerHolding.ISHELDBY, innerFinancialServiceAccount1 => innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID, (row, innerFinancialServiceAccount1) => new { row.oInnerHolding, row.oInnerListedSecurity, innerFinancialServiceAccount1 }).Join(ctx.Set<PERSON>(), row => row.innerFinancialServiceAccount1.ISMANAGEDBY, oInnerPerson => oInnerPerson.PERSONID, (row, oInnerPerson) => new { row.oInnerHolding, row.oInnerListedSecurity, row.innerFinancialServiceAccount1, oInnerPerson }).Where(row => row.oInnerListedSecurity.HASTICKERSYMBOL == "MSFT" && g.Key == row.oInnerPerson.HASPERSONNAME && g.Key != null).GroupBy(row => 1).Select(g => (g.Count(row => row.oInnerHolding.HASCOUNT != null) > 0 ? (double?)g.Sum(row => row.oInnerHolding.HASCOUNT) : null)).Max())
        .Select(g => new { AggResult1 = (g.Count(t => t.oHolding.HASCOUNT != null) > 0 ? (double?)g.Sum(t => t.oHolding.HASCOUNT) : null), oPerson_hasPersonName = g.Key });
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
    "Supplied (FINANCIALSERVICEACCOUNT): Table name 'FINANCIALSERVICEACCOUNT' supplied by the database catalog.",
    "Supplied (FINANCIALSERVICEACCOUNT): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (FINANCIALSERVICEACCOUNT.FINANCIALSERVICEACCOUNTID): Database type BigInt supplied by the database catalog from '{{schema}}.FINANCIALSERVICEACCOUNT'.",
    "Supplied (FINANCIALSERVICEACCOUNT.FINANCIALSERVICEACCOUNTID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.FINANCIALSERVICEACCOUNT'.",
    "Supplied (FINANCIALSERVICEACCOUNT.ISOWNEDBY): Database type BigInt supplied by the database catalog from '{{schema}}.FINANCIALSERVICEACCOUNT'.",
    "Supplied (FINANCIALSERVICEACCOUNT.ISOWNEDBY): Nullability (NULL) supplied by the database catalog from '{{schema}}.FINANCIALSERVICEACCOUNT'.",
    "Supplied (FINANCIALSERVICEACCOUNT.ISMANAGEDBY): Database type BigInt supplied by the database catalog from '{{schema}}.FINANCIALSERVICEACCOUNT'.",
    "Supplied (FINANCIALSERVICEACCOUNT.ISMANAGEDBY): Nullability (NULL) supplied by the database catalog from '{{schema}}.FINANCIALSERVICEACCOUNT'.",
    "Supplied (FINANCIALSERVICEACCOUNT.HASACCOUNTNUMBER): Database type Integer supplied by the database catalog from '{{schema}}.FINANCIALSERVICEACCOUNT'.",
    "Supplied (FINANCIALSERVICEACCOUNT.HASACCOUNTNUMBER): Nullability (NULL) supplied by the database catalog from '{{schema}}.FINANCIALSERVICEACCOUNT'.",
    "Supplied (FINANCIALSERVICEACCOUNT.HASSTARTDATE): Database type Timestamp supplied by the database catalog from '{{schema}}.FINANCIALSERVICEACCOUNT'.",
    "Supplied (FINANCIALSERVICEACCOUNT.HASSTARTDATE): Precision and scale (6, ) supplied by the database catalog from '{{schema}}.FINANCIALSERVICEACCOUNT'.",
    "Supplied (FINANCIALSERVICEACCOUNT.HASSTARTDATE): Nullability (NULL) supplied by the database catalog from '{{schema}}.FINANCIALSERVICEACCOUNT'.",
    "Supplied (FINANCIALSERVICEACCOUNT): Primary key (FINANCIALSERVICEACCOUNTID) supplied by the database catalog from '{{schema}}.FINANCIALSERVICEACCOUNT'.",
    "Supplied (HOLDING): Table name 'HOLDING' supplied by the database catalog.",
    "Supplied (HOLDING): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (HOLDING.HOLDINGID): Database type BigInt supplied by the database catalog from '{{schema}}.HOLDING'.",
    "Supplied (HOLDING.HOLDINGID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.HOLDING'.",
    "Supplied (HOLDING.ISHELDBY): Database type BigInt supplied by the database catalog from '{{schema}}.HOLDING'.",
    "Supplied (HOLDING.ISHELDBY): Nullability (NULL) supplied by the database catalog from '{{schema}}.HOLDING'.",
    "Supplied (HOLDING.REFERSTO): Database type BigInt supplied by the database catalog from '{{schema}}.HOLDING'.",
    "Supplied (HOLDING.REFERSTO): Nullability (NULL) supplied by the database catalog from '{{schema}}.HOLDING'.",
    "Supplied (HOLDING.HASDESCRIPTION): Database type VarChar supplied by the database catalog from '{{schema}}.HOLDING'.",
    "Supplied (HOLDING.HASDESCRIPTION): Length 1024 supplied by the database catalog from '{{schema}}.HOLDING'.",
    "Supplied (HOLDING.HASDESCRIPTION): Nullability (NULL) supplied by the database catalog from '{{schema}}.HOLDING'.",
    "Supplied (HOLDING.HASCOUNT): Database type DoublePrecision supplied by the database catalog from '{{schema}}.HOLDING'.",
    "Supplied (HOLDING.HASCOUNT): Nullability (NULL) supplied by the database catalog from '{{schema}}.HOLDING'.",
    "Supplied (HOLDING): Primary key (HOLDINGID) supplied by the database catalog from '{{schema}}.HOLDING'.",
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
    "Supplied (PERSON): Table name 'PERSON' supplied by the database catalog.",
    "Supplied (PERSON): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PERSON.PERSONID): Database type BigInt supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.PERSONID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASPLACEOFBIRTH): Database type BigInt supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASPLACEOFBIRTH): Nullability (NULL) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASCITIZENSHIP): Database type BigInt supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASCITIZENSHIP): Nullability (NULL) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASGENDER): Database type VarChar supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASGENDER): Length 1024 supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASGENDER): Nullability (NULL) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASDATEOFBIRTH): Database type Timestamp supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASDATEOFBIRTH): Precision and scale (6, ) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASDATEOFBIRTH): Nullability (NULL) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASPERSONNAME): Database type VarChar supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASPERSONNAME): Length 1024 supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASPERSONNAME): Nullability (NULL) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASLASTNAME): Database type VarChar supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASLASTNAME): Length 1024 supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASLASTNAME): Nullability (NULL) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASFIRSTNAME): Database type VarChar supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASFIRSTNAME): Length 1024 supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASFIRSTNAME): Nullability (NULL) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASMIDDLENAMEORINITIAL): Database type VarChar supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASMIDDLENAMEORINITIAL): Length 1024 supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASMIDDLENAMEORINITIAL): Nullability (NULL) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON): Primary key (PERSONID) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Incompleteness (FINANCIALSERVICEACCOUNT): The catalog states the foreign key FK_FINANCIALSERVICEACCOUNT_ISMANAGEDBY_PERSON towards 'PERSON', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (FINANCIALSERVICEACCOUNT): The catalog states the foreign key FK_FINANCIALSERVICEACCOUNT_ISOWNEDBY_PERSON towards 'PERSON', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (HOLDING): The catalog states the foreign key FK_HOLDING_ISHELDBY_FINANCIALSERVICEACCOUNT towards 'FINANCIALSERVICEACCOUNT', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (HOLDING): The catalog states the foreign key FK_HOLDING_REFERSTO_LISTEDSECURITY towards 'LISTEDSECURITY', but the entity has no navigation property of that type; the relation is not generated."
  ]
}
```

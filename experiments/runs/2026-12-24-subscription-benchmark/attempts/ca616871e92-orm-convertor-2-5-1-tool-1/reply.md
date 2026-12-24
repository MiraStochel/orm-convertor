FILE: CORPORATION.cs | CSharpEntity
```csharp
namespace Fiben;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("CORPORATION", Schema = "{{schema}}")]
public class CORPORATION
{
    [Key]
    [Column(TypeName="bigint")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required long CORPORATIONID { get; set; }

    [Column(TypeName="bigint")]
    public long? ISCLASSIFIEDBY { get; set; }

    [Column(TypeName="bigint")]
    public long? ISDOMICILEDIN { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASTICKERSYMBOL { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASLEGALNAME { get; set; }

}
```

FILE: ELEMENTOFFINANCIALSTATEMENT.cs | CSharpEntity
```csharp
namespace Fiben;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ELEMENTOFFINANCIALSTATEMENT", Schema = "{{schema}}")]
public class ELEMENTOFFINANCIALSTATEMENT
{
    [Key]
    [Column(TypeName="bigint")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required long ELEMENTOFFINANCIALSTATEMENTID { get; set; }

    [Column(TypeName="bigint")]
    public long? HASMETRICYEARCALENDAR { get; set; }

    [Column(TypeName="date")]
    public DateOnly? HASMETRICSTARTDATE { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASDOCUMENTTYPE { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASMETRICENDQUARTER { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASUNIT { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? APPLICABLEPERIOD { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASUNIQUEIDENTIFIER { get; set; }

    [Column(TypeName="date")]
    public DateOnly? HASMETRICENDDATE { get; set; }

    [Column(TypeName="char")]
    [MaxLength(5)]
    public string? ISCOMPUTED { get; set; }

    [Column(TypeName="float")]
    public double? HASMETRICVALUE { get; set; }

    [Column(TypeName="bigint")]
    public long? HASMETRICYEARFISCAL { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASURL { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASMETRICCONTEXTDIMENSIONS { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASMETRICSTARTQUARTER { get; set; }

}
```

FILE: ELEMENTSOFFINANCIALREPORT.cs | CSharpEntity
```csharp
namespace Fiben;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ELEMENTSOFFINANCIALREPORT", Schema = "{{schema}}")]
public class ELEMENTSOFFINANCIALREPORT
{
    [Key]
    [Column(TypeName="bigint")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required long ELEMENTSOFFINANCIALREPORTID { get; set; }

    [Column(TypeName="bigint")]
    public long? ISMEMBEROF { get; set; }

}
```

FILE: EXPENSE.cs | CSharpEntity
```csharp
namespace Fiben;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("EXPENSE", Schema = "{{schema}}")]
public class EXPENSE
{
    [Key]
    [Column(TypeName="bigint")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required long EXPENSEID { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASNAME { get; set; }

}
```

FILE: FINANCIALREPORT.cs | CSharpEntity
```csharp
namespace Fiben;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("FINANCIALREPORT", Schema = "{{schema}}")]
public class FINANCIALREPORT
{
    [Key]
    [Column(TypeName="bigint")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required long FINANCIALREPORTID { get; set; }

    [Column(TypeName="bigint")]
    public long? ISPROVIDEDBY { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(1024)]
    public string? HASUNIQUEIDENTIFIER { get; set; }

}
```

FILE: Fiben137Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben137Query
{
public static IQueryable Fiben137(DbContext ctx)
{
    return ctx.Set<CORPORATION>()
        .Where(oOuterCorporation => ctx.Set<EXPENSE>().Join(ctx.Set<ELEMENTOFFINANCIALSTATEMENT>(), oExpense => oExpense.EXPENSEID, ElementOfFinancialStatement1 => ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID, (oExpense, ElementOfFinancialStatement1) => new { oExpense, ElementOfFinancialStatement1 }).Join(ctx.Set<ELEMENTSOFFINANCIALREPORT>(), t => t.ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID, ElementsOfFinancialReport1 => ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID, (t, ElementsOfFinancialReport1) => new { t.oExpense, t.ElementOfFinancialStatement1, ElementsOfFinancialReport1 }).Join(ctx.Set<FINANCIALREPORT>(), t => t.ElementsOfFinancialReport1.ISMEMBEROF, FinancialReport1 => FinancialReport1.FINANCIALREPORTID, (t, FinancialReport1) => new { t.oExpense, t.ElementOfFinancialStatement1, t.ElementsOfFinancialReport1, FinancialReport1 }).Join(ctx.Set<CORPORATION>(), t => t.FinancialReport1.ISPROVIDEDBY, oCorporation => oCorporation.CORPORATIONID, (t, oCorporation) => new { t.oExpense, t.ElementOfFinancialStatement1, t.ElementsOfFinancialReport1, t.FinancialReport1, oCorporation }).Where(t => t.ElementOfFinancialStatement1.APPLICABLEPERIOD == "yearly" && t.ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2015 && t.ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2015).GroupBy(t => t.oCorporation.HASLEGALNAME).Where(g => g.Average(t => t.ElementOfFinancialStatement1.HASMETRICVALUE) > 1.0E5d).Select(g => g.Key).Contains(oOuterCorporation.HASLEGALNAME) && oOuterCorporation.HASLEGALNAME != null)
        .GroupBy(oOuterCorporation => 1)
        .Select(g => new { AggResult1 = (int?)(g.Count(oOuterCorporation => oOuterCorporation.HASLEGALNAME != null)) })
        .DefaultIfEmpty()
        .Select(r => new { AggResult1 = r.AggResult1 ?? 0 });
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
    "Supplied (CORPORATION): Table name 'CORPORATION' supplied by the database catalog.",
    "Supplied (CORPORATION): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (CORPORATION.CORPORATIONID): Database type BigInt supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.CORPORATIONID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.ISCLASSIFIEDBY): Database type BigInt supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.ISCLASSIFIEDBY): Nullability (NULL) supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.ISDOMICILEDIN): Database type BigInt supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.ISDOMICILEDIN): Nullability (NULL) supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.HASTICKERSYMBOL): Database type VarChar supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.HASTICKERSYMBOL): Length 1024 supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.HASTICKERSYMBOL): Nullability (NULL) supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.HASLEGALNAME): Database type VarChar supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.HASLEGALNAME): Length 1024 supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.HASLEGALNAME): Nullability (NULL) supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION): Primary key (CORPORATIONID) supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT): Table name 'ELEMENTOFFINANCIALSTATEMENT' supplied by the database catalog.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.ELEMENTOFFINANCIALSTATEMENTID): Database type BigInt supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.ELEMENTOFFINANCIALSTATEMENTID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICYEARCALENDAR): Database type BigInt supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICYEARCALENDAR): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICSTARTDATE): Database type Date supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICSTARTDATE): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASDOCUMENTTYPE): Database type VarChar supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASDOCUMENTTYPE): Length 1024 supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASDOCUMENTTYPE): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICENDQUARTER): Database type VarChar supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICENDQUARTER): Length 1024 supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICENDQUARTER): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASUNIT): Database type VarChar supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASUNIT): Length 1024 supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASUNIT): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.APPLICABLEPERIOD): Database type VarChar supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.APPLICABLEPERIOD): Length 1024 supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.APPLICABLEPERIOD): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASUNIQUEIDENTIFIER): Database type VarChar supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASUNIQUEIDENTIFIER): Length 1024 supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASUNIQUEIDENTIFIER): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICENDDATE): Database type Date supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICENDDATE): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.ISCOMPUTED): Database type Char supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.ISCOMPUTED): Length 5 supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.ISCOMPUTED): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICVALUE): Database type DoublePrecision supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICVALUE): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICYEARFISCAL): Database type BigInt supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICYEARFISCAL): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASURL): Database type VarChar supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASURL): Length 1024 supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASURL): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICCONTEXTDIMENSIONS): Database type VarChar supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICCONTEXTDIMENSIONS): Length 1024 supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICCONTEXTDIMENSIONS): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICSTARTQUARTER): Database type VarChar supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICSTARTQUARTER): Length 1024 supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICSTARTQUARTER): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT): Primary key (ELEMENTOFFINANCIALSTATEMENTID) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTSOFFINANCIALREPORT): Table name 'ELEMENTSOFFINANCIALREPORT' supplied by the database catalog.",
    "Supplied (ELEMENTSOFFINANCIALREPORT): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ELEMENTSOFFINANCIALREPORT.ELEMENTSOFFINANCIALREPORTID): Database type BigInt supplied by the database catalog from '{{schema}}.ELEMENTSOFFINANCIALREPORT'.",
    "Supplied (ELEMENTSOFFINANCIALREPORT.ELEMENTSOFFINANCIALREPORTID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ELEMENTSOFFINANCIALREPORT'.",
    "Supplied (ELEMENTSOFFINANCIALREPORT.ISMEMBEROF): Database type BigInt supplied by the database catalog from '{{schema}}.ELEMENTSOFFINANCIALREPORT'.",
    "Supplied (ELEMENTSOFFINANCIALREPORT.ISMEMBEROF): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTSOFFINANCIALREPORT'.",
    "Supplied (ELEMENTSOFFINANCIALREPORT): Primary key (ELEMENTSOFFINANCIALREPORTID) supplied by the database catalog from '{{schema}}.ELEMENTSOFFINANCIALREPORT'.",
    "Supplied (EXPENSE): Table name 'EXPENSE' supplied by the database catalog.",
    "Supplied (EXPENSE): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (EXPENSE.EXPENSEID): Database type BigInt supplied by the database catalog from '{{schema}}.EXPENSE'.",
    "Supplied (EXPENSE.EXPENSEID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.EXPENSE'.",
    "Supplied (EXPENSE.HASNAME): Database type VarChar supplied by the database catalog from '{{schema}}.EXPENSE'.",
    "Supplied (EXPENSE.HASNAME): Length 1024 supplied by the database catalog from '{{schema}}.EXPENSE'.",
    "Supplied (EXPENSE.HASNAME): Nullability (NULL) supplied by the database catalog from '{{schema}}.EXPENSE'.",
    "Supplied (EXPENSE): Primary key (EXPENSEID) supplied by the database catalog from '{{schema}}.EXPENSE'.",
    "Supplied (FINANCIALREPORT): Table name 'FINANCIALREPORT' supplied by the database catalog.",
    "Supplied (FINANCIALREPORT): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (FINANCIALREPORT.FINANCIALREPORTID): Database type BigInt supplied by the database catalog from '{{schema}}.FINANCIALREPORT'.",
    "Supplied (FINANCIALREPORT.FINANCIALREPORTID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.FINANCIALREPORT'.",
    "Supplied (FINANCIALREPORT.ISPROVIDEDBY): Database type BigInt supplied by the database catalog from '{{schema}}.FINANCIALREPORT'.",
    "Supplied (FINANCIALREPORT.ISPROVIDEDBY): Nullability (NULL) supplied by the database catalog from '{{schema}}.FINANCIALREPORT'.",
    "Supplied (FINANCIALREPORT.HASUNIQUEIDENTIFIER): Database type VarChar supplied by the database catalog from '{{schema}}.FINANCIALREPORT'.",
    "Supplied (FINANCIALREPORT.HASUNIQUEIDENTIFIER): Length 1024 supplied by the database catalog from '{{schema}}.FINANCIALREPORT'.",
    "Supplied (FINANCIALREPORT.HASUNIQUEIDENTIFIER): Nullability (NULL) supplied by the database catalog from '{{schema}}.FINANCIALREPORT'.",
    "Supplied (FINANCIALREPORT): Primary key (FINANCIALREPORTID) supplied by the database catalog from '{{schema}}.FINANCIALREPORT'.",
    "Incompleteness (ELEMENTOFFINANCIALSTATEMENT): The catalog states the foreign key FK_ELEMENTSOFFINANCIALREPORT_ELEMENTOFFINANCIALSTATEMENT towards 'ELEMENTSOFFINANCIALREPORT', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (ELEMENTSOFFINANCIALREPORT): The catalog states the foreign key FK_ELEMENTSOFFINANCIALREPORT_ISMEMBEROF_FINANCIALREPORT towards 'FINANCIALREPORT', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (EXPENSE): The catalog states the foreign key FK_ELEMENTOFFINANCIALSTATEMENT_EXPENSE towards 'ELEMENTOFFINANCIALSTATEMENT', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (FINANCIALREPORT): The catalog states the foreign key FK_FINANCIALREPORT_ISPROVIDEDBY_CORPORATION towards 'CORPORATION', but the entity has no navigation property of that type; the relation is not generated."
  ]
}
```

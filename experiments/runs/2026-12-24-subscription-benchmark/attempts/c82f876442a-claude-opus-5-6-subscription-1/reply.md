FILE: CORPORATION.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("CORPORATION", Schema = "{{schema}}")]
public class CORPORATION
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long CORPORATIONID { get; set; }

    public long? ISCLASSIFIEDBY { get; set; }

    public long? ISDOMICILEDIN { get; set; }

    [MaxLength(1024)]
    public string? HASTICKERSYMBOL { get; set; }

    [MaxLength(1024)]
    public string? HASLEGALNAME { get; set; }
}
```

FILE: ELEMENTOFFINANCIALSTATEMENT.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("ELEMENTOFFINANCIALSTATEMENT", Schema = "{{schema}}")]
public class ELEMENTOFFINANCIALSTATEMENT
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long ELEMENTOFFINANCIALSTATEMENTID { get; set; }

    public long? HASMETRICYEARCALENDAR { get; set; }

    public DateOnly? HASMETRICSTARTDATE { get; set; }

    [MaxLength(1024)]
    public string? HASDOCUMENTTYPE { get; set; }

    [MaxLength(1024)]
    public string? HASMETRICENDQUARTER { get; set; }

    [MaxLength(1024)]
    public string? HASUNIT { get; set; }

    [MaxLength(1024)]
    public string? APPLICABLEPERIOD { get; set; }

    [MaxLength(1024)]
    public string? HASUNIQUEIDENTIFIER { get; set; }

    public DateOnly? HASMETRICENDDATE { get; set; }

    [Column(TypeName = "char(5)")]
    public string? ISCOMPUTED { get; set; }

    public double? HASMETRICVALUE { get; set; }

    public long? HASMETRICYEARFISCAL { get; set; }

    [MaxLength(1024)]
    public string? HASURL { get; set; }

    [MaxLength(1024)]
    public string? HASMETRICCONTEXTDIMENSIONS { get; set; }

    [MaxLength(1024)]
    public string? HASMETRICSTARTQUARTER { get; set; }
}
```

FILE: ELEMENTSOFFINANCIALREPORT.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("ELEMENTSOFFINANCIALREPORT", Schema = "{{schema}}")]
public class ELEMENTSOFFINANCIALREPORT
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long ELEMENTSOFFINANCIALREPORTID { get; set; }

    public long? ISMEMBEROF { get; set; }
}
```

FILE: EXPENSE.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("EXPENSE", Schema = "{{schema}}")]
public class EXPENSE
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long EXPENSEID { get; set; }

    [MaxLength(1024)]
    public string? HASNAME { get; set; }
}
```

FILE: FINANCIALREPORT.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("FINANCIALREPORT", Schema = "{{schema}}")]
public class FINANCIALREPORT
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long FINANCIALREPORTID { get; set; }

    public long? ISPROVIDEDBY { get; set; }

    [MaxLength(1024)]
    public string? HASUNIQUEIDENTIFIER { get; set; }
}
```

FILE: Fiben235.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben235Query
{
    public static IQueryable Fiben235(DbContext ctx)
    {
        return
            from oEXPENSE in ctx.Set<EXPENSE>()
            join oElement in ctx.Set<ELEMENTOFFINANCIALSTATEMENT>()
                on oEXPENSE.EXPENSEID equals oElement.ELEMENTOFFINANCIALSTATEMENTID
            join reportElement in ctx.Set<ELEMENTSOFFINANCIALREPORT>()
                on oElement.ELEMENTOFFINANCIALSTATEMENTID equals reportElement.ELEMENTSOFFINANCIALREPORTID
            join report in ctx.Set<FINANCIALREPORT>()
                on reportElement.ISMEMBEROF equals (long?)report.FINANCIALREPORTID
            join oCorporation in ctx.Set<CORPORATION>()
                on report.ISPROVIDEDBY equals (long?)oCorporation.CORPORATIONID
            where oElement.APPLICABLEPERIOD == "yearly"
                && oElement.HASMETRICYEARFISCAL >= 2019L
                && oElement.HASMETRICYEARFISCAL <= 2019L
                && oElement.HASMETRICVALUE > (
                    from oInnerEXPENSE in ctx.Set<EXPENSE>()
                    join innerElement in ctx.Set<ELEMENTOFFINANCIALSTATEMENT>()
                        on oInnerEXPENSE.EXPENSEID equals innerElement.ELEMENTOFFINANCIALSTATEMENTID
                    join innerReportElement in ctx.Set<ELEMENTSOFFINANCIALREPORT>()
                        on innerElement.ELEMENTOFFINANCIALSTATEMENTID equals innerReportElement.ELEMENTSOFFINANCIALREPORTID
                    join innerReport in ctx.Set<FINANCIALREPORT>()
                        on innerReportElement.ISMEMBEROF equals (long?)innerReport.FINANCIALREPORTID
                    join oInnerCorporation in ctx.Set<CORPORATION>()
                        on innerReport.ISPROVIDEDBY equals (long?)oInnerCorporation.CORPORATIONID
                    where innerElement.APPLICABLEPERIOD == "yearly"
                        && innerElement.HASMETRICYEARFISCAL >= 2014L
                        && innerElement.HASMETRICYEARFISCAL <= 2018L
                        // SQL equality never matches NULL names; C# equality would.
                        && oInnerCorporation.HASLEGALNAME != null
                        && oCorporation.HASLEGALNAME == oInnerCorporation.HASLEGALNAME
                    select innerElement.HASMETRICVALUE).Max()
            select new
            {
                oEXPENSE_hasMetricYearFiscal = oElement.HASMETRICYEARFISCAL,
                oEXPENSE_hasMetricValue = oElement.HASMETRICVALUE,
                oElementOfFinancialStatement_hasMetricStartQuarter = oElement.HASMETRICSTARTQUARTER,
                oCorporation_hasLegalName = oCorporation.HASLEGALNAME
            };
    }
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The user's email address, supplied automatically by the interface; ignored and not reproduced here",
    "Environment information supplied by the interface (working directory, platform, shell, OS version, current date, model name, general handling instructions); not used for the translation, except the model name for this report"
  ],
  "assumptions": [
    "The query method is named Fiben235 after the source query; its enclosing class is named Fiben235Query because C# does not allow a member to have the name of its enclosing type.",
    "The query is written in LINQ, so there is no SqlQuery file.",
    "The primary keys are not identity columns, so they are marked DatabaseGeneratedOption.None.",
    "The foreign keys are not modelled as navigation properties, because the input classes have none; the query uses explicit joins.",
    "An explicit non-null check on the inner HASLEGALNAME keeps the SQL semantics of the correlated equality, under which NULL names never match, since relational null semantics are off in the context.",
    "MAX over an empty set or over NULL values only yields NULL, and the comparison with it excludes the row, as in the source; this is kept by calling Max on a nullable double.",
    "Column names equal the property names, so only ISCOMPUTED carries a Column attribute, for its type char(5).",
    "The code was not compiled or run."
  ]
}
```
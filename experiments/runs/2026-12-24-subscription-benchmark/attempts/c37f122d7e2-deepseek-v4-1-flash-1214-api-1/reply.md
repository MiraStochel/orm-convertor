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

FILE: INDUSTRYSECTORCLASSIFIER.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("INDUSTRYSECTORCLASSIFIER", Schema = "{{schema}}")]
public class INDUSTRYSECTORCLASSIFIER
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long INDUSTRYSECTORCLASSIFIERID { get; set; }

    public long? ISDEFINEDBY { get; set; }

    [MaxLength(1024)]
    public string? HASUNIQUEIDENTIFIER { get; set; }

    [MaxLength(1024)]
    public string? HASDESCRIPTION { get; set; }

    [MaxLength(1024)]
    public string? HASNUMERICCODE { get; set; }

    [MaxLength(1024)]
    public string? HASFORMALNAME { get; set; }
}
```

FILE: REVENUE.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("REVENUE", Schema = "{{schema}}")]
public class REVENUE
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long REVENUEID { get; set; }

    [MaxLength(1024)]
    public string? HASNAME { get; set; }
}
```

FILE: Fiben232.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben232Query
{
    public static IQueryable Fiben232(DbContext ctx)
    {
        return from oRevenue in ctx.Set<REVENUE>()
               join ElementOfFinancialStatement1 in ctx.Set<ELEMENTOFFINANCIALSTATEMENT>()
                   on oRevenue.REVENUEID equals ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
               join ElementsOfFinancialReport1 in ctx.Set<ELEMENTSOFFINANCIALREPORT>()
                   on ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID equals ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
               join FinancialReport1 in ctx.Set<FINANCIALREPORT>()
                   on ElementsOfFinancialReport1.ISMEMBEROF equals (long?)FinancialReport1.FINANCIALREPORTID
               join oCorporation in ctx.Set<CORPORATION>()
                   on FinancialReport1.ISPROVIDEDBY equals (long?)oCorporation.CORPORATIONID
               join oIndustrySectorClassifier in ctx.Set<INDUSTRYSECTORCLASSIFIER>()
                   on oCorporation.ISCLASSIFIEDBY equals (long?)oIndustrySectorClassifier.INDUSTRYSECTORCLASSIFIERID
               where ElementOfFinancialStatement1.APPLICABLEPERIOD == "yearly"
                   && ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2019
                   && ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2019
                   && oIndustrySectorClassifier.HASFORMALNAME == "Services"
                   && ElementOfFinancialStatement1.HASMETRICVALUE >
                       (from oInnerRevenue in ctx.Set<REVENUE>()
                        join innerElementOfFinancialStatement1 in ctx.Set<ELEMENTOFFINANCIALSTATEMENT>()
                            on oInnerRevenue.REVENUEID equals innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
                        join innerElementsOfFinancialReport1 in ctx.Set<ELEMENTSOFFINANCIALREPORT>()
                            on innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID equals innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
                        join innerFinancialReport1 in ctx.Set<FINANCIALREPORT>()
                            on innerElementsOfFinancialReport1.ISMEMBEROF equals (long?)innerFinancialReport1.FINANCIALREPORTID
                        join oInnerCorporation in ctx.Set<CORPORATION>()
                            on innerFinancialReport1.ISPROVIDEDBY equals (long?)oInnerCorporation.CORPORATIONID
                        join oInnerIndustrySectorClassifier in ctx.Set<INDUSTRYSECTORCLASSIFIER>()
                            on oInnerCorporation.ISCLASSIFIEDBY equals (long?)oInnerIndustrySectorClassifier.INDUSTRYSECTORCLASSIFIERID
                        where oIndustrySectorClassifier.HASFORMALNAME == oInnerIndustrySectorClassifier.HASFORMALNAME
                            && innerElementOfFinancialStatement1.APPLICABLEPERIOD == "yearly"
                            && innerElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2018
                            && innerElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2018
                        select innerElementOfFinancialStatement1.HASMETRICVALUE).Average()
               select new
               {
                   oIndustrySectorClassifier_hasFormalName = oIndustrySectorClassifier.HASFORMALNAME,
                   oCorporation_hasLegalName = oCorporation.HASLEGALNAME,
                   oRevenue_hasMetricValue = ElementOfFinancialStatement1.HASMETRICVALUE
               };
    }
}
```

REPORT:
```json
{
  "model": "GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The literal placeholder {{schema}} is used as the schema in every Table annotation, as required.",
    "Primary keys are marked DatabaseGeneratedOption.None because the supplied tables declare no IDENTITY columns.",
    "The static class is named Fiben232Query so that the query method can retain the required name Fiben232.",
    "The correlated SQL AVG subquery is represented as a correlated LINQ Average over nullable doubles, preserving SQL AVG's null behavior.",
    "No explicit ordering is added because the source query has no ORDER BY and row order is not compared."
  ]
}
```
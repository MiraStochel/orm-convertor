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
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben235Query
{
    public static IQueryable Fiben235(DbContext ctx)
    {
        var query =
            from oEXPENSE in ctx.Set<EXPENSE>()
            join oElementOfFinancialStatement in ctx.Set<ELEMENTOFFINANCIALSTATEMENT>()
                on oEXPENSE.EXPENSEID equals oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
            join ElementsOfFinancialReport1 in ctx.Set<ELEMENTSOFFINANCIALREPORT>()
                on oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID equals ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
            join FinancialReport1 in ctx.Set<FINANCIALREPORT>()
                on ElementsOfFinancialReport1.ISMEMBEROF equals FinancialReport1.FINANCIALREPORTID
            join oCorporation in ctx.Set<CORPORATION>()
                on FinancialReport1.ISPROVIDEDBY equals oCorporation.CORPORATIONID
            where oElementOfFinancialStatement.APPLICABLEPERIOD == "yearly"
                && oElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2019
                && oElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2019
                && oElementOfFinancialStatement.HASMETRICVALUE >
                    (from oInnerEXPENSE in ctx.Set<EXPENSE>()
                     join innerElementOfFinancialStatement1 in ctx.Set<ELEMENTOFFINANCIALSTATEMENT>()
                         on oInnerEXPENSE.EXPENSEID equals innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
                     join innerElementsOfFinancialReport1 in ctx.Set<ELEMENTSOFFINANCIALREPORT>()
                         on innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID equals innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
                     join innerFinancialReport1 in ctx.Set<FINANCIALREPORT>()
                         on innerElementsOfFinancialReport1.ISMEMBEROF equals innerFinancialReport1.FINANCIALREPORTID
                     join oInnerCorporation in ctx.Set<CORPORATION>()
                         on innerFinancialReport1.ISPROVIDEDBY equals oInnerCorporation.CORPORATIONID
                     where innerElementOfFinancialStatement1.APPLICABLEPERIOD == "yearly"
                         && innerElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2014
                         && innerElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2018
                         && oCorporation.HASLEGALNAME == oInnerCorporation.HASLEGALNAME
                     select innerElementOfFinancialStatement1.HASMETRICVALUE).Max()
            select new
            {
                oEXPENSE_hasMetricYearFiscal = oElementOfFinancialStatement.HASMETRICYEARFISCAL,
                oEXPENSE_hasMetricValue = oElementOfFinancialStatement.HASMETRICVALUE,
                oElementOfFinancialStatement_hasMetricStartQuarter = oElementOfFinancialStatement.HASMETRICSTARTQUARTER,
                oCorporation_hasLegalName = oCorporation.HASLEGALNAME
            };

        return query;
    }
}
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The literal placeholder {{schema}} is used as the schema in every table annotation and is replaced by the caller before compilation.",
    "Primary keys are marked as not database-generated because the supplied table definitions contain no IDENTITY columns.",
    "NVARCHAR(1024) columns are represented with MaxLength(1024); ISCOMPUTED is explicitly mapped as char(5); DateOnly? and double? use the SQL Server provider's conventional date and float mappings.",
    "The query is expressed in LINQ so no raw-SQL SqlQuery file is required; direct comparisons rely on the stated relational null semantics being disabled, matching the SQL semantics.",
    "The projection uses an anonymous type returned through the non-generic IQueryable return type, with member names matching the required output fields."
  ]
}
```
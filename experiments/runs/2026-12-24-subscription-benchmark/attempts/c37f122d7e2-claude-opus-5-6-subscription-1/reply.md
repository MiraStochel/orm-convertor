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
    [Column("CORPORATIONID")]
    public long CORPORATIONID { get; set; }

    [Column("ISCLASSIFIEDBY")]
    public long? ISCLASSIFIEDBY { get; set; }

    [Column("ISDOMICILEDIN")]
    public long? ISDOMICILEDIN { get; set; }

    [Column("HASTICKERSYMBOL")]
    [MaxLength(1024)]
    public string? HASTICKERSYMBOL { get; set; }

    [Column("HASLEGALNAME")]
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
    [Column("ELEMENTOFFINANCIALSTATEMENTID")]
    public long ELEMENTOFFINANCIALSTATEMENTID { get; set; }

    [Column("HASMETRICYEARCALENDAR")]
    public long? HASMETRICYEARCALENDAR { get; set; }

    [Column("HASMETRICSTARTDATE", TypeName = "date")]
    public DateOnly? HASMETRICSTARTDATE { get; set; }

    [Column("HASDOCUMENTTYPE")]
    [MaxLength(1024)]
    public string? HASDOCUMENTTYPE { get; set; }

    [Column("HASMETRICENDQUARTER")]
    [MaxLength(1024)]
    public string? HASMETRICENDQUARTER { get; set; }

    [Column("HASUNIT")]
    [MaxLength(1024)]
    public string? HASUNIT { get; set; }

    [Column("APPLICABLEPERIOD")]
    [MaxLength(1024)]
    public string? APPLICABLEPERIOD { get; set; }

    [Column("HASUNIQUEIDENTIFIER")]
    [MaxLength(1024)]
    public string? HASUNIQUEIDENTIFIER { get; set; }

    [Column("HASMETRICENDDATE", TypeName = "date")]
    public DateOnly? HASMETRICENDDATE { get; set; }

    [Column("ISCOMPUTED", TypeName = "char(5)")]
    public string? ISCOMPUTED { get; set; }

    [Column("HASMETRICVALUE", TypeName = "float")]
    public double? HASMETRICVALUE { get; set; }

    [Column("HASMETRICYEARFISCAL")]
    public long? HASMETRICYEARFISCAL { get; set; }

    [Column("HASURL")]
    [MaxLength(1024)]
    public string? HASURL { get; set; }

    [Column("HASMETRICCONTEXTDIMENSIONS")]
    [MaxLength(1024)]
    public string? HASMETRICCONTEXTDIMENSIONS { get; set; }

    [Column("HASMETRICSTARTQUARTER")]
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
    [Column("ELEMENTSOFFINANCIALREPORTID")]
    public long ELEMENTSOFFINANCIALREPORTID { get; set; }

    [Column("ISMEMBEROF")]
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
    [Column("FINANCIALREPORTID")]
    public long FINANCIALREPORTID { get; set; }

    [Column("ISPROVIDEDBY")]
    public long? ISPROVIDEDBY { get; set; }

    [Column("HASUNIQUEIDENTIFIER")]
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
    [Column("INDUSTRYSECTORCLASSIFIERID")]
    public long INDUSTRYSECTORCLASSIFIERID { get; set; }

    [Column("ISDEFINEDBY")]
    public long? ISDEFINEDBY { get; set; }

    [Column("HASUNIQUEIDENTIFIER")]
    [MaxLength(1024)]
    public string? HASUNIQUEIDENTIFIER { get; set; }

    [Column("HASDESCRIPTION")]
    [MaxLength(1024)]
    public string? HASDESCRIPTION { get; set; }

    [Column("HASNUMERICCODE")]
    [MaxLength(1024)]
    public string? HASNUMERICCODE { get; set; }

    [Column("HASFORMALNAME")]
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
    [Column("REVENUEID")]
    public long REVENUEID { get; set; }

    [Column("HASNAME")]
    [MaxLength(1024)]
    public string? HASNAME { get; set; }
}
```

FILE: Fiben232.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben232Query
{
    public static IQueryable Fiben232(DbContext ctx)
    {
        return
            from oRevenue in ctx.Set<REVENUE>()
            join statement in ctx.Set<ELEMENTOFFINANCIALSTATEMENT>()
                on oRevenue.REVENUEID equals statement.ELEMENTOFFINANCIALSTATEMENTID
            join element in ctx.Set<ELEMENTSOFFINANCIALREPORT>()
                on statement.ELEMENTOFFINANCIALSTATEMENTID equals element.ELEMENTSOFFINANCIALREPORTID
            join report in ctx.Set<FINANCIALREPORT>()
                on element.ISMEMBEROF equals (long?)report.FINANCIALREPORTID
            join oCorporation in ctx.Set<CORPORATION>()
                on report.ISPROVIDEDBY equals (long?)oCorporation.CORPORATIONID
            join oIndustrySectorClassifier in ctx.Set<INDUSTRYSECTORCLASSIFIER>()
                on oCorporation.ISCLASSIFIEDBY equals (long?)oIndustrySectorClassifier.INDUSTRYSECTORCLASSIFIERID
            where statement.APPLICABLEPERIOD == "yearly"
                && statement.HASMETRICYEARFISCAL >= 2019L
                && statement.HASMETRICYEARFISCAL <= 2019L
                && oIndustrySectorClassifier.HASFORMALNAME == "Services"
                && statement.HASMETRICVALUE > (
                    from oInnerRevenue in ctx.Set<REVENUE>()
                    join innerStatement in ctx.Set<ELEMENTOFFINANCIALSTATEMENT>()
                        on oInnerRevenue.REVENUEID equals innerStatement.ELEMENTOFFINANCIALSTATEMENTID
                    join innerElement in ctx.Set<ELEMENTSOFFINANCIALREPORT>()
                        on innerStatement.ELEMENTOFFINANCIALSTATEMENTID equals innerElement.ELEMENTSOFFINANCIALREPORTID
                    join innerReport in ctx.Set<FINANCIALREPORT>()
                        on innerElement.ISMEMBEROF equals (long?)innerReport.FINANCIALREPORTID
                    join oInnerCorporation in ctx.Set<CORPORATION>()
                        on innerReport.ISPROVIDEDBY equals (long?)oInnerCorporation.CORPORATIONID
                    join oInnerIndustrySectorClassifier in ctx.Set<INDUSTRYSECTORCLASSIFIER>()
                        on oInnerCorporation.ISCLASSIFIEDBY equals (long?)oInnerIndustrySectorClassifier.INDUSTRYSECTORCLASSIFIERID
                    where oInnerIndustrySectorClassifier.HASFORMALNAME != null
                        && oIndustrySectorClassifier.HASFORMALNAME == oInnerIndustrySectorClassifier.HASFORMALNAME
                        && innerStatement.APPLICABLEPERIOD == "yearly"
                        && innerStatement.HASMETRICYEARFISCAL >= 2018L
                        && innerStatement.HASMETRICYEARFISCAL <= 2018L
                    select innerStatement.HASMETRICVALUE
                ).Average()
            select new
            {
                oIndustrySectorClassifier_hasFormalName = oIndustrySectorClassifier.HASFORMALNAME,
                oCorporation_hasLegalName = oCorporation.HASLEGALNAME,
                oRevenue_hasMetricValue = statement.HASMETRICVALUE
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
    "The interface supplied the user's email address; it was not used in the translation.",
    "The interface supplied a system prompt with agent instructions and environment details (working directory, platform, shell, OS version, model name, current date); only the model name was used, for this report."
  ],
  "assumptions": [
    "The code was neither compiled nor run; it was written from knowledge of Entity Framework Core alone.",
    "The query method keeps the name Fiben232; its class is named Fiben232Query because a C# member cannot have the name of its enclosing type.",
    "The keys are mapped with DatabaseGeneratedOption.None because the key columns are plain BIGINT columns without IDENTITY.",
    "The foreign keys are left as scalar properties without navigation properties, as in the input; the query joins explicitly.",
    "The column collations cannot be expressed with the permitted attributes and are not mapped; comparisons use the collation of the existing columns.",
    "The condition HASFORMALNAME != null in the subquery is an addition: it reproduces the SQL rule that NULL never equals NULL and is meant to keep EF Core from adding a null-compensating OR to the correlated comparison. It does not change the rows.",
    "Average() over double? is expected to translate to AVG and to give NULL for an empty set, so that the comparison excludes the row as in the source query.",
    "The query is written entirely in LINQ, so there is no SqlQuery file."
  ]
}
```
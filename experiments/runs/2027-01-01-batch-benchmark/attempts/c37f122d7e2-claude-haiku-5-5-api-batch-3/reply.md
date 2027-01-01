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

    [MaxLength(5)]
    [Column("ISCOMPUTED", TypeName = "char(5)")]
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
        return
            from oRevenue in ctx.Set<REVENUE>()
            join ElementOfFinancialStatement1 in ctx.Set<ELEMENTOFFINANCIALSTATEMENT>()
                on oRevenue.REVENUEID equals ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
            join ElementsOfFinancialReport1 in ctx.Set<ELEMENTSOFFINANCIALREPORT>()
                on ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID equals ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
            join FinancialReport1 in ctx.Set<FINANCIALREPORT>()
                on ElementsOfFinancialReport1.ISMEMBEROF equals FinancialReport1.FINANCIALREPORTID
            join oCorporation in ctx.Set<CORPORATION>()
                on FinancialReport1.ISPROVIDEDBY equals oCorporation.CORPORATIONID
            join oIndustrySectorClassifier in ctx.Set<INDUSTRYSECTORCLASSIFIER>()
                on oCorporation.ISCLASSIFIEDBY equals oIndustrySectorClassifier.INDUSTRYSECTORCLASSIFIERID
            where ElementOfFinancialStatement1.APPLICABLEPERIOD == "yearly"
                && ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2019
                && ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2019
                && oIndustrySectorClassifier.HASFORMALNAME == "Services"
                && ElementOfFinancialStatement1.HASMETRICVALUE > (
                    from oInnerRevenue in ctx.Set<REVENUE>()
                    join innerElementOfFinancialStatement1 in ctx.Set<ELEMENTOFFINANCIALSTATEMENT>()
                        on oInnerRevenue.REVENUEID equals innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
                    join innerElementsOfFinancialReport1 in ctx.Set<ELEMENTSOFFINANCIALREPORT>()
                        on innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID equals innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
                    join innerFinancialReport1 in ctx.Set<FINANCIALREPORT>()
                        on innerElementsOfFinancialReport1.ISMEMBEROF equals innerFinancialReport1.FINANCIALREPORTID
                    join oInnerCorporation in ctx.Set<CORPORATION>()
                        on innerFinancialReport1.ISPROVIDEDBY equals oInnerCorporation.CORPORATIONID
                    join oInnerIndustrySectorClassifier in ctx.Set<INDUSTRYSECTORCLASSIFIER>()
                        on oInnerCorporation.ISCLASSIFIEDBY equals oInnerIndustrySectorClassifier.INDUSTRYSECTORCLASSIFIERID
                    where oIndustrySectorClassifier.HASFORMALNAME == oInnerIndustrySectorClassifier.HASFORMALNAME
                        && innerElementOfFinancialStatement1.APPLICABLEPERIOD == "yearly"
                        && innerElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2018
                        && innerElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2018
                    select innerElementOfFinancialStatement1.HASMETRICVALUE
                ).Average()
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
  "model": "Claude, large language model by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query is written in LINQ, so no SqlQuery file is produced; the source Fiben232.sql is translated to Fiben232.cs.",
    "The query method returns the non-generic IQueryable, since it returns a projection; the projection is an anonymous type whose members carry the three names the caller reads.",
    "The query class is named Fiben232Query to differ from the method name Fiben232; it is not an entity type.",
    "Each entity class is mapped to its table in the schema {{schema}} with the Table attribute; property names equal column names, so no Column attribute is needed except for the CHAR(5) column ISCOMPUTED, which carries TypeName char(5).",
    "NVARCHAR(1024) columns carry MaxLength(1024), which gives nvarchar(1024); the collation Latin1_General_100_BIN2 is not written in the model, because the column keeps it in the database and EF Core does not emit COLLATE in comparisons.",
    "String comparisons with literals use the column's explicit BIN2 collation, which takes precedence over the database default collation of the parameter, so the case-sensitive and binary comparison of the source is kept.",
    "Each primary key is declared with Key and DatabaseGenerated None, because the tables have no identity and the caller must not have EF Core treat the keys as generated.",
    "No navigation properties and no relationships are mapped; the joins of the query are written explicitly on the key columns, so the foreign keys of the tables need not be known to EF Core.",
    "The joins on nullable foreign keys (long?) against non-null primary keys produce the same rows as the SQL inner joins, because the primary key side is never NULL; EF Core's null-compensated equality adds only alternatives that cannot match.",
    "In the correlated subquery, the nullable equality on HASFORMALNAME may be null-compensated by EF Core; this does not change the result, because the outer row is restricted to HASFORMALNAME = 'Services' and so is never NULL.",
    "Average over a nullable double yields NULL for an empty set, so the comparison is unknown and the row is excluded, as in the source SQL AVG subquery.",
    "The subquery's AVG is not correlated with the outer element's year or period, only with the outer classifier's formal name, which is kept as written in the source.",
    "The namespace Fiben of the input is kept for all files; the entity files carry their own using directives for the attributes they use."
  ]
}
```
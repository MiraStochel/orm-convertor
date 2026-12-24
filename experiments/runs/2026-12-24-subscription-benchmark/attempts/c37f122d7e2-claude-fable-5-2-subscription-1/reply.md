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
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben232Query
{
    public static IQueryable Fiben232(DbContext ctx)
    {
        IQueryable<REVENUE> revenues = ctx.Set<REVENUE>();
        IQueryable<ELEMENTOFFINANCIALSTATEMENT> statements = ctx.Set<ELEMENTOFFINANCIALSTATEMENT>();
        IQueryable<ELEMENTSOFFINANCIALREPORT> reportElements = ctx.Set<ELEMENTSOFFINANCIALREPORT>();
        IQueryable<FINANCIALREPORT> reports = ctx.Set<FINANCIALREPORT>();
        IQueryable<CORPORATION> corporations = ctx.Set<CORPORATION>();
        IQueryable<INDUSTRYSECTORCLASSIFIER> classifiers = ctx.Set<INDUSTRYSECTORCLASSIFIER>();

        var query =
            from oRevenue in revenues
            join ElementOfFinancialStatement1 in statements
                on oRevenue.REVENUEID equals ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
            join ElementsOfFinancialReport1 in reportElements
                on ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID equals ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
            join FinancialReport1 in reports
                on ElementsOfFinancialReport1.ISMEMBEROF equals (long?)FinancialReport1.FINANCIALREPORTID
            join oCorporation in corporations
                on FinancialReport1.ISPROVIDEDBY equals (long?)oCorporation.CORPORATIONID
            join oIndustrySectorClassifier in classifiers
                on oCorporation.ISCLASSIFIEDBY equals (long?)oIndustrySectorClassifier.INDUSTRYSECTORCLASSIFIERID
            where ElementOfFinancialStatement1.APPLICABLEPERIOD == "yearly"
                && ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2019L
                && ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2019L
                && oIndustrySectorClassifier.HASFORMALNAME == "Services"
                && ElementOfFinancialStatement1.HASMETRICVALUE >
                    (from oInnerRevenue in revenues
                     join innerElementOfFinancialStatement1 in statements
                         on oInnerRevenue.REVENUEID equals innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
                     join innerElementsOfFinancialReport1 in reportElements
                         on innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID equals innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
                     join innerFinancialReport1 in reports
                         on innerElementsOfFinancialReport1.ISMEMBEROF equals (long?)innerFinancialReport1.FINANCIALREPORTID
                     join oInnerCorporation in corporations
                         on innerFinancialReport1.ISPROVIDEDBY equals (long?)oInnerCorporation.CORPORATIONID
                     join oInnerIndustrySectorClassifier in classifiers
                         on oInnerCorporation.ISCLASSIFIEDBY equals (long?)oInnerIndustrySectorClassifier.INDUSTRYSECTORCLASSIFIERID
                     where oIndustrySectorClassifier.HASFORMALNAME == oInnerIndustrySectorClassifier.HASFORMALNAME
                         && innerElementOfFinancialStatement1.APPLICABLEPERIOD == "yearly"
                         && innerElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2018L
                         && innerElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2018L
                     select innerElementOfFinancialStatement1.HASMETRICVALUE).Average()
            select new
            {
                oIndustrySectorClassifier_hasFormalName = oIndustrySectorClassifier.HASFORMALNAME,
                oCorporation_hasLegalName = oCorporation.HASLEGALNAME,
                oRevenue_hasMetricValue = ElementOfFinancialStatement1.HASMETRICVALUE
            };

        return query;
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder supplied by the interface containing the user's email address - ignored and not used in the translation",
    "An environment block supplied by the interface (working directory, platform, shell, OS version, current date, model name) - used only to name the model in this report, otherwise ignored"
  ],
  "assumptions": [
    "The query is written in LINQ, so there is no SqlQuery file.",
    "The static class is named Fiben232Query because C# does not allow a method to share the name of its enclosing class; the method keeps the query name Fiben232.",
    "The method returns the non-generic IQueryable over an anonymous type whose members are oIndustrySectorClassifier_hasFormalName (string?), oCorporation_hasLegalName (string?) and oRevenue_hasMetricValue (double?), in that order.",
    "No navigation properties or relationships are mapped; the foreign keys of the database are expressed only as explicit joins, as in the source SQL.",
    "All primary keys are mapped with DatabaseGeneratedOption.None, since the BIGINT key columns are not identity columns.",
    "ISCOMPUTED is mapped as char(5), the DATE columns as DateOnly? with type date, and HASMETRICVALUE as double? with type float.",
    "The correlated comparison of HASFORMALNAME uses the C# null semantics of EF Core, which may add an 'OR both IS NULL' branch to the SQL. The outer query also requires HASFORMALNAME = 'Services', so the outer value is never NULL in a returned row and the rows are the same as in the source.",
    "Average over double? returns NULL for an empty or all-NULL group, and the '>' comparison with NULL filters the row out, as in the source SQL.",
    "String literals are compared under the BIN2 collation of the columns, exactly as in the source, because EF Core adds no collation clause.",
    "The code was not compiled or run, as the rules forbid running code."
  ]
}
```
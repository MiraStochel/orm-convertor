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
        IQueryable<EXPENSE> expenses = ctx.Set<EXPENSE>();
        IQueryable<ELEMENTOFFINANCIALSTATEMENT> elements = ctx.Set<ELEMENTOFFINANCIALSTATEMENT>();
        IQueryable<ELEMENTSOFFINANCIALREPORT> elementsOfReport = ctx.Set<ELEMENTSOFFINANCIALREPORT>();
        IQueryable<FINANCIALREPORT> financialReports = ctx.Set<FINANCIALREPORT>();
        IQueryable<CORPORATION> corporations = ctx.Set<CORPORATION>();

        var query =
            from oEXPENSE in expenses
            join oElementOfFinancialStatement in elements
                on oEXPENSE.EXPENSEID equals oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
            join ElementsOfFinancialReport1 in elementsOfReport
                on oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID equals ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
            join FinancialReport1 in financialReports
                on ElementsOfFinancialReport1.ISMEMBEROF equals FinancialReport1.FINANCIALREPORTID
            join oCorporation in corporations
                on FinancialReport1.ISPROVIDEDBY equals oCorporation.CORPORATIONID
            where oElementOfFinancialStatement.APPLICABLEPERIOD == "yearly"
                && oElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2019
                && oElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2019
                && oElementOfFinancialStatement.HASMETRICVALUE > (
                    from oInnerEXPENSE in expenses
                    join innerElementOfFinancialStatement1 in elements
                        on oInnerEXPENSE.EXPENSEID equals innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
                    join innerElementsOfFinancialReport1 in elementsOfReport
                        on innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID equals innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
                    join innerFinancialReport1 in financialReports
                        on innerElementsOfFinancialReport1.ISMEMBEROF equals innerFinancialReport1.FINANCIALREPORTID
                    join oInnerCorporation in corporations
                        on innerFinancialReport1.ISPROVIDEDBY equals oInnerCorporation.CORPORATIONID
                    where innerElementOfFinancialStatement1.APPLICABLEPERIOD == "yearly"
                        && innerElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2014
                        && innerElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2018
                        && oCorporation.HASLEGALNAME != null
                        && oInnerCorporation.HASLEGALNAME != null
                        && oCorporation.HASLEGALNAME == oInnerCorporation.HASLEGALNAME
                    select innerElementOfFinancialStatement1.HASMETRICVALUE
                ).Max()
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
  "model": "Claude, an AI model by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace of the input, Fiben, is kept for the entity and query files.",
    "Every entity class maps to the table with the same name in {{schema}} through [Table(..., Schema = \"{{schema}}\")]; property names equal column names, so no [Column] names are needed.",
    "Each primary key is a single column; it carries [Key] and [DatabaseGenerated(DatabaseGeneratedOption.None)] so that EF Core does not treat the bigint keys as identity columns.",
    "Nullable string columns use [MaxLength(1024)] to match NVARCHAR(1024); ISCOMPUTED (CHAR(5)) uses [Column(TypeName = \"char(5)\")]. Column collations (Latin1_General_100_BIN2) are not mapped; comparisons use the collation of the database columns.",
    "No navigation properties and no relationship configuration are added; the entity classes carry only the scalar properties, and the joins are written explicitly in the query.",
    "The source Fiben235.sql is translated into LINQ, not into FromSqlRaw, so no SqlQuery file is produced.",
    "The query class is named Fiben235Query because a static class cannot share its name with the method Fiben235 inside it.",
    "The method returns the non-generic IQueryable because the result is a projection to an anonymous type; the members carry the four names required by the caller, in the order of the source select list.",
    "Joins between a nullable foreign key (long?) and a non-nullable key (long) are written as in the source; the compiler takes the nullable type for the join key, and EF Core produces the same inner-join condition.",
    "With relational null semantics off, EF Core expands == between two nullable strings to include NULL = NULL matches, which the source SQL (=) does not have. The translation therefore adds explicit IS NOT NULL checks on both HASLEGALNAME operands in the correlated subquery, so that only non-null equal names match, as in the source.",
    "The scalar subquery MAX(HASMETRICVALUE) is written as a LINQ Max over a correlated subquery; an empty or all-NULL set yields NULL, and the comparison with NULL excludes the row, as in the source.",
    "String constants ('yearly') are compared with == against non-null constants, which EF Core translates to plain SQL equality without null expansion.",
    "The DATE columns map to DateOnly and the FLOAT column maps to double, the defaults of EF Core 10 for these CLR types.",
    "The query runs without tracking, since it returns a projection; the caller adds no configuration, so the translation relies on the provider defaults only."
  ]
}
```
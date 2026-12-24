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
    [Column("EXPENSEID")]
    public long EXPENSEID { get; set; }

    [Column("HASNAME")]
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
    [Column("FINANCIALREPORTID")]
    public long FINANCIALREPORTID { get; set; }

    [Column("ISPROVIDEDBY")]
    public long? ISPROVIDEDBY { get; set; }

    [Column("HASUNIQUEIDENTIFIER")]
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
        IQueryable<ELEMENTOFFINANCIALSTATEMENT> statements = ctx.Set<ELEMENTOFFINANCIALSTATEMENT>();
        IQueryable<ELEMENTSOFFINANCIALREPORT> reportElements = ctx.Set<ELEMENTSOFFINANCIALREPORT>();
        IQueryable<FINANCIALREPORT> reports = ctx.Set<FINANCIALREPORT>();
        IQueryable<CORPORATION> corporations = ctx.Set<CORPORATION>();

        return
            from oEXPENSE in expenses
            join oElementOfFinancialStatement in statements
                on oEXPENSE.EXPENSEID equals oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
            join ElementsOfFinancialReport1 in reportElements
                on oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID equals ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
            join FinancialReport1 in reports
                on ElementsOfFinancialReport1.ISMEMBEROF equals (long?)FinancialReport1.FINANCIALREPORTID
            join oCorporation in corporations
                on FinancialReport1.ISPROVIDEDBY equals (long?)oCorporation.CORPORATIONID
            where oElementOfFinancialStatement.APPLICABLEPERIOD == "yearly"
                && oElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2019
                && oElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2019
                && oElementOfFinancialStatement.HASMETRICVALUE > (
                    from oInnerEXPENSE in expenses
                    join innerElementOfFinancialStatement1 in statements
                        on oInnerEXPENSE.EXPENSEID equals innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
                    join innerElementsOfFinancialReport1 in reportElements
                        on innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID equals innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
                    join innerFinancialReport1 in reports
                        on innerElementsOfFinancialReport1.ISMEMBEROF equals (long?)innerFinancialReport1.FINANCIALREPORTID
                    join oInnerCorporation in corporations
                        on innerFinancialReport1.ISPROVIDEDBY equals (long?)oInnerCorporation.CORPORATIONID
                    where innerElementOfFinancialStatement1.APPLICABLEPERIOD == "yearly"
                        && innerElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2014
                        && innerElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2018
                        && oCorporation.HASLEGALNAME != null
                        && oInnerCorporation.HASLEGALNAME != null
                        && oCorporation.HASLEGALNAME == oInnerCorporation.HASLEGALNAME
                    select innerElementOfFinancialStatement1.HASMETRICVALUE).Max()
            select new
            {
                oEXPENSE_hasMetricYearFiscal = oElementOfFinancialStatement.HASMETRICYEARFISCAL,
                oEXPENSE_hasMetricValue = oElementOfFinancialStatement.HASMETRICVALUE,
                oElementOfFinancialStatement_hasMetricStartQuarter = oElementOfFinancialStatement.HASMETRICSTARTQUARTER,
                oCorporation_hasLegalName = oCorporation.HASLEGALNAME
            };
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "An automatically attached account note containing the user's e-mail address; ignored and not used in the translation.",
    "An environment description from the interface (working directory, platform, shell, OS version, current date, model name); ignored except for the model name reported above."
  ],
  "assumptions": [
    "The query is written in LINQ, so there is no SqlQuery file.",
    "The query method Fiben235 sits in a static class named Fiben235Query, because a C# method cannot carry the name of its enclosing class.",
    "The method returns the non-generic IQueryable over an anonymous type whose members are named oEXPENSE_hasMetricYearFiscal (long?), oEXPENSE_hasMetricValue (double?), oElementOfFinancialStatement_hasMetricStartQuarter (string?) and oCorporation_hasLegalName (string?), in that order.",
    "Relational null semantics are off, so EF Core would treat two NULL legal names as equal. The explicit '!= null' checks on both HASLEGALNAME columns restore the T-SQL meaning of the source, where NULL = NULL matches no row.",
    "When the correlated subquery finds no row, MAX returns NULL and the comparison '>' is not true, both in the source SQL and in the translated LINQ (lifted comparison on double?).",
    "The string literal 'yearly' is sent as an nvarchar literal and compared under the column's collation Latin1_General_100_BIN2, as in the source.",
    "The column collation cannot be expressed with data annotations and is not mapped; this does not matter because the translation creates no table and comparisons use the collation of the existing columns.",
    "No navigation properties or relationships are mapped, because the input classes have none; the joins are written explicitly on the key columns as in the source SQL.",
    "The primary keys are marked DatabaseGeneratedOption.None because the tables have no IDENTITY columns; this does not affect the query.",
    "ISCOMPUTED is mapped with TypeName 'char(5)', the date columns with 'date' and HASMETRICVALUE with 'float', to match the existing columns.",
    "The entity sets are held in local IQueryable variables and reused inside the correlated subquery; EF Core inlines them as query roots."
  ]
}
```
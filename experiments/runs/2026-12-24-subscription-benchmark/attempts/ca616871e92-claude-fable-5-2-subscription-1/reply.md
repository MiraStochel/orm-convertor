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
using System;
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

FILE: Fiben137.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben137Query
{
    public static IQueryable Fiben137(DbContext ctx)
    {
        // Inner query: legal names of corporations whose average yearly expense value in fiscal 2015 exceeds 1.0E5.
        var legalNames =
            from oExpense in ctx.Set<EXPENSE>()
            join ElementOfFinancialStatement1 in ctx.Set<ELEMENTOFFINANCIALSTATEMENT>()
                on oExpense.EXPENSEID equals ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
            join ElementsOfFinancialReport1 in ctx.Set<ELEMENTSOFFINANCIALREPORT>()
                on ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID equals ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
            join FinancialReport1 in ctx.Set<FINANCIALREPORT>()
                on ElementsOfFinancialReport1.ISMEMBEROF equals (long?)FinancialReport1.FINANCIALREPORTID
            join oCorporation in ctx.Set<CORPORATION>()
                on FinancialReport1.ISPROVIDEDBY equals (long?)oCorporation.CORPORATIONID
            where ElementOfFinancialStatement1.APPLICABLEPERIOD == "yearly"
                && ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2015
                && ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2015
            group ElementOfFinancialStatement1.HASMETRICVALUE by oCorporation.HASLEGALNAME into g
            where g.Average() > 1.0E5
            select g.Key;

        // Outer query: COUNT(HASLEGALNAME) over the corporations whose legal name is in the inner result.
        // A NULL name never satisfies IN, so the null guard keeps the SQL semantics, and every remaining
        // row has a non-null name, so COUNT(*) equals COUNT(HASLEGALNAME).
        // DefaultIfEmpty keeps the single result row of an ungrouped aggregate when nothing matches (count 0).
        return ctx.Set<CORPORATION>()
            .Where(oOuterCorporation => oOuterCorporation.HASLEGALNAME != null
                && legalNames.Contains(oOuterCorporation.HASLEGALNAME))
            .GroupBy(oOuterCorporation => 1)
            .Select(g => (int?)g.Count())
            .DefaultIfEmpty()
            .Select(n => new { AggResult1 = n ?? 0 });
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
    "A system reminder supplied by the interface with the user's e-mail address: ignored and not reproduced.",
    "A system prompt supplied by the interface with environment details (working directory, platform, shell, OS version, current date) and file-handling notes: ignored.",
    "The model identity given in that system prompt: used only to fill the \"model\" field of this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of EF Core 10 and its SQL Server provider.",
    "The query is written in LINQ only, so there is no SqlQuery file.",
    "The source query is an ungrouped aggregate and always returns exactly one row, also when no corporation matches. The LINQ query groups by a constant and applies DefaultIfEmpty with a coalesce to 0, so it returns one row with AggResult1 = 0 in that case.",
    "AggResult1 is an int, because T-SQL COUNT returns int.",
    "COUNT(HASLEGALNAME) is translated as a row count behind an explicit HASLEGALNAME != null guard. A NULL name never satisfies IN, so every counted row has a non-null name and the result is the same.",
    "String comparisons (= 'yearly', IN, GROUP BY) use the column collation Latin1_General_100_BIN2 on the server, as in the source; the query specifies no collation.",
    "The static class is named Fiben137Query because a C# class cannot contain a method with its own name; the method keeps the query name Fiben137. It returns the non-generic IQueryable because the projection is an anonymous type with the member AggResult1.",
    "The input classes have no navigation properties, so none were added and the foreign keys of the database are not modelled; the query joins explicitly on the same columns as the source SQL.",
    "Primary keys are marked DatabaseGeneratedOption.None because the tables have no identity columns; this does not affect the query.",
    "NVARCHAR(1024) columns are mapped with MaxLength(1024), ISCOMPUTED as char(5), the DATE columns as date on DateOnly?, and HASMETRICVALUE as float on double?.",
    "The schema is written as the placeholder {{schema}} in every Table attribute, to be replaced before compilation."
  ]
}
```
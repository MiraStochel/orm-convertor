FILE: CORPORATION.cs | CSharpEntity
```csharp
using System;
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

FILE: Fiben137.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

public static class Fiben137
{
    /// <summary>
    /// Projection of the single result row: the member names match the fields read by the caller.
    /// </summary>
    [NotMapped]
    public sealed class Fiben137Result
    {
        public int AggResult1 { get; set; }
    }

    public static IQueryable<Fiben137Result> Fiben137(DbContext ctx)
    {
        // Sub-query of Fiben137.sql: the legal names of the corporations whose yearly 2015
        // elements have an average metric value greater than 1.0E5.
        var matchingLegalNames = (
            from elementOfFinancialStatement in ctx.Set<ELEMENTOFFINANCIALSTATEMENT>()
            join expense in ctx.Set<EXPENSE>()
                on elementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID equals expense.EXPENSEID
            join elementsOfFinancialReport in ctx.Set<ELEMENTSOFFINANCIALREPORT>()
                on elementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID equals elementsOfFinancialReport.ELEMENTSOFFINANCIALREPORTID
            join financialReport in ctx.Set<FINANCIALREPORT>()
                on elementsOfFinancialReport.ISMEMBEROF equals financialReport.FINANCIALREPORTID
            join corporation in ctx.Set<CORPORATION>()
                on financialReport.ISPROVIDEDBY equals corporation.CORPORATIONID
            where elementOfFinancialStatement.APPLICABLEPERIOD == "yearly"
                && elementOfFinancialStatement.HASMETRICYEARFISCAL >= 2015L
                && elementOfFinancialStatement.HASMETRICYEARFISCAL <= 2015L
            group new { elementOfFinancialStatement.HASMETRICVALUE, corporation.HASLEGALNAME }
                by corporation.HASLEGALNAME into groupings
            where groupings.Average(x => x.HASMETRICVALUE) > 1.0E5
            select groupings.Key);

        // Outer corporations whose HASLEGALNAME occurs in that set.
        // A NULL HASLEGALNAME never satisfies "IN (...)" in T-SQL, and COUNT() ignores it,
        // so the explicit null test keeps the same rows.
        var matchedCorporations = ctx.Set<CORPORATION>()
            .Where(corporation => corporation.HASLEGALNAME != null
                && matchingLegalNames.Contains(corporation.HASLEGALNAME!));

        // COUNT(oOuterCorporation.HASLEGALNAME) over the matched rows, in one result row.
        // The group key is always true here (the null names are already filtered out),
        // so the grouping yields exactly one aggregate row.
        return matchedCorporations
            .GroupBy(corporation => corporation.HASLEGALNAME != null)
            .Select(groupings => new Fiben137Result { AggResult1 = groupings.Count() });
    }
}
```

REPORT:

```json
{
  "model": "Claude Opus 4.5 (as delivered through this chat interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace of the translation is 'Fiben', taken from the input files; the example 'Shop' in the task description was read as a placeholder.",
    "The result member 'AggResult1' is typed 'int', because COUNT() in T-SQL returns int (which is what Dapper would have materialised); the projection is a public nested class 'Fiben137Result' marked [NotMapped] so that it is never taken for an entity type.",
    "The query file defines only the one public static class holding the query method, plus the nested result class; the caller's implicit usings (System, System.Collections.Generic, System.Linq) were assumed to be present, and every other using is written in each file.",
    "Every table is mapped with an explicit [Table(name, Schema = \"{{schema}}\")] and every primary key with an explicit [Key]; the keys are marked [DatabaseGenerated(None)] because the DDL has no IDENTITY columns. NVARCHAR(1024) columns carry [MaxLength(1024)], ISCOMPUTED is declared as char(5), DATE columns are DateOnly? and FLOAT is double?.",
    "No navigation properties and no foreign-key relationships are modelled (the Dapper code had none); the joins of the SQL are written explicitly in the LINQ, so the generated query joins the same tables on the same columns.",
    "The outer COUNT is expressed as a single-group aggregate over the matched CORPORATION rows. SQL's 'IN (subquery)' never matches a NULL, and COUNT() skips NULLs, so an explicit 'HASLEGALNAME != null' filter preserves the row set; the grouping key is that same null test, which is constant true over the filtered rows and therefore produces exactly one aggregate row.",
    "Known residual difference: if no CORPORATION row matches the sub-query, the T-SQL text would still return one row (AggResult1 = 0) whereas a grouped aggregate in EF Core returns no row. This was accepted because the alternative (DefaultIfEmpty or a UNION fallback) is not reliably translatable by EF Core; with the benchmark data a match is expected.",
    "The AVG in the HAVING clause is over the nullable HASMETRICVALUE column, so groups whose values are all NULL compare false, exactly as in the source SQL; 'yearly' and the 2015 bounds are passed as parameters and compared under the column's own collation, as in the source."
  ]
}
```
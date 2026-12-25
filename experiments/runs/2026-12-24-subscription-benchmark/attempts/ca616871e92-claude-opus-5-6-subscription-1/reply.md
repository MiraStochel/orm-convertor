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
    // Result shape of the query; not an entity type.
    public class Fiben137Row
    {
        public int AggResult1 { get; set; }
    }

    // Written as SQL because an aggregate without GROUP BY always returns one row,
    // even over an empty input, which a LINQ GroupBy on a constant does not.
    private const string Sql = """
        SELECT COUNT(oOuterCorporation.HASLEGALNAME) AS AggResult1
        FROM [{{schema}}].[CORPORATION] oOuterCorporation
        WHERE oOuterCorporation.HASLEGALNAME IN (
            SELECT oCorporation.HASLEGALNAME AS oCorporation_hasLegalName
            FROM [{{schema}}].[EXPENSE] oExpense
            INNER JOIN [{{schema}}].[ELEMENTOFFINANCIALSTATEMENT] ElementOfFinancialStatement1 ON oExpense.EXPENSEID = ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
            INNER JOIN [{{schema}}].[ELEMENTSOFFINANCIALREPORT] ElementsOfFinancialReport1 ON ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
            INNER JOIN [{{schema}}].[FINANCIALREPORT] FinancialReport1 ON ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID
            INNER JOIN [{{schema}}].[CORPORATION] oCorporation ON FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID
            WHERE ElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
              AND ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2015
              AND ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2015
            GROUP BY oCorporation.HASLEGALNAME
            HAVING AVG(ElementOfFinancialStatement1.HASMETRICVALUE) > 1.0E5)
        """;

    public static IQueryable Fiben137(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Fiben137Row>(Sql);
    }
}
```

FILE: Fiben137.sql | SqlQuery
```sql
SELECT COUNT(oOuterCorporation.HASLEGALNAME) AS AggResult1
FROM [{{schema}}].[CORPORATION] oOuterCorporation
WHERE oOuterCorporation.HASLEGALNAME IN (
    SELECT oCorporation.HASLEGALNAME AS oCorporation_hasLegalName
    FROM [{{schema}}].[EXPENSE] oExpense
    INNER JOIN [{{schema}}].[ELEMENTOFFINANCIALSTATEMENT] ElementOfFinancialStatement1 ON oExpense.EXPENSEID = ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
    INNER JOIN [{{schema}}].[ELEMENTSOFFINANCIALREPORT] ElementsOfFinancialReport1 ON ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
    INNER JOIN [{{schema}}].[FINANCIALREPORT] FinancialReport1 ON ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID
    INNER JOIN [{{schema}}].[CORPORATION] oCorporation ON FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID
    WHERE ElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
      AND ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2015
      AND ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2015
    GROUP BY oCorporation.HASLEGALNAME
    HAVING AVG(ElementOfFinancialStatement1.HASMETRICVALUE) > 1.0E5)
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system prompt from the interface (Claude Agent SDK / Claude Code) with environment details: working directory, platform, shell, operating system version, current date, model name, general handling rules and a note on output speed. Not used for the translation, apart from the model name in this report.",
    "A context reminder from the interface containing the user's email address. Not used."
  ],
  "assumptions": [
    "Fiben137 is written as SQL through Database.SqlQueryRaw instead of LINQ from ctx.Set<TEntity>(): the source is an aggregate without GROUP BY and always returns exactly one row (0 when nothing matches), while the LINQ form GroupBy(constant).Select(Count) returns no row over an empty input.",
    "The result class Fiben137Row is nested in the static query class of the query file; it is a result shape, not an entity type, and is not registered by the caller.",
    "AggResult1 is an int, because COUNT returns INT in T-SQL.",
    "The placeholder {{schema}} is replaced in all files, including the C# string literal, before compilation, and the real schema name contains no curly brace or closing square bracket. The schema and table names are bracketed in the SQL.",
    "The static class is named Fiben137Query and its method Fiben137, so that the method keeps the name of the query.",
    "Key values are not generated by the database (the columns are not IDENTITY), so the keys are marked DatabaseGeneratedOption.None.",
    "The foreign keys of the database are not modelled as navigation properties, because the input classes have none and the query does not need them.",
    "The column collations are not stated in the entity classes, since attributes cannot express them and no schema is generated; the comparisons use the collations of the existing columns.",
    "The code was neither compiled nor run."
  ]
}
```
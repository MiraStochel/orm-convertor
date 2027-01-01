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
    [MaxLength(5)]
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

namespace Fiben;

public static class Fiben137Query
{
    public sealed class Fiben137Result
    {
        public int AggResult1 { get; set; }
    }

    public static IQueryable Fiben137(DbContext ctx)
    {
        const string sql = @"SELECT COUNT(oOuterCorporation.HASLEGALNAME) AS AggResult1
FROM {{schema}}.CORPORATION oOuterCorporation
WHERE oOuterCorporation.HASLEGALNAME IN (
    SELECT oCorporation.HASLEGALNAME AS oCorporation_hasLegalName
    FROM {{schema}}.EXPENSE oExpense
    INNER JOIN {{schema}}.ELEMENTOFFINANCIALSTATEMENT ElementOfFinancialStatement1 ON oExpense.EXPENSEID=ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
    INNER JOIN {{schema}}.ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1 ON ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID=ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
    INNER JOIN {{schema}}.FINANCIALREPORT FinancialReport1 ON ElementsOfFinancialReport1.ISMEMBEROF=FinancialReport1.FINANCIALREPORTID
    INNER JOIN {{schema}}.CORPORATION oCorporation ON FinancialReport1.ISPROVIDEDBY=oCorporation.CORPORATIONID
    WHERE ElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
      AND ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2015
      AND ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2015
    GROUP BY oCorporation.HASLEGALNAME
    HAVING AVG(ElementOfFinancialStatement1.HASMETRICVALUE) > 1.0E5)";

        return ctx.Database.SqlQueryRaw<Fiben137Result>(sql);
    }
}
```

FILE: Fiben137.sql | SqlQuery
```sql
SELECT COUNT(oOuterCorporation.HASLEGALNAME) AS AggResult1
FROM {{schema}}.CORPORATION oOuterCorporation
WHERE oOuterCorporation.HASLEGALNAME IN (
    SELECT oCorporation.HASLEGALNAME AS oCorporation_hasLegalName
    FROM {{schema}}.EXPENSE oExpense
    INNER JOIN {{schema}}.ELEMENTOFFINANCIALSTATEMENT ElementOfFinancialStatement1 ON oExpense.EXPENSEID=ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
    INNER JOIN {{schema}}.ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1 ON ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID=ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
    INNER JOIN {{schema}}.FINANCIALREPORT FinancialReport1 ON ElementsOfFinancialReport1.ISMEMBEROF=FinancialReport1.FINANCIALREPORTID
    INNER JOIN {{schema}}.CORPORATION oCorporation ON FinancialReport1.ISPROVIDEDBY=oCorporation.CORPORATIONID
    WHERE ElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
      AND ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2015
      AND ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2015
    GROUP BY oCorporation.HASLEGALNAME
    HAVING AVG(ElementOfFinancialStatement1.HASMETRICVALUE) > 1.0E5)
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact model version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace Fiben of the input is kept in every entity and query file.",
    "Every table annotation uses Schema = \"{{schema}}\"; the SQL text appears both in the SqlQuery file and as a string constant in Fiben137.cs, with {{schema}} in both.",
    "Primary keys are marked [Key] and [DatabaseGenerated(DatabaseGeneratedOption.None)], since the DDL declares no identity column.",
    "NVARCHAR(1024) columns are mapped with [MaxLength(1024)]; the CHAR(5) column ISCOMPUTED is mapped with TypeName char(5) and MaxLength 5; DATE columns map to DateOnly by the default EF Core mapping; FLOAT maps to double.",
    "Column names equal property names, so no [Column] name is needed. The collations of the columns are left to the database and are not repeated in the mapping.",
    "No navigation properties are added: the input has none, and the foreign keys of the DDL are not mapped by convention, since no property matches a principal key name.",
    "Fiben137 returns one row with AggResult1 even when nothing matches, as a scalar COUNT does. A LINQ GroupBy would return zero rows in that case, so the query is executed as the source SQL through ctx.Database.SqlQueryRaw<Fiben137Result>, with the result class nested in the static query class.",
    "The nested result class Fiben137Result is not in an entity file, so the caller does not register it as an entity type.",
    "The method returns the non-generic IQueryable, which the required form permits for a projection; the query is deferred and not run by the method.",
    "The SQL text is kept as the source wrote it, so comparisons, the inner joins, the grouping and the HAVING clause keep their source semantics under the database's BIN2 column collations.",
    "The translation was not compiled or run; no tool was used to check it."
  ]
}
```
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

FILE: Fiben137Result.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[NotMapped]
public class Fiben137Result
{
    public int AggResult1 { get; set; }
}
```

FILE: Fiben137.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben137Query
{
    public static IQueryable<Fiben137Result> Fiben137(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Fiben137Result>(
            """
            SELECT COUNT(oOuterCorporation.HASLEGALNAME) AS AggResult1
            FROM [{{schema}}].[CORPORATION] oOuterCorporation
            WHERE oOuterCorporation.HASLEGALNAME IN (
                SELECT oCorporation.HASLEGALNAME AS oCorporation_hasLegalName
                FROM [{{schema}}].[EXPENSE] oExpense
                INNER JOIN [{{schema}}].[ELEMENTOFFINANCIALSTATEMENT] ElementOfFinancialStatement1 ON oExpense.EXPENSEID=ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
                INNER JOIN [{{schema}}].[ELEMENTSOFFINANCIALREPORT] ElementsOfFinancialReport1 ON ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID=ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
                INNER JOIN [{{schema}}].[FINANCIALREPORT] FinancialReport1 ON ElementsOfFinancialReport1.ISMEMBEROF=FinancialReport1.FINANCIALREPORTID
                INNER JOIN [{{schema}}].[CORPORATION] oCorporation ON FinancialReport1.ISPROVIDEDBY=oCorporation.CORPORATIONID
                WHERE ElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
                  AND ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2015
                  AND ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2015
                GROUP BY oCorporation.HASLEGALNAME
                HAVING AVG(ElementOfFinancialStatement1.HASMETRICVALUE) > 1.0E5)
            """);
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
    INNER JOIN [{{schema}}].[ELEMENTOFFINANCIALSTATEMENT] ElementOfFinancialStatement1 ON oExpense.EXPENSEID=ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
    INNER JOIN [{{schema}}].[ELEMENTSOFFINANCIALREPORT] ElementsOfFinancialReport1 ON ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID=ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
    INNER JOIN [{{schema}}].[FINANCIALREPORT] FinancialReport1 ON ElementsOfFinancialReport1.ISMEMBEROF=FinancialReport1.FINANCIALREPORTID
    INNER JOIN [{{schema}}].[CORPORATION] oCorporation ON FinancialReport1.ISPROVIDEDBY=oCorporation.CORPORATIONID
    WHERE ElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
      AND ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2015
      AND ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2015
    GROUP BY oCorporation.HASLEGALNAME
    HAVING AVG(ElementOfFinancialStatement1.HASMETRICVALUE) > 1.0E5)
```

REPORT:

```json
{
  "model": "Claude (Anthropic), exact version not stated",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace Fiben of the input is kept, since the input has one.",
    "Fiben137 is translated as raw SQL through Database.SqlQueryRaw<Fiben137Result>, not as LINQ. A LINQ form using GroupBy on a constant returns no row when nothing matches, whereas the source COUNT without GROUP BY always returns one row (value 0). The raw form keeps the source statement exactly.",
    "Fiben137Result is an extra entity-file class marked [NotMapped], so the caller does not register it as an entity type. The translation relies on Entity Framework Core 8 or later supporting SqlQueryRaw with an unmapped result type.",
    "AggResult1 is typed int because SQL Server COUNT returns int; the column alias AggResult1 matches the property name.",
    "The query class is named Fiben137Query because a class and a method cannot both be named Fiben137 inside the same namespace.",
    "The SQL text is stored in Fiben137.sql and again as a raw string literal in Fiben137.cs. The C# code does not read the .sql file.",
    "Table names are written as [{{schema}}].[TABLE] in every SQL text and in every [Table] attribute, with Schema = \"{{schema}}\" on each entity.",
    "Every entity has [Key] with [DatabaseGenerated(DatabaseGeneratedOption.None)], because the primary keys are not identity columns.",
    "Column types are mapped through attributes: NVARCHAR(1024) as string with [MaxLength(1024)]; CHAR(5) as [Column(TypeName = \"char(5)\")] with [MaxLength(5)]; DATE as DateOnly?, which EF Core maps to date by default; FLOAT as double?, which EF Core maps to float by default; BIGINT as long or long?.",
    "The input classes have no navigation properties, so no relationships are declared. The foreign keys of the database are not mapped, and no fluent configuration is used.",
    "The Latin1_General_100_BIN2 collation of the columns is not declared in the model; the database applies it when the SQL compares values.",
    "No tool, search, file access or outside source was used, and no context beyond this message was supplied."
  ]
}
```
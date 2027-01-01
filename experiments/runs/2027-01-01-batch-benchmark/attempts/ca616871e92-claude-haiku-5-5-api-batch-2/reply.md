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

public static class Fiben137Queries
{
    public static IQueryable<Fiben137Result> Fiben137(DbContext ctx)
    {
        const string sql = """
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

        return ctx.Database.SqlQueryRaw<Fiben137Result>(sql);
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
  "model": "Claude (Anthropic), large language model; exact version not stated",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes keep the namespace Fiben of the input. Each is mapped with [Table] carrying Schema = \"{{schema}}\", [Key] with [DatabaseGenerated(DatabaseGeneratedOption.None)] on the primary key (the DDL has no identity), and [MaxLength(1024)] on the NVARCHAR(1024) columns. ISCOMPUTED is CHAR(5) and is mapped with [Column(TypeName = \"char(5)\")] and [MaxLength(5)].",
    "No navigation properties and no foreign-key properties were added, so the entity classes carry no relationships. The foreign keys of the database are not mapped and no fluent configuration is used.",
    "The column collation Latin1_General_100_BIN2 is not declared in the entity classes; it is taken from the database, which the comparisons in the query use.",
    "The query asks for a single row with the count. A LINQ translation would yield zero rows instead of one row with count 0 when nothing matches, so the query is written as SQL through Database.SqlQueryRaw<Fiben137Result>, following the allowance for SQL queries through EF Core. Its SQL is the source SQL with the schema bracketed and the same aliases, joins, predicates, grouping and HAVING clause.",
    "Fiben137Result is an entity-file class marked [NotMapped] that holds the AggResult1 column as int. It is not registered as an entity type. The translation assumes that Entity Framework Core 10 accepts an unmapped, NotMapped result type in SqlQueryRaw<T>.",
    "The query class is named Fiben137Queries because a static class cannot share the name of its method Fiben137.",
    "The method takes only DbContext ctx, since the source Fiben137 query has no parameters. It returns IQueryable<Fiben137Result> without executing the query.",
    "The SQL text is embedded as a raw string literal in the query file and also provided as the separate SqlQuery file with the same text. The SqlQuery file is documentation and is not loaded by the C# code.",
    "The IN, COUNT, GROUP BY and HAVING semantics, including NULL handling, are those of the source SQL executed by SQL Server 2022 with the stated session settings, because the SQL is passed through unchanged."
  ]
}
```
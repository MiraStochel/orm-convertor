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

    [Column("HASMETRICSTARTDATE")]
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

    [Column("HASMETRICENDDATE")]
    public DateOnly? HASMETRICENDDATE { get; set; }

    [Column("ISCOMPUTED", TypeName = "char(5)")]
    [MaxLength(5)]
    public string? ISCOMPUTED { get; set; }

    [Column("HASMETRICVALUE")]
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
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben137Query
{
    public sealed class Result
    {
        public int AggResult1 { get; set; }
    }

    public static IQueryable Fiben137(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Result>(
            """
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
            """);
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
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query is executed as raw T-SQL through Database.SqlQueryRaw to preserve the exact SQL Server NULL, IN, grouping, and aggregate semantics; the corresponding SQL statement is supplied as a SqlQuery file.",
    "AggResult1 is projected as Int32 because T-SQL COUNT returns int.",
    "The schema placeholder is kept exactly as {{schema}} in every table annotation and SQL statement.",
    "Primary keys are marked as not database-generated because the supplied tables define no identity columns.",
    "Column types, lengths, and nullability are taken from the supplied database definition; ISCOMPUTED is mapped as char(5)."
  ]
}
```
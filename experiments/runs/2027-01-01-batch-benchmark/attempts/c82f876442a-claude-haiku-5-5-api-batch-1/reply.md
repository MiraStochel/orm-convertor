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

FILE: Fiben235.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben235Query
{
    public sealed class Row
    {
        public long? oEXPENSE_hasMetricYearFiscal { get; set; }

        public double? oEXPENSE_hasMetricValue { get; set; }

        public string? oElementOfFinancialStatement_hasMetricStartQuarter { get; set; }

        public string? oCorporation_hasLegalName { get; set; }
    }

    public static IQueryable<Row> Fiben235(DbContext ctx)
    {
        return
            from oEXPENSE in ctx.Set<EXPENSE>()
            join oElementOfFinancialStatement in ctx.Set<ELEMENTOFFINANCIALSTATEMENT>()
                on oEXPENSE.EXPENSEID equals oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
            join ElementsOfFinancialReport1 in ctx.Set<ELEMENTSOFFINANCIALREPORT>()
                on oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID equals ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
            join FinancialReport1 in ctx.Set<FINANCIALREPORT>()
                on ElementsOfFinancialReport1.ISMEMBEROF equals (long?)FinancialReport1.FINANCIALREPORTID
            join oCorporation in ctx.Set<CORPORATION>()
                on FinancialReport1.ISPROVIDEDBY equals (long?)oCorporation.CORPORATIONID
            where oElementOfFinancialStatement.APPLICABLEPERIOD == "yearly"
                && oElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2019
                && oElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2019
                && oElementOfFinancialStatement.HASMETRICVALUE > (
                    from oInnerEXPENSE in ctx.Set<EXPENSE>()
                    join innerElementOfFinancialStatement1 in ctx.Set<ELEMENTOFFINANCIALSTATEMENT>()
                        on oInnerEXPENSE.EXPENSEID equals innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
                    join innerElementsOfFinancialReport1 in ctx.Set<ELEMENTSOFFINANCIALREPORT>()
                        on innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID equals innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
                    join innerFinancialReport1 in ctx.Set<FINANCIALREPORT>()
                        on innerElementsOfFinancialReport1.ISMEMBEROF equals (long?)innerFinancialReport1.FINANCIALREPORTID
                    join oInnerCorporation in ctx.Set<CORPORATION>()
                        on innerFinancialReport1.ISPROVIDEDBY equals (long?)oInnerCorporation.CORPORATIONID
                    where innerElementOfFinancialStatement1.APPLICABLEPERIOD == "yearly"
                        && innerElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2014
                        && innerElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2018
                        && oCorporation.HASLEGALNAME != null
                        && oInnerCorporation.HASLEGALNAME != null
                        && oCorporation.HASLEGALNAME == oInnerCorporation.HASLEGALNAME
                    select innerElementOfFinancialStatement1.HASMETRICVALUE
                ).Max()
            select new Row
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
  "model": "Claude (Anthropic); exact model version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input namespace Fiben is kept for all files, since the input has one.",
    "Every table is mapped with [Table(name, Schema = \"{{schema}}\")]; the property names equal the column names, so no [Column] name attribute is needed.",
    "Each primary key column is marked [Key] and [DatabaseGenerated(DatabaseGeneratedOption.None)], because the DDL declares no IDENTITY.",
    "NVARCHAR(1024) columns map to string? with [MaxLength(1024)]; ISCOMPUTED CHAR(5) maps to string? with [MaxLength(5)] and [Column(TypeName = \"char(5)\")]; DATE columns map to DateOnly? and FLOAT to double?, which are the default mappings.",
    "No navigation properties and no fluent configuration are used, so the foreign keys of the DDL are not mapped as EF Core relationships; the joins are written explicitly in LINQ.",
    "The source query is written in LINQ, not as SQL, so no SqlQuery file is produced; the source Fiben235.sql is translated into the query file Fiben235.cs.",
    "The source query is written with query syntax; its correlated MAX subquery is nested in the outer where clause, so it can reference the outer oCorporation range variable.",
    "Relational null semantics are off, so the SQL equality oCorporation.HASLEGALNAME = oInnerCorporation.HASLEGALNAME is written with explicit IS NOT NULL guards; this reproduces SQL's three-valued logic, in which a NULL name never matches.",
    "Join keys of differing nullability are aligned with a (long?) cast on the non-nullable side; this does not change the matched rows, since the non-nullable side is a primary key that is never NULL.",
    "The result is a projection into a nested public class Row inside the static class Fiben235Query, with the four member names of the input; the static class is named Fiben235Query because a member cannot share the name of its enclosing type.",
    "The projection returns IQueryable<Row> and does not run the query; no tracking or AsNoTracking is configured, which is irrelevant for a projection.",
    "The Max over the subquery is a double?, so an empty subquery yields NULL and the outer comparison is false, matching the SQL behaviour where the comparison is unknown and the row is dropped."
  ]
}
```
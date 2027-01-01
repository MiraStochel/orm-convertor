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

    public string? HASTICKERSYMBOL { get; set; }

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

    public string? HASDOCUMENTTYPE { get; set; }

    public string? HASMETRICENDQUARTER { get; set; }

    public string? HASUNIT { get; set; }

    public string? APPLICABLEPERIOD { get; set; }

    public string? HASUNIQUEIDENTIFIER { get; set; }

    public DateOnly? HASMETRICENDDATE { get; set; }

    public string? ISCOMPUTED { get; set; }

    public double? HASMETRICVALUE { get; set; }

    public long? HASMETRICYEARFISCAL { get; set; }

    public string? HASURL { get; set; }

    public string? HASMETRICCONTEXTDIMENSIONS { get; set; }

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

    public string? HASUNIQUEIDENTIFIER { get; set; }
}
```

FILE: Fiben235.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben235Queries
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
        return from oEXPENSE in ctx.Set<EXPENSE>()
               join oElementOfFinancialStatement in ctx.Set<ELEMENTOFFINANCIALSTATEMENT>()
                   on oEXPENSE.EXPENSEID equals oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
               join ElementsOfFinancialReport1 in ctx.Set<ELEMENTSOFFINANCIALREPORT>()
                   on oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID equals ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
               join FinancialReport1 in ctx.Set<FINANCIALREPORT>()
                   on ElementsOfFinancialReport1.ISMEMBEROF equals FinancialReport1.FINANCIALREPORTID
               join oCorporation in ctx.Set<CORPORATION>()
                   on FinancialReport1.ISPROVIDEDBY equals oCorporation.CORPORATIONID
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
                             on innerElementsOfFinancialReport1.ISMEMBEROF equals innerFinancialReport1.FINANCIALREPORTID
                         join oInnerCorporation in ctx.Set<CORPORATION>()
                             on innerFinancialReport1.ISPROVIDEDBY equals oInnerCorporation.CORPORATIONID
                         where innerElementOfFinancialStatement1.APPLICABLEPERIOD == "yearly"
                               && innerElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2014
                               && innerElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2018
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
  "model": "Claude (Anthropic); exact model version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes keep the namespace Fiben of the input; the query file uses the same namespace so it can reference the entity types without usings.",
    "Entities are mapped with [Table(..., Schema = \"{{schema}}\")], [Key] on the primary key and [DatabaseGenerated(DatabaseGeneratedOption.None)] on the key, since the keys are not identity columns. Column names equal property names, so no [Column] attributes are needed. Column types are left to the CLR-to-SQL Server defaults; this affects only schema generation, which the caller does not perform.",
    "No navigation properties are declared, so the model has no relationships; all joins are written in LINQ, following the joins of the source SQL.",
    "Anonymous types cannot be the return type of a public method, so the projection is a nested public class Row inside the static class Fiben235Queries. The class name differs from the method name Fiben235, which C# forbids within one type. Row is not an entity type, and the caller does not register it.",
    "The row members are named exactly as the source aliases (oEXPENSE_hasMetricYearFiscal, oEXPENSE_hasMetricValue, oElementOfFinancialStatement_hasMetricStartQuarter, oCorporation_hasLegalName) with types long?, double?, string? and string?, matching the nullable column types.",
    "The correlated scalar subquery is written as a LINQ subquery whose result is Max(), which is translated to a scalar SQL subquery. It references the outer oCorporation, as the source does. If the subquery yields no rows or only NULL values, MAX returns NULL, and the comparison with HASMETRICVALUE is NULL, so the row is excluded, as in the source.",
    "The inner joins of the subquery on EXPENSE and the other tables are kept, so the subquery keeps the same existence conditions as the source.",
    "Equality comparisons are plain SQL equality because relational null semantics are off; NULL keys and NULL strings do not match, as in the source SQL. The column collation Latin1_General_100_BIN2 applies to the SQL comparisons, including the HASLEGALNAME comparison, exactly as in the source.",
    "The literal 'yearly' and the year bounds are kept as constants, and the method takes only DbContext ctx, as the caller passes no other argument.",
    "The query is written in LINQ and not as FromSqlRaw, so no SqlQuery file is produced.",
    "The row order is not compared, so the query has no OrderBy.",
    "No lazy-loading, no conventions and no configuration are used; the model comes only from the attributes and the default conventions."
  ]
}
```
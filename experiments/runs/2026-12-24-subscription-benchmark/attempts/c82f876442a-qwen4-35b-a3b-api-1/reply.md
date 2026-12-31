FILE: CORPORATION.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("CORPORATION", Schema = "{{schema}}")]
public class CORPORATION
{
    [Key]
    [Column("CORPORATIONID")]
    public long CORPORATIONID { get; set; }

    [Column("ISCLASSIFIEDBY")]
    public long? ISCLASSIFIEDBY { get; set; }

    [Column("ISDOMICILEDIN")]
    public long? ISDOMICILEDIN { get; set; }

    [MaxLength(1024)]
    [Column("HASTICKERSYMBOL")]
    public string? HASTICKERSYMBOL { get; set; }

    [MaxLength(1024)]
    [Column("HASLEGALNAME")]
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
    [Column("ELEMENTOFFINANCIALSTATEMENTID")]
    public long ELEMENTOFFINANCIALSTATEMENTID { get; set; }

    [Column("HASMETRICYEARCALENDAR")]
    public long? HASMETRICYEARCALENDAR { get; set; }

    [Column("HASMETRICSTARTDATE")]
    public DateOnly? HASMETRICSTARTDATE { get; set; }

    [MaxLength(1024)]
    [Column("HASDOCUMENTTYPE")]
    public string? HASDOCUMENTTYPE { get; set; }

    [MaxLength(1024)]
    [Column("HASMETRICENDQUARTER")]
    public string? HASMETRICENDQUARTER { get; set; }

    [MaxLength(1024)]
    [Column("HASUNIT")]
    public string? HASUNIT { get; set; }

    [MaxLength(1024)]
    [Column("APPLICABLEPERIOD")]
    public string? APPLICABLEPERIOD { get; set; }

    [MaxLength(1024)]
    [Column("HASUNIQUEIDENTIFIER")]
    public string? HASUNIQUEIDENTIFIER { get; set; }

    [Column("HASMETRICENDDATE")]
    public DateOnly? HASMETRICENDDATE { get; set; }

    [Column("ISCOMPUTED")]
    public string? ISCOMPUTED { get; set; }

    [Column("HASMETRICVALUE")]
    public double? HASMETRICVALUE { get; set; }

    [Column("HASMETRICYEARFISCAL")]
    public long? HASMETRICYEARFISCAL { get; set; }

    [MaxLength(1024)]
    [Column("HASURL")]
    public string? HASURL { get; set; }

    [MaxLength(1024)]
    [Column("HASMETRICCONTEXTDIMENSIONS")]
    public string? HASMETRICCONTEXTDIMENSIONS { get; set; }

    [MaxLength(1024)]
    [Column("HASMETRICSTARTQUARTER")]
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
    [Column("EXPENSEID")]
    public long EXPENSEID { get; set; }

    [MaxLength(1024)]
    [Column("HASNAME")]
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
    [Column("FINANCIALREPORTID")]
    public long FINANCIALREPORTID { get; set; }

    [Column("ISPROVIDEDBY")]
    public long? ISPROVIDEDBY { get; set; }

    [MaxLength(1024)]
    [Column("HASUNIQUEIDENTIFIER")]
    public string? HASUNIQUEIDENTIFIER { get; set; }
}
```

FILE: Fiben235.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public class Fiben235Row
{
    public long? oEXPENSE_hasMetricYearFiscal { get; set; }

    public double? oEXPENSE_hasMetricValue { get; set; }

    public string? oElementOfFinancialStatement_hasMetricStartQuarter { get; set; }

    public string? oCorporation_hasLegalName { get; set; }
}

public static class Fiben235
{
    public static IQueryable<Fiben235Row> Fiben235(DbContext ctx)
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
                                  && oInnerCorporation.HASLEGALNAME == oCorporation.HASLEGALNAME
                            select innerElementOfFinancialStatement1.HASMETRICVALUE).Max()
               select new Fiben235Row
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
  "model": "Anthropic Claude assistant (the model I identify as; the exact version string is not exposed to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "No tool, web access, file access or external context was used; everything comes from the message.",
    "The query is expressed in LINQ, so no SqlQuery file is needed.",
    "Every entity carries [Table(\"<name>\", Schema = \"{{schema}}\")] so all tables resolve in the {{schema}} schema; the literal {{schema}} is replaced before compilation as instructed.",
    "Table and column names are identical to the property names of the input classes, so [Column] annotations only restate those names; no renaming was necessary.",
    "The primary key of each table is declared with [Key] on the *ID column, since EF Core conventions would not pick those names up as keys. No [DatabaseGenerated] is set because the DDL shows no IDENTITY or default on those columns.",
    "NVARCHAR(1024) columns are mapped as string? with [MaxLength(1024)]; CHAR(5) ISCOMPUTED is mapped as plain string? (the length is irrelevant for reads and no schema validation is performed).",
    "DATE columns are mapped as DateOnly? (EF Core's SQL Server provider maps DateOnly to date), matching the input's DateOnly? properties.",
    "FLOAT is mapped as double? and BIGINT as long / long?, as in the input.",
    "No navigation properties and no relationships were added: the input classes have none, and the SQL joins are reproduced with explicit LINQ joins on the key columns. The database foreign keys are therefore not part of the EF model, which does not change the rows returned.",
    "The source SQL has no parameters ('yearly', 2019, 2014, 2018 are literals), so the method takes only DbContext ctx and is named Fiben235, like its query; the enclosing static class is also named Fiben235 and the projection type Fiben235Row.",
    "The projection is returned as IQueryable<Fiben235Row>, a public class in the query file (not an entity file, so the caller does not register it), whose four members are named exactly oEXPENSE_hasMetricYearFiscal, oEXPENSE_hasMetricValue, oElementOfFinancialStatement_hasMetricStartQuarter, oCorporation_hasLegalName, with the same types as the source columns; an anonymous type could not be used as a declared return type.",
    "Join keys that are nullable in the database (ISMEMBEROF, ISPROVIDEDBY) are compared with the non-nullable referenced keys; the C# join infers the nullable key type and EF Core emits the same INNER JOIN ... ON equality, so rows with NULL keys are excluded exactly as in the source SQL.",
    "String comparisons (APPLICABLEPERIOD = 'yearly', HASLEGALNAME = HASLEGALNAME) use ==, which with relational null semantics off translates to plain SQL = against the columns (and their Latin1_General_100_BIN2 collation), as in the source.",
    "The correlated MAX subquery is kept as a scalar subquery in the WHERE clause; when it has no inner rows it yields NULL and the > comparison removes the row, which is what the source SQL does too.",
    "The method only builds and returns the IQueryable; it does not execute it, and no DbContext, configuration or connection string is provided."
  ]
}
```
FILE: CORPORATION.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("{{schema}}.CORPORATION")]
public class CORPORATION
{
    [Key]
    [Column("CORPORATIONID")]
    public long CORPORATIONID { get; set; }

    [Column("ISCLASSIFIEDBY")]
    public long? ISCLASSIFIEDBY { get; set; }

    [Column("ISDOMICILEDIN")]
    public long? ISDOMICILEDIN { get; set; }

    [Column("HASTICKERSYMBOL")]
    public string? HASTICKERSYMBOL { get; set; }

    [Column("HASLEGALNAME")]
    public string? HASLEGALNAME { get; set; }
}
```

FILE: ELEMENTOFFINANCIALSTATEMENT.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("{{schema}}.ELEMENTOFFINANCIALSTATEMENT")]
public class ELEMENTOFFINANCIALSTATEMENT
{
    [Key]
    [Column("ELEMENTOFFINANCIALSTATEMENTID")]
    public long ELEMENTOFFINANCIALSTATEMENTID { get; set; }

    [Column("HASMETRICYEARCALENDAR")]
    public long? HASMETRICYEARCALENDAR { get; set; }

    [Column("HASMETRICSTARTDATE")]
    public DateOnly? HASMETRICSTARTDATE { get; set; }

    [Column("HASDOCUMENTTYPE")]
    public string? HASDOCUMENTTYPE { get; set; }

    [Column("HASMETRICENDQUARTER")]
    public string? HASMETRICENDQUARTER { get; set; }

    [Column("HASUNIT")]
    public string? HASUNIT { get; set; }

    [Column("APPLICABLEPERIOD")]
    public string? APPLICABLEPERIOD { get; set; }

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

    [Column("HASURL")]
    public string? HASURL { get; set; }

    [Column("HASMETRICCONTEXTDIMENSIONS")]
    public string? HASMETRICCONTEXTDIMENSIONS { get; set; }

    [Column("HASMETRICSTARTQUARTER")]
    public string? HASMETRICSTARTQUARTER { get; set; }
}
```

FILE: ELEMENTSOFFINANCIALREPORT.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("{{schema}}.ELEMENTSOFFINANCIALREPORT")]
public class ELEMENTSOFFINANCIALREPORT
{
    [Key]
    [Column("ELEMENTSOFFINANCIALREPORTID")]
    public long ELEMENTSOFFINANCIALREPORTID { get; set; }

    [Column("ISMEMBEROF")]
    public long? ISMEMBEROF { get; set; }
}
```

FILE: FINANCIALREPORT.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("{{schema}}.FINANCIALREPORT")]
public class FINANCIALREPORT
{
    [Key]
    [Column("FINANCIALREPORTID")]
    public long FINANCIALREPORTID { get; set; }

    [Column("ISPROVIDEDBY")]
    public long? ISPROVIDEDBY { get; set; }

    [Column("HASUNIQUEIDENTIFIER")]
    public string? HASUNIQUEIDENTIFIER { get; set; }
}
```

FILE: INDUSTRYSECTORCLASSIFIER.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("{{schema}}.INDUSTRYSECTORCLASSIFIER")]
public class INDUSTRYSECTORCLASSIFIER
{
    [Key]
    [Column("INDUSTRYSECTORCLASSIFIERID")]
    public long INDUSTRYSECTORCLASSIFIERID { get; set; }

    [Column("ISDEFINEDBY")]
    public long? ISDEFINEDBY { get; set; }

    [Column("HASUNIQUEIDENTIFIER")]
    public string? HASUNIQUEIDENTIFIER { get; set; }

    [Column("HASDESCRIPTION")]
    public string? HASDESCRIPTION { get; set; }

    [Column("HASNUMERICCODE")]
    public string? HASNUMERICCODE { get; set; }

    [Column("HASFORMALNAME")]
    public string? HASFORMALNAME { get; set; }
}
```

FILE: REVENUE.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("{{schema}}.REVENUE")]
public class REVENUE
{
    [Key]
    [Column("REVENUEID")]
    public long REVENUEID { get; set; }

    [Column("HASNAME")]
    public string? HASNAME { get; set; }
}
```

FILE: Fiben232.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben232
{
    public static IQueryable<object> Fiben232(DbContext ctx)
    {
        var revenue = ctx.Set<REVENUE>();
        var elementOfFinancialStatement = ctx.Set<ELEMENTOFFINANCIALSTATEMENT>();
        var elementsOfFinancialReport = ctx.Set<ELEMENTSOFFINANCIALREPORT>();
        var financialReport = ctx.Set<FINANCIALREPORT>();
        var corporation = ctx.Set<CORPORATION>();
        var industrySectorClassifier = ctx.Set<INDUSTRYSECTORCLASSIFIER>();

        return from oRevenue in revenue
               join ElementOfFinancialStatement1 in elementOfFinancialStatement
                   on oRevenue.REVENUEID equals ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
               join ElementsOfFinancialReport1 in elementsOfFinancialReport
                   on ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID equals ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
               join FinancialReport1 in financialReport
                   on ElementsOfFinancialReport1.ISMEMBEROF equals (long?)FinancialReport1.FINANCIALREPORTID
               join oCorporation in corporation
                   on FinancialReport1.ISPROVIDEDBY equals (long?)oCorporation.CORPORATIONID
               join oIndustrySectorClassifier in industrySectorClassifier
                   on oCorporation.ISCLASSIFIEDBY equals (long?)oIndustrySectorClassifier.INDUSTRYSECTORCLASSIFIERID
               where ElementOfFinancialStatement1.APPLICABLEPERIOD == "yearly"
                     && ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2019
                     && ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2019
                     && oIndustrySectorClassifier.HASFORMALNAME == "Services"
                     && ElementOfFinancialStatement1.HASMETRICVALUE >
                        (from oInnerRevenue in revenue
                         join innerElementOfFinancialStatement1 in elementOfFinancialStatement
                             on oInnerRevenue.REVENUEID equals innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
                         join innerElementsOfFinancialReport1 in elementsOfFinancialReport
                             on innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID equals innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
                         join innerFinancialReport1 in financialReport
                             on innerElementsOfFinancialReport1.ISMEMBEROF equals (long?)innerFinancialReport1.FINANCIALREPORTID
                         join oInnerCorporation in corporation
                             on innerFinancialReport1.ISPROVIDEDBY equals (long?)oInnerCorporation.CORPORATIONID
                         join oInnerIndustrySectorClassifier in industrySectorClassifier
                             on oInnerCorporation.ISCLASSIFIEDBY equals (long?)oInnerIndustrySectorClassifier.INDUSTRYSECTORCLASSIFIERID
                         where oIndustrySectorClassifier.HASFORMALNAME == oInnerIndustrySectorClassifier.HASFORMALNAME
                               && innerElementOfFinancialStatement1.APPLICABLEPERIOD == "yearly"
                               && innerElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2018
                               && innerElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2018
                         select innerElementOfFinancialStatement1.HASMETRICVALUE).Average()
               select new
               {
                   oIndustrySectorClassifier_hasFormalName = oIndustrySectorClassifier.HASFORMALNAME,
                   oCorporation_hasLegalName = oCorporation.HASLEGALNAME,
                   oRevenue_hasMetricValue = ElementOfFinancialStatement1.HASMETRICVALUE
               };
    }
}
```

REPORT:

```json
{
  "model": "Not disclosed by the interface - this assistant has no reliable knowledge of its own model name or version; no search, fetch or code-execution tool was available or used.",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query method is named after the source query id: public static class Fiben232 with public static IQueryable<object> Fiben232(DbContext ctx) in file Fiben232.cs; the source file Fiben232.sql becomes a CSharpQuery file because the query is written in LINQ (no FromSqlRaw/SqlQueryRaw is used, so no SqlQuery file is emitted).",
    "The result is an anonymous type whose three members are named exactly oIndustrySectorClassifier_hasFormalName, oCorporation_hasLegalName and oRevenue_hasMetricValue, in that order; IQueryable<anonymous> is returned as IQueryable<object> through the covariance of IQueryable<out T>. No extra public result class was declared, so nothing but the six entity classes is registerable.",
    "The literal placeholder {{schema}} is written as-is inside every [Table(...)] annotation, as 'schema.table', which EF Core splits into schema and table; no other file contains SQL text.",
    "Every entity carries an explicit [Key] on its single BIGINT identity column and an explicit [Column] name equal to the property name, so the mapping does not depend on conventions; [Table] carries the schema. Column lengths (NVARCHAR(1024), CHAR(5)) are not annotated because the caller creates, alters and validates no schema, so MaxLength cannot change the rows returned.",
    "DateOnly? is mapped by EF Core 10 to SQL Server date (HASMETRICSTARTDATE, HASMETRICENDDATE) and double? to float (HASMETRICVALUE); both match the DDL without converters.",
    "No navigation properties and no relationships are configured: the source SQL only joins, so the joins are written explicitly in the query. Scalar-only FK columns (ISCLASSIFIEDBY, ISMEMBEROF, ISPROVIDEDBY) let EF conventions discover no relationship, so the model stays exactly six independent entity types over the six tables.",
    "Nullable FK columns are compared with non-nullable primary keys through an explicit (long?) cast on the key side so that both sides of each join have type long?. This is a no-op cast on bigint in SQL Server and leaves the inner-join semantics (NULL keys excluded) identical to the source SQL.",
    "The correlated aggregate of the source SQL is expressed as a LINQ correlated subquery closed by Average() over the nullable double projection, which EF Core translates to a scalar subquery with AVG. When the inner query matches no row, SQL AVG yields NULL and 'x > NULL' is unknown, so the outer row is dropped - exactly as in the source SQL.",
    "Constants 'yearly', 'Services' and the years 2018/2019 are written inline as literals in the LINQ predicates; EF Core sends them as parameters, and SQL Server applies the column collation Latin1_General_100_BIN2 to the comparison, as it does for the literals of the source SQL.",
    "The caller's implicit usings (System, System.Collections.Generic, System.Linq) are relied upon, so the entity files add only the two DataAnnotations usings and the query file adds Microsoft.EntityFrameworkCore; the namespace of every file is Fiben, the namespace of the input."
  ]
}
```
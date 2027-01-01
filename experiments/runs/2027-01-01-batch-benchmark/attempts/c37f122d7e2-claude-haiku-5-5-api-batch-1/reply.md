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

FILE: INDUSTRYSECTORCLASSIFIER.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("INDUSTRYSECTORCLASSIFIER", Schema = "{{schema}}")]
public class INDUSTRYSECTORCLASSIFIER
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("INDUSTRYSECTORCLASSIFIERID")]
    public long INDUSTRYSECTORCLASSIFIERID { get; set; }

    [Column("ISDEFINEDBY")]
    public long? ISDEFINEDBY { get; set; }

    [Column("HASUNIQUEIDENTIFIER")]
    [MaxLength(1024)]
    public string? HASUNIQUEIDENTIFIER { get; set; }

    [Column("HASDESCRIPTION")]
    [MaxLength(1024)]
    public string? HASDESCRIPTION { get; set; }

    [Column("HASNUMERICCODE")]
    [MaxLength(1024)]
    public string? HASNUMERICCODE { get; set; }

    [Column("HASFORMALNAME")]
    [MaxLength(1024)]
    public string? HASFORMALNAME { get; set; }
}
```

FILE: REVENUE.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("REVENUE", Schema = "{{schema}}")]
public class REVENUE
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("REVENUEID")]
    public long REVENUEID { get; set; }

    [Column("HASNAME")]
    [MaxLength(1024)]
    public string? HASNAME { get; set; }
}
```

FILE: Fiben232.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben232Query
{
    public static IQueryable Fiben232(DbContext ctx)
    {
        var query =
            from oRevenue in ctx.Set<REVENUE>()
            join ElementOfFinancialStatement1 in ctx.Set<ELEMENTOFFINANCIALSTATEMENT>()
                on oRevenue.REVENUEID equals ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
            join ElementsOfFinancialReport1 in ctx.Set<ELEMENTSOFFINANCIALREPORT>()
                on ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID equals ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
            join FinancialReport1 in ctx.Set<FINANCIALREPORT>()
                on ElementsOfFinancialReport1.ISMEMBEROF equals (long?)FinancialReport1.FINANCIALREPORTID
            join oCorporation in ctx.Set<CORPORATION>()
                on FinancialReport1.ISPROVIDEDBY equals (long?)oCorporation.CORPORATIONID
            join oIndustrySectorClassifier in ctx.Set<INDUSTRYSECTORCLASSIFIER>()
                on oCorporation.ISCLASSIFIEDBY equals (long?)oIndustrySectorClassifier.INDUSTRYSECTORCLASSIFIERID
            where ElementOfFinancialStatement1.APPLICABLEPERIOD == "yearly"
                && ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2019
                && ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2019
                && oIndustrySectorClassifier.HASFORMALNAME == "Services"
                && ElementOfFinancialStatement1.HASMETRICVALUE > (
                    from oInnerRevenue in ctx.Set<REVENUE>()
                    join innerElementOfFinancialStatement1 in ctx.Set<ELEMENTOFFINANCIALSTATEMENT>()
                        on oInnerRevenue.REVENUEID equals innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
                    join innerElementsOfFinancialReport1 in ctx.Set<ELEMENTSOFFINANCIALREPORT>()
                        on innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID equals innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
                    join innerFinancialReport1 in ctx.Set<FINANCIALREPORT>()
                        on innerElementsOfFinancialReport1.ISMEMBEROF equals (long?)innerFinancialReport1.FINANCIALREPORTID
                    join oInnerCorporation in ctx.Set<CORPORATION>()
                        on innerFinancialReport1.ISPROVIDEDBY equals (long?)oInnerCorporation.CORPORATIONID
                    join oInnerIndustrySectorClassifier in ctx.Set<INDUSTRYSECTORCLASSIFIER>()
                        on oInnerCorporation.ISCLASSIFIEDBY equals (long?)oInnerIndustrySectorClassifier.INDUSTRYSECTORCLASSIFIERID
                    where oIndustrySectorClassifier.HASFORMALNAME == oInnerIndustrySectorClassifier.HASFORMALNAME
                        && innerElementOfFinancialStatement1.APPLICABLEPERIOD == "yearly"
                        && innerElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2018
                        && innerElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2018
                    select innerElementOfFinancialStatement1.HASMETRICVALUE
                ).Average()
            select new
            {
                oIndustrySectorClassifier_hasFormalName = oIndustrySectorClassifier.HASFORMALNAME,
                oCorporation_hasLegalName = oCorporation.HASLEGALNAME,
                oRevenue_hasMetricValue = ElementOfFinancialStatement1.HASMETRICVALUE
            };

        return query;
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version was not reported to me by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace Fiben of the input is kept in every entity file and in the query file.",
    "Every table is mapped with [Table(name, Schema = \"{{schema}}\")]; every column is mapped with [Column] under its database name, which equals the property name.",
    "Each primary key is a single [Key] property marked DatabaseGenerated None, because the database columns are BIGINT without IDENTITY; no composite key occurs, so [PrimaryKey] is not used.",
    "Nullable BIGINT, DATE and FLOAT columns map to long?, DateOnly? and double?; NVARCHAR(1024) columns map to string? with [MaxLength(1024)]; ISCOMPUTED CHAR(5) maps to string? with TypeName char(5) and MaxLength(5). The Latin1_General_100_BIN2 collation is not declared in the model; the database column collation applies to server-side comparisons.",
    "No navigation properties and no foreign-key configuration are added; all joins are explicit in the query, as in the source SQL.",
    "The source SQL file Fiben232.sql is translated into the LINQ query file Fiben232.cs; no SqlQuery file is produced because no query is written as raw SQL through EF Core.",
    "Fiben232 returns the non-generic IQueryable with an anonymous type whose members carry the three required names in the required order; no separate DTO class is declared, so no extra entity type is introduced.",
    "The join keys of the source are translated as LINQ joins; where one key is nullable and the other is not, the non-nullable side is cast to long? so that both keys have the same type. Each nullable side is matched against a non-null primary key, so the null-matching behaviour of EF Core joins cannot change the rows.",
    "The equality tests on HASFORMALNAME are translated as ==; the outer side is non-null by the filter, so the null-safe form EF Core may generate for == between nullable columns yields the same rows as the SQL equality.",
    "The correlated subquery is translated as a nested query ending in Average(); when no inner row exists, SQL AVG returns NULL and the comparison is not true, which matches the source SQL, where the comparison is unknown and the row is excluded.",
    "The outer and inner range variables keep the aliases of the source SQL as their names.",
    "The connection, the command timeout and the context configuration are left to the caller, as the rules require."
  ]
}
```
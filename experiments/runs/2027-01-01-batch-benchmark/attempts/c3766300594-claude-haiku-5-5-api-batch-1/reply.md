FILE: LISTEDSECURITY.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("LISTEDSECURITY", Schema = "{{schema}}")]
public class LISTEDSECURITY
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("LISTEDSECURITYID")]
    public long LISTEDSECURITYID { get; set; }

    [Column("HASLASTTRADEDVALUE")]
    public long? HASLASTTRADEDVALUE { get; set; }

    [Column("HASLISTINGDATE", TypeName = "datetime2(6)")]
    public DateTime? HASLISTINGDATE { get; set; }

    [Column("HASTICKERSYMBOL")]
    [MaxLength(1024)]
    public string? HASTICKERSYMBOL { get; set; }

    [Column("HASLEGALNAME")]
    [MaxLength(1024)]
    public string? HASLEGALNAME { get; set; }
}
```

FILE: MONETARYAMOUNT.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("MONETARYAMOUNT", Schema = "{{schema}}")]
public class MONETARYAMOUNT
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("MONETARYAMOUNTID")]
    public long MONETARYAMOUNTID { get; set; }

    [Column("HASCURRENCY")]
    public long? HASCURRENCY { get; set; }

    [Column("HASAMOUNT")]
    public double? HASAMOUNT { get; set; }
}
```

FILE: Fiben84.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben84Query
{
    public static IQueryable Fiben84(DbContext ctx)
    {
        return from oListedSecurity in ctx.Set<LISTEDSECURITY>()
               join oMonetaryAmount in ctx.Set<MONETARYAMOUNT>()
                   on oListedSecurity.HASLASTTRADEDVALUE equals oMonetaryAmount.MONETARYAMOUNTID
               group oMonetaryAmount.HASAMOUNT by new { oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME } into g
               select new
               {
                   AggResult1 = g.Min(),
                   oListedSecurity_hasTickerSymbol = g.Key.HASTICKERSYMBOL,
                   oListedSecurity_hasLegalName = g.Key.HASLEGALNAME
               };
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes keep the namespace Fiben of the input, and the query file uses the same namespace so that it sees the entity classes.",
    "The query class is named Fiben84Query, so that the method can keep the name Fiben84 that the source query has.",
    "Fiben84 returns a non-generic IQueryable, because the anonymous projection type cannot be named in a generic signature and no DTO class was added, which would otherwise be registered as an entity type.",
    "The key properties are mapped with DatabaseGeneratedOption.None, because the tables declare no identity column.",
    "The datetime column HASLISTINGDATE is mapped with the type name datetime2(6) to match the table; the other columns rely on the default mapping of their .NET types (bigint, float, nvarchar(1024) through MaxLength).",
    "The binary collation Latin1_General_100_BIN2 of the two string columns is not declared in the C# code, because it is a property of the existing table and not needed for the query; the database applies it to the grouping.",
    "No navigation properties and no foreign key are declared, since the single query joins the tables explicitly and the foreign key of the table is left to the database.",
    "The join of the source query is written as an inner join on HASLASTTRADEDVALUE equal to MONETARYAMOUNTID, and the grouping and the MIN aggregate over HASAMOUNT are written in LINQ, which EF Core translates to the same GROUP BY and MIN over the same rows.",
    "The input contains no SQL that EF Core would run through FromSqlRaw or SqlQueryRaw, so no SqlQuery file is supplied.",
    "The placeholder {{schema}} is written in the Table attributes as the schema of each table, as the rules require."
  ]
}
```
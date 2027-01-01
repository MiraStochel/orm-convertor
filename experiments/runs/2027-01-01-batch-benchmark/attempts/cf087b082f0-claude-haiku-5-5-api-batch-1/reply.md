FILE: FINANCIALSERVICEACCOUNT.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("FINANCIALSERVICEACCOUNT", Schema = "{{schema}}")]
public class FINANCIALSERVICEACCOUNT
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long FINANCIALSERVICEACCOUNTID { get; set; }

    public long? ISOWNEDBY { get; set; }

    public long? ISMANAGEDBY { get; set; }

    public int? HASACCOUNTNUMBER { get; set; }

    [Column(TypeName = "datetime2(6)")]
    public DateTime? HASSTARTDATE { get; set; }
}
```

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
    public long LISTEDSECURITYID { get; set; }

    public long? HASLASTTRADEDVALUE { get; set; }

    [Column(TypeName = "datetime2(6)")]
    public DateTime? HASLISTINGDATE { get; set; }

    [MaxLength(1024)]
    public string? HASTICKERSYMBOL { get; set; }

    [MaxLength(1024)]
    public string? HASLEGALNAME { get; set; }
}
```

FILE: PERSON.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("PERSON", Schema = "{{schema}}")]
public class PERSON
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long PERSONID { get; set; }

    public long? HASPLACEOFBIRTH { get; set; }

    public long? HASCITIZENSHIP { get; set; }

    [MaxLength(1024)]
    public string? HASGENDER { get; set; }

    [Column(TypeName = "datetime2(6)")]
    public DateTime? HASDATEOFBIRTH { get; set; }

    [MaxLength(1024)]
    public string? HASPERSONNAME { get; set; }

    [MaxLength(1024)]
    public string? HASLASTNAME { get; set; }

    [MaxLength(1024)]
    public string? HASFIRSTNAME { get; set; }

    [MaxLength(1024)]
    public string? HASMIDDLENAMEORINITIAL { get; set; }
}
```

FILE: SECURITIESTRANSACTION.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("SECURITIESTRANSACTION", Schema = "{{schema}}")]
public class SECURITIESTRANSACTION
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long SECURITIESTRANSACTIONID { get; set; }

    public long? ISFACILITATEDBY { get; set; }

    public long? HASPRICE { get; set; }

    public long? REFERSTO { get; set; }

    [MaxLength(1024)]
    public string? HASTYPE { get; set; }

    [Column(TypeName = "datetime2(6)")]
    public DateTime? HASSETTLEMENTDATE { get; set; }

    public double? HASCOUNT { get; set; }
}
```

FILE: Fiben115Row.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[NotMapped]
public class Fiben115Row
{
    public string? oPerson_hasPersonName { get; set; }

    public string? oListedSecurity_hasTickerSymbol { get; set; }

    public string? oListedSecurity_hasLegalName { get; set; }

    public string? oSecuritiesTransaction_hasType { get; set; }

    public DateTime? oSecuritiesTransaction_hasSettlementDate { get; set; }

    public double? oSecuritiesTransaction_hasCount { get; set; }
}
```

FILE: Fiben115.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben115Query
{
    public static IQueryable<Fiben115Row> Fiben115(DbContext ctx)
    {
        IQueryable<string?> innerListedLegalNames =
            from oInnerSecuritiesTransaction in ctx.Set<SECURITIESTRANSACTION>()
            join oInnerListedSecurity in ctx.Set<LISTEDSECURITY>()
                on oInnerSecuritiesTransaction.REFERSTO equals oInnerListedSecurity.LISTEDSECURITYID
            join innerFinancialServiceAccount1 in ctx.Set<FINANCIALSERVICEACCOUNT>()
                on oInnerSecuritiesTransaction.ISFACILITATEDBY equals innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
            join oInnerPerson in ctx.Set<PERSON>()
                on innerFinancialServiceAccount1.ISOWNEDBY equals oInnerPerson.PERSONID
            where oInnerSecuritiesTransaction.HASTYPE == "1"
                && oInnerPerson.HASPERSONNAME == "Koji Lucas"
            select oInnerListedSecurity.HASLEGALNAME;

        return
            from oSecuritiesTransaction in ctx.Set<SECURITIESTRANSACTION>()
            join oListedSecurity in ctx.Set<LISTEDSECURITY>()
                on oSecuritiesTransaction.REFERSTO equals oListedSecurity.LISTEDSECURITYID
            join FinancialServiceAccount1 in ctx.Set<FINANCIALSERVICEACCOUNT>()
                on oSecuritiesTransaction.ISFACILITATEDBY equals FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
            join oPerson in ctx.Set<PERSON>()
                on FinancialServiceAccount1.ISOWNEDBY equals oPerson.PERSONID
            where oSecuritiesTransaction.HASTYPE == "1"
                && innerListedLegalNames.Contains(oListedSecurity.HASLEGALNAME)
            select new Fiben115Row
            {
                oPerson_hasPersonName = oPerson.HASPERSONNAME,
                oListedSecurity_hasTickerSymbol = oListedSecurity.HASTICKERSYMBOL,
                oListedSecurity_hasLegalName = oListedSecurity.HASLEGALNAME,
                oSecuritiesTransaction_hasType = oSecuritiesTransaction.HASTYPE,
                oSecuritiesTransaction_hasSettlementDate = oSecuritiesTransaction.HASSETTLEMENTDATE,
                oSecuritiesTransaction_hasCount = oSecuritiesTransaction.HASCOUNT
            };
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not verified by me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace Fiben of the input is kept for all files; the {{schema}} placeholder is written as the schema in every Table attribute.",
    "Each entity keeps the column names of the tables, which equal the property names, so no Column name attributes are needed.",
    "Primary keys are marked [Key] with DatabaseGenerated None, because the tables have no identity and the caller only reads.",
    "DATETIME2(6) columns are mapped with Column(TypeName = \"datetime2(6)\") so that the mapped type matches the table, not the default datetime2(7).",
    "NVARCHAR(1024) columns are mapped with MaxLength(1024). The column collation Latin1_General_100_BIN2 is not expressible by attributes and is not set; comparisons use the column collation anyway, because EF Core sends the literal or parameter as a coercible value, so the binary comparison semantics of the source remain.",
    "No navigation properties are added; the joins of the source are written explicitly as LINQ joins over ctx.Set<T>().",
    "Nullable foreign keys (long?) joined to non-nullable keys (long) use the implicit conversion of the C# join; EF Core emits a plain equality with relational null semantics off, which excludes NULL keys as the SQL inner join does.",
    "The IN (subquery) of the source is translated as IQueryable.Contains over the projected HASLEGALNAME of the inner query, which EF Core renders as IN (SELECT ...), with the same NULL behaviour inside a WHERE clause.",
    "The query is written in LINQ, not as raw SQL, so no SqlQuery file is created and the source Fiben115.sql is translated to the CSharpQuery file Fiben115.cs.",
    "The projection type Fiben115Row is a public class in its own entity file marked [NotMapped], so the caller does not register it as an entity type; the query class is named Fiben115Query because the method carries the name Fiben115.",
    "The method returns IQueryable<Fiben115Row> and does not run the query; the row order is not compared, so no OrderBy is added."
  ]
}
```
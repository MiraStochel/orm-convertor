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

FILE: Fiben184.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben184Queries
{
    public static IQueryable Fiben184(DbContext ctx)
    {
        var rows =
            from oSecuritiesTransaction in ctx.Set<SECURITIESTRANSACTION>()
            join oFinancialServiceAccount in ctx.Set<FINANCIALSERVICEACCOUNT>()
                on oSecuritiesTransaction.ISFACILITATEDBY equals oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
            join oPerson in ctx.Set<PERSON>()
                on oFinancialServiceAccount.ISOWNEDBY equals oPerson.PERSONID
            join oListedSecurity in ctx.Set<LISTEDSECURITY>()
                on oSecuritiesTransaction.REFERSTO equals oListedSecurity.LISTEDSECURITYID
            where oSecuritiesTransaction.HASTYPE == "1"
                && oListedSecurity.HASLEGALNAME == "International Business Machines Corporation"
                && !(
                    from oInnerSecuritiesTransaction in ctx.Set<SECURITIESTRANSACTION>()
                    join oInnerFinancialServiceAccount in ctx.Set<FINANCIALSERVICEACCOUNT>()
                        on oInnerSecuritiesTransaction.ISFACILITATEDBY equals oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
                    join oInnerPerson in ctx.Set<PERSON>()
                        on oInnerFinancialServiceAccount.ISOWNEDBY equals oInnerPerson.PERSONID
                    join oInnerListedSecurity in ctx.Set<LISTEDSECURITY>()
                        on oInnerSecuritiesTransaction.REFERSTO equals oInnerListedSecurity.LISTEDSECURITYID
                    where oInnerSecuritiesTransaction.HASTYPE == "2"
                        && oPerson.HASPERSONNAME != null
                        && oInnerPerson.HASPERSONNAME != null
                        && oPerson.HASPERSONNAME == oInnerPerson.HASPERSONNAME
                        && oListedSecurity.HASTICKERSYMBOL != null
                        && oInnerListedSecurity.HASTICKERSYMBOL != null
                        && oListedSecurity.HASTICKERSYMBOL == oInnerListedSecurity.HASTICKERSYMBOL
                    select oInnerSecuritiesTransaction
                ).Any()
            select new
            {
                oSecuritiesTransaction_hasType = oSecuritiesTransaction.HASTYPE,
                oFinancialServiceAccount_hasAccountNumber = oFinancialServiceAccount.HASACCOUNTNUMBER,
                oListedSecurity_hasTickerSymbol = oListedSecurity.HASTICKERSYMBOL,
                oListedSecurity_hasLegalName = oListedSecurity.HASLEGALNAME,
                oPerson_hasPersonName = oPerson.HASPERSONNAME
            };

        return rows;
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not verified by me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The placeholder {{schema}} is written literally as the Schema value of every [Table] attribute.",
    "The namespace Fiben of the input is kept in all files; the class Fiben184Queries holds the method Fiben184.",
    "The input Fiben184.sql is translated as LINQ, so no SqlQuery file is written.",
    "Fiben184 returns a non-generic IQueryable of an anonymous type, because the query returns a projection with the five named members.",
    "The NOT IN subquery selects oFinancialServiceAccount.HASACCOUNTNUMBER, which in T-SQL has no FROM alias of its own inside the subquery, so it refers to the outer row. Each outer row therefore meets either no inner value or only values equal to its own HASACCOUNTNUMBER. Given NULL semantics of NOT IN, the row is kept exactly when no inner match exists. The translation uses !Any() over the inner join, which gives the same rows, including the NULL cases.",
    "Relational null semantics are off, so == on nullable strings would match NULL with NULL. The correlated comparisons on HASPERSONNAME and HASTICKERSYMBOL therefore carry explicit != null guards, which makes them behave like the SQL = operator.",
    "Literal comparisons against '1', '2' and the legal name are translated to non-null comparisons, so they keep the SQL semantics. Case and accent sensitivity come from the column collation Latin1_General_100_BIN2, which the database applies in both SQL and EF Core.",
    "The joins are explicit inner joins in LINQ. No navigation properties or foreign-key relationships are mapped, because the caller adds no configuration and the source query uses no navigations. Nullable foreign-key columns are inner-joined, so rows with NULL keys are dropped as in the source.",
    "Key columns are marked DatabaseGenerated None, because the tables have no identity columns and no key values are generated by the caller.",
    "Duplicate rows produced by the joins are preserved, as in the source query, because no DISTINCT is applied.",
    "String columns use MaxLength(1024) to map to nvarchar(1024). Datetime columns use the TypeName datetime2(6). Double maps to float by default. The collation is not declared in the mapping, since no migration is generated and the queries rely on the database column collation.",
    "The query class name Fiben184Queries is my choice, since the spec only requires one public static class holding the method."
  ]
}
```
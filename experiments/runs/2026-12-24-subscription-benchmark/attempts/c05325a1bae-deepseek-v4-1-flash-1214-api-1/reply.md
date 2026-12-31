FILE: FINANCIALSERVICEACCOUNT.cs | CSharpEntity
```csharp
using System;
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
using System;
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
using System;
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
using System;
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

FILE: Fiben185.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben185Query
{
    public static IQueryable Fiben185(DbContext ctx)
    {
        var query =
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
                        && oPerson.HASPERSONNAME == oInnerPerson.HASPERSONNAME
                        && oListedSecurity.HASTICKERSYMBOL == oInnerListedSecurity.HASTICKERSYMBOL
                    select oInnerFinancialServiceAccount.HASACCOUNTNUMBER
                ).Contains(oFinancialServiceAccount.HASACCOUNTNUMBER)
            select new
            {
                oSecuritiesTransaction_hasType = oSecuritiesTransaction.HASTYPE,
                oFinancialServiceAccount_hasAccountNumber = oFinancialServiceAccount.HASACCOUNTNUMBER,
                oListedSecurity_hasTickerSymbol = oListedSecurity.HASTICKERSYMBOL,
                oListedSecurity_hasLegalName = oListedSecurity.HASLEGALNAME,
                oPerson_hasPersonName = oPerson.HASPERSONNAME
            };

        return query;
    }
}
```

REPORT:

```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The anonymous projection requires the permitted non-generic IQueryable return type.",
    "The existing datetime2(6) columns, nvarchar(1024) string columns, and non-identity primary keys were represented with data annotations; no schema generation or validation is performed.",
    "Negating Contains over the correlated, nullable account-number subquery was used to preserve SQL Server NOT IN semantics with relational null semantics disabled.",
    "No SQL-query file was needed because the query is expressed in LINQ."
  ]
}
```
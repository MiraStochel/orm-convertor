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
    [Column("FINANCIALSERVICEACCOUNTID")]
    public long FINANCIALSERVICEACCOUNTID { get; set; }

    [Column("ISOWNEDBY")]
    public long? ISOWNEDBY { get; set; }

    [Column("ISMANAGEDBY")]
    public long? ISMANAGEDBY { get; set; }

    [Column("HASACCOUNTNUMBER")]
    public int? HASACCOUNTNUMBER { get; set; }

    [Column("HASSTARTDATE", TypeName = "datetime2(6)")]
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
    [Column("PERSONID")]
    public long PERSONID { get; set; }

    [Column("HASPLACEOFBIRTH")]
    public long? HASPLACEOFBIRTH { get; set; }

    [Column("HASCITIZENSHIP")]
    public long? HASCITIZENSHIP { get; set; }

    [Column("HASGENDER")]
    [MaxLength(1024)]
    public string? HASGENDER { get; set; }

    [Column("HASDATEOFBIRTH", TypeName = "datetime2(6)")]
    public DateTime? HASDATEOFBIRTH { get; set; }

    [Column("HASPERSONNAME")]
    [MaxLength(1024)]
    public string? HASPERSONNAME { get; set; }

    [Column("HASLASTNAME")]
    [MaxLength(1024)]
    public string? HASLASTNAME { get; set; }

    [Column("HASFIRSTNAME")]
    [MaxLength(1024)]
    public string? HASFIRSTNAME { get; set; }

    [Column("HASMIDDLENAMEORINITIAL")]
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
    [Column("SECURITIESTRANSACTIONID")]
    public long SECURITIESTRANSACTIONID { get; set; }

    [Column("ISFACILITATEDBY")]
    public long? ISFACILITATEDBY { get; set; }

    [Column("HASPRICE")]
    public long? HASPRICE { get; set; }

    [Column("REFERSTO")]
    public long? REFERSTO { get; set; }

    [Column("HASTYPE")]
    [MaxLength(1024)]
    public string? HASTYPE { get; set; }

    [Column("HASSETTLEMENTDATE", TypeName = "datetime2(6)")]
    public DateTime? HASSETTLEMENTDATE { get; set; }

    [Column("HASCOUNT")]
    public double? HASCOUNT { get; set; }
}
```

FILE: Fiben184.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben184Query
{
    public static IQueryable Fiben184(DbContext ctx)
    {
        var transactions = ctx.Set<SECURITIESTRANSACTION>();
        var accounts = ctx.Set<FINANCIALSERVICEACCOUNT>();
        var persons = ctx.Set<PERSON>();
        var securities = ctx.Set<LISTEDSECURITY>();

        // The subquery of the source selects the account number of the OUTER row, so
        // "x NOT IN (SELECT x ...)" holds exactly when the subquery has no row: NOT EXISTS.
        return
            from oSecuritiesTransaction in transactions
            join oFinancialServiceAccount in accounts
                on oSecuritiesTransaction.ISFACILITATEDBY equals (long?)oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
            join oPerson in persons
                on oFinancialServiceAccount.ISOWNEDBY equals (long?)oPerson.PERSONID
            join oListedSecurity in securities
                on oSecuritiesTransaction.REFERSTO equals (long?)oListedSecurity.LISTEDSECURITYID
            where oSecuritiesTransaction.HASTYPE == "1"
                && oListedSecurity.HASLEGALNAME == "International Business Machines Corporation"
                && !(from oInnerSecuritiesTransaction in transactions
                     join oInnerFinancialServiceAccount in accounts
                         on oInnerSecuritiesTransaction.ISFACILITATEDBY equals (long?)oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
                     join oInnerPerson in persons
                         on oInnerFinancialServiceAccount.ISOWNEDBY equals (long?)oInnerPerson.PERSONID
                     join oInnerListedSecurity in securities
                         on oInnerSecuritiesTransaction.REFERSTO equals (long?)oInnerListedSecurity.LISTEDSECURITYID
                     where oInnerSecuritiesTransaction.HASTYPE == "2"
                         && oInnerPerson.HASPERSONNAME != null
                         && oPerson.HASPERSONNAME == oInnerPerson.HASPERSONNAME
                         && oInnerListedSecurity.HASTICKERSYMBOL != null
                         && oListedSecurity.HASTICKERSYMBOL == oInnerListedSecurity.HASTICKERSYMBOL
                     select oInnerSecuritiesTransaction.SECURITIESTRANSACTIONID).Any()
            select new
            {
                oSecuritiesTransaction_hasType = oSecuritiesTransaction.HASTYPE,
                oFinancialServiceAccount_hasAccountNumber = oFinancialServiceAccount.HASACCOUNTNUMBER,
                oListedSecurity_hasTickerSymbol = oListedSecurity.HASTICKERSYMBOL,
                oListedSecurity_hasLegalName = oListedSecurity.HASLEGALNAME,
                oPerson_hasPersonName = oPerson.HASPERSONNAME
            };
    }
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system reminder with the e-mail address of the user's account; it was ignored and not used in the translation.",
    "The interface supplied a description of its environment (working directory, operating system, shell, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "The subquery of Fiben184 selects oFinancialServiceAccount.HASACCOUNTNUMBER, a column of the outer query, not of oInnerFinancialServiceAccount. This is kept as written: NOT IN is then true exactly when the subquery returns no row, also for a NULL account number, and false or unknown otherwise, so it is translated as NOT EXISTS (!Any()).",
    "The comparisons of HASPERSONNAME and HASTICKERSYMBOL in the subquery carry explicit null checks, because Entity Framework Core would otherwise treat two NULL values as equal, which the source SQL does not.",
    "The key columns are not identity columns in the given DDL, so the keys are mapped with DatabaseGeneratedOption.None.",
    "The foreign keys of the database are mapped as plain scalar properties without navigation properties, as in the input classes.",
    "The column collation Latin1_General_100_BIN2 is not declared in the model, because no mapping attribute exists for it; the comparisons use the collation of the columns in the database.",
    "The query method is named Fiben184 and stands in the static class Fiben184Query, because a C# method cannot have the name of its enclosing class.",
    "The code was neither compiled nor run."
  ]
}
```
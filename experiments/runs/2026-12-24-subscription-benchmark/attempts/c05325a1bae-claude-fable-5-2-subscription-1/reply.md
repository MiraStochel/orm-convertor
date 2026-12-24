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
    [Column("FINANCIALSERVICEACCOUNTID", TypeName = "bigint")]
    public long FINANCIALSERVICEACCOUNTID { get; set; }

    [Column("ISOWNEDBY", TypeName = "bigint")]
    public long? ISOWNEDBY { get; set; }

    [Column("ISMANAGEDBY", TypeName = "bigint")]
    public long? ISMANAGEDBY { get; set; }

    [Column("HASACCOUNTNUMBER", TypeName = "int")]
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
    [Column("LISTEDSECURITYID", TypeName = "bigint")]
    public long LISTEDSECURITYID { get; set; }

    [Column("HASLASTTRADEDVALUE", TypeName = "bigint")]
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
    [Column("PERSONID", TypeName = "bigint")]
    public long PERSONID { get; set; }

    [Column("HASPLACEOFBIRTH", TypeName = "bigint")]
    public long? HASPLACEOFBIRTH { get; set; }

    [Column("HASCITIZENSHIP", TypeName = "bigint")]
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
    [Column("SECURITIESTRANSACTIONID", TypeName = "bigint")]
    public long SECURITIESTRANSACTIONID { get; set; }

    [Column("ISFACILITATEDBY", TypeName = "bigint")]
    public long? ISFACILITATEDBY { get; set; }

    [Column("HASPRICE", TypeName = "bigint")]
    public long? HASPRICE { get; set; }

    [Column("REFERSTO", TypeName = "bigint")]
    public long? REFERSTO { get; set; }

    [Column("HASTYPE")]
    [MaxLength(1024)]
    public string? HASTYPE { get; set; }

    [Column("HASSETTLEMENTDATE", TypeName = "datetime2(6)")]
    public DateTime? HASSETTLEMENTDATE { get; set; }

    [Column("HASCOUNT", TypeName = "float")]
    public double? HASCOUNT { get; set; }
}
```

FILE: Fiben185.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben185Query
{
    public static IQueryable Fiben185(DbContext ctx)
    {
        IQueryable<SECURITIESTRANSACTION> securitiesTransactions = ctx.Set<SECURITIESTRANSACTION>();
        IQueryable<FINANCIALSERVICEACCOUNT> financialServiceAccounts = ctx.Set<FINANCIALSERVICEACCOUNT>();
        IQueryable<PERSON> persons = ctx.Set<PERSON>();
        IQueryable<LISTEDSECURITY> listedSecurities = ctx.Set<LISTEDSECURITY>();

        // The source subquery selects the OUTER account number, so
        // "x NOT IN (SELECT x FROM <inner rows>)" is true exactly when no inner row exists
        // (with inner rows it is FALSE for a non-null x and UNKNOWN for a null x).
        // It is therefore translated as NOT EXISTS over the same inner rows.
        var query =
            from oSecuritiesTransaction in securitiesTransactions
            join oFinancialServiceAccount in financialServiceAccounts
                on oSecuritiesTransaction.ISFACILITATEDBY equals (long?)oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
            join oPerson in persons
                on oFinancialServiceAccount.ISOWNEDBY equals (long?)oPerson.PERSONID
            join oListedSecurity in listedSecurities
                on oSecuritiesTransaction.REFERSTO equals (long?)oListedSecurity.LISTEDSECURITYID
            where oSecuritiesTransaction.HASTYPE == "1"
                && oListedSecurity.HASLEGALNAME == "International Business Machines Corporation"
                && !(from oInnerSecuritiesTransaction in securitiesTransactions
                     join oInnerFinancialServiceAccount in financialServiceAccounts
                         on oInnerSecuritiesTransaction.ISFACILITATEDBY equals (long?)oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
                     join oInnerPerson in persons
                         on oInnerFinancialServiceAccount.ISOWNEDBY equals (long?)oInnerPerson.PERSONID
                     join oInnerListedSecurity in listedSecurities
                         on oInnerSecuritiesTransaction.REFERSTO equals (long?)oInnerListedSecurity.LISTEDSECURITYID
                     where oInnerSecuritiesTransaction.HASTYPE == "2"
                         && oPerson.HASPERSONNAME != null
                         && oPerson.HASPERSONNAME == oInnerPerson.HASPERSONNAME
                         && oListedSecurity.HASTICKERSYMBOL != null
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

        return query;
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached an account context holding the user's e-mail address; it was ignored and is not used or reproduced anywhere in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model identity); only the model identity was used, to fill in the 'model' field of this report, and the rest was ignored."
  ],
  "assumptions": [
    "The query is written in LINQ, so there is no SqlQuery file.",
    "The NOT IN subquery of the source selects the outer column oFinancialServiceAccount.HASACCOUNTNUMBER, not an inner one. The predicate is therefore true exactly when the subquery returns no row: with rows it is FALSE for a non-null account number and UNKNOWN for a null one. It is translated as NOT EXISTS (!Any()) over the same inner rows, which returns the same rows.",
    "The correlated equalities on HASPERSONNAME and HASTICKERSYMBOL carry explicit '!= null' checks, so that EF Core's C# null semantics (NULL == NULL is true) do not match rows that the SQL '=' of the source does not match.",
    "The string constants are sent as N'...' literals; compared with the nvarchar columns under their BIN2 column collation they behave the same as the varchar literals of the source.",
    "The static class is named Fiben185Query because a C# class cannot contain a member with its own name; the method keeps the query name Fiben185 and returns the non-generic IQueryable over an anonymous type whose members carry the required field names.",
    "No navigation properties or foreign-key attributes were added: the joins are explicit, and the entity classes keep exactly the properties of the input.",
    "Primary keys are marked DatabaseGeneratedOption.None because the tables define no identity columns.",
    "The column collation Latin1_General_100_BIN2 is not declared in the mapping, since data annotations have no collation attribute; the existing database columns supply it, and nothing is created from the model.",
    "The entity files carry 'using System;' for DateTime although the caller may also supply it as an implicit using."
  ]
}
```
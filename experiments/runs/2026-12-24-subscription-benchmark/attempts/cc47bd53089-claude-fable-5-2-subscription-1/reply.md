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
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben184Query
{
    public static IQueryable Fiben184(DbContext ctx)
    {
        return
            from oSecuritiesTransaction in ctx.Set<SECURITIESTRANSACTION>()
            join oFinancialServiceAccount in ctx.Set<FINANCIALSERVICEACCOUNT>()
                on oSecuritiesTransaction.ISFACILITATEDBY equals (long?)oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
            join oPerson in ctx.Set<PERSON>()
                on oFinancialServiceAccount.ISOWNEDBY equals (long?)oPerson.PERSONID
            join oListedSecurity in ctx.Set<LISTEDSECURITY>()
                on oSecuritiesTransaction.REFERSTO equals (long?)oListedSecurity.LISTEDSECURITYID
            where oSecuritiesTransaction.HASTYPE == "1"
                && oListedSecurity.HASLEGALNAME == "International Business Machines Corporation"
                && !(
                    from oInnerSecuritiesTransaction in ctx.Set<SECURITIESTRANSACTION>()
                    join oInnerFinancialServiceAccount in ctx.Set<FINANCIALSERVICEACCOUNT>()
                        on oInnerSecuritiesTransaction.ISFACILITATEDBY equals (long?)oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
                    join oInnerPerson in ctx.Set<PERSON>()
                        on oInnerFinancialServiceAccount.ISOWNEDBY equals (long?)oInnerPerson.PERSONID
                    join oInnerListedSecurity in ctx.Set<LISTEDSECURITY>()
                        on oInnerSecuritiesTransaction.REFERSTO equals (long?)oInnerListedSecurity.LISTEDSECURITYID
                    where oInnerSecuritiesTransaction.HASTYPE == "2"
                        && oPerson.HASPERSONNAME != null
                        && oInnerPerson.HASPERSONNAME != null
                        && oPerson.HASPERSONNAME == oInnerPerson.HASPERSONNAME
                        && oListedSecurity.HASTICKERSYMBOL != null
                        && oInnerListedSecurity.HASTICKERSYMBOL != null
                        && oListedSecurity.HASTICKERSYMBOL == oInnerListedSecurity.HASTICKERSYMBOL
                    select oInnerSecuritiesTransaction.SECURITIESTRANSACTIONID
                ).Any()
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
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a note carrying the user's account email address; it was ignored and is not used anywhere in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model identity); it was ignored, except that the model identity is used for the 'model' field of this report."
  ],
  "assumptions": [
    "The NOT IN subquery of the source selects oFinancialServiceAccount.HASACCOUNTNUMBER, which is the column of the OUTER account, not of the inner one. So for a given outer row the subquery returns the outer row's own account number once per matching inner row. Under T-SQL three-valued logic the outer row is therefore kept exactly when the subquery returns no row: with a non-empty subquery the NOT IN is FALSE for a non-null account number and UNKNOWN for a null one, and with an empty subquery it is TRUE even for a null one. The query is therefore translated as NOT EXISTS over the same inner joins and filters (LINQ !(...).Any()), which returns the same rows.",
    "The correlated comparisons of the inner query (person name, ticker symbol) are SQL equalities in which NULL matches nothing. EF Core compares with C# null semantics because relational null semantics are off, so explicit '!= null' guards were added to keep NULL from matching NULL.",
    "The inner joins are written as LINQ joins on nullable keys, with the non-nullable primary key cast to long?. I rely on EF Core translating a join key comparison into a plain SQL '=' in the ON clause, so that rows with a NULL foreign key are dropped as in the source.",
    "The projection is an anonymous type whose members have exactly the names oSecuritiesTransaction_hasType, oFinancialServiceAccount_hasAccountNumber, oListedSecurity_hasTickerSymbol, oListedSecurity_hasLegalName and oPerson_hasPersonName, in that order; the method returns the non-generic IQueryable.",
    "A C# member cannot carry the name of its enclosing type, so the static class is named Fiben184Query and the method Fiben184, the name of the query.",
    "The primary keys are mapped with DatabaseGeneratedOption.None, because the tables declare no IDENTITY; this has no effect on the read-only query.",
    "The foreign keys of the database are not modelled as navigations or relationships: the Dapper classes have none, and the query needs only explicit joins.",
    "The string constants are sent by EF Core as N'...' literals against the NVARCHAR columns. The Latin1_General_100_BIN2 collation of the columns governs the comparison exactly as with the varchar literals of the source, so the comparison stays binary and case-sensitive.",
    "The string columns are mapped with [MaxLength(1024)] and the date columns with TypeName datetime2(6) to match the existing tables; no collation attribute is used, since the model creates no table.",
    "The query is written in LINQ, so no SqlQuery file is emitted.",
    "No tool was used and no search was run, either by me or, as far as I can tell, by the interface."
  ]
}
```
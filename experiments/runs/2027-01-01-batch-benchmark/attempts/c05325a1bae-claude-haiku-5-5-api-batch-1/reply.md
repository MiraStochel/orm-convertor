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
    [Column(TypeName = "nvarchar(1024)")]
    public string? HASTICKERSYMBOL { get; set; }

    [MaxLength(1024)]
    [Column(TypeName = "nvarchar(1024)")]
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
    [Column(TypeName = "nvarchar(1024)")]
    public string? HASGENDER { get; set; }

    [Column(TypeName = "datetime2(6)")]
    public DateTime? HASDATEOFBIRTH { get; set; }

    [MaxLength(1024)]
    [Column(TypeName = "nvarchar(1024)")]
    public string? HASPERSONNAME { get; set; }

    [MaxLength(1024)]
    [Column(TypeName = "nvarchar(1024)")]
    public string? HASLASTNAME { get; set; }

    [MaxLength(1024)]
    [Column(TypeName = "nvarchar(1024)")]
    public string? HASFIRSTNAME { get; set; }

    [MaxLength(1024)]
    [Column(TypeName = "nvarchar(1024)")]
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
    [Column(TypeName = "nvarchar(1024)")]
    public string? HASTYPE { get; set; }

    [Column(TypeName = "datetime2(6)")]
    public DateTime? HASSETTLEMENTDATE { get; set; }

    [Column(TypeName = "float")]
    public double? HASCOUNT { get; set; }
}
```

FILE: Fiben185.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben185Query
{
    public static IQueryable Fiben185(DbContext ctx)
    {
        return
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
  "model": "Claude, an AI model made by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace Fiben is kept from the input as a file-scoped namespace in all files.",
    "Fiben185 is a projection, so its method returns non-generic IQueryable and the rows are an anonymous type whose member names are the five field names. The static class is named Fiben185Query because a class cannot share the name of its member.",
    "The NOT IN subquery selects oFinancialServiceAccount.HASACCOUNTNUMBER, which is not defined in the subquery's own FROM clause, so it is a correlated reference to the outer row. Every subquery row therefore carries the outer value X, and NOT IN yields the same rows as NOT EXISTS: a row is kept exactly when no matching inner row exists, including when X is NULL. The translation uses NOT EXISTS.",
    "Under the default null semantics of EF Core (relational null semantics off), == between two nullable operands also matches NULL with NULL, which SQL = does not. The two column-to-column equalities (HASPERSONNAME and HASTICKERSYMBOL) are therefore guarded by explicit != null checks, which makes the generated SQL equal to plain SQL = semantics. Joins are on a nullable foreign key against a non-nullable primary key, so they need no guard.",
    "Constant comparisons (HASTYPE = '1', '2', HASLEGALNAME = '...') are plain equality and keep the column collation Latin1_General_100_BIN2, as in the source.",
    "No navigation properties were added to the entities, to keep the entity classes to the input properties. Relationships are expressed as explicit joins and a correlated Any.",
    "The primary keys are BIGINT without identity in the database, so each key carries DatabaseGenerated(None).",
    "String columns are mapped with MaxLength(1024) and TypeName nvarchar(1024); DATETIME2(6) columns with TypeName datetime2(6); the FLOAT column with TypeName float. These match the table definitions and do not change reading.",
    "No SqlQuery file was written, because the query is written in LINQ.",
    "The {{schema}} placeholder is written as the schema of every table annotation, as the rules require."
  ]
}
```
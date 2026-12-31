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
    [Column("FINANCIALSERVICEACCOUNTID")]
    public long FINANCIALSERVICEACCOUNTID { get; set; }

    [Column("ISOWNEDBY")]
    public long? ISOWNEDBY { get; set; }

    [Column("ISMANAGEDBY")]
    public long? ISMANAGEDBY { get; set; }

    [Column("HASACCOUNTNUMBER")]
    public int? HASACCOUNTNUMBER { get; set; }

    [Column("HASSTARTDATE")]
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
    [Column("LISTEDSECURITYID")]
    public long LISTEDSECURITYID { get; set; }

    [Column("HASLASTTRADEDVALUE")]
    public long? HASLASTTRADEDVALUE { get; set; }

    [Column("HASLISTINGDATE")]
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
    [Column("PERSONID")]
    public long PERSONID { get; set; }

    [Column("HASPLACEOFBIRTH")]
    public long? HASPLACEOFBIRTH { get; set; }

    [Column("HASCITIZENSHIP")]
    public long? HASCITIZENSHIP { get; set; }

    [Column("HASGENDER")]
    [MaxLength(1024)]
    public string? HASGENDER { get; set; }

    [Column("HASDATEOFBIRTH")]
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

    [Column("HASSETTLEMENTDATE")]
    public DateTime? HASSETTLEMENTDATE { get; set; }

    [Column("HASCOUNT")]
    public double? HASCOUNT { get; set; }
}
```

FILE: Fiben185.cs | CSharpQuery

```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben185
{
    public sealed class Row
    {
        public string? oSecuritiesTransaction_hasType { get; set; }

        public int? oFinancialServiceAccount_hasAccountNumber { get; set; }

        public string? oListedSecurity_hasTickerSymbol { get; set; }

        public string? oListedSecurity_hasLegalName { get; set; }

        public string? oPerson_hasPersonName { get; set; }
    }

    public static IQueryable<Row> Fiben185(DbContext ctx)
    {
        var securitiesTransactions = ctx.Set<SECURITIESTRANSACTION>();
        var financialServiceAccounts = ctx.Set<FINANCIALSERVICEACCOUNT>();
        var persons = ctx.Set<PERSON>();
        var listedSecurities = ctx.Set<LISTEDSECURITY>();

        return
            from oSecuritiesTransaction in securitiesTransactions
            join oFinancialServiceAccount in financialServiceAccounts
                on oSecuritiesTransaction.ISFACILITATEDBY equals (long?)oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
            join oPerson in persons
                on oFinancialServiceAccount.ISOWNEDBY equals (long?)oPerson.PERSONID
            join oListedSecurity in listedSecurities
                on oSecuritiesTransaction.REFERSTO equals (long?)oListedSecurity.LISTEDSECURITYID
            where oSecuritiesTransaction.HASTYPE == "1"
                && oListedSecurity.HASLEGALNAME == "International Business Machines Corporation"
                && oFinancialServiceAccount.HASACCOUNTNUMBER.HasValue
                && !((from oInnerSecuritiesTransaction in securitiesTransactions
                      join oInnerFinancialServiceAccount in financialServiceAccounts
                          on oInnerSecuritiesTransaction.ISFACILITATEDBY equals (long?)oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
                      join oInnerPerson in persons
                          on oInnerFinancialServiceAccount.ISOWNEDBY equals (long?)oInnerPerson.PERSONID
                      join oInnerListedSecurity in listedSecurities
                          on oInnerSecuritiesTransaction.REFERSTO equals (long?)oInnerListedSecurity.LISTEDSECURITYID
                      where oInnerSecuritiesTransaction.HASTYPE == "2"
                          && oInnerPerson.HASPERSONNAME == oPerson.HASPERSONNAME
                          && oInnerListedSecurity.HASTICKERSYMBOL == oListedSecurity.HASTICKERSYMBOL
                      select oInnerFinancialServiceAccount.HASACCOUNTNUMBER
                     ).Any(oInnerAccountNumber => oInnerAccountNumber == null
                         || oInnerAccountNumber == oFinancialServiceAccount.HASACCOUNTNUMBER))
            select new Row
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
  "model": "Claude (Anthropic); the exact model version is not disclosed to me in this session, so I cannot name it more precisely.",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The literal text {{schema}} is written as the Schema of every [Table] attribute; it is substituted with the real schema before compilation. Table and column names equal the class and property names, but [Table] and [Column] are still written explicitly so the mapping does not depend on conventions.",
    "The four entity classes are mapped as independent entity types: the input classes carry the foreign keys as plain scalar columns and no navigation properties, so no relationships, navigations or shadow FKs are configured. [Key] marks the primary keys; no [DatabaseGenerated] is set because the translation only reads.",
    "The NVARCHAR(1024) columns are annotated with [MaxLength(1024)] to mirror the store definition; DATETIME2(6) is left to the DateTime? convention and FLOAT to the double? convention. Nothing is created or altered by the translation.",
    "Join keys: the foreign key columns are nullable long (ISFACILITATEDBY, REFERSTO, ISOWNEDBY) while the referenced primary keys are non-nullable long, so an explicit (long?) conversion is written on the primary key side of every join so that both key selectors have type long?. This mirrors the INNER JOINs of the source; EF Core renders these as INNER JOINs on the same columns.",
    "The source NOT IN subquery is reproduced with SQL three-valued logic rather than a plain LINQ Contains, because EF Core translates Contains into an EXISTS equality comparison and would not exclude rows when the subquery contains NULL. A row passes when the outer oFinancialServiceAccount.HASACCOUNTNUMBER is not NULL (HasValue) and no inner row has either a NULL account number or a value equal to it: !subquery.Any(v => v == null || v == outer). This is exactly SQL 'NOT IN' semantics, and it becomes one NOT EXISTS in the generated SQL.",
    "The subquery stays correlated on oPerson.HASPERSONNAME and oListedSecurity.HASTICKERSYMBOL and keeps the same four INNER JOINs and the HASTYPE = '2' filter as the source.",
    "The projection cannot be an anonymous type in a named return type (IQueryable<T> is not covariant), so the query file declares a public sealed nested class Fiben185.Row whose five members carry exactly the names and types the caller reads. It is not in an entity file, so it is not registered as an entity type.",
    "The query is written in LINQ against ctx.Set<TEntity>(), so no SqlQuery file is produced and no raw SQL text is used.",
    "The query class and the query method are both named Fiben185, after the source query file Fiben185.sql; the method takes only DbContext ctx, as the caller passes no other argument. It returns the IQueryable without executing it.",
    "String literals '1', '2' and 'International Business Machines Corporation' are sent by EF Core as parameters; compared against the Latin1_General_100_BIN2 columns the column's explicit collation still wins, as with the literals of the source SQL, so the comparisons stay binary/case-sensitive."
  ]
}
```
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

    [MaxLength(1024)]
    [Column("HASTICKERSYMBOL")]
    public string? HASTICKERSYMBOL { get; set; }

    [MaxLength(1024)]
    [Column("HASLEGALNAME")]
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
    [Column("PERSONID")]
    public long PERSONID { get; set; }

    [Column("HASPLACEOFBIRTH")]
    public long? HASPLACEOFBIRTH { get; set; }

    [Column("HASCITIZENSHIP")]
    public long? HASCITIZENSHIP { get; set; }

    [MaxLength(1024)]
    [Column("HASGENDER")]
    public string? HASGENDER { get; set; }

    [Column("HASDATEOFBIRTH", TypeName = "datetime2(6)")]
    public DateTime? HASDATEOFBIRTH { get; set; }

    [MaxLength(1024)]
    [Column("HASPERSONNAME")]
    public string? HASPERSONNAME { get; set; }

    [MaxLength(1024)]
    [Column("HASLASTNAME")]
    public string? HASLASTNAME { get; set; }

    [MaxLength(1024)]
    [Column("HASFIRSTNAME")]
    public string? HASFIRSTNAME { get; set; }

    [MaxLength(1024)]
    [Column("HASMIDDLENAMEORINITIAL")]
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
    [Column("SECURITIESTRANSACTIONID")]
    public long SECURITIESTRANSACTIONID { get; set; }

    [Column("ISFACILITATEDBY")]
    public long? ISFACILITATEDBY { get; set; }

    [Column("HASPRICE")]
    public long? HASPRICE { get; set; }

    [Column("REFERSTO")]
    public long? REFERSTO { get; set; }

    [MaxLength(1024)]
    [Column("HASTYPE")]
    public string? HASTYPE { get; set; }

    [Column("HASSETTLEMENTDATE", TypeName = "datetime2(6)")]
    public DateTime? HASSETTLEMENTDATE { get; set; }

    [Column("HASCOUNT")]
    public double? HASCOUNT { get; set; }
}
```

FILE: Fiben184Row.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[NotMapped]
public class Fiben184Row
{
    public string? oSecuritiesTransaction_hasType { get; set; }

    public int? oFinancialServiceAccount_hasAccountNumber { get; set; }

    public string? oListedSecurity_hasTickerSymbol { get; set; }

    public string? oListedSecurity_hasLegalName { get; set; }

    public string? oPerson_hasPersonName { get; set; }
}
```

FILE: Fiben184.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben184Query
{
    public static IQueryable<Fiben184Row> Fiben184(DbContext ctx)
    {
        return ctx.Set<SECURITIESTRANSACTION>()
            .Join(
                ctx.Set<FINANCIALSERVICEACCOUNT>(),
                oSecuritiesTransaction => oSecuritiesTransaction.ISFACILITATEDBY,
                oFinancialServiceAccount => oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID,
                (oSecuritiesTransaction, oFinancialServiceAccount) => new { oSecuritiesTransaction, oFinancialServiceAccount })
            .Join(
                ctx.Set<PERSON>(),
                j => j.oFinancialServiceAccount.ISOWNEDBY,
                oPerson => oPerson.PERSONID,
                (j, oPerson) => new { j.oSecuritiesTransaction, j.oFinancialServiceAccount, oPerson })
            .Join(
                ctx.Set<LISTEDSECURITY>(),
                j => j.oSecuritiesTransaction.REFERSTO,
                oListedSecurity => oListedSecurity.LISTEDSECURITYID,
                (j, oListedSecurity) => new { j.oSecuritiesTransaction, j.oFinancialServiceAccount, j.oPerson, oListedSecurity })
            .Where(x => x.oSecuritiesTransaction.HASTYPE == "1"
                && x.oListedSecurity.HASLEGALNAME == "International Business Machines Corporation"
                && !ctx.Set<SECURITIESTRANSACTION>()
                    .Join(
                        ctx.Set<FINANCIALSERVICEACCOUNT>(),
                        oInnerSecuritiesTransaction => oInnerSecuritiesTransaction.ISFACILITATEDBY,
                        oInnerFinancialServiceAccount => oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID,
                        (oInnerSecuritiesTransaction, oInnerFinancialServiceAccount) => new { oInnerSecuritiesTransaction, oInnerFinancialServiceAccount })
                    .Join(
                        ctx.Set<PERSON>(),
                        k => k.oInnerFinancialServiceAccount.ISOWNEDBY,
                        oInnerPerson => oInnerPerson.PERSONID,
                        (k, oInnerPerson) => new { k.oInnerSecuritiesTransaction, oInnerPerson })
                    .Join(
                        ctx.Set<LISTEDSECURITY>(),
                        k => k.oInnerSecuritiesTransaction.REFERSTO,
                        oInnerListedSecurity => oInnerListedSecurity.LISTEDSECURITYID,
                        (k, oInnerListedSecurity) => new { k.oInnerSecuritiesTransaction, k.oInnerPerson, oInnerListedSecurity })
                    .Any(k => k.oInnerSecuritiesTransaction.HASTYPE == "2"
                        && x.oPerson.HASPERSONNAME != null
                        && k.oInnerPerson.HASPERSONNAME != null
                        && x.oPerson.HASPERSONNAME == k.oInnerPerson.HASPERSONNAME
                        && x.oListedSecurity.HASTICKERSYMBOL != null
                        && k.oInnerListedSecurity.HASTICKERSYMBOL != null
                        && x.oListedSecurity.HASTICKERSYMBOL == k.oInnerListedSecurity.HASTICKERSYMBOL))
            .Select(x => new Fiben184Row
            {
                oSecuritiesTransaction_hasType = x.oSecuritiesTransaction.HASTYPE,
                oFinancialServiceAccount_hasAccountNumber = x.oFinancialServiceAccount.HASACCOUNTNUMBER,
                oListedSecurity_hasTickerSymbol = x.oListedSecurity.HASTICKERSYMBOL,
                oListedSecurity_hasLegalName = x.oListedSecurity.HASLEGALNAME,
                oPerson_hasPersonName = x.oPerson.HASPERSONNAME
            });
    }
}
```

REPORT:

```json
{
  "model": "Claude (made by Anthropic); the exact version is not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input namespace Fiben is kept for all entity and query files; the schema placeholder {{schema}} is written in every Table attribute.",
    "Entity classes keep the input class names; each is mapped to the table of the same name in {{schema}} with [Table], and each column keeps the property name. Primary keys carry [DatabaseGenerated(None)] because the DDL has no IDENTITY.",
    "Column types follow the DDL: BIGINT as long, INT as int, FLOAT as double, DATETIME2(6) via TypeName, NVARCHAR(1024) via MaxLength(1024). Collations are not set by the translation; the column collation Latin1_General_100_BIN2 governs every comparison, as in the source SQL.",
    "No navigation properties and no fluent configuration are added; the joins are written explicitly.",
    "The source SQL has no SQL-through-EF form because the query is written in LINQ, so no SqlQuery file is produced.",
    "The source NOT IN subquery selects the outer row's HASACCOUNTNUMBER, a correlated reference, so each inner row yields the value of the outer row itself. Under SQL semantics NOT IN is therefore true exactly when the correlated subquery returns no row, including for NULL account numbers. The translation uses NOT EXISTS over the same joins and conditions, which is equivalent.",
    "With relational null semantics off, EF Core would match NULL to NULL in a plain equality of two nullable columns, which SQL does not. The two comparisons of nullable columns (HASPERSONNAME and HASTICKERSYMBOL) are therefore guarded by IS NOT NULL checks written in C#, so only SQL-equal, non-null values match.",
    "The INNER JOINs are written as explicit Join calls over the non-null primary keys on the right side, so they are inner joins and drop rows with NULL foreign keys, as the source does.",
    "The result is a bag with duplicates preserved, as in the source; the row order is not compared.",
    "The query returns IQueryable<Fiben184Row>, a generic projection type, rather than a non-generic IQueryable, so the caller can enumerate the rows by name.",
    "Fiben184Row is marked [NotMapped], so the caller does not register it as an entity type; the class is used only as a projection target.",
    "The static class holding the method is named Fiben184Query, because a method cannot share its name with the enclosing class.",
    "The method does not run the query and uses no tracking, since it is a projection."
  ]
}
```
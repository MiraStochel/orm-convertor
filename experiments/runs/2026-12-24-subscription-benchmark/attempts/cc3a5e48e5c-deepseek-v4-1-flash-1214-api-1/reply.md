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

    [Column("HASCOUNT", TypeName = "float")]
    public double? HASCOUNT { get; set; }
}
```
FILE: Fiben117.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben117Query
{
    public static IQueryable Fiben117(DbContext ctx)
    {
        return
            from oSecuritiesTransaction in ctx.Set<SECURITIESTRANSACTION>()
            join oListedSecurity in ctx.Set<LISTEDSECURITY>()
                on oSecuritiesTransaction.REFERSTO equals (long?)oListedSecurity.LISTEDSECURITYID
            join FinancialServiceAccount1 in ctx.Set<FINANCIALSERVICEACCOUNT>()
                on oSecuritiesTransaction.ISFACILITATEDBY equals (long?)FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
            join oPerson in ctx.Set<PERSON>()
                on FinancialServiceAccount1.ISOWNEDBY equals (long?)oPerson.PERSONID
            where oSecuritiesTransaction.HASTYPE == "2"
                && oSecuritiesTransaction.HASSETTLEMENTDATE >= new DateTime(2016, 1, 1, 0, 0, 0)
                && oSecuritiesTransaction.HASSETTLEMENTDATE <= new DateTime(2016, 12, 31, 23, 59, 0)
                && (from oInnerSecuritiesTransaction in ctx.Set<SECURITIESTRANSACTION>()
                    join oInnerListedSecurity in ctx.Set<LISTEDSECURITY>()
                        on oInnerSecuritiesTransaction.REFERSTO equals (long?)oInnerListedSecurity.LISTEDSECURITYID
                    join innerFinancialServiceAccount1 in ctx.Set<FINANCIALSERVICEACCOUNT>()
                        on oInnerSecuritiesTransaction.ISFACILITATEDBY equals (long?)innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
                    join oInnerPerson in ctx.Set<PERSON>()
                        on innerFinancialServiceAccount1.ISOWNEDBY equals (long?)oInnerPerson.PERSONID
                    where oInnerSecuritiesTransaction.HASTYPE == "2"
                        && oInnerPerson.HASPERSONNAME == "Koji Lucas"
                        && oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= new DateTime(2016, 1, 1, 0, 0, 0)
                        && oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= new DateTime(2016, 12, 31, 23, 59, 0)
                    select oInnerListedSecurity.HASLEGALNAME).Contains(oListedSecurity.HASLEGALNAME)
            select new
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
  "model": "GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input namespace Fiben is preserved in all entity and query files.",
    "The literal {{schema}} is used as the schema in every table annotation, to be replaced before compilation.",
    "Primary-key columns are non-generated because the supplied table definitions contain no identity specification.",
    "datetime2(6), bigint, int, float, nvarchar(1024), and CLR nullability are reflected with data annotations; column collation remains governed by the existing database columns.",
    "The SQL IN subquery is expressed with Queryable.Contains over a subquery, which preserves the source row filtering under the caller's stated relational null-semantics-off configuration.",
    "The two settlement-date boundaries are represented as exact DateTime values 2016-01-01 00:00:00 and 2016-12-31 23:59:00.",
    "The projection is an anonymous type whose member names exactly match the source aliases, and the query method returns non-generic IQueryable."
  ]
}
```
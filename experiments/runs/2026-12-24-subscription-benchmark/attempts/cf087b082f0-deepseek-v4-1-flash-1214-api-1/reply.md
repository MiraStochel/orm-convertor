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

    [Column("HASTICKERSYMBOL", TypeName = "nvarchar(1024)")]
    public string? HASTICKERSYMBOL { get; set; }

    [Column("HASLEGALNAME", TypeName = "nvarchar(1024)")]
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

    [Column("HASGENDER", TypeName = "nvarchar(1024)")]
    public string? HASGENDER { get; set; }

    [Column("HASDATEOFBIRTH", TypeName = "datetime2(6)")]
    public DateTime? HASDATEOFBIRTH { get; set; }

    [Column("HASPERSONNAME", TypeName = "nvarchar(1024)")]
    public string? HASPERSONNAME { get; set; }

    [Column("HASLASTNAME", TypeName = "nvarchar(1024)")]
    public string? HASLASTNAME { get; set; }

    [Column("HASFIRSTNAME", TypeName = "nvarchar(1024)")]
    public string? HASFIRSTNAME { get; set; }

    [Column("HASMIDDLENAMEORINITIAL", TypeName = "nvarchar(1024)")]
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

    [Column("HASTYPE", TypeName = "nvarchar(1024)")]
    public string? HASTYPE { get; set; }

    [Column("HASSETTLEMENTDATE", TypeName = "datetime2(6)")]
    public DateTime? HASSETTLEMENTDATE { get; set; }

    [Column("HASCOUNT", TypeName = "float")]
    public double? HASCOUNT { get; set; }
}
```

FILE: Fiben115.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben115Query
{
    public static IQueryable Fiben115(DbContext ctx)
    {
        return
            from oSecuritiesTransaction in ctx.Set<SECURITIESTRANSACTION>()
            join oListedSecurity in ctx.Set<LISTEDSECURITY>()
                on oSecuritiesTransaction.REFERSTO equals oListedSecurity.LISTEDSECURITYID
            join FinancialServiceAccount1 in ctx.Set<FINANCIALSERVICEACCOUNT>()
                on oSecuritiesTransaction.ISFACILITATEDBY equals FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
            join oPerson in ctx.Set<PERSON>()
                on FinancialServiceAccount1.ISOWNEDBY equals oPerson.PERSONID
            where oSecuritiesTransaction.HASTYPE == "1"
                && (from oInnerSecuritiesTransaction in ctx.Set<SECURITIESTRANSACTION>()
                    join oInnerListedSecurity in ctx.Set<LISTEDSECURITY>()
                        on oInnerSecuritiesTransaction.REFERSTO equals oInnerListedSecurity.LISTEDSECURITYID
                    join innerFinancialServiceAccount1 in ctx.Set<FINANCIALSERVICEACCOUNT>()
                        on oInnerSecuritiesTransaction.ISFACILITATEDBY equals innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
                    join oInnerPerson in ctx.Set<PERSON>()
                        on innerFinancialServiceAccount1.ISOWNEDBY equals oInnerPerson.PERSONID
                    where oInnerSecuritiesTransaction.HASTYPE == "1"
                        && oInnerPerson.HASPERSONNAME == "Koji Lucas"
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
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The schema placeholder {{schema}} is written literally in every [Table] annotation, as required.",
    "The SQL IN subquery is represented by Queryable.Contains over the corresponding LINQ subquery; with relational null semantics disabled, this preserves the original comparison semantics.",
    "Explicit joins are used instead of navigation properties, so no relationship configuration is needed.",
    "Primary keys are marked DatabaseGeneratedOption.None because the supplied table definitions contain no identity or computed columns.",
    "Column TypeName annotations reproduce the declared datetime2(6), nvarchar(1024), and float store types where they differ from EF Core's unconstrained defaults."
  ]
}
```
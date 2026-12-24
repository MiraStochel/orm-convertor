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

FILE: Fiben115.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben115Query
{
    public static IQueryable Fiben115(DbContext ctx)
    {
        var innerLegalNames =
            from oInnerSecuritiesTransaction in ctx.Set<SECURITIESTRANSACTION>()
            join oInnerListedSecurity in ctx.Set<LISTEDSECURITY>()
                on oInnerSecuritiesTransaction.REFERSTO equals (long?)oInnerListedSecurity.LISTEDSECURITYID
            join innerFinancialServiceAccount1 in ctx.Set<FINANCIALSERVICEACCOUNT>()
                on oInnerSecuritiesTransaction.ISFACILITATEDBY equals (long?)innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
            join oInnerPerson in ctx.Set<PERSON>()
                on innerFinancialServiceAccount1.ISOWNEDBY equals (long?)oInnerPerson.PERSONID
            where oInnerSecuritiesTransaction.HASTYPE == "1"
                && oInnerPerson.HASPERSONNAME == "Koji Lucas"
            select oInnerListedSecurity.HASLEGALNAME;

        return
            from oSecuritiesTransaction in ctx.Set<SECURITIESTRANSACTION>()
            join oListedSecurity in ctx.Set<LISTEDSECURITY>()
                on oSecuritiesTransaction.REFERSTO equals (long?)oListedSecurity.LISTEDSECURITYID
            join FinancialServiceAccount1 in ctx.Set<FINANCIALSERVICEACCOUNT>()
                on oSecuritiesTransaction.ISFACILITATEDBY equals (long?)FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
            join oPerson in ctx.Set<PERSON>()
                on FinancialServiceAccount1.ISOWNEDBY equals (long?)oPerson.PERSONID
            where oSecuritiesTransaction.HASTYPE == "1"
                && oListedSecurity.HASLEGALNAME != null
                && innerLegalNames.Contains(oListedSecurity.HASLEGALNAME)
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
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder with the user's account e-mail address; it was ignored and not used in the translation.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "The query is written in LINQ, so no SqlQuery file is included.",
    "The static class is named Fiben115Query because C# does not allow a method to have the same name as its enclosing class; the method keeps the query name Fiben115.",
    "The projection is an anonymous type whose members have exactly the six requested names, with types string?, string?, string?, string?, DateTime?, double?; the method returns the non-generic IQueryable.",
    "The filter 'HASLEGALNAME != null' was added to the outer query to reproduce the three-valued logic of the SQL IN: a NULL legal name never matches, whereas the C# null semantics of Contains would match NULL against NULL.",
    "The string literals '1' and 'Koji Lucas' are sent by EF Core as nvarchar constants (N'...'); compared with the nvarchar BIN2 columns this gives the same result as the varchar literals of the source.",
    "No navigation properties or relationships were added: the entities keep exactly the scalar properties of the input and the joins are written explicitly on the foreign-key columns, giving the same INNER JOINs as the source.",
    "The column collation Latin1_General_100_BIN2 cannot be expressed with mapping attributes; it is not needed because the tables already exist and comparisons use the collation of the database columns.",
    "The primary keys are mapped with DatabaseGeneratedOption.None because the tables define no IDENTITY columns.",
    "The explicit 'using System;' and 'using System.Linq;' directives duplicate the implicit usings of the caller; this only produces a hidden diagnostic and makes the files self-contained."
  ]
}
```
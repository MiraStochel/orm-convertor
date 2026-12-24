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
        var settlementFrom = new DateTime(2016, 1, 1, 0, 0, 0);
        var settlementTo = new DateTime(2016, 12, 31, 23, 59, 0);

        var innerLegalNames =
            from oInnerSecuritiesTransaction in ctx.Set<SECURITIESTRANSACTION>()
            join oInnerListedSecurity in ctx.Set<LISTEDSECURITY>()
                on oInnerSecuritiesTransaction.REFERSTO equals (long?)oInnerListedSecurity.LISTEDSECURITYID
            join innerFinancialServiceAccount1 in ctx.Set<FINANCIALSERVICEACCOUNT>()
                on oInnerSecuritiesTransaction.ISFACILITATEDBY equals (long?)innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
            join oInnerPerson in ctx.Set<PERSON>()
                on innerFinancialServiceAccount1.ISOWNEDBY equals (long?)oInnerPerson.PERSONID
            where oInnerSecuritiesTransaction.HASTYPE == "2"
                && oInnerPerson.HASPERSONNAME == "Koji Lucas"
                && oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= settlementFrom
                && oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= settlementTo
            select oInnerListedSecurity.HASLEGALNAME;

        var query =
            from oSecuritiesTransaction in ctx.Set<SECURITIESTRANSACTION>()
            join oListedSecurity in ctx.Set<LISTEDSECURITY>()
                on oSecuritiesTransaction.REFERSTO equals (long?)oListedSecurity.LISTEDSECURITYID
            join FinancialServiceAccount1 in ctx.Set<FINANCIALSERVICEACCOUNT>()
                on oSecuritiesTransaction.ISFACILITATEDBY equals (long?)FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
            join oPerson in ctx.Set<PERSON>()
                on FinancialServiceAccount1.ISOWNEDBY equals (long?)oPerson.PERSONID
            where oSecuritiesTransaction.HASTYPE == "2"
                && oSecuritiesTransaction.HASSETTLEMENTDATE >= settlementFrom
                && oSecuritiesTransaction.HASSETTLEMENTDATE <= settlementTo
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

        return query;
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a context block identifying the user's account (an email address); it was ignored and is not reproduced here.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model name); it was ignored for the translation, apart from the model name given in this report."
  ],
  "assumptions": [
    "The query is written in LINQ, so no SqlQuery file is included.",
    "The static class holding the query is named Fiben117Query, because C# does not allow a method to carry the name of its enclosing class; the method itself is named Fiben117 and takes only DbContext ctx.",
    "The query returns the non-generic IQueryable over an anonymous type whose members carry the six names of the source columns, in the source order.",
    "The date literals of the source are passed as DateTime values (2016-01-01 00:00:00 and 2016-12-31 23:59:00), which EF Core sends as datetime2(6) parameters; this matches the implicit conversion of the string literals to the datetime2(6) column in the source.",
    "The explicit check HASLEGALNAME != null before Contains reproduces the SQL semantics of IN, where a NULL legal name never matches; without it the C# null semantics of EF Core could match a NULL against a NULL in the subquery.",
    "The inner joins compare a nullable foreign-key column with a non-nullable key through a cast to long?, which EF Core translates into a plain equality in the ON clause, so rows with a NULL foreign key are dropped as in the source.",
    "The column collation Latin1_General_100_BIN2 is not expressed in the entity classes, since no data annotation exists for it and the tables are not created by the translation; the comparisons run in the database and so use the collation of the columns, as in the source.",
    "The foreign keys of the database are not modelled as relationships, since the input classes have no navigation properties and the query uses explicit joins.",
    "The key properties are marked DatabaseGeneratedOption.None because the key columns are BIGINT NOT NULL without IDENTITY.",
    "The string columns are mapped as Unicode with MaxLength(1024), which corresponds to NVARCHAR(1024); the date columns are mapped with the type name datetime2(6) and HASCOUNT with float.",
    "The using directives for System and System.Linq are repeated in the files although the caller supplies them as implicit usings; this is redundant but compiles without error."
  ]
}
```
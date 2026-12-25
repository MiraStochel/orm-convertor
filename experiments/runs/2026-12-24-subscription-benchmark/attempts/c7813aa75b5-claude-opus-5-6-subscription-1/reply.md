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

FILE: Fiben124.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben124Query
{
    public static IQueryable Fiben124(DbContext ctx)
    {
        IQueryable<string?> innerNames =
            from oInnerSecuritiesTransaction in ctx.Set<SECURITIESTRANSACTION>()
            join oInnerFinancialServiceAccount in ctx.Set<FINANCIALSERVICEACCOUNT>()
                on oInnerSecuritiesTransaction.ISFACILITATEDBY equals (long?)oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
            join oInnerPerson in ctx.Set<PERSON>()
                on oInnerFinancialServiceAccount.ISOWNEDBY equals (long?)oInnerPerson.PERSONID
            join oInnerListedSecurity in ctx.Set<LISTEDSECURITY>()
                on oInnerSecuritiesTransaction.REFERSTO equals (long?)oInnerListedSecurity.LISTEDSECURITYID
            where oInnerSecuritiesTransaction.HASTYPE == "1"
                && oInnerListedSecurity.HASLEGALNAME == "Alphabet Inc."
                && oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= new DateTime(2016, 1, 1, 0, 0, 0)
                && oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= new DateTime(2019, 12, 31, 23, 59, 0)
            select oInnerPerson.HASPERSONNAME;

        // SQL NOT IN: a row is kept only if no inner name is equal to it and no comparison is
        // UNKNOWN, that is, neither side of any comparison is NULL.
        return
            from oPerson in ctx.Set<PERSON>()
            join oFinancialServiceAccount in ctx.Set<FINANCIALSERVICEACCOUNT>()
                on (long?)oPerson.PERSONID equals oFinancialServiceAccount.ISOWNEDBY
            where !innerNames.Any(name =>
                name == null
                || oPerson.HASPERSONNAME == null
                || name == oPerson.HASPERSONNAME)
            select new { oPerson_hasPersonName = oPerson.HASPERSONNAME };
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
    "The interface supplied the user's e-mail address; it was not used in the translation.",
    "The interface supplied environment details (agent and shell description, working directory, operating system, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "NOT IN is translated as a negated Any whose predicate also matches when either side is NULL. This keeps the three-valued logic of T-SQL: a NULL in the subquery removes every row, and a NULL outer name is kept only when the subquery is empty.",
    "The NOT IN condition stands in the ON clause of an inner join in the source; it is written in the where clause, which is equivalent for an inner join.",
    "Duplicate rows are kept, one per owned account, because the source has no DISTINCT.",
    "The date literals of the source are written as DateTime constants compared with datetime2(6) columns.",
    "The keys are marked as not database-generated because the tables declare no IDENTITY.",
    "The foreign keys are mapped as scalar properties only, without navigation properties, as in the input classes.",
    "The collation of the string columns is not mapped, because attributes cannot express it and comparisons use the collation of the columns in the database.",
    "The query class is named Fiben124Query because a C# class cannot contain a method with its own name; the method keeps the name Fiben124.",
    "The code was neither compiled nor run."
  ]
}
```
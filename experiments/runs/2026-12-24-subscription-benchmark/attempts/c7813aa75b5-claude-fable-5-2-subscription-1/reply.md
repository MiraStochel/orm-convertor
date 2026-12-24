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

    [Column("HASTICKERSYMBOL", TypeName = "nvarchar(1024)")]
    [MaxLength(1024)]
    public string? HASTICKERSYMBOL { get; set; }

    [Column("HASLEGALNAME", TypeName = "nvarchar(1024)")]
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

    [Column("HASGENDER", TypeName = "nvarchar(1024)")]
    [MaxLength(1024)]
    public string? HASGENDER { get; set; }

    [Column("HASDATEOFBIRTH", TypeName = "datetime2(6)")]
    public DateTime? HASDATEOFBIRTH { get; set; }

    [Column("HASPERSONNAME", TypeName = "nvarchar(1024)")]
    [MaxLength(1024)]
    public string? HASPERSONNAME { get; set; }

    [Column("HASLASTNAME", TypeName = "nvarchar(1024)")]
    [MaxLength(1024)]
    public string? HASLASTNAME { get; set; }

    [Column("HASFIRSTNAME", TypeName = "nvarchar(1024)")]
    [MaxLength(1024)]
    public string? HASFIRSTNAME { get; set; }

    [Column("HASMIDDLENAMEORINITIAL", TypeName = "nvarchar(1024)")]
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

    [Column("HASTYPE", TypeName = "nvarchar(1024)")]
    [MaxLength(1024)]
    public string? HASTYPE { get; set; }

    [Column("HASSETTLEMENTDATE", TypeName = "datetime2(6)")]
    public DateTime? HASSETTLEMENTDATE { get; set; }

    [Column("HASCOUNT", TypeName = "float")]
    public double? HASCOUNT { get; set; }
}
```

FILE: Fiben124.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben124Query
{
    public static IQueryable Fiben124(DbContext ctx)
    {
        DateTime settlementFrom = new DateTime(2016, 1, 1, 0, 0, 0);
        DateTime settlementTo = new DateTime(2019, 12, 31, 23, 59, 0);

        // SQL "x NOT IN (subquery)" is true only when no row s of the subquery makes "s = x" true or unknown,
        // i.e. NOT EXISTS (subquery WHERE s IS NULL OR x IS NULL OR s = x). This keeps the three-valued
        // semantics of the source (NULL names on either side) instead of the C# semantics of Contains.
        return
            from oPerson in ctx.Set<PERSON>()
            join oFinancialServiceAccount in ctx.Set<FINANCIALSERVICEACCOUNT>()
                on (long?)oPerson.PERSONID equals oFinancialServiceAccount.ISOWNEDBY
            where !(
                    from oInnerSecuritiesTransaction in ctx.Set<SECURITIESTRANSACTION>()
                    join oInnerFinancialServiceAccount in ctx.Set<FINANCIALSERVICEACCOUNT>()
                        on oInnerSecuritiesTransaction.ISFACILITATEDBY equals (long?)oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
                    join oInnerPerson in ctx.Set<PERSON>()
                        on oInnerFinancialServiceAccount.ISOWNEDBY equals (long?)oInnerPerson.PERSONID
                    join oInnerListedSecurity in ctx.Set<LISTEDSECURITY>()
                        on oInnerSecuritiesTransaction.REFERSTO equals (long?)oInnerListedSecurity.LISTEDSECURITYID
                    where oInnerSecuritiesTransaction.HASTYPE == "1"
                        && oInnerListedSecurity.HASLEGALNAME == "Alphabet Inc."
                        && oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= settlementFrom
                        && oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= settlementTo
                    select oInnerPerson.HASPERSONNAME
                ).Any(oInnerPerson_hasPersonName =>
                    oInnerPerson_hasPersonName == null
                    || oPerson.HASPERSONNAME == null
                    || oInnerPerson_hasPersonName == oPerson.HASPERSONNAME)
            select new { oPerson_hasPersonName = oPerson.HASPERSONNAME };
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
    "A system prompt from the interface describing the agent and its environment (working directory, platform, shell, OS version, current date, model name) - ignored for the translation, apart from the model name reported here",
    "An automatically attached context note with the user's email address - ignored and not used"
  ],
  "assumptions": [
    "The query class is named Fiben124Query and its method Fiben124, because C# forbids a member with the same name as its enclosing type.",
    "The projection is an anonymous type with the single member oPerson_hasPersonName, and the method returns the non-generic IQueryable.",
    "NOT IN is translated as NOT EXISTS over the subquery with the predicate (inner name IS NULL OR outer name IS NULL OR inner name = outer name), which reproduces the three-valued SQL semantics of NOT IN (a NULL outer name passes only when the subquery is empty; a NULL in the subquery removes all rows), rather than the C# semantics of Contains.",
    "The NOT IN condition of the ON clause of the inner join is written as a where clause, which is equivalent for an inner join.",
    "The date literals '2016-01-01 00:00:00.000' and '2019-12-31 23:59:00.000' are passed as DateTime values (constants or parameters typed datetime2(6) by the column mapping), which compare the same as the implicitly converted string literals of the source.",
    "The string literals '1' and 'Alphabet Inc.' are sent as Unicode literals; the comparison uses the Latin1_General_100_BIN2 collation of the columns, as in the source.",
    "No navigation properties or relationships are mapped, since the input classes have none; the joins are written explicitly on the foreign-key columns.",
    "The column collation cannot be expressed with data annotations and is left to the existing database; the tables are not created by the translation.",
    "The primary keys are marked DatabaseGeneratedOption.None because the key columns are not identity columns.",
    "No SQL file is produced because the query is written in LINQ.",
    "Nothing was compiled or run; the translation is untested."
  ]
}
```
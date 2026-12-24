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

FILE: HOLDING.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("HOLDING", Schema = "{{schema}}")]
public class HOLDING
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("HOLDINGID")]
    public long HOLDINGID { get; set; }

    [Column("ISHELDBY")]
    public long? ISHELDBY { get; set; }

    [Column("REFERSTO")]
    public long? REFERSTO { get; set; }

    [Column("HASDESCRIPTION")]
    [MaxLength(1024)]
    public string? HASDESCRIPTION { get; set; }

    [Column("HASCOUNT")]
    public double? HASCOUNT { get; set; }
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

FILE: Fiben211.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben211Query
{
    public static IQueryable Fiben211(DbContext ctx)
    {
        // Total of the IBM holdings per manager name.
        // Rows with a NULL count and managers with a NULL name are filtered out:
        // in the source such a group can never satisfy the HAVING comparison
        // (SUM is NULL, or the correlated equality on a NULL name finds no row).
        var ibmTotals =
            from oHolding in ctx.Set<HOLDING>()
            join oListedSecurity in ctx.Set<LISTEDSECURITY>()
                on oHolding.REFERSTO equals (long?)oListedSecurity.LISTEDSECURITYID
            join FinancialServiceAccount1 in ctx.Set<FINANCIALSERVICEACCOUNT>()
                on oHolding.ISHELDBY equals (long?)FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
            join oPerson in ctx.Set<PERSON>()
                on FinancialServiceAccount1.ISMANAGEDBY equals (long?)oPerson.PERSONID
            where oListedSecurity.HASLEGALNAME == "International Business Machines Corporation"
                && oHolding.HASCOUNT != null
                && oPerson.HASPERSONNAME != null
            group oHolding by oPerson.HASPERSONNAME into g
            select new { Name = g.Key, Total = g.Sum(x => x.HASCOUNT) };

        // Total of the MSFT holdings per manager name (the correlated subquery of the source).
        var msftTotals =
            from oInnerHolding in ctx.Set<HOLDING>()
            join oInnerListedSecurity in ctx.Set<LISTEDSECURITY>()
                on oInnerHolding.REFERSTO equals (long?)oInnerListedSecurity.LISTEDSECURITYID
            join innerFinancialServiceAccount1 in ctx.Set<FINANCIALSERVICEACCOUNT>()
                on oInnerHolding.ISHELDBY equals (long?)innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
            join oInnerPerson in ctx.Set<PERSON>()
                on innerFinancialServiceAccount1.ISMANAGEDBY equals (long?)oInnerPerson.PERSONID
            where oInnerListedSecurity.HASTICKERSYMBOL == "MSFT"
                && oInnerHolding.HASCOUNT != null
                && oInnerPerson.HASPERSONNAME != null
            group oInnerHolding by oInnerPerson.HASPERSONNAME into g
            select new { Name = g.Key, Total = g.Sum(x => x.HASCOUNT) };

        // HAVING SUM(outer) > (correlated SUM(inner)): the inner join keeps only the names
        // that have a non-NULL inner sum, exactly the names for which the comparison can be true.
        return
            from o in ibmTotals
            join i in msftTotals on o.Name equals i.Name
            where o.Total > i.Total
            select new
            {
                AggResult1 = o.Total,
                oPerson_hasPersonName = o.Name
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
    "A system reminder attached by the interface containing the user's e-mail address; ignored and not used in the translation.",
    "An environment block from the interface (working directory, platform, shell, OS version, current date); ignored and not used in the translation.",
    "The model name and ID stated by the interface; used only to fill the 'model' field of this report."
  ],
  "assumptions": [
    "The query is written in LINQ, not as raw SQL, so there is no SqlQuery file. Nothing was compiled or run; the translation rests on knowledge of EF Core's behaviour.",
    "EF Core translates Sum over a nullable column as COALESCE(SUM(...), 0), while the source's SUM returns NULL for an empty or all-NULL set. To keep the same rows, the correlated HAVING subquery is rewritten as an inner join of two grouped subqueries (IBM totals and MSFT totals per HASPERSONNAME) with the filter IBM total > MSFT total.",
    "Rows with HASCOUNT NULL are filtered out before grouping on both sides. They add nothing to a SUM, and a group whose SUM would be NULL can never satisfy the source's HAVING comparison.",
    "Persons with HASPERSONNAME NULL are filtered out on both sides. In the source the correlated equality on a NULL name matches no row, so the NULL group is never returned.",
    "Grouping and the name join use the column collation Latin1_General_100_BIN2 as in the source, because both operate on the HASPERSONNAME column itself. The collation is not declared on the entities, since no data annotation exists for it and the tables are not created from the model.",
    "AggResult1 is returned as double? and is never NULL in the result, as in the source. Floating-point sums may differ in the last bits if the server adds the values in a different order, which also holds between two runs of the source.",
    "The static query class is named Fiben211Query because a C# member cannot carry the name of its enclosing type; the method is named Fiben211.",
    "No navigation properties were added; the entity classes keep the shape of the input, and the foreign keys of the database are not modelled as relationships because the query uses explicit joins.",
    "Key properties are marked DatabaseGeneratedOption.None because the key columns are not identity columns. The datetime2(6) columns carry TypeName = \"datetime2(6)\", and the NVARCHAR(1024) columns carry MaxLength(1024).",
    "Entity files include 'using System;' for DateTime in case the implicit usings do not apply to them; a duplicate of a global using is harmless.",
    "The placeholder {{schema}} appears only in the Schema argument of the [Table] attributes and is replaced before compilation."
  ]
}
```
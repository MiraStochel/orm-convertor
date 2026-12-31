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
    public long FINANCIALSERVICEACCOUNTID { get; set; }

    public long? ISOWNEDBY { get; set; }

    public long? ISMANAGEDBY { get; set; }

    public int? HASACCOUNTNUMBER { get; set; }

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
    public long HOLDINGID { get; set; }

    public long? ISHELDBY { get; set; }

    public long? REFERSTO { get; set; }

    [MaxLength(1024)]
    public string? HASDESCRIPTION { get; set; }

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
    public long LISTEDSECURITYID { get; set; }

    public long? HASLASTTRADEDVALUE { get; set; }

    public DateTime? HASLISTINGDATE { get; set; }

    [MaxLength(1024)]
    public string? HASTICKERSYMBOL { get; set; }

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
    public long PERSONID { get; set; }

    public long? HASPLACEOFBIRTH { get; set; }

    public long? HASCITIZENSHIP { get; set; }

    [MaxLength(1024)]
    public string? HASGENDER { get; set; }

    public DateTime? HASDATEOFBIRTH { get; set; }

    [MaxLength(1024)]
    public string? HASPERSONNAME { get; set; }

    [MaxLength(1024)]
    public string? HASLASTNAME { get; set; }

    [MaxLength(1024)]
    public string? HASFIRSTNAME { get; set; }

    [MaxLength(1024)]
    public string? HASMIDDLENAMEORINITIAL { get; set; }
}
```

FILE: Fiben211.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Fiben;

/// <summary>
/// Projection row of <c>Fiben211</c>. It is not an entity type: it is only the shape
/// the query projects into, so it is never registered in the model.
/// </summary>
public class Fiben211Result
{
    public double AggResult1 { get; set; }

    public string? oPerson_hasPersonName { get; set; }
}

public static class Fiben211
{
    public static IQueryable<Fiben211Result> Fiben211(DbContext ctx)
    {
        // Rows of the outer query: holdings of the listed security whose legal name is
        // 'International Business Machines Corporation', reached through the account that
        // holds them and the person that manages that account.
        var ibmRows =
            from oHolding in ctx.Set<HOLDING>()
            join oListedSecurity in ctx.Set<LISTEDSECURITY>()
                on oHolding.REFERSTO equals oListedSecurity.LISTEDSECURITYID
            join FinancialServiceAccount1 in ctx.Set<FINANCIALSERVICEACCOUNT>()
                on oHolding.ISHELDBY equals FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
            join oPerson in ctx.Set<PERSON>()
                on FinancialServiceAccount1.ISMANAGEDBY equals oPerson.PERSONID
            where oListedSecurity.HASLEGALNAME == "International Business Machines Corporation"
               && oHolding.HASCOUNT != null
            select new { oHolding.HASCOUNT, oPerson.HASPERSONNAME };

        // Rows of the correlated HAVING sub-query: holdings of the 'MSFT' listed security,
        // with the person that manages the account holding them (the correlation on the
        // person name is realised below by the join of the two per-name sums).
        var msftRows =
            from oInnerHolding in ctx.Set<HOLDING>()
            join oInnerListedSecurity in ctx.Set<LISTEDSECURITY>()
                on oInnerHolding.REFERSTO equals oInnerListedSecurity.LISTEDSECURITYID
            join innerFinancialServiceAccount1 in ctx.Set<FINANCIALSERVICEACCOUNT>()
                on oInnerHolding.ISHELDBY equals innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
            join oInnerPerson in ctx.Set<PERSON>()
                on innerFinancialServiceAccount1.ISMANAGEDBY equals oInnerPerson.PERSONID
            where oInnerListedSecurity.HASTICKERSYMBOL == "MSFT"
               && oInnerHolding.HASCOUNT != null
            select new { oInnerHolding.HASCOUNT, oInnerPerson.HASPERSONNAME };

        // SUM(oHolding.HASCOUNT) grouped by oPerson.HASPERSONNAME, and the same sum for
        // the MSFT side, per person name.
        var ibmSums = ibmRows
            .GroupBy(x => x.HASPERSONNAME)
            .Select(g => new { g.Key, TOTAL = g.Sum(h => h.HASCOUNT ?? 0.0) });

        var msftSums = msftRows
            .GroupBy(x => x.HASPERSONNAME)
            .Select(g => new { g.Key, TOTAL = g.Sum(h => h.HASCOUNT ?? 0.0) });

        // HAVING SUM(...) > (correlated SUM(...)): a name that is missing on either side,
        // a NULL name or a sum that would be NULL is dropped by the inner join and by the
        // comparison, exactly as the UNKNOWN result of the original T-SQL drops it.
        return
            from a in ibmSums
            join b in msftSums on a.Key equals b.Key
            where a.TOTAL > b.TOTAL
            select new Fiben211Result
            {
                AggResult1 = a.TOTAL,
                oPerson_hasPersonName = a.Key
            };
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model name/version is not exposed by this interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The literal text {{schema}} is written inside the [Table(..., Schema = ...)] annotations and is replaced with the real schema before compilation, as the task states.",
    "Property names already equal the column names, so only [Table], [Key] and [MaxLength] are added; no [Column] renaming is needed. String columns are nvarchar(1024) in the DDL, hence [MaxLength(1024)]; HASCOUNT is float, which is EF Core's default mapping for double.",
    "No navigation properties and no relationships are declared (the input has none), so EF Core builds four independent entity types and never turns the ISOWNEDBY / ISMANAGEDBY / ISHELDBY / REFERSTO columns into foreign keys; this does not change the rows returned.",
    "The correlated HAVING sub-query is expressed as a second, independently grouped sub-query (SUM per person name over MSFT holdings) that is inner-joined to the outer grouping on the person name. This is equivalent to the original because a group is dropped whenever the comparison is UNKNOWN: a name with no rows on one side (scalar SUM over no rows = NULL), a name that is NULL (NULL = NULL is UNKNOWN), or a sum that would be NULL.",
    "Rows with HASCOUNT IS NULL are filtered out before each aggregation. Since SQL SUM ignores NULLs, this leaves every surviving sum unchanged, and it only removes groups whose SUM would be NULL - groups the original HAVING comparison already excludes. It also lets the aggregate be written with a non-nullable selector, SUM(COALESCE([HASCOUNT], 0.0)), which is identical to SUM([HASCOUNT]) over the filtered rows.",
    "AggResult1 is typed double: every row that passes the comparison has a non-NULL SUM of a float column, so no NULL can be materialised there.",
    "The projection type Fiben211Result is a plain class in the query file (parameterless constructor, settable members named exactly AggResult1 and oPerson_hasPersonName); it is not an entity file class, so it is not registered as an entity type.",
    "The query returns IQueryable<Fiben211Result> built from ctx.Set<HOLDING>() and is not executed; no DbContext, no raw SQL file and no SQL text are produced because the whole query is translatable LINQ."
  ]
}
```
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
    public long FINANCIALSERVICEACCOUNTID { get; set; }

    public long? ISOWNEDBY { get; set; }

    public long? ISMANAGEDBY { get; set; }

    public int? HASACCOUNTNUMBER { get; set; }

    [Column(TypeName = "datetime2(6)")]
    public DateTime? HASSTARTDATE { get; set; }
}
```

FILE: HOLDING.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("HOLDING", Schema = "{{schema}}")]
public class HOLDING
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("LISTEDSECURITY", Schema = "{{schema}}")]
public class LISTEDSECURITY
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long LISTEDSECURITYID { get; set; }

    public long? HASLASTTRADEDVALUE { get; set; }

    [Column(TypeName = "datetime2(6)")]
    public DateTime? HASLISTINGDATE { get; set; }

    [MaxLength(1024)]
    public string? HASTICKERSYMBOL { get; set; }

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
    public long PERSONID { get; set; }

    public long? HASPLACEOFBIRTH { get; set; }

    public long? HASCITIZENSHIP { get; set; }

    [MaxLength(1024)]
    public string? HASGENDER { get; set; }

    [Column(TypeName = "datetime2(6)")]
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

public static class Fiben211Queries
{
    public static IQueryable Fiben211(DbContext ctx)
    {
        var outer = ctx.Set<HOLDING>()
            .Join(ctx.Set<LISTEDSECURITY>(),
                oHolding => oHolding.REFERSTO,
                oListedSecurity => oListedSecurity.LISTEDSECURITYID,
                (oHolding, oListedSecurity) => new { oHolding, oListedSecurity })
            .Join(ctx.Set<FINANCIALSERVICEACCOUNT>(),
                j1 => j1.oHolding.ISHELDBY,
                financialServiceAccount1 => financialServiceAccount1.FINANCIALSERVICEACCOUNTID,
                (j1, financialServiceAccount1) => new { j1.oHolding, j1.oListedSecurity, financialServiceAccount1 })
            .Join(ctx.Set<PERSON>(),
                j2 => j2.financialServiceAccount1.ISMANAGEDBY,
                oPerson => oPerson.PERSONID,
                (j2, oPerson) => new { j2.oHolding, j2.oListedSecurity, oPerson })
            .Where(j3 => j3.oListedSecurity.HASLEGALNAME == "International Business Machines Corporation")
            .Where(j3 => j3.oPerson.HASPERSONNAME != null);

        var query = outer
            .GroupBy(g0 => g0.oPerson.HASPERSONNAME)
            .Where(g => g.Sum(r => r.oHolding.HASCOUNT) >
                ctx.Set<HOLDING>()
                    .Join(ctx.Set<LISTEDSECURITY>(),
                        oInnerHolding => oInnerHolding.REFERSTO,
                        oInnerListedSecurity => oInnerListedSecurity.LISTEDSECURITYID,
                        (oInnerHolding, oInnerListedSecurity) => new { oInnerHolding, oInnerListedSecurity })
                    .Join(ctx.Set<FINANCIALSERVICEACCOUNT>(),
                        i1 => i1.oInnerHolding.ISHELDBY,
                        innerFinancialServiceAccount1 => innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID,
                        (i1, innerFinancialServiceAccount1) => new { i1.oInnerHolding, i1.oInnerListedSecurity, innerFinancialServiceAccount1 })
                    .Join(ctx.Set<PERSON>(),
                        i2 => i2.innerFinancialServiceAccount1.ISMANAGEDBY,
                        oInnerPerson => oInnerPerson.PERSONID,
                        (i2, oInnerPerson) => new { i2.oInnerHolding, i2.oInnerListedSecurity, oInnerPerson })
                    .Where(i3 => i3.oInnerListedSecurity.HASTICKERSYMBOL == "MSFT"
                        && i3.oInnerPerson.HASPERSONNAME == g.Key)
                    .Sum(i4 => i4.oInnerHolding.HASCOUNT))
            .Select(g => new
            {
                AggResult1 = g.Sum(r => r.oHolding.HASCOUNT),
                oPerson_hasPersonName = g.Key
            });

        return query;
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), exact version not certain",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes keep the namespace Fiben of the input; the query file uses the same namespace so it sees the entity types.",
    "Every table is mapped with Table(..., Schema = \"{{schema}}\"). Key columns are marked DatabaseGenerated None because the CREATE TABLE statements have no IDENTITY.",
    "Property names equal the column names, so no Column name attributes are written. Column is used only for TypeName = datetime2(6) on the DATETIME2(6) columns; MaxLength(1024) gives nvarchar(1024) for the NVARCHAR(1024) columns.",
    "The Latin1_General_100_BIN2 collation of the text columns is not expressed in attributes; comparisons and grouping use the column collation in the database, as the source SQL does.",
    "No navigation properties or foreign-key configuration are added; the joins are written explicitly in the query, as in the source SQL.",
    "Fiben211 returns a non-generic IQueryable whose elements are an anonymous type with members AggResult1 (double?) and oPerson_hasPersonName (string?). The caller reads the members by name, for example through reflection.",
    "The class holding the method is named Fiben211Queries, because a member cannot carry the name of its enclosing class.",
    "The source HAVING clause is written as a Where on the group, with a scalar Sum subquery that references g.Key. The translation is expected to become a HAVING clause with a correlated scalar subquery. This was not verified by running it.",
    "Rows with a NULL HASPERSONNAME are removed before grouping. The source never returns the NULL group: its inner comparison oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME is unknown for NULL, so the inner SUM is NULL and the HAVING predicate is not true. The removal therefore does not change the result and keeps the null-safe equality that EF Core generates (relational null semantics off) from matching NULL to NULL.",
    "Inner joins on the nullable foreign-key columns (REFERSTO, ISHELDBY, ISMANAGEDBY) against non-null primary keys give the same rows as the source SQL, whether EF Core emits a plain or a null-safe equality.",
    "SUM over the nullable FLOAT column gives NULL for an empty or all-NULL set, and EF Core does not coalesce nullable sums. A NULL inner sum makes the HAVING predicate not true, as in the source.",
    "The Fiben211 query is written in LINQ, so no SqlQuery file is produced. The input file Fiben211.sql is translated into the CSharpQuery file Fiben211.cs.",
    "No entity class is marked Owned, ComplexType or NotMapped, and none derives from an Entity Framework Core type; all four entity classes are registered by the caller."
  ]
}
```
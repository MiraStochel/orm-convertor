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
    public long SECURITIESTRANSACTIONID { get; set; }

    public long? ISFACILITATEDBY { get; set; }

    public long? HASPRICE { get; set; }

    public long? REFERSTO { get; set; }

    [MaxLength(1024)]
    public string? HASTYPE { get; set; }

    [Column(TypeName = "datetime2(6)")]
    public DateTime? HASSETTLEMENTDATE { get; set; }

    public double? HASCOUNT { get; set; }
}
```

FILE: Fiben115.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben115Query
{
    public static IQueryable Fiben115(DbContext ctx)
    {
        var innerQuery =
            from oInnerSecuritiesTransaction in ctx.Set<SECURITIESTRANSACTION>()
            join oInnerListedSecurity in ctx.Set<LISTEDSECURITY>()
                on oInnerSecuritiesTransaction.REFERSTO equals oInnerListedSecurity.LISTEDSECURITYID
            join innerFinancialServiceAccount1 in ctx.Set<FINANCIALSERVICEACCOUNT>()
                on oInnerSecuritiesTransaction.ISFACILITATEDBY equals innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
            join oInnerPerson in ctx.Set<PERSON>()
                on innerFinancialServiceAccount1.ISOWNEDBY equals oInnerPerson.PERSONID
            where oInnerSecuritiesTransaction.HASTYPE == "1"
                && oInnerPerson.HASPERSONNAME == "Koji Lucas"
            select oInnerListedSecurity.HASLEGALNAME;

        var query =
            from oSecuritiesTransaction in ctx.Set<SECURITIESTRANSACTION>()
            join oListedSecurity in ctx.Set<LISTEDSECURITY>()
                on oSecuritiesTransaction.REFERSTO equals oListedSecurity.LISTEDSECURITYID
            join financialServiceAccount1 in ctx.Set<FINANCIALSERVICEACCOUNT>()
                on oSecuritiesTransaction.ISFACILITATEDBY equals financialServiceAccount1.FINANCIALSERVICEACCOUNTID
            join oPerson in ctx.Set<PERSON>()
                on financialServiceAccount1.ISOWNEDBY equals oPerson.PERSONID
            where oSecuritiesTransaction.HASTYPE == "1"
                && innerQuery.Contains(oListedSecurity.HASLEGALNAME)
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
  "model": "Claude (Anthropic); exact model version not verified by me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes keep the namespace Fiben of the input and map to the tables in {{schema}} through [Table] with Schema = \"{{schema}}\"; column names equal property names, so no [Column] name is given.",
    "Primary keys are marked [Key] and [DatabaseGenerated(DatabaseGeneratedOption.None)] so that EF Core does not treat them as identity columns; the translated code never inserts.",
    "No navigation properties and no foreign-key relationships are configured; the foreign keys are not mapped, and the joins of the query are written explicitly in LINQ.",
    "Nullable SQL columns map to nullable C# types; DATETIME2(6) columns carry [Column(TypeName = \"datetime2(6)\")]; NVARCHAR(1024) columns carry [MaxLength(1024)] and are Unicode by default; FLOAT maps to double, which is EF Core's default.",
    "The query is written in LINQ, so no SqlQuery file is supplied; the source SQL is translated into the single CSharpQuery file Fiben115.cs.",
    "The query class is named Fiben115Query (the method is Fiben115, as the query name requires); it is a public static class in namespace Fiben and is not an entity type.",
    "The projection is an anonymous type whose member names equal the required field names; because the anonymous type cannot be named in a signature, the method returns the non-generic IQueryable, as the specification allows for projections.",
    "The IN predicate of the source is translated as Queryable.Contains over the subquery, which EF Core renders as IN (SELECT ...); rows where HASLEGALNAME is NULL never match, as in SQL.",
    "The inner joins are on primary keys of the joined tables, so each SECURITIESTRANSACTION row yields at most one result row; no DISTINCT is added, and the IN subquery acts as a semi-join that does not duplicate rows.",
    "String comparisons against '1' and 'Koji Lucas' are left to SQL Server, which applies the Latin1_General_100_BIN2 collation of the columns, exactly as in the source SQL; no client-side comparison is used.",
    "Relational null semantics are off, as the environment states, so the nullable join keys and comparisons are translated as plain SQL equalities, as in the source.",
    "The nullable reference annotations are used as declared in the input; the anonymous projection and the Contains call are expected to compile without warnings under nullable reference types."
  ]
}
```
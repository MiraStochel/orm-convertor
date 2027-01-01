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

FILE: Fiben115Result.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[NotMapped]
public class Fiben115Result
{
    public string? oPerson_hasPersonName { get; set; }

    public string? oListedSecurity_hasTickerSymbol { get; set; }

    public string? oListedSecurity_hasLegalName { get; set; }

    public string? oSecuritiesTransaction_hasType { get; set; }

    public DateTime? oSecuritiesTransaction_hasSettlementDate { get; set; }

    public double? oSecuritiesTransaction_hasCount { get; set; }
}
```

FILE: Fiben115.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben115Queries
{
    public static IQueryable<Fiben115Result> Fiben115(DbContext ctx)
    {
        IQueryable<string?> innerLegalNames =
            from innerST in ctx.Set<SECURITIESTRANSACTION>()
            join innerLS in ctx.Set<LISTEDSECURITY>()
                on innerST.REFERSTO equals (long?)innerLS.LISTEDSECURITYID
            join innerFSA in ctx.Set<FINANCIALSERVICEACCOUNT>()
                on innerST.ISFACILITATEDBY equals (long?)innerFSA.FINANCIALSERVICEACCOUNTID
            join innerP in ctx.Set<PERSON>()
                on innerFSA.ISOWNEDBY equals (long?)innerP.PERSONID
            where innerST.HASTYPE == "1" && innerP.HASPERSONNAME == "Koji Lucas"
            select innerLS.HASLEGALNAME;

        return
            from st in ctx.Set<SECURITIESTRANSACTION>()
            join ls in ctx.Set<LISTEDSECURITY>()
                on st.REFERSTO equals (long?)ls.LISTEDSECURITYID
            join fsa in ctx.Set<FINANCIALSERVICEACCOUNT>()
                on st.ISFACILITATEDBY equals (long?)fsa.FINANCIALSERVICEACCOUNTID
            join p in ctx.Set<PERSON>()
                on fsa.ISOWNEDBY equals (long?)p.PERSONID
            where st.HASTYPE == "1" && innerLegalNames.Contains(ls.HASLEGALNAME)
            select new Fiben115Result
            {
                oPerson_hasPersonName = p.HASPERSONNAME,
                oListedSecurity_hasTickerSymbol = ls.HASTICKERSYMBOL,
                oListedSecurity_hasLegalName = ls.HASLEGALNAME,
                oSecuritiesTransaction_hasType = st.HASTYPE,
                oSecuritiesTransaction_hasSettlementDate = st.HASSETTLEMENTDATE,
                oSecuritiesTransaction_hasCount = st.HASCOUNT
            };
    }
}
```

REPORT:
```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace Fiben of the input is kept in all files, since the input has it.",
    "The query returns a projection, so it needs a named result type: Fiben115Result is a public class in its own CSharpEntity file, marked [NotMapped] so the caller does not register it as an entity type.",
    "The query class is named Fiben115Queries, because a member cannot carry the name of its enclosing class, and the method is named Fiben115 as the source query.",
    "The source is written in LINQ, not as SQL through FromSqlRaw, so no SqlQuery file is produced; the source Fiben115.sql is translated by the query file.",
    "No navigation properties or foreign-key configuration are added; the four joins are written explicitly in LINQ, and no entity registration beyond the four tables is needed.",
    "Join keys of nullable and non-nullable types are matched by casting the non-nullable side to long?, so both key expressions have the same type; the join semantics equal the SQL INNER JOIN semantics, because rows with NULL keys do not match.",
    "The primary keys are mapped with DatabaseGenerated(None), since the tables declare them NOT NULL without identity.",
    "The IN predicate with the subquery is written as Contains over an IQueryable of the inner names, which EF Core translates to IN (SELECT ...).",
    "Each primary key is unique, so the joins produce at most one row per securities transaction; the rows of the translation equal the rows of the source query.",
    "The text comparisons use the column collations of the database (Latin1_General_100_BIN2), which EF Core leaves to SQL Server; no collation attribute is used, because EF Core has none for queries.",
    "DateTime properties carry TypeName datetime2(6) and string properties carry MaxLength(1024), matching the declared column types; these attributes do not change the rows read.",
    "The literals '1' and 'Koji Lucas' are written as C# string literals; EF Core sends them as parameters or literals with the same comparison result under the given collation."
  ]
}
```
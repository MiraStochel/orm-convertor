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
    [Column(TypeName = "nvarchar(1024)")]
    public string? HASTICKERSYMBOL { get; set; }

    [MaxLength(1024)]
    [Column(TypeName = "nvarchar(1024)")]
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
    [Column(TypeName = "nvarchar(1024)")]
    public string? HASGENDER { get; set; }

    [Column(TypeName = "datetime2(6)")]
    public DateTime? HASDATEOFBIRTH { get; set; }

    [MaxLength(1024)]
    [Column(TypeName = "nvarchar(1024)")]
    public string? HASPERSONNAME { get; set; }

    [MaxLength(1024)]
    [Column(TypeName = "nvarchar(1024)")]
    public string? HASLASTNAME { get; set; }

    [MaxLength(1024)]
    [Column(TypeName = "nvarchar(1024)")]
    public string? HASFIRSTNAME { get; set; }

    [MaxLength(1024)]
    [Column(TypeName = "nvarchar(1024)")]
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
    [Column(TypeName = "nvarchar(1024)")]
    public string? HASTYPE { get; set; }

    [Column(TypeName = "datetime2(6)")]
    public DateTime? HASSETTLEMENTDATE { get; set; }

    public double? HASCOUNT { get; set; }
}
```

FILE: Fiben117.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben117Queries
{
    public sealed class Fiben117Row
    {
        public string? oPerson_hasPersonName { get; set; }

        public string? oListedSecurity_hasTickerSymbol { get; set; }

        public string? oListedSecurity_hasLegalName { get; set; }

        public string? oSecuritiesTransaction_hasType { get; set; }

        public DateTime? oSecuritiesTransaction_hasSettlementDate { get; set; }

        public double? oSecuritiesTransaction_hasCount { get; set; }
    }

    public static IQueryable<Fiben117Row> Fiben117(DbContext ctx)
    {
        DateTime startDate = new DateTime(2016, 1, 1, 0, 0, 0);
        DateTime endDate = new DateTime(2016, 12, 31, 23, 59, 0);

        IQueryable<string?> innerLegalNames =
            from ist in ctx.Set<SECURITIESTRANSACTION>()
            join ils in ctx.Set<LISTEDSECURITY>() on ist.REFERSTO equals (long?)ils.LISTEDSECURITYID
            join ifsa in ctx.Set<FINANCIALSERVICEACCOUNT>() on ist.ISFACILITATEDBY equals (long?)ifsa.FINANCIALSERVICEACCOUNTID
            join ip in ctx.Set<PERSON>() on ifsa.ISOWNEDBY equals (long?)ip.PERSONID
            where ist.HASTYPE == "2"
                && ip.HASPERSONNAME == "Koji Lucas"
                && ist.HASSETTLEMENTDATE >= startDate
                && ist.HASSETTLEMENTDATE <= endDate
            select ils.HASLEGALNAME;

        return
            from st in ctx.Set<SECURITIESTRANSACTION>()
            join ls in ctx.Set<LISTEDSECURITY>() on st.REFERSTO equals (long?)ls.LISTEDSECURITYID
            join fsa in ctx.Set<FINANCIALSERVICEACCOUNT>() on st.ISFACILITATEDBY equals (long?)fsa.FINANCIALSERVICEACCOUNTID
            join p in ctx.Set<PERSON>() on fsa.ISOWNEDBY equals (long?)p.PERSONID
            where st.HASTYPE == "2"
                && st.HASSETTLEMENTDATE >= startDate
                && st.HASSETTLEMENTDATE <= endDate
                && innerLegalNames.Contains(ls.HASLEGALNAME)
            select new Fiben117Row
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
  "model": "Claude (Anthropic); exact version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input Fiben117.sql is translated as LINQ, so no SqlQuery file is produced; the SQL text is not passed through FromSqlRaw.",
    "The four entity classes keep the namespace Fiben and the property names of the input; each class is mapped to its table in the schema {{schema}} with [Table].",
    "Primary keys are [Key] with [DatabaseGenerated(DatabaseGeneratedOption.None)], because the key columns are BIGINT NOT NULL without identity and the caller never inserts.",
    "String properties carry [MaxLength(1024)] and TypeName nvarchar(1024); DateTime properties carry TypeName datetime2(6). The column collation Latin1_General_100_BIN2 lives in the database and is applied by SQL Server to comparisons, as in the source.",
    "No navigation properties or foreign-key configuration are added; the joins are written as explicit LINQ joins on the key columns, so the model needs no relationships.",
    "Nullable foreign-key columns (long?) are joined against non-nullable keys through an explicit (long?) cast on the key side, so that the join key types match; rows with NULL keys are excluded, as in the inner joins of the source.",
    "The nested IN subquery is translated as an IQueryable Contains, which EF Core emits as IN (SELECT ...) with the same inner-join and filter conditions as the source subquery; duplicate rows are kept, as the source's joins keep them.",
    "The literal dates '2016-01-01 00:00:00.000' and '2016-12-31 23:59:00.000' become DateTime constants new DateTime(2016,1,1,0,0,0) and new DateTime(2016,12,31,23,59,0), so the upper bound excludes seconds 23:59:01 onward exactly as the source does.",
    "The string literals '2' and 'Koji Lucas' are compared with the column collation Latin1_General_100_BIN2 (case- and accent-sensitive), which EF Core's parameterised comparison inherits from the column in the same way as the source literal comparison.",
    "The projection class Fiben117Row is nested inside the static class Fiben117Queries, because a method may not share its name with its enclosing class; the nested class is not an entity, and it is not in an entity file, so the caller does not register it.",
    "The query method is named Fiben117 as the source query is; the static class carries the name Fiben117Queries.",
    "The query takes only DbContext ctx, because the source query has no parameters; all literals are constants inside the method.",
    "The query is built with ctx.Set<TEntity>() and returns the query without executing it; no tracking or transaction setting is added.",
    "Relational null semantics are off (the caller default), so no null-compensation expressions are generated; nullable comparisons follow plain SQL three-valued logic as in the source."
  ]
}
```
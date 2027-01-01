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

FILE: Fiben124.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben124Query
{
    public static IQueryable Fiben124(DbContext ctx)
    {
        var start = new DateTime(2016, 1, 1, 0, 0, 0);
        var end = new DateTime(2019, 12, 31, 23, 59, 0);

        IQueryable<string?> innerNames = ctx.Set<SECURITIESTRANSACTION>()
            .Join(
                ctx.Set<FINANCIALSERVICEACCOUNT>(),
                st => st.ISFACILITATEDBY,
                fsa => fsa.FINANCIALSERVICEACCOUNTID,
                (st, fsa) => new { st, fsa })
            .Join(
                ctx.Set<PERSON>(),
                x => x.fsa.ISOWNEDBY,
                ip => ip.PERSONID,
                (x, ip) => new { x.st, x.fsa, ip })
            .Join(
                ctx.Set<LISTEDSECURITY>(),
                x => x.st.REFERSTO,
                ls => ls.LISTEDSECURITYID,
                (x, ls) => new { x.st, x.ip, ls })
            .Where(x =>
                x.st.HASTYPE == "1"
                && x.ls.HASLEGALNAME == "Alphabet Inc."
                && x.st.HASSETTLEMENTDATE >= start
                && x.st.HASSETTLEMENTDATE <= end)
            .Select(x => x.ip.HASPERSONNAME);

        return ctx.Set<PERSON>()
            .Join(
                ctx.Set<FINANCIALSERVICEACCOUNT>(),
                p => p.PERSONID,
                fsa => fsa.ISOWNEDBY,
                (p, fsa) => p)
            .Where(p => !innerNames.Contains(p.HASPERSONNAME))
            .Select(p => new { oPerson_hasPersonName = p.HASPERSONNAME });
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input namespace Fiben is kept as the namespace of all entity and query files.",
    "Every table is mapped with [Table(name, Schema = \"{{schema}}\")]; column names equal property names, so no [Column] name attributes are needed.",
    "Each primary key is a [Key] with [DatabaseGenerated(DatabaseGeneratedOption.None)], because the tables have no IDENTITY column and EF Core would otherwise assume identity for a long key.",
    "DateTime? columns are mapped with TypeName datetime2(6) to match the table definition; EF Core's default would be datetime2 with precision 7.",
    "NVARCHAR(1024) columns are mapped with [MaxLength(1024)], which EF Core turns into nvarchar(1024). The column collation Latin1_General_100_BIN2 is not expressed in the model, because EF Core has no collation attribute; the column's own collation applies to every comparison.",
    "No navigation properties or foreign-key properties are declared; the relationships are written as LINQ joins in the query, so the foreign keys in the database are not mapped.",
    "The source SQL file Fiben124.sql is translated into the LINQ query file Fiben124.cs, so no SqlQuery file is written, since no SQL text is passed through FromSqlRaw or SqlQueryRaw.",
    "Fiben124 returns a non-generic IQueryable of an anonymous type with the member oPerson_hasPersonName, because the result is a projection and a named class would have needed an extra file.",
    "The inner subquery's NOT IN semantics are kept: EF Core translates !Contains over an IQueryable into NOT IN (subquery), so a NULL name on either side yields no row, as in the source SQL.",
    "The INNER JOIN semantics are kept with LINQ Join, so one person is returned once per matching financial service account, as the source does; no Distinct is added.",
    "Joins with nullable foreign-key columns against non-null primary keys match the source's INNER JOIN ON equality, because a NULL key never matches a non-null primary key.",
    "The date bounds are passed as DateTime constants with the same values as the SQL string literals; the literal '1' and 'Alphabet Inc.' are passed as string constants.",
    "Entity classes have no [NotMapped], [Owned] or [ComplexType] attribute, so all four are registered by the caller.",
    "The Fiben124 query class is named Fiben124Query so that it does not share its name with the method Fiben124; the file name Fiben124.cs carries the query's role CSharpQuery."
  ]
}
```
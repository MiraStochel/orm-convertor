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
    public long FINANCIALSERVICEACCOUNTID { get; set; }

    public long? ISOWNEDBY { get; set; }

    public long? ISMANAGEDBY { get; set; }

    public int? HASACCOUNTNUMBER { get; set; }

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
using System;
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben211Query
{
    public static IQueryable Fiben211(DbContext ctx)
    {
        var outerQuery =
            from h in ctx.Set<HOLDING>()
            join ls in ctx.Set<LISTEDSECURITY>()
                on h.REFERSTO equals (long?)ls.LISTEDSECURITYID
            join f in ctx.Set<FINANCIALSERVICEACCOUNT>()
                on h.ISHELDBY equals (long?)f.FINANCIALSERVICEACCOUNTID
            join p in ctx.Set<PERSON>()
                on f.ISMANAGEDBY equals (long?)p.PERSONID
            where ls.HASLEGALNAME == "International Business Machines Corporation"
                && p.HASPERSONNAME != null
            group h by p.HASPERSONNAME into g
            select new
            {
                Name = g.Key,
                Total = g.Sum(x => x.HASCOUNT)
            };

        var innerQuery =
            from ih in ctx.Set<HOLDING>()
            join ils in ctx.Set<LISTEDSECURITY>()
                on ih.REFERSTO equals (long?)ils.LISTEDSECURITYID
            join f in ctx.Set<FINANCIALSERVICEACCOUNT>()
                on ih.ISHELDBY equals (long?)f.FINANCIALSERVICEACCOUNTID
            join ip in ctx.Set<PERSON>()
                on f.ISMANAGEDBY equals (long?)ip.PERSONID
            where ils.HASTICKERSYMBOL == "MSFT"
                && ip.HASPERSONNAME != null
            group ih by ip.HASPERSONNAME into g
            select new
            {
                Name = g.Key,
                Total = g.Sum(x => x.HASCOUNT)
            };

        var query =
            from outerRow in outerQuery
            join innerRow in innerQuery on outerRow.Name equals innerRow.Name
            where outerRow.Total > innerRow.Total
            select new
            {
                AggResult1 = outerRow.Total,
                oPerson_hasPersonName = outerRow.Name
            };

        return query;
    }
}
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query class is named Fiben211Query because the query method must retain the name Fiben211.",
    "The correlated inner SUM was expressed as a separately grouped inner query joined by person name; filtering null person names preserves the SQL equality semantics under EF Core's default null-semantics behavior.",
    "Table and key mappings were supplied with attributes; database-generated values are disabled because the existing key columns are not identity columns.",
    "String lengths are mapped with MaxLength(1024); database-level collation is left to the existing columns and SQL Server."
  ]
}
```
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

FILE: MONETARYAMOUNT.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[Table("MONETARYAMOUNT", Schema = "{{schema}}")]
public class MONETARYAMOUNT
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long MONETARYAMOUNTID { get; set; }

    public long? HASCURRENCY { get; set; }

    public double? HASAMOUNT { get; set; }
}
```

FILE: Fiben3Result.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[NotMapped]
public class Fiben3Result
{
    public int AggResult1 { get; set; }
}
```

FILE: Fiben3.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben3Query
{
    public static IQueryable<Fiben3Result> Fiben3(DbContext ctx)
    {
        const string sql = @"SELECT COUNT(oListedSecurity.HASLEGALNAME) AS AggResult1
FROM {{schema}}.LISTEDSECURITY oListedSecurity
INNER JOIN {{schema}}.MONETARYAMOUNT oMonetaryAmount ON oListedSecurity.HASLASTTRADEDVALUE=oMonetaryAmount.MONETARYAMOUNTID
WHERE oMonetaryAmount.HASAMOUNT<=1";

        return ctx.Database.SqlQueryRaw<Fiben3Result>(sql);
    }
}
```

FILE: Fiben3.sql | SqlQuery
```sql
SELECT COUNT(oListedSecurity.HASLEGALNAME) AS AggResult1
FROM {{schema}}.LISTEDSECURITY oListedSecurity
INNER JOIN {{schema}}.MONETARYAMOUNT oMonetaryAmount ON oListedSecurity.HASLASTTRADEDVALUE=oMonetaryAmount.MONETARYAMOUNTID
WHERE oMonetaryAmount.HASAMOUNT<=1
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not stated by the interface and not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes keep the namespace Fiben of the input and the class and property names of the input.",
    "Both tables are mapped with [Table] and the schema placeholder {{schema}}; every column name equals its property name, so no [Column] name is needed.",
    "Primary keys are marked [Key] and [DatabaseGenerated(DatabaseGeneratedOption.None)], because the schema declares them as plain BIGINT NOT NULL without IDENTITY.",
    "HASLISTINGDATE is mapped to datetime2(6) through TypeName; the text columns use MaxLength(1024), which yields nvarchar(1024).",
    "The column collation Latin1_General_100_BIN2 is not mapped, because the query never compares or orders strings and EF Core needs no collation for this.",
    "No navigation properties or foreign-key configuration are added; the join in the query is written out explicitly in SQL, so no relationship is needed.",
    "Fiben3 is a single scalar aggregate. A LINQ GroupBy would return no row when the join is empty, whereas the source COUNT returns one row with 0. To keep the row count identical, the query is written as SQL through SqlQueryRaw, and its statement is also given as the SqlQuery file Fiben3.sql.",
    "The projection class Fiben3Result carries AggResult1 as int (COUNT returns int) and is marked [NotMapped], so the caller does not register it as an entity type. It relies on SqlQueryRaw accepting an unmapped result type, which EF Core 8 and later support.",
    "The static class holding the method is named Fiben3Query, because a class cannot have a member with its own name; the method keeps the name Fiben3.",
    "The method returns IQueryable<Fiben3Result>, a typed query over the projection class, which is how the caller reads the field AggResult1.",
    "The SQL text is repeated inline in the C# file, because the C# file cannot read the .sql file at run time."
  ]
}
```
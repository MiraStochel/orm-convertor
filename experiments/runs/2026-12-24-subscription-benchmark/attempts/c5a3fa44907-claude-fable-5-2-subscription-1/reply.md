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

    [Column("HASTICKERSYMBOL")]
    [MaxLength(1024)]
    public string? HASTICKERSYMBOL { get; set; }

    [Column("HASLEGALNAME")]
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
    [Column("MONETARYAMOUNTID", TypeName = "bigint")]
    public long MONETARYAMOUNTID { get; set; }

    [Column("HASCURRENCY", TypeName = "bigint")]
    public long? HASCURRENCY { get; set; }

    [Column("HASAMOUNT", TypeName = "float")]
    public double? HASAMOUNT { get; set; }
}
```

FILE: Fiben3.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben3Query
{
    private const string Sql =
        """
        SELECT COUNT(oListedSecurity.HASLEGALNAME) AS [Value]
        FROM [{{schema}}].[LISTEDSECURITY] oListedSecurity
        INNER JOIN [{{schema}}].[MONETARYAMOUNT] oMonetaryAmount ON oListedSecurity.HASLASTTRADEDVALUE=oMonetaryAmount.MONETARYAMOUNTID
        WHERE oMonetaryAmount.HASAMOUNT<=1
        """;

    public static IQueryable Fiben3(DbContext ctx)
    {
        return ctx.Database
            .SqlQueryRaw<int>(Sql)
            .Select(v => new { AggResult1 = v });
    }
}
```

FILE: Fiben3.sql | SqlQuery
```sql
SELECT COUNT(oListedSecurity.HASLEGALNAME) AS [Value]
FROM [{{schema}}].[LISTEDSECURITY] oListedSecurity
INNER JOIN [{{schema}}].[MONETARYAMOUNT] oMonetaryAmount ON oListedSecurity.HASLASTTRADEDVALUE=oMonetaryAmount.MONETARYAMOUNTID
WHERE oMonetaryAmount.HASAMOUNT<=1
```

REPORT:
```json
{
  "model": "Claude, model Fable 5.2 (claude-fable-5-2), running as an agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface carrying the user's account email address; ignored and not used in the translation.",
    "Environment information supplied by the interface (working directory, platform, shell, OS version, current date, model name); used only to name the model in this report."
  ],
  "assumptions": [
    "Fiben3 is written as SQL through SqlQueryRaw<int> rather than in LINQ. The source is an aggregate without GROUP BY and always returns exactly one row, with 0 when no row matches. A LINQ GroupBy over a constant would emit GROUP BY and return no row in that case.",
    "The query starts from ctx.Database.SqlQueryRaw and not from ctx.Set<TEntity>(), because the result is a scalar aggregate and not an entity.",
    "The aggregate column is aliased [Value] in the SQL, as SqlQueryRaw requires for a scalar type. The LINQ projection renames it, so each element is an anonymous object with the single member AggResult1.",
    "AggResult1 is an int, since T-SQL COUNT returns int.",
    "The static class is named Fiben3Query because a C# member cannot carry the name of its enclosing type; the method keeps the query name Fiben3.",
    "{{schema}} is replaced textually before compilation, so the SQL string holds no braces at run time.",
    "No navigation property is added for the foreign key LISTEDSECURITY.HASLASTTRADEDVALUE -> MONETARYAMOUNT.MONETARYAMOUNTID, so the entity classes keep exactly the properties of the input. The query does not need the relationship in the model.",
    "The primary keys are marked DatabaseGeneratedOption.None because the key columns are not IDENTITY.",
    "The column collation Latin1_General_100_BIN2 is not expressed, because data annotations have no attribute for it. This has no effect, since the translation creates no table and the query compares no strings.",
    "The entity file that uses DateTime carries 'using System;' and the query file carries 'using System.Linq;' although the caller's implicit usings would supply them, so that each file is self-sufficient."
  ]
}
```
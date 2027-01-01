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

FILE: Fiben211Result.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[NotMapped]
public class Fiben211Result
{
    public double? AggResult1 { get; set; }

    public string? oPerson_hasPersonName { get; set; }
}
```

FILE: Fiben211.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben211Query
{
    public static IQueryable<Fiben211Result> Fiben211(DbContext ctx)
    {
        const string sql = """
        SELECT SUM(oHolding.HASCOUNT) AS AggResult1, oPerson.HASPERSONNAME AS oPerson_hasPersonName
        FROM {{schema}}.HOLDING oHolding
        INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oHolding.REFERSTO=oListedSecurity.LISTEDSECURITYID
        INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT FinancialServiceAccount1 ON oHolding.ISHELDBY=FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
        INNER JOIN {{schema}}.PERSON oPerson ON FinancialServiceAccount1.ISMANAGEDBY=oPerson.PERSONID
        WHERE oListedSecurity.HASLEGALNAME = 'International Business Machines Corporation'
        GROUP BY oPerson.HASPERSONNAME
        HAVING SUM(oHolding.HASCOUNT) > (
            SELECT SUM(oInnerHolding.HASCOUNT)
            FROM {{schema}}.HOLDING oInnerHolding
            INNER JOIN {{schema}}.LISTEDSECURITY oInnerListedSecurity ON oInnerHolding.REFERSTO=oInnerListedSecurity.LISTEDSECURITYID
            INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT innerFinancialServiceAccount1 ON oInnerHolding.ISHELDBY=innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
            INNER JOIN {{schema}}.PERSON oInnerPerson ON innerFinancialServiceAccount1.ISMANAGEDBY=oInnerPerson.PERSONID
            WHERE oInnerListedSecurity.HASTICKERSYMBOL = 'MSFT'
              AND oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
        )
        """;

        return ctx.Database.SqlQueryRaw<Fiben211Result>(sql);
    }
}
```

FILE: Fiben211.sql | SqlQuery
```sql
SELECT SUM(oHolding.HASCOUNT) AS AggResult1, oPerson.HASPERSONNAME AS oPerson_hasPersonName
FROM {{schema}}.HOLDING oHolding
INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oHolding.REFERSTO=oListedSecurity.LISTEDSECURITYID
INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT FinancialServiceAccount1 ON oHolding.ISHELDBY=FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
INNER JOIN {{schema}}.PERSON oPerson ON FinancialServiceAccount1.ISMANAGEDBY=oPerson.PERSONID
WHERE oListedSecurity.HASLEGALNAME = 'International Business Machines Corporation'
GROUP BY oPerson.HASPERSONNAME
HAVING SUM(oHolding.HASCOUNT) > (
    SELECT SUM(oInnerHolding.HASCOUNT)
    FROM {{schema}}.HOLDING oInnerHolding
    INNER JOIN {{schema}}.LISTEDSECURITY oInnerListedSecurity ON oInnerHolding.REFERSTO=oInnerListedSecurity.LISTEDSECURITYID
    INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT innerFinancialServiceAccount1 ON oInnerHolding.ISHELDBY=innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
    INNER JOIN {{schema}}.PERSON oInnerPerson ON innerFinancialServiceAccount1.ISMANAGEDBY=oInnerPerson.PERSONID
    WHERE oInnerListedSecurity.HASTICKERSYMBOL = 'MSFT'
      AND oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
)
```

REPORT:
```json
{
  "model": "Claude, Anthropic model (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Fiben211 is translated as SQL through Database.SqlQueryRaw<Fiben211Result> with the source SQL, not as LINQ. The source HAVING clause holds a correlated subquery that refers to the grouping key (oPerson.HASPERSONNAME), which LINQ over GroupBy would have to reproduce exactly; the raw statement keeps the T-SQL semantics, including NULL handling of SUM and the comparison in HAVING.",
    "The SQL text is repeated in the C# file as a raw string literal, and the same text is given as the SqlQuery file Fiben211.sql; both carry {{schema}} in place of the schema name.",
    "Because the query returns a projection, the method returns IQueryable<Fiben211Result>, where Fiben211Result is a class with the properties AggResult1 (double?) and oPerson_hasPersonName (string?). Its file is an entity-role file, and the class carries [NotMapped] so the caller does not register it as an entity type; SqlQueryRaw reads it as an unmapped type.",
    "The query class is named Fiben211Query, because C# does not allow a method to have the name of its enclosing class; the method is named Fiben211 as the query is.",
    "The method takes only DbContext ctx, as the query has no parameters. It uses ctx.Database rather than ctx.Set<TEntity>(), because the query is SQL text and returns a projection.",
    "Entity classes use the input namespace Fiben, the table names as given, and {{schema}} as the schema of each [Table] attribute. Property names equal column names, so no [Column] name attributes are needed.",
    "Primary keys carry [Key] and [DatabaseGenerated(DatabaseGeneratedOption.None)], because the tables have no identity columns and EF Core would otherwise treat the single integer key as generated on add.",
    "NVARCHAR(1024) columns map to string? with [MaxLength(1024)], which gives nvarchar(1024). DATETIME2(6) columns map to DateTime? with [Column(TypeName = \"datetime2(6)\")]. FLOAT maps to double? by convention, and BIGINT and INT map to long and int by convention.",
    "The collation Latin1_General_100_BIN2 is a column-level DDL property. No data annotation expresses it and the caller sets no collation, so the entity classes do not carry it. The comparisons in the SQL use the column collation of the database, so row matching is unchanged.",
    "Foreign keys are not mapped as navigation properties or [ForeignKey] attributes, because no query uses them and the task asks for attributes alone.",
    "Ordering is not part of the query, and the rows are compared without order, as the task states.",
    "No tool, source or context was used to produce this reply."
  ]
}
```
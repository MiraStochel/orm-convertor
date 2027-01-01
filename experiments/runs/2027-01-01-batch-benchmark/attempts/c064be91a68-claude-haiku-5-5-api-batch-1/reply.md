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
    [Column("FINANCIALSERVICEACCOUNTID")]
    public long FINANCIALSERVICEACCOUNTID { get; set; }

    [Column("ISOWNEDBY")]
    public long? ISOWNEDBY { get; set; }

    [Column("ISMANAGEDBY")]
    public long? ISMANAGEDBY { get; set; }

    [Column("HASACCOUNTNUMBER")]
    public int? HASACCOUNTNUMBER { get; set; }

    [Column("HASSTARTDATE", TypeName = "datetime2(6)")]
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
    [Column("HOLDINGID")]
    public long HOLDINGID { get; set; }

    [Column("ISHELDBY")]
    public long? ISHELDBY { get; set; }

    [Column("REFERSTO")]
    public long? REFERSTO { get; set; }

    [MaxLength(1024)]
    [Column("HASDESCRIPTION")]
    public string? HASDESCRIPTION { get; set; }

    [Column("HASCOUNT")]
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
    [Column("LISTEDSECURITYID")]
    public long LISTEDSECURITYID { get; set; }

    [Column("HASLASTTRADEDVALUE")]
    public long? HASLASTTRADEDVALUE { get; set; }

    [Column("HASLISTINGDATE", TypeName = "datetime2(6)")]
    public DateTime? HASLISTINGDATE { get; set; }

    [MaxLength(1024)]
    [Column("HASTICKERSYMBOL")]
    public string? HASTICKERSYMBOL { get; set; }

    [MaxLength(1024)]
    [Column("HASLEGALNAME")]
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
    [Column("PERSONID")]
    public long PERSONID { get; set; }

    [Column("HASPLACEOFBIRTH")]
    public long? HASPLACEOFBIRTH { get; set; }

    [Column("HASCITIZENSHIP")]
    public long? HASCITIZENSHIP { get; set; }

    [MaxLength(1024)]
    [Column("HASGENDER")]
    public string? HASGENDER { get; set; }

    [Column("HASDATEOFBIRTH", TypeName = "datetime2(6)")]
    public DateTime? HASDATEOFBIRTH { get; set; }

    [MaxLength(1024)]
    [Column("HASPERSONNAME")]
    public string? HASPERSONNAME { get; set; }

    [MaxLength(1024)]
    [Column("HASLASTNAME")]
    public string? HASLASTNAME { get; set; }

    [MaxLength(1024)]
    [Column("HASFIRSTNAME")]
    public string? HASFIRSTNAME { get; set; }

    [MaxLength(1024)]
    [Column("HASMIDDLENAMEORINITIAL")]
    public string? HASMIDDLENAMEORINITIAL { get; set; }
}
```

FILE: Fiben211Result.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

// Result row of the query Fiben211. Not mapped: it is a result shape, not a table.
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

public static class Fiben211Queries
{
    public static IQueryable Fiben211(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Fiben211Result>(
            """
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
            """);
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
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Fiben211 is translated as SQL through Database.SqlQueryRaw, not as LINQ. Its HAVING clause has a correlated subquery that compares the grouped name with plain T-SQL '=' (NULL never matches). With relational null semantics off, EF Core's LINQ '==' is null-safe and would match NULL names, so the LINQ form could return different rows. The SQL text is kept exactly as given.",
    "The SQL text appears twice: inside the C# method as a raw string literal and in Fiben211.sql. The method uses the literal; the .sql file is a copy.",
    "The method returns the non-generic IQueryable, as allowed for projections. Its elements are Fiben211Result objects, whose properties AggResult1 and oPerson_hasPersonName match the column names.",
    "Fiben211Result is a public class in its own CSharpEntity file, marked [NotMapped], so the caller does not register it as an entity type. It is not placed in the query file, which holds only the static class and its method.",
    "The query class is named Fiben211Queries, because a member cannot share its enclosing type's name in C#. The method is named Fiben211, as the query name requires.",
    "Namespace is Fiben, the namespace of the input files. Entity, result and query files all use it.",
    "Each table is mapped with [Table(name, Schema = \"{{schema}}\")]. Column names equal property names, and each column is mapped with [Column].",
    "Primary keys use [Key] with [DatabaseGenerated(DatabaseGeneratedOption.None)], because the tables have no identity and EF Core would otherwise treat integer keys as identity columns.",
    "Navigation properties and foreign-key attributes are not added. The queries use explicit joins, so they are not needed, and the FK properties stay plain scalar properties.",
    "Nullable columns map to nullable CLR types (long?, int?, double?, DateTime?, string?). String columns carry [MaxLength(1024)]. DATETIME2(6) columns carry TypeName datetime2(6). The binary collation Latin1_General_100_BIN2 is a column property of the database and is not set in the model.",
    "AggResult1 is double? and oPerson_hasPersonName is string?. The HAVING clause excludes NULL sums, so AggResult1 is never NULL in the result, but the nullable type avoids read failures.",
    "The SqlQueryRaw call is assumed to work for a [NotMapped] result type that is not in the model, as EF Core 8 and later allow for ad-hoc SQL queries.",
    "No explicit command timeout, connection, or transaction is set, as the environment supplies them."
  ]
}
```
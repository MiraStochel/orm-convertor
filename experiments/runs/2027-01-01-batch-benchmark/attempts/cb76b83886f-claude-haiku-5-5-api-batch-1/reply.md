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

FILE: Fiben215Row.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[NotMapped]
public class Fiben215Row
{
    public double? AggResult1 { get; set; }

    public string? oPerson_hasPersonName { get; set; }
}
```

FILE: Fiben215.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben215Query
{
    private const string Sql = """
        SELECT SUM(oHolding.HASCOUNT) AS AggResult1, oPerson.HASPERSONNAME AS oPerson_hasPersonName
        FROM {{schema}}.HOLDING oHolding
        INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oHolding.REFERSTO=oListedSecurity.LISTEDSECURITYID
        INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT FinancialServiceAccount1 ON oHolding.ISHELDBY=FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
        INNER JOIN {{schema}}.PERSON oPerson ON FinancialServiceAccount1.ISOWNEDBY=oPerson.PERSONID
        WHERE oListedSecurity.HASLEGALNAME = 'Alphabet Inc.'
        GROUP BY oPerson.HASPERSONNAME
        HAVING SUM(oHolding.HASCOUNT) < (
            SELECT SUM(oInnerHolding.HASCOUNT)
            FROM {{schema}}.HOLDING oInnerHolding
            INNER JOIN {{schema}}.LISTEDSECURITY oInnerListedSecurity ON oInnerHolding.REFERSTO=oInnerListedSecurity.LISTEDSECURITYID
            INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT innerFinancialServiceAccount1 ON oInnerHolding.ISHELDBY=innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
            INNER JOIN {{schema}}.PERSON oInnerPerson ON innerFinancialServiceAccount1.ISOWNEDBY=oInnerPerson.PERSONID
            WHERE oInnerListedSecurity.HASTICKERSYMBOL = 'MSFT'
              AND oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
        )
        """;

    public static IQueryable Fiben215(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Fiben215Row>(Sql);
    }
}
```

FILE: Fiben215.sql | SqlQuery
```sql
SELECT SUM(oHolding.HASCOUNT) AS AggResult1, oPerson.HASPERSONNAME AS oPerson_hasPersonName
FROM {{schema}}.HOLDING oHolding
INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oHolding.REFERSTO=oListedSecurity.LISTEDSECURITYID
INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT FinancialServiceAccount1 ON oHolding.ISHELDBY=FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
INNER JOIN {{schema}}.PERSON oPerson ON FinancialServiceAccount1.ISOWNEDBY=oPerson.PERSONID
WHERE oListedSecurity.HASLEGALNAME = 'Alphabet Inc.'
GROUP BY oPerson.HASPERSONNAME
HAVING SUM(oHolding.HASCOUNT) < (
    SELECT SUM(oInnerHolding.HASCOUNT)
    FROM {{schema}}.HOLDING oInnerHolding
    INNER JOIN {{schema}}.LISTEDSECURITY oInnerListedSecurity ON oInnerHolding.REFERSTO=oInnerListedSecurity.LISTEDSECURITYID
    INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT innerFinancialServiceAccount1 ON oInnerHolding.ISHELDBY=innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
    INNER JOIN {{schema}}.PERSON oInnerPerson ON innerFinancialServiceAccount1.ISOWNEDBY=oInnerPerson.PERSONID
    WHERE oInnerListedSecurity.HASTICKERSYMBOL = 'MSFT'
      AND oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
)
```

REPORT:
```json
{
  "model": "Claude (Anthropic), version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Fiben215 is translated as raw SQL through Database.SqlQueryRaw with the source statement unchanged apart from the {{schema}} placeholder. The correlated HAVING subquery that references the grouping column is not reliably translatable by LINQ, so the SQL is kept verbatim to guarantee the same rows and NULL behaviour.",
    "The query is a projection, so the method returns the non-generic IQueryable, as the rules allow; the row type Fiben215Row carries AggResult1 (double?, from SQL FLOAT) and oPerson_hasPersonName (string?).",
    "Fiben215Row is a public class in its own CSharpEntity file marked [NotMapped], so the caller does not register it as an entity type.",
    "The query class is named Fiben215Query because a member cannot carry the name of its enclosing type; the method keeps the query name Fiben215.",
    "The SQL text is kept in a private constant of the query file; the .sql file is a reference copy of the same statement with the placeholder.",
    "Entity classes keep the input's namespace Fiben and class and property names; every property name equals its column name, so no [Column] attributes are needed. Column names are matched case-insensitively by SQL Server's CI collation, as in the source.",
    "Each table is mapped with [Table(..., Schema = \"{{schema}}\")]; each primary key is [Key] with [DatabaseGenerated(DatabaseGeneratedOption.None)] because the columns are not identity columns.",
    "No navigation properties or relationships are configured; the joins exist only inside the SQL text, so the foreign keys are plain scalar properties.",
    "NVARCHAR(1024) columns carry [MaxLength(1024)]. The column collation Latin1_General_100_BIN2 lives in the database and applies to the comparisons and grouping of the SQL; it is not expressed in the entities, because EF Core attributes cannot set a collation. DATETIME2(6) columns use the default DateTime mapping, which has no effect on the queries.",
    "Nullable reference types are respected: nullable columns are nullable C# types, and NOT NULL keys are non-nullable long."
  ]
}
```
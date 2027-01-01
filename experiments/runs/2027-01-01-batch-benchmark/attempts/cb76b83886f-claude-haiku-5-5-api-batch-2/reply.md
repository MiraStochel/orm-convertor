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

FILE: Fiben215.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben215Query
{
    public static IQueryable Fiben215(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Fiben215Row>("""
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
            """);
    }
}

public class Fiben215Row
{
    public double? AggResult1 { get; set; }

    public string? oPerson_hasPersonName { get; set; }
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
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity namespace is Fiben, as in the input; the example namespace Shop was not used.",
    "Fiben215 is a projection query and is written as SQL through Database.SqlQueryRaw, because the HAVING subquery correlates with the grouped name and depends on SQL NULL semantics (NULL = NULL is unknown), which EF Core LINQ with relational null semantics off does not reproduce reliably. The SQL text is reproduced verbatim in the query file and in Fiben215.sql.",
    "The query method returns the non-generic IQueryable, as the spec allows for projections; the element type is Fiben215Row, declared in the query file (not an entity file), so the caller does not register it as an entity type.",
    "Fiben215Row.AggResult1 is double? because SUM over a nullable FLOAT column can be NULL at the column level; oPerson_hasPersonName is string?.",
    "Entity classes map the tables with [Table] and the schema placeholder {{schema}}; every primary key is [Key] with [DatabaseGenerated(DatabaseGeneratedOption.None)] because the tables have no identity.",
    "Column names equal property names, so no [Column(Name)] is needed. DATETIME2(6) columns carry [Column(TypeName = \"datetime2(6)\")]; NVARCHAR(1024) columns carry [MaxLength(1024)]. Collation is taken from the database columns and is not set by the model.",
    "No navigation properties or relationships are mapped: the input has none, and the foreign-key columns do not match EF Core's naming conventions, so no relationships are discovered.",
    "The {{schema}} placeholder is written in the attributes and in the SQL text of the query file and of Fiben215.sql, and is not written anywhere else."
  ]
}
```
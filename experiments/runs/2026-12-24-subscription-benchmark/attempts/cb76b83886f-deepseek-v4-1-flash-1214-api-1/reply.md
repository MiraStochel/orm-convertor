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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Fiben;

public static class Fiben215Query
{
    public static IQueryable Fiben215(DbContext ctx)
    {
        const string sql = """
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

        return ctx.Database.SqlQueryRaw<Result>(sql);
    }

    public sealed class Result
    {
        public double? AggResult1 { get; set; }

        public string? oPerson_hasPersonName { get; set; }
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
  "model": "OpenAI GPT-5 (exact minor version not specified by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The original T-SQL is executed through SqlQueryRaw to preserve exactly its grouping, aggregate, correlated-subquery, and SQL NULL comparison semantics.",
    "The projection result uses nullable double for SUM(HASCOUNT) and nullable string for the grouped person name, matching the nullability of the source columns and SQL aggregate.",
    "The query method returns non-generic IQueryable because it returns a projection whose result type is nested in the query class.",
    "Primary keys are marked as non-generated because the existing tables define ordinary non-identity BIGINT primary keys; relationships need not be modeled because the query uses explicit joins.",
    "String columns are annotated with MaxLength(1024) and DATETIME2(6) columns with their database type name; the database's binary collations remain a table property and require no annotation for this query."
  ]
}
```
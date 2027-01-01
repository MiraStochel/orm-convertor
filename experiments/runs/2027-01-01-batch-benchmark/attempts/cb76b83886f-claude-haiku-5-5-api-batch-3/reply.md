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
    [Column("HASDESCRIPTION", TypeName = "nvarchar(1024)")]
    public string? HASDESCRIPTION { get; set; }

    [Column("HASCOUNT", TypeName = "float")]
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
    [Column("HASTICKERSYMBOL", TypeName = "nvarchar(1024)")]
    public string? HASTICKERSYMBOL { get; set; }

    [MaxLength(1024)]
    [Column("HASLEGALNAME", TypeName = "nvarchar(1024)")]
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
    [Column("HASGENDER", TypeName = "nvarchar(1024)")]
    public string? HASGENDER { get; set; }

    [Column("HASDATEOFBIRTH", TypeName = "datetime2(6)")]
    public DateTime? HASDATEOFBIRTH { get; set; }

    [MaxLength(1024)]
    [Column("HASPERSONNAME", TypeName = "nvarchar(1024)")]
    public string? HASPERSONNAME { get; set; }

    [MaxLength(1024)]
    [Column("HASLASTNAME", TypeName = "nvarchar(1024)")]
    public string? HASLASTNAME { get; set; }

    [MaxLength(1024)]
    [Column("HASFIRSTNAME", TypeName = "nvarchar(1024)")]
    public string? HASFIRSTNAME { get; set; }

    [MaxLength(1024)]
    [Column("HASMIDDLENAMEORINITIAL", TypeName = "nvarchar(1024)")]
    public string? HASMIDDLENAMEORINITIAL { get; set; }
}
```

FILE: Fiben215Result.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Fiben;

[NotMapped]
public class Fiben215Result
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
    public static IQueryable<Fiben215Result> Fiben215(DbContext ctx)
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

        return ctx.Database.SqlQueryRaw<Fiben215Result>(sql);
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
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The placeholder {{schema}} is written as the schema of every table in the attributes and in the SQL text; it is replaced before compilation.",
    "The namespace Fiben of the input is kept for all entity files, the query file and the result class.",
    "Fiben215 is translated as raw SQL through Database.SqlQueryRaw<Fiben215Result>, not as LINQ, because the HAVING subquery is correlated to the group key (oPerson.HASPERSONNAME) and is not reliably translatable by EF Core LINQ. The SQL text is the input SQL, unchanged except for the schema placeholder.",
    "The method returns IQueryable<Fiben215Result>, a generic queryable of a projection class, instead of a non-generic IQueryable, so that the caller can read the fields AggResult1 and oPerson_hasPersonName by name.",
    "Fiben215Result is marked [NotMapped], so it is not registered as an entity type; SqlQueryRaw is assumed to accept an unmapped result type in EF Core 10.",
    "AggResult1 is double? because SUM over a nullable FLOAT column yields a nullable double and can be NULL; oPerson_hasPersonName is string? because HASPERSONNAME is nullable.",
    "The column names equal the property names, so the [Column] attributes only repeat the names; TypeName is set to datetime2(6), nvarchar(1024) and float to match the DDL. Collations are not mapped, since they are properties of the database columns and are left as they are.",
    "Every primary key is [Key] with [DatabaseGenerated(DatabaseGeneratedOption.None)], since the key values are supplied by the database data and not generated by EF Core.",
    "No navigation properties are added for the foreign keys, because the input has none and the queries do not need them.",
    "The query class is named Fiben215Query, the method is Fiben215, and the SQL is written inline in the method as a raw string literal; a separate .sql file with the same text is also supplied."
  ]
}
```
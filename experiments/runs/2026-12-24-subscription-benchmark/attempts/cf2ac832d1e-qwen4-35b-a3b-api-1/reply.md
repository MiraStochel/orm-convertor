FILE: Person.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LdbcSnb;

[Table("Person", Schema = "{{schema}}")]
public class Person
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long Id { get; set; }

    [Required]
    [StringLength(80)]
    public string FirstName { get; set; } = "";

    [Required]
    [StringLength(80)]
    public string LastName { get; set; } = "";

    [Required]
    [Column(TypeName = "varchar(10)")]
    public string Gender { get; set; } = "";

    [Column(TypeName = "date")]
    public DateOnly Birthday { get; set; }

    public DateTime CreationDate { get; set; }

    [Required]
    [Column(TypeName = "varchar(40)")]
    public string LocationIp { get; set; } = "";

    [Required]
    [Column(TypeName = "varchar(40)")]
    public string BrowserUsed { get; set; } = "";

    public long LocationCityId { get; set; }
}
```

FILE: Person_knows_Person.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LdbcSnb;

[Table("Person_knows_Person", Schema = "{{schema}}")]
public class Person_knows_Person
{
    [PrimaryKey(nameof(Person1Id), nameof(Person2Id))]
    public long Person1Id { get; set; }

    public long Person2Id { get; set; }

    public DateTime CreationDate { get; set; }
}
```

FILE: Place.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LdbcSnb;

[Table("Place", Schema = "{{schema}}")]
public class Place
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long Id { get; set; }

    [Required]
    [StringLength(256)]
    public string Name { get; set; } = "";

    [Required]
    [StringLength(256)]
    public string Url { get; set; } = "";

    [Required]
    [Column(TypeName = "varchar(12)")]
    public string Type { get; set; } = "";

    public long? PartOfPlaceId { get; set; }
}
```

FILE: LdbcBi11.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace LdbcSnb;

public static class LdbcBi11Query
{
    // The statement of LdbcBi11.sql, sent to SQL Server unchanged (apart from
    // COUNT_BIG, see the report). It is inlined here so that this file stands alone.
    private const string SqlText = """
        SELECT COUNT_BIG(*) AS TriangleCount
        FROM {{schema}}.Person_knows_Person AS kab
        JOIN {{schema}}.Person_knows_Person AS kbc ON kbc.Person1Id = kab.Person2Id
        JOIN {{schema}}.Person_knows_Person AS kca ON kca.Person1Id = kbc.Person2Id AND kca.Person2Id = kab.Person1Id
        JOIN {{schema}}.Person AS a ON a.Id = kab.Person1Id
        JOIN {{schema}}.Person AS b ON b.Id = kbc.Person1Id
        JOIN {{schema}}.Person AS c ON c.Id = kca.Person1Id
        JOIN {{schema}}.Place AS ca ON ca.Id = a.LocationCityId
        JOIN {{schema}}.Place AS cb ON cb.Id = b.LocationCityId
        JOIN {{schema}}.Place AS cc ON cc.Id = c.LocationCityId
        JOIN {{schema}}.Place AS co ON co.Id = ca.PartOfPlaceId
        WHERE co.Name = @country
          AND cb.PartOfPlaceId = co.Id AND cc.PartOfPlaceId = co.Id
          AND a.Id < b.Id AND b.Id < c.Id
          AND kab.CreationDate >= @startDate AND kab.CreationDate <= @endDate
          AND kbc.CreationDate >= @startDate AND kbc.CreationDate <= @endDate
          AND kca.CreationDate >= @startDate AND kca.CreationDate <= @endDate
        """;

    public static IQueryable<LdbcBi11Row> LdbcBi11(DbContext ctx, string country, DateTime startDate, DateTime endDate)
        => ctx.Database.SqlQueryRaw<LdbcBi11Row>(SqlText, country, startDate, endDate);
}

public class LdbcBi11Row
{
    public long TriangleCount { get; set; }
}
```

FILE: LdbcBi11.sql | SqlQuery
```sql
SELECT COUNT_BIG(*) AS TriangleCount
FROM {{schema}}.Person_knows_Person AS kab
JOIN {{schema}}.Person_knows_Person AS kbc ON kbc.Person1Id = kab.Person2Id
JOIN {{schema}}.Person_knows_Person AS kca ON kca.Person1Id = kbc.Person2Id AND kca.Person2Id = kab.Person1Id
JOIN {{schema}}.Person AS a ON a.Id = kab.Person1Id
JOIN {{schema}}.Person AS b ON b.Id = kbc.Person1Id
JOIN {{schema}}.Person AS c ON c.Id = kca.Person1Id
JOIN {{schema}}.Place AS ca ON ca.Id = a.LocationCityId
JOIN {{schema}}.Place AS cb ON cb.Id = b.LocationCityId
JOIN {{schema}}.Place AS cc ON cc.Id = c.LocationCityId
JOIN {{schema}}.Place AS co ON co.Id = ca.PartOfPlaceId
WHERE co.Name = @country
  AND cb.PartOfPlaceId = co.Id AND cc.PartOfPlaceId = co.Id
  AND a.Id < b.Id AND b.Id < c.Id
  AND kab.CreationDate >= @startDate AND kab.CreationDate <= @endDate
  AND kbc.CreationDate >= @startDate AND kbc.CreationDate <= @endDate
  AND kca.CreationDate >= @startDate AND kca.CreationDate <= @endDate
```

REPORT:

```json
{
  "model": "Claude Sonnet 4.5 (as delivered through this assistant interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "LdbcBi11 is run as raw SQL through DbContext.Database.SqlQueryRaw<T> instead of LINQ: SELECT COUNT(*) over the joins must return exactly one row (0 when there is no triangle), while a LINQ GroupBy/aggregate projection would return no row at all and a bare Count() would execute the query eagerly, which the contract forbids. The statement is therefore the source T-SQL, sent to the same tables in {{schema}}.",
    "The SQL statement is given twice on purpose: inlined in LdbcBi11.cs so the file compiles and runs by itself, and as LdbcBi11.sql of role SqlQuery, as the form of the answer requires. Nothing loads the .sql file at run time.",
    "COUNT(*) was written as COUNT_BIG(*) so that the column is BIGINT and matches the CLR type long of TriangleCount without any reader conversion; the value (and therefore the rows) is identical.",
    "TriangleCount is typed long, matching the pervasive use of long in the input classes. The call contract gives no type for the result field, so this is a free choice.",
    "The parameters keep the source names @country, @startDate and @endDate and are passed positionally, in the order of the call contract (country, startDate, endDate), which is the order in which those names first appear in the statement; EF Core is assumed to bind raw-SQL parameters to the distinct placeholders of the statement in order of first appearance.",
    "{{schema}} is written literally in every table name, in the [Table] attributes and in the SQL text, and is expected to be replaced before compilation.",
    "No DbContext, no OnModelCreating and no fluent configuration are emitted; only attributes are used, as required. The result-row class LdbcBi11Row lives in the query file and is therefore not registered as an entity type.",
    "The key properties are annotated [DatabaseGenerated(DatabaseGeneratedOption.None)] because the DDL declares no IDENTITY; this only affects writes, of which there are none.",
    "The entity classes carry no navigation properties (as in the input), so no relationship is modelled; LocationCityId, PartOfPlaceId, Person1Id and Person2Id stay plain columns, which does not change any query result.",
    "DateOnly (EF Core SQL Server default type date), DateTime (datetime2), [StringLength] for the nvarchar columns and [Column(TypeName = ...)] for the varchar columns mirror the given DDL; column types do not influence the raw-SQL query, they only describe the existing tables."
  ]
}
```
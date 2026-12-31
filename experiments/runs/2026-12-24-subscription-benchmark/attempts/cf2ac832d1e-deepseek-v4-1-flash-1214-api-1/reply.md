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
    [MaxLength(80)]
    [Column(TypeName = "nvarchar(80)")]
    public string FirstName { get; set; } = "";

    [Required]
    [MaxLength(80)]
    [Column(TypeName = "nvarchar(80)")]
    public string LastName { get; set; } = "";

    [Required]
    [MaxLength(10)]
    [Column(TypeName = "varchar(10)")]
    public string Gender { get; set; } = "";

    [Column(TypeName = "date")]
    public DateOnly Birthday { get; set; }

    [Column(TypeName = "datetime2(3)")]
    public DateTime CreationDate { get; set; }

    [Required]
    [MaxLength(40)]
    [Column(TypeName = "varchar(40)")]
    public string LocationIp { get; set; } = "";

    [Required]
    [MaxLength(40)]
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
[PrimaryKey(nameof(Person1Id), nameof(Person2Id))]
public class Person_knows_Person
{
    public long Person1Id { get; set; }

    public long Person2Id { get; set; }

    [Column(TypeName = "datetime2(3)")]
    public DateTime CreationDate { get; set; }
}
```

FILE: Place.cs | CSharpEntity
```csharp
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
    [MaxLength(256)]
    [Column(TypeName = "nvarchar(256)")]
    public string Name { get; set; } = "";

    [Required]
    [MaxLength(256)]
    [Column(TypeName = "nvarchar(256)")]
    public string Url { get; set; } = "";

    [Required]
    [MaxLength(12)]
    [Column(TypeName = "varchar(12)")]
    public string Type { get; set; } = "";

    public long? PartOfPlaceId { get; set; }
}
```

FILE: LdbcBi11.cs | CSharpQuery
```csharp
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace LdbcSnb;

public static class LdbcBi11Query
{
    private const string Sql = """
        SELECT COUNT(*) AS TriangleCount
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

    public static IQueryable LdbcBi11(DbContext ctx, string country, DateTime startDate, DateTime endDate)
    {
        return ctx.Database.SqlQueryRaw<TriangleCountResult>(
            Sql,
            new SqlParameter("@country", SqlDbType.NVarChar, 4000)
            {
                Value = country is null ? DBNull.Value : country
            },
            new SqlParameter("@startDate", SqlDbType.DateTime)
            {
                Value = startDate
            },
            new SqlParameter("@endDate", SqlDbType.DateTime)
            {
                Value = endDate
            });
    }

    public sealed class TriangleCountResult
    {
        public int TriangleCount { get; set; }
    }
}
```

FILE: LdbcBi11.sql | SqlQuery
```sql
SELECT COUNT(*) AS TriangleCount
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
  "model": "OpenAI ChatGPT (exact model version not exposed in this interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Raw SQL through SqlQueryRaw is used so the aggregate COUNT(*) always returns exactly one row, including a zero count when no rows match.",
    "The COUNT(*) result is mapped to an Int32 property named TriangleCount, matching SQL Server's int return type for COUNT.",
    "Dapper's DateTime parameters are represented with SqlDbType.DateTime and string parameters with SqlDbType.NVarChar, preserving the source parameter behavior.",
    "The unmapped result type is nested inside the query class and is mapped by matching the TriangleCount property name to the SQL column alias.",
    "Column collations are supplied by the existing database columns and therefore are not repeated in attributes or SQL."
  ]
}
```
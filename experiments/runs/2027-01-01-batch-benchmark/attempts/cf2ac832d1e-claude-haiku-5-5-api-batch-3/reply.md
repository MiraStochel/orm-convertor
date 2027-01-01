FILE: Person.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LdbcSnb;

[Table("Person", Schema = "{{schema}}")]
public class Person
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public long Id { get; set; }

    [MaxLength(80)]
    [Column(TypeName = "nvarchar(80)")]
    public string FirstName { get; set; } = "";

    [MaxLength(80)]
    [Column(TypeName = "nvarchar(80)")]
    public string LastName { get; set; } = "";

    [MaxLength(10)]
    [Column(TypeName = "varchar(10)")]
    public string Gender { get; set; } = "";

    [Column(TypeName = "date")]
    public DateOnly Birthday { get; set; }

    [Column(TypeName = "datetime2(3)")]
    public DateTime CreationDate { get; set; }

    [MaxLength(40)]
    [Column(TypeName = "varchar(40)")]
    public string LocationIp { get; set; } = "";

    [MaxLength(40)]
    [Column(TypeName = "varchar(40)")]
    public string BrowserUsed { get; set; } = "";

    public long LocationCityId { get; set; }
}
```

FILE: Person_knows_Person.cs | CSharpEntity
```csharp
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace LdbcSnb;

[PrimaryKey(nameof(Person1Id), nameof(Person2Id))]
[Table("Person_knows_Person", Schema = "{{schema}}")]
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

    [MaxLength(256)]
    [Column(TypeName = "nvarchar(256)")]
    public string Name { get; set; } = "";

    [MaxLength(256)]
    [Column(TypeName = "nvarchar(256)")]
    public string Url { get; set; } = "";

    [MaxLength(12)]
    [Column(TypeName = "varchar(12)")]
    public string Type { get; set; } = "";

    public long? PartOfPlaceId { get; set; }
}
```

FILE: LdbcBi11Result.cs | CSharpEntity
```csharp
using Microsoft.EntityFrameworkCore;

namespace LdbcSnb;

[Keyless]
public class LdbcBi11Result
{
    public int TriangleCount { get; set; }
}
```

FILE: LdbcBi11.cs | CSharpQuery
```csharp
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace LdbcSnb;

public static class LdbcBi11Queries
{
    private const string Sql = """
        SELECT COUNT(*) AS TriangleCount
        FROM [{{schema}}].[Person_knows_Person] AS kab
        JOIN [{{schema}}].[Person_knows_Person] AS kbc ON kbc.Person1Id = kab.Person2Id
        JOIN [{{schema}}].[Person_knows_Person] AS kca ON kca.Person1Id = kbc.Person2Id AND kca.Person2Id = kab.Person1Id
        JOIN [{{schema}}].[Person] AS a ON a.Id = kab.Person1Id
        JOIN [{{schema}}].[Person] AS b ON b.Id = kbc.Person1Id
        JOIN [{{schema}}].[Person] AS c ON c.Id = kca.Person1Id
        JOIN [{{schema}}].[Place] AS ca ON ca.Id = a.LocationCityId
        JOIN [{{schema}}].[Place] AS cb ON cb.Id = b.LocationCityId
        JOIN [{{schema}}].[Place] AS cc ON cc.Id = c.LocationCityId
        JOIN [{{schema}}].[Place] AS co ON co.Id = ca.PartOfPlaceId
        WHERE co.Name = @country
          AND cb.PartOfPlaceId = co.Id AND cc.PartOfPlaceId = co.Id
          AND a.Id < b.Id AND b.Id < c.Id
          AND kab.CreationDate >= @startDate AND kab.CreationDate <= @endDate
          AND kbc.CreationDate >= @startDate AND kbc.CreationDate <= @endDate
          AND kca.CreationDate >= @startDate AND kca.CreationDate <= @endDate
        """;

    public static IQueryable<LdbcBi11Result> LdbcBi11(DbContext ctx, string country, DateTime startDate, DateTime endDate)
    {
        return ctx.Database.SqlQueryRaw<LdbcBi11Result>(
            Sql,
            new SqlParameter("@country", country),
            new SqlParameter("@startDate", startDate),
            new SqlParameter("@endDate", endDate));
    }
}
```

FILE: LdbcBi11.sql | SqlQuery
```sql
SELECT COUNT(*) AS TriangleCount
FROM [{{schema}}].[Person_knows_Person] AS kab
JOIN [{{schema}}].[Person_knows_Person] AS kbc ON kbc.Person1Id = kab.Person2Id
JOIN [{{schema}}].[Person_knows_Person] AS kca ON kca.Person1Id = kbc.Person2Id AND kca.Person2Id = kab.Person1Id
JOIN [{{schema}}].[Person] AS a ON a.Id = kab.Person1Id
JOIN [{{schema}}].[Person] AS b ON b.Id = kbc.Person1Id
JOIN [{{schema}}].[Person] AS c ON c.Id = kca.Person1Id
JOIN [{{schema}}].[Place] AS ca ON ca.Id = a.LocationCityId
JOIN [{{schema}}].[Place] AS cb ON cb.Id = b.LocationCityId
JOIN [{{schema}}].[Place] AS cc ON cc.Id = c.LocationCityId
JOIN [{{schema}}].[Place] AS co ON co.Id = ca.PartOfPlaceId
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
  "model": "Claude, a large language model by Anthropic (exact version not stated)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "LdbcBi11 is written as SQL through Database.SqlQueryRaw<LdbcBi11Result>, because a single COUNT(*) row that is also returned when no rows match is easiest to guarantee by the source SQL itself; the same SQL text is in the query file and in LdbcBi11.sql.",
    "The result class LdbcBi11Result is an entity file marked [Keyless], so the caller's registration of every public class in the entity files yields a valid keyless type for SqlQueryRaw.",
    "The query class is named LdbcBi11Queries, because a class and a method cannot both be named LdbcBi11 inside the same namespace member.",
    "SQL parameters are passed as SqlParameter objects named @country, @startDate and @endDate, matching the SQL text; DateTime values are sent with the driver's default type (datetime2).",
    "Entity column types are given with TypeName so they match the DDL: nvarchar(n) for the NVARCHAR columns, varchar(n) for the VARCHAR columns, date for Birthday, datetime2(3) for the CreationDate columns. Column collations are not configured and are left to the database.",
    "Id columns of Person and Place are marked DatabaseGenerated None, because the DDL has no IDENTITY property.",
    "Person_knows_Person has a composite key declared with [PrimaryKey] on the class, in the order Person1Id, Person2Id.",
    "No navigation properties or foreign key relationships are mapped; the foreign keys are not needed by the translated query, which uses the SQL text directly, and Dapper's source has none.",
    "Non-nullable reference types are mapped as required by convention; no [Required] attribute is added.",
    "The SQL schema placeholder is written inside brackets in the SQL text ([{{schema}}]) to allow any schema name; the table annotations use Schema = \"{{schema}}\"."
  ]
}
```
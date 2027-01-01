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

    [Required]
    [MaxLength(80)]
    public string FirstName { get; set; } = "";

    [Required]
    [MaxLength(80)]
    public string LastName { get; set; } = "";

    [Required]
    [Column(TypeName = "varchar(10)")]
    [MaxLength(10)]
    public string Gender { get; set; } = "";

    public DateOnly Birthday { get; set; }

    [Column(TypeName = "datetime2(3)")]
    public DateTime CreationDate { get; set; }

    [Required]
    [Column(TypeName = "varchar(40)")]
    [MaxLength(40)]
    public string LocationIp { get; set; } = "";

    [Required]
    [Column(TypeName = "varchar(40)")]
    [MaxLength(40)]
    public string BrowserUsed { get; set; } = "";

    public long LocationCityId { get; set; }
}
```

FILE: Person_knows_Person.cs | CSharpEntity
```csharp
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
    public string Name { get; set; } = "";

    [Required]
    [MaxLength(256)]
    public string Url { get; set; } = "";

    [Required]
    [Column(TypeName = "varchar(12)")]
    [MaxLength(12)]
    public string Type { get; set; } = "";

    public long? PartOfPlaceId { get; set; }
}
```

FILE: LdbcBi11.cs | CSharpQuery
```csharp
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace LdbcSnb;

public static class LdbcBi11Query
{
    public sealed class Row
    {
        public int TriangleCount { get; set; }
    }

    private const string Sql = @"SELECT COUNT(*) AS TriangleCount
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
  AND kca.CreationDate >= @startDate AND kca.CreationDate <= @endDate";

    public static IQueryable<Row> LdbcBi11(DbContext ctx, string country, DateTime startDate, DateTime endDate)
    {
        return ctx.Database.SqlQueryRaw<Row>(
            Sql,
            new SqlParameter("country", country),
            new SqlParameter("startDate", startDate),
            new SqlParameter("endDate", endDate));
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
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace LdbcSnb of the input is kept in all files, since the input has one.",
    "The query is a T-SQL statement with COUNT(*) and no GROUP BY, so it always returns exactly one row (0 when there are no triangles). A LINQ GroupBy translation would return zero rows for an empty match, so the query is written as SQL through Database.SqlQueryRaw. The same SQL text is kept in the .sql file (role SqlQuery) and as a private constant in the C# query file; the .sql file is a reference copy and is not compiled.",
    "The query class is named LdbcBi11Query so that it does not clash with the public static method LdbcBi11, which is the query name the caller uses.",
    "The projection type is a public nested class Row with one int member TriangleCount, because COUNT(*) is an int in SQL Server and the caller reads the field by name. Nested types are not entity types, so the caller does not register them.",
    "The parameters are passed as SqlParameter objects named country (string, nvarchar), startDate and endDate (DateTime, datetime2), which is how Dapper sends them.",
    "The table and column identifiers in the SQL are bracketed with [{{schema}}] so that the placeholder is replaced by the schema name.",
    "Person.Id, Place.Id and the Person_knows_Person composite key have no identity in the DDL, so single-column keys carry DatabaseGenerated(None); otherwise EF Core would assume value generation for a long key.",
    "Person_knows_Person uses the PrimaryKey attribute for its composite key (Person1Id, Person2Id).",
    "Column types are stated with Column(TypeName) where the DDL uses VARCHAR or DATETIME2(3), so that the model matches the database for writes. NVARCHAR columns use MaxLength only, which EF Core maps to nvarchar(n). Reads are not affected by these choices.",
    "Collations (Latin1_General_100_BIN2) cannot be set by attributes and are not set; comparisons use the column collation of the database, as in the source query.",
    "Non-nullable string properties carry Required, and Place.PartOfPlaceId is long? so it maps to a nullable BIGINT, as in the DDL.",
    "No navigation properties and no foreign-key configuration are added, because the query does not use them and the caller forbids fluent configuration.",
    "DateOnly Birthday maps to SQL Server date by the default of EF Core 10, so no TypeName is set for it.",
    "The entity classes are not marked Owned, ComplexType, or NotMapped, and do not derive from an EF Core type, so the caller registers all three.",
    "The reply contains no query files for entities beyond the single query, because the input has only one query."
  ]
}
```
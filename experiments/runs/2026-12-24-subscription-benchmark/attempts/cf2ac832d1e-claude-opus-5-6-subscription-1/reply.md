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
    [Column("Id", TypeName = "bigint")]
    public long Id { get; set; }

    [Required]
    [Column("FirstName", TypeName = "nvarchar(80)")]
    public string FirstName { get; set; } = "";

    [Required]
    [Column("LastName", TypeName = "nvarchar(80)")]
    public string LastName { get; set; } = "";

    [Required]
    [Column("Gender", TypeName = "varchar(10)")]
    public string Gender { get; set; } = "";

    [Column("Birthday", TypeName = "date")]
    public DateOnly Birthday { get; set; }

    [Column("CreationDate", TypeName = "datetime2(3)")]
    public DateTime CreationDate { get; set; }

    [Required]
    [Column("LocationIp", TypeName = "varchar(40)")]
    public string LocationIp { get; set; } = "";

    [Required]
    [Column("BrowserUsed", TypeName = "varchar(40)")]
    public string BrowserUsed { get; set; } = "";

    [Column("LocationCityId", TypeName = "bigint")]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("Person1Id", TypeName = "bigint")]
    public long Person1Id { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("Person2Id", TypeName = "bigint")]
    public long Person2Id { get; set; }

    [Column("CreationDate", TypeName = "datetime2(3)")]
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
    [Column("Id", TypeName = "bigint")]
    public long Id { get; set; }

    [Required]
    [Column("Name", TypeName = "nvarchar(256)")]
    public string Name { get; set; } = "";

    [Required]
    [Column("Url", TypeName = "nvarchar(256)")]
    public string Url { get; set; } = "";

    [Required]
    [Column("Type", TypeName = "varchar(12)")]
    public string Type { get; set; } = "";

    [Column("PartOfPlaceId", TypeName = "bigint")]
    public long? PartOfPlaceId { get; set; }
}
```

FILE: LdbcBi11.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace LdbcSnb;

public static class LdbcBi11Query
{
    // An aggregate without GROUP BY always yields one row, also when nothing matches.
    // A LINQ GroupBy over a constant would yield no row in that case, hence the SQL text.
    private const string Sql = """
        SELECT COUNT(*) AS [Value]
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

    public static IQueryable LdbcBi11(DbContext ctx, string country, DateTime startDate, DateTime endDate)
    {
        return ctx.Database
            .SqlQueryRaw<int>(
                Sql,
                new SqlParameter("@country", country),
                new SqlParameter("@startDate", startDate),
                new SqlParameter("@endDate", endDate))
            .Select(count => new { TriangleCount = count });
    }
}
```

FILE: LdbcBi11.sql | SqlQuery
```sql
SELECT COUNT(*) AS [Value]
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's email address; it was not used in the translation.",
    "The interface supplied environment details (working directory, platform, shell, OS version, current date, model name) and general agent instructions; only the model name was used, for this report."
  ],
  "assumptions": [
    "The query is written as SQL through SqlQueryRaw<int> because COUNT(*) without GROUP BY always returns exactly one row, with 0 when nothing matches; a composable LINQ GroupBy over a constant would return no row in that case.",
    "The method starts from ctx.Database rather than ctx.Set<TEntity>(), because the result is a scalar and not an entity.",
    "SqlQueryRaw for a scalar type needs the column name Value when it is composed over, so the SQL aliases the count as [Value] and the LINQ projection renames it to TriangleCount.",
    "The parameters are passed as SqlParameter objects without an explicit type, so that SqlClient infers nvarchar for the string and datetime for the DateTime values, which is assumed to be what Dapper sends for the source query.",
    "None of the three arguments is null.",
    "No navigation properties were added, because the input classes have none and the query does not need them; the foreign keys of the database are therefore not part of the model.",
    "The keys are marked as not database-generated, because the table definitions have no IDENTITY columns.",
    "The BIN2 column collations are not mapped, because they cannot be stated with the allowed attributes; the comparison with co.Name uses the collation of the column in the database.",
    "The code was neither compiled nor run."
  ]
}
```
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
    [Column("Id")]
    public long Id { get; set; }

    [Required]
    [MaxLength(80)]
    [Column("FirstName", TypeName = "nvarchar(80)")]
    public string FirstName { get; set; } = "";

    [Required]
    [MaxLength(80)]
    [Column("LastName", TypeName = "nvarchar(80)")]
    public string LastName { get; set; } = "";

    [Required]
    [MaxLength(10)]
    [Column("Gender", TypeName = "varchar(10)")]
    public string Gender { get; set; } = "";

    [Column("Birthday", TypeName = "date")]
    public DateOnly Birthday { get; set; }

    [Column("CreationDate", TypeName = "datetime2(3)")]
    public DateTime CreationDate { get; set; }

    [Required]
    [MaxLength(40)]
    [Column("LocationIp", TypeName = "varchar(40)")]
    public string LocationIp { get; set; } = "";

    [Required]
    [MaxLength(40)]
    [Column("BrowserUsed", TypeName = "varchar(40)")]
    public string BrowserUsed { get; set; } = "";

    [Column("LocationCityId")]
    public long LocationCityId { get; set; }
}
```

FILE: Person_knows_Person.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LdbcSnb;

[PrimaryKey(nameof(Person1Id), nameof(Person2Id))]
[Table("Person_knows_Person", Schema = "{{schema}}")]
public class Person_knows_Person
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("Person1Id")]
    public long Person1Id { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("Person2Id")]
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
    [Column("Id")]
    public long Id { get; set; }

    [Required]
    [MaxLength(256)]
    [Column("Name", TypeName = "nvarchar(256)")]
    public string Name { get; set; } = "";

    [Required]
    [MaxLength(256)]
    [Column("Url", TypeName = "nvarchar(256)")]
    public string Url { get; set; } = "";

    [Required]
    [MaxLength(12)]
    [Column("Type", TypeName = "varchar(12)")]
    public string Type { get; set; } = "";

    [Column("PartOfPlaceId")]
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
    public static IQueryable LdbcBi11(DbContext ctx, string country, DateTime startDate, DateTime endDate)
    {
        const string sql = """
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

        return ctx.Database
            .SqlQueryRaw<int>(
                sql,
                new SqlParameter("country", country),
                new SqlParameter("startDate", startDate),
                new SqlParameter("endDate", endDate))
            .Select(count => new { TriangleCount = count });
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
  "model": "Claude (Anthropic), exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace LdbcSnb of the input is kept for all entity and query files.",
    "LdbcBi11 is written as SQL through SqlQueryRaw, because COUNT(*) without GROUP BY always yields exactly one row (0 when nothing matches), which a LINQ query over these tables cannot reproduce without an extra one-row source. The SQL is in LdbcBi11.sql and embedded verbatim in LdbcBi11.cs; both use {{schema}} in bracketed form.",
    "The query class is named LdbcBi11Query, because a class and a method cannot share the name LdbcBi11 in C#; the method is LdbcBi11 as the query requires.",
    "The method returns the non-generic IQueryable, since the element is an anonymous type that cannot be named in a signature; each element has the member TriangleCount.",
    "SqlQueryRaw<int> is used because SQL Server's COUNT(*) returns INT, matching the type Dapper would return.",
    "Parameters are passed as SqlParameter objects with inferred types: string as nvarchar, DateTime as datetime. This matches how ADO.NET and Dapper send the arguments. Because the column CreationDate is datetime2(3), datetime parameters can round sub-millisecond parts differently from datetime2; this is the same as the source query, so it is kept.",
    "Column types are declared with TypeName to match the DDL (nvarchar, varchar, date, datetime2(3)). No collation is declared, because the column collations govern the comparisons.",
    "Id properties are marked DatabaseGenerated None, because the DDL declares no identity on them and EF Core's convention would otherwise expect one.",
    "The composite key of Person_knows_Person is declared with [PrimaryKey] on the class, in the order Person1Id, Person2Id.",
    "No navigation properties are added: the entity classes carry scalar properties only, and the foreign keys of the DDL are not modelled as relationships, because the query uses explicit joins in SQL.",
    "The DDL's foreign keys and self-reference of Place are not mapped, as the translation creates and alters nothing.",
    "Entity classes are mapped with attributes only, and the DbContext is not part of the output, as the rules require."
  ]
}
```
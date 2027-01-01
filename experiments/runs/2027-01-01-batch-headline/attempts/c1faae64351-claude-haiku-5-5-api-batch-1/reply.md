FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }
}
```

FILE: Address.cs | CSharpEntity
```csharp
namespace Shop;

public class Address
{
    public string? Street { get; set; }

    public string? City { get; set; }
}
```

FILE: Order.cs | CSharpEntity
```csharp
namespace Shop;

public class Order
{
    public int OrderId { get; set; }

    public decimal Total { get; set; }

    public int? BuyerCustomerId { get; set; }

    public int PayerCustomerId { get; set; }

    public string? ShipTo_Street { get; set; }

    public string? ShipTo_City { get; set; }
}
```

FILE: FindCustomersInCity.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomersInCityQuery
{
    public static List<dynamic> FindCustomersInCity(IDbConnection connection, string? city)
    {
        const string sql = """
            SELECT [c].[CustomerId], [c].[Name]
            FROM [{{schema}}].[Customers] AS [c]
            WHERE ([c].[City] = @city OR ([c].[City] IS NULL AND @city IS NULL))
            """;

        return connection.Query<dynamic>(sql, new { city }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs was not translated: it is EF Core configuration (DbContext, DbSet, HasDefaultSchema), and the brief excludes configuration and repository classes. The schema is written directly into the SQL text instead.",
    "The Customer entity omits the Label property: it is a read-only computed property, not a column, and the brief asks for properties with a getter and a setter. The [MaxLength] and [Precision] attributes were dropped because Dapper does not use them.",
    "The Order entity is flattened to the columns of the Orders table. Buyer and Payer are stored as BuyerCustomerId (int?, because Buyer is optional) and PayerCustomerId (int), following the EF Core foreign-key naming convention. The owned Address is stored as ShipTo_Street and ShipTo_City, following the EF Core owned-type column convention. Dapper cannot fill navigation properties, so none are kept on Order.",
    "The Address class is kept as a plain class mirroring the owned type. No query maps to it directly.",
    "The table is written as [{{schema}}].[Customers], with brackets around the schema and table names.",
    "The input's C# comparison c.City == city is translated to a null-safe SQL predicate: (City = @city OR (City IS NULL AND @city IS NULL)). This matches EF Core's behaviour when city is null, because under ANSI_NULLS a plain = would return no rows.",
    "The input has no OrderBy, so the SQL has no ORDER BY. Row order is whatever SQL Server returns, as in the source query. If the caller compares rows in order, the order may differ.",
    "The method returns List<dynamic> because the source query projects an anonymous type with CustomerId and Name. Dapper's dynamic rows expose those column names.",
    "The city parameter is typed string? because a null value is allowed and is handled by the null-safe predicate. Dapper sends it as nvarchar.",
    "The query class is named FindCustomersInCityQuery, and its method is FindCustomersInCity, as the brief requires."
  ]
}
```
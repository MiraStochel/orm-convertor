FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }
}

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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomersInCityQuery
{
    public static List<dynamic> FindCustomersInCity(IDbConnection connection, string? city)
    {
        const string sql = """
            SELECT c.CustomerId, c.Name
            FROM [{{schema}}].[Customers] AS c
            WHERE (c.City = @city OR (c.City IS NULL AND @city IS NULL));
            """;

        return connection.Query<dynamic>(sql, new { city }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The EF Core ShopContext and its default-schema configuration are not translated as a class; the literal schema placeholder {{schema}} is used in the SQL.",
    "Customer.Label is a computed, non-column member and is omitted from the Dapper entity.",
    "The owned Address columns are flattened into Order as ShipTo_Street and ShipTo_City, and relationship navigations are represented by the corresponding foreign-key columns so Dapper's default mapping can map the Orders table.",
    "City equality uses SQL null compensation so that null parameters follow C# and EF Core equality semantics.",
    "The anonymous projection is returned as dynamic rows."
  ]
}
```
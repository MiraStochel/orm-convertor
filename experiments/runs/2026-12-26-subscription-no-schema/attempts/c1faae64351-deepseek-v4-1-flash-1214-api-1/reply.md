FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }
}

public class Address
{
    public string? Street { get; set; }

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
    public static List<dynamic> FindCustomersInCity(IDbConnection connection, string city)
    {
        const string sql = """
            SELECT c.CustomerId, c.Name
            FROM [{{schema}}].[Customers] AS c
            WHERE c.City = @city
               OR (c.City IS NULL AND @city IS NULL);
            """;

        return connection.Query<dynamic>(sql, new { city }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "OpenAI GPT-5 (exact version not provided by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "By EF Core conventions, Customer maps to [{{schema}}].[Customers] with columns CustomerId, Name, and City.",
    "The owned Address on Order.ShipTo is table-split into Orders columns ShipTo_Street and ShipTo_City; Order's conventional shadow foreign keys are BuyerCustomerId and PayerCustomerId.",
    "ShopContext is configuration rather than a query entity, so its only translation-relevant behavior, the default schema, is embedded in the query's table name.",
    "The projection is returned as Dapper dynamic rows, preserving the column names CustomerId and Name from the source anonymous projection.",
    "The predicate includes SQL null compensation so that equality against a null city parameter follows the C# equality semantics used by the LINQ query."
  ]
}
```
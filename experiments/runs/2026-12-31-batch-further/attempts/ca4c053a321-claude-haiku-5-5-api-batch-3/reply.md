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
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersInCityQuery
{
    public static List<dynamic> FindCustomersInCity(IDbConnection connection, string? city)
    {
        const string sql = """
            SELECT [c].[CustomerId], [c].[Name]
            FROM [{{schema}}].[Customers] AS [c]
            WHERE [c].[City] = @city OR ([c].[City] IS NULL AND @city IS NULL)
            """;
        return connection.Query(sql, new { city }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic), version not known to me",
  "toolsUsed": ["check"],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The Customer.Label computed property is not a column and is omitted from the entity class; the entity keeps only the columns of the Customers table.",
    "The Address owned type is flattened: Order carries ShipTo_Street and ShipTo_City as columns, since Dapper does not map nested owned objects.",
    "Order.Buyer and Order.Payer navigations are replaced by the foreign key columns BuyerCustomerId (nullable) and PayerCustomerId.",
    "ShopContext and the OnModelCreating configuration have no Dapper counterpart and are not translated; the schema is written directly in the SQL text.",
    "The source comparison c.City == city is translated with null semantics (matching NULL to a null parameter), as EF Core does for nullable parameters.",
    "The source method is void and discards its result; the translation returns List<dynamic> with the projected columns CustomerId and Name.",
    "The source has no ordering, so the translated SQL has no ORDER BY either.",
    "The parameter city is typed string? so that a null value is accepted.",
    "The file FindCustomersInCity.query.cs is written with the class name FindCustomersInCityQuery, holding the method FindCustomersInCity."
  ]
}
```
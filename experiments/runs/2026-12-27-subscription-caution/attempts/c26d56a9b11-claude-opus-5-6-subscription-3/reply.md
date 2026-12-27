FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }

    // Computed in memory; there is no such column.
    public string Label => Name + " (" + City + ")";
}
```

FILE: Address.cs | CSharpEntity
```csharp
namespace Shop;

// Stored in the columns ShipTo_Street and ShipTo_City of the table Orders.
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

    // The members below have no column of their own: Dapper leaves them unset
    // unless a query fills them, for example by multi-mapping.
    public Customer? Buyer { get; set; }

    public Customer Payer { get; set; } = null!;

    public Address ShipTo { get; set; } = null!;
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
        // A null city selects the customers without a city, as the C# comparison in the source does.
        const string sql = """
            SELECT [c].[CustomerId], [c].[Name]
            FROM [{{schema}}].[Customers] AS [c]
            WHERE [c].[City] = @city OR ([c].[City] IS NULL AND @city IS NULL)
            """;

        return connection.Query<dynamic>(sql, new { city }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface (Claude Agent SDK): instructions on time estimates, working directory, platform, shell and operating system details, model name, current date; not used for the translation",
    "Context attached by Claude Code: the user's email address; not used for the translation"
  ],
  "assumptions": [
    "Entity Customer: Label is kept as the get-only computed property of the input, although the answer form asks for properties with a getter and a setter, because it reads no column. No query uses it, so no rows depend on it.",
    "Entity Order: the columns BuyerCustomerId, PayerCustomerId, ShipTo_Street and ShipTo_City are added as flat properties so that Dapper can map them by name; Buyer, Payer and ShipTo are kept under their input names but are not filled by Dapper on their own. No query reads Orders, so no rows depend on it.",
    "ShopContext.cs has no counterpart file: its only content, the default schema and the table names, is written into the SQL text."
  ]
}
```
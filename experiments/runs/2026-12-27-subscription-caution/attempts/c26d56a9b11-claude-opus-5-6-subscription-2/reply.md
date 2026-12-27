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
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
            WHERE [c].[City] = @city
               OR ([c].[City] IS NULL AND @city IS NULL)
            """;

        return connection.Query(sql, new { city }).ToList();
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
    "Interface system prompt: agent identity, a note on time estimates, and environment details (working directory, operating system, shell, date, model name); only the model name was used, for this report",
    "Interface-supplied user context: the user's e-mail address; not used"
  ],
  "assumptions": [
    "Entity classes (no effect on the rows of any query): Order is written flat, after its columns. The navigations Buyer and Payer become BuyerCustomerId and PayerCustomerId, and the owned type Address (ShipTo) becomes ShipTo_Street and ShipTo_City, so there is no separate Address class.",
    "Entity classes (no effect on the rows of any query): Customer.Label is left out because it is a computed, get-only property that reads no column of its own and no query uses it.",
    "ShopContext.cs has no file of its own in the translation: its only mapping content, the default schema and the table names, is written into the SQL text."
  ]
}
```
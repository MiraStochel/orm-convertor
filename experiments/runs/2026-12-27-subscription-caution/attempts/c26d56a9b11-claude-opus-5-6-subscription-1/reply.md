FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }

    // Computed in memory from Name and City; it is not a column.
    public string Label => Name + " (" + City + ")";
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
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomersInCityQuery
{
    public static List<dynamic> FindCustomersInCity(IDbConnection connection, string? city)
    {
        // A null city matches the rows whose City is NULL, as the C# comparison in the source does.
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
    "A system prompt of the interface (Claude Agent SDK) with general instructions, a note on the model's writing speed, the model's name, the current date and details of the environment (working directory, platform, shell, operating system); only the model's name was used, for this report",
    "An automatically attached reminder with the user's e-mail address; ignored"
  ],
  "assumptions": [
    "Order (entity shape, no query affected): the class is flat and named after the columns. The navigations Buyer and Payer became the foreign key properties BuyerCustomerId and PayerCustomerId, and the owned object ShipTo became ShipTo_Street and ShipTo_City, because Dapper fills neither navigations nor nested objects from a plain row. The class Address has no table of its own and was therefore left out.",
    "Customer.Label (entity shape, no query affected): kept as a get-only property computed in memory, as in the input, although the other entity properties have a getter and a setter; it corresponds to no column and no SQL text selects it."
  ]
}
```
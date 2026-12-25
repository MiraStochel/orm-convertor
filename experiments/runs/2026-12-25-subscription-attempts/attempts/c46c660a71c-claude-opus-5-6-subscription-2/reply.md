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

FILE: FindCustomersInCity.cs | CSharpQuery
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
    "System prompt of the interface: Claude agent role, a note on time estimates, and environment details (working directory, platform, shell, operating system, model name, current date); not used for the translation",
    "Automatically attached context with the user's email address; not used for the translation"
  ],
  "assumptions": [
    "The parameter city may be null. EF Core then translates c.City == city to IS NULL, so the SQL also matches rows whose City is NULL when @city is NULL.",
    "The source query has no ordering, so the SQL has no ORDER BY and the row order is unspecified, as in the source.",
    "Entity classes hold only properties that read a column. In Order, the navigations Buyer and Payer are therefore represented by their foreign key columns BuyerCustomerId and PayerCustomerId.",
    "The owned type Address has no table of its own. Its columns are the properties ShipTo_Street and ShipTo_City of Order, spelled like the columns because Dapper matches by column name, and no separate Address class is written.",
    "Customer.Label is a computed, getter-only property that EF Core does not map to a column and that the query does not use. It is omitted because the entity classes are to contain only column properties with a getter and a setter.",
    "The attributes MaxLength, Precision and Owned are omitted because Dapper does not use them.",
    "The static class is named FindCustomersInCityQuery because a C# class cannot contain a method with the name of the class itself."
  ]
}
```
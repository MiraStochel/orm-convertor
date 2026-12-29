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
    "A system reminder supplied by the interface with the user's e-mail address; ignored, not used in the translation",
    "System instructions of the interface: agent identity, a note on time estimates, and environment details (working directory, platform, shell, OS version, date, model name); only the model name was used, for this report"
  ],
  "assumptions": [
    "The tables and columns follow the EF Core conventions: table Customers (CustomerId, Name, City) and table Orders (OrderId, Total, BuyerCustomerId, PayerCustomerId, ShipTo_Street, ShipTo_City), both in the schema {{schema}}.",
    "Customer.Label has no setter, so EF Core does not map it and it has no column; it is left out of the entity class, which holds only properties that read a column.",
    "The navigations Order.Buyer and Order.Payer are represented by their shadow foreign key columns: BuyerCustomerId (nullable, optional navigation) and PayerCustomerId (not nullable, required navigation).",
    "The owned type Address has no table of its own; its columns lie in Orders and are represented by Order.ShipTo_Street and Order.ShipTo_City, so there is no separate Address class.",
    "The length and precision attributes (MaxLength, Precision) are left out, because Dapper does not use them and the tables already exist.",
    "ShopContext has no counterpart in Dapper; its default schema is written into the SQL text.",
    "The parameter city may be null. EF Core then compares with IS NULL, so the SQL text returns the customers without a city in that case.",
    "The source query has no ordering, so the translation has none and the order of the rows is not defined.",
    "The static class is named FindCustomersInCityQuery, because a C# member cannot have the name of its enclosing class."
  ]
}
```
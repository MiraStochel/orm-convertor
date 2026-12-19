FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }

    public string Label => Name + " (" + City + ")";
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
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersInCityQuery
{
    public static List<dynamic> FindCustomersInCity(IDbConnection connection, string? city)
    {
        const string sql = @"
SELECT [c].[CustomerId], [c].[Name]
FROM [{{schema}}].[Customers] AS [c]
WHERE [c].[City] = @city OR ([c].[City] IS NULL AND @city IS NULL)";

        return connection.Query(sql, new { city }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic), model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs is not translated into a file: the task forbids repository or configuration classes, and the only thing it holds is the default schema, which is written into the SQL text.",
    "Order is flattened to the columns of its table: the navigation properties Buyer and Payer become BuyerCustomerId (int?) and PayerCustomerId (int), and the owned ShipTo becomes ShipTo_Street and ShipTo_City. Dapper does not map navigation or owned types.",
    "The Address class is kept as a plain class and is not used by any mapped entity.",
    "Customer.Label is kept as a getter-only computed property; Dapper ignores it and it is not a column.",
    "The query parameter city is string? and the SQL also matches NULL cities when city is null, because EF Core translates == null to IS NULL.",
    "The query returns List<dynamic> with the columns CustomerId and Name, as in the source projection.",
    "The static class is named FindCustomersInCityQuery so that it does not clash with the method name.",
    "MaxLength and Precision attributes are dropped because the tables already exist."
  ]
}
```
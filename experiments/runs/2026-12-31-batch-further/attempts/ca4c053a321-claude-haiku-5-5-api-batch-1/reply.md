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
            WHERE ([c].[City] = @city OR ([c].[City] IS NULL AND @city IS NULL))
            """;
        return connection.Query<dynamic>(sql, new { city }).ToList();
    }
}
```
REPORT:
```json
{
  "model": "Claude (Anthropic model, version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The Label computed property of Customer is not a column and is dropped from the entity.",
    "The Address owned type is not a table; its columns are flattened into Order as ShipTo_Street and ShipTo_City, because Dapper does not map underscore column names to nested objects.",
    "ShopContext and the DbContext configuration are dropped: no repository, configuration or context is part of the translation.",
    "The query class is named FindCustomersInCityQuery because a C# method cannot share the name of its enclosing class; the method is FindCustomersInCity as required.",
    "The city parameter is typed string? and the EF null semantics of c.City == city are reproduced in SQL: a null city matches rows whose City is NULL.",
    "The query has no ORDER BY, as the source has none; row order is not specified by the source.",
    "The entity classes are included for the mapped tables, although the only query returns dynamic rows."
  ]
}
```
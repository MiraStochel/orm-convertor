FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
    public string? City { get; set; }
    public string Label => Name + " (" + City + ")";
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
    public Customer? Buyer { get; set; }
    public Customer Payer { get; set; } = null!;
    public Address ShipTo { get; set; } = null!;
}
```

FILE: ShopContext.cs | CSharpEntity
```csharp
namespace Shop;

public static class ShopContext
{
    public const string Customers = "[{{schema}}].[Customers]";
    public const string Orders = "[{{schema}}].[Orders]";
}
```

FILE: FindOrderBuyers.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderBuyersQuery
{
    public static List<dynamic> FindOrderBuyers(IDbConnection connection)
    {
        const string sql = $"""
            SELECT o.[OrderId], b.[Name] AS [BuyerName]
            FROM {ShopContext.Orders} AS o
            LEFT JOIN {ShopContext.Customers} AS b
                ON b.[CustomerId] = o.[BuyerCustomerId]
            """;

        return connection.Query<dynamic>(sql, commandTimeout: 120).ToList();
    }
}
```

FILE: FindOrdersPaidBy.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersPaidByQuery
{
    public static List<dynamic> FindOrdersPaidBy(IDbConnection connection, string name)
    {
        const string sql = $"""
            SELECT o.[OrderId], o.[Total]
            FROM {ShopContext.Orders} AS o
            INNER JOIN {ShopContext.Customers} AS p
                ON p.[CustomerId] = o.[PayerCustomerId]
            WHERE p.[Name] = @name
            """;

        return connection.Query<dynamic>(sql, new { name }, commandTimeout: 120).ToList();
    }
}
```

FILE: FindOrdersShippedTo.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersShippedToQuery
{
    public static List<dynamic> FindOrdersShippedTo(IDbConnection connection, string city)
    {
        const string sql = $"""
            SELECT o.[OrderId], o.[ShipTo_Street] AS [Street]
            FROM {ShopContext.Orders} AS o
            WHERE o.[ShipTo_City] = @city
               OR (o.[ShipTo_City] IS NULL AND @city IS NULL)
            """;

        return connection.Query<dynamic>(sql, new { city }, commandTimeout: 120).ToList();
    }
}
```

FILE: FindCustomerLabels.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    public static List<dynamic> FindCustomerLabels(IDbConnection connection)
    {
        const string sql = $"""
            SELECT c.[CustomerId], c.[Name], c.[City]
            FROM {ShopContext.Customers} AS c
            """;

        return connection.Query<Customer>(sql, commandTimeout: 120)
            .Select(c => (dynamic)new { c.CustomerId, c.Label })
            .ToList();
    }
}
```

REPORT:
```json
{
  "model": "GPT-6 (Codex, precise version unavailable)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied workspace and environment metadata, sandbox permissions, approved command prefixes, a tool and skill catalog, and agent workflow and style instructions. I ignored these as sources for the translation."
  ],
  "assumptions": [
    "ShopContext is a static holder for schema-qualified table names. Dapper maps selected columns by name, and the queries resolve relationships explicitly.",
    "Order exposes the foreign keys and flattened shipping columns alongside the original navigation properties. The projection queries do not populate navigation properties.",
    "Customer.Label retains its original computed getter because it has no database column. FindCustomerLabels evaluates it in C# to preserve the original handling of a null City.",
    "The city parameter has the requested string signature. If the caller passes null at runtime, the query matches null shipping cities under EF Core's default null comparison semantics.",
    "The source queries specify no ordering, so result order is unspecified.",
    "I did not compile or run the translation, as requested."
  ]
}
```
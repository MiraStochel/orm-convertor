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

FILE: FindOrderBuyers.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderBuyersQuery
{
    public static List<dynamic> FindOrderBuyers(IDbConnection connection)
    {
        const string sql = @"
SELECT o.OrderId, b.Name AS BuyerName
FROM [{{schema}}].[Orders] AS o
LEFT JOIN [{{schema}}].[Customers] AS b ON b.CustomerId = o.BuyerCustomerId";

        return connection.Query<dynamic>(sql).ToList();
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
        const string sql = @"
SELECT o.OrderId, o.Total
FROM [{{schema}}].[Orders] AS o
INNER JOIN [{{schema}}].[Customers] AS p ON p.CustomerId = o.PayerCustomerId
WHERE p.Name = @name";

        return connection.Query<dynamic>(sql, new { name }).ToList();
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
    public static List<dynamic> FindOrdersShippedTo(IDbConnection connection, string? city)
    {
        const string sql = @"
SELECT o.OrderId, o.ShipTo_Street AS Street
FROM [{{schema}}].[Orders] AS o
WHERE (o.ShipTo_City = @city OR (o.ShipTo_City IS NULL AND @city IS NULL))";

        return connection.Query<dynamic>(sql, new { city }).ToList();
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
        const string sql = @"
SELECT c.CustomerId, c.Name + N' (' + ISNULL(c.City, N'') + N')' AS Label
FROM [{{schema}}].[Customers] AS c";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic model, version not stated in this conversation)",
  "toolsUsed": ["check"],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Customer.Label is not a mapped column; EF Core evaluates it on the client after loading Name and City. It is reproduced in SQL as Name + ' (' + ISNULL(City, '') + ')', because C# string concatenation treats a null City as an empty string.",
    "Order.Buyer is optional (BuyerCustomerId is nullable), so FindOrderBuyers uses a LEFT JOIN and BuyerName is null when there is no buyer. Order.Payer is required, so FindOrdersPaidBy uses an INNER JOIN.",
    "ShipTo is an owned type stored in the Orders columns ShipTo_Street and ShipTo_City, so no join is needed. The projected member Street is aliased accordingly.",
    "FindOrdersShippedTo keeps EF Core's null-safe equality: a null city matches rows whose ShipTo_City is NULL. The parameter is therefore typed string? here, and the other query parameters stay string.",
    "Query class names carry a Query suffix (FindOrderBuyersQuery and so on), because a C# method cannot have the same name as its enclosing class.",
    "No ORDER BY is added, because the source queries have none; the row order is therefore not guaranteed.",
    "The entity classes Customer and Order carry the columns the queries read. The computed Label is not a column and is not mapped in the entity.",
    "The schema placeholder {{schema}} is written literally in every SQL text, as the task requires."
  ]
}
```
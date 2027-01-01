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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrderBuyersQuery
{
    public static List<dynamic> FindOrderBuyers(IDbConnection connection)
    {
        const string sql = """
            SELECT [o].[OrderId] AS [OrderId], [b].[Name] AS [BuyerName]
            FROM [{{schema}}].[Orders] AS [o]
            LEFT JOIN [{{schema}}].[Customers] AS [b] ON [o].[BuyerCustomerId] = [b].[CustomerId]
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindOrdersPaidBy.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersPaidByQuery
{
    public static List<dynamic> FindOrdersPaidBy(IDbConnection connection, string name)
    {
        const string sql = """
            SELECT [o].[OrderId] AS [OrderId], [o].[Total] AS [Total]
            FROM [{{schema}}].[Orders] AS [o]
            INNER JOIN [{{schema}}].[Customers] AS [p] ON [o].[PayerCustomerId] = [p].[CustomerId]
            WHERE [p].[Name] = @name
            """;

        return connection.Query<dynamic>(sql, new { name }).ToList();
    }
}
```

FILE: FindOrdersShippedTo.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersShippedToQuery
{
    public static List<dynamic> FindOrdersShippedTo(IDbConnection connection, string? city)
    {
        const string sql = """
            SELECT [o].[OrderId] AS [OrderId], [o].[ShipTo_Street] AS [Street]
            FROM [{{schema}}].[Orders] AS [o]
            WHERE [o].[ShipTo_City] = @city
               OR ([o].[ShipTo_City] IS NULL AND @city IS NULL)
            """;

        return connection.Query<dynamic>(sql, new { city }).ToList();
    }
}
```

FILE: FindCustomerLabels.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    public static List<dynamic> FindCustomerLabels(IDbConnection connection)
    {
        const string sql = """
            SELECT [c].[CustomerId] AS [CustomerId],
                   [c].[Name] + N' (' + ISNULL([c].[City], N'') + N')' AS [Label]
            FROM [{{schema}}].[Customers] AS [c]
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction supplied by the interface about how to state time estimates; it has no bearing on the translation and was not used."
  ],
  "assumptions": [
    "The entity classes are flat and named after the columns: the navigations Buyer and Payer become the foreign key properties BuyerCustomerId and PayerCustomerId, and the owned type Address becomes ShipTo_Street and ShipTo_City on Order, so there is no separate Address class.",
    "Customer.Label is a get-only property that EF Core does not map to a column, so it is left out of the entity class. FindCustomerLabels computes it in SQL.",
    "EF Core evaluates Label on the client, where a null City is concatenated as an empty string. ISNULL([City], N'') reproduces this, so a customer without a city gets 'Name ()' and not NULL.",
    "FindOrderBuyers uses a LEFT JOIN because Buyer is optional: orders without a buyer are returned with BuyerName null.",
    "FindOrdersShippedTo follows the C# null semantics of EF Core: a null city matches the orders whose ShipTo_City is NULL.",
    "FindOrdersPaidBy compares with a non-nullable column, so a null name returns no rows, as in the source.",
    "The source queries have no OrderBy, so no row order is guaranteed and none was added.",
    "The static classes carry the suffix Query because a C# member cannot have the same name as its enclosing type.",
    "ShopContext has no counterpart in Dapper; its default schema is written into every SQL text."
  ]
}
```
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
        const string sql = """
            SELECT o.[OrderId], b.[Name] AS [BuyerName]
            FROM [{{schema}}].[Orders] AS o
            LEFT JOIN [{{schema}}].[Customers] AS b ON b.[CustomerId] = o.[BuyerCustomerId]
            """;

        return connection.Query<dynamic>(sql).AsList();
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
    public static List<dynamic> FindOrdersPaidBy(IDbConnection connection, string? name)
    {
        const string sql = """
            SELECT o.[OrderId], o.[Total]
            FROM [{{schema}}].[Orders] AS o
            INNER JOIN [{{schema}}].[Customers] AS p ON p.[CustomerId] = o.[PayerCustomerId]
            WHERE p.[Name] = @name
            """;

        return connection.Query<dynamic>(sql, new { name }).AsList();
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
        const string sql = """
            SELECT o.[OrderId], o.[ShipTo_Street] AS [Street]
            FROM [{{schema}}].[Orders] AS o
            WHERE o.[ShipTo_City] = @city
               OR (o.[ShipTo_City] IS NULL AND @city IS NULL)
            """;

        return connection.Query<dynamic>(sql, new { city }).AsList();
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
        const string sql = """
            SELECT c.[CustomerId],
                   c.[Name] + N' (' + COALESCE(c.[City], N'') + N')' AS [Label]
            FROM [{{schema}}].[Customers] AS c
            """;

        return connection.Query<dynamic>(sql).AsList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (made by Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Order is flattened to the columns of its table: the navigations Buyer and Payer become BuyerCustomerId and PayerCustomerId, and the owned type Address (property ShipTo) becomes ShipTo_Street and ShipTo_City, because Dapper maps columns to properties by name and has no navigations or owned types. The class Address is therefore not carried over.",
    "ShopContext has no counterpart in Dapper; its default schema is written into every SQL text.",
    "Customer.Label stays a computed property without a setter, as in the source, since no column backs it. FindCustomerLabels computes the same value in SQL.",
    "A NULL City gives an empty string inside the label, as C# string concatenation does in the source, hence the COALESCE.",
    "Buyer is optional, so FindOrderBuyers uses a LEFT JOIN and returns orders without a buyer with a NULL BuyerName.",
    "A null city matches orders whose ShipTo_City is NULL, as the null semantics of EF Core do; a null name matches no row, because Customers.Name is NOT NULL.",
    "The source queries have no ordering, so no ORDER BY was added."
  ]
}
```
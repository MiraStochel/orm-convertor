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
            LEFT JOIN [{{schema}}].[Customers] AS b ON o.[BuyerCustomerId] = b.[CustomerId]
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
    public static List<dynamic> FindOrdersPaidBy(IDbConnection connection, string name)
    {
        const string sql = """
            SELECT o.[OrderId], o.[Total]
            FROM [{{schema}}].[Orders] AS o
            INNER JOIN [{{schema}}].[Customers] AS p ON o.[PayerCustomerId] = p.[CustomerId]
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
        // A null city matches orders without a city, as the comparison in the source does.
        const string sql = """
            SELECT o.[OrderId], o.[ShipTo_Street] AS [Street]
            FROM [{{schema}}].[Orders] AS o
            WHERE o.[ShipTo_City] = @city OR (o.[ShipTo_City] IS NULL AND @city IS NULL)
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
        // Same text as Customer.Label; a null City counts as an empty string, as in C#.
        const string sql = """
            SELECT c.[CustomerId], c.[Name] + N' (' + COALESCE(c.[City], N'') + N')' AS [Label]
            FROM [{{schema}}].[Customers] AS c
            """;

        return connection.Query<dynamic>(sql).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Claude",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext has no counterpart in Dapper; its default schema is written into every SQL text as [{{schema}}].",
    "The navigations Order.Buyer and Order.Payer are replaced by the foreign key columns BuyerCustomerId and PayerCustomerId, and the owned type Address by the columns ShipTo_Street and ShipTo_City on Order, because the entity classes are named and typed after the columns they read.",
    "Customer.Label stays a computed, getter-only property because it is not a column. FindCustomerLabels computes the same text in SQL, with a NULL City treated as an empty string as C# string concatenation does.",
    "A null city in FindOrdersShippedTo matches orders whose ShipTo_City is NULL, following the C# null semantics of Entity Framework Core. The column Name is NOT NULL, so a null name in FindOrdersPaidBy matches no row and needs no special handling.",
    "No query has an ORDER BY, because the source queries define no order.",
    "The data annotations for length and precision are dropped, because Dapper does not read them and the tables already exist."
  ]
}
```
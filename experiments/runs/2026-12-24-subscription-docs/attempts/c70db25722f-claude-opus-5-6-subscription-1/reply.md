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
        const string sql = """
            SELECT o.[OrderId] AS [OrderId], b.[Name] AS [BuyerName]
            FROM [{{schema}}].[Orders] AS o
            LEFT JOIN [{{schema}}].[Customers] AS b ON b.[CustomerId] = o.[BuyerCustomerId]
            """;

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
        const string sql = """
            SELECT o.[OrderId] AS [OrderId], o.[Total] AS [Total]
            FROM [{{schema}}].[Orders] AS o
            INNER JOIN [{{schema}}].[Customers] AS p ON p.[CustomerId] = o.[PayerCustomerId]
            WHERE p.[Name] = @name
            """;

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
        const string sql = """
            SELECT o.[OrderId] AS [OrderId], o.[ShipTo_Street] AS [Street]
            FROM [{{schema}}].[Orders] AS o
            WHERE o.[ShipTo_City] = @city
               OR (@city IS NULL AND o.[ShipTo_City] IS NULL)
            """;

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
        const string sql = """
            SELECT c.[CustomerId] AS [CustomerId],
                   c.[Name] + N' (' + COALESCE(c.[City], N'') + N')' AS [Label]
            FROM [{{schema}}].[Customers] AS c
            """;

        return connection.Query<dynamic>(sql).ToList();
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
    "The interface supplied the user's account e-mail address; it was ignored.",
    "The interface supplied environment details (working directory, platform, shell, operating system version, current date, model name) and general agent instructions; only the model name was used, for this report."
  ],
  "assumptions": [
    "Each static class carries the suffix Query (for example FindOrderBuyersQuery), because a C# class cannot contain a method with the class's own name; the methods keep the names of the query files.",
    "The entity classes hold one property per table column. The navigations Buyer and Payer are therefore represented by the foreign key columns BuyerCustomerId and PayerCustomerId.",
    "The owned type Address is flattened into Order as ShipTo_Street and ShipTo_City, the names of its columns, so there is no separate Address class.",
    "Customer.Label is a get-only computed property that EF Core does not map to a column, so it is not in the entity class; FindCustomerLabels computes it in SQL.",
    "EF Core evaluates Label in the client, where concatenating a null City yields an empty string; COALESCE reproduces this, so a customer without a city gets the label 'Name ()'.",
    "Order.Buyer is optional, so FindOrderBuyers uses a LEFT JOIN and returns a null BuyerName for an order without a buyer; Order.Payer is required, so FindOrdersPaidBy uses an INNER JOIN.",
    "The parameter city may be null: EF Core's null semantics then match the rows whose ShipTo_City is NULL, and the SQL does the same. The column Customers.Name is NOT NULL, so a null name matches no row in either version.",
    "The source queries define no order, so no ORDER BY was added and the order of the rows is not guaranteed.",
    "The code was not compiled or run."
  ]
}
```
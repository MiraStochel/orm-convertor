FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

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
            SELECT o.[OrderId] AS [OrderId], c.[Name] AS [BuyerName]
            FROM [{{schema}}].[Orders] AS o
            LEFT JOIN [{{schema}}].[Customers] AS c ON o.[BuyerCustomerId] = c.[CustomerId]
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
            INNER JOIN [{{schema}}].[Customers] AS c ON o.[PayerCustomerId] = c.[CustomerId]
            WHERE c.[Name] = @name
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
    public static List<dynamic> FindOrdersShippedTo(IDbConnection connection, string city)
    {
        const string sql = """
            SELECT o.[OrderId] AS [OrderId], o.[ShipTo_Street] AS [Street]
            FROM [{{schema}}].[Orders] AS o
            WHERE o.[ShipTo_City] = @city
               OR (o.[ShipTo_City] IS NULL AND @city IS NULL)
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
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system note with the user's account e-mail address; it was ignored and is not used anywhere in the translation.",
    "The interface supplied an environment description (working directory, operating system, shell, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "ShopContext.cs has no Dapper counterpart (no context, repository or configuration is allowed), so no file is emitted for it; its default schema is written as {{schema}} in every SQL text.",
    "The owned type Address has no table of its own; its columns are flattened into Order as ShipTo_Street and ShipTo_City, and no separate Address class is emitted because entity properties must be named after the columns they read.",
    "The shadow foreign keys of Order.Buyer and Order.Payer are mapped as the properties BuyerCustomerId (int?) and PayerCustomerId (int), named after the columns in the DDL; the navigation properties Buyer, Payer and ShipTo are not kept, since Dapper has no navigations.",
    "Customer.Label is a get-only computed property that EF Core does not map to a column, so it is left out of the entity class (entity properties must have a getter and a setter and correspond to columns).",
    "FindCustomerLabels: EF Core evaluates Label on the client, where a null City concatenates as an empty string; the SQL reproduces this with COALESCE, so Label is never NULL.",
    "FindOrderBuyers: Buyer is an optional navigation, so EF Core uses a LEFT JOIN and returns every order, with BuyerName NULL where the order has no buyer; the translation does the same.",
    "FindOrdersPaidBy: Payer is a required navigation, so an INNER JOIN is used; a null name returns no rows, as in EF Core, because Name is NOT NULL.",
    "FindOrdersShippedTo: EF Core applies C# null semantics, so a null city matches rows whose ShipTo_City is NULL; the SQL adds the matching IS NULL branch. The projected column is named Street, after the member of the source projection.",
    "String parameters are sent by Dapper as nvarchar(4000) instead of the sized nvarchar that EF Core sends; this does not change comparison results under the given collation.",
    "The source queries have no ORDER BY, so none is added; row order is assumed not to be significant in the comparison.",
    "Each static class is named after its method with the suffix Query (for example FindOrderBuyersQuery), because a C# member cannot have the name of its enclosing type.",
    "The decimal Total is returned as System.Decimal and the int columns as System.Int32 in the dynamic rows, matching the CLR types of the source projection."
  ]
}
```
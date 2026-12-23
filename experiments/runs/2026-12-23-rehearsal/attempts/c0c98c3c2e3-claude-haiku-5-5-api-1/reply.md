FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? City { get; set; }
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

FILE: FindOrderBuyers.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrderBuyersQuery
{
    public static List<dynamic> FindOrderBuyers(IDbConnection connection)
    {
        const string sql = """
            SELECT o.[OrderId] AS [OrderId],
                   b.[Name] AS [BuyerName]
            FROM [{{schema}}].[Orders] AS o
            LEFT JOIN [{{schema}}].[Customers] AS b ON b.[CustomerId] = o.[BuyerCustomerId]
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

FILE: FindOrdersPaidBy.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrdersPaidByQuery
{
    public static List<dynamic> FindOrdersPaidBy(IDbConnection connection, string name)
    {
        const string sql = """
            SELECT o.[OrderId] AS [OrderId],
                   o.[Total] AS [Total]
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
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrdersShippedToQuery
{
    public static List<dynamic> FindOrdersShippedTo(IDbConnection connection, string city)
    {
        const string sql = """
            SELECT o.[OrderId] AS [OrderId],
                   o.[ShipTo_Street] AS [Street]
            FROM [{{schema}}].[Orders] AS o
            WHERE (o.[ShipTo_City] = @city OR (o.[ShipTo_City] IS NULL AND @city IS NULL))
            """;

        return connection.Query<dynamic>(sql, new { city }).ToList();
    }
}
```

FILE: FindCustomerLabels.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    public static List<dynamic> FindCustomerLabels(IDbConnection connection)
    {
        const string sql = """
            SELECT c.[CustomerId] AS [CustomerId],
                   c.[Name] AS [Name],
                   c.[City] AS [City]
            FROM [{{schema}}].[Customers] AS c
            """;

        return connection.Query<Customer>(sql, new { })
            .Select(c => (dynamic)new { c.CustomerId, Label = c.Name + " (" + c.City + ")" })
            .ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs produces no file: the rules forbid a repository class or configuration, and the context only holds the schema setting, which the SQL texts write explicitly.",
    "Shop.cs is translated to Customer.cs, Address.cs and Order.cs. Address is kept as a plain unmapped class because the owned type is flattened into the ShipTo_Street and ShipTo_City columns of Order.",
    "Customer has no Label property: it is not a column and is computed in C# by FindCustomerLabels.",
    "Label is computed client-side in C# as Name + ' (' + City + ')'. This matches the source, since EF Core evaluates the non-mapped getter in .NET, where a null City becomes an empty string.",
    "The SQL is shaped as EF Core would generate it: LEFT JOIN for the optional Buyer, INNER JOIN for the required Payer, and the owned ShipTo columns read directly from Orders.",
    "No ORDER BY is added, because the source query has none. Row order therefore follows the SQL Server plan, as it does for the EF query.",
    "FindOrdersShippedTo uses a null-safe equality, because EF Core matches a null city parameter against NULL columns. FindOrdersPaidBy uses plain equality, since the Name column is NOT NULL and the result is the same.",
    "String comparisons use SQL Server equality under the collation SQL_Latin1_General_CP1_CI_AS, as EF Core does, and not C# ordinal comparison.",
    "Projection queries return List<dynamic>. Dynamic rows come from Dapper, and the Label query returns anonymous objects with CustomerId and Label members.",
    "Each query class is named with a Query suffix (for example FindOrderBuyersQuery), because a class named like its method would not compile.",
    "The schema placeholder {{schema}} is written literally in every SQL text and in no C# identifier."
  ]
}
```
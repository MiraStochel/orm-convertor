FILE: Shop.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Customers", Schema = "{{schema}}")]
public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }
}

public class Address
{
    public string? Street { get; set; }

    public string? City { get; set; }
}

[Table("Orders", Schema = "{{schema}}")]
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
        var sql = """
            SELECT [o].[OrderId], [b].[Name] AS [BuyerName]
            FROM [{{schema}}].[Orders] AS [o]
            LEFT JOIN [{{schema}}].[Customers] AS [b]
                ON [o].[BuyerCustomerId] = [b].[CustomerId]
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
        var sql = """
            SELECT [o].[OrderId], [o].[Total]
            FROM [{{schema}}].[Orders] AS [o]
            INNER JOIN [{{schema}}].[Customers] AS [p]
                ON [o].[PayerCustomerId] = [p].[CustomerId]
            WHERE [p].[Name] = @name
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
        var sql = """
            SELECT [o].[OrderId], [o].[ShipTo_Street] AS [Street]
            FROM [{{schema}}].[Orders] AS [o]
            WHERE ([o].[ShipTo_City] = @city
                   OR ([o].[ShipTo_City] IS NULL AND @city IS NULL))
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
        var sql = """
            SELECT [c].[CustomerId],
                   CONCAT([c].[Name], N' (', [c].[City], N')') AS [Label]
            FROM [{{schema}}].[Customers] AS [c]
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "EF Core conventions map the DbSet names to the tables Customers and Orders in the {{schema}} schema.",
    "The owned Address navigation ShipTo is table-split into Orders, giving columns ShipTo_Street and ShipTo_City.",
    "The shadow foreign keys for Buyer and Payer are named BuyerCustomerId and PayerCustomerId.",
    "Customer.Label is a computed, unmapped property, so FindCustomerLabels computes it in SQL with CONCAT, matching C# concatenation when City is null.",
    "The comparison against nullable ShipTo_City uses EF Core's default C# null semantics so that a null city matches a null column value.",
    "All source queries project anonymous objects, so their Dapper methods return List<dynamic> with column aliases matching the projection member names.",
    "ShopContext is not emitted because the required output consists only of entity and query files; its schema mapping is represented by table attributes and fully qualified SQL."
  ]
}
```
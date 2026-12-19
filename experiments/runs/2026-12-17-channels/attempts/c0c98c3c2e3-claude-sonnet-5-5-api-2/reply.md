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
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderBuyersQuery
{
    public static List<dynamic> FindOrderBuyers(IDbConnection connection)
    {
        const string sql = @"
SELECT o.[OrderId] AS [OrderId], b.[Name] AS [BuyerName]
FROM [{{schema}}].[Orders] AS o
LEFT JOIN [{{schema}}].[Customers] AS b ON o.[BuyerCustomerId] = b.[CustomerId]";

        return connection.Query(sql).ToList();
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
SELECT o.[OrderId] AS [OrderId], o.[Total] AS [Total]
FROM [{{schema}}].[Orders] AS o
INNER JOIN [{{schema}}].[Customers] AS p ON o.[PayerCustomerId] = p.[CustomerId]
WHERE p.[Name] = @name";

        return connection.Query(sql, new { name }).ToList();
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
SELECT o.[OrderId] AS [OrderId], o.[ShipTo_Street] AS [Street]
FROM [{{schema}}].[Orders] AS o
WHERE o.[ShipTo_City] = @city OR (o.[ShipTo_City] IS NULL AND @city IS NULL)";

        return connection.Query(sql, new { city }).ToList();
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
SELECT c.[CustomerId] AS [CustomerId],
       c.[Name] + N' (' + ISNULL(c.[City], N'') + N')' AS [Label]
FROM [{{schema}}].[Customers] AS c";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs produces no output file: it only holds the DbContext and the default schema, and the task allows no repository, configuration or context class. The schema is written directly into every SQL text as {{schema}}.",
    "Customer.Label is a computed, unmapped property in EF (evaluated on the client as Name + \" (\" + City + \")\"). I left it out of the entity, which has only column properties with getters and setters. FindCustomerLabels computes it in SQL as Name + ' (' + ISNULL(City,'') + ')', which matches the C# result for a null City (\"Name ()\").",
    "Order is flattened to its columns: BuyerCustomerId (int?), PayerCustomerId, ShipTo_Street and ShipTo_City. The navigation properties Buyer, Payer and ShipTo are not mapped by Dapper, so they are dropped. The owned type Address is kept as a plain class (Street, City), but it is not used by any query.",
    "Query classes are named <Query>Query (e.g. FindOrderBuyersQuery) because a C# method cannot share the name of its enclosing class. The method names match the query names.",
    "Projections are returned as List<dynamic> with column aliases equal to the source projection member names (OrderId, BuyerName, Total, Street, CustomerId, Label).",
    "o.Buyer!.Name becomes a LEFT JOIN, so orders without a buyer return a null BuyerName, as EF does. o.Payer.Name uses an INNER JOIN because PayerCustomerId is NOT NULL.",
    "The city parameter is declared string? and the SQL treats a null parameter as matching null ShipTo_City, to follow C# null-equality semantics as EF does. The name parameter is a plain string compared with =.",
    "String comparison uses the database's default collation, as the EF-generated SQL does."
  ]
}
```
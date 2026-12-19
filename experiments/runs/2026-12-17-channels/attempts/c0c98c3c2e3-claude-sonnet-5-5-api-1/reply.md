FILE: Customer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Customers", Schema = "{{schema}}")]
public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }

    [NotMapped]
    public string Label { get; set; } = null!;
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderBuyersQuery
{
    public static List<dynamic> FindOrderBuyers(IDbConnection connection)
    {
        const string sql = @"
SELECT [o].[OrderId] AS [OrderId], [c].[Name] AS [BuyerName]
FROM [{{schema}}].[Orders] AS [o]
LEFT JOIN [{{schema}}].[Customers] AS [c] ON [o].[BuyerCustomerId] = [c].[CustomerId]";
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
SELECT [o].[OrderId] AS [OrderId], [o].[Total] AS [Total]
FROM [{{schema}}].[Orders] AS [o]
INNER JOIN [{{schema}}].[Customers] AS [c] ON [o].[PayerCustomerId] = [c].[CustomerId]
WHERE [c].[Name] = @name";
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
        const string sql = @"
SELECT [o].[OrderId] AS [OrderId], [o].[ShipTo_Street] AS [Street]
FROM [{{schema}}].[Orders] AS [o]
WHERE [o].[ShipTo_City] = @city";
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
SELECT [c].[CustomerId] AS [CustomerId],
       [c].[Name] + N' (' + COALESCE([c].[City], N'') + N')' AS [Label]
FROM [{{schema}}].[Customers] AS [c]";
        return connection.Query<dynamic>(sql).ToList();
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
    "Query classes are named <Query>Query (e.g. FindOrderBuyersQuery) because a C# class cannot contain a method with its own name; the method names are as in the input.",
    "The owned type Address is flattened into Order as ShipTo_Street and ShipTo_City, the actual columns. The navigation properties Buyer, Payer and ShipTo are replaced by the foreign key columns BuyerCustomerId (int?) and PayerCustomerId. The Address class is kept as a plain unmapped class.",
    "Customer.Label is computed in the source and is not a column. I kept it as a [NotMapped] property with a getter and setter to meet the entity-class rule. FindCustomerLabels computes it in SQL.",
    "EF Core translates Name + \" (\" + City + \")\" with a null City as an empty string, so the SQL uses COALESCE(City, N'') to give the same rows.",
    "Buyer is optional, so FindOrderBuyers uses a LEFT JOIN and BuyerName is NULL when there is no buyer. Payer is required, so FindOrdersPaidBy uses an INNER JOIN.",
    "Projection rows are returned as List<dynamic> with column aliases equal to the member names of the source projection (OrderId, BuyerName, Total, Street, CustomerId, Label).",
    "String parameters are passed as Dapper's default nvarchar; comparisons use the database's default collation, as EF does.",
    "The {{schema}} placeholder is written in the Table attributes and in every SQL text."
  ]
}
```
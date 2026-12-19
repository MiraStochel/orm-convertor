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

FILE: Address.cs | CSharpEntity
```csharp
namespace Shop;

public class Address
{
    public string? Street { get; set; }

    public string? City { get; set; }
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
            SELECT o.OrderId, b.Name AS BuyerName
            FROM [{{schema}}].[Orders] AS o
            LEFT JOIN [{{schema}}].[Customers] AS b ON b.CustomerId = o.BuyerCustomerId
            """;

        return connection.Query<dynamic>(sql).ToList();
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
            SELECT o.OrderId, o.Total
            FROM [{{schema}}].[Orders] AS o
            INNER JOIN [{{schema}}].[Customers] AS p ON p.CustomerId = o.PayerCustomerId
            WHERE p.Name = @name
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
            SELECT o.OrderId, o.ShipTo_Street AS Street
            FROM [{{schema}}].[Orders] AS o
            WHERE (o.ShipTo_City = @city OR (o.ShipTo_City IS NULL AND @city IS NULL))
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
            SELECT c.CustomerId, c.Name + N' (' + c.City + N')' AS Label
            FROM [{{schema}}].[Customers] AS c
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each query class is named <QueryName>Query because a C# class cannot have the same name as a method it contains; the method carries the query name as specified.",
    "Customer omits the computed Label property, which is not a column; Label is produced in SQL by FindCustomerLabels.",
    "Order holds the owned ShipTo address as flat columns ShipTo_Street and ShipTo_City, because Dapper does not map nested objects; Address is kept as a plain class for the owned shape.",
    "Label is computed as Name + N' (' + City + N')' in SQL, so it is NULL when City is NULL, assuming EF Core translates string concatenation to plain '+' without null coalescing on SQL Server.",
    "Buyer is optional, so FindOrderBuyers uses a LEFT JOIN and BuyerName is NULL when there is no buyer; Payer is required, so FindOrdersPaidBy uses an INNER JOIN.",
    "ShipTo is a required owned type stored in the Orders table, so FindOrdersShippedTo needs no join.",
    "Comparisons with a nullable parameter follow C# null semantics: the City comparison in FindOrdersShippedTo matches NULL to NULL. Name is NOT NULL, so its plain equality yields the same rows.",
    "A null name or city argument is passed to Dapper as a null parameter; the caller is assumed not to pass null for name, since the source's behaviour for that case is not specified.",
    "No ORDER BY is added, because the source LINQ queries add none.",
    "Projections return List<dynamic> from Dapper's Query<dynamic>; columns keep the projection member names (OrderId, BuyerName, Total, Street, CustomerId, Label).",
    "The Table attributes with the schema placeholder are documentation only; Dapper does not read them."
  ]
}
```
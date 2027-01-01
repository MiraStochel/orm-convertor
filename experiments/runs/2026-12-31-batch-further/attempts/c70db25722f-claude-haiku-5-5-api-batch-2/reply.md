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
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrderBuyersQuery
{
    public static List<dynamic> FindOrderBuyers(IDbConnection connection)
    {
        const string sql = @"
SELECT o.OrderId AS OrderId, b.Name AS BuyerName
FROM [{{schema}}].[Orders] AS o
LEFT JOIN [{{schema}}].[Customers] AS b ON b.CustomerId = o.BuyerCustomerId
ORDER BY o.OrderId;";

        return connection.Query(sql).ToList();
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
        const string sql = @"
SELECT o.OrderId AS OrderId, o.Total AS Total
FROM [{{schema}}].[Orders] AS o
INNER JOIN [{{schema}}].[Customers] AS p ON p.CustomerId = o.PayerCustomerId
WHERE p.Name = @name
ORDER BY o.OrderId;";

        return connection.Query(sql, new { name }).ToList();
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
    public static List<dynamic> FindOrdersShippedTo(IDbConnection connection, string? city)
    {
        const string sql = @"
SELECT o.OrderId AS OrderId, o.ShipTo_Street AS Street
FROM [{{schema}}].[Orders] AS o
WHERE (o.ShipTo_City = @city OR (o.ShipTo_City IS NULL AND @city IS NULL))
ORDER BY o.OrderId;";

        return connection.Query(sql, new { city }).ToList();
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
        const string sql = @"
SELECT c.CustomerId AS CustomerId, c.Name + N' (' + c.City + N')' AS Label
FROM [{{schema}}].[Customers] AS c
ORDER BY c.CustomerId;";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every query returns projections, so they return List<dynamic>; the entity classes Customer and Order are provided for the tables, with the columns of the tables as properties (Label is computed in C#, not a column, so it is not a property).",
    "The owned type Address is flattened into the Orders columns ShipTo_Street and ShipTo_City; Dapper does not map nested objects, so Order holds the flat columns and Address is kept as a plain class with no table of its own.",
    "The entity classes carry a Table attribute with Schema = {{schema}}; the SQL text also uses [{{schema}}] for every table.",
    "EF Core returns no defined row order, so each query has an ORDER BY on the key (OrderId or CustomerId) to make the order deterministic; the set of rows is unchanged.",
    "FindOrderBuyers: the optional Buyer navigation becomes a LEFT JOIN on BuyerCustomerId, so BuyerName is NULL for orders without a buyer.",
    "FindOrdersPaidBy: the required Payer navigation becomes an INNER JOIN on PayerCustomerId; name is compared with = (the Name column is NOT NULL, so a null name matches no row, as in EF Core).",
    "FindOrdersShippedTo: the owned ShipTo.City is the column ShipTo_City and ShipTo.Street is aliased as Street, the member name of the projection. The comparison is null-safe, matching C# equality for a null city.",
    "FindCustomerLabels: Label is translated to SQL string concatenation without COALESCE, so Label is NULL when City is NULL, which is the result EF Core produces in SQL on SQL Server (this differs from the C# property, which would give an empty string for a null City); the result follows the SQL query, which is what the comparison uses.",
    "The string parameters are sent by Dapper as NVARCHAR, matching the Unicode columns.",
    "The method class names carry the suffix Query (for example FindOrderBuyersQuery) because a member cannot have the name of its enclosing type.",
    "The parameter city is declared string? to accept a null value; name is declared string.",
    "The Dapper calls use the non-generic Query overload and ToList(), giving List<dynamic>; no transaction, timeout or type handler is set by the translation."
  ]
}
```
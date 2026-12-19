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
            ORDER BY o.OrderId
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
            ORDER BY o.OrderId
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
            WHERE o.ShipTo_City = @city OR (o.ShipTo_City IS NULL AND @city IS NULL)
            ORDER BY o.OrderId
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
            SELECT c.CustomerId,
                   c.Name + N' (' + COALESCE(c.City, N'') + N')' AS Label
            FROM [{{schema}}].[Customers] AS c
            ORDER BY c.CustomerId
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs has no translation: it is an EF DbContext with no Dapper counterpart, and the answer may contain no repository, configuration or connection code.",
    "Shop.cs is translated into Customer.cs and Order.cs. The Address owned type is flattened into the Order columns ShipTo_Street and ShipTo_City, as EF stores it; no Address class is emitted.",
    "The EF data annotations (Owned, MaxLength, Precision) are dropped because the EF package is not referenced; the lengths and precision are already fixed by the table definitions.",
    "Customer.Label is a computed get-only member of the source entity and is not a column, so it is not in the Customer entity (entity properties need a getter and a setter). Its value is computed in the SQL of FindCustomerLabels.",
    "Label is computed as Name + ' (' + COALESCE(City, '') + ')', matching C# string concatenation, where a null City contributes an empty string.",
    "FindCustomerLabels assumes EF evaluated the unmapped Label member on the client over the Name and City columns; the translation returns the same string values.",
    "FindOrderBuyers uses a LEFT JOIN to Customers on BuyerCustomerId, because Buyer is an optional navigation; the null-forgiving operator does not filter rows. BuyerName is null for orders without a buyer.",
    "FindOrdersPaidBy uses an INNER JOIN on PayerCustomerId, because Payer is a required navigation.",
    "FindOrdersShippedTo reads the owned columns directly from Orders without a join. The comparison with a possibly null city is null-aware (equal, or both null), matching the C# semantics of the source comparison.",
    "The projection member Street of FindOrdersShippedTo is the alias of ShipTo_Street; OrderId and Total keep their names.",
    "Each query returns List<dynamic> built with Dapper's dynamic Query<dynamic>, so the entity classes are not used by the query methods.",
    "The query class names are FindOrderBuyersQuery and so on, because a class cannot share its name with a member it contains; the method names are the query names.",
    "The source queries have no ORDER BY, so the translations add ORDER BY on the key (OrderId or CustomerId) to make the row order deterministic; the row set is unchanged.",
    "Parameter names in the SQL (@name, @city) match the parameter names of the methods, as Dapper requires.",
    "The source queries call ToList() and return void; the translations return the list instead, as the call contract requires.",
    "The SQL is T-SQL for SQL Server 2022, and every table is written with the schema placeholder {{schema}}."
  ]
}
```
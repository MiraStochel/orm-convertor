FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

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
            SELECT o.OrderId, c.Name AS BuyerName
            FROM [{{schema}}].[Orders] AS o
            LEFT JOIN [{{schema}}].[Customers] AS c ON c.CustomerId = o.BuyerCustomerId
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
            WHERE o.ShipTo_City = @city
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
            SELECT c.CustomerId, c.Name + N' (' + ISNULL(c.City, N'') + N')' AS Label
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
  "model": "Claude (Anthropic); exact model version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs is not translated: its DbContext and OnModelCreating configuration have no Dapper counterpart, and the task excludes configuration.",
    "Shop.cs is translated into one entity file with Customer, Address and Order. Label is computed, not a column, so it is not a property of Customer; its value is produced in SQL.",
    "The owned type Address is flattened into Order as ShipTo_Street and ShipTo_City, matching the table. The Address class is kept as a plain class; no query maps it.",
    "Label reproduces C# string concatenation: a null City contributes an empty string, so Label is Name + ' (' + City-or-empty + ')' using ISNULL.",
    "The source queries have no ordering. Each SQL text adds ORDER BY on the key (OrderId or CustomerId) so results are deterministic; this does not change the row set.",
    "FindOrderBuyers uses a LEFT JOIN because Orders.BuyerCustomerId is nullable, so orders without a buyer return NULL BuyerName, as EF's optional navigation does.",
    "FindOrdersPaidBy uses an INNER JOIN because Orders.PayerCustomerId is NOT NULL and the Payer navigation is required.",
    "FindOrdersShippedTo filters on ShipTo_City and renames ShipTo_Street to Street to match the projected member name.",
    "String equality uses the column collation of SQL Server, as EF's translation does; the name and city parameters are passed as strings from the caller.",
    "Each query class is named <QueryName>Query, because a member cannot share the name of its enclosing class in C#. The public static method carries the query name, as required.",
    "All queries return List<dynamic> because every source query returns a projection; Dapper's dynamic rows carry the projection member names as column names.",
    "The placeholder {{schema}} is written literally in every bracketed table name, as required by the rules.",
    "The connection is assumed open. No transaction, command timeout or buffering options are set, so Dapper's defaults apply."
  ]
}
```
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrderBuyersQuery
{
    public static List<dynamic> FindOrderBuyers(IDbConnection connection)
    {
        const string sql = """
            SELECT
                o.OrderId,
                b.Name AS BuyerName
            FROM [{{schema}}].[Orders] AS o
            LEFT JOIN [{{schema}}].[Customers] AS b
                ON b.CustomerId = o.BuyerCustomerId
            """;

        return connection.Query(sql, new { }).ToList();
    }
}
```

FILE: FindOrdersPaidBy.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersPaidByQuery
{
    public static List<dynamic> FindOrdersPaidBy(IDbConnection connection, string name)
    {
        const string sql = """
            SELECT
                o.OrderId,
                o.Total
            FROM [{{schema}}].[Orders] AS o
            INNER JOIN [{{schema}}].[Customers] AS p
                ON p.CustomerId = o.PayerCustomerId
            WHERE p.Name = @name
            """;

        return connection.Query(sql, new { name }).ToList();
    }
}
```

FILE: FindOrdersShippedTo.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersShippedToQuery
{
    public static List<dynamic> FindOrdersShippedTo(IDbConnection connection, string city)
    {
        const string sql = """
            SELECT
                o.OrderId,
                o.ShipTo_Street AS Street
            FROM [{{schema}}].[Orders] AS o
            WHERE o.ShipTo_City = @city
            """;

        return connection.Query(sql, new { city }).ToList();
    }
}
```

FILE: FindCustomerLabels.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    public static List<dynamic> FindCustomerLabels(IDbConnection connection)
    {
        const string sql = """
            SELECT
                c.CustomerId,
                c.Name + N' (' + COALESCE(c.City, N'') + N')' AS Label
            FROM [{{schema}}].[Customers] AS c
            """;

        return connection.Query(sql, new { }).ToList();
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
    "ShopContext.cs is not emitted because Dapper receives an already-open connection and the answer format permits only entity and query files; its default schema is applied explicitly in every SQL statement.",
    "Anonymous projections are returned as Dapper dynamic rows, with SQL aliases matching the source projection member names.",
    "Order is flattened to the Orders table columns required for Dapper's default direct mapping; the owned Address type remains as a plain class, and the computed Customer.Label property is evaluated in SQL rather than stored on the entity.",
    "The C# null-string concatenation behavior for Customer.Label is reproduced with COALESCE on City, so a null City contributes an empty string.",
    "Optional Buyer navigation is translated with a LEFT JOIN, while the required Payer navigation is translated with an INNER JOIN.",
    "No ORDER BY is added because the source queries specify no ordering."
  ]
}
```
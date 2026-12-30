FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }
    public string Name { get; set; }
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
        const string sql = @"
            SELECT o.OrderId AS OrderId, b.Name AS BuyerName
            FROM {{schema}}.Orders AS o
            LEFT JOIN {{schema}}.Customers AS b ON b.CustomerId = o.BuyerCustomerId";

        return connection.Query(sql).ToList();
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
        const string sql = @"
            SELECT o.OrderId AS OrderId, o.Total AS Total
            FROM {{schema}}.Orders AS o
            INNER JOIN {{schema}}.Customers AS p ON p.CustomerId = o.PayerCustomerId
            WHERE p.Name = @name";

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
        const string sql = @"
            SELECT o.OrderId AS OrderId, o.ShipTo_Street AS Street
            FROM {{schema}}.Orders AS o
            WHERE o.ShipTo_City = @city
               OR (o.ShipTo_City IS NULL AND @city IS NULL)";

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
        const string sql = @"
            SELECT c.CustomerId AS CustomerId,
                   CONCAT(c.Name, N' (', c.City, N')') AS Label
            FROM {{schema}}.Customers AS c";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "OpenAI ChatGPT (GPT-5.2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs has no Dapper counterpart and is omitted because the answer may contain only entity and query files; Dapper uses the supplied open connection.",
    "The Order entity uses scalar BuyerCustomerId, PayerCustomerId, ShipTo_Street, and ShipTo_City properties because Dapper's default type map cannot map navigation and owned-type properties directly; the owned Address class is retained with its original property names.",
    "The getter-only Customer.Label property is not mapped as a column and is reproduced in the customer-label query using SQL CONCAT, which treats NULL like C# string concatenation.",
    "EF Core's default C# null-equality semantics are reproduced for the nullable ShipTo_City comparison by also matching when both the column and the city parameter are NULL."
  ]
}
```
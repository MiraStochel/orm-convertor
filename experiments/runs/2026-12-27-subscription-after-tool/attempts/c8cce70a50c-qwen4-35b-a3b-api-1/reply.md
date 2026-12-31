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

    public Customer? Buyer { get; set; }

    public Customer Payer { get; set; } = null!;
}
```

FILE: FindOrderBuyers.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderBuyersQuery
{
    public static List<dynamic> FindOrderBuyers(IDbConnection connection)
    {
        const string sql = """
            SELECT o.OrderId AS OrderId,
                   c.Name AS BuyerName
            FROM {{schema}}.Orders AS o
            LEFT JOIN {{schema}}.Customers AS c
                ON o.BuyerCustomerId = c.CustomerId
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindOrdersPaidBy.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersPaidByQuery
{
    public static List<dynamic> FindOrdersPaidBy(IDbConnection connection, string name)
    {
        const string sql = """
            SELECT o.OrderId AS OrderId,
                   o.Total AS Total
            FROM {{schema}}.Orders AS o
            INNER JOIN {{schema}}.Customers AS c
                ON o.PayerCustomerId = c.CustomerId
            WHERE c.Name = @name
            """;

        return connection.Query<dynamic>(sql, new { name }).ToList();
    }
}
```

FILE: FindOrdersShippedTo.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersShippedToQuery
{
    public static List<dynamic> FindOrdersShippedTo(IDbConnection connection, string city)
    {
        const string sql = """
            SELECT o.OrderId AS OrderId,
                   o.ShipTo_Street AS Street
            FROM {{schema}}.Orders AS o
            WHERE o.ShipTo_City = @city
            """;

        return connection.Query<dynamic>(sql, new { city }).ToList();
    }
}
```

FILE: FindCustomerLabels.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    public static List<dynamic> FindCustomerLabels(IDbConnection connection)
    {
        const string sql = """
            SELECT c.CustomerId AS CustomerId,
                   CONCAT(c.Name, ' (', c.City, ')') AS Label
            FROM {{schema}}.Customers AS c
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Which foreign key each navigation runs over: the input states no explicit configuration, and the catalog holds two foreign keys from Orders to Customers; Order.Buyer is read over Orders.BuyerCustomerId (FK_Orders_Customers_BuyerCustomerId) and Order.Payer over Orders.PayerCustomerId (FK_Orders_Customers_PayerCustomerId), the property names EF Core's convention pairs with the navigations Buyer and Payer towards Customer.CustomerId. This decides FindOrderBuyers and FindOrdersPaidBy.",
    "FindOrderBuyers: the translation as it stood dropped the join and the projected BuyerName column and so returned the wrong rows; the source projects the optional navigation Customer? Buyer, so the SQL joins with LEFT JOIN and an order without a buyer comes back with BuyerName null, as the source query does.",
    "FindOrdersPaidBy: Order.Payer is a required navigation over the NOT NULL column PayerCustomerId, so the join is written INNER; a LEFT JOIN would return the same rows, because c.Name = @name excludes every order without a payer. The parameter is a string and the comparison runs under the database collation, as the source's does.",
    "FindOrdersShippedTo: the owned Address has no table of its own and lives in the columns ShipTo_City and ShipTo_Street of Orders, as the given DDL shows, so the query needs no join; the projected member is named Street, the last segment of o.ShipTo.Street. The parameter city is a string.",
    "FindCustomerLabels: the input holds no column for Customer.Label - it is a computed CLR member - so the value is built in the query. CONCAT is used instead of + because CONCAT_NULL_YIELDS_NULL is on and + would yield NULL for a null City, while the C# expression Name + \" (\" + City + \")\" yields \"Name ()\".",
    "The column aliases are the member names of the source projections (OrderId, BuyerName, Total, Street, CustomerId, Label), because a Dapper dynamic row takes its names from the column names; every query returns a projection and is therefore returned as List<dynamic>.",
    "No ORDER BY is written in any query, because no source query orders its rows; row order is left to the database.",
    "The query files keep the names of the input (FindOrderBuyers.query.cs, FindOrdersPaidBy.query.cs, FindOrdersShippedTo.query.cs, FindCustomerLabels.query.cs) and each method the name of its file; the translation's file FindOrderBuyersQuery.cs is renamed accordingly and its extra SqlQuery.sql artifact is not carried over, it having a role the form of the answer does not allow.",
    "The two entity files stand as the translation had them: Customer without the getter-only Label and Order without the owned ShipTo. No query written here maps these classes, so nothing needs the change; Address (an owned type with no table of its own) and ShopContext (configuration, not an entity) stay untranslated, and no table annotation is added because no query maps a class to a table.",
    "The placeholder {{schema}} is written before every table reference in every SQL text and is taken to be replaced with the real schema before the code is compiled."
  ]
}
```
FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
    public string? City { get; set; }
}

public class Product
{
    public int ProductId { get; set; }
    public string Name { get; set; } = null!;
    public decimal UnitPrice { get; set; }
}

public class Order
{
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public decimal Total { get; set; }
}

public class OrderLine
{
    public int LineId { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}
```

FILE: FindCustomersWithLargeOrdersQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomersWithLargeOrdersQuery
{
    public static List<Customer> FindCustomersWithLargeOrders(IDbConnection connection)
    {
        // DISTINCT: Hibernate returns each selected entity once, however many orders match.
        const string sql = @"
            SELECT DISTINCT c.CustomerId, c.Name, c.City
            FROM [{{schema}}].[Customers] AS c
            INNER JOIN [{{schema}}].[Orders] AS o ON o.CustomerId = c.CustomerId
            WHERE o.Total >= 1000";

        return connection.Query<Customer>(sql).ToList();
    }
}
```

FILE: FindProductsInBulkLinesQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindProductsInBulkLinesQuery
{
    public static List<Product> FindProductsInBulkLines(IDbConnection connection)
    {
        // DISTINCT: Hibernate returns each selected entity once, however many lines match.
        const string sql = @"
            SELECT DISTINCT p.ProductId, p.Name, p.UnitPrice
            FROM [{{schema}}].[OrderLines] AS l
            INNER JOIN [{{schema}}].[Products] AS p ON p.ProductId = l.ProductId
            WHERE l.Quantity >= 5";

        return connection.Query<Product>(sql).ToList();
    }
}
```

FILE: FindCustomersWithSmallOrdersQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomersWithSmallOrdersQuery
{
    public static List<Customer> FindCustomersWithSmallOrders(IDbConnection connection)
    {
        // DISTINCT: Hibernate returns each selected entity once, however many orders match.
        const string sql = @"
            SELECT DISTINCT c.CustomerId, c.Name, c.City
            FROM [{{schema}}].[Customers] AS c
            INNER JOIN [{{schema}}].[Orders] AS o ON o.CustomerId = c.CustomerId
            WHERE o.Total < 500";

        return connection.Query<Customer>(sql).ToList();
    }
}
```

FILE: FindCustomersBuyingChiselsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomersBuyingChiselsQuery
{
    public static List<Customer> FindCustomersBuyingChisels(IDbConnection connection)
    {
        // DISTINCT: Hibernate returns each selected entity once, however many lines match.
        const string sql = @"
            SELECT DISTINCT c.CustomerId, c.Name, c.City
            FROM [{{schema}}].[Customers] AS c
            INNER JOIN [{{schema}}].[Orders] AS o ON o.CustomerId = c.CustomerId
            INNER JOIN [{{schema}}].[OrderLines] AS l ON l.OrderId = o.OrderId
            INNER JOIN [{{schema}}].[Products] AS p ON p.ProductId = l.ProductId
            WHERE p.Name = N'Chisel'";

        return connection.Query<Customer>(sql).ToList();
    }
}
```

FILE: FindOrdersPlacedSinceQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersPlacedSinceQuery
{
    public static List<dynamic> FindOrdersPlacedSince(IDbConnection connection, DateTime since)
    {
        const string sql = @"
            SELECT o.OrderId AS orderId, o.Total AS total
            FROM [{{schema}}].[Orders] AS o
            WHERE o.PlacedAt >= @since";

        // Dapper sends a DateTime as datetime by default, which rounds to 1/300 s; the column is datetime2(7).
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query(sql, parameters).ToList();
    }
}
```

FILE: FindOrdersPlacedAtQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersPlacedAtQuery
{
    public static List<dynamic> FindOrdersPlacedAt(IDbConnection connection, DateTime placedAt)
    {
        const string sql = @"
            SELECT o.OrderId AS orderId, c.Name AS customerName
            FROM [{{schema}}].[Orders] AS o
            INNER JOIN [{{schema}}].[Customers] AS c ON c.CustomerId = o.CustomerId
            WHERE o.PlacedAt = @placedAt";

        // Dapper sends a DateTime as datetime by default, which rounds to 1/300 s; the column is datetime2(7).
        var parameters = new DynamicParameters();
        parameters.Add("placedAt", placedAt, DbType.DateTime2);

        return connection.Query(sql, parameters).ToList();
    }
}
```

FILE: FindOrderCountsPerCustomerQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrderCountsPerCustomerQuery
{
    public static List<dynamic> FindOrderCountsPerCustomer(IDbConnection connection)
    {
        // COUNT_BIG yields a 64-bit value, as HQL's count does (Long).
        const string sql = @"
            SELECT c.CustomerId AS customerId, COUNT_BIG(o.OrderId) AS orderCount
            FROM [{{schema}}].[Customers] AS c
            LEFT JOIN [{{schema}}].[Orders] AS o ON o.CustomerId = c.CustomerId
            GROUP BY c.CustomerId";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface (Claude Agent SDK / Claude Code) supplied the user's email address; it was not used in the translation.",
    "The interface supplied environment details (working directory, platform, shell, operating system version, current date) and general system instructions; only the model name was used, for this report."
  ],
  "assumptions": [
    "Hibernate ORM 7 removes duplicate entity instances in memory when a query selects a single entity and its joins can multiply rows, even without 'distinct' or a fetch join. The four entity queries therefore use SELECT DISTINCT; the selected columns include the primary key, so this removes only repeated entities. This rests on recall of Hibernate's behaviour and was not verified by running it.",
    "Entity properties are named after the columns (CustomerId, not customerId), as the section on entity classes asks; the aliases of projections keep the exact spelling of the source.",
    "The associations customer, order and product are represented by their foreign key columns (CustomerId, OrderId, ProductId). The collections orders and lines and the referenced objects are omitted, because they read no column of their own table and no query fetches them.",
    "The DateTime parameters are passed explicitly as DbType.DateTime2, because Dapper's default of datetime would round them and change comparisons with the DATETIME2(7) column.",
    "count(o) is translated to COUNT_BIG(o.OrderId), so that orderCount is a 64-bit integer like the Long that Hibernate returns, and is 0 for customers without orders.",
    "Each query class and file carries the suffix Query, as in the worked example, because a C# class cannot contain a method with its own name; the method keeps the name of the source query.",
    "No source query has an order by clause, so the order of the rows is taken to be insignificant.",
    "The code was neither compiled nor run."
  ]
}
```
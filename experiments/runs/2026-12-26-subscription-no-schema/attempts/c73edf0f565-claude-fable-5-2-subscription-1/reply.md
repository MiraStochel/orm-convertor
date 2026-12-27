FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? City { get; set; }
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace Shop;

public class Product
{
    public int ProductId { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class Order
{
    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public DateTime PlacedAt { get; set; }

    public decimal Total { get; set; }
}
```

FILE: OrderLine.cs | CSharpEntity
```csharp
namespace Shop;

public class OrderLine
{
    public int LineId { get; set; }

    public int OrderId { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }
}
```

FILE: FindCustomersWithLargeOrders.cs | CSharpQuery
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
        const string sql = """
            SELECT c.[CustomerId], c.[Name], c.[City]
            FROM {{schema}}.[Customers] AS c
            INNER JOIN {{schema}}.[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
            WHERE o.[Total] >= 1000
            """;

        return connection.Query<Customer>(sql).ToList();
    }
}
```

FILE: FindProductsInBulkLines.cs | CSharpQuery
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
        const string sql = """
            SELECT p.[ProductId], p.[Name], p.[UnitPrice]
            FROM {{schema}}.[OrderLines] AS l
            INNER JOIN {{schema}}.[Products] AS p ON p.[ProductId] = l.[ProductId]
            WHERE l.[Quantity] >= 5
            """;

        return connection.Query<Product>(sql).ToList();
    }
}
```

FILE: FindCustomersWithSmallOrders.cs | CSharpQuery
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
        const string sql = """
            SELECT c.[CustomerId], c.[Name], c.[City]
            FROM {{schema}}.[Customers] AS c
            INNER JOIN {{schema}}.[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
            WHERE o.[Total] < 500
            """;

        return connection.Query<Customer>(sql).ToList();
    }
}
```

FILE: FindCustomersBuyingChisels.cs | CSharpQuery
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
        const string sql = """
            SELECT c.[CustomerId], c.[Name], c.[City]
            FROM {{schema}}.[Customers] AS c
            CROSS JOIN {{schema}}.[OrderLines] AS l
            INNER JOIN {{schema}}.[Orders] AS o ON o.[OrderId] = l.[OrderId]
            INNER JOIN {{schema}}.[Products] AS p ON p.[ProductId] = l.[ProductId]
            WHERE o.[CustomerId] = c.[CustomerId]
              AND p.[Name] = 'Chisel'
            """;

        return connection.Query<Customer>(sql).ToList();
    }
}
```

FILE: FindOrdersPlacedSince.cs | CSharpQuery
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
        const string sql = """
            SELECT o.[OrderId] AS [orderId], o.[Total] AS [total]
            FROM {{schema}}.[Orders] AS o
            WHERE o.[PlacedAt] >= @since
            """;

        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query(sql, parameters).ToList();
    }
}
```

FILE: FindOrdersPlacedAt.cs | CSharpQuery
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
        const string sql = """
            SELECT o.[OrderId] AS [orderId], c.[Name] AS [customerName]
            FROM {{schema}}.[Orders] AS o
            INNER JOIN {{schema}}.[Customers] AS c ON c.[CustomerId] = o.[CustomerId]
            WHERE o.[PlacedAt] = @placedAt
            """;

        var parameters = new DynamicParameters();
        parameters.Add("placedAt", placedAt, DbType.DateTime2);

        return connection.Query(sql, parameters).ToList();
    }
}
```

FILE: FindOrderCountsPerCustomer.cs | CSharpQuery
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
        const string sql = """
            SELECT c.[CustomerId] AS [customerId], COUNT_BIG(o.[OrderId]) AS [orderCount]
            FROM {{schema}}.[Customers] AS c
            LEFT JOIN {{schema}}.[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
            GROUP BY c.[CustomerId]
            """;

        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface containing the user's email address - ignored, not used in the translation.",
    "Environment information supplied by the interface (primary working directory, platform, shell, OS version, current date, model name, tool and file-handling notes) - ignored except for the model name reported above.",
    "A system instruction stating that I am a Claude agent built on Anthropic's Claude Agent SDK - not used in the translation."
  ],
  "assumptions": [
    "A C# member cannot carry the name of its enclosing type, so each query class is named <QueryName>Query and its single public static method carries the query name itself (e.g. FindOrdersPlacedSinceQuery.FindOrdersPlacedSince); the file is named <QueryName>.cs.",
    "Entity classes carry one property per mapped column, named after the column; associations are represented by their foreign key columns (Order.CustomerId, OrderLine.OrderId, OrderLine.ProductId) and the collection navigations (Customer.orders, Order.lines) are dropped, because Dapper does not load them.",
    "Column types are assumed to follow the mapping: int keys and Quantity, (n)varchar Name and City with City nullable, decimal(18,2) UnitPrice and Total, datetime2(7) PlacedAt.",
    "Hibernate 7 does not deduplicate entity results of a non-fetch join, so the entity queries return one row per joined row and no DISTINCT is added.",
    "The implicit path joins (l.order.customer, l.product.name, o.customer.name) are translated as inner joins, as Hibernate renders them.",
    "The DateTime parameters since and placedAt are bound through DynamicParameters as DbType.DateTime2 instead of an anonymous object: Dapper's default for DateTime is DbType.DateTime, which would round the value to about 1/300 s and compare wrongly against the datetime2(7) column, whereas Hibernate binds LocalDateTime as datetime2.",
    "count(o) is translated as COUNT_BIG(o.OrderId), as the Hibernate SQL Server dialect renders count, so that orderCount comes back as a 64-bit integer (long), matching the Java Long.",
    "Projection queries return Dapper dynamic rows whose member names are the source aliases in their exact case (orderId, total, customerName, customerId, orderCount), enforced by bracketed column aliases in the SQL.",
    "The {{schema}} placeholder is written unquoted (as Hibernate would emit it), assuming the real schema name is a regular identifier; the SQL sits in non-interpolated raw string literals so the braces are literal text.",
    "No ORDER BY is added, since the source queries have none; row order is unspecified in both versions.",
    "No command timeout is set in the code; the timeout is left to the caller's environment.",
    "The string literal 'Chisel' is compared under the column's collation exactly as in the Hibernate-generated SQL (case-insensitive under SQL_Latin1_General_CP1_CI_AS)."
  ]
}
```
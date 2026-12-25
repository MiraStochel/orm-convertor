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
    private const string Sql = """
        SELECT c.[CustomerId], c.[Name], c.[City]
        FROM [{{schema}}].[Customers] AS c
        INNER JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
        WHERE o.[Total] >= 1000
        """;

    public static List<Customer> FindCustomersWithLargeOrders(IDbConnection connection)
    {
        // Hibernate returns each selected entity instance once for this query shape:
        // repeated rows of the same customer are filtered, the first occurrence is kept.
        return connection.Query<Customer>(Sql)
            .DistinctBy(c => c.CustomerId)
            .ToList();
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
    private const string Sql = """
        SELECT p.[ProductId], p.[Name], p.[UnitPrice]
        FROM [{{schema}}].[OrderLines] AS l
        INNER JOIN [{{schema}}].[Products] AS p ON p.[ProductId] = l.[ProductId]
        WHERE l.[Quantity] >= 5
        """;

    public static List<Product> FindProductsInBulkLines(IDbConnection connection)
    {
        // Hibernate returns each selected entity instance once for this query shape:
        // repeated rows of the same product are filtered, the first occurrence is kept.
        return connection.Query<Product>(Sql)
            .DistinctBy(p => p.ProductId)
            .ToList();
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
    private const string Sql = """
        SELECT c.[CustomerId], c.[Name], c.[City]
        FROM [{{schema}}].[Customers] AS c
        INNER JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
        WHERE o.[Total] < 500
        """;

    public static List<Customer> FindCustomersWithSmallOrders(IDbConnection connection)
    {
        // Hibernate returns each selected entity instance once for this query shape:
        // repeated rows of the same customer are filtered, the first occurrence is kept.
        return connection.Query<Customer>(Sql)
            .DistinctBy(c => c.CustomerId)
            .ToList();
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
    private const string Sql = """
        SELECT c.[CustomerId], c.[Name], c.[City]
        FROM [{{schema}}].[Customers] AS c
        CROSS JOIN [{{schema}}].[OrderLines] AS l
        INNER JOIN [{{schema}}].[Orders] AS o ON o.[OrderId] = l.[OrderId]
        INNER JOIN [{{schema}}].[Products] AS p ON p.[ProductId] = l.[ProductId]
        WHERE o.[CustomerId] = c.[CustomerId]
          AND p.[Name] = N'Chisel'
        """;

    public static List<Customer> FindCustomersBuyingChisels(IDbConnection connection)
    {
        // Hibernate returns each selected entity instance once for this query shape:
        // repeated rows of the same customer are filtered, the first occurrence is kept.
        return connection.Query<Customer>(Sql)
            .DistinctBy(c => c.CustomerId)
            .ToList();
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
    private const string Sql = """
        SELECT o.[OrderId] AS [orderId], o.[Total] AS [total]
        FROM [{{schema}}].[Orders] AS o
        WHERE o.[PlacedAt] >= @since
        """;

    public static List<dynamic> FindOrdersPlacedSince(IDbConnection connection, DateTime since)
    {
        // The parameter is sent as datetime2 so that it keeps its full 100 ns precision,
        // as the source does; a datetime parameter would be rounded to 1/300 s.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query(Sql, parameters).ToList();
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
    private const string Sql = """
        SELECT o.[OrderId] AS [orderId], c.[Name] AS [customerName]
        FROM [{{schema}}].[Orders] AS o
        INNER JOIN [{{schema}}].[Customers] AS c ON c.[CustomerId] = o.[CustomerId]
        WHERE o.[PlacedAt] = @placedAt
        """;

    public static List<dynamic> FindOrdersPlacedAt(IDbConnection connection, DateTime placedAt)
    {
        // The parameter is sent as datetime2 so that it keeps its full 100 ns precision,
        // as the source does; a datetime parameter would be rounded to 1/300 s.
        var parameters = new DynamicParameters();
        parameters.Add("placedAt", placedAt, DbType.DateTime2);

        return connection.Query(Sql, parameters).ToList();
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
    private const string Sql = """
        SELECT c.[CustomerId] AS [customerId], COUNT_BIG(o.[OrderId]) AS [orderCount]
        FROM [{{schema}}].[Customers] AS c
        LEFT JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
        GROUP BY c.[CustomerId]
        """;

    public static List<dynamic> FindOrderCountsPerCustomer(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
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
    "A system reminder attached by the interface carrying the user's e-mail address: ignored, not used in the translation and not repeated here.",
    "An environment block supplied by the interface (working directory, platform, shell, OS version, current date, model name): ignored for the translation; only the model name was taken from it for this report."
  ],
  "assumptions": [
    "Entity properties are named after the columns in PascalCase (CustomerId, Name, City, ...) instead of the Java field names (customerId, name, city, ...), because the task says the entity properties are named and typed after the columns they read; Dapper matches them to the columns case-insensitively.",
    "The navigation members of the source (Customer.orders, Order.customer, Order.lines, OrderLine.order, OrderLine.product) are not translated as object references or collections; the foreign key columns are mapped as scalar properties instead (Order.CustomerId, OrderLine.OrderId, OrderLine.ProductId), since Dapper entities carry only the columns they read.",
    "Each query file holds a static class named <QueryName>Query with one static method named <QueryName>: a C# member cannot bear the name of its enclosing type, so the class carries the suffix and the method keeps the name of the query.",
    "The four queries that select an entity (FindCustomersWithLargeOrders, FindProductsInBulkLines, FindCustomersWithSmallOrders, FindCustomersBuyingChisels) are assumed to return each entity once in Hibernate ORM 7.4.5: from recollection of its result-list code, when the single selected item is an entity and the query has a collection join, an entity join, more than one root, or selects something other than its single root, repeated instances of the same entity are filtered from the result list. The translation therefore runs the same join in SQL and removes repeated rows by primary key in memory, keeping the first occurrence, as Hibernate does. If the source did return one row per joined row, the DistinctBy call would have to be removed.",
    "The projection queries return List<dynamic> (Dapper rows) whose members carry exactly the aliases of the source select list: orderId, total, customerName, customerId, orderCount.",
    "count(o) is translated as COUNT_BIG(o.[OrderId]), so orderCount is a 64-bit integer (long), matching the Long that Hibernate returns and the count_big that its SQL Server dialect is assumed to render; customerId and orderId are int, total is decimal.",
    "The DateTime parameters since and placedAt are passed through DynamicParameters with DbType.DateTime2 instead of an anonymous object: Dapper/SqlClient would otherwise send them as datetime (rounded to 1/300 s), which changes the result of the comparison with the datetime2(7) column; the source binds LocalDateTime as datetime2 with full precision.",
    "The implicit joins of the source paths (o.customer.name, l.order.customer, l.product.name) are translated as inner joins, as Hibernate does for implicit path joins; the two-root query is written as a cross join restricted in the WHERE clause.",
    "The literal 'Chisel' is written as N'Chisel'; compared with the NVARCHAR column under the given collation this returns the same rows as the source literal.",
    "No query has an ORDER BY in the source, so no ordering is added; the order of the rows is whatever the server returns, and it is assumed that the caller compares the rows without regard to order.",
    "No command timeout, transaction, type handler or global Dapper setting is set by the translated code; the methods use the given connection as it is.",
    "No tool was used and no web search was made, by me or by the interface, as far as I can tell."
  ]
}
```
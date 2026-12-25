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
        const string sql = @"
SELECT c.[CustomerId], c.[Name], c.[City]
FROM [{{schema}}].[Customers] AS c
INNER JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
WHERE o.[Total] >= 1000";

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
        const string sql = @"
SELECT p.[ProductId], p.[Name], p.[UnitPrice]
FROM [{{schema}}].[OrderLines] AS l
INNER JOIN [{{schema}}].[Products] AS p ON p.[ProductId] = l.[ProductId]
WHERE l.[Quantity] >= 5";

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
        const string sql = @"
SELECT c.[CustomerId], c.[Name], c.[City]
FROM [{{schema}}].[Customers] AS c
INNER JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
WHERE o.[Total] < 500";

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
        const string sql = @"
SELECT c.[CustomerId], c.[Name], c.[City]
FROM [{{schema}}].[Customers] AS c
CROSS JOIN [{{schema}}].[OrderLines] AS l
INNER JOIN [{{schema}}].[Orders] AS o ON o.[OrderId] = l.[OrderId]
INNER JOIN [{{schema}}].[Products] AS p ON p.[ProductId] = l.[ProductId]
WHERE o.[CustomerId] = c.[CustomerId]
  AND p.[Name] = N'Chisel'";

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
        const string sql = @"
SELECT o.[OrderId] AS [orderId], o.[Total] AS [total]
FROM [{{schema}}].[Orders] AS o
WHERE o.[PlacedAt] >= @since";

        // Bind as datetime2 so the full 100 ns precision of the value reaches the server
        // (an untyped DateTime parameter would be sent as datetime and rounded to 1/300 s).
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
        const string sql = @"
SELECT o.[OrderId] AS [orderId], c.[Name] AS [customerName]
FROM [{{schema}}].[Orders] AS o
INNER JOIN [{{schema}}].[Customers] AS c ON c.[CustomerId] = o.[CustomerId]
WHERE o.[PlacedAt] = @placedAt";

        // Bind as datetime2 so the full 100 ns precision of the value reaches the server
        // (an untyped DateTime parameter would be sent as datetime and rounded to 1/300 s).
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
        const string sql = @"
SELECT c.[CustomerId] AS [customerId], COUNT_BIG(o.[OrderId]) AS [orderCount]
FROM [{{schema}}].[Customers] AS c
LEFT JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
GROUP BY c.[CustomerId]";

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
    "A system prompt from the interface describing the local environment (working directory, platform, shell, OS version, current date, model name). Only the model name was used, for the \"model\" field of this report; the rest was ignored.",
    "An automatically attached context entry holding the user's e-mail address. It was ignored and is not reproduced here."
  ],
  "assumptions": [
    "A C# member cannot carry the name of its enclosing type, so each static class is named <QueryName>Query and its single method carries the query name itself (e.g. class FindOrdersPlacedSinceQuery, method FindOrdersPlacedSince); each file is named <QueryName>.cs.",
    "Entity properties are named after the columns in PascalCase (CustomerId, Name, City, ...) as Dapper matches them by column name; the Java field names differ only in the case of the first letter.",
    "The associations (Customer.orders, Order.customer, Order.lines, OrderLine.order, OrderLine.product) are not translated as navigation properties; the many-to-one sides are represented by their foreign-key columns (Order.CustomerId, OrderLine.OrderId, OrderLine.ProductId), since Dapper entities are typed after the columns they read.",
    "Hibernate 7 does not de-duplicate entity results of a plain (non-fetch) join, so the entity queries return one row per joined row and no DISTINCT is added.",
    "Implicit path joins (l.order.customer, l.product.name, o.customer.name) are translated as inner joins, as Hibernate renders them.",
    "The DateTime parameters since and placedAt are bound explicitly as DbType.DateTime2 through DynamicParameters instead of an anonymous object. Dapper 2.1 leaves the type of a DateTime parameter to the provider, and SqlClient would send it as datetime (rounded to 1/300 s), which would change the result of the comparison with the DATETIME2(7) column; Hibernate binds LocalDateTime with full precision.",
    "count(o) is translated as COUNT_BIG(o.[OrderId]) so that orderCount is a 64-bit integer (long), matching the Long that Hibernate returns.",
    "Projection queries return List<dynamic> whose members carry the aliases of the source select list in their exact spelling (orderId, total, customerName, customerId, orderCount).",
    "No ORDER BY is added because the source queries have none; the order of the rows is undefined in both the source and the translation.",
    "The literal 'Chisel' is written as N'Chisel'; compared with the NVARCHAR column under the given collation this yields the same rows as the varchar literal Hibernate renders.",
    "No command timeout is set in the code; the caller's environment governs it."
  ]
}
```
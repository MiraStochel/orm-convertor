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
            FROM [{{schema}}].[Customers] AS c
            INNER JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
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
            FROM [{{schema}}].[OrderLines] AS l
            INNER JOIN [{{schema}}].[Products] AS p ON p.[ProductId] = l.[ProductId]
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
            FROM [{{schema}}].[Customers] AS c
            INNER JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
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
            FROM [{{schema}}].[Customers] AS c
            INNER JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
            INNER JOIN [{{schema}}].[OrderLines] AS l ON l.[OrderId] = o.[OrderId]
            INNER JOIN [{{schema}}].[Products] AS p ON p.[ProductId] = l.[ProductId]
            WHERE p.[Name] = N'Chisel'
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
            FROM [{{schema}}].[Orders] AS o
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
            FROM [{{schema}}].[Orders] AS o
            INNER JOIN [{{schema}}].[Customers] AS c ON c.[CustomerId] = o.[CustomerId]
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
            FROM [{{schema}}].[Customers] AS c
            LEFT JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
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
    "The interface automatically attached a context entry with the user's e-mail address; it was ignored and not used in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); it was ignored except for the model name reported here."
  ],
  "assumptions": [
    "Entity properties are named in PascalCase after the columns (CustomerId, Name, City, ...) rather than after the camelCase Java fields; Dapper matches column names to properties case-insensitively.",
    "Navigation members (Customer.orders, Order.customer, Order.lines, OrderLine.order, OrderLine.product) are not translated into properties; the foreign key columns are exposed as scalar properties (Order.CustomerId, OrderLine.OrderId, OrderLine.ProductId) instead.",
    "Each query method carries the name of its source query file; because a C# member cannot have the name of its enclosing type, the static class is named after the query with the suffix 'Query' (e.g. class FindOrdersPlacedSinceQuery, method FindOrdersPlacedSince).",
    "Queries that select an entity through a join keep duplicates (one row per matching joined row), as Hibernate 7 does for a non-fetch join without DISTINCT.",
    "The DateTime parameters since and placedAt are sent explicitly as DbType.DateTime2, because by default they would be sent as the legacy datetime type (1/300 s precision), which would change the result of the comparison with the DATETIME2(7) column; Hibernate binds LocalDateTime as datetime2.",
    "count(o) is translated to COUNT_BIG(o.OrderId), so orderCount is a 64-bit integer (System.Int64), matching the java.lang.Long that Hibernate returns for count.",
    "The members of projection rows carry the aliases of the source select list in their original spelling (orderId, total, customerName, customerId, orderCount).",
    "No ORDER BY is added, because the source queries have none; the order of the rows is unspecified in the source and in the translation.",
    "The implicit path joins o.customer.name, l.order.customer and l.product.name are translated to inner joins, as Hibernate does for these non-optional many-to-one associations.",
    "The literal 'Chisel' is written as the Unicode literal N'Chisel'; under the collation SQL_Latin1_General_CP1_CI_AS the comparison with the NVARCHAR column gives the same result as the literal Hibernate emits.",
    "The placeholder {{schema}} is written inside ordinary (non-interpolated) raw string literals and wrapped in square brackets, so it is replaced textually before compilation.",
    "No command timeout, transaction or Dapper setting is set by the translated code; the caller's environment is used as it is."
  ]
}
```
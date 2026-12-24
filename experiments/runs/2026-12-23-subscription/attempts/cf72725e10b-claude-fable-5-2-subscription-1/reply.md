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
            SELECT c.[CustomerId] AS [CustomerId], c.[Name] AS [Name], c.[City] AS [City]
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
            SELECT p.[ProductId] AS [ProductId], p.[Name] AS [Name], p.[UnitPrice] AS [UnitPrice]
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
            SELECT c.[CustomerId] AS [CustomerId], c.[Name] AS [Name], c.[City] AS [City]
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
            SELECT c.[CustomerId] AS [CustomerId], c.[Name] AS [Name], c.[City] AS [City]
            FROM [{{schema}}].[Customers] AS c
            CROSS JOIN [{{schema}}].[OrderLines] AS l
            INNER JOIN [{{schema}}].[Orders] AS o ON o.[OrderId] = l.[OrderId]
            INNER JOIN [{{schema}}].[Products] AS p ON p.[ProductId] = l.[ProductId]
            WHERE o.[CustomerId] = c.[CustomerId]
              AND p.[Name] = N'Chisel'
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

        // Dapper binds a DateTime as DbType.DateTime (SQL type datetime, rounded to 1/300 s).
        // The column is datetime2(7), so the parameter is bound as datetime2 to keep full precision.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<dynamic>(sql, parameters).ToList();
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

        // Dapper binds a DateTime as DbType.DateTime (SQL type datetime, rounded to 1/300 s).
        // The column is datetime2(7), so the parameter is bound as datetime2 to keep full precision.
        var parameters = new DynamicParameters();
        parameters.Add("placedAt", placedAt, DbType.DateTime2);

        return connection.Query<dynamic>(sql, parameters).ToList();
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

        return connection.Query<dynamic>(sql).ToList();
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
    "System prompt of the interface describing the environment (working directory, platform, shell, OS version, current date, model identity); only the model identity was used, for this report.",
    "An automatically attached system reminder containing the user's account email address; ignored and not used in the translation."
  ],
  "assumptions": [
    "Entity properties are named in PascalCase after the columns they read (CustomerId, Name, City, ...) rather than after the camelCase Java fields; Dapper matches column names to properties case-insensitively.",
    "Entity classes carry only column-backed properties: the associations (Customer.orders, Order.customer, Order.lines, OrderLine.order, OrderLine.product) are represented by the foreign-key properties CustomerId, OrderId and ProductId, and collection navigations are omitted.",
    "A C# member cannot have the name of its enclosing type, so each query class is named <QueryName>Query and its single public static method carries the query name (e.g. FindOrdersPlacedSinceQuery.FindOrdersPlacedSince); the file is named <QueryName>.cs.",
    "Hibernate 7 does not de-duplicate entity results of a plain (non-fetch) join, so the entity queries return one row per joined row, duplicates included; no DISTINCT is added.",
    "No ORDER BY is added because the source queries have none; row order is unspecified in both versions.",
    "Implicit path joins (l.order, l.product, o.customer) are translated to INNER JOINs, as Hibernate does for these non-optional associations; the HQL cross join 'from Customer c, OrderLine l' is a CROSS JOIN restricted in the WHERE clause.",
    "The DateTime parameters since and placedAt are bound explicitly as DbType.DateTime2 through DynamicParameters, because Dapper's default DbType.DateTime would round the value to datetime precision and change the result of comparisons against the datetime2(7) column; SqlClient sends a datetime2 parameter with unspecified scale as datetime2(7).",
    "count(o) is translated to COUNT_BIG(o.[OrderId]) so that orderCount is a 64-bit integer (long), matching the Long that Hibernate returns for count; customers without orders yield 0.",
    "Projection queries return Dapper's dynamic rows whose member names are the exact aliases of the source select list (orderId, total, customerName, customerId, orderCount).",
    "The string literal 'Chisel' is written as N'Chisel'; compared with the NVARCHAR column under the database collation this gives the same result as Hibernate's literal.",
    "No command timeout, transaction or Dapper setting is set by the translated code; those are left to the caller's environment.",
    "The {{schema}} placeholder is written inside non-interpolated raw string literals and bracket-quoted as [{{schema}}], assuming the real schema name contains no characters that would break a bracketed identifier or the string literal."
  ]
}
```
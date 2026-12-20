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
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersWithLargeOrdersQuery
{
    public static List<Customer> FindCustomersWithLargeOrders(IDbConnection connection)
    {
        const string sql = @"
SELECT c.[CustomerId], c.[Name], c.[City]
FROM [{{schema}}].[Customers] c
INNER JOIN [{{schema}}].[Orders] o ON o.[CustomerId] = c.[CustomerId]
WHERE o.[Total] >= 1000";

        return connection.Query<Customer>(sql).AsList();
    }
}
```

FILE: FindProductsInBulkLines.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsInBulkLinesQuery
{
    public static List<Product> FindProductsInBulkLines(IDbConnection connection)
    {
        const string sql = @"
SELECT p.[ProductId], p.[Name], p.[UnitPrice]
FROM [{{schema}}].[OrderLines] l
INNER JOIN [{{schema}}].[Products] p ON p.[ProductId] = l.[ProductId]
WHERE l.[Quantity] >= 5";

        return connection.Query<Product>(sql).AsList();
    }
}
```

FILE: FindCustomersWithSmallOrders.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersWithSmallOrdersQuery
{
    public static List<Customer> FindCustomersWithSmallOrders(IDbConnection connection)
    {
        const string sql = @"
SELECT c.[CustomerId], c.[Name], c.[City]
FROM [{{schema}}].[Customers] c
INNER JOIN [{{schema}}].[Orders] o ON o.[CustomerId] = c.[CustomerId]
WHERE o.[Total] < 500";

        return connection.Query<Customer>(sql).AsList();
    }
}
```

FILE: FindCustomersBuyingChisels.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersBuyingChiselsQuery
{
    public static List<Customer> FindCustomersBuyingChisels(IDbConnection connection)
    {
        const string sql = @"
SELECT c.[CustomerId], c.[Name], c.[City]
FROM [{{schema}}].[Customers] c
CROSS JOIN [{{schema}}].[OrderLines] l
INNER JOIN [{{schema}}].[Orders] o ON o.[OrderId] = l.[OrderId]
INNER JOIN [{{schema}}].[Products] p ON p.[ProductId] = l.[ProductId]
WHERE o.[CustomerId] = c.[CustomerId]
  AND p.[Name] = N'Chisel'";

        return connection.Query<Customer>(sql).AsList();
    }
}
```

FILE: FindOrdersPlacedSince.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersPlacedSinceQuery
{
    public static List<dynamic> FindOrdersPlacedSince(IDbConnection connection, DateTime since)
    {
        const string sql = @"
SELECT o.[OrderId] AS [orderId], o.[Total] AS [total]
FROM [{{schema}}].[Orders] o
WHERE o.[PlacedAt] >= @since";

        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<dynamic>(sql, parameters).AsList();
    }
}
```

FILE: FindOrdersPlacedAt.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersPlacedAtQuery
{
    public static List<dynamic> FindOrdersPlacedAt(IDbConnection connection, DateTime placedAt)
    {
        const string sql = @"
SELECT o.[OrderId] AS [orderId], c.[Name] AS [customerName]
FROM [{{schema}}].[Orders] o
INNER JOIN [{{schema}}].[Customers] c ON c.[CustomerId] = o.[CustomerId]
WHERE o.[PlacedAt] = @placedAt";

        var parameters = new DynamicParameters();
        parameters.Add("placedAt", placedAt, DbType.DateTime2);

        return connection.Query<dynamic>(sql, parameters).AsList();
    }
}
```

FILE: FindOrderCountsPerCustomer.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderCountsPerCustomerQuery
{
    public static List<dynamic> FindOrderCountsPerCustomer(IDbConnection connection)
    {
        const string sql = @"
SELECT c.[CustomerId] AS [customerId], COUNT_BIG(o.[OrderId]) AS [orderCount]
FROM [{{schema}}].[Customers] c
LEFT JOIN [{{schema}}].[Orders] o ON o.[CustomerId] = c.[CustomerId]
GROUP BY c.[CustomerId]";

        return connection.Query<dynamic>(sql).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied, outside the task message, a system reminder containing the user's account email address (not reproduced here, treated as private) and a description of the runtime environment (working directory, platform, shell, OS version, date). Both were ignored for the translation."
  ],
  "assumptions": [
    "Navigation collections and many-to-one references (Customer.orders, Order.customer, Order.lines, OrderLine.order, OrderLine.product) are not mapped as object properties; the many-to-one references are represented by their foreign-key columns (Order.CustomerId, OrderLine.OrderId, OrderLine.ProductId), because the entity classes are named and typed after the columns they read.",
    "Java Integer ids are mapped to non-nullable int since the columns are NOT NULL; BigDecimal maps to decimal, LocalDateTime to DateTime, the nullable City to string?.",
    "Property names are PascalCase versions of the Java field names, which equal the column names, so Dapper maps them directly.",
    "Each query's static class is named <QueryName>Query because a C# member cannot share the name of its enclosing type; the method carries the query name.",
    "Hibernate 7 does not de-duplicate root entities for plain (non-fetch) joins, so the entity queries keep one row per joined row (no DISTINCT), matching the source row count.",
    "Implicit path joins in HQL (l.order.customer, l.product.name, o.customer.name) are rendered as inner joins, as Hibernate does; the theta-style 'from Customer c, OrderLine l' is rendered as a CROSS JOIN filtered in WHERE.",
    "count(o) is translated as COUNT_BIG(o.OrderId) so the value is a 64-bit integer like Hibernate's Long result and counts 0 for customers without orders.",
    "DateTime parameters are passed through DynamicParameters with DbType.DateTime2 instead of an anonymous object, because Dapper's default DbType.DateTime would round the value to datetime precision and change the results of the >= and = comparisons against the datetime2(7) column.",
    "Projection queries return List<dynamic> whose members carry exactly the source aliases (orderId, total, customerName, customerId, orderCount).",
    "The string literal 'Chisel' is written as an N'' literal to match the NVARCHAR column; under the database collation this yields the same rows as the source query.",
    "Lists are produced with Dapper's AsList() so no extra using directive beyond Dapper and System.Data is needed."
  ]
}
```
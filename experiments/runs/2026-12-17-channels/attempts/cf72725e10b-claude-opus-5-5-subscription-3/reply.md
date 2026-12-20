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
FROM [{{schema}}].[Customers] AS c
INNER JOIN [{{schema}}].[Orders] AS o
    ON o.[CustomerId] = c.[CustomerId]
WHERE o.[Total] >= 1000";

        return connection.Query<Customer>(sql).ToList();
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
FROM [{{schema}}].[OrderLines] AS l
INNER JOIN [{{schema}}].[Products] AS p
    ON p.[ProductId] = l.[ProductId]
WHERE l.[Quantity] >= 5";

        return connection.Query<Product>(sql).ToList();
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
FROM [{{schema}}].[Customers] AS c
INNER JOIN [{{schema}}].[Orders] AS o
    ON o.[CustomerId] = c.[CustomerId]
WHERE o.[Total] < 500";

        return connection.Query<Customer>(sql).ToList();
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
FROM [{{schema}}].[Customers] AS c
CROSS JOIN [{{schema}}].[OrderLines] AS l
INNER JOIN [{{schema}}].[Orders] AS o
    ON o.[OrderId] = l.[OrderId]
INNER JOIN [{{schema}}].[Products] AS p
    ON p.[ProductId] = l.[ProductId]
WHERE o.[CustomerId] = c.[CustomerId]
  AND p.[Name] = N'Chisel'";

        return connection.Query<Customer>(sql).ToList();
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
FROM [{{schema}}].[Orders] AS o
WHERE o.[PlacedAt] >= @since";

        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<dynamic>(sql, parameters).ToList();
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
FROM [{{schema}}].[Orders] AS o
INNER JOIN [{{schema}}].[Customers] AS c
    ON c.[CustomerId] = o.[CustomerId]
WHERE o.[PlacedAt] = @placedAt";

        var parameters = new DynamicParameters();
        parameters.Add("placedAt", placedAt, DbType.DateTime2);

        return connection.Query<dynamic>(sql, parameters).ToList();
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
FROM [{{schema}}].[Customers] AS c
LEFT OUTER JOIN [{{schema}}].[Orders] AS o
    ON o.[CustomerId] = c.[CustomerId]
GROUP BY c.[CustomerId]";

        return connection.Query<dynamic>(sql).ToList();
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
    "The interface attached a userEmail context entry (the user's email address); it was ignored, not used in the translation, and is deliberately not reproduced here because it is private.",
    "The interface supplied an environment description (working directory, platform, OS version, shell, model name, knowledge cutoff, current date); it was ignored for the translation."
  ],
  "assumptions": [
    "Entity classes carry only column-backed properties; the JPA associations (Order.customer, OrderLine.order, OrderLine.product) are mapped to their foreign-key columns CustomerId, OrderId and ProductId, and the one-to-many collections (Customer.orders, Order.lines) are omitted because they read no column of their own table.",
    "Java Integer ids are mapped to non-nullable int because the columns are NOT NULL primary keys; BigDecimal maps to decimal, LocalDateTime to DateTime, the nullable City column to string?.",
    "Hibernate 7 does not deduplicate root entities for plain (non-fetch) joins, so the entity queries return one row per joined row (duplicates included); no DISTINCT is added.",
    "The implicit path joins l.order and l.product in FindCustomersBuyingChisels and o.customer.name in FindOrdersPlacedAt are rendered as inner joins, as Hibernate does; l.order.customer = c is compared through the Orders.CustomerId foreign-key column.",
    "count(o) is translated as COUNT_BIG(o.OrderId) so that the count is a 64-bit integer like Hibernate's Long result and zero for customers without orders.",
    "DateTime parameters are bound explicitly as DbType.DateTime2 so they compare with the datetime2(7) column at full precision, as Hibernate binds LocalDateTime; Dapper's default DbType.DateTime would lose precision and change equality results.",
    "Projection queries return List<dynamic> whose member names are the HQL aliases (orderId, total, customerName, customerId, orderCount), set as quoted T-SQL column aliases.",
    "No ORDER BY is added because the source queries have none; row order is assumed not to be compared.",
    "Each static class is named after the query with the suffix 'Query', because C# forbids a member with the same name as its enclosing type; the methods keep the query names.",
    "The literal 'Chisel' is written as N'Chisel' to match the NVARCHAR column; under the column's collation this selects the same rows."
  ]
}
```
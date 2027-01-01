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
INNER JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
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
INNER JOIN [{{schema}}].[Products] AS p ON p.[ProductId] = l.[ProductId]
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
INNER JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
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

        return connection.Query(sql, parameters).ToList();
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
INNER JOIN [{{schema}}].[Customers] AS c ON c.[CustomerId] = o.[CustomerId]
WHERE o.[PlacedAt] = @placedAt";

        var parameters = new DynamicParameters();
        parameters.Add("placedAt", placedAt, DbType.DateTime2);

        return connection.Query(sql, parameters).ToList();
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
LEFT JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
GROUP BY c.[CustomerId]";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic large language model); exact version not reported by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity-returning queries keep duplicate rows (no DISTINCT), because Hibernate 6 does not de-duplicate rows of a plain (non-fetch) join; FindCustomersWithLargeOrders, FindCustomersWithSmallOrders, FindCustomersBuyingChisels and FindProductsInBulkLines therefore return one row per matching join row.",
    "Implicit to-one joins (l.order, l.product, o.customer.name) are translated as INNER JOINs; the foreign-key columns are NOT NULL with foreign keys, so inner and left joins yield the same rows.",
    "'join Order o on o.customer = c' is read as an inner join on o.CustomerId = c.CustomerId.",
    "The comma join 'from Customer c, OrderLine l' is translated as CROSS JOIN, because T-SQL does not allow the ON clauses that follow it to reference tables across a comma; the semantics are the same.",
    "count(o) is rendered as COUNT_BIG(o.OrderId) on a left join, so customers without orders get 0 and the value is a 64-bit integer, matching the Long that Hibernate returns.",
    "DateTime parameters (since, placedAt) are bound with DbType.DateTime2 through DynamicParameters, matching the datetime2(7) columns and Hibernate's binding of LocalDateTime; this departs from the anonymous-object form of the call, because the default DateTime mapping would send a datetime value with millisecond rounding.",
    "Each query method has a holder class named <MethodName>Query, because a C# member cannot have the same name as its enclosing type.",
    "Entity classes map only the scalar columns of their table; the Java association fields (orders, lines, customer, product, order) are not mapped as navigation properties. Order exposes CustomerId as a scalar property and OrderLine exposes OrderId and ProductId likewise.",
    "Nullability: City is string? (nullable column); the NOT NULL string column Name is string with a default of string.Empty; numeric and date columns are non-nullable value types.",
    "The literal 'Chisel' is sent as the Unicode literal N'Chisel', comparing against the NVARCHAR column.",
    "Projection members carry the aliases of the source select lists (orderId, total, customerName, customerId, orderCount), and the query methods return List<dynamic> for them.",
    "The {{schema}} placeholder is written literally as the schema of every table, in every SQL text, as the message requires."
  ]
}
```
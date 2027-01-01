FILE: Customer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Customers", Schema = "{{schema}}")]
public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? City { get; set; }
}
```

FILE: Product.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Products", Schema = "{{schema}}")]
public class Product
{
    public int ProductId { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Orders", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("OrderLines", Schema = "{{schema}}")]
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
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomersWithLargeOrdersQuery
{
    public static List<Customer> FindCustomersWithLargeOrders(IDbConnection connection)
    {
        const string sql = @"
SELECT c.CustomerId, c.Name, c.City
FROM [{{schema}}].[Customers] AS c
INNER JOIN [{{schema}}].[Orders] AS o ON o.CustomerId = c.CustomerId
WHERE o.Total >= 1000";

        return connection.Query<Customer>(sql).ToList();
    }
}
```

FILE: FindProductsInBulkLines.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindProductsInBulkLinesQuery
{
    public static List<Product> FindProductsInBulkLines(IDbConnection connection)
    {
        const string sql = @"
SELECT p.ProductId, p.Name, p.UnitPrice
FROM [{{schema}}].[OrderLines] AS l
INNER JOIN [{{schema}}].[Products] AS p ON p.ProductId = l.ProductId
WHERE l.Quantity >= 5";

        return connection.Query<Product>(sql).ToList();
    }
}
```

FILE: FindCustomersWithSmallOrders.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomersWithSmallOrdersQuery
{
    public static List<Customer> FindCustomersWithSmallOrders(IDbConnection connection)
    {
        const string sql = @"
SELECT c.CustomerId, c.Name, c.City
FROM [{{schema}}].[Customers] AS c
INNER JOIN [{{schema}}].[Orders] AS o ON o.CustomerId = c.CustomerId
WHERE o.Total < 500";

        return connection.Query<Customer>(sql).ToList();
    }
}
```

FILE: FindCustomersBuyingChisels.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomersBuyingChiselsQuery
{
    public static List<Customer> FindCustomersBuyingChisels(IDbConnection connection)
    {
        const string sql = @"
SELECT c.CustomerId, c.Name, c.City
FROM [{{schema}}].[Customers] AS c
CROSS JOIN [{{schema}}].[OrderLines] AS l
INNER JOIN [{{schema}}].[Orders] AS o ON o.OrderId = l.OrderId
INNER JOIN [{{schema}}].[Products] AS p ON p.ProductId = l.ProductId
WHERE o.CustomerId = c.CustomerId
  AND p.Name = N'Chisel'";

        return connection.Query<Customer>(sql).ToList();
    }
}
```

FILE: FindOrdersPlacedSince.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrdersPlacedSinceQuery
{
    public static List<dynamic> FindOrdersPlacedSince(IDbConnection connection, DateTime since)
    {
        const string sql = @"
SELECT o.OrderId AS orderId, o.Total AS total
FROM [{{schema}}].[Orders] AS o
WHERE o.PlacedAt >= @since";

        return connection.Query(sql, new { since }).ToList();
    }
}
```

FILE: FindOrdersPlacedAt.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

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

        return connection.Query(sql, new { placedAt }).ToList();
    }
}
```

FILE: FindOrderCountsPerCustomer.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrderCountsPerCustomerQuery
{
    public static List<dynamic> FindOrderCountsPerCustomer(IDbConnection connection)
    {
        const string sql = @"
SELECT c.CustomerId AS customerId, COUNT(o.OrderId) AS orderCount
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
  "model": "Claude (Anthropic); exact model version not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes carry only the columns of their tables; the Java associations (customer, orders, lines, product, order) are not mapped, because Dapper needs no navigation properties and the queries join in SQL.",
    "Each entity class carries a [Table] attribute with Schema = \"{{schema}}\" as mapping documentation; Dapper ignores it. The attribute comes from System.ComponentModel.DataAnnotations.Schema, which is part of the .NET 10 shared framework.",
    "Hibernate 7 does not remove duplicate entities for a join without fetch and without DISTINCT, so FindCustomersWithLargeOrders, FindCustomersWithSmallOrders, FindCustomersBuyingChisels and FindProductsInBulkLines return one row per joined match, as the translations do. No DISTINCT is added.",
    "Implicit many-to-one paths (l.order.customer, l.product, o.customer) are inner joins; the foreign keys are NOT NULL, so this equals the Hibernate SQL.",
    "FindCustomersBuyingChisels uses CROSS JOIN with OrderLines, followed by joins to Orders and Products, to express the cartesian product of 'from Customer c, OrderLine l' with the where predicates.",
    "The literal 'Chisel' is written as N'Chisel' because Products.Name is NVARCHAR; under SQL_Latin1_General_CP1_CI_AS the comparison is case-insensitive in both forms.",
    "Projection queries return List<dynamic>; their member values have the SQL types: orderId and customerId as int, total and the others as decimal, customerName as string, orderCount as int (COUNT in SQL Server), whereas Hibernate returns count(o) as Java Long.",
    "Query method and class names: each public static class is named after the query with the suffix Query (for example FindOrdersPlacedSinceQuery), because a class and a method cannot share one name in C#.",
    "The DateTime parameters since and placedAt are sent through an anonymous object, which Microsoft.Data.SqlClient maps to datetime2, matching the DATETIME2(7) columns exactly.",
    "Results are materialized with ToList() on the buffered IEnumerable returned by Dapper, not with AsList(), which is not a public extension in Dapper.",
    "No command timeout is set in the code; the 120-second timeout is taken to be configured by the caller on the connection, so Dapper's per-call default is not overridden.",
    "Nullable reference types: NOT NULL string columns are initialized to string.Empty; the NULL column City is string?.",
    "Entity types match the SQL types: INT as int, NVARCHAR as string, DECIMAL(18,2) as decimal, DATETIME2(7) as DateTime."
  ]
}
```
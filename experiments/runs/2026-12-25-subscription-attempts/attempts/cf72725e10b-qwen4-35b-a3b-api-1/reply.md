FILE: Customer.cs | CSharpEntity

```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }
}
```

FILE: Product.cs | CSharpEntity

```csharp
namespace Shop;

public class Product
{
    public int ProductId { get; set; }

    public string Name { get; set; } = null!;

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
        const string sql =
            "SELECT c.* " +
            "FROM {{schema}}.Customers c " +
            "INNER JOIN {{schema}}.Orders o ON o.CustomerId = c.CustomerId " +
            "WHERE o.Total >= 1000";
        return connection.Query<Customer>(sql);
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
        const string sql =
            "SELECT p.* " +
            "FROM {{schema}}.OrderLines l " +
            "INNER JOIN {{schema}}.Products p ON p.ProductId = l.ProductId " +
            "WHERE l.Quantity >= 5";
        return connection.Query<Product>(sql);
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
        const string sql =
            "SELECT c.* " +
            "FROM {{schema}}.Customers c " +
            "INNER JOIN {{schema}}.Orders o ON o.CustomerId = c.CustomerId " +
            "WHERE o.Total < 500";
        return connection.Query<Customer>(sql);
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
        const string sql =
            "SELECT c.* " +
            "FROM {{schema}}.Customers c, {{schema}}.OrderLines l " +
            "INNER JOIN {{schema}}.Orders o ON o.OrderId = l.OrderId " +
            "INNER JOIN {{schema}}.Products p ON p.ProductId = l.ProductId " +
            "WHERE o.CustomerId = c.CustomerId " +
            "AND p.Name = N'Chisel'";
        return connection.Query<Customer>(sql);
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
        const string sql =
            "SELECT o.OrderId AS orderId, o.Total AS total " +
            "FROM {{schema}}.Orders o " +
            "WHERE o.PlacedAt >= @since";
        return connection.Query<dynamic>(sql, new { since });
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
        const string sql =
            "SELECT o.OrderId AS orderId, c.Name AS customerName " +
            "FROM {{schema}}.Orders o " +
            "INNER JOIN {{schema}}.Customers c ON c.CustomerId = o.CustomerId " +
            "WHERE o.PlacedAt = @placedAt";
        return connection.Query<dynamic>(sql, new { placedAt });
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
        const string sql =
            "SELECT c.CustomerId AS customerId, COUNT(o.OrderId) AS orderCount " +
            "FROM {{schema}}.Customers c " +
            "LEFT JOIN {{schema}}.Orders o ON o.CustomerId = c.CustomerId " +
            "GROUP BY c.CustomerId";
        return connection.Query<dynamic>(sql);
    }
}
```

REPORT:

```json
{
  "model": "Qwen",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Dapper maps only columns, so Hibernate associations are not translated into navigation properties or collections: Customer.orders, Order.customer, Order.lines, OrderLine.order and OrderLine.product are omitted, and their owning columns are kept as plain properties (Order.CustomerId, OrderLine.OrderId, OrderLine.ProductId), named after the columns the source mapping reads.",
    "A C# member cannot carry the same name as its enclosing type (CS0542), so each query file holds a class named <QueryName>Query whose single method keeps the exact query name (for example FindCustomersWithLargeOrdersQuery.FindCustomersWithLargeOrders).",
    "The {{schema}} token is written literally in every SQL string and in the entity mapping position; per the rules it is replaced with the real schema before compilation and creates nothing.",
    "JPQL implicit joins (c.orders, l.product, l.order.customer, o.customer) are translated as INNER JOINs on the foreign keys; the @ManyToOne associations are marked optional = false, so inner joins preserve the row semantics.",
    "count(o) in FindOrderCountsPerCustomer is translated as COUNT(o.OrderId) rather than COUNT(*), so customers without orders still yield 0 instead of 1, matching the JPQL semantics over the left join.",
    "Projections (FindOrdersPlacedSince, FindOrdersPlacedAt, FindOrderCountsPerCustomer) return List<dynamic>; Dapper materialises each row as a DapperRow whose member names are exactly the source aliases (orderId, total, customerName, customerId, orderCount). Column types come from SQL Server: int for the ids and the count, decimal for Total.",
    "Integer is mapped to int, BigDecimal to decimal and LocalDateTime to DateTime; the non-nullable string properties are initialised with null! so the files compile cleanly with nullable reference types enabled.",
    "The literal 'Chisel' is written as N'Chisel' because Products.Name is NVARCHAR; case-insensitive matching follows the database collation SQL_Latin1_General_CP1_CI_AS, as Hibernate's comparison would also do on this server.",
    "Parameters keep their source names (since, placedAt) and are passed to Dapper as an anonymous object bound to @since and @placedAt.",
    "No ORDER BY is added: the source queries give no ordering, so rows are returned in whatever order SQL Server produces, and the caller compares them as sets.",
    "Dapper's Query<T> already returns List<T>, so the methods return it directly without further materialisation."
  ]
}
```
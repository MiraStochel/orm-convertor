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
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomersWithLargeOrders
{
    public static List<Customer> FindCustomersWithLargeOrders(IDbConnection connection)
    {
        const string sql = @"
SELECT c.CustomerId, c.Name, c.City
FROM {{schema}}.Customers c
INNER JOIN {{schema}}.Orders o ON o.CustomerId = c.CustomerId
WHERE o.Total >= 1000";
        return connection.Query<Customer>(sql, new { }).ToList();
    }
}
```

FILE: FindProductsInBulkLines.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindProductsInBulkLines
{
    public static List<Product> FindProductsInBulkLines(IDbConnection connection)
    {
        const string sql = @"
SELECT p.ProductId, p.Name, p.UnitPrice
FROM {{schema}}.OrderLines l
INNER JOIN {{schema}}.Products p ON p.ProductId = l.ProductId
WHERE l.Quantity >= 5";
        return connection.Query<Product>(sql, new { }).ToList();
    }
}
```

FILE: FindCustomersWithSmallOrders.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomersWithSmallOrders
{
    public static List<Customer> FindCustomersWithSmallOrders(IDbConnection connection)
    {
        const string sql = @"
SELECT c.CustomerId, c.Name, c.City
FROM {{schema}}.Customers c
INNER JOIN {{schema}}.Orders o ON o.CustomerId = c.CustomerId
WHERE o.Total < 500";
        return connection.Query<Customer>(sql, new { }).ToList();
    }
}
```

FILE: FindCustomersBuyingChisels.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomersBuyingChisels
{
    public static List<Customer> FindCustomersBuyingChisels(IDbConnection connection)
    {
        const string sql = @"
SELECT c.CustomerId, c.Name, c.City
FROM {{schema}}.Customers c
INNER JOIN {{schema}}.Orders o ON o.CustomerId = c.CustomerId
INNER JOIN {{schema}}.OrderLines l ON l.OrderId = o.OrderId
INNER JOIN {{schema}}.Products p ON p.ProductId = l.ProductId
WHERE p.Name = 'Chisel'";
        return connection.Query<Customer>(sql, new { }).ToList();
    }
}
```

FILE: FindOrdersPlacedSince.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrdersPlacedSince
{
    public static List<dynamic> FindOrdersPlacedSince(IDbConnection connection, DateTime since)
    {
        const string sql = @"
SELECT o.OrderId AS orderId, o.Total AS total
FROM {{schema}}.Orders o
WHERE o.PlacedAt >= @since";
        return connection.Query<dynamic>(sql, new { since }).ToList();
    }
}
```

FILE: FindOrdersPlacedAt.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrdersPlacedAt
{
    public static List<dynamic> FindOrdersPlacedAt(IDbConnection connection, DateTime placedAt)
    {
        const string sql = @"
SELECT o.OrderId AS orderId, c.Name AS customerName
FROM {{schema}}.Orders o
INNER JOIN {{schema}}.Customers c ON c.CustomerId = o.CustomerId
WHERE o.PlacedAt = @placedAt";
        return connection.Query<dynamic>(sql, new { placedAt }).ToList();
    }
}
```

FILE: FindOrderCountsPerCustomer.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrderCountsPerCustomer
{
    public static List<dynamic> FindOrderCountsPerCustomer(IDbConnection connection)
    {
        const string sql = @"
SELECT c.CustomerId AS customerId, COUNT(o.OrderId) AS orderCount
FROM {{schema}}.Customers c
LEFT JOIN {{schema}}.Orders o ON o.CustomerId = c.CustomerId
GROUP BY c.CustomerId";
        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "claude-sonnet-4-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity properties are named in PascalCase after the database columns (CustomerId, Name, City, ProductId, UnitPrice, OrderId, PlacedAt, Total, LineId, Quantity). Dapper matches column names to property names case-insensitively, so these spellings bind to the same columns the Java fields bound to; the Java camelCase names differ only by casing.",
    "The @ManyToOne association properties (Order.customer, OrderLine.order, OrderLine.product) are translated to their foreign-key column properties (CustomerId, OrderId, ProductId) of type int, because Dapper maps columns, not object graphs. The @OneToMany collections (Customer.orders, Order.lines) are omitted from the entity classes since they read no columns and no query selects them.",
    "All value-type properties are non-nullable (int, decimal, DateTime) because every corresponding column is NOT NULL; only City is nullable (string?). Non-nullable string properties are initialised with null! to satisfy the nullable-reference-type build.",
    "count(o) in FindOrderCountsPerCustomer is translated to COUNT(o.OrderId) so that the LEFT JOIN yields 0 for customers with no orders, matching Hibernate's entity-count semantics; COUNT(*) would wrongly yield 1.",
    "Inner joins are written without DISTINCT, matching Hibernate's default behaviour of returning one row per joined row; a customer with two qualifying orders (or a product with two bulk lines) therefore appears more than once, as the source query would.",
    "The JPQL cross-join 'from Customer c, OrderLine l' in FindCustomersBuyingChisels is expressed as equivalent INNER JOINs (OrderLines -> Orders -> Customers, plus OrderLines -> Products filtered by name), which produce the same row set.",
    "Projection queries (FindOrdersPlacedSince, FindOrdersPlacedAt, FindOrderCountsPerCustomer) return List<dynamic> whose members carry the JPQL select-list aliases (orderId, total, customerName, customerId, orderCount), set as SQL column aliases so Dapper's dynamic rows expose those names.",
    "Method parameters keep the source names and types: since and placedAt are DateTime, passed to Dapper as @since / @placedAt; parameterless queries call connection.Query with an empty anonymous object.",
    "The {{schema}} token is written literally before every table name in each SQL string and is substituted by the caller before compilation."
  ]
}
```
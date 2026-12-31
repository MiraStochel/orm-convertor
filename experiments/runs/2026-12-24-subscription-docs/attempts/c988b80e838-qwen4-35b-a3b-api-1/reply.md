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
FROM {{schema}}.Customers AS c
INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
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

public static class FindProductsInBulkLines
{
    public static List<Product> FindProductsInBulkLines(IDbConnection connection)
    {
        const string sql = @"
SELECT p.ProductId, p.Name, p.UnitPrice
FROM {{schema}}.OrderLines AS l
INNER JOIN {{schema}}.Products AS p ON p.ProductId = l.ProductId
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

public static class FindCustomersWithSmallOrders
{
    public static List<Customer> FindCustomersWithSmallOrders(IDbConnection connection)
    {
        const string sql = @"
SELECT c.CustomerId, c.Name, c.City
FROM {{schema}}.Customers AS c
INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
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

public static class FindCustomersBuyingChisels
{
    public static List<Customer> FindCustomersBuyingChisels(IDbConnection connection)
    {
        const string sql = @"
SELECT c.CustomerId, c.Name, c.City
FROM {{schema}}.Customers AS c,
     {{schema}}.OrderLines AS l,
     {{schema}}.Orders AS o,
     {{schema}}.Products AS p
WHERE o.OrderId = l.OrderId
  AND p.ProductId = l.ProductId
  AND o.CustomerId = c.CustomerId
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

public static class FindOrdersPlacedSince
{
    public static List<dynamic> FindOrdersPlacedSince(IDbConnection connection, DateTime since)
    {
        const string sql = @"
SELECT o.OrderId AS orderId, o.Total AS total
FROM {{schema}}.Orders AS o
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
FROM {{schema}}.Orders AS o
INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId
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
FROM {{schema}}.Customers AS c
LEFT JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
GROUP BY c.CustomerId";

        return connection.Query<dynamic>(sql).ToList();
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
    "Dapper has no ORM relationship mapping, so entity classes are flat column-mapped POCOs. Collection navigations that read no column (Customer.orders, Order.lines) are omitted. ManyToOne navigations are represented by their foreign-key column: Order.customer -> CustomerId, OrderLine.order -> OrderId, OrderLine.product -> ProductId.",
    "Every mapped scalar column is NOT NULL except Customers.City, so value types are non-nullable (int, decimal, DateTime) and City is string?; non-nullable string properties use '= null!' to avoid nullable-reference warnings.",
    "Queries that select an entity project that entity's columns explicitly, with column names equal to the entity property names so Dapper maps them.",
    "JPQL association/collection joins are translated as INNER JOIN without DISTINCT, so duplicate root rows (a customer or product joined to several matching child rows) are preserved exactly as Hibernate returns them for a non-fetch, non-distinct join.",
    "In FindCustomersBuyingChisels the JPQL 'from Customer c, OrderLine l' is a cartesian product; it is kept as comma joins with the Orders and Products tables added and all link conditions in the WHERE clause, mirroring how Hibernate resolves l.order.customer and l.product.name.",
    "The literal 'Chisel' is a constant in the source query, not a named parameter, so it is inlined as the Unicode literal N'Chisel' to match the NVARCHAR column.",
    "count(o) is translated to COUNT(o.OrderId); this assumes the row comparison is value-based, so the SQL int result is treated as equivalent to the source's Long count.",
    "Projection queries return List<dynamic>; Dapper takes the dynamic member names from the source select-list aliases (orderId, total, customerName, customerId, orderCount).",
    "Parameters 'since' and 'placedAt' are DateTime values passed to Dapper through an anonymous object, bound to @since and @placedAt.",
    "Each query is a public static class named after the query holding a public static method of the same name; this produces the benign CS0542 warning (member name equals enclosing type), which does not prevent compilation.",
    "The placeholder {{schema}} is written literally before every table name in all SQL text and is substituted with the real schema by the caller before compilation.",
    "The model version could not be verified from within the conversation, so only the model name is given."
  ]
}
```
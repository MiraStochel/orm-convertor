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
FROM {{schema}}.OrderLines AS l
INNER JOIN {{schema}}.Orders AS o ON o.OrderId = l.OrderId
INNER JOIN {{schema}}.Products AS p ON p.ProductId = l.ProductId
INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId
WHERE p.Name = 'Chisel'";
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
    "Entity properties are named after the database columns they read (PascalCase: CustomerId, Name, City, ProductId, UnitPrice, OrderId, PlacedAt, Total, LineId, Quantity) rather than the Java camelCase field names, following the rule that entity properties are 'named and typed after the columns they read'; Dapper's case-insensitive column-to-property matching still maps them.",
    "Association/collection navigations from the JPA model (Customer.orders, Order.customer, Order.lines, OrderLine.order, OrderLine.product) are omitted from the entity classes because they are not table columns and Dapper's flat Query<T> does not populate them; the many-to-one FKs are represented by their join columns (Order.CustomerId, OrderLine.OrderId, OrderLine.ProductId). Queries that need associations do explicit joins.",
    "The HQL association joins are inner joins that fan out one result row per matching association, so the translations use INNER JOIN without DISTINCT to reproduce the source query's duplicate entity rows (e.g. a customer with two qualifying orders appears twice).",
    "FindCustomersBuyingChisels' comma cross-join (Customer c, OrderLine l) with the predicates l.order.customer = c and l.product.name = 'Chisel' is rewritten as inner joins OrderLines->Orders->Products->Customers filtered by p.Name = 'Chisel', which yields the same rows (one row per matching order line, with duplicates per line preserved).",
    "The literal 'Chisel' from the JPQL is inlined into the SQL text as a constant (the source query has no bind parameter for it).",
    "count(o) is rendered as COUNT(o.OrderId) (a non-nullable column of the joined Orders table) so that, under the LEFT JOIN, customers without orders yield 0; COUNT(*) would incorrectly yield 1 for such customers.",
    "The schema placeholder is written unbracketed immediately before each table ({{schema}}.Customers, {{schema}}.Orders, {{schema}}.Products, {{schema}}.OrderLines), assuming the real schema name substituted for {{schema}} is a simple identifier that does not itself require bracket-quoting.",
    "Non-nullable string columns are declared as 'string Name { get; set; } = null!;' to satisfy nullable reference types without a CS8618 warning; nullable columns (City) are 'string?'.",
    "Projection queries return List<dynamic>; the Dapper row keys carry the JPQL select-list aliases exactly as written (orderId, total, customerName, customerId, orderCount).",
    "No ORDER BY clause is added because the source JPQL contains none; row ordering is left to the database.",
    "Parameter bind values are passed as strongly-typed .NET values (DateTime since / DateTime placedAt) via Dapper anonymous objects, so no date-string formatting or session DATEFORMAT concerns arise.",
    "I identified myself as Qwen per my operating instructions, but I could not independently verify the exact model version from within this session."
  ]
}
```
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
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomersWithLargeOrdersQuery
{
    public static List<Customer> FindCustomersWithLargeOrders(IDbConnection connection)
    {
        const string sql = @"
SELECT c.CustomerId, c.Name, c.City
FROM {{schema}}.Customers c
INNER JOIN {{schema}}.Orders o ON o.CustomerId = c.CustomerId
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
FROM {{schema}}.OrderLines l
INNER JOIN {{schema}}.Products p ON p.ProductId = l.ProductId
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
FROM {{schema}}.Customers c
INNER JOIN {{schema}}.Orders o ON o.CustomerId = c.CustomerId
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
FROM {{schema}}.Customers c
CROSS JOIN {{schema}}.OrderLines l
INNER JOIN {{schema}}.Orders o ON o.OrderId = l.OrderId
INNER JOIN {{schema}}.Products p ON p.ProductId = l.ProductId
WHERE o.CustomerId = c.CustomerId
  AND p.Name = 'Chisel'";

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

public static class FindOrdersPlacedAtQuery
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

public static class FindOrderCountsPerCustomerQuery
{
    public static List<dynamic> FindOrderCountsPerCustomer(IDbConnection connection)
    {
        const string sql = @"
SELECT c.CustomerId AS customerId, CAST(COUNT(o.OrderId) AS bigint) AS orderCount
FROM {{schema}}.Customers c
LEFT JOIN {{schema}}.Orders o ON o.CustomerId = c.CustomerId
GROUP BY c.CustomerId";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes carry only the scalar columns of their tables (Customer: CustomerId, Name, City; Product: ProductId, Name, UnitPrice; Order: OrderId, CustomerId, PlacedAt, Total; OrderLine: LineId, OrderId, ProductId, Quantity). Navigation associations are not mapped as properties, because the queries do not need them and Dapper does not fill them.",
    "Nullability: Name columns are NOT NULL and are typed string with an empty default; City is nullable and typed string?. Numeric and date columns map to int, decimal (precision 18, scale 2) and DateTime (datetime2(7)).",
    "Hibernate's JPQL does not remove duplicates, so every query that selects an entity through a join keeps one row per matching join row (no DISTINCT was added). This applies to FindCustomersWithLargeOrders, FindProductsInBulkLines, FindCustomersWithSmallOrders and FindCustomersBuyingChisels.",
    "FindCustomersBuyingChisels: the comma join with a WHERE clause was written as a CROSS JOIN, and the implicit paths l.order.customer and l.product.name were written as inner joins to Orders and Products, which is the semantics Hibernate applies to implicit joins in WHERE.",
    "FindCustomersBuyingChisels: the literal 'Chisel' is kept as a literal, as in the source; the comparison uses the database collation SQL_Latin1_General_CP1_CI_AS, which is the same collation Hibernate's query would meet.",
    "Implicit to-one joins in the select list (o.customer.name in FindOrdersPlacedAt) were written as inner joins; this gives the same rows because Orders.CustomerId is NOT NULL and references Customers.",
    "FindOrderCountsPerCustomer: count(o) is translated as COUNT(o.OrderId) and cast to bigint, because Hibernate returns count() as Long while SQL Server COUNT returns int; the cast keeps the value type aligned with the source.",
    "Projection queries return List<dynamic>; Dapper exposes the aliases (orderId, total, customerName, customerId, orderCount) as member names, as the source select list defines them.",
    "Parameters are passed as anonymous objects with the source names (since, placedAt); DateTime values are sent as datetime2 by Microsoft.Data.SqlClient.",
    "Table references use the unbracketed form {{schema}}.TableName in every SQL text, since the placeholder is replaced by a plain schema name before compilation.",
    "Query method names equal the JPQL file names without the extension; each query class is named by adding the suffix Query to the method name, so that no class and method share a name.",
    "Entity class Order is named as in the input; it is not a reserved word in C#, so no rename was needed."
  ]
}
```
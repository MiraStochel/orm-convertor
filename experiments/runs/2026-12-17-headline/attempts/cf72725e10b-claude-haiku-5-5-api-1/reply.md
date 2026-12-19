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
FROM [{{schema}}].[Customers] c
INNER JOIN [{{schema}}].[Orders] o ON o.CustomerId = c.CustomerId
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
FROM [{{schema}}].[OrderLines] l
INNER JOIN [{{schema}}].[Products] p ON p.ProductId = l.ProductId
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
FROM [{{schema}}].[Customers] c
INNER JOIN [{{schema}}].[Orders] o ON o.CustomerId = c.CustomerId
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
FROM [{{schema}}].[Customers] c
CROSS JOIN [{{schema}}].[OrderLines] l
INNER JOIN [{{schema}}].[Orders] o ON o.OrderId = l.OrderId
INNER JOIN [{{schema}}].[Products] p ON p.ProductId = l.ProductId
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
FROM [{{schema}}].[Orders] o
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
FROM [{{schema}}].[Orders] o
INNER JOIN [{{schema}}].[Customers] c ON c.CustomerId = o.CustomerId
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
SELECT c.CustomerId AS customerId, COUNT_BIG(o.OrderId) AS orderCount
FROM [{{schema}}].[Customers] c
LEFT JOIN [{{schema}}].[Orders] o ON o.CustomerId = c.CustomerId
GROUP BY c.CustomerId";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, an Anthropic model (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes carry only the mapped columns; the associations (orders, lines, customer, order, product) are not properties, and the Order entity holds the foreign key as CustomerId (int).",
    "Entity-selecting queries are plain joins without DISTINCT, so a customer or product appears once per matching join row, as a non-fetch HQL join returns it in Hibernate 6.",
    "FindCustomersBuyingChisels: the comma join with the path expressions l.order.customer and l.product.name is translated as a CROSS JOIN with explicit INNER JOINs to Orders and Products and the equality predicates in WHERE; the row set is the same.",
    "FindOrdersPlacedAt: the implicit join o.customer.name is an INNER JOIN to Customers; this is equivalent because CustomerId is NOT NULL with a foreign key.",
    "FindOrderCountsPerCustomer: count(o) is translated as COUNT_BIG(o.OrderId) so that the count is a 64-bit integer, as Hibernate's count returns Long; OrderId is NOT NULL, so the left-join rows without orders count 0.",
    "No ORDER BY is added, because the source queries have none; row order is unspecified in both.",
    "Literals 1000, 500, 5 and 'Chisel' are kept inline as in the HQL; only the parameters named in the HQL (since, placedAt) are bound, and 'Chisel' uses an N-prefixed literal for NVARCHAR.",
    "Each query class is named <QueryName>Query because a C# type cannot have a member with the same name as itself; the public static method carries the query name, as the spec requires.",
    "Query methods without parameters pass no parameter object to Dapper; the two parameterised queries pass an anonymous object with the source parameter names.",
    "The implementations of the projection queries return List<dynamic>; the column aliases are preserved so that Dapper's dynamic rows expose orderId, total, customerName, customerId and orderCount.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; City is string? because the column is NULL.",
    "LocalDateTime mapped to DATETIME2(7) is represented as System.DateTime; BigDecimal is represented as decimal.",
    "The schema placeholder {{schema}} is written literally inside the square brackets of every table reference, as the form requires.",
    "The implicit usings supplied by the caller are System, System.Collections.Generic and System.Linq; the query files add only using Dapper and using System.Data, and the entity files need no using directive."
  ]
}
```
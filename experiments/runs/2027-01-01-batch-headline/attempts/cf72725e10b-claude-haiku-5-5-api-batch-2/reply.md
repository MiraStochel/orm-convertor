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
    private const string Sql = """
        SELECT c.CustomerId, c.Name, c.City
        FROM [{{schema}}].[Customers] AS c
        INNER JOIN [{{schema}}].[Orders] AS o ON o.CustomerId = c.CustomerId
        WHERE o.Total >= 1000
        """;

    public static List<Customer> FindCustomersWithLargeOrders(IDbConnection connection)
    {
        return connection.Query<Customer>(Sql).ToList();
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
    private const string Sql = """
        SELECT p.ProductId, p.Name, p.UnitPrice
        FROM [{{schema}}].[OrderLines] AS l
        INNER JOIN [{{schema}}].[Products] AS p ON p.ProductId = l.ProductId
        WHERE l.Quantity >= 5
        """;

    public static List<Product> FindProductsInBulkLines(IDbConnection connection)
    {
        return connection.Query<Product>(Sql).ToList();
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
    private const string Sql = """
        SELECT c.CustomerId, c.Name, c.City
        FROM [{{schema}}].[Customers] AS c
        INNER JOIN [{{schema}}].[Orders] AS o ON o.CustomerId = c.CustomerId
        WHERE o.Total < 500
        """;

    public static List<Customer> FindCustomersWithSmallOrders(IDbConnection connection)
    {
        return connection.Query<Customer>(Sql).ToList();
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
    private const string Sql = """
        SELECT c.CustomerId, c.Name, c.City
        FROM [{{schema}}].[Customers] AS c
        CROSS JOIN [{{schema}}].[OrderLines] AS l
        INNER JOIN [{{schema}}].[Orders] AS o ON o.OrderId = l.OrderId
        INNER JOIN [{{schema}}].[Products] AS p ON p.ProductId = l.ProductId
        WHERE o.CustomerId = c.CustomerId
          AND p.Name = N'Chisel'
        """;

    public static List<Customer> FindCustomersBuyingChisels(IDbConnection connection)
    {
        return connection.Query<Customer>(Sql).ToList();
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
    private const string Sql = """
        SELECT o.OrderId AS orderId, o.Total AS total
        FROM [{{schema}}].[Orders] AS o
        WHERE o.PlacedAt >= @since
        """;

    public static List<dynamic> FindOrdersPlacedSince(IDbConnection connection, DateTime since)
    {
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);
        return connection.Query<dynamic>(Sql, parameters).ToList();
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
    private const string Sql = """
        SELECT o.OrderId AS orderId, c.Name AS customerName
        FROM [{{schema}}].[Orders] AS o
        INNER JOIN [{{schema}}].[Customers] AS c ON c.CustomerId = o.CustomerId
        WHERE o.PlacedAt = @placedAt
        """;

    public static List<dynamic> FindOrdersPlacedAt(IDbConnection connection, DateTime placedAt)
    {
        var parameters = new DynamicParameters();
        parameters.Add("placedAt", placedAt, DbType.DateTime2);
        return connection.Query<dynamic>(Sql, parameters).ToList();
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
    private const string Sql = """
        SELECT c.CustomerId AS customerId, COUNT_BIG(o.OrderId) AS orderCount
        FROM [{{schema}}].[Customers] AS c
        LEFT JOIN [{{schema}}].[Orders] AS o ON o.CustomerId = c.CustomerId
        GROUP BY c.CustomerId
        """;

    public static List<dynamic> FindOrderCountsPerCustomer(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated in this context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes carry only the column properties; the Java collections (Customer.orders, Order.lines) and the object references (Order.customer, OrderLine.order, OrderLine.product) are not mapped. Foreign keys are plain int properties (Order.CustomerId, OrderLine.OrderId, OrderLine.ProductId).",
    "Nullable column City is string? on Customer; all other columns are non-nullable and map to non-nullable types. Non-nullable string properties are initialised to string.Empty.",
    "Java int quantity maps to C# int Quantity; Integer ids map to int; BigDecimal maps to decimal; LocalDateTime (datetime2(7)) maps to DateTime.",
    "Hibernate returns one result row per join match for entity queries without distinct, so no DISTINCT is added to the entity-returning queries; duplicates are kept.",
    "Implicit joins in the HQL (o.customer.name, l.order.customer, l.product.name) and explicit joins are translated as INNER JOINs. The foreign keys are NOT NULL and enforced, so inner and other join kinds yield the same rows.",
    "The entity join 'join Order o on o.customer = c' is translated as an INNER JOIN on Orders.CustomerId = Customers.CustomerId.",
    "The cross-join query 'from Customer c, OrderLine l' is written as CROSS JOIN with the join predicates moved to the WHERE clause or JOIN clauses.",
    "The string literal 'Chisel' is written as the Unicode literal N'Chisel' to match the NVARCHAR column.",
    "count(o) is translated as COUNT_BIG(o.OrderId) so that the result is a 64-bit integer, matching Hibernate's Long result type.",
    "The since and placedAt parameters are bound with DynamicParameters and DbType.DateTime2 instead of an anonymous object, because a default DateTime parameter is sent as datetime (rounded to 1/300 s), which could change the results of the >= and = comparisons against the datetime2(7) column. This deviates from the suggested new { ... } form for those two methods only.",
    "Projection queries return List<dynamic>; members are named by the source aliases (orderId, total, customerName, customerId, orderCount).",
    "Each query method is placed in a public static class named <QueryName>Query, because a class cannot contain a member with the same name as itself and the method is named after the query.",
    "No ORDER BY is added because the source queries have none; row order is therefore unspecified.",
    "The {{schema}} placeholder is written inside square brackets in every SQL text, as [{{schema}}].[Table]; the string literals are plain raw string literals, not interpolated strings.",
    "Dapper maps result columns to entity properties by name with default settings (no underscore matching); the SELECT lists name every column explicitly so the names match the properties."
  ]
}
```
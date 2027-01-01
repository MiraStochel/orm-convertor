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
        SELECT DISTINCT c.CustomerId, c.Name, c.City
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
        SELECT DISTINCT p.ProductId, p.Name, p.UnitPrice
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
        SELECT DISTINCT c.CustomerId, c.Name, c.City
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
        SELECT DISTINCT c.CustomerId, c.Name, c.City
        FROM [{{schema}}].[Customers] AS c
        INNER JOIN [{{schema}}].[Orders] AS o ON o.CustomerId = c.CustomerId
        INNER JOIN [{{schema}}].[OrderLines] AS l ON l.OrderId = o.OrderId
        INNER JOIN [{{schema}}].[Products] AS p ON p.ProductId = l.ProductId
        WHERE p.Name = N'Chisel'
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
  "model": "Claude (Anthropic model; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Hibernate 6 returns deduplicated entity results for queries that select an entity without DISTINCT, so the entity-returning queries use SELECT DISTINCT over all columns of the entity; the primary key makes this equal to deduplication by entity identity.",
    "Dapper sends a .NET DateTime parameter as datetime, which rounds to 1/300 s; the DateTime parameters are therefore added with DbType.DateTime2 so the comparison with the datetime2(7) column is exact, as Hibernate's LocalDateTime binding is.",
    "count(o) is translated to COUNT_BIG so that the count is a 64-bit integer, as Hibernate's Long count is.",
    "Entity classes hold only the columns of their tables; the Java collection and to-one associations are not mapped as properties. Order.CustomerId and OrderLine.OrderId/ProductId are kept as the foreign-key columns.",
    "The query classes are named <QueryName>Query so that they differ from the method names; each method takes IDbConnection first and then the source parameters, with no parameters for the queries that have none.",
    "The implicit joins of the HQL (o.customer.name, l.order.customer, l.product.name) are translated to explicit INNER JOINs on the foreign keys, which is equivalent because those foreign keys are NOT NULL and reference existing rows.",
    "The string literal 'Chisel' is written as N'Chisel'; the database collation is case-insensitive, as in the source.",
    "No ORDER BY is added, since the source queries have none; row order is not specified by either side.",
    "No documentation search or other tool was used beyond the check tool of this request; no outside context was supplied."
  ]
}
```
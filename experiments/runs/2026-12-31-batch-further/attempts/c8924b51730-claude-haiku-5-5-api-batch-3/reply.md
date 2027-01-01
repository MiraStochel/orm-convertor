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
        const string sql = """
            SELECT DISTINCT c.CustomerId, c.Name, c.City
            FROM [{{schema}}].[Customers] AS c
            INNER JOIN [{{schema}}].[Orders] AS o ON o.CustomerId = c.CustomerId
            WHERE o.Total >= 1000
            """;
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
        const string sql = """
            SELECT DISTINCT p.ProductId, p.Name, p.UnitPrice
            FROM [{{schema}}].[OrderLines] AS l
            INNER JOIN [{{schema}}].[Products] AS p ON p.ProductId = l.ProductId
            WHERE l.Quantity >= 5
            """;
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
        const string sql = """
            SELECT DISTINCT c.CustomerId, c.Name, c.City
            FROM [{{schema}}].[Customers] AS c
            INNER JOIN [{{schema}}].[Orders] AS o ON o.CustomerId = c.CustomerId
            WHERE o.Total < 500
            """;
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
        const string sql = """
            SELECT DISTINCT c.CustomerId, c.Name, c.City
            FROM [{{schema}}].[Customers] AS c
            INNER JOIN [{{schema}}].[Orders] AS o ON o.CustomerId = c.CustomerId
            INNER JOIN [{{schema}}].[OrderLines] AS l ON l.OrderId = o.OrderId
            INNER JOIN [{{schema}}].[Products] AS p ON p.ProductId = l.ProductId
            WHERE p.Name = N'Chisel'
            """;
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
        const string sql = """
            SELECT o.OrderId AS orderId, o.Total AS total
            FROM [{{schema}}].[Orders] AS o
            WHERE o.PlacedAt >= @since
            """;
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);
        return connection.Query<dynamic>(sql, parameters).ToList();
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
        const string sql = """
            SELECT o.OrderId AS orderId, c.Name AS customerName
            FROM [{{schema}}].[Orders] AS o
            INNER JOIN [{{schema}}].[Customers] AS c ON c.CustomerId = o.CustomerId
            WHERE o.PlacedAt = @placedAt
            """;
        var parameters = new DynamicParameters();
        parameters.Add("placedAt", placedAt, DbType.DateTime2);
        return connection.Query<dynamic>(sql, parameters).ToList();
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
        const string sql = """
            SELECT c.CustomerId AS customerId, COUNT_BIG(o.OrderId) AS orderCount
            FROM [{{schema}}].[Customers] AS c
            LEFT JOIN [{{schema}}].[Orders] AS o ON o.CustomerId = c.CustomerId
            GROUP BY c.CustomerId
            """;
        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes carry only the columns of their tables; the Java navigation properties (orders, lines, customer, order, product) have no counterpart, because Dapper maps columns. Queries that join return only the columns of the root entity.",
    "Hibernate returns each root entity once for a query whose select list is an entity, so the four entity-returning queries with joins (FindCustomersWithLargeOrders, FindProductsInBulkLines, FindCustomersWithSmallOrders, FindCustomersBuyingChisels) use SELECT DISTINCT over the root entity's columns. The root's primary key determines the other columns, so DISTINCT over them is the same as de-duplication by entity identity. Projection queries are not de-duplicated and keep their rows.",
    "FindCustomersBuyingChisels: the cross join with OrderLine l and the implicit paths l.order.customer and l.product.name are translated as inner joins over Orders, OrderLines and Products; each (customer, line) pair is produced exactly once before de-duplication, as in the source.",
    "The implicit join o.customer.name in FindOrdersPlacedAt is an inner join, because Order.customer is declared non-optional and its foreign key is NOT NULL.",
    "The count(o) of FindOrderCountsPerCustomer is translated to COUNT_BIG(o.OrderId) so that the result is a 64-bit integer as Hibernate's count is a Long, and a customer without orders gets 0 through the LEFT JOIN.",
    "No ORDER BY is added, because the source query has none; the row order is therefore unspecified, and the caller is assumed to compare rows independently of order or to use the same plan. Where DISTINCT is used, SQL Server may return the rows in another order than Hibernate does.",
    "DateTime parameters of FindOrdersPlacedSince and FindOrdersPlacedAt are passed with DbType.DateTime2 through DynamicParameters instead of the anonymous object. Passed as a plain DateTime, Microsoft.Data.SqlClient sends the value as datetime (about 3.33 ms precision), which does not compare correctly with the datetime2(7) column. This is a deliberate deviation from the connection.Query<TRow>(sql, new { ... }) form; it is still a Dapper call.",
    "Projection queries return List<dynamic>; the column aliases are exactly those of the source select lists (orderId, total, customerName, customerId, orderCount).",
    "Query classes are named with the suffix Query (for example FindOrdersPlacedSinceQuery) because a static class cannot have a member with its own name; the query methods carry the names of the source queries.",
    "The string literal 'Chisel' is translated as N'Chisel'; the comparison follows the CI_AS collation of the database, as in the source.",
    "The schema placeholder appears only in the SQL text; the C# entity classes carry no table or mapping attributes, because Dapper does not use them.",
    "The non-nullable string properties are initialised to string.Empty so that nullable reference types produce no warning; the nullable City column is typed string?.",
    "Java int fields and Integer fields are mapped to C# int, BigDecimal to decimal and LocalDateTime to DateTime; the precision and length attributes have no counterpart in the C# entity classes."
  ]
}
```
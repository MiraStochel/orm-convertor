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
            SELECT DISTINCT c.[CustomerId], c.[Name], c.[City]
            FROM [{{schema}}].[Customers] AS c
            INNER JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
            WHERE o.[Total] >= 1000
            """;

        return connection.Query<Customer>(sql, new { }).ToList();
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
            SELECT DISTINCT p.[ProductId], p.[Name], p.[UnitPrice]
            FROM [{{schema}}].[OrderLines] AS l
            INNER JOIN [{{schema}}].[Products] AS p ON p.[ProductId] = l.[ProductId]
            WHERE l.[Quantity] >= 5
            """;

        return connection.Query<Product>(sql, new { }).ToList();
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
            SELECT DISTINCT c.[CustomerId], c.[Name], c.[City]
            FROM [{{schema}}].[Customers] AS c
            INNER JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
            WHERE o.[Total] < 500
            """;

        return connection.Query<Customer>(sql, new { }).ToList();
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
            SELECT DISTINCT c.[CustomerId], c.[Name], c.[City]
            FROM [{{schema}}].[Customers] AS c
            CROSS JOIN [{{schema}}].[OrderLines] AS l
            INNER JOIN [{{schema}}].[Orders] AS o ON o.[OrderId] = l.[OrderId]
            INNER JOIN [{{schema}}].[Products] AS p ON p.[ProductId] = l.[ProductId]
            WHERE o.[CustomerId] = c.[CustomerId]
              AND p.[Name] = N'Chisel'
            """;

        return connection.Query<Customer>(sql, new { }).ToList();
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
            SELECT o.[OrderId] AS [orderId], o.[Total] AS [total]
            FROM [{{schema}}].[Orders] AS o
            WHERE o.[PlacedAt] >= @since
            """;

        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query(sql, parameters).ToList();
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
            SELECT o.[OrderId] AS [orderId], c.[Name] AS [customerName]
            FROM [{{schema}}].[Orders] AS o
            INNER JOIN [{{schema}}].[Customers] AS c ON c.[CustomerId] = o.[CustomerId]
            WHERE o.[PlacedAt] = @placedAt
            """;

        var parameters = new DynamicParameters();
        parameters.Add("placedAt", placedAt, DbType.DateTime2);

        return connection.Query(sql, parameters).ToList();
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
            SELECT c.[CustomerId] AS [customerId],
                   CAST(COUNT(o.[OrderId]) AS BIGINT) AS [orderCount]
            FROM [{{schema}}].[Customers] AS c
            LEFT JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
            GROUP BY c.[CustomerId]
            """;

        return connection.Query(sql, new { }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The source query that selects an entity through a join returns each entity once, not once per matching join row. The four entity-returning queries (FindCustomersWithLargeOrders, FindProductsInBulkLines, FindCustomersWithSmallOrders, FindCustomersBuyingChisels) therefore use SELECT DISTINCT over the entity's columns; the primary key is among those columns, so distinct rows correspond one-to-one to distinct entities.",
    "The source has no ORDER BY, so no ORDER BY is added; the caller is assumed to compare the rows as a multiset.",
    "Entity classes carry only the columns of their tables. Collections (Customer.orders, Order.lines) are omitted; the ManyToOne references are represented by their foreign key columns (Order.CustomerId, OrderLine.OrderId, OrderLine.ProductId).",
    "Java Integer identifiers and foreign keys are mapped to int, because the columns are NOT NULL; Customer.City is nullable and is mapped to string?; Name is non-null and initialised to string.Empty.",
    "Implicit joins in the HQL paths (l.order.customer, l.product.name, o.customer.name) are written as INNER JOIN, since the foreign keys are NOT NULL and reference existing rows, so the result equals Hibernate's.",
    "The HQL 'join Order o on o.customer = c' is taken as an inner join with the ON condition o.CustomerId = c.CustomerId.",
    "FindCustomersBuyingChisels is a theta join ('from Customer c, OrderLine l' with conditions in WHERE); it is written as CROSS JOIN with the same conditions in WHERE, and with DISTINCT over the customer columns it yields the same customers.",
    "The literal 'Chisel' is written as N'Chisel'. The database collation SQL_Latin1_General_CP1_CI_AS applies to the comparison exactly as it would to the HQL literal.",
    "count(o) in HQL returns a Long, so orderCount is written as CAST(COUNT(o.OrderId) AS BIGINT) to produce a 64-bit value; with the LEFT JOIN a customer without orders gets 0.",
    "The DateTime parameters are bound with DynamicParameters and DbType.DateTime2 rather than with an anonymous object, because Dapper's default mapping of System.DateTime is SqlDbType.DateTime, which rounds the value to 1/300 second and could change equality and range comparisons on the datetime2(7) column.",
    "Queries that take no parameters pass an empty anonymous object, as the form new { } allows.",
    "Query classes are named with the suffix Query (for example FindCustomersWithLargeOrdersQuery), because a C# class cannot have the same name as a member of it.",
    "Projection queries return List<dynamic>; their columns are aliased with the aliases of the source select list (orderId, total, customerName, customerId, orderCount).",
    "Every table reference uses the placeholder [{{schema}}] inside SQL text, and the SQL is written as C# raw string literals."
  ]
}
```
FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int customerId { get; set; }
    public string name { get; set; } = string.Empty;
    public string? city { get; set; }
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace Shop;

public class Product
{
    public int productId { get; set; }
    public string name { get; set; } = string.Empty;
    public decimal unitPrice { get; set; }
}
```

FILE: Order.cs | CSharpEntity
```csharp
namespace Shop;

public class Order
{
    public int orderId { get; set; }
    public int customerId { get; set; }
    public DateTime placedAt { get; set; }
    public decimal total { get; set; }
}
```

FILE: OrderLine.cs | CSharpEntity
```csharp
namespace Shop;

public class OrderLine
{
    public int lineId { get; set; }
    public int orderId { get; set; }
    public int productId { get; set; }
    public int quantity { get; set; }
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
        const string sql = """
            SELECT DISTINCT
                c.CustomerId AS customerId,
                c.Name AS name,
                c.City AS city
            FROM [{{schema}}].[Customers] AS c
            INNER JOIN [{{schema}}].[Orders] AS o
                ON o.CustomerId = c.CustomerId
            WHERE o.Total >= 1000;
            """;

        return connection.Query<Customer>(sql).ToList();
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
        const string sql = """
            SELECT DISTINCT
                p.ProductId AS productId,
                p.Name AS name,
                p.UnitPrice AS unitPrice
            FROM [{{schema}}].[OrderLines] AS l
            INNER JOIN [{{schema}}].[Products] AS p
                ON p.ProductId = l.ProductId
            WHERE l.Quantity >= 5;
            """;

        return connection.Query<Product>(sql).ToList();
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
        const string sql = """
            SELECT DISTINCT
                c.CustomerId AS customerId,
                c.Name AS name,
                c.City AS city
            FROM [{{schema}}].[Customers] AS c
            INNER JOIN [{{schema}}].[Orders] AS o
                ON o.CustomerId = c.CustomerId
            WHERE o.Total < 500;
            """;

        return connection.Query<Customer>(sql).ToList();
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
        const string sql = """
            SELECT DISTINCT
                c.CustomerId AS customerId,
                c.Name AS name,
                c.City AS city
            FROM [{{schema}}].[Customers] AS c
            INNER JOIN [{{schema}}].[Orders] AS o
                ON o.CustomerId = c.CustomerId
            INNER JOIN [{{schema}}].[OrderLines] AS l
                ON l.OrderId = o.OrderId
            INNER JOIN [{{schema}}].[Products] AS p
                ON p.ProductId = l.ProductId
            WHERE p.Name = N'Chisel';
            """;

        return connection.Query<Customer>(sql).ToList();
    }
}
```

FILE: FindOrdersPlacedSince.cs | CSharpQuery
```csharp
using System.Data;
using System.Globalization;
using Dapper;

namespace Shop;

public static class FindOrdersPlacedSinceQuery
{
    public static List<dynamic> FindOrdersPlacedSince(IDbConnection connection, DateTime since)
    {
        const string sql = """
            SELECT
                o.OrderId AS orderId,
                o.Total AS total
            FROM [{{schema}}].[Orders] AS o
            WHERE o.PlacedAt >= CONVERT(datetime2(7), @since, 126);
            """;

        return connection.Query<dynamic>(
            sql,
            new
            {
                since = since.ToString(
                    "yyyy-MM-dd'T'HH:mm:ss.fffffff",
                    CultureInfo.InvariantCulture)
            }).ToList();
    }
}
```

FILE: FindOrdersPlacedAt.cs | CSharpQuery
```csharp
using System.Data;
using System.Globalization;
using Dapper;

namespace Shop;

public static class FindOrdersPlacedAtQuery
{
    public static List<dynamic> FindOrdersPlacedAt(IDbConnection connection, DateTime placedAt)
    {
        const string sql = """
            SELECT
                o.OrderId AS orderId,
                c.Name AS customerName
            FROM [{{schema}}].[Orders] AS o
            INNER JOIN [{{schema}}].[Customers] AS c
                ON c.CustomerId = o.CustomerId
            WHERE o.PlacedAt = CONVERT(datetime2(7), @placedAt, 126);
            """;

        return connection.Query<dynamic>(
            sql,
            new
            {
                placedAt = placedAt.ToString(
                    "yyyy-MM-dd'T'HH:mm:ss.fffffff",
                    CultureInfo.InvariantCulture)
            }).ToList();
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
        const string sql = """
            SELECT
                c.CustomerId AS customerId,
                COUNT_BIG(o.OrderId) AS orderCount
            FROM [{{schema}}].[Customers] AS c
            LEFT JOIN [{{schema}}].[Orders] AS o
                ON o.CustomerId = c.CustomerId
            GROUP BY c.CustomerId;
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "OpenAI GPT-5.2",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity properties retain the camelCase names of the Java fields where they correspond to scalar columns, and foreign-key associations are represented by their scalar foreign-key column properties so Dapper can materialize them.",
    "Association collections and navigation properties are not included in the Dapper entity classes because Dapper does not hydrate them and the translated queries select only scalar table columns.",
    "Hibernate ORM 7.4.5 deduplicates entity results selected through joins, so the entity-selecting queries use SELECT DISTINCT over the root entity columns.",
    "JPQL count returns a Java Long, so COUNT_BIG is used to return an Int64 value from SQL Server.",
    "DateTime parameters are formatted with invariant round-trip precision and converted to datetime2(7) in T-SQL to avoid Dapper's default DateTime parameter mapping losing 100-nanosecond precision.",
    "Each query class is named after its query with a Query suffix, while the public static query method retains the source query name."
  ]
}
```
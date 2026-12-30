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
            SELECT DISTINCT c.CustomerId, c.Name, c.City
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
            SELECT DISTINCT p.ProductId, p.Name, p.UnitPrice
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
            SELECT DISTINCT c.CustomerId, c.Name, c.City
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
            SELECT DISTINCT c.CustomerId, c.Name, c.City
            FROM [{{schema}}].[Customers] AS c
            INNER JOIN [{{schema}}].[Orders] AS o
                ON o.CustomerId = c.CustomerId
            INNER JOIN [{{schema}}].[OrderLines] AS l
                ON l.OrderId = o.OrderId
            INNER JOIN [{{schema}}].[Products] AS p
                ON p.ProductId = l.ProductId
            WHERE p.Name = 'Chisel';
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
            SELECT o.OrderId AS [orderId], o.Total AS [total]
            FROM [{{schema}}].[Orders] AS o
            WHERE o.PlacedAt >= CONVERT(datetime2(7), @since, 126);
            """;

        var parameters = new
        {
            since = since.ToString("yyyy-MM-ddTHH:mm:ss.fffffff", CultureInfo.InvariantCulture)
        };

        return connection.Query<dynamic>(sql, parameters).ToList();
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
            SELECT o.OrderId AS [orderId], c.Name AS [customerName]
            FROM [{{schema}}].[Orders] AS o
            INNER JOIN [{{schema}}].[Customers] AS c
                ON c.CustomerId = o.CustomerId
            WHERE o.PlacedAt = CONVERT(datetime2(7), @placedAt, 126);
            """;

        var parameters = new
        {
            placedAt = placedAt.ToString("yyyy-MM-ddTHH:mm:ss.fffffff", CultureInfo.InvariantCulture)
        };

        return connection.Query<dynamic>(sql, parameters).ToList();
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
            SELECT c.CustomerId AS [customerId],
                   COUNT_BIG(o.OrderId) AS [orderCount]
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
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes expose the table columns; collection-valued associations are omitted, and many-to-one associations are represented by their foreign-key columns.",
    "Input camelCase property names are retained because Dapper maps column names to properties case-insensitively with the stated default settings.",
    "Hibernate ORM 7.4.5.Final returns each selected entity once even when joins produce multiple matching rows, so the four entity-selecting queries use SELECT DISTINCT over the entity's columns to reproduce that result.",
    "DateTime parameters are formatted with seven fractional digits using the invariant culture and converted explicitly to datetime2(7) in T-SQL so that Dapper's default DateTime binding does not lose precision.",
    "COUNT_BIG is used for the JPQL count result so that the projected value has the Int64 type corresponding to Java Long.",
    "Query class names use a Query suffix because a C# member cannot have the same name as its enclosing class; query method names remain unchanged.",
    "The {{schema}} placeholder is enclosed in T-SQL square brackets for every table reference."
  ]
}
```
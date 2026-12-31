FILE: Customer.cs | CSharpEntity
```cs
namespace Shop;

public class Customer
{
    public int customerId { get; set; }
    public string name { get; set; } = string.Empty;
    public string? city { get; set; }
}
```
FILE: Product.cs | CSharpEntity
```cs
namespace Shop;

public class Product
{
    public int productId { get; set; }
    public string name { get; set; } = string.Empty;
    public decimal unitPrice { get; set; }
}
```
FILE: Order.cs | CSharpEntity
```cs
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
```cs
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
```cs
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomersWithLargeOrdersQuery
{
    public static List<Customer> FindCustomersWithLargeOrders(IDbConnection connection)
    {
        const string sql = """
            SELECT c.CustomerId, c.Name, c.City
            FROM {{schema}}.Customers AS c
            INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
            WHERE o.Total >= 1000
            """;

        return connection.Query<Customer>(sql).ToList();
    }
}
```
FILE: FindProductsInBulkLines.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Shop;

public static class FindProductsInBulkLinesQuery
{
    public static List<Product> FindProductsInBulkLines(IDbConnection connection)
    {
        const string sql = """
            SELECT p.ProductId, p.Name, p.UnitPrice
            FROM {{schema}}.OrderLines AS l
            INNER JOIN {{schema}}.Products AS p ON p.ProductId = l.ProductId
            WHERE l.Quantity >= 5
            """;

        return connection.Query<Product>(sql).ToList();
    }
}
```
FILE: FindCustomersWithSmallOrders.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomersWithSmallOrdersQuery
{
    public static List<Customer> FindCustomersWithSmallOrders(IDbConnection connection)
    {
        const string sql = """
            SELECT c.CustomerId, c.Name, c.City
            FROM {{schema}}.Customers AS c
            INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
            WHERE o.Total < 500
            """;

        return connection.Query<Customer>(sql).ToList();
    }
}
```
FILE: FindCustomersBuyingChisels.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomersBuyingChiselsQuery
{
    public static List<Customer> FindCustomersBuyingChisels(IDbConnection connection)
    {
        const string sql = """
            SELECT c.CustomerId, c.Name, c.City
            FROM {{schema}}.Customers AS c
            INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
            INNER JOIN {{schema}}.OrderLines AS l ON l.OrderId = o.OrderId
            INNER JOIN {{schema}}.Products AS p ON p.ProductId = l.ProductId
            WHERE p.Name = 'Chisel'
            """;

        return connection.Query<Customer>(sql).ToList();
    }
}
```
FILE: FindOrdersPlacedSince.cs | CSharpQuery
```cs
using Dapper;
using System.Data;
using System.Globalization;

namespace Shop;

public static class FindOrdersPlacedSinceQuery
{
    public static List<dynamic> FindOrdersPlacedSince(IDbConnection connection, DateTime since)
    {
        string sinceText = since.ToString("yyyy-MM-dd'T'HH:mm:ss.fffffff", CultureInfo.InvariantCulture);

        const string sql = """
            SELECT o.OrderId AS orderId, o.Total AS total
            FROM {{schema}}.Orders AS o
            WHERE o.PlacedAt >= CONVERT(datetime2(7), @since, 126)
            """;

        return connection.Query<dynamic>(sql, new { since = sinceText }).ToList();
    }
}
```
FILE: FindOrdersPlacedAt.cs | CSharpQuery
```cs
using Dapper;
using System.Data;
using System.Globalization;

namespace Shop;

public static class FindOrdersPlacedAtQuery
{
    public static List<dynamic> FindOrdersPlacedAt(IDbConnection connection, DateTime placedAt)
    {
        string placedAtText = placedAt.ToString("yyyy-MM-dd'T'HH:mm:ss.fffffff", CultureInfo.InvariantCulture);

        const string sql = """
            SELECT o.OrderId AS orderId, c.Name AS customerName
            FROM {{schema}}.Orders AS o
            INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId
            WHERE o.PlacedAt = CONVERT(datetime2(7), @placedAt, 126)
            """;

        return connection.Query<dynamic>(sql, new { placedAt = placedAtText }).ToList();
    }
}
```
FILE: FindOrderCountsPerCustomer.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrderCountsPerCustomerQuery
{
    public static List<dynamic> FindOrderCountsPerCustomer(IDbConnection connection)
    {
        const string sql = """
            SELECT c.CustomerId AS customerId, COUNT_BIG(o.OrderId) AS orderCount
            FROM {{schema}}.Customers AS c
            LEFT JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
            GROUP BY c.CustomerId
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
    "Association properties that do not correspond directly to scalar columns were flattened for Dapper: Order.customer became customerId, and OrderLine.order and OrderLine.product became orderId and productId; collection navigation properties were omitted.",
    "Java Integer and int values map to C# int, BigDecimal to decimal, LocalDateTime to DateTime, and nullable City to string?.",
    "HQL joins without an explicit left-join keyword are treated as inner joins, and duplicate rows from joins are retained because the queries do not use DISTINCT.",
    "count(o) returns a 64-bit count, so COUNT_BIG is used to produce an Int64 value.",
    "To preserve datetime2(7) fractional-second precision despite Dapper's default DateTime parameter type, the since and placedAt values are passed as invariant ISO-8601 strings and explicitly converted to datetime2(7) in T-SQL."
  ]
}
```
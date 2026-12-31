FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int customerId { get; set; }
    public string name { get; set; } = null!;
    public string? city { get; set; }
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace Shop;

public class Product
{
    public int productId { get; set; }
    public string name { get; set; } = null!;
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
            SELECT c.[CustomerId] AS [customerId],
                   c.[Name] AS [name],
                   c.[City] AS [city]
            FROM [{{schema}}].[Customers] AS c
            WHERE EXISTS (
                SELECT 1
                FROM [{{schema}}].[Orders] AS o
                WHERE o.[CustomerId] = c.[CustomerId]
                  AND o.[Total] >= 1000
            )
            """;

        return connection.Query<Customer>(sql, commandTimeout: 120).ToList();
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
            SELECT p.[ProductId] AS [productId],
                   p.[Name] AS [name],
                   p.[UnitPrice] AS [unitPrice]
            FROM [{{schema}}].[Products] AS p
            WHERE EXISTS (
                SELECT 1
                FROM [{{schema}}].[OrderLines] AS l
                WHERE l.[ProductId] = p.[ProductId]
                  AND l.[Quantity] >= 5
            )
            """;

        return connection.Query<Product>(sql, commandTimeout: 120).ToList();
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
            SELECT c.[CustomerId] AS [customerId],
                   c.[Name] AS [name],
                   c.[City] AS [city]
            FROM [{{schema}}].[Customers] AS c
            WHERE EXISTS (
                SELECT 1
                FROM [{{schema}}].[Orders] AS o
                WHERE o.[CustomerId] = c.[CustomerId]
                  AND o.[Total] < 500
            )
            """;

        return connection.Query<Customer>(sql, commandTimeout: 120).ToList();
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
            SELECT c.[CustomerId] AS [customerId],
                   c.[Name] AS [name],
                   c.[City] AS [city]
            FROM [{{schema}}].[Customers] AS c
            WHERE EXISTS (
                SELECT 1
                FROM [{{schema}}].[OrderLines] AS l
                INNER JOIN [{{schema}}].[Orders] AS o
                    ON o.[OrderId] = l.[OrderId]
                INNER JOIN [{{schema}}].[Products] AS p
                    ON p.[ProductId] = l.[ProductId]
                WHERE o.[CustomerId] = c.[CustomerId]
                  AND p.[Name] = N'Chisel'
            )
            """;

        return connection.Query<Customer>(sql, commandTimeout: 120).ToList();
    }
}
```

FILE: FindOrdersPlacedSince.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersPlacedSinceQuery
{
    public static List<dynamic> FindOrdersPlacedSince(IDbConnection connection, DateTime since)
    {
        const string sql = """
            SELECT o.[OrderId] AS [orderId],
                   o.[Total] AS [total]
            FROM [{{schema}}].[Orders] AS o
            WHERE o.[PlacedAt] >= @since
            """;

        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2, scale: 7);

        return connection.Query<dynamic>(sql, parameters, commandTimeout: 120).ToList();
    }
}
```

FILE: FindOrdersPlacedAt.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersPlacedAtQuery
{
    public static List<dynamic> FindOrdersPlacedAt(IDbConnection connection, DateTime placedAt)
    {
        const string sql = """
            SELECT o.[OrderId] AS [orderId],
                   c.[Name] AS [customerName]
            FROM [{{schema}}].[Orders] AS o
            INNER JOIN [{{schema}}].[Customers] AS c
                ON c.[CustomerId] = o.[CustomerId]
            WHERE o.[PlacedAt] = @placedAt
            """;

        var parameters = new DynamicParameters();
        parameters.Add("placedAt", placedAt, DbType.DateTime2, scale: 7);

        return connection.Query<dynamic>(sql, parameters, commandTimeout: 120).ToList();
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
            SELECT c.[CustomerId] AS [customerId],
                   COUNT_BIG(o.[OrderId]) AS [orderCount]
            FROM [{{schema}}].[Customers] AS c
            LEFT JOIN [{{schema}}].[Orders] AS o
                ON o.[CustomerId] = c.[CustomerId]
            GROUP BY c.[CustomerId]
            """;

        return connection.Query<dynamic>(sql, commandTimeout: 120).ToList();
    }
}
```

REPORT:
```json
{
  "model": "GPT-6 (Codex, exact build unavailable)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied workspace and project metadata, a working directory, shell and operating-system details, a date and time zone, filesystem and network permissions, previously approved command prefixes, tool and skill listings, and agent workflow instructions. I ignored that context for the translation."
  ],
  "assumptions": [
    "Hibernate 7.4.5.Final removes repeated references to the same entity from the result lists of all four entity queries. The SQL uses EXISTS to return each matching primary key once.",
    "The column-based entity requirement takes precedence over preserving Java navigation fields. Foreign keys appear as customerId, orderId and productId. Collection and object references are omitted.",
    "The DateTime arguments represent the same wall-clock values as the Java LocalDateTime arguments. Both parameters use DbType.DateTime2 with scale 7 to preserve the precision of PlacedAt.",
    "Row order is unspecified because none of the source queries has an ORDER BY clause.",
    "I did not compile or run the translation, as requested."
  ]
}
```
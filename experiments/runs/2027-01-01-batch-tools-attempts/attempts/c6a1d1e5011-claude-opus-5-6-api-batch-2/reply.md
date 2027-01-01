FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
    public string? City { get; set; }
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace Shop;

public class Product
{
    public int ProductId { get; set; }
    public string Name { get; set; } = null!;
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
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersWithLargeOrdersQuery
{
    // Hibernate returns each selected entity once, however many joined rows match.
    private const string Sql = """
        SELECT c.[CustomerId], c.[Name], c.[City]
        FROM [{{schema}}].[Customers] AS c
        WHERE EXISTS (
            SELECT 1
            FROM [{{schema}}].[Orders] AS o
            WHERE o.[CustomerId] = c.[CustomerId]
              AND o.[Total] >= 1000)
        """;

    public static List<Customer> FindCustomersWithLargeOrders(IDbConnection connection)
    {
        return connection.Query<Customer>(Sql).AsList();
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
    // Hibernate returns each selected entity once, however many joined rows match.
    private const string Sql = """
        SELECT p.[ProductId], p.[Name], p.[UnitPrice]
        FROM [{{schema}}].[Products] AS p
        WHERE EXISTS (
            SELECT 1
            FROM [{{schema}}].[OrderLines] AS l
            WHERE l.[ProductId] = p.[ProductId]
              AND l.[Quantity] >= 5)
        """;

    public static List<Product> FindProductsInBulkLines(IDbConnection connection)
    {
        return connection.Query<Product>(Sql).AsList();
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
    // Hibernate returns each selected entity once, however many joined rows match.
    private const string Sql = """
        SELECT c.[CustomerId], c.[Name], c.[City]
        FROM [{{schema}}].[Customers] AS c
        WHERE EXISTS (
            SELECT 1
            FROM [{{schema}}].[Orders] AS o
            WHERE o.[CustomerId] = c.[CustomerId]
              AND o.[Total] < 500)
        """;

    public static List<Customer> FindCustomersWithSmallOrders(IDbConnection connection)
    {
        return connection.Query<Customer>(Sql).AsList();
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
    // Hibernate returns each selected entity once, however many joined rows match.
    private const string Sql = """
        SELECT c.[CustomerId], c.[Name], c.[City]
        FROM [{{schema}}].[Customers] AS c
        WHERE EXISTS (
            SELECT 1
            FROM [{{schema}}].[OrderLines] AS l
            INNER JOIN [{{schema}}].[Orders] AS o ON o.[OrderId] = l.[OrderId]
            INNER JOIN [{{schema}}].[Products] AS p ON p.[ProductId] = l.[ProductId]
            WHERE o.[CustomerId] = c.[CustomerId]
              AND p.[Name] = N'Chisel')
        """;

    public static List<Customer> FindCustomersBuyingChisels(IDbConnection connection)
    {
        return connection.Query<Customer>(Sql).AsList();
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
    private const string Sql = """
        SELECT o.[OrderId] AS [orderId], o.[Total] AS [total]
        FROM [{{schema}}].[Orders] AS o
        WHERE o.[PlacedAt] >= @since
        """;

    public static List<dynamic> FindOrdersPlacedSince(IDbConnection connection, DateTime since)
    {
        // Dapper sends a DateTime as datetime by default; the column is datetime2(7).
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);
        return connection.Query<dynamic>(Sql, parameters).AsList();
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
    private const string Sql = """
        SELECT o.[OrderId] AS [orderId], c.[Name] AS [customerName]
        FROM [{{schema}}].[Orders] AS o
        INNER JOIN [{{schema}}].[Customers] AS c ON c.[CustomerId] = o.[CustomerId]
        WHERE o.[PlacedAt] = @placedAt
        """;

    public static List<dynamic> FindOrdersPlacedAt(IDbConnection connection, DateTime placedAt)
    {
        // Dapper sends a DateTime as datetime by default; the column is datetime2(7).
        var parameters = new DynamicParameters();
        parameters.Add("placedAt", placedAt, DbType.DateTime2);
        return connection.Query<dynamic>(Sql, parameters).AsList();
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
    private const string Sql = """
        SELECT c.[CustomerId] AS [customerId], COUNT_BIG(o.[OrderId]) AS [orderCount]
        FROM [{{schema}}].[Customers] AS c
        LEFT JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
        GROUP BY c.[CustomerId]
        """;

    public static List<dynamic> FindOrderCountsPerCustomer(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The four queries that select an entity through a join return each entity once: Hibernate removes the duplicates from the result list of such a query. A first version with plain joins, which kept the duplicates, differed from the source in the check; the joins were therefore written as EXISTS, and the check then reported the same rows for all seven queries.",
    "The source queries have no ORDER BY, so the order of the rows is taken as unspecified and none was added.",
    "The DateTime parameters are sent explicitly as DbType.DateTime2, because Dapper sends a DateTime as datetime by default, which would round the value compared with the datetime2(7) column.",
    "count(o) is a Long in Hibernate, so it is translated to COUNT_BIG over the primary key of Orders, which yields a long and 0 for customers without orders.",
    "The entity classes hold the columns only: the associations Order.customer, OrderLine.order and OrderLine.product are represented by the foreign key properties CustomerId, OrderId and ProductId, and the collections Customer.orders and Order.lines are left out, because Dapper does not load associations by itself and no query returns them.",
    "Property names are written in PascalCase after the columns; the aliases of the projections keep the spelling of the source."
  ]
}
```
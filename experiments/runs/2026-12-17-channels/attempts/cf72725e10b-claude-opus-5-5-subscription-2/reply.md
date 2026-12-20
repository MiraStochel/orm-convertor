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
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersWithLargeOrdersQuery
{
    public static List<Customer> FindCustomersWithLargeOrders(IDbConnection connection)
    {
        const string sql = """
            SELECT c.[CustomerId], c.[Name], c.[City]
            FROM [{{schema}}].[Customers] AS c
            INNER JOIN [{{schema}}].[Orders] AS o
                ON o.[CustomerId] = c.[CustomerId]
            WHERE o.[Total] >= 1000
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
            SELECT p.[ProductId], p.[Name], p.[UnitPrice]
            FROM [{{schema}}].[OrderLines] AS l
            INNER JOIN [{{schema}}].[Products] AS p
                ON p.[ProductId] = l.[ProductId]
            WHERE l.[Quantity] >= 5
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
            SELECT c.[CustomerId], c.[Name], c.[City]
            FROM [{{schema}}].[Customers] AS c
            INNER JOIN [{{schema}}].[Orders] AS o
                ON o.[CustomerId] = c.[CustomerId]
            WHERE o.[Total] < 500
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
            SELECT c.[CustomerId], c.[Name], c.[City]
            FROM [{{schema}}].[Customers] AS c
            CROSS JOIN [{{schema}}].[OrderLines] AS l
            INNER JOIN [{{schema}}].[Orders] AS o
                ON o.[OrderId] = l.[OrderId]
            INNER JOIN [{{schema}}].[Products] AS p
                ON p.[ProductId] = l.[ProductId]
            WHERE o.[CustomerId] = c.[CustomerId]
              AND p.[Name] = N'Chisel'
            """;

        return connection.Query<Customer>(sql).ToList();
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
            SELECT o.[OrderId] AS [orderId], o.[Total] AS [total]
            FROM [{{schema}}].[Orders] AS o
            WHERE o.[PlacedAt] >= @since
            """;

        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<dynamic>(sql, parameters).ToList();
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
            SELECT o.[OrderId] AS [orderId], c.[Name] AS [customerName]
            FROM [{{schema}}].[Orders] AS o
            INNER JOIN [{{schema}}].[Customers] AS c
                ON c.[CustomerId] = o.[CustomerId]
            WHERE o.[PlacedAt] = @placedAt
            """;

        var parameters = new DynamicParameters();
        parameters.Add("placedAt", placedAt, DbType.DateTime2);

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
            SELECT c.[CustomerId] AS [customerId], COUNT_BIG(o.[OrderId]) AS [orderCount]
            FROM [{{schema}}].[Customers] AS c
            LEFT JOIN [{{schema}}].[Orders] AS o
                ON o.[CustomerId] = c.[CustomerId]
            GROUP BY c.[CustomerId]
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a system context entry ('userEmail') carrying the user's account email address; it was ignored and not used in the translation (the address itself is not repeated here because it is marked as private).",
    "The interface supplied environment information (working directory, platform, shell, OS version, date, model identity); only the model identity was used, to fill in the 'model' field of this report."
  ],
  "assumptions": [
    "Entity property names follow the column names in PascalCase (CustomerId, Name, City, ...), which is the C# spelling of the Java field names (customerId, name, city, ...); Dapper matches columns to properties case-insensitively, so the mapping is the same either way.",
    "Navigation members (Customer.orders, Order.customer, Order.lines, OrderLine.order, OrderLine.product) are not translated as object references; the many-to-one associations are represented by their foreign-key columns (Order.CustomerId, OrderLine.OrderId, OrderLine.ProductId) and the one-to-many collections are omitted, since Dapper has no association mapping and the entities are named and typed after the columns they read.",
    "Non-nullable columns map to non-nullable C# types (int, decimal, DateTime, string initialised to string.Empty); the nullable City column maps to string?. The Java wrapper type Integer for primary keys becomes int because the columns are NOT NULL.",
    "Hibernate 7 does not de-duplicate entity results of plain (non-fetch) joins, so the entity queries return one row per joined row, duplicates included; no DISTINCT is added.",
    "Implicit path joins (l.order.customer, l.product.name, o.customer.name) are translated as inner joins, as Hibernate does; l.order.customer = c compares the Orders.CustomerId foreign key without joining Customers a second time.",
    "count(o) is translated as COUNT_BIG(o.OrderId), matching Hibernate's SQL Server rendering of count and its Long result type; customers without orders get 0.",
    "The DateTime parameters since and placedAt are bound explicitly as DbType.DateTime2 via DynamicParameters (instead of an anonymous object, which Dapper would bind as DbType.DateTime with reduced precision), so that comparisons against the datetime2(7) column behave as with Hibernate's LocalDateTime binding.",
    "Projection queries return List<dynamic> whose member names are exactly the aliases of the source select list (orderId, total, customerName, customerId, orderCount), with the same casing.",
    "Static query classes are named <QueryName>Query because a C# method cannot have the same name as its enclosing class; the methods carry the query names.",
    "No query defines an ORDER BY, so row order is unspecified, as in the source; rows are expected to be compared without regard to order.",
    "The string literal 'Chisel' is written as N'Chisel' to match the NVARCHAR column type; for this ASCII value the result is the same as with a non-Unicode literal."
  ]
}
```
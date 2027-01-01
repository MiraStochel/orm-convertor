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
using System;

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
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersWithLargeOrdersQuery
{
    // Hibernate returns each selected entity once, however many orders match.
    private const string Sql = """
        SELECT c.[CustomerId], c.[Name], c.[City]
        FROM [{{schema}}].[Customers] AS c
        WHERE EXISTS (
            SELECT 1
            FROM [{{schema}}].[Orders] AS o
            WHERE o.[CustomerId] = c.[CustomerId]
              AND o.[Total] >= 1000
        )
        """;

    public static List<Customer> FindCustomersWithLargeOrders(IDbConnection connection)
    {
        return connection.Query<Customer>(Sql).AsList();
    }
}
```

FILE: FindProductsInBulkLines.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsInBulkLinesQuery
{
    // Hibernate returns each selected entity once, however many lines match.
    private const string Sql = """
        SELECT p.[ProductId], p.[Name], p.[UnitPrice]
        FROM [{{schema}}].[Products] AS p
        WHERE EXISTS (
            SELECT 1
            FROM [{{schema}}].[OrderLines] AS l
            WHERE l.[ProductId] = p.[ProductId]
              AND l.[Quantity] >= 5
        )
        """;

    public static List<Product> FindProductsInBulkLines(IDbConnection connection)
    {
        return connection.Query<Product>(Sql).AsList();
    }
}
```

FILE: FindCustomersWithSmallOrders.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersWithSmallOrdersQuery
{
    // Hibernate returns each selected entity once, however many orders match.
    private const string Sql = """
        SELECT c.[CustomerId], c.[Name], c.[City]
        FROM [{{schema}}].[Customers] AS c
        WHERE EXISTS (
            SELECT 1
            FROM [{{schema}}].[Orders] AS o
            WHERE o.[CustomerId] = c.[CustomerId]
              AND o.[Total] < 500
        )
        """;

    public static List<Customer> FindCustomersWithSmallOrders(IDbConnection connection)
    {
        return connection.Query<Customer>(Sql).AsList();
    }
}
```

FILE: FindCustomersBuyingChisels.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersBuyingChiselsQuery
{
    // Hibernate returns each selected entity once, however many lines match.
    private const string Sql = """
        SELECT c.[CustomerId], c.[Name], c.[City]
        FROM [{{schema}}].[Customers] AS c
        WHERE EXISTS (
            SELECT 1
            FROM [{{schema}}].[OrderLines] AS l
            INNER JOIN [{{schema}}].[Orders] AS o ON o.[OrderId] = l.[OrderId]
            INNER JOIN [{{schema}}].[Products] AS p ON p.[ProductId] = l.[ProductId]
            WHERE o.[CustomerId] = c.[CustomerId]
              AND p.[Name] = N'Chisel'
        )
        """;

    public static List<Customer> FindCustomersBuyingChisels(IDbConnection connection)
    {
        return connection.Query<Customer>(Sql).AsList();
    }
}
```

FILE: FindOrdersPlacedSince.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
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
        // Sent as datetime2: the default datetime would round the value to 1/300 s.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<dynamic>(Sql, parameters).AsList();
    }
}
```

FILE: FindOrdersPlacedAt.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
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
        // Sent as datetime2: the default datetime would round the value to 1/300 s.
        var parameters = new DynamicParameters();
        parameters.Add("placedAt", placedAt, DbType.DateTime2);

        return connection.Query<dynamic>(Sql, parameters).AsList();
    }
}
```

FILE: FindOrderCountsPerCustomer.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderCountsPerCustomerQuery
{
    // COUNT_BIG yields a 64-bit value, as HQL count() yields a Long.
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
    "Hibernate ORM 6 and later removes duplicate entity instances in memory from the result list of a query that selects a single entity, also when the duplicates come from a plain join, an entity join or a cross join without fetch. This is from my knowledge of Hibernate and was not verified by running it. The four entity queries therefore return each entity once, written with EXISTS instead of a join.",
    "No source query has an ORDER BY, so the row order is unspecified and the translation adds none.",
    "The entity classes hold only properties that read columns. The associations Order.customer, OrderLine.order and OrderLine.product are represented by the foreign key columns CustomerId, OrderId and ProductId; the collections Customer.orders and Order.lines are left out, because no query fetches them and Dapper does not load them.",
    "Property names are the Java names in Pascal case, which equal the column names.",
    "The DateTime parameters are passed explicitly as DbType.DateTime2, because the default datetime parameter would lose precision against the DATETIME2(7) column.",
    "HQL count() returns a Long, so orderCount is computed with COUNT_BIG and arrives as a 64-bit integer.",
    "Each query class carries the suffix Query, because a C# method cannot have the same name as its enclosing class; the method and the file keep the name of the source query.",
    "The string literal 'Chisel' is written as N'Chisel' to match the NVARCHAR column; the comparison follows the collation of the column as in the source."
  ]
}
```
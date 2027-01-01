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
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomersWithLargeOrdersQuery
{
    public static List<Customer> FindCustomersWithLargeOrders(IDbConnection connection)
    {
        // The source returns each customer once, however many orders match.
        const string sql = """
            SELECT c.[CustomerId], c.[Name], c.[City]
            FROM [{{schema}}].[Customers] AS c
            WHERE EXISTS (
                SELECT 1
                FROM [{{schema}}].[Orders] AS o
                WHERE o.[CustomerId] = c.[CustomerId]
                  AND o.[Total] >= 1000
            )
            """;

        return connection.Query<Customer>(sql).ToList();
    }
}
```

FILE: FindProductsInBulkLines.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindProductsInBulkLinesQuery
{
    public static List<Product> FindProductsInBulkLines(IDbConnection connection)
    {
        // The source returns each product once, however many lines match.
        const string sql = """
            SELECT p.[ProductId], p.[Name], p.[UnitPrice]
            FROM [{{schema}}].[Products] AS p
            WHERE EXISTS (
                SELECT 1
                FROM [{{schema}}].[OrderLines] AS l
                WHERE l.[ProductId] = p.[ProductId]
                  AND l.[Quantity] >= 5
            )
            """;

        return connection.Query<Product>(sql).ToList();
    }
}
```

FILE: FindCustomersWithSmallOrders.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomersWithSmallOrdersQuery
{
    public static List<Customer> FindCustomersWithSmallOrders(IDbConnection connection)
    {
        // The source returns each customer once, however many orders match.
        const string sql = """
            SELECT c.[CustomerId], c.[Name], c.[City]
            FROM [{{schema}}].[Customers] AS c
            WHERE EXISTS (
                SELECT 1
                FROM [{{schema}}].[Orders] AS o
                WHERE o.[CustomerId] = c.[CustomerId]
                  AND o.[Total] < 500
            )
            """;

        return connection.Query<Customer>(sql).ToList();
    }
}
```

FILE: FindCustomersBuyingChisels.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomersBuyingChiselsQuery
{
    public static List<Customer> FindCustomersBuyingChisels(IDbConnection connection)
    {
        // The source returns each customer once, however many lines match.
        const string sql = """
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

        return connection.Query<Customer>(sql).ToList();
    }
}
```

FILE: FindOrdersPlacedSince.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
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

        // Dapper sends a DateTime as datetime by default; the column is datetime2(7).
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<dynamic>(sql, parameters).ToList();
    }
}
```

FILE: FindOrdersPlacedAt.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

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

        // Dapper sends a DateTime as datetime by default; the column is datetime2(7).
        var parameters = new DynamicParameters();
        parameters.Add("placedAt", placedAt, DbType.DateTime2);

        return connection.Query<dynamic>(sql, parameters).ToList();
    }
}
```

FILE: FindOrderCountsPerCustomer.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrderCountsPerCustomerQuery
{
    public static List<dynamic> FindOrderCountsPerCustomer(IDbConnection connection)
    {
        const string sql = """
            SELECT c.[CustomerId] AS [customerId], COUNT_BIG(o.[OrderId]) AS [orderCount]
            FROM [{{schema}}].[Customers] AS c
            LEFT JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
            GROUP BY c.[CustomerId]
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (made by Anthropic; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The four queries that select an entity return each entity once, even when several joined rows match. A first version with plain joins, which repeats the entity per matching row, differed from the source in the check; the EXISTS form agreed.",
    "No source query has an ORDER BY, so the order of the rows is taken as unspecified.",
    "The associations (Customer.orders, Order.customer, Order.lines, OrderLine.order, OrderLine.product) are not carried over as navigation properties, because Dapper does not load them by itself; the foreign keys are mapped as the scalar properties Order.CustomerId, OrderLine.OrderId and OrderLine.ProductId.",
    "Property names are written in PascalCase after the columns; the projection members keep the exact aliases of the source select lists.",
    "The DateTime parameters are sent explicitly as DbType.DateTime2, because Dapper's default datetime type would lose precision against the DATETIME2(7) column.",
    "count(o) is translated as COUNT_BIG over the order key, so customers without orders count 0 and the result is a 64-bit integer as in Hibernate.",
    "The query classes carry the suffix Query, because a C# class cannot contain a method with its own name; the methods carry the names of the source queries."
  ]
}
```
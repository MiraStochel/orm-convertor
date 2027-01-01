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
    private const string Sql = """
        SELECT DISTINCT c.[CustomerId], c.[Name], c.[City]
        FROM [{{schema}}].[Customers] AS c
        INNER JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
        WHERE o.[Total] >= 1000
        """;

    public static List<Customer> FindCustomersWithLargeOrders(IDbConnection connection)
    {
        return connection.Query<Customer>(Sql).ToList();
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
    private const string Sql = """
        SELECT DISTINCT p.[ProductId], p.[Name], p.[UnitPrice]
        FROM [{{schema}}].[OrderLines] AS l
        INNER JOIN [{{schema}}].[Products] AS p ON p.[ProductId] = l.[ProductId]
        WHERE l.[Quantity] >= 5
        """;

    public static List<Product> FindProductsInBulkLines(IDbConnection connection)
    {
        return connection.Query<Product>(Sql).ToList();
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
    private const string Sql = """
        SELECT DISTINCT c.[CustomerId], c.[Name], c.[City]
        FROM [{{schema}}].[Customers] AS c
        INNER JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
        WHERE o.[Total] < 500
        """;

    public static List<Customer> FindCustomersWithSmallOrders(IDbConnection connection)
    {
        return connection.Query<Customer>(Sql).ToList();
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
    private const string Sql = """
        SELECT DISTINCT c.[CustomerId], c.[Name], c.[City]
        FROM [{{schema}}].[OrderLines] AS l
        INNER JOIN [{{schema}}].[Orders] AS o ON o.[OrderId] = l.[OrderId]
        INNER JOIN [{{schema}}].[Customers] AS c ON c.[CustomerId] = o.[CustomerId]
        INNER JOIN [{{schema}}].[Products] AS p ON p.[ProductId] = l.[ProductId]
        WHERE p.[Name] = N'Chisel'
        """;

    public static List<Customer> FindCustomersBuyingChisels(IDbConnection connection)
    {
        return connection.Query<Customer>(Sql).ToList();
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
    private const string Sql = """
        SELECT o.[OrderId] AS [orderId], o.[Total] AS [total]
        FROM [{{schema}}].[Orders] AS o
        WHERE o.[PlacedAt] >= @since
        """;

    public static List<dynamic> FindOrdersPlacedSince(IDbConnection connection, DateTime since)
    {
        // Bound as datetime2: the legacy datetime type would round the value to 1/300 s.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);
        return connection.Query<dynamic>(Sql, parameters).ToList();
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
    private const string Sql = """
        SELECT o.[OrderId] AS [orderId], c.[Name] AS [customerName]
        FROM [{{schema}}].[Orders] AS o
        INNER JOIN [{{schema}}].[Customers] AS c ON c.[CustomerId] = o.[CustomerId]
        WHERE o.[PlacedAt] = @placedAt
        """;

    public static List<dynamic> FindOrdersPlacedAt(IDbConnection connection, DateTime placedAt)
    {
        // Bound as datetime2: the legacy datetime type would round the value to 1/300 s.
        var parameters = new DynamicParameters();
        parameters.Add("placedAt", placedAt, DbType.DateTime2);
        return connection.Query<dynamic>(Sql, parameters).ToList();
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
    private const string Sql = """
        SELECT c.[CustomerId] AS [customerId], COUNT_BIG(o.[OrderId]) AS [orderCount]
        FROM [{{schema}}].[Customers] AS c
        LEFT JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
        GROUP BY c.[CustomerId]
        """;

    public static List<dynamic> FindOrderCountsPerCustomer(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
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
    "The four queries that select an entity use SELECT DISTINCT. A first version without DISTINCT, which returned one row per matching join row, differed from the source in the check; with DISTINCT all four agree. I conclude that the source returns each selected entity once. The selected columns include the primary key, so DISTINCT removes only repeats of the same entity.",
    "The associations of the source (Customer.orders, Order.customer, Order.lines, OrderLine.order, OrderLine.product) are not carried over as navigation properties, because Dapper does not load them and the task asks for properties named after columns. The foreign keys appear as the scalar properties CustomerId, OrderId and ProductId.",
    "Property names are the PascalCase column names, so that Dapper maps them without configuration; the projections keep the aliases of the source as they are written.",
    "The DateTime parameters are bound explicitly as DbType.DateTime2, so that comparisons with the DATETIME2(7) column keep the full precision.",
    "count(o) is translated to COUNT_BIG over the primary key of Orders, so that the count is a 64-bit integer like the Long of the source and is 0 for customers without orders.",
    "No source query has an ORDER BY, so the order of the rows is taken as unspecified.",
    "Each query class carries the suffix Query, because a C# method cannot have the name of its enclosing class; the method keeps the name of the source query."
  ]
}
```
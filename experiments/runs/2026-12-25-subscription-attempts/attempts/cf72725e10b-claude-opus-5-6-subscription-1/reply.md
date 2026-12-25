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
    // DISTINCT: Hibernate returns each selected entity once, although the join repeats it.
    private const string Sql = """
        SELECT DISTINCT c.[CustomerId], c.[Name], c.[City]
        FROM [{{schema}}].[Customers] AS c
        INNER JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
        WHERE o.[Total] >= 1000;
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
    // DISTINCT: Hibernate returns each selected entity once, although the join repeats it.
    private const string Sql = """
        SELECT DISTINCT p.[ProductId], p.[Name], p.[UnitPrice]
        FROM [{{schema}}].[OrderLines] AS l
        INNER JOIN [{{schema}}].[Products] AS p ON p.[ProductId] = l.[ProductId]
        WHERE l.[Quantity] >= 5;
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
    // DISTINCT: Hibernate returns each selected entity once, although the join repeats it.
    private const string Sql = """
        SELECT DISTINCT c.[CustomerId], c.[Name], c.[City]
        FROM [{{schema}}].[Customers] AS c
        INNER JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
        WHERE o.[Total] < 500;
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
    // DISTINCT: Hibernate returns each selected entity once, although the join repeats it.
    private const string Sql = """
        SELECT DISTINCT c.[CustomerId], c.[Name], c.[City]
        FROM [{{schema}}].[Customers] AS c
        INNER JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
        INNER JOIN [{{schema}}].[OrderLines] AS l ON l.[OrderId] = o.[OrderId]
        INNER JOIN [{{schema}}].[Products] AS p ON p.[ProductId] = l.[ProductId]
        WHERE p.[Name] = N'Chisel';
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
        WHERE o.[PlacedAt] >= @since;
        """;

    public static List<dynamic> FindOrdersPlacedSince(IDbConnection connection, DateTime since)
    {
        // Dapper sends a DateTime as DATETIME by default, which rounds it; the column is DATETIME2(7).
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
        WHERE o.[PlacedAt] = @placedAt;
        """;

    public static List<dynamic> FindOrdersPlacedAt(IDbConnection connection, DateTime placedAt)
    {
        // Dapper sends a DateTime as DATETIME by default, which rounds it; the column is DATETIME2(7).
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
    // COUNT_BIG: HQL count() returns a 64-bit integer.
    private const string Sql = """
        SELECT c.[CustomerId] AS [customerId], COUNT_BIG(o.[OrderId]) AS [orderCount]
        FROM [{{schema}}].[Customers] AS c
        LEFT JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
        GROUP BY c.[CustomerId];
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address; it was ignored and not used in the translation.",
    "The interface supplied a system prompt with general agent instructions and environment details (working directory, platform, shell, operating system, model name, current date); only the model name was used, for this report."
  ],
  "assumptions": [
    "Hibernate ORM 7 removes duplicate entity references in memory when a query selects a single entity, also for joins without fetch. The four entity queries therefore use SELECT DISTINCT; as the primary key is among the selected columns, this returns each entity exactly once. This rests on knowledge of Hibernate's behaviour and was not verified by running it.",
    "The projection queries keep every row, because Hibernate does not remove duplicates from them.",
    "No source query has an ORDER BY, so the order of the rows is taken as unspecified.",
    "DateTime parameters are sent explicitly as DbType.DateTime2, because Dapper's default DbType.DateTime rounds the value and would change comparisons with the DATETIME2(7) column.",
    "count(o) returns a Long in Hibernate, so COUNT_BIG is used and orderCount is a long in C#.",
    "The entity classes hold one property per table column, in PascalCase like the columns. The associations of the source (Customer.orders, Order.customer, Order.lines, OrderLine.order, OrderLine.product) are not carried over as navigation properties, since Dapper does not fill them; the foreign keys appear as the scalar properties CustomerId, OrderId and ProductId.",
    "Each query method carries the name of its source query; its class has the suffix Query, because a C# member cannot have the same name as its enclosing class.",
    "The implicit joins l.order, l.product and o.customer are written as inner joins, which is equivalent because the foreign keys are NOT NULL and enforced.",
    "The code was not compiled or run."
  ]
}
```
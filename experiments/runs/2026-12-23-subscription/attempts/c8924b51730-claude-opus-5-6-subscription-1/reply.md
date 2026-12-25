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
    // Hibernate returns each selected entity once, so the join is written as a semi-join.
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
    // Hibernate returns each selected entity once, so the join is written as a semi-join.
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
    // Hibernate returns each selected entity once, so the join is written as a semi-join.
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
    // Hibernate returns each selected entity once, so the joins are written as a semi-join.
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
        // Dapper sends a DateTime as DATETIME by default, which would round the value;
        // the column is DATETIME2(7).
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
        // Dapper sends a DateTime as DATETIME by default, which would round the value;
        // the column is DATETIME2(7).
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
    // COUNT_BIG returns BIGINT, matching the Long that HQL count() returns.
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface (a Claude Agent SDK / Claude Code system prompt) supplied general agent instructions, including a note on output speed and time estimates; not used for the translation.",
    "The interface supplied the e-mail address of the user's account; ignored and not reproduced here.",
    "The interface supplied environment details (working directory, operating system, shell, current date, model name); ignored, except that the model name was used for this report."
  ],
  "assumptions": [
    "Hibernate ORM 7 removes duplicate entity instances in memory when a query with joins or several roots selects a single entity, even without 'distinct' or a fetch join. The four entity queries therefore return each Customer or Product once, written with EXISTS. This rests on my knowledge of Hibernate's result handling and was not verified by running it.",
    "No source query has an ORDER BY, so row order is taken as unspecified and none was added.",
    "The entity classes hold only the columns of their tables: the many-to-one associations became the foreign key properties CustomerId, OrderId and ProductId, and the collections Customer.orders and Order.lines were left out, because no query returns them and Dapper does not load associations.",
    "Entity property names are the column names in PascalCase; Java field names such as customerId differ from them only in the case of the first letter.",
    "Projection members keep the exact spelling of the HQL aliases (orderId, total, customerName, customerId, orderCount).",
    "The DateTime parameters are bound as DbType.DateTime2 through DynamicParameters, because Dapper's default DbType.DateTime would round them to the precision of DATETIME and change comparisons with the DATETIME2(7) column.",
    "count(o) is translated as COUNT_BIG(o.[OrderId]), so the value is a 64-bit integer like the Long Hibernate returns, and 0 for a customer without orders.",
    "Each query class is named after its query with the suffix 'Query', because C# does not allow a method to have the name of its enclosing class; the method and the file carry the unchanged query name.",
    "The placeholder {{schema}} is written inside square brackets in non-interpolated raw string literals and is assumed to be replaced by a plain schema name without brackets."
  ]
}
```
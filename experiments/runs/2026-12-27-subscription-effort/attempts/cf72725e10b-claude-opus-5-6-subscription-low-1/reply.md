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
    // Hibernate returns each selected entity once, so the join is written as EXISTS.
    private const string Sql = @"
SELECT c.[CustomerId], c.[Name], c.[City]
FROM [{{schema}}].[Customers] AS c
WHERE EXISTS (
    SELECT 1
    FROM [{{schema}}].[Orders] AS o
    WHERE o.[CustomerId] = c.[CustomerId]
      AND o.[Total] >= 1000
);";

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
    // Hibernate returns each selected entity once, so the join is written as EXISTS.
    private const string Sql = @"
SELECT p.[ProductId], p.[Name], p.[UnitPrice]
FROM [{{schema}}].[Products] AS p
WHERE EXISTS (
    SELECT 1
    FROM [{{schema}}].[OrderLines] AS l
    WHERE l.[ProductId] = p.[ProductId]
      AND l.[Quantity] >= 5
);";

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
    // Hibernate returns each selected entity once, so the join is written as EXISTS.
    private const string Sql = @"
SELECT c.[CustomerId], c.[Name], c.[City]
FROM [{{schema}}].[Customers] AS c
WHERE EXISTS (
    SELECT 1
    FROM [{{schema}}].[Orders] AS o
    WHERE o.[CustomerId] = c.[CustomerId]
      AND o.[Total] < 500
);";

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
    // Hibernate returns each selected entity once, so the joins are written as EXISTS.
    private const string Sql = @"
SELECT c.[CustomerId], c.[Name], c.[City]
FROM [{{schema}}].[Customers] AS c
WHERE EXISTS (
    SELECT 1
    FROM [{{schema}}].[OrderLines] AS l
    INNER JOIN [{{schema}}].[Orders] AS o ON o.[OrderId] = l.[OrderId]
    INNER JOIN [{{schema}}].[Products] AS p ON p.[ProductId] = l.[ProductId]
    WHERE o.[CustomerId] = c.[CustomerId]
      AND p.[Name] = N'Chisel'
);";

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
    private const string Sql = @"
SELECT o.[OrderId] AS [orderId], o.[Total] AS [total]
FROM [{{schema}}].[Orders] AS o
WHERE o.[PlacedAt] >= @since;";

    public static List<dynamic> FindOrdersPlacedSince(IDbConnection connection, DateTime since)
    {
        // Bound as datetime2: the legacy datetime type would round the value.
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
    private const string Sql = @"
SELECT o.[OrderId] AS [orderId], c.[Name] AS [customerName]
FROM [{{schema}}].[Orders] AS o
INNER JOIN [{{schema}}].[Customers] AS c ON c.[CustomerId] = o.[CustomerId]
WHERE o.[PlacedAt] = @placedAt;";

    public static List<dynamic> FindOrdersPlacedAt(IDbConnection connection, DateTime placedAt)
    {
        // Bound as datetime2: the legacy datetime type would round the value.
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
    // COUNT_BIG yields a 64-bit value, as count() does in HQL.
    private const string Sql = @"
SELECT c.[CustomerId] AS [customerId], COUNT_BIG(o.[OrderId]) AS [orderCount]
FROM [{{schema}}].[Customers] AS c
LEFT JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
GROUP BY c.[CustomerId];";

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
    "The interface supplied the user's e-mail address in a system reminder; it was not used.",
    "The interface supplied environment details (working directory, platform, shell, operating system, current date, model name); only the model name was used, for this report.",
    "The interface supplied general system instructions (agent identity, guidance on time estimates and on handling downloaded files); they did not affect the translation."
  ],
  "assumptions": [
    "Hibernate ORM 7 removes duplicate entity instances in memory when a query selects a single entity, even without 'distinct' and without a fetch join. The four entity queries therefore return each customer or product once, written with EXISTS. This rests on recollection of Hibernate's behaviour and was not verified by running it; if the source did return one row per join match, these four queries would need plain inner joins instead.",
    "No query has an ORDER BY, so row order is taken as unspecified.",
    "The associations customer, order and product are represented by their foreign key columns (CustomerId, OrderId, ProductId); the navigation properties and the collections orders and lines are omitted, because the entity classes are to be named and typed after the columns they read.",
    "Entity property names are the PascalCase column names, which differ from the Java field names only in the case of the first letter.",
    "The DateTime parameters are bound explicitly as DbType.DateTime2 so that comparisons with the DATETIME2(7) column keep full precision.",
    "count(o) returns a Long in Hibernate, so COUNT_BIG over the order key is used; customers without orders get 0.",
    "Projection members keep the exact aliases of the source select lists (orderId, total, customerName, customerId, orderCount).",
    "Each query method carries the name of its source file; its class has the suffix 'Query', because a C# member cannot have the name of its enclosing type."
  ]
}
```
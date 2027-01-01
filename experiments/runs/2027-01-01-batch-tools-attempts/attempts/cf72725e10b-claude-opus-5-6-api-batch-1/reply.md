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
    // Hibernate returns each selected entity once, however many joined rows match.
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
    // Hibernate returns each selected entity once, however many joined rows match.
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
    // Hibernate returns each selected entity once, however many joined rows match.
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
    // Hibernate returns each selected entity once, however many joined rows match.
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
        // Dapper sends a DateTime as datetime by default, which would round the value;
        // the column is datetime2(7).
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
        // Dapper sends a DateTime as datetime by default, which would round the value;
        // the column is datetime2(7).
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
    // COUNT_BIG gives a long, the type of count() in HQL.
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
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction about how to state time estimates; it has no bearing on the translation and was not used in it"
  ],
  "assumptions": [
    "Hibernate ORM 7 removes duplicates in memory when a query with joins selects a single entity, also without a join fetch. The four entity queries therefore return each customer or product once, written with EXISTS instead of a join that repeats rows. This rests on my knowledge of Hibernate and was not verified by running it.",
    "No source query has an ORDER BY, so row order is taken as unspecified and none was added.",
    "The entity classes hold only the columns of their tables. The associations Order.customer, OrderLine.order and OrderLine.product became the foreign key properties CustomerId, OrderId and ProductId; the collections Customer.orders and Order.lines were left out because they read no column and no query fetches them.",
    "Property names are in PascalCase, equal to the column names, so that Dapper maps them by default.",
    "The DateTime parameters are sent explicitly as DbType.DateTime2, because Dapper's default of datetime would round them and change comparisons with the datetime2(7) column.",
    "count(o) is translated as COUNT_BIG over the order key, so that orderCount is a long as in Hibernate and is 0 for customers without orders.",
    "Each query class is named after its query with the suffix Query, because a C# method cannot have the name of its enclosing class; the method and the file keep the name of the query.",
    "The comparison with 'Chisel' follows the case-insensitive collation of the database, as in the source query."
  ]
}
```
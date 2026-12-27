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
    // Hibernate returns each selected entity once, however many orders match,
    // so the join is written as EXISTS.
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
    // Hibernate returns each selected entity once, however many lines match,
    // so the join is written as EXISTS.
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
    // Hibernate returns each selected entity once, however many orders match,
    // so the join is written as EXISTS.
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
    // Hibernate returns each selected entity once, however many lines match,
    // so the joins are written as EXISTS.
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
        // Sent explicitly as datetime2: a parameter of type datetime would be
        // rounded to 1/300 s and compare differently with the DATETIME2(7) column.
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
        // Sent explicitly as datetime2: a parameter of type datetime would be
        // rounded to 1/300 s and compare differently with the DATETIME2(7) column.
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
    // COUNT_BIG returns a 64-bit value, as count() in HQL does (Long).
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
    "The interface supplied a system prompt (agent identity, working directory, platform, shell, date, a note on output speed); none of it was used for the translation.",
    "The interface supplied the user's e-mail address as context; it was ignored and is not repeated here."
  ],
  "assumptions": [
    "FindCustomersWithLargeOrders: assumed that Hibernate ORM 7.4.5.Final removes duplicate entity instances in memory from the result list of a query whose only selection is an entity, also when the duplicates come from a plain (non-fetch) join of a collection and the query has no 'distinct'. This is from memory of the Hibernate 6+ implementation and was not verified for 7.4.5. If it does not hold, the source returns a customer once per order with total >= 1000, while the translation returns that customer once.",
    "FindProductsInBulkLines: assumed that the same in-memory de-duplication applies when the selected entity is not the query root but a joined to-one association. I am less certain of this than for the collection join. If it does not hold, the source returns a product once per order line with quantity >= 5, while the translation returns that product once.",
    "FindCustomersWithSmallOrders: assumed that the same in-memory de-duplication applies with an entity join (join Order o on ...). I am less certain of this than for the collection join. If it does not hold, the source returns a customer once per order with total < 500, while the translation returns that customer once.",
    "FindCustomersBuyingChisels: assumed that the same in-memory de-duplication applies to a query with two roots (from Customer c, OrderLine l). I am less certain of this than for the collection join. If it does not hold, the source returns a customer once per matching 'Chisel' order line, while the translation returns that customer once.",
    "Entity classes (naming, no effect on the rows): the properties are named after the columns (CustomerId, Name, ...), as the section on the contents of the answer asks, not in the camelCase of the Java fields. The associations Order.customer, OrderLine.order and OrderLine.product are represented by their foreign key columns, and the collections Customer.orders and Order.lines are omitted, because they read no column of their own table and no query returns them.",
    "Query classes (naming, no effect on the rows): each method has the name of its source query; the enclosing static class has the suffix 'Query', because a C# member cannot have the name of its enclosing type."
  ]
}
```
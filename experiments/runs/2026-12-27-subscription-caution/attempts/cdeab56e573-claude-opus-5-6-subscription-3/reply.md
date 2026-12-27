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
    // Hibernate returns each selected entity once, although the join repeats it: hence EXISTS, not JOIN.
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
    // Hibernate returns each selected entity once, although the join repeats it: hence EXISTS, not JOIN.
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
    // Hibernate returns each selected entity once, although the join repeats it: hence EXISTS, not JOIN.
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
    // Hibernate returns each selected entity once, although the join repeats it: hence EXISTS, not JOIN.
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
        // Sent as datetime2: a parameter of type datetime would be rounded to 1/300 of a second.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, dbType: DbType.DateTime2);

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
        // Sent as datetime2: a parameter of type datetime would be rounded to 1/300 of a second.
        var parameters = new DynamicParameters();
        parameters.Add("placedAt", placedAt, dbType: DbType.DateTime2);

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
    // COUNT_BIG returns bigint, as the HQL count returns Long; it counts the key, so no orders gives 0.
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address; it was not used in the translation.",
    "The interface supplied environment details (working directory, platform, shell, operating system, current date, model name); only the model name was used, for this report.",
    "The interface supplied general system instructions for the agent (among them a note on time estimates and on handling downloaded files); they did not affect the translation."
  ],
  "assumptions": [
    "FindCustomersWithLargeOrders: I assumed that Hibernate ORM 7.4.5.Final removes repeated references to the same entity from the result list when the query selects a single entity and joins a collection, even without 'distinct' and without 'join fetch'. This is from memory of the Hibernate 6+ implementation and was not verified for this version. The translation therefore uses EXISTS and returns each customer once. If it does not hold, the source returns a customer once per order with Total >= 1000, and the translation returns too few rows; an INNER JOIN to Orders in place of the EXISTS would then be right.",
    "FindProductsInBulkLines: I assumed the same in-memory removal of duplicates also applies when the selected entity is a joined to-one association and not the query root. I am less certain of this than for a selected root with a collection join. If it does not hold, the source returns a product once per order line with Quantity >= 5, and the translation returns too few rows; an INNER JOIN to OrderLines would then be right.",
    "FindCustomersWithSmallOrders: I assumed the same removal of duplicates also applies to an entity join ('join Order o on ...'). I am less certain of this than for a collection join. If it does not hold, the source returns a customer once per order with Total < 500, and the translation returns too few rows; an INNER JOIN to Orders would then be right.",
    "FindCustomersBuyingChisels: I assumed the same removal of duplicates also applies to a query with two roots ('from Customer c, OrderLine l'). I am less certain of this than for a collection join. If it does not hold, the source returns a customer once per matching order line, and the translation returns too few rows; INNER JOINs to Orders, OrderLines and Products would then be right.",
    "Entity mapping (a decision, not a behaviour the rows rest on): the to-one associations Order.customer, OrderLine.order and OrderLine.product are translated into the foreign key properties CustomerId, OrderId and ProductId, and the collections Customer.orders and Order.lines are left out, because the entity classes are to be named and typed after the columns they read. Property names follow the column names in PascalCase."
  ]
}
```
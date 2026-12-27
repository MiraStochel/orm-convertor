FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = "";

    public string? City { get; set; }
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace Shop;

public class Product
{
    public int ProductId { get; set; }

    public string Name { get; set; } = "";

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
        // DISTINCT: Hibernate returns a selected entity once, however many joined rows it matches.
        const string sql = """
            SELECT DISTINCT c.[CustomerId], c.[Name], c.[City]
            FROM [{{schema}}].[Customers] AS c
            INNER JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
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
        // DISTINCT: Hibernate returns a selected entity once, however many joined rows it matches.
        const string sql = """
            SELECT DISTINCT p.[ProductId], p.[Name], p.[UnitPrice]
            FROM [{{schema}}].[OrderLines] AS l
            INNER JOIN [{{schema}}].[Products] AS p ON p.[ProductId] = l.[ProductId]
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
        // DISTINCT: Hibernate returns a selected entity once, however many joined rows it matches.
        const string sql = """
            SELECT DISTINCT c.[CustomerId], c.[Name], c.[City]
            FROM [{{schema}}].[Customers] AS c
            INNER JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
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
        // DISTINCT: Hibernate returns a selected entity once, however many joined rows it matches.
        const string sql = """
            SELECT DISTINCT c.[CustomerId], c.[Name], c.[City]
            FROM [{{schema}}].[Customers] AS c
            INNER JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
            INNER JOIN [{{schema}}].[OrderLines] AS l ON l.[OrderId] = o.[OrderId]
            INNER JOIN [{{schema}}].[Products] AS p ON p.[ProductId] = l.[ProductId]
            WHERE p.[Name] = N'Chisel'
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

        // DateTime2 keeps all seven fractional digits; the default would be sent as datetime and rounded.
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
            INNER JOIN [{{schema}}].[Customers] AS c ON c.[CustomerId] = o.[CustomerId]
            WHERE o.[PlacedAt] = @placedAt
            """;

        // DateTime2 keeps all seven fractional digits; the default would be sent as datetime and rounded.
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
        // COUNT_BIG returns bigint, which matches the Long that HQL count() returns.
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "Claude Code attached the user's account e-mail address (userEmail) to the message; it was ignored.",
    "The system prompt of the agent supplied its identity, environment details (working directory, platform, shell, OS version, current date), the model name and general working instructions; it was ignored for the translation, and only the model name was taken from it for this report."
  ],
  "assumptions": [
    "Hibernate ORM 6 and later removes duplicate entity references in memory when a query selects a single entity and its joins can multiply rows. I assumed this applies in 7.4.5 to all four entity queries: the collection join, the selected to-one join target, the entity join with ON, and the query with two roots. They therefore use SELECT DISTINCT, and each Customer or Product is returned once. This comes from my knowledge of Hibernate and was not verified by running it.",
    "The parameters since and placedAt are bound as DbType.DateTime2 through DynamicParameters. By default SqlClient would send a DateTime as datetime, rounded to 1/300 of a second, whereas Hibernate with the Microsoft JDBC driver is assumed to send datetime2(7).",
    "count(o) is a Long in Hibernate, so COUNT_BIG is used and orderCount is an Int64. It counts Orders.OrderId, so a customer without orders gets 0.",
    "No source query has an order by, so the order of the rows is taken as insignificant and no ORDER BY was added.",
    "The entity classes contain only properties that read a column, named after the columns (CustomerId, not customerId). The associations customer, orders, order, lines and product are not carried over as navigation properties; their foreign keys appear as the scalar properties CustomerId, OrderId and ProductId.",
    "The implicit joins o.customer.name, l.order.customer and l.product.name are written as inner joins, because the associations are mandatory and the foreign key columns are NOT NULL.",
    "Each query method carries the name of its source query. The enclosing class has the suffix Query, because C# does not allow a member to have the name of its enclosing type.",
    "The projection queries return List<dynamic> whose members carry the aliases of the source select list in their original spelling."
  ]
}
```
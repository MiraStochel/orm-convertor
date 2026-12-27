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
        // Hibernate drops repeated entities when the query joins a collection,
        // so each customer is returned once.
        const string sql = """
            SELECT DISTINCT c.[CustomerId], c.[Name], c.[City]
            FROM [{{schema}}].[Customers] AS c
            INNER JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
            WHERE o.[Total] >= 1000
            """;

        return connection.Query<Customer>(sql).AsList();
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
        // One row per matching order line: a product repeats when several lines match.
        const string sql = """
            SELECT p.[ProductId], p.[Name], p.[UnitPrice]
            FROM [{{schema}}].[OrderLines] AS l
            INNER JOIN [{{schema}}].[Products] AS p ON p.[ProductId] = l.[ProductId]
            WHERE l.[Quantity] >= 5
            """;

        return connection.Query<Product>(sql).AsList();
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
        // One row per matching order: a customer repeats when several orders match.
        const string sql = """
            SELECT c.[CustomerId], c.[Name], c.[City]
            FROM [{{schema}}].[Customers] AS c
            INNER JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
            WHERE o.[Total] < 500
            """;

        return connection.Query<Customer>(sql).AsList();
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
        // One row per matching order line: a customer repeats when several lines match.
        const string sql = """
            SELECT c.[CustomerId], c.[Name], c.[City]
            FROM [{{schema}}].[Customers] AS c
            INNER JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
            INNER JOIN [{{schema}}].[OrderLines] AS l ON l.[OrderId] = o.[OrderId]
            INNER JOIN [{{schema}}].[Products] AS p ON p.[ProductId] = l.[ProductId]
            WHERE p.[Name] = N'Chisel'
            """;

        return connection.Query<Customer>(sql).AsList();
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

        // The column is DATETIME2(7); a plain DateTime argument would be sent as DATETIME and rounded.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<dynamic>(sql, parameters).AsList();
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

        // The column is DATETIME2(7); a plain DateTime argument would be sent as DATETIME and rounded.
        var parameters = new DynamicParameters();
        parameters.Add("placedAt", placedAt, DbType.DateTime2);

        return connection.Query<dynamic>(sql, parameters).AsList();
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
        // COUNT_BIG over the order key gives 0 for a customer without orders and a 64-bit value.
        const string sql = """
            SELECT c.[CustomerId] AS [customerId], COUNT_BIG(o.[OrderId]) AS [orderCount]
            FROM [{{schema}}].[Customers] AS c
            LEFT JOIN [{{schema}}].[Orders] AS o ON o.[CustomerId] = c.[CustomerId]
            GROUP BY c.[CustomerId]
            """;

        return connection.Query<dynamic>(sql).AsList();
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
    "The system prompt of the interface (Claude Agent SDK): general instructions and environment details such as the working directory, platform, shell, operating system, date and model name. Supplied automatically; only the model name was used, for this report.",
    "A system reminder attached to the message with the user's e-mail address. Supplied automatically and ignored."
  ],
  "assumptions": [
    "Duplicates: from what I know of Hibernate 6 and 7, a query that selects an entity drops repeated instances only when its from clause joins a collection attribute. FindCustomersWithLargeOrders joins c.orders, so it uses SELECT DISTINCT. FindProductsInBulkLines (to-one join), FindCustomersWithSmallOrders (entity join) and FindCustomersBuyingChisels (two roots) keep one row per match. This was not checked by running Hibernate and is the least certain point of the translation, above all for the last two queries; if Hibernate filters duplicates there too, they need DISTINCT.",
    "Associations: the entity classes hold only what the columns hold. Order.customer, OrderLine.order and OrderLine.product became the foreign key properties CustomerId, OrderId and ProductId. The collections Customer.orders and Order.lines read no column and were left out.",
    "Names: the properties are spelled like the columns, so customerId became CustomerId. Each query method has the name of its source query; its class adds the suffix Query, because C# does not allow a member with the name of its enclosing class.",
    "Date parameters: since and placedAt are sent as DATETIME2 through DynamicParameters. The default DATETIME rounds to about 3 milliseconds and would change the comparison with the DATETIME2(7) column.",
    "Count: count(o) is written as COUNT_BIG(o.OrderId), so that a customer without orders gets 0 and the value is a 64-bit integer like the Long that Hibernate returns.",
    "Row order: the source queries have no order by, so the order of the rows is taken as unspecified and no ORDER BY was added.",
    "Nothing was compiled or run; the translation was written from this message and prior knowledge only."
  ]
}
```
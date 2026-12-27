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
        const string sql = """
            SELECT p.[ProductId], p.[Name], p.[UnitPrice]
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
    "System prompt of the interface: the agent's identity, general working instructions, and a description of the environment (working directory, platform, shell, OS version, current date, model name). Ignored for the translation; only the model name was used, for the field 'model' of this report.",
    "System reminder attached by Claude Code: the user's e-mail address (value left out here). Ignored."
  ],
  "assumptions": [
    "The behaviour of Hibernate, Dapper and SqlClient described here comes from my own knowledge; nothing was compiled or run.",
    "Hibernate ORM 7 removes repeated instances of the selected entity from the result list in memory when a query that selects a single entity joins a collection, joins an entity with ON, or has more than one root. FindCustomersWithLargeOrders, FindCustomersWithSmallOrders and FindCustomersBuyingChisels therefore use SELECT DISTINCT; the primary key is in the select list, so each customer appears exactly once.",
    "Hibernate does not remove duplicates when the query has one root and joins only to-one associations. FindProductsInBulkLines therefore has no DISTINCT and returns one Product per matching order line, repeated products included. This is the least certain of the assumptions about Hibernate.",
    "The parameters since and placedAt are passed through DynamicParameters with DbType.DateTime2, because a plain DateTime parameter would reach SQL Server as datetime and be rounded to 1/300 of a second, while Hibernate binds the value with the full precision of datetime2(7).",
    "count(o) is a Long in Hibernate, so it is translated to COUNT_BIG over the primary key of Orders, which gives a long and returns 0 for customers without orders.",
    "The entity classes contain only properties for columns. The to-one associations are represented by their foreign key columns (Order.CustomerId, OrderLine.OrderId, OrderLine.ProductId), and the collections Customer.orders and Order.lines are left out because no column stands behind them and no query returns them.",
    "Entity property names follow the column names in Pascal case (customerId becomes CustomerId). The members of the projections keep the exact aliases of the source queries.",
    "Each method carries the name of its source query. Its class has the suffix Query, because C# does not allow a member to have the name of its enclosing type.",
    "The source queries have no ORDER BY, so the order of the rows is taken as undefined and none is imposed."
  ]
}
```
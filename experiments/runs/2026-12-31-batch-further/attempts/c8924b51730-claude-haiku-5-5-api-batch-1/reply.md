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
            SELECT DISTINCT c.CustomerId, c.Name, c.City
            FROM [{{schema}}].[Customers] AS c
            INNER JOIN [{{schema}}].[Orders] AS o ON o.CustomerId = c.CustomerId
            WHERE o.Total >= 1000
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
            SELECT DISTINCT p.ProductId, p.Name, p.UnitPrice
            FROM [{{schema}}].[OrderLines] AS l
            INNER JOIN [{{schema}}].[Products] AS p ON p.ProductId = l.ProductId
            WHERE l.Quantity >= 5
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
            SELECT DISTINCT c.CustomerId, c.Name, c.City
            FROM [{{schema}}].[Customers] AS c
            INNER JOIN [{{schema}}].[Orders] AS o ON o.CustomerId = c.CustomerId
            WHERE o.Total < 500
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
            SELECT DISTINCT c.CustomerId, c.Name, c.City
            FROM [{{schema}}].[Customers] AS c
            INNER JOIN [{{schema}}].[Orders] AS o ON o.CustomerId = c.CustomerId
            INNER JOIN [{{schema}}].[OrderLines] AS l ON l.OrderId = o.OrderId
            INNER JOIN [{{schema}}].[Products] AS p ON p.ProductId = l.ProductId
            WHERE p.Name = N'Chisel'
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
            SELECT o.OrderId AS orderId, o.Total AS total
            FROM [{{schema}}].[Orders] AS o
            WHERE o.PlacedAt >= @since
            """;

        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query(sql, parameters).ToList();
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
            SELECT o.OrderId AS orderId, c.Name AS customerName
            FROM [{{schema}}].[Orders] AS o
            INNER JOIN [{{schema}}].[Customers] AS c ON c.CustomerId = o.CustomerId
            WHERE o.PlacedAt = @placedAt
            """;

        var parameters = new DynamicParameters();
        parameters.Add("placedAt", placedAt, DbType.DateTime2);

        return connection.Query(sql, parameters).ToList();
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
            SELECT c.CustomerId AS customerId, COUNT_BIG(o.OrderId) AS orderCount
            FROM [{{schema}}].[Customers] AS c
            LEFT JOIN [{{schema}}].[Orders] AS o ON o.CustomerId = c.CustomerId
            GROUP BY c.CustomerId
            """;

        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic model; exact version not reliably known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes carry only the mapped columns as properties; the Java associations (Customer.orders, Order.customer, Order.lines, OrderLine.order, OrderLine.product) are not translated as navigation properties. The foreign-key columns CustomerId, OrderId and ProductId are kept as int properties.",
    "Class names are the Java class names; the query classes are named <MethodName>Query because a C# member may not carry the name of its enclosing type.",
    "Each query method is named after its source file, as the query name in the input.",
    "Queries that select an entity and join another table return each entity once: the source returns one row per distinct entity, not one row per join row. The four such queries (FindCustomersWithLargeOrders, FindProductsInBulkLines, FindCustomersWithSmallOrders, FindCustomersBuyingChisels) therefore use SELECT DISTINCT over the entity columns, which are determined by the primary key, so DISTINCT removes exactly the repeated entities.",
    "The implicit joins l.order.customer and l.product.name in FindCustomersBuyingChisels are written as inner joins through Orders, OrderLines and Products; the HQL cross join with the theta condition l.order.customer = c is expressed by joining Orders on Orders.CustomerId = Customers.CustomerId, which yields the same customer-line pairs.",
    "'join Order o on o.customer = c' is an inner join on Orders.CustomerId = Customers.CustomerId.",
    "The implicit join o.customer.name in FindOrdersPlacedAt is an inner join to Customers, which is equivalent because the foreign key is NOT NULL.",
    "DateTime parameters are passed through DynamicParameters with DbType.DateTime2 instead of the anonymous-object form, so that SqlClient does not send them as datetime (which rounds to about 3.33 ms) and the comparison with datetime2(7) keeps full precision. This is a deliberate departure from the example call form.",
    "count(o) is translated to COUNT_BIG, because Hibernate returns count() as Long and COUNT_BIG yields bigint, which Dapper maps to long; a customer without orders gets 0 through the left join.",
    "The string literal 'Chisel' of the HQL is written as N'Chisel' to match the nvarchar column; the collation SQL_Latin1_General_CP1_CI_AS makes the comparison case-insensitive in both systems.",
    "No ORDER BY is added because the source queries have none; rows are assumed to be compared as multisets.",
    "Projection results are returned as List<dynamic>, with member names equal to the aliases of the source select list (orderId, total, customerName, customerId, orderCount).",
    "The Name properties of non-nullable NVARCHAR columns are initialized to string.Empty to avoid nullable warnings; nullable City is string?.",
    "Only the usings that are not implicit (Dapper, System.Data) are written in the query files; System, System.Collections.Generic and System.Linq are supplied by the caller.",
    "The placeholder {{schema}} is written literally in every table reference, in square brackets, as the task requires."
  ]
}
```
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
    private const string Sql = """
        SELECT c.CustomerId, c.Name, c.City
        FROM [{{schema}}].[Customers] AS c
        INNER JOIN [{{schema}}].[Orders] AS o ON o.CustomerId = c.CustomerId
        WHERE o.Total >= 1000
        """;

    public static List<Customer> FindCustomersWithLargeOrders(IDbConnection connection)
    {
        return connection.Query<Customer>(Sql).ToList();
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
    private const string Sql = """
        SELECT p.ProductId, p.Name, p.UnitPrice
        FROM [{{schema}}].[OrderLines] AS l
        INNER JOIN [{{schema}}].[Products] AS p ON p.ProductId = l.ProductId
        WHERE l.Quantity >= 5
        """;

    public static List<Product> FindProductsInBulkLines(IDbConnection connection)
    {
        return connection.Query<Product>(Sql).ToList();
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
    private const string Sql = """
        SELECT c.CustomerId, c.Name, c.City
        FROM [{{schema}}].[Customers] AS c
        INNER JOIN [{{schema}}].[Orders] AS o ON o.CustomerId = c.CustomerId
        WHERE o.Total < 500
        """;

    public static List<Customer> FindCustomersWithSmallOrders(IDbConnection connection)
    {
        return connection.Query<Customer>(Sql).ToList();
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
    private const string Sql = """
        SELECT c.CustomerId, c.Name, c.City
        FROM [{{schema}}].[Customers] AS c
        CROSS JOIN [{{schema}}].[OrderLines] AS l
        INNER JOIN [{{schema}}].[Orders] AS o ON o.OrderId = l.OrderId
        INNER JOIN [{{schema}}].[Products] AS p ON p.ProductId = l.ProductId
        WHERE o.CustomerId = c.CustomerId
          AND p.Name = N'Chisel'
        """;

    public static List<Customer> FindCustomersBuyingChisels(IDbConnection connection)
    {
        return connection.Query<Customer>(Sql).ToList();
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
    private const string Sql = """
        SELECT o.OrderId AS orderId, o.Total AS total
        FROM [{{schema}}].[Orders] AS o
        WHERE o.PlacedAt >= @since
        """;

    public static List<dynamic> FindOrdersPlacedSince(IDbConnection connection, DateTime since)
    {
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);
        return connection.Query(Sql, parameters).ToList();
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
    private const string Sql = """
        SELECT o.OrderId AS orderId, c.Name AS customerName
        FROM [{{schema}}].[Orders] AS o
        INNER JOIN [{{schema}}].[Customers] AS c ON c.CustomerId = o.CustomerId
        WHERE o.PlacedAt = @placedAt
        """;

    public static List<dynamic> FindOrdersPlacedAt(IDbConnection connection, DateTime placedAt)
    {
        var parameters = new DynamicParameters();
        parameters.Add("placedAt", placedAt, DbType.DateTime2);
        return connection.Query(Sql, parameters).ToList();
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
    private const string Sql = """
        SELECT c.CustomerId AS customerId, COUNT_BIG(o.OrderId) AS orderCount
        FROM [{{schema}}].[Customers] AS c
        LEFT JOIN [{{schema}}].[Orders] AS o ON o.CustomerId = c.CustomerId
        GROUP BY c.CustomerId
        """;

    public static List<dynamic> FindOrderCountsPerCustomer(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not stated by the interface and not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes carry only the mapped columns. The @OneToMany collections (Customer.orders, Order.lines) have no column and are omitted. The @ManyToOne associations are represented by their foreign-key columns: Order.customer becomes CustomerId (int), OrderLine.order becomes OrderId (int), OrderLine.product becomes ProductId (int).",
    "Property names are the PascalCase column names; Java types map as Integer/int to int, String to string (Name non-nullable with initializer string.Empty, City nullable as string?), BigDecimal to decimal, LocalDateTime to DateTime.",
    "Entity files declare no using directives; System types come from the implicit usings the caller supplies.",
    "Query class names carry the suffix Query (for example FindCustomersWithLargeOrdersQuery) because a class cannot hold a member of its own name; the method keeps the query name and the file is named after the method.",
    "Hibernate's join without fetch returns one entity per joined row, so the duplicate rows of FindCustomersWithLargeOrders, FindProductsInBulkLines, FindCustomersWithSmallOrders and FindCustomersBuyingChisels are kept: no DISTINCT is added.",
    "Implicit joins (l.order, l.product, o.customer) and the explicit join on o.customer = c are translated as INNER JOINs; the foreign keys are NOT NULL and constrained, so inner and left joins give the same rows.",
    "FindCustomersBuyingChisels: the comma join to OrderLine is a CROSS JOIN; l.order.customer = c becomes o.CustomerId = c.CustomerId through the Orders join; the literal 'Chisel' is written as N'Chisel' against the NVARCHAR column.",
    "DateTime parameters (since, placedAt) are passed through a DynamicParameters with DbType.DateTime2 instead of an anonymous object, because Dapper's default DateTime binding is SQL Server datetime, which rounds to about 3 ms and would change the comparison with datetime2(7) values. The method signatures are unchanged; this departs from the illustrative new { ... } form.",
    "Hibernate count(o) returns Long, so COUNT_BIG is used to produce a 64-bit value; the left join keeps customers without orders with a count of 0.",
    "Projection aliases (orderId, total, customerName, customerId, orderCount) are kept exactly as the source select list gives them and are returned as dynamic rows.",
    "Literals from the source (1000, 500, 5, 'Chisel') are kept as written; no ORDER BY is present in the source and none is added, so row order is unspecified.",
    "Every column in the SQL is qualified with a table alias to avoid ambiguity on the shared Name column.",
    "The schema placeholder {{schema}} is written in every table reference inside the SQL text, as required; table names are bracketed."
  ]
}
```
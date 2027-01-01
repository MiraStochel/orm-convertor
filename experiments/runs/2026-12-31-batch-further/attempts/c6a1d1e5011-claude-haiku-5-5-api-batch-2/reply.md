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
        SELECT DISTINCT c.CustomerId, c.Name, c.City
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
        SELECT DISTINCT p.ProductId, p.Name, p.UnitPrice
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
        SELECT DISTINCT c.CustomerId, c.Name, c.City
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
        SELECT DISTINCT c.CustomerId, c.Name, c.City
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
  "model": "Claude (Anthropic large language model; exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes carry only the column properties; the collection and single-valued association properties of the Java entities are omitted because Dapper does not map them.",
    "Queries that select an entity through a join return each entity once, so DISTINCT is applied over the selected entity columns, which include the primary key.",
    "Implicit path expressions (o.customer.name, l.order.customer, l.product.name) are translated as inner joins, as Hibernate does in where and select clauses here.",
    "o.customer = c compares the foreign key CustomerId, so no join to Customers is needed for that comparison.",
    "count(o) is translated as COUNT_BIG, so the count arrives as a 64-bit integer like Hibernate's Long.",
    "Projection queries return List<dynamic>, and their members use the aliases of the select list as written in the source.",
    "The literal 'Chisel' is kept as a literal N'Chisel' in the SQL text; the database collation governs its comparison, as it does for Hibernate.",
    "Query class names carry the suffix Query because a class cannot share the name of its method; the method name is the query name.",
    "DateTime parameters are bound with DbType.DateTime2 so they keep the precision of the DATETIME2(7) columns; Dapper's default DateTime mapping would use the coarser datetime type.",
    "The schema placeholder {{schema}} is written inside each SQL text in square brackets and is substituted before compilation."
  ]
}
```
FILE: Customer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Customers", Schema = "{{schema}}")]
public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? City { get; set; }
}
```

FILE: Product.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Products", Schema = "{{schema}}")]
public class Product
{
    public int ProductId { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Orders", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("OrderLines", Schema = "{{schema}}")]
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
            SELECT c.CustomerId, c.Name, c.City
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
            SELECT p.ProductId, p.Name, p.UnitPrice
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
            SELECT c.CustomerId, c.Name, c.City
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
            SELECT c.CustomerId, c.Name, c.City
            FROM [{{schema}}].[Customers] AS c
            CROSS JOIN [{{schema}}].[OrderLines] AS l
            INNER JOIN [{{schema}}].[Orders] AS o ON o.OrderId = l.OrderId
            INNER JOIN [{{schema}}].[Products] AS p ON p.ProductId = l.ProductId
            WHERE o.CustomerId = c.CustomerId
              AND p.Name = N'Chisel'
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
            SELECT o.OrderId AS orderId, c.Name AS customerName
            FROM [{{schema}}].[Orders] AS o
            INNER JOIN [{{schema}}].[Customers] AS c ON c.CustomerId = o.CustomerId
            WHERE o.PlacedAt = @placedAt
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
            SELECT c.CustomerId AS customerId, COUNT_BIG(o.OrderId) AS orderCount
            FROM [{{schema}}].[Customers] AS c
            LEFT JOIN [{{schema}}].[Orders] AS o ON o.CustomerId = c.CustomerId
            GROUP BY c.CustomerId
            """;
        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not certain)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Hibernate 6 does not remove duplicates for a plain join (no fetch join, no DISTINCT), so the entity queries FindCustomersWithLargeOrders, FindCustomersWithSmallOrders, FindCustomersBuyingChisels and FindProductsInBulkLines keep one row per matching join row, as the translated SQL does.",
    "The implicit to-one joins (l.order, l.product, o.customer, c.orders) and the ad-hoc join 'join Order o on o.customer = c' are inner joins, because the foreign keys are NOT NULL and the associations are optional = false; the left join in FindOrderCountsPerCustomer is kept as LEFT JOIN.",
    "The cross join 'from Customer c, OrderLine l' is written as an explicit CROSS JOIN followed by inner joins; the condition o.CustomerId = c.CustomerId reproduces 'l.order.customer = c'.",
    "count(o) is translated to COUNT_BIG so that the value is a 64-bit integer, matching Hibernate's Long result type.",
    "The DateTime parameters since and placedAt are passed with DynamicParameters and DbType.DateTime2 instead of an anonymous object, so that they keep the datetime2(7) precision of PlacedAt; a plain DateTime parameter would be sent as datetime and could round the value, which would break the equality in FindOrdersPlacedAt. This deviates from the suggested connection.Query<TRow>(sql, new { ... }) shape.",
    "Numeric literals (1000, 500, 5) stay inline in the SQL text; the string literal 'Chisel' is sent as the Unicode literal N'Chisel'; string comparisons use the database's default collation.",
    "Entity classes contain only the columns of their table. The Java collections and to-one associations (orders, lines, customer, order, product) are not translated as properties; Order carries the CustomerId column instead.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; City is string? because its column is nullable.",
    "The [Table] attribute with the {{schema}} placeholder is added to each entity class for documentation of the mapping; Dapper does not read it at run time, and the SQL texts carry the schema explicitly.",
    "Dapper maps result columns to properties by name, case-insensitively; the projection queries return DapperRow objects whose members are the aliases of the source select list (orderId, total, customerName, customerId, orderCount).",
    "Query methods are named after the queries, and the classes holding them carry the suffix Query, because a member may not have the same name as its enclosing type.",
    "The connection passed in is already open; the methods do not open or close it.",
    "Each query method returns a buffered list via ToList(); System.Linq is not imported explicitly because the caller supplies it as an implicit using."
  ]
}
```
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
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomersWithLargeOrdersQuery
{
    public static List<Customer> FindCustomersWithLargeOrders(IDbConnection connection)
    {
        const string sql = """
            SELECT c.CustomerId, c.Name, c.City
            FROM {{schema}}.Customers AS c
            INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
            WHERE o.Total >= 1000
            """;
        return connection.Query<Customer>(sql, new { }).ToList();
    }
}
```

FILE: FindProductsInBulkLines.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindProductsInBulkLinesQuery
{
    public static List<Product> FindProductsInBulkLines(IDbConnection connection)
    {
        const string sql = """
            SELECT p.ProductId, p.Name, p.UnitPrice
            FROM {{schema}}.OrderLines AS l
            INNER JOIN {{schema}}.Products AS p ON p.ProductId = l.ProductId
            WHERE l.Quantity >= 5
            """;
        return connection.Query<Product>(sql, new { }).ToList();
    }
}
```

FILE: FindCustomersWithSmallOrders.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomersWithSmallOrdersQuery
{
    public static List<Customer> FindCustomersWithSmallOrders(IDbConnection connection)
    {
        const string sql = """
            SELECT c.CustomerId, c.Name, c.City
            FROM {{schema}}.Customers AS c
            INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
            WHERE o.Total < 500
            """;
        return connection.Query<Customer>(sql, new { }).ToList();
    }
}
```

FILE: FindCustomersBuyingChisels.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomersBuyingChiselsQuery
{
    public static List<Customer> FindCustomersBuyingChisels(IDbConnection connection)
    {
        const string sql = """
            SELECT c.CustomerId, c.Name, c.City
            FROM {{schema}}.Customers AS c
            CROSS JOIN {{schema}}.OrderLines AS l
            INNER JOIN {{schema}}.Orders AS o ON o.OrderId = l.OrderId
            INNER JOIN {{schema}}.Products AS p ON p.ProductId = l.ProductId
            WHERE o.CustomerId = c.CustomerId
              AND p.Name = 'Chisel'
            """;
        return connection.Query<Customer>(sql, new { }).ToList();
    }
}
```

FILE: FindOrdersPlacedSince.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrdersPlacedSinceQuery
{
    public static List<dynamic> FindOrdersPlacedSince(IDbConnection connection, DateTime since)
    {
        const string sql = """
            SELECT o.OrderId AS orderId, o.Total AS total
            FROM {{schema}}.Orders AS o
            WHERE o.PlacedAt >= @since
            """;
        return connection.Query<dynamic>(sql, new { since }).ToList();
    }
}
```

FILE: FindOrdersPlacedAt.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrdersPlacedAtQuery
{
    public static List<dynamic> FindOrdersPlacedAt(IDbConnection connection, DateTime placedAt)
    {
        const string sql = """
            SELECT o.OrderId AS orderId, c.Name AS customerName
            FROM {{schema}}.Orders AS o
            INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId
            WHERE o.PlacedAt = @placedAt
            """;
        return connection.Query<dynamic>(sql, new { placedAt }).ToList();
    }
}
```

FILE: FindOrderCountsPerCustomer.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrderCountsPerCustomerQuery
{
    public static List<dynamic> FindOrderCountsPerCustomer(IDbConnection connection)
    {
        const string sql = """
            SELECT c.CustomerId AS customerId, COUNT_BIG(o.OrderId) AS orderCount
            FROM {{schema}}.Customers AS c
            LEFT JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
            GROUP BY c.CustomerId
            """;
        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes carry only the scalar column properties. The @OneToMany and @ManyToOne association fields are not mapped as properties; the foreign-key columns are kept as int properties (Order.CustomerId, OrderLine.OrderId, OrderLine.ProductId).",
    "Nullable City maps to string?; non-null Name maps to string initialised to string.Empty to avoid nullable warnings. Integer maps to int, BigDecimal to decimal, LocalDateTime to DateTime, int to int.",
    "Plain HQL joins in Hibernate 6 without fetch and without distinct return one row per matching join row, so the entity queries that join (FindCustomersWithLargeOrders, FindProductsInBulkLines, FindCustomersWithSmallOrders, FindCustomersBuyingChisels) keep duplicates and do not use DISTINCT.",
    "Implicit joins in where and select clauses are inner joins. The join from OrderLine to Order in FindCustomersBuyingChisels is written as an explicit join to Orders; the cross join between Customers and OrderLines is written as CROSS JOIN with the join conditions in the WHERE clause, which matches the source's comma join.",
    "The select-list implicit join o.customer.name in FindOrdersPlacedAt is written as an inner join to Customers; the foreign key is not nullable, so it yields the same rows as the source.",
    "count(o) is translated to COUNT_BIG(o.OrderId), so the value is a bigint read as long, matching Hibernate's Long result; the left join yields 0 for customers without orders.",
    "The DateTime parameters are passed through an anonymous object as the specification requires. I assume Microsoft.Data.SqlClient binds a .NET DateTime as datetime2, so comparisons with the datetime2(7) column are exact; no explicit SqlDbType is set because the shape new { ... } was required.",
    "The HQL entity name Order is assumed to be accepted by the source Hibernate 6 query as given, and the translation uses the table Orders with the schema placeholder.",
    "The 'Chisel' literal is kept as an SQL literal; the case-insensitive collation SQL_Latin1_General_CP1_CI_AS makes the comparison behave as in the source query.",
    "Query classes are named with the suffix Query (for example FindCustomersWithLargeOrdersQuery) and hold one method with the query's name; the projection queries return List<dynamic> via Query<dynamic>.",
    "Queries without parameters are called with new { }; table names are written as {{schema}}.Table without brackets, assuming the schema name needs no quoting.",
    "The implicit usings System, System.Collections.Generic and System.Linq are relied upon for List<T>, ToList() and the dynamic result types; only Dapper and System.Data are declared in the query files."
  ]
}
```
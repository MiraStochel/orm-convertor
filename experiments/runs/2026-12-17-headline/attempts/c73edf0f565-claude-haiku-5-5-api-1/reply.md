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
        return connection.Query<Customer>(sql).ToList();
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
        return connection.Query<Product>(sql).ToList();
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
        return connection.Query<Customer>(sql).ToList();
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
        return connection.Query<Customer>(sql).ToList();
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
        return connection.Query(sql, new { since }).ToList();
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
        return connection.Query(sql, new { placedAt }).ToList();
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
        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes carry only the columns of their tables; the collection associations (Customer.orders, Order.lines) are omitted, and foreign keys are carried as int properties (CustomerId, OrderId, ProductId) rather than navigation objects.",
    "No Dapper or table attributes are used on the entities; the schema is written only in the SQL text as {{schema}}.Table.",
    "Hibernate join queries without fetch return one row per join match, so no DISTINCT is added to the queries selecting entities; duplicates are preserved.",
    "Implicit path joins in the JPQL (o.customer.name, l.order.customer, l.product.name) are translated as INNER JOINs, which is how Hibernate evaluates them in where clauses and in the select clause of these queries.",
    "The comparison 'o.customer = c' is translated as o.CustomerId = c.CustomerId, since Hibernate compares the foreign key column.",
    "The cross join in FindCustomersBuyingChisels is written as CROSS JOIN with explicit INNER JOINs; the row set matches the comma-join HQL.",
    "count(o) returns Long in Hibernate, so COUNT_BIG is used so that orderCount is a 64-bit integer as in the source; COUNT_BIG on o.OrderId counts only non-null order rows, giving 0 for customers without orders.",
    "Literal values (1000, 500, 5, 'Chisel') are kept in the SQL text as in the source; only since and placedAt are parameters.",
    "DateTime parameters are passed as DateTime values to Dapper and compared against datetime2(7) columns; no rounding or conversion is applied.",
    "Projection queries return List<dynamic> built with Query(sql, ...).ToList(), with column aliases matching the source select-list aliases.",
    "Query classes are named with a Query suffix (for example FindCustomersWithLargeOrdersQuery) because a member cannot share the name of its enclosing type; file names keep the query name.",
    "The City property is nullable (string?) because the column has no nullable=false; Name is non-nullable and initialized to string.Empty for nullable reference types.",
    "No ORDER BY is added because the source queries have none; row order is therefore unspecified, as in the source.",
    "The Customer and Order entity classes are used as result types only where the source query selects an entity; Order and OrderLine are translated as entity classes but are not returned by any query."
  ]
}
```
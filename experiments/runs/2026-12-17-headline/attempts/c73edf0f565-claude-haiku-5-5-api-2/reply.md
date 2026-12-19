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
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomersWithLargeOrdersQuery
{
    public static List<Customer> FindCustomersWithLargeOrders(IDbConnection connection)
    {
        const string sql = @"
SELECT c.CustomerId, c.Name, c.City
FROM {{schema}}.Customers AS c
INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
WHERE o.Total >= 1000";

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
        const string sql = @"
SELECT p.ProductId, p.Name, p.UnitPrice
FROM {{schema}}.OrderLines AS l
INNER JOIN {{schema}}.Products AS p ON p.ProductId = l.ProductId
WHERE l.Quantity >= 5";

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
        const string sql = @"
SELECT c.CustomerId, c.Name, c.City
FROM {{schema}}.Customers AS c
INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
WHERE o.Total < 500";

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
        const string sql = @"
SELECT c.CustomerId, c.Name, c.City
FROM {{schema}}.Customers AS c
CROSS JOIN {{schema}}.OrderLines AS l
INNER JOIN {{schema}}.Orders AS o ON o.OrderId = l.OrderId
INNER JOIN {{schema}}.Products AS p ON p.ProductId = l.ProductId
WHERE o.CustomerId = c.CustomerId
  AND p.Name = 'Chisel'";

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
        const string sql = @"
SELECT o.OrderId AS orderId, o.Total AS total
FROM {{schema}}.Orders AS o
WHERE o.PlacedAt >= @since";

        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<dynamic>(sql, parameters).ToList();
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
        const string sql = @"
SELECT o.OrderId AS orderId, c.Name AS customerName
FROM {{schema}}.Orders AS o
INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId
WHERE o.PlacedAt = @placedAt";

        var parameters = new DynamicParameters();
        parameters.Add("placedAt", placedAt, DbType.DateTime2);

        return connection.Query<dynamic>(sql, parameters).ToList();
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
        const string sql = @"
SELECT c.CustomerId AS customerId, COUNT_BIG(o.OrderId) AS orderCount
FROM {{schema}}.Customers AS c
LEFT JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
GROUP BY c.CustomerId";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity properties are named after the columns (CustomerId, Name, City, ProductId, UnitPrice, OrderId, PlacedAt, Total, LineId, Quantity) rather than the Java field names, because the entity rule asks for names after the columns; Dapper matches columns to properties case-insensitively either way.",
    "Entity classes carry only column-backed properties. Foreign-key columns (Orders.CustomerId, OrderLines.OrderId, OrderLines.ProductId) are plain int properties. The Java collections and the single-valued associations are omitted.",
    "Types: Integer to int, String to string (non-nullable names initialised to string.Empty, nullable City as string?), BigDecimal to decimal, LocalDateTime to DateTime, int to int.",
    "The [Table(name, Schema = \"{{schema}}\")] attribute from System.ComponentModel.DataAnnotations.Schema records the table and schema on each entity; Dapper does not use it, and it needs no package beyond the framework.",
    "Joins are not deduplicated: no DISTINCT is added to the entity-returning queries, because Hibernate 7 returns one row per join row for a non-fetch join and the translation keeps that multiplicity.",
    "Implicit joins in the HQL (o.customer.name, l.order.customer, l.product.name, l.product) are translated as INNER JOINs, which is how Hibernate translates them in where and select clauses here, since the foreign keys are non-null.",
    "FindCustomersBuyingChisels: 'from Customer c, OrderLine l' is written as CROSS JOIN, with the path l.order.customer = c expressed as Orders.CustomerId = c.CustomerId through a join to Orders.",
    "FindCustomersWithSmallOrders: 'join Order o on o.customer = c' is written as an INNER JOIN on Orders.CustomerId = Customers.CustomerId.",
    "count(o) is written as COUNT_BIG(o.OrderId) so that the result is a bigint, matching the Java Long that Hibernate returns; a left join with no orders gives 0.",
    "DateTime parameters are bound with DbType.DateTime2 through DynamicParameters, not through an anonymous object, so that they match the datetime2(7) column exactly; a plain DateTime value would be sent as datetime and rounded. This departs from the new { ... } shape given in the task.",
    "Projection queries return List<dynamic> from Query<dynamic>, with the aliases of the HQL select list (orderId, total, customerName, customerId, orderCount) as column names.",
    "The string literal 'Chisel' is kept inline as in the source; no ORDER BY is added because the HQL has none, so row order is not guaranteed in either version.",
    "Identifiers are not quoted; the schema placeholder {{schema}} is written as a plain prefix in every SQL text, as the task requires.",
    "Query classes are named with the suffix Query (for example FindCustomersWithLargeOrdersQuery) because a static class cannot share the name of its method."
  ]
}
```
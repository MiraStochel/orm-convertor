FILE: Customer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Customers", Schema = "{{schema}}")]
public class Customer
{
    [Key]
    public int CustomerId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? City { get; set; }
}
```

FILE: Product.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Products", Schema = "{{schema}}")]
public class Product
{
    [Key]
    public int ProductId { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Orders", Schema = "{{schema}}")]
public class Order
{
    [Key]
    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public DateTime PlacedAt { get; set; }

    public decimal Total { get; set; }
}
```

FILE: OrderLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("OrderLines", Schema = "{{schema}}")]
public class OrderLine
{
    [Key]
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
FROM [{{schema}}].[Customers] AS c
INNER JOIN [{{schema}}].[Orders] AS o ON o.CustomerId = c.CustomerId
WHERE o.Total >= 1000
";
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
FROM [{{schema}}].[OrderLines] AS l
INNER JOIN [{{schema}}].[Products] AS p ON p.ProductId = l.ProductId
WHERE l.Quantity >= 5
";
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
FROM [{{schema}}].[Customers] AS c
INNER JOIN [{{schema}}].[Orders] AS o ON o.CustomerId = c.CustomerId
WHERE o.Total < 500
";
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
FROM [{{schema}}].[Customers] AS c
CROSS JOIN [{{schema}}].[OrderLines] AS l
INNER JOIN [{{schema}}].[Orders] AS o ON o.OrderId = l.OrderId
INNER JOIN [{{schema}}].[Products] AS p ON p.ProductId = l.ProductId
WHERE o.CustomerId = c.CustomerId
  AND p.Name = N'Chisel'
";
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
FROM [{{schema}}].[Orders] AS o
WHERE o.PlacedAt >= @since
";
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);
        return connection.Query(sql, parameters).ToList();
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
FROM [{{schema}}].[Orders] AS o
INNER JOIN [{{schema}}].[Customers] AS c ON c.CustomerId = o.CustomerId
WHERE o.PlacedAt = @placedAt
";
        var parameters = new DynamicParameters();
        parameters.Add("placedAt", placedAt, DbType.DateTime2);
        return connection.Query(sql, parameters).ToList();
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
FROM [{{schema}}].[Customers] AS c
LEFT JOIN [{{schema}}].[Orders] AS o ON o.CustomerId = c.CustomerId
GROUP BY c.CustomerId
";
        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated in this context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity-returning queries keep duplicate rows (no DISTINCT): Hibernate 6 de-duplicates only for collection fetch joins, and these queries use plain joins, so one row is returned per matching join row.",
    "FindCustomersBuyingChisels: the implicit joins l.order and l.product are inner joins, written as CROSS JOIN OrderLines plus INNER JOINs to Orders and Products; l.order.customer = c becomes o.CustomerId = c.CustomerId. Duplicates are kept, as in the first query.",
    "FindCustomersWithSmallOrders: 'join Order o on o.customer = c' is an inner join on o.CustomerId = c.CustomerId.",
    "FindOrdersPlacedAt: the implicit join o.customer.name is an inner join; the foreign key CustomerId is NOT NULL and enforced, so inner and left join give the same rows.",
    "FindOrderCountsPerCustomer: count(o) becomes COUNT_BIG(o.OrderId), because Hibernate's count returns Long and COUNT_BIG returns bigint (C# long); COUNT_BIG over the nullable side of the left join yields 0 for customers without orders.",
    "The two DateTime parameters are bound with DynamicParameters and DbType.DateTime2 instead of an anonymous object, because Dapper with an anonymous object infers DateTime (datetime, rounded to about 3 ms) and the comparison with the DATETIME2(7) column could then differ from Hibernate's LocalDateTime binding (datetime2). This departs from the illustrative new { ... } form.",
    "Projection queries return List<dynamic>; the SQL aliases are kept exactly as in the JPQL select list (orderId, total, customerName, customerId, orderCount), so the dynamic member names match the source aliases.",
    "Entity classes contain only the columns of their tables, with the column names as property names and the columns' SQL types mapped to int, string, string? (nullable columns), decimal and DateTime. Java navigation properties (orders, lines, customer, product, order) are not columns and are omitted; their foreign keys are kept as int properties.",
    "Each entity class carries [Table(\"<name>\", Schema = \"{{schema}}\")] and [Key] from System.ComponentModel.DataAnnotations; Dapper does not use them for these queries.",
    "Each query class is named <QueryName>Query, because the method has the query name and C# does not allow a member with the same name as its enclosing type.",
    "The literal 'Chisel' is written as N'Chisel'; with the stated collation SQL_Latin1_General_CP1_CI_AS the match is case-insensitive, as in Hibernate's comparison.",
    "The SQL is written with the placeholder {{schema}} in every table reference, using bracketed identifiers, and uses no parameter other than the query's own parameters.",
    "No command timeout, connection handling or transaction is set, since the environment supplies them.",
    "The Java literals 1000, 500 and 5 are written as they are in the SQL, and the comparisons are made on the column types of the given tables."
  ]
}
```
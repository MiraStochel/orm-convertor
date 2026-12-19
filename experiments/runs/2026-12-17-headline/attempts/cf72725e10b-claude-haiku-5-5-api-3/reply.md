FILE: Customer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Customers", Schema = "{{schema}}")]
public class Customer
{
    [Key]
    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("Name")]
    public string Name { get; set; } = string.Empty;

    [Column("City")]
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
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Column("Name")]
    public string Name { get; set; } = string.Empty;

    [Column("UnitPrice")]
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
    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("PlacedAt")]
    public DateTime PlacedAt { get; set; }

    [Column("Total")]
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
    [Column("LineId")]
    public int LineId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("ProductId")]
    public int ProductId { get; set; }

    [Column("Quantity")]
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
            FROM [{{schema}}].[Customers] c
            JOIN [{{schema}}].[Orders] o ON o.CustomerId = c.CustomerId
            WHERE o.Total >= 1000
            """;
        return connection.Query<Customer>(sql, new { }).ToList();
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
            FROM [{{schema}}].[OrderLines] l
            JOIN [{{schema}}].[Products] p ON p.ProductId = l.ProductId
            WHERE l.Quantity >= 5
            """;
        return connection.Query<Product>(sql, new { }).ToList();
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
            FROM [{{schema}}].[Customers] c
            JOIN [{{schema}}].[Orders] o ON o.CustomerId = c.CustomerId
            WHERE o.Total < 500
            """;
        return connection.Query<Customer>(sql, new { }).ToList();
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
            FROM [{{schema}}].[Customers] c,
                 [{{schema}}].[OrderLines] l,
                 [{{schema}}].[Orders] ord,
                 [{{schema}}].[Products] p
            WHERE ord.OrderId = l.OrderId
              AND ord.CustomerId = c.CustomerId
              AND p.ProductId = l.ProductId
              AND p.Name = N'Chisel'
            """;
        return connection.Query<Customer>(sql, new { }).ToList();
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
            FROM [{{schema}}].[Orders] o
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
            FROM [{{schema}}].[Orders] o
            JOIN [{{schema}}].[Customers] c ON c.CustomerId = o.CustomerId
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
            FROM [{{schema}}].[Customers] c
            LEFT JOIN [{{schema}}].[Orders] o ON o.CustomerId = c.CustomerId
            GROUP BY c.CustomerId
            """;
        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes carry only the columns of their tables; the Java collections and single-valued associations (orders, lines, customer, order, product) are not mapped, because Dapper does not navigate associations.",
    "Table, Key and Column attributes are added to the entity classes as mapping documentation; Dapper matches by column name and does not need them. Table names are written with the placeholder {{schema}} as required.",
    "City is nullable and is typed string?; all NOT NULL columns are typed non-nullable, with string properties initialised to string.Empty.",
    "Entity-selecting queries with joins keep the duplicate rows that Hibernate returns without DISTINCT (one row per matching join row); no DISTINCT is added.",
    "Implicit many-to-one paths in select and where (o.customer.name, l.order.customer, l.product.name) are translated as inner joins, which is the HQL behaviour; the foreign keys are NOT NULL and constrained, so the result is the same as with outer joins.",
    "The entity join 'join Order o on o.customer = c' is translated as an inner join on Orders.CustomerId = Customers.CustomerId.",
    "The implicit cross join 'from Customer c, OrderLine l' is translated as a comma join with the join conditions in the WHERE clause.",
    "count(o) is translated as COUNT_BIG(o.OrderId) so that the result is a 64-bit integer, matching the Long that Hibernate returns; a left join with no matching orders yields 0.",
    "DateTime parameters are bound with DbType.DateTime2 through DynamicParameters instead of an anonymous object, so that the comparison with the datetime2(7) column uses the exact value and not a datetime-rounded one. This is a deliberate deviation from the connection.Query(sql, new { ... }) form.",
    "Projection queries return List<dynamic>; their member names are the aliases of the source select lists (orderId, total, customerName, customerId, orderCount).",
    "The query method names are the query names; the static classes are named with the suffix Query so that the class name does not clash with the method name.",
    "No ORDER BY is added, because the source queries have none; the row order is therefore not defined by either version.",
    "The literal 'Chisel' is kept as the Unicode literal N'Chisel' and the comparison uses the database collation, as the HQL comparison does.",
    "Queries without parameters are called with new { } as the parameter object, which Dapper treats as no parameters.",
    "The HQL entity name Order maps to the table [{{schema}}].[Orders], and OrderLine maps to [{{schema}}].[OrderLines]."
  ]
}
```
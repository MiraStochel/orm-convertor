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
using Dapper;
using System.Data;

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
using Dapper;
using System.Data;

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
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomersBuyingChiselsQuery
{
    public static List<Customer> FindCustomersBuyingChisels(IDbConnection connection)
    {
        const string sql = """
            SELECT c.CustomerId, c.Name, c.City
            FROM [{{schema}}].[OrderLines] AS l
            INNER JOIN [{{schema}}].[Orders] AS o ON o.OrderId = l.OrderId
            INNER JOIN [{{schema}}].[Customers] AS c ON c.CustomerId = o.CustomerId
            INNER JOIN [{{schema}}].[Products] AS p ON p.ProductId = l.ProductId
            WHERE p.Name = N'Chisel'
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
            FROM [{{schema}}].[Orders] AS o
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
            FROM [{{schema}}].[Orders] AS o
            INNER JOIN [{{schema}}].[Customers] AS c ON c.CustomerId = o.CustomerId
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
  "model": "Claude (Anthropic); exact version not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Hibernate 7 does not remove duplicate entities from join results without DISTINCT, so the translated queries return one row per matching join row, as the SQL joins do.",
    "Implicit joins and the join statements of the HQL are translated as INNER JOINs; the foreign-key columns are NOT NULL, so no row is lost.",
    "Entity classes carry only the columns of their tables; the one-to-many collections and many-to-one navigations of the Java classes are not translated as properties, since the specification asks for properties named and typed after the columns.",
    "The Java field types Integer and int are mapped to C# int; BigDecimal to decimal; LocalDateTime to DateTime (datetime2(7)).",
    "The HQL count(o) is translated as COUNT_BIG, so that the value is a 64-bit integer as the Java Long returned by Hibernate.",
    "The HQL has no ORDER BY, so none is added; row order is unspecified and the caller is assumed to compare the rows as multisets.",
    "The entity-selecting queries return the columns of the selected entity under their column names, which Dapper maps to the properties of the same names.",
    "The string literal 'Chisel' is translated as the Unicode literal N'Chisel' because the column is NVARCHAR; under the collation SQL_Latin1_General_CP1_CI_AS the comparison is case-insensitive, as in the HQL.",
    "A DateTime parameter is sent by Microsoft.Data.SqlClient as datetime2, which matches the DATETIME2(7) column without loss of precision.",
    "Query class names carry the suffix Query, because a C# member cannot have the name of its enclosing type; the method names are those of the source queries.",
    "The Table attribute with the {{schema}} placeholder is added to each entity class for documentation; Dapper does not read it.",
    "Query files with no parameters call Dapper without an argument object; parameters are passed as anonymous objects whose property names match the SQL parameter names."
  ]
}
```
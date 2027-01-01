FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? City { get; set; }
}

public class Product
{
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
}

public class Order
{
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public decimal Total { get; set; }
}

public class OrderLine
{
    public int LineId { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}
```

FILE: FindCustomersWithLargeOrdersQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersWithLargeOrdersQuery
{
    public static List<Customer> FindCustomersWithLargeOrders(IDbConnection connection)
    {
        const string sql = @"
            SELECT c.CustomerId, c.Name, c.City
            FROM [{{schema}}].[Customers] AS c
            INNER JOIN [{{schema}}].[Orders] AS o ON o.CustomerId = c.CustomerId
            WHERE o.Total >= 1000";

        return connection.Query<Customer>(sql).ToList();
    }
}
```

FILE: FindProductsInBulkLinesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsInBulkLinesQuery
{
    public static List<Product> FindProductsInBulkLines(IDbConnection connection)
    {
        const string sql = @"
            SELECT p.ProductId, p.Name, p.UnitPrice
            FROM [{{schema}}].[OrderLines] AS l
            INNER JOIN [{{schema}}].[Products] AS p ON p.ProductId = l.ProductId
            WHERE l.Quantity >= 5";

        return connection.Query<Product>(sql).ToList();
    }
}
```

FILE: FindCustomersWithSmallOrdersQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersWithSmallOrdersQuery
{
    public static List<Customer> FindCustomersWithSmallOrders(IDbConnection connection)
    {
        const string sql = @"
            SELECT c.CustomerId, c.Name, c.City
            FROM [{{schema}}].[Customers] AS c
            INNER JOIN [{{schema}}].[Orders] AS o ON o.CustomerId = c.CustomerId
            WHERE o.Total < 500";

        return connection.Query<Customer>(sql).ToList();
    }
}
```

FILE: FindCustomersBuyingChiselsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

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
            WHERE o.CustomerId = c.CustomerId AND p.Name = N'Chisel'";

        return connection.Query<Customer>(sql).ToList();
    }
}
```

FILE: FindOrdersPlacedSinceQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersPlacedSinceQuery
{
    public static List<dynamic> FindOrdersPlacedSince(IDbConnection connection, DateTime since)
    {
        const string sql = @"
            SELECT o.OrderId AS orderId, o.Total AS total
            FROM [{{schema}}].[Orders] AS o
            WHERE o.PlacedAt >= @since";

        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query(sql, parameters).ToList();
    }
}
```

FILE: FindOrdersPlacedAtQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersPlacedAtQuery
{
    public static List<dynamic> FindOrdersPlacedAt(IDbConnection connection, DateTime placedAt)
    {
        const string sql = @"
            SELECT o.OrderId AS orderId, c.Name AS customerName
            FROM [{{schema}}].[Orders] AS o
            INNER JOIN [{{schema}}].[Customers] AS c ON c.CustomerId = o.CustomerId
            WHERE o.PlacedAt = @placedAt";

        var parameters = new DynamicParameters();
        parameters.Add("placedAt", placedAt, DbType.DateTime2);

        return connection.Query(sql, parameters).ToList();
    }
}
```

FILE: FindOrderCountsPerCustomerQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderCountsPerCustomerQuery
{
    public static List<dynamic> FindOrderCountsPerCustomer(IDbConnection connection)
    {
        const string sql = @"
            SELECT c.CustomerId AS customerId, COUNT_BIG(o.OrderId) AS orderCount
            FROM [{{schema}}].[Customers] AS c
            LEFT JOIN [{{schema}}].[Orders] AS o ON o.CustomerId = c.CustomerId
            GROUP BY c.CustomerId";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact model version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity properties are named after the columns (PascalCase, e.g. CustomerId, Name, City) as the entity rule requires, not after the Java field names (customerId, name, city); Dapper maps columns to properties case-insensitively, so the mapping is the same.",
    "Non-null strings in the entity classes are initialized to string.Empty to avoid nullable warnings; City is string? because its column is NULL.",
    "The Java navigation members (Customer.orders, Order.customer, Order.lines, OrderLine.order, OrderLine.product, Product's and Customer's collections) are not mapped to properties; they are not columns and Dapper does not fill them.",
    "All entity classes are in one file, Shop.cs, in namespace Shop. The implicit System using covers DateTime, so no using directive is written there.",
    "Hibernate returns one row per join match for 'select <entity> ... join' queries (no automatic deduplication for non-fetch joins). The translations therefore keep duplicates and add no DISTINCT.",
    "Implicit paths (o.customer.name, l.order.customer, l.product.name) and explicit joins are translated as INNER JOINs; the foreign keys are NOT NULL, so inner and left joins give the same rows.",
    "FindCustomersBuyingChisels: 'from Customer c, OrderLine l' is a cross join filtered by the where clause, translated as CROSS JOIN with the filter moved into the WHERE clause; the rows are one per matching order line.",
    "The literal 'Chisel' is written as N'Chisel'; under SQL_Latin1_General_CP1_CI_AS the comparison is the same.",
    "The DateTime parameters since and placedAt are passed through a DynamicParameters object with DbType.DateTime2 instead of an anonymous object, so SqlClient sends them as datetime2 with full precision and does not round them to datetime precision; this keeps the equality and range comparisons with DATETIME2(7) exact. This is the only deviation from the 'new { ... }' form, and it is still a Dapper call.",
    "count(o) in the Hibernate query returns a Long, so COUNT_BIG is used to return a bigint, which is read as a 64-bit integer, matching the Java Long.",
    "Query class names carry the suffix Query (as in the example) because a class named like its method would not compile; method names are the base names of the source .jpql files.",
    "Table names are written as [{{schema}}].[Table] with brackets; the placeholder is replaced before compilation.",
    "No ORDER BY is added because the source queries have none; row order is unspecified in both versions, so the comparison is assumed to be order-insensitive.",
    "SELECT lists are explicit column lists, not SELECT *, so the mapped columns are exactly the ones the entity classes declare.",
    "No tool, search, file or memory was used by the interface; the answer is built from this message only."
  ]
}
```
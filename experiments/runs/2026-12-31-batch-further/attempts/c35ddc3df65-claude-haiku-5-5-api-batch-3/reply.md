FILE: Shop.cs | CSharpEntity
```csharp
using System;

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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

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

FILE: FindProductsInBulkLinesQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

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

FILE: FindCustomersWithSmallOrdersQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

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

FILE: FindCustomersBuyingChiselsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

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
              AND p.Name = N'Chisel'";

        return connection.Query<Customer>(sql).ToList();
    }
}
```

FILE: FindOrdersPlacedSinceQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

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

        return connection.Query(sql, parameters).ToList();
    }
}
```

FILE: FindOrdersPlacedAtQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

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

        return connection.Query(sql, parameters).ToList();
    }
}
```

FILE: FindOrderCountsPerCustomerQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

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

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic; the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each query class is named <QueryName>Query and the method <QueryName>, because a C# member cannot carry the name of its enclosing type.",
    "The entity classes Customer, Product, Order and OrderLine are one file, Shop.cs, with the columns of their tables only; the Java navigation fields (orders, lines, customer, product, order) have no column and are not mapped.",
    "Entity properties are named after the columns: CustomerId, Name, City, ProductId, UnitPrice, OrderId, PlacedAt, Total, LineId, Quantity. Name is non-nullable and initialised to string.Empty; City is nullable.",
    "Hibernate's plain joins (no fetch, no DISTINCT) return one row per matching join row, so duplicates are kept in FindCustomersWithLargeOrders, FindProductsInBulkLines, FindCustomersWithSmallOrders and FindCustomersBuyingChisels.",
    "FindCustomersBuyingChisels: the comma-separated Customer and OrderLine become a CROSS JOIN; the paths l.order and l.product become inner joins to Orders and Products, and l.order.customer = c becomes o.CustomerId = c.CustomerId.",
    "FindOrdersPlacedAt: the implicit join o.customer.name is written as an inner join. This equals Hibernate's result because Orders.CustomerId is NOT NULL and has a foreign key to Customers.",
    "FindOrderCountsPerCustomer: count(o) is COUNT_BIG(o.OrderId), so the count is a bigint like Hibernate's Long; a customer without orders gets 0 through the left join.",
    "The two DateTime parameters are passed through DynamicParameters with DbType.DateTime2, not through an anonymous object. An anonymous object would send a System.DateTime as datetime, which rounds to 1/300 s and would break equality with the datetime2(7) column PlacedAt. This departs from the new { ... } form given in the brief; the call is still Dapper's Query.",
    "Projection queries return List<dynamic> with the column aliases as member names (orderId, total, customerName, customerId, orderCount, Goods, Amount, ShipperId are not in this input); the values keep their SQL types (int, decimal, long).",
    "Table references use the form {{schema}}.Table without brackets, as in the worked example; the schema placeholder is written in every SQL text.",
    "The string literal 'Chisel' is written as N'Chisel'; under the collation SQL_Latin1_General_CP1_CI_AS the comparison is case-insensitive and trailing-space-insensitive, as the HQL comparison against the same column would be.",
    "The files carry explicit using directives for System, System.Collections.Generic, System.Data, System.Linq and Dapper, although the caller supplies the implicit usings; the redundant directives only produce hidden diagnostics.",
    "No tool, search, file, repository or outside context was used to produce this answer."
  ]
}
```
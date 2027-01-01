FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }
    public string Name { get; set; }
    public string? City { get; set; }
}

public class Product
{
    public int ProductId { get; set; }
    public string Name { get; set; }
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
            WHERE o.CustomerId = c.CustomerId AND p.Name = N'Chisel'";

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

        return connection.Query(sql, new { since }).ToList();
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

        return connection.Query(sql, new { placedAt }).ToList();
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
  "model": "Claude, a model made by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity properties are named after the columns in PascalCase (CustomerId, Name, City, ...), not after the camelCase Java fields; Dapper matches columns to properties case-insensitively, so the mapping is unchanged.",
    "Only the mapped columns become properties. The collection and to-one associations (Customer.orders, Order.customer, Order.lines, OrderLine.order, OrderLine.product) have no column and are not translated as properties.",
    "Entity-returning queries carry no DISTINCT: a plain join without fetch keeps one row per matching join row in Hibernate 6, so a customer with several matching orders appears several times, and the translation does the same.",
    "Implicit to-one paths (o.customer, l.order, l.product) are inner joins. The foreign keys are NOT NULL and have foreign-key constraints, so the inner join keeps the same rows as a left join would.",
    "FindCustomersBuyingChisels: the implicit cross join of Customer and OrderLine is written as CROSS JOIN, and the path l.order.customer needs the Orders table, which is joined to read CustomerId.",
    "FindOrderCountsPerCustomer: count(o) is COUNT_BIG(o.OrderId), which returns bigint like the Long that Hibernate returns, and yields 0 for customers without orders through the left join.",
    "Query classes are named <QueryName>Query and their methods <QueryName>, following the pattern of the example; the query name is the file name of the .jpql source.",
    "The DateTime parameters since and placedAt are passed as anonymous-object members and sent by Dapper as datetime2, matching the DATETIME2(7) columns.",
    "The string literal 'Chisel' is written as N'Chisel'; comparison uses the database collation as in the source.",
    "No ORDER BY is added, because the source queries have none; row order is therefore not guaranteed, as in Hibernate.",
    "Projection queries return List<dynamic> with the member names given by the SQL aliases, which are the aliases of the JPQL select lists.",
    "Non-nullable string properties are declared without initializers, as in the example; with nullable reference types enabled this produces compiler warnings only.",
    "All tables are referenced as {{schema}}.<Table> in the SQL texts."
  ]
}
```
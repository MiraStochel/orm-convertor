FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class Customer
{
    public int customerId { get; set; }
    public string name { get; set; }
    public string? city { get; set; }
}

public class Product
{
    public int productId { get; set; }
    public string name { get; set; }
    public decimal unitPrice { get; set; }
}

public class Order
{
    public int orderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime placedAt { get; set; }
    public decimal total { get; set; }
}

public class OrderLine
{
    public int lineId { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int quantity { get; set; }
}
```

FILE: FindCustomersWithLargeOrders.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomersWithLargeOrders
{
    public static List<Customer> FindCustomersWithLargeOrders(IDbConnection connection)
    {
        const string sql = @"
            SELECT c.*
            FROM {{schema}}.Customers AS c
            INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
            WHERE o.Total >= 1000";

        return connection.Query<Customer>(sql).ToList();
    }
}
```

FILE: FindProductsInBulkLines.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindProductsInBulkLines
{
    public static List<Product> FindProductsInBulkLines(IDbConnection connection)
    {
        const string sql = @"
            SELECT p.*
            FROM {{schema}}.OrderLines AS l
            INNER JOIN {{schema}}.Products AS p ON p.ProductId = l.ProductId
            WHERE l.Quantity >= 5";

        return connection.Query<Product>(sql).ToList();
    }
}
```

FILE: FindCustomersWithSmallOrders.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomersWithSmallOrders
{
    public static List<Customer> FindCustomersWithSmallOrders(IDbConnection connection)
    {
        const string sql = @"
            SELECT c.*
            FROM {{schema}}.Customers AS c
            INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
            WHERE o.Total < 500";

        return connection.Query<Customer>(sql).ToList();
    }
}
```

FILE: FindCustomersBuyingChisels.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomersBuyingChisels
{
    public static List<Customer> FindCustomersBuyingChisels(IDbConnection connection)
    {
        const string sql = @"
            SELECT c.*
            FROM {{schema}}.Customers AS c,
                 {{schema}}.OrderLines AS l,
                 {{schema}}.Orders AS o,
                 {{schema}}.Products AS p
            WHERE o.OrderId = l.OrderId
              AND o.CustomerId = c.CustomerId
              AND p.ProductId = l.ProductId
              AND p.Name = 'Chisel'";

        return connection.Query<Customer>(sql).ToList();
    }
}
```

FILE: FindOrdersPlacedSince.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersPlacedSince
{
    public static List<dynamic> FindOrdersPlacedSince(IDbConnection connection, DateTime since)
    {
        const string sql = @"
            SELECT o.OrderId AS orderId, o.Total AS total
            FROM {{schema}}.Orders AS o
            WHERE o.PlacedAt >= @since";

        return connection.Query(sql, new { since = since }).ToList();
    }
}
```

FILE: FindOrdersPlacedAt.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersPlacedAt
{
    public static List<dynamic> FindOrdersPlacedAt(IDbConnection connection, DateTime placedAt)
    {
        const string sql = @"
            SELECT o.OrderId AS orderId, c.Name AS customerName
            FROM {{schema}}.Orders AS o
            INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId
            WHERE o.PlacedAt = @placedAt";

        return connection.Query(sql, new { placedAt = placedAt }).ToList();
    }
}
```

FILE: FindOrderCountsPerCustomer.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrderCountsPerCustomer
{
    public static List<dynamic> FindOrderCountsPerCustomer(IDbConnection connection)
    {
        const string sql = @"
            SELECT c.CustomerId AS customerId, COUNT(o.OrderId) AS orderCount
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
  "model": "Qwen (Qwen3-Max, Alibaba) - the exact version is not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All four entity files were translated into one entity file (Shop.cs) holding the four classes in the file-scoped namespace Shop, following the form of the worked example; each query file is separate.",
    "Property names were kept exactly as the input's fields spell them (customerId, name, city, productId, unitPrice, orderId, placedAt, total, lineId, quantity). Dapper matches result columns to members case-insensitively, so SQL columns CustomerId, PlacedAt, UnitPrice, ... bind to those properties.",
    "The association-typed attributes (Customer.orders, Order.customer, Order.lines, OrderLine.order, OrderLine.product) are not columns, so they are not represented as properties; the foreign-key columns behind them are: Order carries CustomerId, OrderLine carries OrderId and ProductId, named after the @JoinColumn column names. Every HQL join in the input is translated into an explicit SQL join, so no navigation property is needed.",
    "Entity queries (select c / select p) are written as SELECT <alias>.* over the mapped table, which returns exactly the mapped columns of that table in the schema {{schema}}.",
    "The joins were kept non-distinct: Hibernate returns one parent row per matching child row, so the translations use plain INNER JOIN without DISTINCT and can return the same entity more than once, as the source query does.",
    "count(o) was translated as COUNT(o.OrderId); Orders.OrderId is NOT NULL, so it counts exactly the non-null joined order entities, including 0 for customers without orders in the LEFT JOIN case.",
    "Parameters are bound as SQL Server named parameters (@since, @placedAt) with anonymous objects; the method parameters keep the source names since and placedAt and are DateTime values.",
    "Projection queries return List<dynamic> whose members are the source aliases (orderId, total, customerName, customerId, orderCount); the SQL aliases reproduce the HQL alias names.",
    "Non-nullable string columns map to string and the nullable City column maps to string?; nullable-reference warnings for uninitialized non-nullable strings were left as in the worked example (no null-forgiving initializers).",
    "FindCustomersBuyingChisels keeps the HQL comma (cross join) form: the tables are listed in a comma-separated FROM and all join conditions are in the WHERE clause, which is semantically the same row set as inner joins with the same predicates.",
    "No schema, DDL, type handler, type map or SqlMapper.Settings change is produced; the code relies only on the given open IDbConnection."
  ]
}
```
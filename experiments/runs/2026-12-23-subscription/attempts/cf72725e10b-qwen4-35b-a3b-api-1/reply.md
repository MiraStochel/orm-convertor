FILE: Customer.cs | CSharpEntity

```csharp
using System.Collections.Generic;

namespace Shop;

// Hibernate entity Customer, mapped to the table {{schema}}.[Customers].
// Dapper needs no mapping attribute: the SQL texts of the query files name the table.
public class Customer
{
    // @Id @Column(name = "CustomerId")
    public int CustomerId { get; set; }

    // @Column(name = "Name", nullable = false, length = 100)
    public string Name { get; set; } = null!;

    // @Column(name = "City", length = 60), nullable
    public string? City { get; set; }

    // @OneToMany(mappedBy = "customer"): no column of its own, no query reads it,
    // Dapper fills no association - the property is kept only for the shape of the class.
    public List<Order> Orders { get; set; } = new List<Order>();
}
```

FILE: Product.cs | CSharpEntity

```csharp
namespace Shop;

// Hibernate entity Product, mapped to the table {{schema}}.[Products].
public class Product
{
    // @Id @Column(name = "ProductId")
    public int ProductId { get; set; }

    // @Column(name = "Name", nullable = false, length = 100)
    public string Name { get; set; } = null!;

    // @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 2)
    public decimal UnitPrice { get; set; }
}
```

FILE: Order.cs | CSharpEntity

```csharp
using System;
using System.Collections.Generic;

namespace Shop;

// Hibernate entity Order, mapped to the table {{schema}}.[Orders].
public class Order
{
    // @Id @Column(name = "OrderId")
    public int OrderId { get; set; }

    // @ManyToOne(optional = false) @JoinColumn(name = "CustomerId", nullable = false):
    // the foreign key column of {{schema}}.[Orders]; no query reads it through Dapper.
    public Customer? Customer { get; set; }

    // @Column(name = "PlacedAt", nullable = false, columnDefinition = "datetime2(7)")
    public DateTime PlacedAt { get; set; }

    // @Column(name = "Total", nullable = false, precision = 18, scale = 2)
    public decimal Total { get; set; }

    // @OneToMany(mappedBy = "order"): no column of its own, no query reads it.
    public List<OrderLine> Lines { get; set; } = new List<OrderLine>();
}
```

FILE: OrderLine.cs | CSharpEntity

```csharp
namespace Shop;

// Hibernate entity OrderLine, mapped to the table {{schema}}.[OrderLines].
public class OrderLine
{
    // @Id @Column(name = "LineId")
    public int LineId { get; set; }

    // @ManyToOne(optional = false) @JoinColumn(name = "OrderId", nullable = false):
    // the foreign key column of {{schema}}.[OrderLines]; no query reads it through Dapper.
    public Order? Order { get; set; }

    // @ManyToOne(optional = false) @JoinColumn(name = "ProductId", nullable = false):
    // the foreign key column of {{schema}}.[OrderLines]; no query reads it through Dapper.
    public Product? Product { get; set; }

    // @Column(name = "Quantity", nullable = false)
    public int Quantity { get; set; }
}
```

FILE: FindCustomersWithLargeOrders.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomersWithLargeOrdersQuery
{
    // select c from Customer c join c.orders o where o.total >= 1000
    public static List<Customer> FindCustomersWithLargeOrders(IDbConnection connection)
    {
        const string sql = @"
SELECT c.CustomerId,
       c.Name,
       c.City
FROM {{schema}}.[Customers] AS c
JOIN {{schema}}.[Orders] AS o ON o.CustomerId = c.CustomerId
WHERE o.Total >= 1000";

        return connection.Query<Customer>(sql).ToList();
    }
}
```

FILE: FindProductsInBulkLines.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindProductsInBulkLinesQuery
{
    // select p from OrderLine l join l.product p where l.quantity >= 5
    public static List<Product> FindProductsInBulkLines(IDbConnection connection)
    {
        const string sql = @"
SELECT p.ProductId,
       p.Name,
       p.UnitPrice
FROM {{schema}}.[OrderLines] AS l
JOIN {{schema}}.[Products] AS p ON p.ProductId = l.ProductId
WHERE l.Quantity >= 5";

        return connection.Query<Product>(sql).ToList();
    }
}
```

FILE: FindCustomersWithSmallOrders.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomersWithSmallOrdersQuery
{
    // select c from Customer c join Order o on o.customer = c where o.total < 500
    public static List<Customer> FindCustomersWithSmallOrders(IDbConnection connection)
    {
        const string sql = @"
SELECT c.CustomerId,
       c.Name,
       c.City
FROM {{schema}}.[Customers] AS c
JOIN {{schema}}.[Orders] AS o ON o.CustomerId = c.CustomerId
WHERE o.Total < 500";

        return connection.Query<Customer>(sql).ToList();
    }
}
```

FILE: FindCustomersBuyingChisels.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomersBuyingChiselsQuery
{
    // select c from Customer c, OrderLine l
    //  where l.order.customer = c and l.product.name = 'Chisel'
    public static List<Customer> FindCustomersBuyingChisels(IDbConnection connection)
    {
        const string sql = @"
SELECT c.CustomerId,
       c.Name,
       c.City
FROM {{schema}}.[Customers] AS c,
     {{schema}}.[OrderLines] AS l,
     {{schema}}.[Orders] AS o,
     {{schema}}.[Products] AS p
WHERE o.CustomerId = c.CustomerId
  AND l.OrderId = o.OrderId
  AND l.ProductId = p.ProductId
  AND p.Name = N'Chisel'";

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

public static class FindOrdersPlacedSinceQuery
{
    // select o.orderId as orderId, o.total as total from Order o where o.placedAt >= :since
    public static List<dynamic> FindOrdersPlacedSince(IDbConnection connection, DateTime since)
    {
        const string sql = @"
SELECT o.OrderId AS orderId,
       o.Total   AS total
FROM {{schema}}.[Orders] AS o
WHERE o.PlacedAt >= @since";

        return connection.Query<dynamic>(sql, new { since }).ToList();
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

public static class FindOrdersPlacedAtQuery
{
    // select o.orderId as orderId, o.customer.name as customerName
    // from Order o where o.placedAt = :placedAt
    public static List<dynamic> FindOrdersPlacedAt(IDbConnection connection, DateTime placedAt)
    {
        const string sql = @"
SELECT o.OrderId AS orderId,
       c.Name    AS customerName
FROM {{schema}}.[Orders] AS o
JOIN {{schema}}.[Customers] AS c ON c.CustomerId = o.CustomerId
WHERE o.PlacedAt = @placedAt";

        return connection.Query<dynamic>(sql, new { placedAt }).ToList();
    }
}
```

FILE: FindOrderCountsPerCustomer.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrderCountsPerCustomerQuery
{
    // select c.customerId as customerId, count(o) as orderCount
    // from Customer c left join c.orders o group by c.customerId
    public static List<dynamic> FindOrderCountsPerCustomer(IDbConnection connection)
    {
        const string sql = @"
SELECT c.CustomerId     AS customerId,
       COUNT(o.OrderId) AS orderCount
FROM {{schema}}.[Customers] AS c
LEFT JOIN {{schema}}.[Orders] AS o ON o.CustomerId = c.CustomerId
GROUP BY c.CustomerId";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Anthropic Claude; the exact version identifier was not disclosed to me by the runtime, so I can only name the model family.",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The four Java entity files become four C# classes with the same names in the file-scoped namespace Shop. Dapper has no mapping attributes and no table annotation, so the schema {{schema}} is written only in the SQL texts of the query files; each entity file names its table in a comment.",
    "The association properties of the input (Customer.orders, Order.customer, Order.lines, OrderLine.order, OrderLine.product) are kept as plain CLR properties so the shape of the classes follows the input, but Dapper has no relationship mapping: no column matches them, no query reads them, and no query fills them. They are never part of a select list.",
    "Java to CLR types: Integer to int (all the key and FK columns are NOT NULL), String to string with string? for the nullable column City, BigDecimal to decimal, LocalDateTime to DateTime, int to int. Nullable reference types are enabled, so the non-nullable strings use the 'null!' initializer.",
    "Property names are the C# PascalCase spelling of the column names the input names in @Column; Dapper matches result columns to properties by name, case-insensitively, and MatchNamesWithUnderscores stays false.",
    "Entity queries list the selected columns explicitly (CustomerId, Name, City / ProductId, Name, UnitPrice) instead of 'c.*', so the select list is exactly the mapped columns.",
    "JPQL joins over non-nullable associations (Order.customer optional=false, OrderLine.order, OrderLine.product) and the explicit 'join Order o on o.customer = c' are inner joins in SQL; the left join of FindOrderCountsPerCustomer is a LEFT JOIN.",
    "count(o) over a left-joined association became COUNT(o.OrderId), which yields 0 for customers without orders, as HQL's count of a null association does. COUNT(*) would be wrong here.",
    "No DISTINCT and no ORDER BY were added: JPQL without an order-by has no defined row order, so the translation only guarantees the same multiset of rows as the source query, not the same order.",
    "A customer or product matched by several rows (several large orders, several bulk lines, several chisel lines) is returned once per matching row, exactly as the JPQL does.",
    "The literal 'Chisel' is written N'Chisel' because Products.Name is NVARCHAR.",
    "Projection queries return List<dynamic>: Dapper builds its dynamic row type, whose members carry the aliases exactly as the JPQL writes them (orderId, total, customerName, orderCount), so the SQL aliases are spelled with the same case.",
    "Parameters keep the source names and types: since and placedAt are DateTime values passed in an anonymous object and bound as @since and @placedAt; queries without parameters take only the connection.",
    "Each query class is named <QueryName>Query, because C# forbids a member with the same name as its enclosing type (CS0542); the method names are exactly the query names, and each file is named after the query.",
    "Row lists are produced with Enumerable.ToList() over the IEnumerable returned by Dapper's Query<T>; System.Linq is one of the implicit usings the caller supplies, and every file also states the usings it needs explicitly.",
    "No schema, table, index or sequence object is created, altered or dropped by the translated code."
  ]
}
```
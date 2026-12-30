FILE: Customer.cs | CSharpEntity

```csharp
namespace Shop;

// Hibernate entity Customer, mapped to the table [{{schema}}].[Customers].
// Dapper has no mapping attribute and no table annotation: the columns are matched to
// the public properties by name when the SQL texts of the query files run, and those
// texts name the table with its schema.
public class Customer
{
    // @Id @Column(name = "CustomerId"): INT NOT NULL
    public int CustomerId { get; set; }

    // @Column(name = "Name", nullable = false, length = 100): NVARCHAR(100) NOT NULL
    public string Name { get; set; } = null!;

    // @Column(name = "City", length = 60): NVARCHAR(60) NULL
    public string? City { get; set; }
}
```

FILE: Product.cs | CSharpEntity

```csharp
namespace Shop;

// Hibernate entity Product, mapped to the table [{{schema}}].[Products].
public class Product
{
    // @Id @Column(name = "ProductId"): INT NOT NULL
    public int ProductId { get; set; }

    // @Column(name = "Name", nullable = false, length = 100): NVARCHAR(100) NOT NULL
    public string Name { get; set; } = null!;

    // @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 2): DECIMAL(18,2) NOT NULL
    public decimal UnitPrice { get; set; }
}
```

FILE: Order.cs | CSharpEntity

```csharp
using System;

namespace Shop;

// Hibernate entity Order, mapped to the table [{{schema}}].[Orders].
// The @ManyToOne customer is the foreign-key column CustomerId of the same table; Dapper
// materialises columns, so it appears as that column.
public class Order
{
    // @Id @Column(name = "OrderId"): INT NOT NULL
    public int OrderId { get; set; }

    // @ManyToOne(optional = false) @JoinColumn(name = "CustomerId", nullable = false)
    public int CustomerId { get; set; }

    // @Column(name = "PlacedAt", nullable = false, columnDefinition = "datetime2(7)"): DATETIME2(7) NOT NULL
    public DateTime PlacedAt { get; set; }

    // @Column(name = "Total", nullable = false, precision = 18, scale = 2): DECIMAL(18,2) NOT NULL
    public decimal Total { get; set; }
}
```

FILE: OrderLine.cs | CSharpEntity

```csharp
namespace Shop;

// Hibernate entity OrderLine, mapped to the table [{{schema}}].[OrderLines].
// The @ManyToOne order and product are the foreign-key columns OrderId and ProductId of
// the same table; Dapper materialises columns, so they appear as those columns.
public class OrderLine
{
    // @Id @Column(name = "LineId"): INT NOT NULL
    public int LineId { get; set; }

    // @ManyToOne(optional = false) @JoinColumn(name = "OrderId", nullable = false)
    public int OrderId { get; set; }

    // @ManyToOne(optional = false) @JoinColumn(name = "ProductId", nullable = false)
    public int ProductId { get; set; }

    // @Column(name = "Quantity", nullable = false): INT NOT NULL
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
    // The source query selects the customers, not the order rows: a customer with several
    // large orders is one row, so the join is deduplicated.
    public static List<Customer> FindCustomersWithLargeOrders(IDbConnection connection)
    {
        const string sql = @"
SELECT DISTINCT c.CustomerId,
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
    // The source query selects the products: a product on several bulk lines is one row.
    public static List<Product> FindProductsInBulkLines(IDbConnection connection)
    {
        const string sql = @"
SELECT DISTINCT p.ProductId,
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
    // The source query selects the customers: a customer with several small orders is one row.
    public static List<Customer> FindCustomersWithSmallOrders(IDbConnection connection)
    {
        const string sql = @"
SELECT DISTINCT c.CustomerId,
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
    //  where l.order.customer = c
    //    and l.product.name = 'Chisel'
    // The source query selects the customers, so a customer buying a chisel on several
    // lines is one row.
    public static List<Customer> FindCustomersBuyingChisels(IDbConnection connection)
    {
        const string sql = @"
SELECT DISTINCT c.CustomerId,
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
using System.Globalization;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersPlacedSinceQuery
{
    // select o.orderId as orderId, o.total as total
    // from Order o
    // where o.placedAt >= :since
    public static List<dynamic> FindOrdersPlacedSince(IDbConnection connection, DateTime since)
    {
        const string sql = @"
SELECT o.OrderId AS orderId,
       o.Total   AS total
FROM {{schema}}.[Orders] AS o
WHERE o.PlacedAt >= CAST(@since AS datetime2(7))";

        return connection.Query<dynamic>(sql, new { since = Timestamp(since) }).ToList();
    }

    // The :since value written out to the full precision of the DATETIME2(7) column.
    // A CLR DateTime handed to Dapper reaches SQL Server as `datetime`, which is rounded
    // to 1/300 s and would move the >= comparison against PlacedAt; the source query binds
    // the value without losing anything, so the value travels as text and is read back as
    // the very same datetime2(7) value.
    private static string Timestamp(DateTime value) =>
        value.ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss'.fffffff", CultureInfo.InvariantCulture);
}
```

FILE: FindOrdersPlacedAt.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersPlacedAtQuery
{
    // select o.orderId as orderId, o.customer.name as customerName
    // from Order o
    // where o.placedAt = :placedAt
    public static List<dynamic> FindOrdersPlacedAt(IDbConnection connection, DateTime placedAt)
    {
        const string sql = @"
SELECT o.OrderId AS orderId,
       c.Name    AS customerName
FROM {{schema}}.[Orders] AS o
JOIN {{schema}}.[Customers] AS c ON c.CustomerId = o.CustomerId
WHERE o.PlacedAt = CAST(@placedAt AS datetime2(7))";

        return connection.Query<dynamic>(sql, new { placedAt = Timestamp(placedAt) }).ToList();
    }

    // The :placedAt value written out to the full precision of the DATETIME2(7) column, so
    // that the = comparison matches the stored value exactly; see FindOrdersPlacedSince.
    private static string Timestamp(DateTime value) =>
        value.ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss'.fffffff", CultureInfo.InvariantCulture);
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
  "model": "Qwen (Alibaba Group). The runtime does not disclose an exact version identifier to me, so I can only name the model family.",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes carry the mapped columns only. Dapper materialises columns and knows nothing of associations, so the association-valued properties of the Java entities are not part of the translation: the collection-valued ones (Customer.orders, Order.lines) have no column at all and are dropped, and the to-one ones appear as the foreign-key column they are mapped by (Order.customer -> Order.CustomerId, OrderLine.order -> OrderLine.OrderId, OrderLine.product -> OrderLine.ProductId). Every property of the translated classes therefore corresponds to a column of the table, which is also what the shape of the answer asks for ('named and typed after the columns they read'). A member that no column feeds would otherwise travel as an empty value next to real data.",
    "The source queries select the entities named in their select list, so the rows of a join query are the selected entities and not the joined rows: a customer with several large orders, a product on several bulk lines, a customer buying a chisel on several lines is one row in the source query. The SQL texts of FindCustomersWithLargeOrders, FindProductsInBulkLines, FindCustomersWithSmallOrders and FindCustomersBuyingChisels therefore use SELECT DISTINCT over the selected entity's columns, which returns each of them once.",
    "Dapper sends a CLR DateTime as SQL `datetime`, which SQL Server rounds to 1/300 s, while the source query binds the value with the full precision of the DATETIME2(7) column. That rounding moves both the >= comparison of FindOrdersPlacedSince and the = comparison of FindOrdersPlacedAt. The methods keep their DateTime parameters under the source names (since, placedAt) but bind the value as an ISO-8601 string with seven fractional digits, which the SQL reads back with CAST(... AS datetime2(7)); the format is fixed with the invariant culture and the string literals of the separators, so no session setting changes it.",
    "Join types: the JPQL joins of the first four queries and the association path o.customer (optional = false) of FindOrdersPlacedAt are inner joins; FindOrderCountsPerCustomer keeps its LEFT JOIN, so a customer without orders stays a row.",
    "count(o) over the left-joined association became COUNT(o.OrderId), which counts the non-null joined rows and yields 0 for a customer without orders, as the HQL does; COUNT(*) would yield 1 there.",
    "Java to CLR types: Integer to int (every key and foreign-key column is NOT NULL), String to string (string? for the nullable column City, 'null!' for the NOT NULL ones because nullable reference types are on), BigDecimal to decimal, LocalDateTime to DateTime, int to int.",
    "Property names are the column names of the input's @Column annotations in their C# spelling; Dapper matches result columns to properties by name, case-insensitively, and MatchNamesWithUnderscores stays false.",
    "Entity queries list the selected columns explicitly instead of using '*'; projection queries return List<dynamic> whose members carry the aliases of the JPQL select list exactly as written (orderId, total, customerName, customerId, orderCount), and the SQL spells the aliases in the same case.",
    "The literal 'Chisel' is written N'Chisel' because Products.Name is NVARCHAR; the comparison stays case-insensitive under the database collation SQL_Latin1_General_CP1_CI_AS, as the source comparison is.",
    "Each query class is named <QueryName>Query, because C# forbids a member with the same name as its enclosing type; the method names are exactly the query names and each file is named after its query. Queries without parameters take only the connection.",
    "No ORDER BY and no paging were added: the JPQL has no order-by clause, so the translation guarantees the same rows, not the same sequence. Each query file is self-contained and needs nothing but the usings it states plus the implicit usings System, System.Collections.Generic and System.Linq.",
    "No table, schema, index or sequence object is created, altered or dropped: the code only reads, and {{schema}} is written as the schema of every table it names, in every SQL text."
  ]
}
```
FILE: Customer.cs | CSharpEntity

```csharp
namespace Shop;

/// <summary>
/// Maps {{schema}}.Customers (Hibernate entity Shop.Customer).
/// Only column-backed properties are declared; the OneToMany association is not a column.
/// </summary>
public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }
}
```

FILE: Product.cs | CSharpEntity

```csharp
namespace Shop;

/// <summary>
/// Maps {{schema}}.Products (Hibernate entity Shop.Product).
/// </summary>
public class Product
{
    public int ProductId { get; set; }

    public string Name { get; set; } = null!;

    public decimal UnitPrice { get; set; }
}
```

FILE: Order.cs | CSharpEntity

```csharp
namespace Shop;

/// <summary>
/// Maps {{schema}}.Orders (Hibernate entity Shop.Order).
/// The ManyToOne "customer" is carried by its foreign-key column CustomerId,
/// which is a column of this table, so it is declared as a scalar property.
/// </summary>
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
namespace Shop;

/// <summary>
/// Maps {{schema}}.OrderLines (Hibernate entity Shop.OrderLine).
/// The ManyToOnes "order" and "product" are carried by their foreign-key columns
/// OrderId and ProductId, which are columns of this table.
/// </summary>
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
using System.Data;
using Dapper;

namespace Shop;

/// <summary>
/// select c from Customer c join c.orders o where o.total &gt;= 1000
/// </summary>
public static class FindCustomersWithLargeOrdersQuery
{
    private const string Sql = @"
SELECT c.CustomerId,
       c.Name,
       c.City
FROM {{schema}}.Customers AS c
JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
WHERE o.Total >= 1000";

    public static List<Customer> FindCustomersWithLargeOrders(IDbConnection connection) =>
        connection.Query<Customer>(Sql).ToList();
}
```

FILE: FindProductsInBulkLines.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Shop;

/// <summary>
/// select p from OrderLine l join l.product p where l.quantity &gt;= 5
/// </summary>
public static class FindProductsInBulkLinesQuery
{
    private const string Sql = @"
SELECT p.ProductId,
       p.Name,
       p.UnitPrice
FROM {{schema}}.OrderLines AS l
JOIN {{schema}}.Products AS p ON p.ProductId = l.ProductId
WHERE l.Quantity >= 5";

    public static List<Product> FindProductsInBulkLines(IDbConnection connection) =>
        connection.Query<Product>(Sql).ToList();
}
```

FILE: FindCustomersWithSmallOrders.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Shop;

/// <summary>
/// select c from Customer c join Order o on o.customer = c where o.total &lt; 500
/// </summary>
public static class FindCustomersWithSmallOrdersQuery
{
    private const string Sql = @"
SELECT c.CustomerId,
       c.Name,
       c.City
FROM {{schema}}.Customers AS c
JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
WHERE o.Total < 500";

    public static List<Customer> FindCustomersWithSmallOrders(IDbConnection connection) =>
        connection.Query<Customer>(Sql).ToList();
}
```

FILE: FindCustomersBuyingChisels.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Shop;

/// <summary>
/// select c from Customer c, OrderLine l
///  where l.order.customer = c and l.product.name = 'Chisel'
/// </summary>
public static class FindCustomersBuyingChiselsQuery
{
    private const string Sql = @"
SELECT c.CustomerId,
       c.Name,
       c.City
FROM {{schema}}.Customers AS c
JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
JOIN {{schema}}.OrderLines AS l ON l.OrderId = o.OrderId
JOIN {{schema}}.Products AS p ON p.ProductId = l.ProductId
WHERE p.Name = 'Chisel'";

    public static List<Customer> FindCustomersBuyingChisels(IDbConnection connection) =>
        connection.Query<Customer>(Sql).ToList();
}
```

FILE: FindOrdersPlacedSince.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Shop;

/// <summary>
/// select o.orderId as orderId, o.total as total from Order o where o.placedAt &gt;= :since
/// </summary>
public static class FindOrdersPlacedSinceQuery
{
    private const string Sql = @"
SELECT o.OrderId AS orderId,
       o.Total AS total
FROM {{schema}}.Orders AS o
WHERE o.PlacedAt >= @since";

    public static List<dynamic> FindOrdersPlacedSince(IDbConnection connection, DateTime since) =>
        connection.Query<dynamic>(Sql, new { since }).ToList();
}
```

FILE: FindOrdersPlacedAt.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Shop;

/// <summary>
/// select o.orderId as orderId, o.customer.name as customerName
///   from Order o where o.placedAt = :placedAt
/// </summary>
public static class FindOrdersPlacedAtQuery
{
    private const string Sql = @"
SELECT o.OrderId AS orderId,
       c.Name AS customerName
FROM {{schema}}.Orders AS o
JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId
WHERE o.PlacedAt = @placedAt";

    public static List<dynamic> FindOrdersPlacedAt(IDbConnection connection, DateTime placedAt) =>
        connection.Query<dynamic>(Sql, new { placedAt }).ToList();
}
```

FILE: FindOrderCountsPerCustomer.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Shop;

/// <summary>
/// select c.customerId as customerId, count(o) as orderCount
///   from Customer c left join c.orders o group by c.customerId
/// </summary>
public static class FindOrderCountsPerCustomerQuery
{
    private const string Sql = @"
SELECT c.CustomerId AS customerId,
       COUNT(o.OrderId) AS orderCount
FROM {{schema}}.Customers AS c
LEFT JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
GROUP BY c.CustomerId";

    public static List<dynamic> FindOrderCountsPerCustomer(IDbConnection connection) =>
        connection.Query<dynamic>(Sql).ToList();
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic) - the assistant model behind this interface; the interface does not disclose an exact model version string to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Dapper has no mapping metadata, so the entity files are plain POCOs in namespace Shop; the schema '{{schema}}' therefore appears only inside the SQL texts of the query files, on every table (Customers, Orders, OrderLines, Products).",
    "Only column-backed properties are declared. Hibernate associations that are not columns of their own table (Customer.orders, OrderLine.lines) are dropped. Associations whose join column lives in the owning table are kept as scalars: Order.CustomerId (JoinColumn CustomerId of Order.customer), OrderLine.OrderId (OrderLine.order) and OrderLine.ProductId (OrderLine.product).",
    "Types: Integer -> int, BigDecimal (18,2) -> decimal, LocalDateTime (datetime2(7)) -> DateTime, int -> int, varchar -> string. Non-nullable columns use 'string' with a '= null!;' initializer so that nullable reference types are enabled without CS8618; the nullable City column is 'string?'.",
    "Each entity query selects the mapped columns of the root entity (CustomerId, Name, City / ProductId, Name, UnitPrice) instead of '*'; Dapper matches them to the property names case-insensitively, and DefaultTypeMap.MatchNamesWithUnderscores is false so no extra name handling is needed.",
    "Join semantics follow Hibernate: the implicit joins over the OneToMany/ManyToOne associations are SQL INNER JOINs (an association with optional = false is required, so an inner join drops nothing the HQL would have dropped), and no DISTINCT is added, so a customer or product matched by several order/order-line rows appears once per matching row, exactly as 'select c' / 'select p' does in HQL.",
    "FindCustomersBuyingChisels has no parameter in the source query, so the literal 'Chisel' is kept inline and the method takes only the connection.",
    "count(o) over a left join counts non-null association references, so it is written as COUNT(o.OrderId), which yields 0 for a customer without orders, as Hibernate does.",
    "No ORDER BY was added: the source JPQL queries specify no ordering, so row order is left unspecified on both sides.",
    "Projection queries return List<dynamic>; Dapper's DapperRow members carry the source aliases orderId, total, customerName, customerId, orderCount (SQL preserves the alias case), and count(o) surfaces as a long.",
    "Query method names are exactly the source query names (FindCustomersWithLargeOrders, ...); the static class names carry a 'Query' suffix (FindCustomersWithLargeOrdersQuery, ...) so that no member name is identical to its enclosing type name and so that the classes stay unique within the single compiled assembly.",
    "The parameters keep the source names: DateTime since (@since) and DateTime placedAt (@placedAt), passed to Dapper as anonymous objects.",
    "The connection is given to the methods as IDbConnection; no driver type, type handler, type map, transaction or command-timeout setting is touched, and nothing is created, altered or dropped."
  ]
}
```
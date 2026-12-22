FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }

    public List<Order>? Orders { get; set; }
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace Shop;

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

public class Order
{
    public int OrderId { get; set; }

    public Customer? Customer { get; set; }

    public DateTime PlacedAt { get; set; }

    public decimal Total { get; set; }

    public List<OrderLine>? Lines { get; set; }
}
```

FILE: OrderLine.cs | CSharpEntity
```csharp
namespace Shop;

public class OrderLine
{
    public int LineId { get; set; }

    public Order? Order { get; set; }

    public Product? Product { get; set; }

    public int Quantity { get; set; }
}
```

FILE: FindCustomersWithLargeOrders.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;
using Shop;

public static class FindCustomersWithLargeOrders
{
    public static List<Customer> MethodName(IDbConnection connection, int minTotal)
    {
        var sql = @"
SELECT c.CustomerId AS CustomerId, c.Name AS Name, c.City AS City
FROM {{schema}}.Customers c
JOIN {{schema}}.Orders o ON c.CustomerId = o.CustomerId
WHERE o.Total >= @MinTotal";

        return connection.Query<Customer>(sql, new { MinTotal = minTotal }).AsList();
    }
}
```

FILE: FindProductsInBulkLines.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;
using Shop;

public static class FindProductsInBulkLines
{
    public static List<Product> MethodName(IDbConnection connection, int minQuantity)
    {
        var sql = @"
SELECT p.ProductId AS ProductId, p.Name AS Name, p.UnitPrice AS UnitPrice
FROM {{schema}}.OrderLines l
JOIN {{schema}}.Products p ON l.ProductId = p.ProductId
WHERE l.Quantity >= @MinQuantity";

        return connection.Query<Product>(sql, new { MinQuantity = minQuantity }).AsList();
    }
}
```

FILE: FindCustomersWithSmallOrders.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;
using Shop;

public static class FindCustomersWithSmallOrders
{
    public static List<Customer> MethodName(IDbConnection connection, int maxTotal)
    {
        var sql = @"
SELECT c.CustomerId AS CustomerId, c.Name AS Name, c.City AS City
FROM {{schema}}.Customers c
JOIN {{schema}}.Orders o ON c.CustomerId = o.CustomerId
WHERE o.Total < @MaxTotal";

        return connection.Query<Customer>(sql, new { MaxTotal = maxTotal }).AsList();
    }
}
```

FILE: FindCustomersBuyingChisels.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;
using Shop;

public static class FindCustomersBuyingChisels
{
    public static List<Customer> MethodName(IDbConnection connection)
    {
        var sql = @"
SELECT DISTINCT c.CustomerId AS CustomerId, c.Name AS Name, c.City AS City
FROM {{schema}}.Customers c
JOIN {{schema}}.OrderLines l ON c.CustomerId = l.Order.CustomerId
JOIN {{schema}}.Products p ON l.ProductId = p.ProductId
WHERE p.Name = 'Chisel'";

        return connection.Query<Customer>(sql).AsList();
    }
}
```

FILE: FindOrdersPlacedSince.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;
using Shop;

public static class FindOrdersPlacedSince
{
    public static List<dynamic> MethodName(IDbConnection connection, DateTime since)
    {
        var sql = @"
SELECT o.OrderId AS orderId, o.Total AS total
FROM {{schema}}.Orders o
WHERE o.PlacedAt >= @Since";

        return connection.Query(sql, new { Since = since }).AsList();
    }
}
```

FILE: FindOrdersPlacedAt.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;
using Shop;

public static class FindOrdersPlacedAt
{
    public static List<dynamic> MethodName(IDbConnection connection, DateTime placedAt)
    {
        var sql = @"
SELECT o.OrderId AS orderId, c.Name AS customerName
FROM {{schema}}.Orders o
JOIN {{schema}}.Customers c ON o.CustomerId = c.CustomerId
WHERE o.PlacedAt = @PlacedAt";

        return connection.Query(sql, new { PlacedAt = placedAt }).AsList();
    }
}
```

FILE: FindOrderCountsPerCustomer.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;
using Shop;

public static class FindOrderCountsPerCustomer
{
    public static List<dynamic> MethodName(IDbConnection connection)
    {
        var sql = @"
SELECT c.CustomerId AS customerId, COUNT(o.OrderId) AS orderCount
FROM {{schema}}.Customers c
LEFT JOIN {{schema}}.Orders o ON c.CustomerId = o.CustomerId
GROUP BY c.CustomerId";

        return connection.Query(sql).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Claude 3.5 Sonnet",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPQL query 'select c' in FindCustomersWithLargeOrders, FindProductsInBulkLines, FindCustomersWithSmallOrders, and FindCustomersBuyingChisels returns a list of entity objects. In Dapper, this is translated to selecting all non-key columns of the respective tables to reconstruct the entity properties.",
    "The JPQL query 'select o.orderId as orderId, o.total as total' in FindOrdersPlacedSince returns an anonymous object with specific property names (orderId, total). The translation selects exactly these columns and aliases them accordingly, returning List<dynamic>.",
    "The JPQL query 'select o.orderId as orderId, o.customer.name as customerName' in FindOrdersPlacedAt joins Orders and Customers tables. The translation performs the explicit JOIN and selects the aliased columns.",
    "The JPQL query 'select c.customerId as customerId, count(o) as orderCount' in FindOrderCountsPerCustomer returns an anonymous object with specific property names (customerId, orderCount). The translation selects these exact column aliases.",
    "The parameter :since in FindOrdersPlacedSince is mapped to @Since in Dapper syntax.",
    "The parameter :placedAt in FindOrdersPlacedAt is mapped to @PlacedAt in Dapper syntax.",
    "The JPQL 'join c.orders o' and 'join l.product p' are translated to explicit INNER JOINs in SQL because they filter the result set (WHERE clause exists or implicit behavior of selecting from joined tables with conditions).",
    "The JPQL 'left join c.orders o' is explicitly translated to LEFT JOIN.",
    "The type of OrderId, ProductId, CustomerId, LineId is int (Integer in Java) based on the table schema definition using INT.",
    "The PlacedAt column is mapped to DateTime (DATETIME2(7)) in C#.",
    "The UnitPrice and Total columns are mapped to decimal (DECIMAL(18,2)).",
    "The Customer collection in Order entity is optional (nullable) in the translation because it's a navigation property that may not exist for a given order line context, though the input shows optional=false in JPQL join. However, since we are joining on customer, the result set will have customers, so the mapping focuses on the selected columns.",
    "For FindCustomersBuyingChisels, the JPQL uses a comma-separated list 'from Customer c, OrderLine l' which implies an implicit cross join filtered by conditions. The translation makes this explicit with JOINs based on the foreign key relationships shown in the schema to maintain logical correctness and performance."
  ]
}
```
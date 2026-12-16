FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
    public string? City { get; set; }
}

public class Product
{
    public int ProductId { get; set; }
    public string Name { get; set; } = null!;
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

FILE: ShopQueries.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class ShopQueries
{
    // Hibernate hands a selected entity over once, whatever the join repeats.
    public static IEnumerable<Customer> FindCustomersWithLargeOrders(IDbConnection connection) =>
        connection.Query<Customer>(@"SELECT c.CustomerId, c.Name, c.City FROM {{schema}}.Customers c
            WHERE EXISTS (SELECT 1 FROM {{schema}}.Orders o WHERE o.CustomerId = c.CustomerId AND o.Total >= 1000)");

    public static IEnumerable<Product> FindProductsInBulkLines(IDbConnection connection) =>
        connection.Query<Product>(@"SELECT DISTINCT p.ProductId, p.Name, p.UnitPrice FROM {{schema}}.OrderLines l
            JOIN {{schema}}.Products p ON p.ProductId = l.ProductId WHERE l.Quantity >= 5");

    public static IEnumerable<Customer> FindCustomersWithSmallOrders(IDbConnection connection) =>
        connection.Query<Customer>(@"SELECT c.CustomerId, c.Name, c.City FROM {{schema}}.Customers c
            WHERE c.CustomerId IN (SELECT o.CustomerId FROM {{schema}}.Orders o WHERE o.Total < 500)");

    public static IEnumerable<Customer> FindCustomersBuyingChisels(IDbConnection connection) =>
        connection.Query<Customer>(@"SELECT DISTINCT c.CustomerId, c.Name, c.City FROM {{schema}}.Customers c
            JOIN {{schema}}.Orders o ON o.CustomerId = c.CustomerId JOIN {{schema}}.OrderLines l ON l.OrderId = o.OrderId
            JOIN {{schema}}.Products p ON p.ProductId = l.ProductId WHERE p.Name = N'Chisel'");

    // Hibernate binds the moment whole; Dapper's default DateTime binding would round it to a datetime.
    public static IEnumerable<dynamic> FindOrdersPlacedSince(IDbConnection connection, DateTime since)
    {
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);
        return connection.Query(@"SELECT o.OrderId AS orderId, o.Total AS total FROM {{schema}}.Orders o WHERE o.PlacedAt >= @since", parameters);
    }

    public static IEnumerable<dynamic> FindOrdersPlacedAt(IDbConnection connection, DateTime placedAt) =>
        connection.Query(@"SELECT o.OrderId AS orderId, c.Name AS customerName FROM {{schema}}.Orders o
            JOIN {{schema}}.Customers c ON c.CustomerId = o.CustomerId WHERE o.PlacedAt = CAST(@placedAt AS datetime2(7))",
            new { placedAt = placedAt.ToString("yyyy-MM-ddTHH:mm:ss.fffffff") });

    public static IEnumerable<dynamic> FindOrderCountsPerCustomer(IDbConnection connection) =>
        connection.Query(@"SELECT c.CustomerId AS customerId,
            (SELECT COUNT(*) FROM {{schema}}.Orders o WHERE o.CustomerId = c.CustomerId) AS orderCount FROM {{schema}}.Customers c");
}
```

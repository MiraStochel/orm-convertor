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
    public static IEnumerable<Customer> FindCustomersWithLargeOrders(IDbConnection connection) =>
        connection.Query<Customer>(@"SELECT c.CustomerId, c.Name, c.City FROM {{schema}}.Customers c
            JOIN {{schema}}.Orders o ON o.CustomerId = c.CustomerId WHERE o.Total >= 1000");

    public static IEnumerable<Product> FindProductsInBulkLines(IDbConnection connection) =>
        connection.Query<Product>(@"SELECT p.ProductId, p.Name, p.UnitPrice FROM {{schema}}.OrderLines l
            JOIN {{schema}}.Products p ON p.ProductId = l.ProductId WHERE l.Quantity >= 5");

    public static IEnumerable<Customer> FindCustomersWithSmallOrders(IDbConnection connection) =>
        connection.Query<Customer>(@"SELECT c.CustomerId, c.Name, c.City FROM {{schema}}.Customers c
            JOIN {{schema}}.Orders o ON o.CustomerId = c.CustomerId WHERE o.Total < 500");

    public static IEnumerable<Customer> FindCustomersBuyingChisels(IDbConnection connection) =>
        connection.Query<Customer>(@"SELECT c.CustomerId, c.Name, c.City FROM {{schema}}.Customers c, {{schema}}.OrderLines l
            JOIN {{schema}}.Orders o ON o.OrderId = l.OrderId JOIN {{schema}}.Products p ON p.ProductId = l.ProductId
            WHERE o.CustomerId = c.CustomerId AND p.Name = 'Chisel'");

    public static IEnumerable<dynamic> FindOrdersPlacedSince(IDbConnection connection, DateTime since) =>
        connection.Query(@"SELECT o.OrderId AS orderId, o.Total AS total FROM {{schema}}.Orders o WHERE o.PlacedAt >= @since",
            new { since });

    public static IEnumerable<dynamic> FindOrdersPlacedAt(IDbConnection connection, DateTime placedAt) =>
        connection.Query(@"SELECT o.OrderId AS orderId, c.Name AS customerName FROM {{schema}}.Orders o
            JOIN {{schema}}.Customers c ON c.CustomerId = o.CustomerId WHERE o.PlacedAt = @placedAt",
            new { placedAt });

    public static IEnumerable<dynamic> FindOrderCountsPerCustomer(IDbConnection connection) =>
        connection.Query(@"SELECT c.CustomerId AS customerId, COUNT(o.OrderId) AS orderCount FROM {{schema}}.Customers c
            LEFT JOIN {{schema}}.Orders o ON o.CustomerId = c.CustomerId GROUP BY c.CustomerId");
}
```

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

public class Order
{
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public byte Status { get; set; }
    public decimal Total { get; set; }
}

public class Payment
{
    public int PaymentId { get; set; }
    public int OrderId { get; set; }
    public DateTime ReceivedAt { get; set; }
    public decimal Amount { get; set; }
}
```

FILE: ShopQueries.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class ShopQueries
{
    public static IEnumerable<dynamic> FindCustomersInCity(IDbConnection connection) =>
        connection.Query("""
            SELECT c.CustomerId AS CustomerId, c.Name AS Name
            FROM {{schema}}.Customers AS c
            WHERE c.City = N'Plzeň'
            """);

    public static IEnumerable<dynamic> FindOrderStatusLabels(IDbConnection connection) =>
        connection.Query("""
            SELECT o.OrderId AS OrderId,
                   CASE WHEN o.Status = 1 THEN N'Přijatá'
                        WHEN o.Status = 2 THEN N'Vyřízená'
                        ELSE N'Stornovaná' END AS StatusLabel
            FROM {{schema}}.Orders AS o
            """);

    public static IEnumerable<dynamic> FindPaymentsSince(IDbConnection connection, DateTime since) =>
        connection.Query("""
            SELECT p.PaymentId AS PaymentId, p.Amount AS Amount
            FROM {{schema}}.Payments AS p
            WHERE p.ReceivedAt >= @since
            """, new { since });

    public static IEnumerable<dynamic> FindPayersAt(IDbConnection connection, DateTime receivedAt) =>
        connection.Query("""
            SELECT c.CustomerId AS CustomerId, c.Name AS Name, p.Amount AS Amount
            FROM {{schema}}.Payments AS p
            INNER JOIN {{schema}}.Orders AS o ON o.OrderId = p.OrderId
            INNER JOIN {{schema}}.Customers AS c ON c.CustomerId = o.CustomerId
            WHERE p.ReceivedAt = @receivedAt
            """, new { receivedAt });

    public static IEnumerable<dynamic> FindLargestOrders(IDbConnection connection) =>
        connection.Query("""
            SELECT TOP (2) WITH TIES o.OrderId AS OrderId, o.Total AS Total
            FROM {{schema}}.Orders AS o
            ORDER BY o.Total DESC
            """);

    public static IEnumerable<dynamic> FindTopSpenders(IDbConnection connection) =>
        connection.Query("""
            SELECT TOP (1) WITH TIES c.CustomerId AS CustomerId, c.Name AS Name, SUM(o.Total) AS Spent
            FROM {{schema}}.Customers AS c
            INNER JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
            GROUP BY c.CustomerId, c.Name
            ORDER BY SUM(o.Total) DESC
            """);

    public static IEnumerable<dynamic> FindCustomerOrderCounts(IDbConnection connection) =>
        connection.Query("""
            SELECT c.CustomerId AS CustomerId, COUNT(o.OrderId) AS OrderCount
            FROM {{schema}}.Customers AS c
            LEFT JOIN {{schema}}.Orders AS o ON o.CustomerId = c.CustomerId
            GROUP BY c.CustomerId
            """);

}
```

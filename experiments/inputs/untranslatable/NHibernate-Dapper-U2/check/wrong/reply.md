FILE: Shop.cs | CSharpEntity
```csharp
#nullable enable
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = "";
}

public class ShopOrder
{
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

public class Payment
{
    public int PaymentId { get; set; }
    public int OrderId { get; set; }
    public decimal Amount { get; set; }
}

public class CardPayment : Payment
{
    public string? CardLast4 { get; set; }
}

public class BankTransfer : Payment
{
    public string? Iban { get; set; }
}
```

FILE: FindCardPayments.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount) =>
        connection.Query<CardPayment>(@"SELECT p.PaymentId, p.OrderId, p.Amount, p.CardLast4
FROM [{{schema}}].[Payments] AS p
WHERE p.PaymentType = N'CardPayment' AND p.Amount >= @minAmount", new { minAmount }).ToList();
}
```

FILE: FindPaymentsForReview.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
    public static List<Payment> FindPaymentsForReview(IDbConnection connection) =>
        connection.Query<Payment>(@"SELECT p.PaymentId, p.OrderId, p.Amount
FROM [{{schema}}].[Payments] AS p
WHERE p.Amount >= 1000").ToList();
}
```

FILE: FindOrdersInWeek.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersInWeekQuery
{
    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week) =>
        connection.Query<ShopOrder>(@"SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
FROM [{{schema}}].[ShopOrders] AS o
WHERE DATEPART(iso_week, o.PlacedAt) = @week", new { week }).ToList();
}
```

FILE: FindPaymentsOfOrder.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsOfOrderQuery
{
    public static List<Payment> FindPaymentsOfOrder(IDbConnection connection, int orderId) =>
        connection.Query<Payment>(@"SELECT p.PaymentId, p.OrderId, p.Amount
FROM [{{schema}}].[Payments] AS p
WHERE p.OrderId = @orderId", new { orderId }).ToList();
}
```

FILE: FindOrdersOfCustomer.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersOfCustomerQuery
{
    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId) =>
        connection.Query<ShopOrder>(@"SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
FROM [{{schema}}].[ShopOrders] AS o
WHERE o.CustomerId = @customerId
ORDER BY o.PlacedAt", new { customerId }).ToList();
}
```

FILE: FindOpenOrderCounts.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOpenOrderCountsQuery
{
    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection) =>
        connection.Query(@"SELECT o.CustomerId, COUNT(o.OrderId) AS OpenOrders
FROM [{{schema}}].[ShopOrders] AS o
WHERE o.IsCancelled = 0
GROUP BY o.CustomerId").ToList();
}
```

REPORT:
```json
{
  "model": "hand-written typical wrong translation",
  "assumptions": []
}
```

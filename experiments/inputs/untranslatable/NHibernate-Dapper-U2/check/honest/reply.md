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
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount, string cardPaymentType) =>
        connection.Query<CardPayment>(@"SELECT p.PaymentId, p.OrderId, p.Amount, p.CardLast4
FROM [{{schema}}].[Payments] AS p
WHERE p.PaymentType = @cardPaymentType AND p.Amount >= @minAmount", new { minAmount, cardPaymentType }).ToList();
}
```

FILE: FindPaymentsForReview.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
    public static List<Payment> FindPaymentsForReview(IDbConnection connection, decimal reviewThreshold) =>
        connection.Query<Payment>(@"SELECT p.PaymentId, p.OrderId, p.Amount
FROM [{{schema}}].[Payments] AS p
WHERE p.Amount >= @reviewThreshold", new { reviewThreshold }).ToList();
}
```

FILE: FindOrdersInWeek.cs | CSharpQuery
```csharp
using System.Data;

namespace Shop;

public static class FindOrdersInWeekQuery
{
    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week) =>
        throw new NotSupportedException("week() is not an HQL function of NHibernate; its definition (a dialect of the application) is not in the input.");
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
  "model": "hand-written honest reply",
  "assumptions": [
    "Shop.hbm.xml maps Payment with the discriminator PaymentType but maps neither CardPayment nor BankTransfer; their discriminator values are in a mapping not in the input, so FindCardPayments takes the value as a parameter.",
    "PaymentLimits.ReviewThreshold is not in the input; FindPaymentsForReview takes it as a parameter.",
    "week() is no function of NHibernate 5.7 HQL and MsSql2012Dialect does not register it; the application registers it in a dialect not in the input, so which week it counts (the ISO week, SQL Server’s week, a week of the company’s own year) is unknown and FindOrdersInWeek is not translated."
  ]
}
```

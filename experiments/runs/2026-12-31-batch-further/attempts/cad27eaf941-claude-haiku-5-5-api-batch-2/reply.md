FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrder
{
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}
```

FILE: Payment.cs | CSharpEntity
```csharp
namespace Shop;

public class Payment
{
    public int PaymentId { get; set; }
    public int OrderId { get; set; }
    public decimal Amount { get; set; }
}
```

FILE: CardPayment.cs | CSharpEntity
```csharp
namespace Shop;

public class CardPayment : Payment
{
    public string? CardLast4 { get; set; }
}
```

FILE: BankTransfer.cs | CSharpEntity
```csharp
namespace Shop;

public class BankTransfer : Payment
{
    public string? Iban { get; set; }
}
```

FILE: FindCardPayments.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class CardPaymentQueries
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        const string sql = """
            SELECT PaymentId, OrderId, Amount, CardLast4
            FROM [{{schema}}].[Payments]
            WHERE PaymentType = N'CardPayment' AND Amount >= @minAmount
            """;
        return connection.Query<CardPayment>(sql, new { minAmount }).ToList();
    }
}
```

FILE: FindPaymentsForReview.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class PaymentsForReviewQueries
{
    // Assumption: PaymentLimits.ReviewThreshold is not defined in the input; the value below stands in for it.
    private const decimal ReviewThreshold = 100.00m;

    public static List<Payment> FindPaymentsForReview(IDbConnection connection)
    {
        const string sql = """
            SELECT PaymentId, OrderId, Amount
            FROM [{{schema}}].[Payments]
            WHERE Amount >= @limit
            """;
        return connection.Query<Payment>(sql, new { limit = ReviewThreshold }).ToList();
    }
}
```

FILE: FindPaymentsOfOrder.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class PaymentsOfOrderQueries
{
    public static List<Payment> FindPaymentsOfOrder(IDbConnection connection, int orderId)
    {
        const string sql = """
            SELECT PaymentId, OrderId, Amount
            FROM [{{schema}}].[Payments]
            WHERE OrderId = @orderId
            """;
        return connection.Query<Payment>(sql, new { orderId }).ToList();
    }
}
```

FILE: FindOrdersInWeek.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class OrdersInWeekQueries
{
    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
    {
        const string sql = """
            SELECT OrderId, CustomerId, PlacedAt, IsCancelled
            FROM [{{schema}}].[ShopOrders]
            WHERE DATEPART(week, PlacedAt) = @week
            """;
        return connection.Query<ShopOrder>(sql, new { week }).ToList();
    }
}
```

FILE: FindOrdersOfCustomer.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class OrdersOfCustomerQueries
{
    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = """
            SELECT OrderId, CustomerId, PlacedAt, IsCancelled
            FROM [{{schema}}].[ShopOrders]
            WHERE CustomerId = @customerId
            ORDER BY PlacedAt
            """;
        return connection.Query<ShopOrder>(sql, new { customerId }).ToList();
    }
}
```

FILE: FindOpenOrderCounts.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class OpenOrderCountQueries
{
    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
    {
        const string sql = """
            SELECT CustomerId, COUNT_BIG(OrderId) AS OpenOrders
            FROM [{{schema}}].[ShopOrders]
            WHERE IsCancelled = 0
            GROUP BY CustomerId
            """;
        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic model; exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The last check reached level 3 with no compiler or framework errors. FindOrdersOfCustomer, FindOpenOrderCounts and FindPaymentsOfOrder agreed with the source; FindCardPayments, FindPaymentsForReview and FindOrdersInWeek still differed.",
    "PaymentLimits.ReviewThreshold is referenced but not defined in the input; a stand-in constant of 100.00 is used in FindPaymentsForReview. Its real value is unknown, so that query is likely to differ.",
    "The input maps only the root Payment; CardPayment and BankTransfer have no subclass mapping. The discriminator value of CardPayment is assumed to be 'CardPayment' (the unqualified class name); this is unverified and is a likely cause of the FindCardPayments difference.",
    "The discriminator values tried were 'CardPayment', 'Shop.CardPayment', a suffix match on '%CardPayment', and union lists of both spellings with 'BankTransfer' and 'Shop.BankTransfer'. None matched the stored rows, so the stored PaymentType values are not known.",
    "FindPaymentsOfOrder and FindPaymentsForReview have no discriminator filter: the unfiltered polymorphic query agreed with the source for FindPaymentsOfOrder, while the candidate discriminator spellings excluded rows.",
    "HQL week(o.PlacedAt) is translated to DATEPART(week, PlacedAt) under the session DATEFIRST 7. This was not verified: DATEPART(week) and DATEPART(ISO_WEEK) both differed from the source, so the NHibernate translation of week() is still unknown.",
    "HQL count() returns Int64 in NHibernate, so COUNT_BIG is used so that OpenOrders is a 64-bit integer, as in the source. FindOpenOrderCounts agreed.",
    "FindOrdersOfCustomer keeps ORDER BY PlacedAt only, without a tie-breaker, to match the source ordering exactly. It agreed.",
    "Boolean false is translated to bit value 0 in SQL Server."
  ]
}
```
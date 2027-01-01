The last check confirmed `FindPaymentsOfOrder`. `FindPaymentsForReview` still differs; the most likely cause is the placeholder threshold, since the input's `PaymentLimits.ReviewThreshold` is not in the input. `FindCardPayments` and `FindOrdersInWeek` still differ under every variant I tried, so I'm stopping the checks here and reporting them as unresolved.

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
using System.Data;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
        => connection.Query<CardPayment>(
            "SELECT p.PaymentId, p.OrderId, p.Amount, p.CardLast4 FROM [{{schema}}].[Payments] AS p WHERE p.PaymentType = 'Shop.CardPayment' AND p.Amount >= @minAmount",
            new { minAmount }).ToList();
}
```
FILE: FindPaymentsForReview.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
    // The source reads PaymentLimits.ReviewThreshold, which is not part of the input; this value is an assumption.
    public const decimal ReviewThreshold = 1000.00m;

    public static List<Payment> FindPaymentsForReview(IDbConnection connection)
        => connection.Query<Payment>(
            "SELECT p.PaymentId, p.OrderId, p.Amount FROM [{{schema}}].[Payments] AS p WHERE p.Amount >= @limit",
            new { limit = ReviewThreshold }).ToList();
}
```
FILE: FindPaymentsOfOrder.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsOfOrderQuery
{
    public static List<Payment> FindPaymentsOfOrder(IDbConnection connection, int orderId)
        => connection.Query<Payment>(
            "SELECT p.PaymentId, p.OrderId, p.Amount FROM [{{schema}}].[Payments] AS p WHERE p.OrderId = @orderId",
            new { orderId }).ToList();
}
```
FILE: FindOrdersInWeek.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersInWeekQuery
{
    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
        => connection.Query<ShopOrder>(
            "SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled FROM [{{schema}}].[ShopOrders] AS o WHERE DATEPART(week, o.PlacedAt) = @week",
            new { week }).ToList();
}
```
FILE: FindOrdersOfCustomer.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersOfCustomerQuery
{
    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
        => connection.Query<ShopOrder>(
            "SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled FROM [{{schema}}].[ShopOrders] AS o WHERE o.CustomerId = @customerId ORDER BY o.PlacedAt",
            new { customerId }).ToList();
}
```
FILE: FindOpenOrderCounts.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOpenOrderCountsQuery
{
    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
        => connection.Query(
            "SELECT o.CustomerId, COUNT(o.OrderId) AS OpenOrders FROM [{{schema}}].[ShopOrders] AS o WHERE o.IsCancelled = 0 GROUP BY o.CustomerId")
            .ToList();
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
    "PaymentLimits.ReviewThreshold is not in the input; ReviewThreshold is set to 1000.00m as an unverified placeholder. The last check still reports FindPaymentsForReview as differing, most likely because of this value.",
    "FindPaymentsOfOrder has no discriminator filter. The check confirmed it agrees; the input maps Payment as a root with no subclass elements.",
    "FindCardPayments filters on PaymentType = 'Shop.CardPayment', the NHibernate default discriminator for a subclass. The check reported it as differing under this value and under the short value 'CardPayment'. The input maps no CardPayment subclass, so the source's behaviour is unknown and this query is unresolved.",
    "FindOrdersInWeek uses DATEPART(week, PlacedAt) as the translation of HQL week(). The check reported it as differing; DATEPART(ISO_WEEK, PlacedAt) also differed. The query is unresolved.",
    "No ORDER BY is added to FindOrdersInWeek or FindOpenOrderCounts, as the source has none; FindOrdersOfCustomer orders by PlacedAt only, as the source does.",
    "Entity classes are concrete; CardPayment and BankTransfer inherit Payment, and the ShopCustomer entity is kept though no query reads it.",
    "The check tool was used three times on this task; no other tool, source or context was used."
  ]
}
```
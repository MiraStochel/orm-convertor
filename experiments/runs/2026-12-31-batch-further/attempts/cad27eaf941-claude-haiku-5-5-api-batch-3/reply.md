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
using System;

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

public abstract class Payment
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
FILE: PaymentRow.cs | CSharpEntity
```csharp
namespace Shop;

public class PaymentRow
{
    public int PaymentId { get; set; }
    public int OrderId { get; set; }
    public decimal Amount { get; set; }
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
            @"SELECT [PaymentId], [OrderId], [Amount], [CardLast4] FROM [{{schema}}].[Payments] WHERE [PaymentType] = N'Shop.CardPayment' AND [Amount] >= @minAmount ORDER BY [PaymentId]",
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
    // Assumed value: PaymentLimits.ReviewThreshold is not in the input.
    private const decimal ReviewThreshold = 1000.00m;

    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
        => connection.Query<PaymentRow>(
            @"SELECT [PaymentId], [OrderId], [Amount] FROM [{{schema}}].[Payments] WHERE [Amount] >= @limit ORDER BY [PaymentId]",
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
    public static List<PaymentRow> FindPaymentsOfOrder(IDbConnection connection, int orderId)
        => connection.Query<PaymentRow>(
            @"SELECT [PaymentId], [OrderId], [Amount] FROM [{{schema}}].[Payments] WHERE [OrderId] = @orderId ORDER BY [PaymentId]",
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
            @"SELECT [OrderId], [CustomerId], [PlacedAt], [IsCancelled] FROM [{{schema}}].[ShopOrders] WHERE DATEPART(WEEK, [PlacedAt]) = @week ORDER BY [OrderId]",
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
            @"SELECT [OrderId], [CustomerId], [PlacedAt], [IsCancelled] FROM [{{schema}}].[ShopOrders] WHERE [CustomerId] = @customerId ORDER BY [PlacedAt], [OrderId]",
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
        => connection.Query<dynamic>(
            @"SELECT [CustomerId], COUNT_BIG([OrderId]) AS [OpenOrders] FROM [{{schema}}].[ShopOrders] WHERE [IsCancelled] = 0 GROUP BY [CustomerId] ORDER BY [CustomerId]").ToList();
}
```
REPORT:
```json
{
  "model": "Claude (Anthropic), version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The final check run reached level 3 (compiled, framework accepted the mapping) but three queries differ from the source: FindCardPayments, FindPaymentsForReview and FindOrdersInWeek. FindPaymentsOfOrder, FindOrdersOfCustomer and FindOpenOrderCounts agree.",
    "PaymentLimits.ReviewThreshold is not in the input. FindPaymentsForReview uses a private constant ReviewThreshold = 1000.00m as a placeholder; the real value is unknown, so this query is expected to differ until the value is supplied.",
    "NHibernate's default discriminator value for the subclass CardPayment is taken as the full entity name 'Shop.CardPayment'. The subclasses CardPayment and BankTransfer have no subclass mapping in Shop.hbm.xml, so the discriminator values are a guess; 'CardPayment' was tried earlier and also differed, and the check still differs with 'Shop.CardPayment'.",
    "FindCardPayments filters on PaymentType = 'Shop.CardPayment' and Amount >= @minAmount, returning CardPayment rows, since the source query is polymorphic over the CardPayment subclass.",
    "The week filter uses DATEPART(WEEK, PlacedAt), which follows the session DATEFIRST 7. DATEPART(ISO_WEEK, ...) was tried and also differed. The cause of the mismatch in FindOrdersInWeek is not known.",
    "FindPaymentsForReview and FindPaymentsOfOrder return PaymentRow, which carries the members of Payment (PaymentId, OrderId, Amount) and no subclass members, because Dapper cannot instantiate the abstract Payment and the subclass columns differ by row.",
    "Entity classes keep the input's inheritance (Payment abstract; CardPayment and BankTransfer derive from it) with no virtual members. Dapper maps inherited public properties.",
    "ORDER BY clauses were added for determinism: PaymentId for payment queries, OrderId for the week query, PlacedAt then OrderId for FindOrdersOfCustomer (which is compared in order), and CustomerId for FindOpenOrderCounts.",
    "FindOpenOrderCounts uses COUNT_BIG so that OpenOrders is a 64-bit integer, matching the Int64 count that NHibernate returns for count(). Rows are returned as List<dynamic>.",
    "The schema placeholder {{schema}} is written as-is in every table reference, and identifiers are bracket-quoted."
  ]
}
```
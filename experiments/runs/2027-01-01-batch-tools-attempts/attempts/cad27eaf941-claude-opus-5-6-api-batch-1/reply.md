FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = "";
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    // UNRESOLVED: the input has no subclass mapping for CardPayment, so its real
    // discriminator value is unknown. This is NHibernate's default (the full class
    // name) and is known to return other rows than the source. Replace it with the
    // discriminator-value of the CardPayment subclass mapping.
    private const string CardPaymentType = "Shop.CardPayment";

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
        => connection.Query<CardPayment>(
            """
            SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[CardLast4]
            FROM [{{schema}}].[Payments] AS p
            WHERE p.[PaymentType] = @paymentType AND p.[Amount] >= @minAmount
            """,
            new { paymentType = CardPaymentType, minAmount }).ToList();
}
```
FILE: FindPaymentsForReview.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
    // UNRESOLVED: PaymentLimits.ReviewThreshold is not part of the input. This value is
    // a placeholder and is known to return other rows than the source. Replace it with
    // the real value of PaymentLimits.ReviewThreshold.
    private const decimal ReviewThreshold = 1000m;

    public static List<Payment> FindPaymentsForReview(IDbConnection connection)
        => connection.Query<Payment>(
            """
            SELECT p.[PaymentId], p.[OrderId], p.[Amount]
            FROM [{{schema}}].[Payments] AS p
            WHERE p.[Amount] >= @limit
            """,
            new { limit = ReviewThreshold }).ToList();
}
```
FILE: FindPaymentsOfOrder.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindPaymentsOfOrderQuery
{
    public static List<Payment> FindPaymentsOfOrder(IDbConnection connection, int orderId)
        => connection.Query<Payment>(
            """
            SELECT p.[PaymentId], p.[OrderId], p.[Amount]
            FROM [{{schema}}].[Payments] AS p
            WHERE p.[OrderId] = @orderId
            """,
            new { orderId }).ToList();
}
```
FILE: FindOrdersInWeek.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersInWeekQuery
{
    // UNRESOLVED: the input does not show how the HQL function week() is registered.
    // DATEPART(week, ...) is the plain T-SQL reading and is known to return other rows
    // than the source. Replace the expression with the SQL of the registered function.
    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
        => connection.Query<ShopOrder>(
            """
            SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE DATEPART(week, o.[PlacedAt]) = @week
            """,
            new { week }).ToList();
}
```
FILE: FindOrdersOfCustomer.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersOfCustomerQuery
{
    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
        => connection.Query<ShopOrder>(
            """
            SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE o.[CustomerId] = @customerId
            ORDER BY o.[PlacedAt]
            """,
            new { customerId }).ToList();
}
```
FILE: FindOpenOrderCounts.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOpenOrderCountsQuery
{
    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
        => connection.Query(
            """
            SELECT o.[CustomerId] AS [CustomerId], COUNT_BIG(o.[OrderId]) AS [OpenOrders]
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE o.[IsCancelled] = 0
            GROUP BY o.[CustomerId]
            """).ToList();
}
```
REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "STATUS: this translation is incomplete. In the check tool everything compiled, and FindPaymentsOfOrder, FindOrdersOfCustomer and FindOpenOrderCounts returned the same rows as the source. FindCardPayments, FindPaymentsForReview and FindOrdersInWeek returned other rows, because each depends on a definition that the input does not contain. Each is marked UNRESOLVED in its file. The final document differs from the checked ones only in comments and in passing the discriminator value as a parameter; it was not checked again in this exact form.",
    "FindCardPayments, UNRESOLVED: Shop.hbm.xml declares the discriminator column PaymentType but no subclass mapping for CardPayment or BankTransfer, so the discriminator value is missing. The code uses NHibernate's default, the full class name 'Shop.CardPayment', which the check reported as differing. 'CARD', 'CardPayment' and the condition CardLast4 IS NOT NULL were also tried and also differed. Needed: the discriminator-value of the CardPayment subclass mapping.",
    "FindPaymentsForReview, UNRESOLVED: the class PaymentLimits is not in the input, so the value of ReviewThreshold is missing. The 1000 in the code is an invented placeholder, which the check reported as differing; 500 also differed. I did not search further for a number that happens to fit the test data, because agreement would not show that it is the real value. Needed: the value of PaymentLimits.ReviewThreshold.",
    "FindOrdersInWeek, UNRESOLVED: the input does not show how the HQL function week() is registered, for example in a custom dialect or in the configuration. The code uses DATEPART(week, ...), which the check reported as differing. ISO weeks, seven-day blocks counted from 1 January, and weeks starting on Monday with week 1 containing 1 January were also tried and also differed. Needed: the SQL template registered for week().",
    "Payment is abstract in the input. It is a concrete class here so that Dapper can create it as the row class of FindPaymentsForReview and FindPaymentsOfOrder; those rows carry only the members of Payment and do not tell card payments from bank transfers.",
    "CardLast4 and Iban are mapped to the columns of the same name in Payments, although the input's mapping does not contain them; they are nullable because the columns are.",
    "The virtual modifiers were dropped, since Dapper uses no proxies.",
    "FindOpenOrderCounts uses COUNT_BIG because the HQL count returns a 64-bit integer.",
    "FindOrdersOfCustomer orders by PlacedAt only, as the source does, so the order of orders with the same PlacedAt is not defined."
  ]
}
```
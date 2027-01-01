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
    public string? CardLast4 { get; set; }
    public string? Iban { get; set; }
}
```
FILE: FindCardPayments.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCardPaymentsQuery
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        const string sql =
            "SELECT p.PaymentId, p.OrderId, p.Amount, p.CardLast4 " +
            "FROM [{{schema}}].[Payments] AS p " +
            "WHERE p.PaymentType = N'CardPayment' AND p.Amount >= @minAmount";
        return connection.Query<CardPayment>(sql, new { minAmount }).ToList();
    }
}
```
FILE: FindPaymentsForReview.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
    private const decimal ReviewThreshold = 1000.00m;

    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
    {
        const string sql =
            "SELECT p.PaymentId, p.OrderId, p.Amount, p.CardLast4, p.Iban " +
            "FROM [{{schema}}].[Payments] AS p " +
            "WHERE p.Amount >= @limit";
        return connection.Query<PaymentRow>(sql, new { limit = ReviewThreshold }).ToList();
    }
}
```
FILE: FindPaymentsOfOrder.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindPaymentsOfOrderQuery
{
    public static List<PaymentRow> FindPaymentsOfOrder(IDbConnection connection, int orderId)
    {
        const string sql =
            "SELECT p.PaymentId, p.OrderId, p.Amount, p.CardLast4, p.Iban " +
            "FROM [{{schema}}].[Payments] AS p " +
            "WHERE p.OrderId = @orderId";
        return connection.Query<PaymentRow>(sql, new { orderId }).ToList();
    }
}
```
FILE: FindOrdersInWeek.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrdersInWeekQuery
{
    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
    {
        const string sql =
            "SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled " +
            "FROM [{{schema}}].[ShopOrders] AS o " +
            "WHERE DATEPART(week, o.PlacedAt) = @week";
        return connection.Query<ShopOrder>(sql, new { week }).ToList();
    }
}
```
FILE: FindOrdersOfCustomer.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrdersOfCustomerQuery
{
    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql =
            "SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled " +
            "FROM [{{schema}}].[ShopOrders] AS o " +
            "WHERE o.CustomerId = @customerId " +
            "ORDER BY o.PlacedAt, o.OrderId";
        return connection.Query<ShopOrder>(sql, new { customerId }).ToList();
    }
}
```
FILE: FindOpenOrderCounts.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOpenOrderCountsQuery
{
    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
    {
        const string sql =
            "SELECT o.CustomerId, COUNT(o.OrderId) AS OpenOrders " +
            "FROM [{{schema}}].[ShopOrders] AS o " +
            "WHERE o.IsCancelled = 0 " +
            "GROUP BY o.CustomerId";
        return connection.Query(sql).ToList();
    }
}
```
REPORT:
```json
{
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table is written as [{{schema}}].[Table] in the SQL text. No Dapper mapping file exists, so Shop.hbm.xml has no translated file: its table, column and type mappings are carried by the SQL text and by Dapper's default name matching (MatchNamesWithUnderscores is false). Its namespace and assembly attributes have no counterpart.",
    "Shop.hbm.xml maps only Payment, not CardPayment or BankTransfer. The discriminator values are assumed to be the short class names 'CardPayment' and 'BankTransfer', the values that fit the NVARCHAR(16) column. NHibernate's default discriminator value might instead be the namespace-qualified name (for example 'Shop.BankTransfer', 17 characters, which would not fit); if the data uses other values, the discriminator literal in FindCardPayments must change.",
    "FindCardPayments filters on PaymentType = 'CardPayment', as the NHibernate query on the subclass CardPayment does. The subclass was not mapped in the input, so the source may have failed; the translation assumes it returned the rows of that type.",
    "FindPaymentsForReview and FindPaymentsOfOrder query the root Payment, which is abstract, and apply no PaymentType filter. This assumes that the Payments table holds only CardPayment and BankTransfer rows, so that all rows are returned.",
    "PaymentLimits.ReviewThreshold is used by the source but is not part of the input. It is translated as a private constant ReviewThreshold = 1000.00m in FindPaymentsForReviewQuery. The value is a guess and must be replaced with the real threshold for the rows to match the source.",
    "The row class PaymentRow carries PaymentId, OrderId and Amount (the members of Payment) plus CardLast4 and Iban, the members of the subclasses that a polymorphic load of Payment populates. It has no PaymentType property, because Payment has none.",
    "The HQL function week(o.PlacedAt) is assumed to translate to DATEPART(week, ...), which follows DATEFIRST 7 as the environment states. It is not assumed to be DATEPART(ISO_WEEK, ...).",
    "FindOrdersOfCustomer keeps the source's ORDER BY PlacedAt and adds OrderId as a tie-breaker so that the order is deterministic when PlacedAt values tie.",
    "FindOpenOrderCounts maps the HQL literal false to the bit literal 0 and returns COUNT results as int through Dapper's dynamic rows. The source has no ORDER BY, so none is added.",
    "The entity classes drop the virtual modifiers, since no proxies are needed. Payment stays abstract, and CardPayment and BankTransfer inherit its properties, which Dapper maps.",
    "Non-nullable string properties are initialized to string.Empty, and nullable columns (CardLast4, Iban) are typed string?. CHAR(4) values are returned padded, as NHibernate returns them.",
    "Each query class is named <Method>Query, because a class cannot carry a member with the name of its enclosing type. Each query file has only the usings Dapper and System.Data, since the caller supplies System.Collections.Generic and System.Linq.",
    "The Amount parameter is passed as a decimal and compared with DECIMAL(18,2) values, so no rounding or scale change is introduced."
  ]
}
```
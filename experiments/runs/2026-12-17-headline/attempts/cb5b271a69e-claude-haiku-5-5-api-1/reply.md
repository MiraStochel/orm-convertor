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
using Dapper;
using System.Data;

namespace Shop;

public static class FindCardPaymentsQuery
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        const string sql = """
            SELECT PaymentId, OrderId, Amount
            FROM {{schema}}.Payments
            WHERE PaymentType = 'CardPayment' AND Amount >= @minAmount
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

public static class FindPaymentsForReviewQuery
{
    // PaymentLimits.ReviewThreshold is not part of the input. The value below is a
    // placeholder and must be set to the value of PaymentLimits.ReviewThreshold.
    private const decimal ReviewThreshold = 0m;

    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
    {
        const string sql = """
            SELECT PaymentId, OrderId, Amount
            FROM {{schema}}.Payments
            WHERE Amount >= @limit
            """;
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
        const string sql = """
            SELECT PaymentId, OrderId, Amount
            FROM {{schema}}.Payments
            WHERE OrderId = @orderId
            """;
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
        const string sql = """
            SELECT OrderId, CustomerId, PlacedAt, IsCancelled
            FROM {{schema}}.ShopOrders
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

public static class FindOrdersOfCustomerQuery
{
    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = """
            SELECT OrderId, CustomerId, PlacedAt, IsCancelled
            FROM {{schema}}.ShopOrders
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

public static class FindOpenOrderCountsQuery
{
    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
    {
        const string sql = """
            SELECT CustomerId, COUNT_BIG(OrderId) AS OpenOrders
            FROM {{schema}}.ShopOrders
            WHERE IsCancelled = 0
            GROUP BY CustomerId
            """;
        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic model; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The hbm file maps no <subclass> entries for CardPayment and BankTransfer, so the HQL 'from CardPayment' would not resolve as written in NHibernate. The translation assumes the discriminator values 'CardPayment' and 'BankTransfer' (the default entity names) and filters FindCardPayments by PaymentType = 'CardPayment'.",
    "FindPaymentsForReview uses PaymentLimits.ReviewThreshold, which is not defined in the input. The translation keeps the method signature (connection only) and holds the threshold in a private constant ReviewThreshold = 0m as a PLACEHOLDER. It must be replaced with the real value of PaymentLimits.ReviewThreshold before the rows can be expected to match.",
    "CardLast4 and Iban have no column mapping in the hbm file, so they are not selected and stay null in the returned CardPayment rows. Only the inherited members PaymentId, OrderId and Amount are read from Payments.",
    "Polymorphic queries on Payment (FindPaymentsForReview, FindPaymentsOfOrder) return PaymentRow with PaymentId, OrderId and Amount, selected from all rows of Payments without a discriminator filter.",
    "HQL week(o.PlacedAt) is translated as DATEPART(week, PlacedAt), assumed to be what NHibernate's SQL Server dialect generates; both sides use the same server DATEFIRST setting.",
    "The count in FindOpenOrderCounts uses COUNT_BIG so that the value is a 64-bit integer, as NHibernate's count returns Int64.",
    "IsCancelled = false is translated as IsCancelled = 0 on a bit column.",
    "FindOrdersOfCustomer orders by PlacedAt only, as the source does; rows with equal PlacedAt have no defined order in either version.",
    "Payment is kept abstract, as in the input. PaymentRow is a separate row class for the polymorphic queries, as the brief requests.",
    "Entity properties are plain get/set properties; the 'virtual' modifiers of the input are dropped. Non-nullable string properties are initialised to string.Empty; unmapped string properties are nullable.",
    "The SQL texts use {{schema}}.<table> as the schema qualifier, to be replaced before compilation.",
    "Dapper maps inherited public properties (PaymentId, OrderId, Amount) to CardPayment and BankTransfer rows.",
    "Each query file holds one public static class named <QueryName>Query, with the method named after the source method."
  ]
}
```
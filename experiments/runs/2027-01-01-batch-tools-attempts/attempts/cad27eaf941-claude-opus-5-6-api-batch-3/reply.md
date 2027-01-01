FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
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

FILE: PaymentRow.cs | CSharpEntity
```csharp
namespace Shop;

// Row class of the queries over Payment, which is abstract and cannot be materialized by Dapper.
public class PaymentRow : Payment
{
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
    // TODO: PLACEHOLDER, known to be wrong. The input has no subclass mapping of CardPayment, so its
    // discriminator value is missing. Replace it with the discriminator-value of the real mapping.
    private const string CardPaymentType = "CARD";

    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[CardLast4]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[PaymentType] = @paymentType AND p.[Amount] >= @minAmount
        """;

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
        => connection.Query<CardPayment>(Sql, new { paymentType = CardPaymentType, minAmount }).AsList();
}
```

FILE: FindPaymentsForReview.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
    // TODO: PLACEHOLDER, known to be wrong. The input does not contain the class PaymentLimits.
    // Replace it with the real value of PaymentLimits.ReviewThreshold.
    private const decimal ReviewThreshold = 1000m;

    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[Amount] >= @limit
        """;

    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
        => connection.Query<PaymentRow>(Sql, new { limit = ReviewThreshold }).AsList();
}
```

FILE: FindPaymentsOfOrder.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsOfOrderQuery
{
    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[OrderId] = @orderId
        """;

    public static List<PaymentRow> FindPaymentsOfOrder(IDbConnection connection, int orderId)
        => connection.Query<PaymentRow>(Sql, new { orderId }).AsList();
}
```

FILE: FindOrdersInWeek.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersInWeekQuery
{
    // TODO: known to differ from the source. The input does not contain the definition of the HQL function
    // week() (probably registered in a custom dialect). Replace DATEPART(week, ...) with its real SQL.
    private const string Sql = """
        SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE DATEPART(week, o.[PlacedAt]) = @week
        """;

    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
        => connection.Query<ShopOrder>(Sql, new { week }).AsList();
}
```

FILE: FindOrdersOfCustomer.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersOfCustomerQuery
{
    private const string Sql = """
        SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[CustomerId] = @customerId
        ORDER BY o.[PlacedAt]
        """;

    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
        => connection.Query<ShopOrder>(Sql, new { customerId }).AsList();
}
```

FILE: FindOpenOrderCounts.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOpenOrderCountsQuery
{
    private const string Sql = """
        SELECT o.[CustomerId] AS [CustomerId], COUNT_BIG(o.[OrderId]) AS [OpenOrders]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[IsCancelled] = 0
        GROUP BY o.[CustomerId]
        """;

    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
        => connection.Query(Sql).AsList();
}
```

REPORT:
```json
{
  "model": "Claude by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "STATUS: the translation is incomplete. In the check, FindPaymentsOfOrder, FindOrdersOfCustomer and FindOpenOrderCounts agreed with the source; FindCardPayments, FindPaymentsForReview and FindOrdersInWeek returned other rows. Each of these three depends on a definition that the input does not contain. I did not go on trying values against the check, because a value that happens to match the test data would not be established as the real one.",
    "FindCardPayments (NOT equivalent): Shop.hbm.xml maps only the abstract class Payment with the discriminator column PaymentType; the subclass mappings of CardPayment and BankTransfer, and so their discriminator values, are missing. The value 'CARD' is a placeholder. The check showed that both 'CARD' and NHibernate's default 'Shop.CardPayment' return other rows than the source. Needed: the discriminator-value of CardPayment, to be set in the constant CardPaymentType.",
    "FindPaymentsForReview (NOT equivalent): the class PaymentLimits is missing, so the value of PaymentLimits.ReviewThreshold is unknown. The value 1000 is an invented placeholder, and the check showed that it returns other rows than the source. Needed: the real value, to be set in the constant ReviewThreshold.",
    "FindOrdersInWeek (NOT equivalent): as far as I know, week() is not a function that NHibernate's SQL Server dialects register, and it is not a T-SQL function, so I assume that a custom dialect or configuration missing from the input defines it. DATEPART(week, ...) is the plain reading; the check showed that both DATEPART(week, ...) and DATEPART(iso_week, ...) return other rows than the source. Needed: the SQL template registered for week().",
    "Payment stays abstract as in the input, so FindPaymentsForReview and FindPaymentsOfOrder return the added class PaymentRow, which carries the members of Payment. Unlike the source, the rows do not tell whether a payment is a CardPayment or a BankTransfer.",
    "The virtual modifiers are dropped, because they served only NHibernate's proxies. CardLast4 and Iban are nullable strings, because their columns allow NULL.",
    "BankTransfer.Iban is assumed to map to the column Iban and CardPayment.CardLast4 to the column CardLast4, because the subclass mappings are missing.",
    "FindOpenOrderCounts uses COUNT_BIG, because count() in HQL returns a 64-bit integer.",
    "FindOrdersOfCustomer orders by PlacedAt only, as the source does; the order of orders with the same PlacedAt is undefined in both."
  ]
}
```
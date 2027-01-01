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

// Concrete row class with the members of the abstract Payment, which Dapper cannot instantiate.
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

FILE: FindCardPaymentsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    // UNRESOLVED: the input does not contain the subclass mapping of CardPayment, so its
    // discriminator value is unknown. This is NHibernate's default (the full class name),
    // and the check showed that it does not return the source rows. Replace it with the real value.
    private const string CardDiscriminator = "Shop.CardPayment";

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        const string sql = """
            SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[CardLast4]
            FROM [{{schema}}].[Payments] AS p
            WHERE p.[PaymentType] = @paymentType AND p.[Amount] >= @minAmount
            """;
        return connection.Query<CardPayment>(sql, new { paymentType = CardDiscriminator, minAmount }).ToList();
    }
}
```

FILE: FindPaymentsForReviewQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
    // UNRESOLVED: the input does not contain PaymentLimits, so the value of
    // PaymentLimits.ReviewThreshold is unknown. This is a placeholder, and the check showed
    // that it does not return the source rows. Replace it with the real value.
    private const decimal ReviewThreshold = 1000m;

    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
    {
        const string sql = """
            SELECT p.[PaymentId], p.[OrderId], p.[Amount]
            FROM [{{schema}}].[Payments] AS p
            WHERE p.[Amount] >= @limit
            """;
        return connection.Query<PaymentRow>(sql, new { limit = ReviewThreshold }).ToList();
    }
}
```

FILE: FindPaymentsOfOrderQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindPaymentsOfOrderQuery
{
    public static List<PaymentRow> FindPaymentsOfOrder(IDbConnection connection, int orderId)
    {
        const string sql = """
            SELECT p.[PaymentId], p.[OrderId], p.[Amount]
            FROM [{{schema}}].[Payments] AS p
            WHERE p.[OrderId] = @orderId
            """;
        return connection.Query<PaymentRow>(sql, new { orderId }).ToList();
    }
}
```

FILE: FindOrdersInWeekQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersInWeekQuery
{
    // UNRESOLVED: the input does not contain the registration of the HQL function week(),
    // so the SQL it renders is unknown. DATEPART(week, ...) is a placeholder, and the check
    // showed that it does not return the source rows. Replace it with the real expression.
    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
    {
        const string sql = """
            SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE DATEPART(week, o.[PlacedAt]) = @week
            """;
        return connection.Query<ShopOrder>(sql, new { week }).ToList();
    }
}
```

FILE: FindOrdersOfCustomerQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersOfCustomerQuery
{
    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = """
            SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE o.[CustomerId] = @customerId
            ORDER BY o.[PlacedAt]
            """;
        return connection.Query<ShopOrder>(sql, new { customerId }).ToList();
    }
}
```

FILE: FindOpenOrderCountsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOpenOrderCountsQuery
{
    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
    {
        const string sql = """
            SELECT o.[CustomerId] AS [CustomerId], COUNT_BIG(o.[OrderId]) AS [OpenOrders]
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE o.[IsCancelled] = 0
            GROUP BY o.[CustomerId]
            """;
        return connection.Query(sql).ToList();
    }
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
    "STATUS: the translation is incomplete. In the check, FindPaymentsOfOrder, FindOrdersOfCustomer and FindOpenOrderCounts returned the same rows as the source. FindCardPayments, FindPaymentsForReview and FindOrdersInWeek returned other rows, because each depends on a definition that is missing from the input. Their code holds marked placeholders that are known to be wrong.",
    "FindCardPayments, missing: the subclass mapping of CardPayment (and BankTransfer) with its discriminator-value; Shop.hbm.xml maps only the root class Payment. The placeholder is NHibernate's default, the full class name 'Shop.CardPayment'. The check also rejected PaymentType = 'CARD', 'CardPayment' and 'CC', and the condition CardLast4 IS NOT NULL in place of the discriminator. Needed: the real discriminator value. It is also assumed that CardLast4 maps to the column of the same name.",
    "FindPaymentsForReview, missing: the class PaymentLimits with the constant ReviewThreshold. The placeholder is 1000. The check also rejected 100, 250, 500 and 10000. Needed: the real value.",
    "FindOrdersInWeek, missing: the registration of the HQL function week(), which I believe is not a built-in function of NHibernate's SQL Server dialects and so probably comes from a custom dialect or configuration. The placeholder is DATEPART(week, PlacedAt). The check also rejected DATEPART(iso_week, ...), seven-day blocks counted from January 1, weeks starting on Monday with week 1 containing January 1, and DATEPART(week, ...) - 1. Needed: the SQL that the function renders.",
    "I stopped trying values after five checks: a value found by trial could agree with the test data without being the value of the application.",
    "Payment stays abstract as in the input, so FindPaymentsForReview and FindPaymentsOfOrder return the concrete class PaymentRow with the members PaymentId, OrderId and Amount. The subclass of each payment and its CardLast4 or Iban are not returned by these two queries.",
    "FindOpenOrderCounts uses COUNT_BIG because count() in HQL returns a 64-bit integer.",
    "FindOrdersOfCustomer orders by PlacedAt only, as the source does; the order of orders with the same PlacedAt is undefined in both.",
    "The virtual modifiers were dropped, since Dapper needs no proxies, and the nullable columns CardLast4 and Iban are typed string?."
  ]
}
```
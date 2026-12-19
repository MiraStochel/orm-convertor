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
    {
        const string sql =
            "SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[CardLast4] " +
            "FROM [{{schema}}].[Payments] p " +
            "WHERE p.[CardLast4] IS NOT NULL AND p.[Amount] >= @minAmount";
        return connection.Query<CardPayment>(sql, new { minAmount }).ToList();
    }
}
```

FILE: FindPaymentsForReview.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
    // PaymentLimits.ReviewThreshold is not part of the input; value assumed.
    private const decimal ReviewThreshold = 1000m;

    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
    {
        const string sql =
            "SELECT p.[PaymentId], p.[OrderId], p.[Amount] " +
            "FROM [{{schema}}].[Payments] p " +
            "WHERE p.[Amount] >= @limit";
        return connection.Query<PaymentRow>(sql, new { limit = ReviewThreshold }).ToList();
    }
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
    {
        const string sql =
            "SELECT p.[PaymentId], p.[OrderId], p.[Amount] " +
            "FROM [{{schema}}].[Payments] p " +
            "WHERE p.[OrderId] = @orderId";
        return connection.Query<PaymentRow>(sql, new { orderId }).ToList();
    }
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
    {
        const string sql =
            "SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled] " +
            "FROM [{{schema}}].[ShopOrders] o " +
            "WHERE DATEPART(week, o.[PlacedAt]) = @week";
        return connection.Query<ShopOrder>(sql, new { week }).ToList();
    }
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
    {
        const string sql =
            "SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled] " +
            "FROM [{{schema}}].[ShopOrders] o " +
            "WHERE o.[CustomerId] = @customerId " +
            "ORDER BY o.[PlacedAt], o.[OrderId]";
        return connection.Query<ShopOrder>(sql, new { customerId }).ToList();
    }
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
    {
        const string sql =
            "SELECT o.[CustomerId] AS CustomerId, COUNT(o.[OrderId]) AS OpenOrders " +
            "FROM [{{schema}}].[ShopOrders] o " +
            "WHERE o.[IsCancelled] = 0 " +
            "GROUP BY o.[CustomerId]";
        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "PaymentLimits.ReviewThreshold is used by FindPaymentsForReview but is not defined anywhere in the input. I assumed the value 1000m and put it in a private const inside FindPaymentsForReviewQuery. If the real value differs, that one constant must be changed; the comparison is Amount >= threshold, as in the source HQL.",
    "The mapping file only maps the abstract class Payment with a discriminator column PaymentType. CardPayment and BankTransfer are not mapped as subclasses and no discriminator values are given, so the real PaymentType values are unknown. FindCardPayments therefore selects card payments with CardLast4 IS NOT NULL instead of filtering on PaymentType. This may differ from the source if a card row has a NULL CardLast4 or a non-card row has a CardLast4.",
    "FindPaymentsForReview and FindPaymentsOfOrder return a new row class PaymentRow with PaymentId, OrderId and Amount, the members of Payment. They do not filter on PaymentType, so they return every payment row, as the HQL on the root class does.",
    "The entity classes lose 'virtual' (Dapper needs no proxies). CardLast4 and Iban are string? because their columns are nullable; Name is string with an empty default because its column is NOT NULL. Payment stays abstract, and CardPayment and BankTransfer inherit from it.",
    "NHibernate's MsSql dialect translates HQL week(x) to DATEPART(week, x), so FindOrdersInWeek uses DATEPART(week, PlacedAt) = @week. The result depends on the server's DATEFIRST setting, as it does in the source.",
    "FindOrdersOfCustomer orders by PlacedAt as in the source. I added OrderId as a secondary key so that ties come out in a stable order. The source leaves ties unspecified.",
    "FindOpenOrderCounts selects IsCancelled = 0 (false) and returns the columns CustomerId and OpenOrders; COUNT yields an int, as NHibernate's count does.",
    "Because a class cannot have a member with its own name, the static query classes are named <Method>Query, for example FindCardPaymentsQuery. The methods keep the source names and parameter names.",
    "No table attributes or mapping code are used. Dapper maps columns to properties by name, and the schema placeholder appears in every SQL text as [{{schema}}].[Table].",
    "No tool, search, memory, custom instruction, project or file was used or supplied."
  ]
}
```
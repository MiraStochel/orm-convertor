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

// Concrete row class for queries over the abstract class Payment, which Dapper cannot instantiate.
public class PaymentRow : Payment
{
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
    // UNRESOLVED: the input does not contain the subclass mapping of CardPayment, so its
    // discriminator value is unknown. N'CARD' is a placeholder that is known not to return
    // the rows of the source; replace it with the discriminator-value of the real mapping.
    private const string Sql = @"
SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[CardLast4]
FROM [{{schema}}].[Payments] AS p
WHERE p.[PaymentType] = N'CARD'
  AND p.[Amount] >= @minAmount";

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
        => connection.Query<CardPayment>(Sql, new { minAmount }).ToList();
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
    // UNRESOLVED: the input does not contain PaymentLimits, so the value of
    // PaymentLimits.ReviewThreshold is unknown. 1000 is a placeholder that is known not to
    // return the rows of the source; replace it with the real value.
    private const decimal ReviewThreshold = 1000m;

    private const string Sql = @"
SELECT p.[PaymentId], p.[OrderId], p.[Amount]
FROM [{{schema}}].[Payments] AS p
WHERE p.[Amount] >= @limit";

    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
        => connection.Query<PaymentRow>(Sql, new { limit = ReviewThreshold }).ToList();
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
    private const string Sql = @"
SELECT p.[PaymentId], p.[OrderId], p.[Amount]
FROM [{{schema}}].[Payments] AS p
WHERE p.[OrderId] = @orderId";

    public static List<PaymentRow> FindPaymentsOfOrder(IDbConnection connection, int orderId)
        => connection.Query<PaymentRow>(Sql, new { orderId }).ToList();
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
    // UNRESOLVED: the input does not contain the definition of the HQL function week().
    // DATEPART(week, ...) is a placeholder that is known not to return the rows of the source;
    // replace it with the SQL that the application's dialect registers for week().
    private const string Sql = @"
SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
FROM [{{schema}}].[ShopOrders] AS o
WHERE DATEPART(week, o.[PlacedAt]) = @week";

    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
        => connection.Query<ShopOrder>(Sql, new { week }).ToList();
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
    private const string Sql = @"
SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
FROM [{{schema}}].[ShopOrders] AS o
WHERE o.[CustomerId] = @customerId
ORDER BY o.[PlacedAt]";

    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
        => connection.Query<ShopOrder>(Sql, new { customerId }).ToList();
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
    private const string Sql = @"
SELECT o.[CustomerId] AS [CustomerId], COUNT_BIG(o.[OrderId]) AS [OpenOrders]
FROM [{{schema}}].[ShopOrders] AS o
WHERE o.[IsCancelled] = 0
GROUP BY o.[CustomerId]";

    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
        => connection.Query(Sql).ToList();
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
    "STATUS: this translation is incomplete. In the check tool, FindPaymentsOfOrder, FindOrdersOfCustomer and FindOpenOrderCounts returned the same rows as the source. FindCardPayments, FindPaymentsForReview and FindOrdersInWeek returned different rows, because each depends on a definition the input does not contain. They hold marked placeholders and must not be used until the real definitions are filled in.",
    "FindCardPayments, MISSING: Shop.hbm.xml maps only the abstract class Payment with the discriminator column PaymentType; the subclass mappings of CardPayment and BankTransfer, with their discriminator values, are absent. The placeholder is PaymentType = N'CARD'. The check also reported different rows for N'CardPayment', for N'Shop.CardPayment' (which I believe is NHibernate's default, the full class name) and for the filter CardLast4 IS NOT NULL. Needed: the discriminator-value of CardPayment and any further attribute of its mapping, such as a where clause or a different column for CardLast4.",
    "FindPaymentsForReview, MISSING: the class PaymentLimits is absent, so the value of ReviewThreshold is unknown. The placeholder is 1000. The check also reported different rows for 500 and 10000. I did not search further for a value, because a number that merely fits the test data would not establish the real constant. Needed: the value of PaymentLimits.ReviewThreshold.",
    "FindOrdersInWeek, MISSING: the HQL function week() is, as far as I know, not a function of the standard SQL Server dialects of NHibernate, so the application probably registers it in a custom dialect or configuration that is absent. The placeholder is DATEPART(week, PlacedAt). The check also reported different rows for DATEPART(iso_week, ...), for weeks starting on Monday with January 1 in week 1, and for seven-day blocks counted from January 1. Needed: the SQL registered for week().",
    "The columns CardLast4 and Iban are assumed to map to the properties of the same names; the input has no mapping for them.",
    "Payment stays abstract as in the input, so FindPaymentsForReview and FindPaymentsOfOrder return the added concrete class PaymentRow, which inherits the members of Payment. The concrete subclass of each payment is not reproduced.",
    "FindPaymentsForReview and FindPaymentsOfOrder do not filter on PaymentType, on the assumption that NHibernate adds no discriminator condition to a query on the root class.",
    "FindOrdersOfCustomer orders by PlacedAt only, as the source does; the order of rows with equal PlacedAt is not defined in either version.",
    "FindOpenOrderCounts uses COUNT_BIG so that OpenOrders is a 64-bit integer, like the result of count() in HQL.",
    "The virtual modifiers were dropped because Dapper creates no proxies. Nullable columns are typed string? and the NOT NULL column Name is initialised with null!."
  ]
}
```
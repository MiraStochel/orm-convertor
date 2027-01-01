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

// Concrete row class for the queries over the abstract class Payment,
// which Dapper cannot instantiate.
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
    // ASSUMPTION: the input has no subclass mapping for CardPayment, so its
    // discriminator value is unknown. The subquery infers it from the data: it is
    // the PaymentType of the rows that carry a CardLast4. Once the real value is
    // known, replace the IN condition with p.[PaymentType] = N'<value>'.
    private const string Sql = @"
SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[CardLast4]
FROM [{{schema}}].[Payments] AS p
WHERE p.[PaymentType] IN (
        SELECT c.[PaymentType]
        FROM [{{schema}}].[Payments] AS c
        WHERE c.[CardLast4] IS NOT NULL)
  AND p.[Amount] >= @minAmount;";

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
    // ASSUMPTION: the input uses PaymentLimits.ReviewThreshold but does not contain
    // its definition. 500 is a guess without evidence; replace it with the real value.
    private const decimal ReviewThreshold = 500m;

    private const string Sql = @"
SELECT p.[PaymentId], p.[OrderId], p.[Amount]
FROM [{{schema}}].[Payments] AS p
WHERE p.[Amount] >= @limit;";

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
WHERE p.[OrderId] = @orderId;";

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
    // ASSUMPTION: the input does not show how the HQL function week() is registered.
    // The ISO 8601 week is assumed, because DATEPART(week, ...) returned other rows
    // than the source query.
    private const string Sql = @"
SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
FROM [{{schema}}].[ShopOrders] AS o
WHERE DATEPART(iso_week, o.[PlacedAt]) = @week;";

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
ORDER BY o.[PlacedAt];";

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
    // COUNT_BIG keeps the 64-bit count that NHibernate returns for count().
    private const string Sql = @"
SELECT o.[CustomerId] AS [CustomerId], COUNT_BIG(o.[OrderId]) AS [OpenOrders]
FROM [{{schema}}].[ShopOrders] AS o
WHERE o.[IsCancelled] = 0
GROUP BY o.[CustomerId];";

    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
        => connection.Query<dynamic>(Sql).ToList();
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction about how to state time estimates; it has no bearing on this task and was not used."
  ],
  "assumptions": [
    "MISSING INPUT, MUST BE CHECKED - PaymentLimits.ReviewThreshold: the class PaymentLimits is not in the input, and neither the input nor the check reveals its value. The earlier placeholder 1000 returned other rows than the source. FindPaymentsForReview now uses 500m, which is again a guess without evidence, so the query may well still return the wrong rows. Replace the constant in FindPaymentsForReview.cs with the real value.",
    "MISSING INPUT, MUST BE CHECKED - discriminator value of CardPayment: the subclass mappings of CardPayment and BankTransfer are not in the input. The earlier guess N'CARD' returned other rows than the source, which under the case-insensitive collation also speaks against 'Card'. Instead of guessing another literal, FindCardPayments infers the value from the data: it takes the rows whose PaymentType occurs on at least one payment with a non-null CardLast4. This assumes that CardLast4 is filled only for card payments and for at least one of them; a card payment with a null CardLast4 is still found. It is a substitute for the real literal, which should replace the subquery in FindCardPayments.cs once it is known.",
    "MISSING INPUT, MUST BE CHECKED - HQL function week(): as far as I know, the SQL Server dialects of NHibernate do not register it, so it presumably comes from a custom dialect or configuration that is not in the input. DATEPART(week, PlacedAt) returned other rows than the source, so the ISO 8601 week, DATEPART(iso_week, PlacedAt), is now assumed as the most likely alternative. It is not confirmed; if the real registration uses another expression, FindOrdersInWeek.cs must be changed.",
    "The properties CardLast4 and Iban are assumed to be mapped to the columns of the same names, because their subclass mappings are missing. Both are nullable strings, as the columns allow NULL.",
    "The queries over Payment have no filter on PaymentType, because NHibernate adds none for the root class of a hierarchy unless the discriminator is declared with force=\"true\". Every PaymentType value in the table is assumed to belong to a mapped subclass; NHibernate would throw on an unknown value, while the translation returns the row.",
    "Payment stays abstract, as in the input. Since Dapper cannot instantiate it, FindPaymentsForReview and FindPaymentsOfOrder return the added class PaymentRow, which inherits PaymentId, OrderId and Amount. It does not carry the concrete subtype or the subtype members CardLast4 and Iban, because the task asks for the members of Payment.",
    "FindOpenOrderCounts uses COUNT_BIG, because NHibernate's count() returns a 64-bit integer; OpenOrders is therefore a long.",
    "FindOrdersOfCustomer orders by PlacedAt only, as the source does. The order of orders with an equal PlacedAt is undefined in both versions, and no tie-breaker was added.",
    "minAmount is passed as an ordinary decimal parameter. NHibernate may round a parameter to the scale it sets for the decimal type; values with at most two decimals, like the Amount column, are assumed, for which this makes no difference.",
    "The virtual modifiers were dropped, because they only serve NHibernate's proxies.",
    "Each query class is named after its method with the suffix Query, because a C# class cannot contain a method with its own name.",
    "I neither compiled nor ran this version of the code. The three changed queries (FindCardPayments, FindPaymentsForReview, FindOrdersInWeek) have not been checked against the source; the other files are unchanged from the version that was checked."
  ]
}
```
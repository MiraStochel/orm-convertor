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
    // discriminator value is unknown. Replace 'CARD' if the real mapping differs.
    private const string Sql = @"
SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[CardLast4]
FROM [{{schema}}].[Payments] AS p
WHERE p.[PaymentType] = N'CARD'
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
    // its definition. 1000 is a placeholder; replace it with the real value.
    private const decimal ReviewThreshold = 1000m;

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
    // DATEPART(week, ...) is assumed; use iso_week if the real registration does.
    private const string Sql = @"
SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
FROM [{{schema}}].[ShopOrders] AS o
WHERE DATEPART(week, o.[PlacedAt]) = @week;";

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
    "MISSING INPUT, MUST BE CHECKED - discriminator value of CardPayment: Shop.hbm.xml maps only the abstract class Payment with the discriminator column PaymentType; the subclass mappings of CardPayment and BankTransfer, with their discriminator values, are not in the input. FindCardPayments filters on PaymentType = N'CARD', which is a guess (under the case-insensitive collation it also matches 'Card'). NHibernate's default, the full class name, is unlikely because 'Shop.BankTransfer' has 17 characters and the column holds 16. If the real value differs, FindCardPayments returns wrong or no rows; correct the literal in FindCardPayments.cs.",
    "MISSING INPUT, MUST BE CHECKED - PaymentLimits.ReviewThreshold: the class PaymentLimits is not in the input, so its value is unknown. FindPaymentsForReview uses the placeholder 1000m in a private constant, so that the files compile. The value is a guess and has to be replaced with the real one in FindPaymentsForReview.cs, otherwise the query can return the wrong rows.",
    "MISSING INPUT, MUST BE CHECKED - HQL function week(): as far as I know, the SQL Server dialects of NHibernate do not register it, so it presumably comes from a custom dialect or configuration that is not in the input. It is translated as DATEPART(week, PlacedAt), which depends on DATEFIRST (7 in the caller's session) and starts week 1 on January 1. If the real registration uses iso_week or another expression, the rows differ and FindOrdersInWeek.cs must be changed.",
    "The properties CardLast4 and Iban are assumed to be mapped to the columns of the same names, because their subclass mappings are missing. Both are nullable strings, as the columns allow NULL.",
    "The queries over Payment have no filter on PaymentType, because NHibernate adds none for the root class of a hierarchy unless the discriminator is declared with force=\"true\". Every PaymentType value in the table is assumed to belong to a mapped subclass; NHibernate would throw on an unknown value, while the translation returns the row.",
    "Payment stays abstract, as in the input. Since Dapper cannot instantiate it, FindPaymentsForReview and FindPaymentsOfOrder return the added class PaymentRow, which inherits PaymentId, OrderId and Amount. It does not carry the concrete subtype or the subtype members CardLast4 and Iban, because the task asks for the members of Payment.",
    "FindOpenOrderCounts uses COUNT_BIG, because NHibernate's count() returns a 64-bit integer on SQL Server; OpenOrders is therefore a long.",
    "FindOrdersOfCustomer orders by PlacedAt only, as the source does. The order of orders with an equal PlacedAt is undefined in both versions, and no tie-breaker was added.",
    "minAmount is passed as an ordinary decimal parameter. NHibernate may round a parameter to the scale it sets for the decimal type; values with at most two decimals, like the Amount column, are assumed, for which this makes no difference.",
    "The virtual modifiers were dropped, because they only serve NHibernate's proxies.",
    "Each query class is named after its method with the suffix Query, because a C# class cannot contain a method with its own name.",
    "The code was neither compiled nor run."
  ]
}
```
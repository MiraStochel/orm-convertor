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
    // ASSUMPTION: the input has no subclass mapping for CardPayment, so its
    // discriminator value is not known. Replace 'CARD' if the real mapping differs.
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
    // ASSUMPTION: the input uses PaymentLimits.ReviewThreshold but does not define it.
    // 1000 is a placeholder; replace it with the real value.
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
    // ASSUMPTION: the input does not define the HQL function week(). It is read as
    // DATEPART(week, ...); use DATEPART(iso_week, ...) if the real dialect registers ISO weeks.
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
    // COUNT_BIG keeps the 64-bit count that the HQL count() returns.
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's account email address; it was not used, and its value is not repeated here.",
    "The interface supplied agent instructions and environment details (working directory, operating system, shell, current date, model name, a note on time estimates); only the model name was used, for this report."
  ],
  "assumptions": [
    "MISSING INPUT, VALUE GUESSED - FindCardPayments: Shop.hbm.xml maps the discriminator column PaymentType but contains no subclass mapping for CardPayment or BankTransfer, so the discriminator value of CardPayment is unknown. The translation filters on PaymentType = N'CARD' (case-insensitive under the stated collation). NHibernate's default, the full class name, seems unlikely because 'Shop.BankTransfer' has 17 characters and the column holds 16. If the real value is not 'CARD', the query returns wrong rows and the literal in FindCardPayments.cs must be changed.",
    "MISSING INPUT, VALUE GUESSED - FindPaymentsForReview: PaymentLimits.ReviewThreshold is used but not defined in the input. The value 1000 is a placeholder with no basis in the input, kept as a constant in FindPaymentsForReview.cs. It must be replaced with the real value before the results can be relied on.",
    "MISSING INPUT, MEANING GUESSED - FindOrdersInWeek: the input does not define the HQL function week(), and to my knowledge the SQL Server dialects of NHibernate do not register it, so a custom dialect or function registration is probably missing. It is translated as DATEPART(week, PlacedAt), which depends on DATEFIRST (7 in the stated session). If the registration uses ISO weeks, it must be DATEPART(iso_week, PlacedAt), which gives different rows for many dates.",
    "CardPayment and BankTransfer are taken to be mapped as subclasses in the same table, with the columns CardLast4 and Iban, because the table has these columns and the classes have these properties.",
    "The queries over Payment apply no discriminator filter, as NHibernate applies none for the root class by default. Every PaymentType value in the table is assumed to belong to a mapped subclass; NHibernate would throw on an unknown value, while the translation returns the row.",
    "Payment stays abstract as in the input. FindPaymentsForReview and FindPaymentsOfOrder return the added concrete class PaymentRow, which inherits PaymentId, OrderId and Amount; the subclass columns CardLast4 and Iban are not part of these rows.",
    "FindOpenOrderCounts uses COUNT_BIG because the HQL count returns a 64-bit integer in NHibernate; OpenOrders is therefore a long.",
    "FindOrdersOfCustomer orders by PlacedAt only, as the source does. The order of orders with an equal PlacedAt is not determined in either version.",
    "The virtual modifiers were dropped because Dapper creates no proxies. CardLast4 and Iban are declared as nullable strings because their columns allow NULL.",
    "The code was neither compiled nor run."
  ]
}
```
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

// Not abstract, unlike the source class: Dapper has to instantiate it as a row class.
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
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    // ASSUMPTION: the input does not contain the subclass mapping of CardPayment,
    // so its discriminator value is not known. Verify it against Payments.PaymentType.
    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[CardLast4]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[PaymentType] = N'CARD'
          AND p.[Amount] >= @minAmount
        """;

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
        => connection.Query<CardPayment>(Sql, new { minAmount }).AsList();
}
```

FILE: FindPaymentsForReview.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
    // ASSUMPTION: placeholder value. The source reads PaymentLimits.ReviewThreshold,
    // whose definition is not in the input. Replace it with the real threshold.
    private const decimal ReviewThreshold = 1000m;

    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[Amount] >= @limit
        """;

    public static List<Payment> FindPaymentsForReview(IDbConnection connection)
        => connection.Query<Payment>(Sql, new { limit = ReviewThreshold }).AsList();
}
```

FILE: FindPaymentsOfOrder.cs | CSharpQuery
```csharp
using System.Collections.Generic;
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

    public static List<Payment> FindPaymentsOfOrder(IDbConnection connection, int orderId)
        => connection.Query<Payment>(Sql, new { orderId }).AsList();
}
```

FILE: FindOrdersInWeek.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersInWeekQuery
{
    // ASSUMPTION: the HQL function week() is registered outside the input and is
    // taken as DATEPART(week, ...), not as DATEPART(iso_week, ...).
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
using System.Collections.Generic;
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
using System.Collections.Generic;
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
        => connection.Query<dynamic>(Sql).AsList();
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied context beyond the message, none of which was used for the translation: the user's e-mail address, the working directory, platform, shell and OS version, the current date, general instructions for the agent (including one about time estimates), and the model name, which is used only in this report."
  ],
  "assumptions": [
    "UNVERIFIED, affects the rows of FindCardPayments: Shop.hbm.xml maps the discriminator column PaymentType but contains no subclass mapping for CardPayment or BankTransfer, so the discriminator values are missing from the input. I guessed 'CARD' for CardPayment; under the case-insensitive collation it also matches 'Card' and 'card'. NHibernate's default, the full class name, is unlikely because 'Shop.BankTransfer' has 17 characters and the column holds 16. If the real value differs, the literal in FindCardPayments.cs must be changed.",
    "UNVERIFIED, affects the rows of FindPaymentsForReview: PaymentLimits.ReviewThreshold is used by the source but not defined in the input. The value 1000 in FindPaymentsForReview.cs is an invented placeholder and must be replaced with the real threshold.",
    "UNVERIFIED, affects the rows of FindOrdersInWeek: to my knowledge week() is not a function that NHibernate's SQL Server dialects register, and T-SQL has no function of that name, so I assume a custom dialect or configuration outside the input registers it. I translated it as DATEPART(week, PlacedAt), which depends on DATEFIRST (7 in the caller's session). If the registration uses ISO weeks, it must be DATEPART(iso_week, PlacedAt).",
    "CardPayment.CardLast4 and BankTransfer.Iban are assumed to map to the columns of the same names, since their mappings are missing too.",
    "Payment is a concrete class instead of an abstract one, because Dapper must instantiate it. FindPaymentsForReview and FindPaymentsOfOrder return Payment rows with PaymentId, OrderId and Amount; they do not return CardPayment or BankTransfer instances, so the subtype and its own column are not carried.",
    "The two queries over Payment do not filter on PaymentType, as NHibernate adds no discriminator restriction for the root class by default. NHibernate would throw on a row with an unmapped discriminator value, whereas the translation returns it; I assume there are no such rows.",
    "OpenOrders is computed with COUNT_BIG, so that it is a 64-bit integer like the result of count() in NHibernate.",
    "FindOrdersOfCustomer orders by PlacedAt only, as the source does; the order of orders with equal PlacedAt is undefined in both versions.",
    "The virtual modifiers were dropped because Dapper uses no proxies. CardLast4 and Iban are nullable strings because their columns are nullable.",
    "Each query class carries the suffix Query, because a C# class cannot contain a method with its own name; the method names are those of the source.",
    "The code was not compiled or run."
  ]
}
```
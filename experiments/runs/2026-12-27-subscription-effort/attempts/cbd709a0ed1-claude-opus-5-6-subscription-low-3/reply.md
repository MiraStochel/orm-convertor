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

// Not abstract, unlike the source: Dapper has to instantiate it as the row class.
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
    // ASSUMPTION: the input holds no subclass mapping for CardPayment, so its
    // discriminator value is unknown. Replace 'CARD' with the mapped value.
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
    // ASSUMPTION: PaymentLimits.ReviewThreshold is not part of the input, so its
    // value is unknown. Replace this placeholder with the real value.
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
    // ASSUMPTION: HQL week() means DATEPART(week, ...), not DATEPART(iso_week, ...);
    // the input does not show the dialect that defines the function.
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
    // COUNT_BIG: HQL count() yields a 64-bit integer.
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
    "A system reminder with the user's e-mail address; not used in the translation",
    "A system prompt with environment details (agent identity, working directory, operating system, shell, date, model name, handling of downloaded files) and a guideline on time estimates; only the model name was used, for this report"
  ],
  "assumptions": [
    "UNRESOLVED, must be checked: Shop.hbm.xml maps no subclass for CardPayment or BankTransfer, so the discriminator value of CardPayment in Payments.PaymentType is not in the input. FindCardPayments filters on N'CARD', which is a guess. NHibernate's default, the full class name, is unlikely because 'Shop.BankTransfer' has 17 characters and the column holds 16. If the real value differs, the query returns wrong rows (probably none) until the literal is replaced.",
    "UNRESOLVED, must be checked: PaymentLimits.ReviewThreshold is used by FindPaymentsForReview but is not defined in the input. The constant 1000m is a placeholder guess; if the real value differs, the query can return wrong rows until it is replaced. The method takes no extra parameter because its source method has none.",
    "To be checked: the input does not show the NHibernate dialect or how it renders the HQL function week(). It is translated as DATEPART(week, ...), which under DATEFIRST 7 starts weeks on Sunday and puts 1 January in week 1. If the application registers week() as ISO week, DATEPART(iso_week, ...) is needed instead.",
    "The members CardLast4 and Iban are assumed to be mapped to the columns of the same names, as the missing subclass mappings do not show it. They are nullable because the columns are.",
    "Payment is a concrete class instead of an abstract one, so that Dapper can instantiate it as the row class of FindPaymentsForReview and FindPaymentsOfOrder. Rows of these queries are Payment objects, not CardPayment or BankTransfer objects, and carry only the members of Payment.",
    "The queries on the root class Payment have no filter on PaymentType, as NHibernate adds none for the root of a hierarchy by default. All rows are assumed to carry a discriminator value that the source application maps; NHibernate would throw on an unknown one, while the translation returns the row.",
    "FindOpenOrderCounts uses COUNT_BIG so that OpenOrders is a 64-bit integer, like the result of HQL count().",
    "FindOrdersOfCustomer orders by PlacedAt only, as the source does; the order of orders with equal PlacedAt is undefined in both versions.",
    "minAmount is compared at the scale the caller passes; values are assumed to have at most two decimal places, so any parameter scaling by NHibernate makes no difference.",
    "The virtual modifiers were dropped because Dapper uses no proxies."
  ]
}
```
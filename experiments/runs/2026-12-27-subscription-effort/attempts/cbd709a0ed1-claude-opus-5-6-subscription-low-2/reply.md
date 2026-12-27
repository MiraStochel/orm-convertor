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

// Not abstract: Dapper instantiates this class as the row class of the queries over all payments.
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

FILE: FindCardPaymentsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    // ASSUMPTION: the input does not contain the subclass mapping of CardPayment,
    // so its discriminator value is not known. Verify N'CARD' against the real mapping.
    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[CardLast4]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[PaymentType] = N'CARD'
          AND p.[Amount] >= @minAmount
        """;

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
        => connection.Query<CardPayment>(Sql, new { minAmount }).ToList();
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
    // ASSUMPTION: the input does not contain PaymentLimits, so the value of
    // PaymentLimits.ReviewThreshold is not known. 1000 is a placeholder; replace it with the real value.
    private const decimal ReviewThreshold = 1000m;

    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[Amount] >= @limit
        """;

    public static List<Payment> FindPaymentsForReview(IDbConnection connection)
        => connection.Query<Payment>(Sql, new { limit = ReviewThreshold }).ToList();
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
    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[OrderId] = @orderId
        """;

    public static List<Payment> FindPaymentsOfOrder(IDbConnection connection, int orderId)
        => connection.Query<Payment>(Sql, new { orderId }).ToList();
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
    // ASSUMPTION: the input does not show how the HQL function week() is registered.
    // DATEPART(week, ...) is used here, not DATEPART(iso_week, ...).
    private const string Sql = """
        SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE DATEPART(week, o.[PlacedAt]) = @week
        """;

    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
        => connection.Query<ShopOrder>(Sql, new { week }).ToList();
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
    private const string Sql = """
        SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[CustomerId] = @customerId
        ORDER BY o.[PlacedAt]
        """;

    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
        => connection.Query<ShopOrder>(Sql, new { customerId }).ToList();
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
    // COUNT_BIG returns a 64-bit integer, the type of count() in HQL.
    private const string Sql = """
        SELECT o.[CustomerId] AS [CustomerId], COUNT_BIG(o.[OrderId]) AS [OpenOrders]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[IsCancelled] = 0
        GROUP BY o.[CustomerId]
        """;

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
    "The interface supplied the user's e-mail address; ignored.",
    "The interface supplied a system prompt with agent and environment details (working directory, platform, shell, operating system, file-handling and time-estimate instructions, model name, current date); not used for the translation, except the model name in this report."
  ],
  "assumptions": [
    "MISSING INPUT, VERIFY - FindPaymentsForReview: PaymentLimits.ReviewThreshold is used by the source but its definition is not in the input. The value 1000 is a guessed placeholder, held in the constant ReviewThreshold of FindPaymentsForReviewQuery.cs. If the real value differs, the query can return different rows.",
    "MISSING INPUT, VERIFY - FindCardPayments: Shop.hbm.xml maps no subclass, so the discriminator value of CardPayment in Payments.PaymentType is not in the input. N'CARD' is a guess (case does not matter under the stated collation). The NHibernate default, the full class name, was judged unlikely because 'Shop.BankTransfer' has 17 characters and does not fit NVARCHAR(16). If the real value differs, the query returns wrong or no rows.",
    "MISSING INPUT, VERIFY - FindOrdersInWeek: the input does not show how the HQL function week() is registered, and to my knowledge the SQL Server dialects of NHibernate do not register it, so a custom dialect or registration is presumed. It is translated as DATEPART(week, ...), which depends on DATEFIRST (7 in the stated session). If the registration uses iso_week, the rows differ.",
    "The subclass properties CardPayment.CardLast4 and BankTransfer.Iban are not mapped in the given hbm.xml; they are assumed to map to the Payments columns of the same names. They are nullable strings because the columns are nullable.",
    "Payment is a concrete class instead of an abstract one, because Dapper must instantiate it as the row class of FindPaymentsForReview and FindPaymentsOfOrder. These rows carry only the members of Payment, not the subclass type or its columns.",
    "The two queries over Payment have no filter on PaymentType, since NHibernate adds none for the root class of a hierarchy unless the discriminator is forced. All stored PaymentType values are assumed to belong to mapped subclasses; NHibernate would throw on an unknown value, the translation returns the row.",
    "FindOpenOrderCounts uses COUNT_BIG so that OpenOrders is a 64-bit integer, as count() is in HQL.",
    "FindOrdersOfCustomer orders by PlacedAt only, as the source does; the order of orders with equal PlacedAt is undefined in both versions.",
    "The virtual modifiers were dropped because Dapper uses no proxies."
  ]
}
```
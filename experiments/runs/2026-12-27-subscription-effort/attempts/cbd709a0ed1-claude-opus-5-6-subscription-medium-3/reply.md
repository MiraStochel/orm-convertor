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

// Concrete row class for queries over the abstract class Payment, which Dapper cannot instantiate.
public class PaymentRow : Payment
{
}
```

FILE: FindCardPaymentsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    // ASSUMPTION: the input has no subclass mapping for CardPayment, so its
    // discriminator value is not known. Replace this value if the real one differs.
    private const string CardPaymentType = "CARD";

    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[CardLast4]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[PaymentType] = @paymentType
          AND p.[Amount] >= @minAmount
        """;

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
        => connection.Query<CardPayment>(Sql, new { paymentType = CardPaymentType, minAmount }).AsList();
}
```

FILE: FindPaymentsForReviewQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
    // ASSUMPTION: the input does not contain PaymentLimits, so the value of
    // PaymentLimits.ReviewThreshold is not known. Replace this value with the real one.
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

FILE: FindPaymentsOfOrderQuery.cs | CSharpQuery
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

    public static List<PaymentRow> FindPaymentsOfOrder(IDbConnection connection, int orderId)
        => connection.Query<PaymentRow>(Sql, new { orderId }).AsList();
}
```

FILE: FindOrdersInWeekQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersInWeekQuery
{
    // ASSUMPTION: the input does not define the HQL function week(); it is read as
    // DATEPART(week, ...), not as DATEPART(iso_week, ...).
    private const string Sql = """
        SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE DATEPART(week, o.[PlacedAt]) = @week
        """;

    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
        => connection.Query<ShopOrder>(Sql, new { week }).AsList();
}
```

FILE: FindOrdersOfCustomerQuery.cs | CSharpQuery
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

FILE: FindOpenOrderCountsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOpenOrderCountsQuery
{
    // COUNT_BIG keeps the 64-bit count that HQL count() returns.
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
    "System prompt of the interface: Claude Agent SDK identity, model name, current date, and working directory, platform and shell details; not used for the translation, except the model name for this report",
    "System prompt instruction on how to state time estimates; not applicable, not used",
    "System reminder with the user's email address; ignored, value not repeated here"
  ],
  "assumptions": [
    "MISSING INPUT, MUST BE CHECKED - FindPaymentsForReview: the class PaymentLimits is not in the input, so the value of PaymentLimits.ReviewThreshold is unknown. The 1000 in FindPaymentsForReviewQuery.cs is a placeholder guess with no basis in the input; unless it happens to match, the query returns different rows than the source. Replace the constant ReviewThreshold with the real value.",
    "MISSING INPUT, MUST BE CHECKED - FindCardPayments: Shop.hbm.xml has no subclass mapping for CardPayment or BankTransfer, so the discriminator value in PaymentType is unknown. 'CARD' is a guess (upper or lower case does not matter under the case-insensitive collation). NHibernate's default, the full class name, is unlikely, because 'Shop.BankTransfer' has 17 characters and the column holds 16. If the real value differs, the query returns no rows or wrong rows; replace the constant CardPaymentType.",
    "MISSING INPUT, MUST BE CHECKED - FindOrdersInWeek: the input does not define the HQL function week(). As far as I know the SQL Server dialects of NHibernate do not register it, so it probably comes from a custom dialect that was not supplied. It is translated as DATEPART(week, PlacedAt), which depends on DATEFIRST (7 in the caller's session). If the source registers ISO weeks, DATEPART(iso_week, PlacedAt) is needed instead.",
    "The members CardLast4 and Iban are taken to map to the columns of the same names, since their subclass mappings are missing.",
    "FindPaymentsForReview and FindPaymentsOfOrder do not filter on PaymentType: they query the root class of the hierarchy, and every row is taken to have a discriminator value the source maps.",
    "Payment stays abstract, so those two queries return the added row class PaymentRow, which inherits PaymentId, OrderId and Amount. The rows do not tell which subclass a payment belongs to and do not carry CardLast4 or Iban.",
    "FindOrdersOfCustomer orders by PlacedAt only, as the source does; the order of orders with the same PlacedAt is undefined in both versions.",
    "FindOpenOrderCounts uses COUNT_BIG, because HQL count() returns a 64-bit integer; OpenOrders is therefore a long.",
    "CardLast4 and Iban are nullable strings because their columns allow NULL; the virtual modifiers, needed only for NHibernate proxies, were dropped.",
    "The code was neither compiled nor run."
  ]
}
```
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
    // ASSUMPTION: the input does not contain the subclass mapping of CardPayment, so its
    // discriminator value is unknown. N'Card' is a guess; verify it against Payments.PaymentType.
    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[CardLast4]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[PaymentType] = N'Card'
          AND p.[Amount] >= @minAmount
        """;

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
    // ASSUMPTION: the input does not contain PaymentLimits, so the value of
    // PaymentLimits.ReviewThreshold is unknown. 1000 is a placeholder; replace it with the real value.
    private const decimal ReviewThreshold = 1000m;

    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[Amount] >= @limit
        """;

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
    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[OrderId] = @orderId
        """;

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
    // DATEPART(week, ...), which depends on DATEFIRST; the ISO 8601 week would be DATEPART(iso_week, ...).
    private const string Sql = """
        SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE DATEPART(week, o.[PlacedAt]) = @week
        """;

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

FILE: FindOpenOrderCounts.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOpenOrderCountsQuery
{
    // COUNT_BIG yields a 64-bit integer, the type that HQL count() returns.
    private const string Sql = """
        SELECT o.[CustomerId] AS [CustomerId], COUNT_BIG(o.[OrderId]) AS [OpenOrders]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[IsCancelled] = 0
        GROUP BY o.[CustomerId]
        """;

    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
        => connection.Query(Sql).ToList();
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "Claude Code system reminder containing the user's email address (ignored)",
    "System prompt of the Claude agent: general agent instructions, including a note on writing speed, and environment details such as working directory, operating system, shell, model name and current date (not used for the translation; the model name is used in this report)"
  ],
  "assumptions": [
    "UNRESOLVED, must be verified - FindCardPayments: Shop.hbm.xml contains no subclass mapping for CardPayment or BankTransfer, so the discriminator values stored in PaymentType are not known. The query filters on PaymentType = N'Card', which is a guess; under the case-insensitive collation it also matches 'CARD'. If the real value differs, the query returns wrong rows, and the literal must be replaced. NHibernate's default, the full class name, is unlikely because 'Shop.BankTransfer' has 17 characters and the column holds 16.",
    "UNRESOLVED, must be verified - FindPaymentsForReview: the class PaymentLimits is not in the input, so the value of PaymentLimits.ReviewThreshold is not known. The constant 1000 is an invented placeholder with no basis in the input; it stands in the query file so that the code compiles, and must be replaced with the real value, otherwise the rows may differ.",
    "UNRESOLVED, must be verified - FindOrdersInWeek: the input does not define the HQL function week(). To my knowledge the SQL Server dialects of NHibernate do not register it and T-SQL has no WEEK() function, so the source presumably relies on a custom dialect or function registration that was not supplied. It is translated as DATEPART(week, PlacedAt), which under DATEFIRST 7 counts weeks starting on Sunday, with week 1 containing January 1. If the registration means ISO weeks, DATEPART(iso_week, PlacedAt) is needed instead.",
    "CardLast4 and Iban are mapped to the columns of the same names, because their subclass mappings are missing from the input.",
    "FindPaymentsForReview and FindPaymentsOfOrder apply no discriminator filter, since NHibernate adds none for a query on the root class of a hierarchy. All PaymentType values in the table are assumed to belong to mapped subclasses; NHibernate would throw on an unknown value, while the translation returns the row.",
    "Payment stays abstract as in the input. The added class PaymentRow derives from it and carries only the members of Payment, so the concrete subtype, CardLast4 and Iban are not exposed by those two queries.",
    "FindOpenOrderCounts uses COUNT_BIG so that OpenOrders is a 64-bit integer, like the result of count() in HQL.",
    "FindOrdersOfCustomer orders by PlacedAt only, as the source does; the order of rows with equal PlacedAt is undefined in both versions.",
    "The virtual modifiers were dropped because Dapper uses no proxies. The nullable columns CardLast4 and Iban are typed string?, and Name is non-nullable.",
    "The code was neither compiled nor run."
  ]
}
```
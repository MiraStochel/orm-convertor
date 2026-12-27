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

FILE: FindCardPayments.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    // ASSUMPTION: the input has no subclass mapping for CardPayment, so its discriminator value
    // is not known. Check 'CARD' against the original mapping or the data in PaymentType.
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

FILE: FindPaymentsForReview.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
    // ASSUMPTION: PaymentLimits.ReviewThreshold is not part of the input, so its value is not known.
    // 1000 is a placeholder; replace it with the value of the original constant.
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
    // ASSUMPTION: the definition of the HQL function week() is not part of the input.
    // DATEPART(week, ...) is used; if the original means ISO weeks, use DATEPART(iso_week, ...).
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
    // COUNT_BIG returns a 64-bit integer, the type NHibernate gives for count() in HQL.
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
    "The interface supplied the user's email address; it was not used in the translation.",
    "The interface supplied environment information (working directory, platform, shell, operating system, current date, model name) and general agent instructions; only the model name was used, for this report."
  ],
  "assumptions": [
    "UNRESOLVED, must be checked - discriminator of CardPayment: Shop.hbm.xml contains no subclass mapping for CardPayment or BankTransfer, so the PaymentType value of card payments is not in the input. FindCardPayments filters on the guessed value N'CARD' (case-insensitive under the stated collation). If the real value differs, the query silently returns no or wrong rows. NHibernate's default, the full class name, seems unlikely, because 'Shop.BankTransfer' has 17 characters and does not fit NVARCHAR(16).",
    "UNRESOLVED, must be checked - PaymentLimits.ReviewThreshold: the class PaymentLimits is not in the input, so the threshold is unknown. FindPaymentsForReview uses the placeholder 1000m, which has no basis in the input; it must be replaced with the real value before the rows can be trusted. No reference to PaymentLimits was written, because it would not compile.",
    "UNRESOLVED, must be checked - week(): to my knowledge the SQL Server dialects of NHibernate register no HQL function week, so the source presumably relies on a custom dialect or function registration that is not in the input. It was translated as DATEPART(week, PlacedAt), which numbers weeks from January 1 and depends on DATEFIRST (7 here). If the original registration means ISO weeks, DATEPART(iso_week, PlacedAt) is needed and the results differ for some dates.",
    "The properties CardLast4 and Iban are assumed to map to the columns of the same name, since their subclass mappings are missing. Both are nullable strings because the columns are nullable.",
    "The queries over Payment have no filter on PaymentType, since NHibernate adds no discriminator restriction for the root class of a hierarchy unless it is forced. NHibernate would throw for a row with an unmapped discriminator value; the translation returns such a row.",
    "Payment stays abstract as in the input. The added class PaymentRow, derived from it, is the row class of FindPaymentsForReview and FindPaymentsOfOrder and carries only the members of Payment; the concrete subtype of each payment is not reproduced.",
    "FindOrdersOfCustomer orders by PlacedAt only, as the source does; the order of rows with equal PlacedAt is undefined in both.",
    "FindOpenOrderCounts uses COUNT_BIG so that OpenOrders is a 64-bit integer, as NHibernate returns it.",
    "The virtual modifiers were dropped, since they serve only NHibernate proxies. Name is initialised to an empty string to satisfy nullable reference types.",
    "The code was not compiled or run."
  ]
}
```
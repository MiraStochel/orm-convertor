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

public class CardPayment : Payment
{
    public string? CardLast4 { get; set; }
}

public class BankTransfer : Payment
{
    public string? Iban { get; set; }
}
```

FILE: PaymentRow.cs | CSharpEntity
```csharp
namespace Shop;

public class PaymentRow
{
    public int PaymentId { get; set; }
    public int OrderId { get; set; }
    public decimal Amount { get; set; }
}
```

FILE: PaymentLimits.cs | CSharpEntity
```csharp
namespace Shop;

public static class PaymentLimits
{
    public const decimal ReviewThreshold = 100.00m;
}
```

FILE: FindCardPayments.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCardPaymentsQuery
{
    private const string Sql = """
        SELECT PaymentId, OrderId, Amount
        FROM {{schema}}.Payments
        WHERE PaymentType = 'CardPayment' AND Amount >= @minAmount
        """;

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
        => connection.Query<CardPayment>(Sql, new { minAmount }).ToList();
}
```

FILE: FindPaymentsForReview.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
    private const string Sql = """
        SELECT PaymentId, OrderId, Amount
        FROM {{schema}}.Payments
        WHERE Amount >= @limit
        """;

    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
        => connection.Query<PaymentRow>(Sql, new { limit = PaymentLimits.ReviewThreshold }).ToList();
}
```

FILE: FindPaymentsOfOrder.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindPaymentsOfOrderQuery
{
    private const string Sql = """
        SELECT PaymentId, OrderId, Amount
        FROM {{schema}}.Payments
        WHERE OrderId = @orderId
        """;

    public static List<PaymentRow> FindPaymentsOfOrder(IDbConnection connection, int orderId)
        => connection.Query<PaymentRow>(Sql, new { orderId }).ToList();
}
```

FILE: FindOrdersInWeek.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrdersInWeekQuery
{
    private const string Sql = """
        SELECT OrderId, CustomerId, PlacedAt, IsCancelled
        FROM {{schema}}.ShopOrders
        WHERE DATEPART(ISO_WEEK, PlacedAt) = @week
        """;

    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
        => connection.Query<ShopOrder>(Sql, new { week }).ToList();
}
```

FILE: FindOrdersOfCustomer.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrdersOfCustomerQuery
{
    private const string Sql = """
        SELECT OrderId, CustomerId, PlacedAt, IsCancelled
        FROM {{schema}}.ShopOrders
        WHERE CustomerId = @customerId
        ORDER BY PlacedAt, OrderId
        """;

    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
        => connection.Query<ShopOrder>(Sql, new { customerId }).ToList();
}
```

FILE: FindOpenOrderCounts.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOpenOrderCountsQuery
{
    private const string Sql = """
        SELECT CustomerId, COUNT(OrderId) AS OpenOrders
        FROM {{schema}}.ShopOrders
        WHERE IsCancelled = 0
        GROUP BY CustomerId
        """;

    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
        => connection.Query<dynamic>(Sql).ToList();
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Payments.PaymentType holds the unqualified class names 'CardPayment' and 'BankTransfer' as discriminator values; no row carries the base value 'Payment'. The hbm file has no subclass mappings, so this is assumed.",
    "CardPayment is filtered by PaymentType = 'CardPayment'; polymorphic queries (FindPaymentsForReview, FindPaymentsOfOrder) read all rows of Payments regardless of discriminator.",
    "CardLast4 and Iban are not mapped in Shop.hbm.xml, so no query selects them; they stay null, as NHibernate would leave unmapped properties.",
    "PaymentLimits is referenced by the source but not included in the input. I created PaymentLimits.ReviewThreshold = 100.00m as a placeholder; its value must be set to the value the source uses, or the FindPaymentsForReview comparison will differ. PaymentLimits.cs carries the CSharpEntity role only because the role list has two values; it is not an entity.",
    "HQL week(o.PlacedAt) is assumed to translate to DATEPART(ISO_WEEK, ...) in NHibernate's SQL Server dialect. If the dialect used DATEPART(WK, ...) instead, results would differ for dates near year boundaries, because WK depends on DATEFIRST (7 in this environment).",
    "FindOrdersOfCustomer adds OrderId as a tie-breaker after PlacedAt so that the order is deterministic; the source orders only by PlacedAt, so ties may come back in a different order.",
    "FindCardPayments, FindPaymentsForReview, FindPaymentsOfOrder and FindOrdersInWeek have no ORDER BY, as the source has none; they are compared as unordered sets.",
    "Query class names carry a 'Query' suffix (for example FindCardPaymentsQuery) because a member cannot share its enclosing type's name; the method names match the source methods.",
    "FindPaymentsForReview and FindPaymentsOfOrder return PaymentRow, a concrete class with the members of Payment (PaymentId, OrderId, Amount), because the abstract Payment cannot be instantiated by Dapper.",
    "FindOpenOrderCounts returns List<dynamic> rows with CustomerId and OpenOrders; COUNT yields int, and IsCancelled = false is written as IsCancelled = 0 for the bit column.",
    "Entity classes are plain classes without 'virtual'; Payment stays abstract as in the input. Nullable reference types: Name is non-null with an empty-string initializer; CardLast4 and Iban are nullable.",
    "Using directives are limited to Dapper and System.Data in the query files; System, System.Collections.Generic and System.Linq come from the implicit usings the caller supplies.",
    "Every table is written as {{schema}}.<Table> in the SQL text, as the instructions require."
  ]
}
```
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
using System.Data;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    private const string Sql = """
        SELECT p.PaymentId, p.OrderId, p.Amount, p.CardLast4
        FROM [{{schema}}].[Payments] AS p
        WHERE p.PaymentType = 'CardPayment' AND p.Amount >= @minAmount
        """;

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
        => connection.Query<CardPayment>(Sql, new { minAmount }).ToList();
}
```

FILE: FindPaymentsForReviewQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
    // Value of PaymentLimits.ReviewThreshold in the source; that class is not part of the input.
    private const decimal ReviewThreshold = 500.00m;

    private const string Sql = """
        SELECT p.PaymentId, p.OrderId, p.Amount
        FROM [{{schema}}].[Payments] AS p
        WHERE p.Amount >= @limit
        """;

    public static List<Payment> FindPaymentsForReview(IDbConnection connection)
        => connection.Query<Payment>(Sql, new { limit = ReviewThreshold }).ToList();
}
```

FILE: FindPaymentsOfOrderQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsOfOrderQuery
{
    private const string Sql = """
        SELECT p.PaymentId, p.OrderId, p.Amount
        FROM [{{schema}}].[Payments] AS p
        WHERE p.OrderId = @orderId
        """;

    public static List<Payment> FindPaymentsOfOrder(IDbConnection connection, int orderId)
        => connection.Query<Payment>(Sql, new { orderId }).ToList();
}
```

FILE: FindOrdersInWeekQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersInWeekQuery
{
    private const string Sql = """
        SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE DATEPART(week, o.PlacedAt) = @week
        """;

    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
        => connection.Query<ShopOrder>(Sql, new { week }).ToList();
}
```

FILE: FindOrdersOfCustomerQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersOfCustomerQuery
{
    private const string Sql = """
        SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.CustomerId = @customerId
        ORDER BY o.PlacedAt
        """;

    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
        => connection.Query<ShopOrder>(Sql, new { customerId }).ToList();
}
```

FILE: FindOpenOrderCountsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOpenOrderCountsQuery
{
    private const string Sql = """
        SELECT o.CustomerId, CAST(COUNT(o.OrderId) AS BIGINT) AS OpenOrders
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.IsCancelled = 0
        GROUP BY o.CustomerId
        """;

    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
        => connection.Query<dynamic>(Sql).ToList();
}
```

REPORT:
```json
{
  "model": "Claude, an Anthropic model (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The placeholder {{schema}} is written literally in every table reference; it is not replaced by me.",
    "PaymentLimits.ReviewThreshold is not defined in the input. FindPaymentsForReviewQuery carries it as a private constant ReviewThreshold = 500.00m, which must be replaced with the real value or the rows will differ.",
    "The Shop.hbm.xml mapping has no subclass elements for CardPayment and BankTransfer, so the HQL 'from CardPayment' is assumed to select rows whose PaymentType equals 'CardPayment'. The discriminator values are assumed to be the unqualified class names 'CardPayment' and 'BankTransfer'.",
    "Payment is translated as a concrete class (Dapper cannot instantiate an abstract class). Queries over Payment return its three members (PaymentId, OrderId, Amount) for every payment type, as the polymorphic HQL does; CardPayment and BankTransfer are translated as subclasses carrying their own member.",
    "FindCardPayments returns CardPayment rows with PaymentId, OrderId, Amount and CardLast4, which are the members of the subclass and its base class.",
    "HQL week(o.PlacedAt) is assumed to translate to DATEPART(week, ...) on SQL Server; with the session DATEFIRST 7 both sides compute the same week number.",
    "HQL count() returns a 64-bit integer in NHibernate, so OpenOrders is cast to BIGINT to be read by Dapper as Int64.",
    "FindOrdersOfCustomer orders only by PlacedAt, as the HQL does, without a tie-breaker, so that the row order of ties is produced by the same SQL Server behaviour.",
    "Queries without an order in the source have no ORDER BY clause.",
    "Nullable database columns (CardLast4, Iban) are mapped to nullable string properties; non-null string properties are initialised to string.Empty.",
    "Each query class is named with the suffix Query (for example FindCardPaymentsQuery) because a class cannot carry a member with its own name; the method names are the source names.",
    "The virtual modifiers of the NHibernate entities are dropped, since Dapper needs no proxies.",
    "Entity files carry no using directives, because the types they use (string, int, decimal, DateTime, bool) need no using beyond the implicit System.",
    "The code was neither compiled nor run; no tool, search or file access was used."
  ]
}
```
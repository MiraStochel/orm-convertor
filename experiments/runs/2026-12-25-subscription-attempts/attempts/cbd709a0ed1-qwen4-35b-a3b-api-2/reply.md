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

// Concrete row type for the queries that select the members of the abstract Payment entity
// (Dapper cannot instantiate an abstract type). It carries PaymentId, OrderId and Amount.
public class PaymentRow : Payment
{
}
```

FILE: FindCardPayments.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCardPayments
{
    private const string Sql = @"SELECT p.PaymentId,
       p.OrderId,
       p.Amount,
       p.CardLast4
  FROM {{schema}}.Payments AS p
 WHERE p.Amount >= @minAmount";

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
        => connection.Query<CardPayment>(Sql, new { minAmount });
}
```

FILE: FindPaymentsForReview.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsForReview
{
    private const string Sql = @"SELECT p.PaymentId,
       p.OrderId,
       p.Amount
  FROM {{schema}}.Payments AS p
 WHERE p.Amount >= @limit";

    // PaymentLimits.ReviewThreshold is not defined by the input; see the report.
    private const decimal ReviewThreshold = 0m;

    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
        => connection.Query<PaymentRow>(Sql, new { limit = ReviewThreshold });
}
```

FILE: FindPaymentsOfOrder.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsOfOrder
{
    private const string Sql = @"SELECT p.PaymentId,
       p.OrderId,
       p.Amount
  FROM {{schema}}.Payments AS p
 WHERE p.OrderId = @orderId";

    public static List<PaymentRow> FindPaymentsOfOrder(IDbConnection connection, int orderId)
        => connection.Query<PaymentRow>(Sql, new { orderId });
}
```

FILE: FindOrdersInWeek.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersInWeek
{
    private const string Sql = @"SELECT o.OrderId,
       o.CustomerId,
       o.PlacedAt,
       o.IsCancelled
  FROM {{schema}}.ShopOrders AS o
 WHERE DATEPART(WEEK, o.PlacedAt) = @week";

    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
        => connection.Query<ShopOrder>(Sql, new { week });
}
```

FILE: FindOrdersOfCustomer.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersOfCustomer
{
    private const string Sql = @"SELECT o.OrderId,
       o.CustomerId,
       o.PlacedAt,
       o.IsCancelled
  FROM {{schema}}.ShopOrders AS o
 WHERE o.CustomerId = @customerId
 ORDER BY o.PlacedAt";

    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
        => connection.Query<ShopOrder>(Sql, new { customerId });
}
```

FILE: FindOpenOrderCounts.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOpenOrderCounts
{
    private const string Sql = @"SELECT o.CustomerId,
       COUNT(o.OrderId) AS OpenOrders
  FROM {{schema}}.ShopOrders AS o
 WHERE o.IsCancelled = 0
 GROUP BY o.CustomerId";

    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
        => connection.Query<dynamic>(Sql, new { });
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version was not disclosed to me by the runtime",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Payment is abstract in the input, and Dapper cannot materialise an abstract type, so FindPaymentsForReview and FindPaymentsOfOrder return the concrete row type PaymentRow (a subclass of Payment carrying PaymentId, OrderId, Amount), as the task's 'row class that carries the members of Payment' allows.",
    "PaymentLimits.ReviewThreshold is referenced by the input but never defined, so its value is unknowable from the message. It is kept as a private constant named ReviewThreshold in FindPaymentsForReview.cs with the value 0m, so that query returns every payment with Amount >= 0. The SQL parameter keeps the source name @limit.",
    "The mapping declares a discriminator on PaymentType but defines no subclass (and no discriminator-value), so no value in the data identifies a CardPayment or a BankTransfer. FindCardPayments therefore selects every row of {{schema}}.Payments with Amount >= @minAmount and maps CardLast4, without a PaymentType filter; adding a guessed filter value would be unknowable and would risk returning no rows.",
    "No query selects PaymentType, because no entity property of the input maps to it (Dapper ignores unmapped columns anyway).",
    "week(o.PlacedAt) is rendered as DATEPART(WEEK, o.PlacedAt), which is how NHibernate's SQL Server dialect renders the week() HQL function; it is evaluated with the session defaults given in the environment (DATEFIRST 7, language us_english), exactly as in the source.",
    "The HQL predicate 'o.IsCancelled = false' is rendered as 'IsCancelled = 0', since false is not a T-SQL literal and the column is BIT.",
    "FindOrdersOfCustomer is ordered only by PlacedAt, with no added tiebreaker, so its order matches the source.",
    "Each query file holds one public static class, named after the query method it contains (the source class names PaymentRepository/OrderRepository are repositories, which the task forbids, and one class cannot be declared twice per name).",
    "Entity property names and types are unchanged; non-nullable string properties (ShopCustomer.Name) carry '= null!;' and the nullable columns CardLast4/Iban are 'string?' so that the build with nullable reference types enabled stays free of warnings. Columns are matched by name (Dapper is case-insensitive, MatchNamesWithUnderscores stays false).",
    "No web search, no repository access, no code execution, no file reading or writing and no other tool was used, and no context beyond this message (no memory, saved facts, project or attached file) was supplied by the interface."
  ]
}
```
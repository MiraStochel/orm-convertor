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
}
```

FILE: BankTransfer.cs | CSharpEntity
```csharp
namespace Shop;

public class BankTransfer : Payment
{
}
```

FILE: PaymentRow.cs | CSharpEntity
```csharp
namespace Shop;

public class PaymentRow : Payment
{
}
```

FILE: FindCardPayments.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    private const string Sql = """
        SELECT p.PaymentId, p.OrderId, p.Amount
        FROM {{schema}}.Payments AS p
        WHERE p.PaymentType = 'CardPayment'
          AND p.Amount >= @minAmount
        """;

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
        => connection.Query<CardPayment>(Sql, new { minAmount = minAmount }).ToList();
}
```

FILE: FindPaymentsForReview.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
    private const decimal ReviewThreshold = 100.00m;

    private const string Sql = """
        SELECT p.PaymentId, p.OrderId, p.Amount
        FROM {{schema}}.Payments AS p
        WHERE p.Amount >= @limit
        """;

    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
        => connection.Query<PaymentRow>(Sql, new { limit = ReviewThreshold }).ToList();
}
```

FILE: FindPaymentsOfOrder.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsOfOrderQuery
{
    private const string Sql = """
        SELECT p.PaymentId, p.OrderId, p.Amount
        FROM {{schema}}.Payments AS p
        WHERE p.OrderId = @orderId
        """;

    public static List<PaymentRow> FindPaymentsOfOrder(IDbConnection connection, int orderId)
        => connection.Query<PaymentRow>(Sql, new { orderId = orderId }).ToList();
}
```

FILE: FindOrdersInWeek.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersInWeekQuery
{
    private const string Sql = """
        SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
        FROM {{schema}}.ShopOrders AS o
        WHERE DATEPART(week, o.PlacedAt) = @week
        """;

    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
        => connection.Query<ShopOrder>(Sql, new { week = week }).ToList();
}
```

FILE: FindOrdersOfCustomer.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersOfCustomerQuery
{
    private const string Sql = """
        SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
        FROM {{schema}}.ShopOrders AS o
        WHERE o.CustomerId = @customerId
        ORDER BY o.PlacedAt
        """;

    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
        => connection.Query<ShopOrder>(Sql, new { customerId = customerId }).ToList();
}
```

FILE: FindOpenOrderCounts.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOpenOrderCountsQuery
{
    private const string Sql = """
        SELECT o.CustomerId, COUNT(o.OrderId) AS OpenOrders
        FROM {{schema}}.ShopOrders AS o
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
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "PaymentLimits.ReviewThreshold is referenced by the source but not defined in the input. Since the translation must compile on its own, FindPaymentsForReview holds a private constant ReviewThreshold = 100.00m. The value is a guess: it must be replaced with the real threshold, otherwise the rows will differ.",
    "The mapping has no subclass elements for CardPayment or BankTransfer, so the discriminator values are unknown. I assumed PaymentType stores 'CardPayment' for card payments. NHibernate's default for an unmapped subclass would be the full class name (Shop.CardPayment), so this must be checked against the data.",
    "FindPaymentsForReview and FindPaymentsOfOrder apply no discriminator filter, so they return every payment type, as the polymorphic HQL query does.",
    "CardLast4 and Iban are not mapped in the hbm file and are not read by any query, so neither the subclass entities nor the SELECT lists contain them. CardPayment and BankTransfer are therefore empty subclasses of Payment.",
    "Payment is kept abstract, as in the input. PaymentRow derives from Payment so that it carries the members PaymentId, OrderId and Amount for the queries that return Payment rows, since Dapper needs a concrete type.",
    "The HQL function week(o.PlacedAt) is translated as DATEPART(week, ...). Its result depends on DATEFIRST, which the environment sets to 7 for both sides.",
    "FindOrdersOfCustomer keeps ORDER BY PlacedAt with no tie-breaker, as in the HQL. Rows with equal PlacedAt have no defined order in either version.",
    "FindOpenOrderCounts returns List<dynamic> with CustomerId (int) and OpenOrders (int from COUNT). The predicate IsCancelled = 0 equals the HQL 'IsCancelled = false' for a non-nullable bit column.",
    "The {{schema}} placeholder is written as the schema of every table reference, including the queries' SQL text.",
    "Entity properties are declared without the virtual keyword, and string properties are initialised to string.Empty for nullable reference types. Entity classes are one per file, with the file-scoped namespace Shop.",
    "Query files omit the implicit usings System, System.Collections.Generic and System.Linq, which the caller supplies. Each query file carries its own using directives for System.Data and Dapper.",
    "The decimal parameter minAmount is passed as the decimal it is, with no explicit SqlDbType or precision, relying on Dapper and SqlClient defaults."
  ]
}
```
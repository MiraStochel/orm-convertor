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

public class PaymentRow
{
    public int PaymentId { get; set; }
    public int OrderId { get; set; }
    public decimal Amount { get; set; }
}
```

FILE: FindCardPayments.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        const string sql = @"
SELECT PaymentId, OrderId, Amount, CardLast4
FROM {{schema}}.Payments
WHERE PaymentType = 'CardPayment'
  AND Amount >= @minAmount";

        return connection.Query<CardPayment>(sql, new { minAmount }).ToList();
    }
}
```

FILE: FindPaymentsForReview.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
    // Placeholder: the value of PaymentLimits.ReviewThreshold is not part of the input.
    // It must be set to the same value as the source application's constant.
    private const decimal ReviewThreshold = 100.00m;

    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
    {
        const string sql = @"
SELECT PaymentId, OrderId, Amount
FROM {{schema}}.Payments
WHERE Amount >= @limit";

        return connection.Query<PaymentRow>(sql, new { limit = ReviewThreshold }).ToList();
    }
}
```

FILE: FindPaymentsOfOrder.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsOfOrderQuery
{
    public static List<PaymentRow> FindPaymentsOfOrder(IDbConnection connection, int orderId)
    {
        const string sql = @"
SELECT PaymentId, OrderId, Amount
FROM {{schema}}.Payments
WHERE OrderId = @orderId";

        return connection.Query<PaymentRow>(sql, new { orderId }).ToList();
    }
}
```

FILE: FindOrdersInWeek.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersInWeekQuery
{
    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
    {
        const string sql = @"
SELECT OrderId, CustomerId, PlacedAt, IsCancelled
FROM {{schema}}.ShopOrders
WHERE DATEPART(week, PlacedAt) = @week";

        return connection.Query<ShopOrder>(sql, new { week }).ToList();
    }
}
```

FILE: FindOrdersOfCustomer.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersOfCustomerQuery
{
    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = @"
SELECT OrderId, CustomerId, PlacedAt, IsCancelled
FROM {{schema}}.ShopOrders
WHERE CustomerId = @customerId
ORDER BY PlacedAt";

        return connection.Query<ShopOrder>(sql, new { customerId }).ToList();
    }
}
```

FILE: FindOpenOrderCounts.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOpenOrderCountsQuery
{
    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
    {
        const string sql = @"
SELECT CustomerId, CAST(COUNT(OrderId) AS bigint) AS OpenOrders
FROM {{schema}}.ShopOrders
WHERE IsCancelled = 0
GROUP BY CustomerId";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no Dapper counterpart and the output allows only CSharpEntity and CSharpQuery files, so it is not translated into a file; its table names and column names are carried into the SQL texts and the entity classes.",
    "Payments is a single-table hierarchy: the discriminator column PaymentType holds 'CardPayment' or 'BankTransfer' (the class names). The input mapping does not map the subclasses, so these discriminator values are an assumption. FindCardPayments filters on 'CardPayment'; the polymorphic queries filter on nothing.",
    "PaymentLimits.ReviewThreshold is not in the input. FindPaymentsForReview uses a private constant ReviewThreshold = 100.00m as a placeholder; it must be replaced by the value of the source application's constant, or the rows will differ.",
    "The row class PaymentRow carries PaymentId, OrderId and Amount, the members of Payment. Payment itself is kept as an abstract entity class, and CardPayment and BankTransfer inherit from it.",
    "HQL week(o.PlacedAt) is translated to DATEPART(week, PlacedAt), with the session's DATEFIRST 7 applied by the server.",
    "count(o.OrderId) returns Int64 in NHibernate, so the count is CAST to bigint to match the value type of the source rows in FindOpenOrderCounts.",
    "FindOrdersOfCustomer keeps ORDER BY PlacedAt alone, as the source does, with no tie-breaker; rows with equal PlacedAt may come back in any order, as they would from the source query.",
    "FindPaymentsForReview and FindPaymentsOfOrder have no ORDER BY, as in the source.",
    "CardLast4 and Iban are nullable strings because the input does not constrain their columns; Name is a non-null string because its mapping is not-null.",
    "The virtual modifiers of the input are dropped, since the entity classes are plain classes without NHibernate proxies.",
    "ShopCustomer is translated as an entity class although no query in the input reads it.",
    "Each query class is named after its method with the suffix Query, and each file is named after its method with the extension .cs."
  ]
}
```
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
    private const string Sql = """
        SELECT p.PaymentId, p.OrderId, p.Amount, p.CardLast4
        FROM [{{schema}}].[Payments] AS p
        WHERE p.PaymentType = N'Shop.CardPayment' AND p.Amount >= @minAmount
        """;

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
        => connection.Query<CardPayment>(Sql, new { minAmount }).ToList();
}
```

FILE: FindPaymentsForReview.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
    // PaymentLimits.ReviewThreshold is not part of the input; this placeholder must be set to its value.
    private const decimal ReviewThreshold = 0m;

    private const string Sql = """
        SELECT p.PaymentId, p.OrderId, p.Amount
        FROM [{{schema}}].[Payments] AS p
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
        FROM [{{schema}}].[Payments] AS p
        WHERE p.OrderId = @orderId
        """;

    public static List<PaymentRow> FindPaymentsOfOrder(IDbConnection connection, int orderId)
        => connection.Query<PaymentRow>(Sql, new { orderId }).ToList();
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
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE DATEPART(week, o.PlacedAt) = @week
        """;

    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
        => connection.Query<ShopOrder>(Sql, new { week }).ToList();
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
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.CustomerId = @customerId
        ORDER BY o.PlacedAt
        """;

    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
        => connection.Query<ShopOrder>(Sql, new { customerId }).ToList();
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
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.IsCancelled = 0
        GROUP BY o.CustomerId
        """;

    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
        => connection.Query(Sql).ToList();
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model); exact model version not confirmed by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The discriminator value of CardPayment rows is 'Shop.CardPayment', the NHibernate default (the full entity name with the mapping namespace 'Shop'). FindCardPayments filters on it. If the stored values differ, that filter must change.",
    "The mapping contains no subclass elements for CardPayment and BankTransfer, so the source HQL 'from CardPayment' depends on NHibernate defaults not visible in the input. The translation assumes the stored rows are as described above.",
    "BankTransfer's default discriminator 'Shop.BankTransfer' has 17 characters and does not fit NVARCHAR(16). No translated query writes it; the translation does not check whether the data contains it.",
    "PaymentLimits.ReviewThreshold is not in the input. FindPaymentsForReviewQuery holds a placeholder constant ReviewThreshold = 0m. It must be replaced with the real value, or FindPaymentsForReview may return different rows.",
    "The HQL function week(PlacedAt) is translated to DATEPART(week, PlacedAt), the SQL Server function NHibernate uses. The result depends on DATEFIRST, which the environment sets to 7.",
    "The HQL boolean literal false is translated to the bit literal 0.",
    "The polymorphic queries FindPaymentsForReview and FindPaymentsOfOrder return all rows of Payments with PaymentId, OrderId and Amount, mapped to PaymentRow, because Payment is abstract and Dapper cannot create its subclasses. The subclass columns CardLast4 and Iban are not returned by these queries.",
    "Payment stays abstract, as in the source. PaymentRow is a separate entity file that carries the members of Payment.",
    "The ORDER BY of FindOrdersOfCustomer is kept exactly as the source has it (PlacedAt only). Rows with equal PlacedAt have no defined order, so the order of such ties may differ from the source.",
    "No ORDER BY is added to the other queries, because the source has none.",
    "The virtual modifiers of the NHibernate entities are dropped, since Dapper does not need them. Properties of NOT NULL string columns are initialised to string.Empty; nullable columns (CardLast4, Iban) are string?.",
    "ShopCustomer is translated although no query uses it.",
    "Query classes are named with a Query suffix (FindCardPaymentsQuery, and so on), because a method cannot share the name of its enclosing class.",
    "Entity and query files use file-scoped namespace Shop. Query files declare only the usings they need (Dapper, System.Data); System, System.Collections.Generic and System.Linq are relied on from the caller's implicit usings.",
    "The decimal parameter minAmount is passed as a plain decimal through an anonymous object; no DbType or precision is set.",
    "The schema placeholder {{schema}} is written in every table reference, in the SQL text of each query."
  ]
}
```
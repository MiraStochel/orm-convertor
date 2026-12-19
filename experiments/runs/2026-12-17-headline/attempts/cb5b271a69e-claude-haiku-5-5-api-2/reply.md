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
    private const string Sql = """
        SELECT p.PaymentId, p.OrderId, p.Amount, p.CardLast4
        FROM {{schema}}.Payments AS p
        WHERE p.PaymentType = 'Shop.CardPayment'
          AND p.Amount >= @minAmount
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
    public static class PaymentLimits
    {
        public const decimal ReviewThreshold = 100.00m;
    }

    private const string Sql = """
        SELECT p.PaymentId, p.OrderId, p.Amount
        FROM {{schema}}.Payments AS p
        WHERE p.Amount >= @limit
        """;

    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
        => connection.Query<PaymentRow>(Sql, new { limit = PaymentLimits.ReviewThreshold }).ToList();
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
        FROM {{schema}}.ShopOrders AS o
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
        FROM {{schema}}.ShopOrders AS o
        WHERE o.CustomerId = @customerId
        ORDER BY o.PlacedAt, o.OrderId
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
  "model": "Claude (Anthropic); exact model version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The subclasses CardPayment and BankTransfer are not mapped in Shop.hbm.xml. I assumed single-table inheritance in the table {{schema}}.Payments, with columns CardLast4 and Iban in that table and the discriminator column PaymentType.",
    "The discriminator values are the NHibernate default entity names with the mapping namespace: 'Shop.CardPayment' and 'Shop.BankTransfer'. The FindCardPayments query filters on 'Shop.CardPayment'. If the real values differ, the filter must change.",
    "FindPaymentsForReview: PaymentLimits.ReviewThreshold is not defined in the input. I declared a nested class FindPaymentsForReviewQuery.PaymentLimits with ReviewThreshold = 100.00m as a placeholder. The real value must be set so that the rows match the source.",
    "FindPaymentsForReview has no discriminator filter, because the root class Payment is abstract and I assumed every row in Payments is of a mapped subtype (CardPayment or BankTransfer), as NHibernate would require when hydrating.",
    "HQL week(o.PlacedAt) is translated as DATEPART(week, ...). I assumed NHibernate's SQL Server dialect maps week() to this function. The result depends on the DATEFIRST session setting; if NHibernate used ISO week (DATEPART(ISO_WEEK, ...)), the query must be changed.",
    "FindOrdersOfCustomer: the ORDER BY PlacedAt in the source has no tiebreaker. I added OrderId ascending as a secondary key so that the order is deterministic, assuming NHibernate's tie order would follow the primary key.",
    "Root-entity queries (FindPaymentsForReview, FindPaymentsOfOrder) return the PaymentRow entity, which carries PaymentId, OrderId and Amount, as the task specifies. PaymentType is not included.",
    "The entity Payment is kept abstract, as in the input. Dapper maps the inherited properties into CardPayment and BankTransfer.",
    "The schema placeholder {{schema}} is written unbracketed before the table names (for example {{schema}}.Payments), and the tables are used as they exist in the database.",
    "IsCancelled is a bit column, so the HQL literal false is translated to 0 in SQL.",
    "FindOpenOrderCounts returns List<dynamic> rows from Dapper, with the columns CustomerId and OpenOrders (COUNT returns int).",
    "Nullability: Name, Iban and CardLast4 mirror the mapping. Name is not nullable, since the column is not-null. CardLast4 and Iban are nullable, since they are not marked not-null, and I assumed the column allows NULL.",
    "The query methods take IDbConnection and optional parameters only as the task describes. No transaction or command timeout is passed.",
    "Dapper matches columns to properties by name, case-insensitively, so the SQL aliases equal the property names."
  ]
}
```
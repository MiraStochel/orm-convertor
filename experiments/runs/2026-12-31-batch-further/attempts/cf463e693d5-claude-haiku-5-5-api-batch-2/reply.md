FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; }
}

public class ShopOrder
{
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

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
    public string PaymentType { get; set; }
    public string? CardLast4 { get; set; }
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
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        const string sql = @"
            SELECT p.PaymentId, p.OrderId, p.Amount, p.CardLast4
            FROM {{schema}}.Payments AS p
            WHERE p.PaymentType = 'CardPayment' AND p.Amount >= @minAmount";

        return connection.Query<CardPayment>(sql, new { minAmount }).ToList();
    }
}
```

FILE: FindPaymentsForReviewQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection, decimal limit)
    {
        const string sql = @"
            SELECT p.PaymentId, p.OrderId, p.Amount, p.PaymentType, p.CardLast4, p.Iban
            FROM {{schema}}.Payments AS p
            WHERE p.Amount >= @limit";

        return connection.Query<PaymentRow>(sql, new { limit }).ToList();
    }
}
```

FILE: FindPaymentsOfOrderQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsOfOrderQuery
{
    public static List<PaymentRow> FindPaymentsOfOrder(IDbConnection connection, int orderId)
    {
        const string sql = @"
            SELECT p.PaymentId, p.OrderId, p.Amount, p.PaymentType, p.CardLast4, p.Iban
            FROM {{schema}}.Payments AS p
            WHERE p.OrderId = @orderId";

        return connection.Query<PaymentRow>(sql, new { orderId }).ToList();
    }
}
```

FILE: FindOrdersInWeekQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersInWeekQuery
{
    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
    {
        const string sql = @"
            SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM {{schema}}.ShopOrders AS o
            WHERE DATEPART(week, o.PlacedAt) = @week";

        return connection.Query<ShopOrder>(sql, new { week }).ToList();
    }
}
```

FILE: FindOrdersOfCustomerQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersOfCustomerQuery
{
    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = @"
            SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM {{schema}}.ShopOrders AS o
            WHERE o.CustomerId = @customerId
            ORDER BY o.PlacedAt, o.OrderId";

        return connection.Query<ShopOrder>(sql, new { customerId }).ToList();
    }
}
```

FILE: FindOpenOrderCountsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOpenOrderCountsQuery
{
    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
    {
        const string sql = @"
            SELECT o.CustomerId AS CustomerId, COUNT(o.OrderId) AS OpenOrders
            FROM {{schema}}.ShopOrders AS o
            WHERE o.IsCancelled = 0
            GROUP BY o.CustomerId";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated by me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "CardPayment and BankTransfer are not mapped in Shop.hbm.xml (no subclass or joined-subclass elements), so the NHibernate queries over CardPayment could not resolve as given. The translation assumes the discriminator value of CardPayment is its entity name 'CardPayment' (NHibernate's default) and FindCardPayments filters on PaymentType = 'CardPayment'. The source behaviour over this mapping is therefore not reproduced exactly.",
    "PaymentLimits.ReviewThreshold is referenced by FindPaymentsForReview but is not defined in the input, and its value is unknown. FindPaymentsForReview therefore takes one extra parameter, decimal limit (the NHibernate parameter name), which deviates from the rule that the method takes only the source parameters. The caller must supply the threshold value. A default was not invented.",
    "FindPaymentsForReview returns rows of all payment types with Amount >= limit, as the polymorphic HQL over Payment does; it does not filter on PaymentType.",
    "The HQL function week(o.PlacedAt) is translated as DATEPART(week, PlacedAt), which is how NHibernate's SQL Server dialect renders week; with DATEFIRST 7 the week numbers follow the session setting. The comparison is to the 32-bit integer week.",
    "FindOrdersOfCustomer orders by PlacedAt as in the source, and adds OrderId as a tie-breaker so that rows with equal PlacedAt come back in a deterministic order. The source specifies no tie-breaker.",
    "FindPaymentsForReview and FindPaymentsOfOrder have no ORDER BY, as in the source; their row order is unspecified.",
    "Payment stays an abstract class with PaymentId, OrderId and Amount, as in the source. Because Dapper cannot instantiate an abstract class, queries that return Payment rows return PaymentRow, a concrete class that carries the members of Payment plus PaymentType, CardLast4 and Iban.",
    "Nullable database columns (CardLast4, Iban) are typed string?; non-null columns are typed as in the source. Non-nullable string properties without initializers may produce nullable-reference warnings, as in the input.",
    "The NHibernate boolean literal false in FindOpenOrderCounts is translated as 0 for the BIT column IsCancelled. The count is returned as a dynamic row with CustomerId and OpenOrders columns, as the caller specified.",
    "SELECT lists are explicit column lists rather than SELECT *; the entity and row classes match the column names, so Dapper maps them by name with default settings.",
    "Query classes are named after their query methods with the suffix Query, following the form of the worked example; the file names follow the class names.",
    "Schema placeholders are written as {{schema}}.TableName in the SQL text, without brackets, as in the worked example.",
    "No Equals or GetHashCode overrides were carried over, since the input's Shop.cs has none."
  ]
}
```
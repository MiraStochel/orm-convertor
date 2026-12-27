FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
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

// Dapper cannot instantiate the abstract class Payment. The queries over the whole
// Payment hierarchy return this concrete row class, which carries exactly the members of Payment.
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
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        // ASSUMPTION: the input mapping has no <subclass> element for CardPayment, so its
        // discriminator value is unknown. Every PaymentType that contains 'Card' is accepted
        // (case-insensitive under the given collation). Replace the LIKE with an equality on
        // the real discriminator value once it is known.
        // ASSUMPTION: the property CardLast4 is stored in a column of the same name.
        const string sql = @"
SELECT p.PaymentId, p.OrderId, p.Amount, p.CardLast4
FROM {{schema}}.Payments p
WHERE p.PaymentType LIKE '%Card%'
  AND p.Amount >= @minAmount";

        // NHibernate binds :minAmount with the type of Payment.Amount, decimal(18,2),
        // so the driver adjusts the value to scale 2. The same is declared here.
        var parameters = new DynamicParameters();
        parameters.Add("minAmount", minAmount, DbType.Decimal, ParameterDirection.Input, precision: 18, scale: 2);

        return connection.Query<CardPayment>(sql, parameters).AsList();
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
    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
    {
        // ASSUMPTION: the source binds PaymentLimits.ReviewThreshold, which is not defined in the
        // input. The value below is a placeholder and must be replaced with the real constant.
        const decimal reviewThreshold = 1000m;

        // No discriminator predicate: NHibernate adds none when the root class of the hierarchy is queried.
        const string sql = @"
SELECT p.PaymentId, p.OrderId, p.Amount
FROM {{schema}}.Payments p
WHERE p.Amount >= @limit";

        // NHibernate binds :limit with the type of Payment.Amount, decimal(18,2).
        var parameters = new DynamicParameters();
        parameters.Add("limit", reviewThreshold, DbType.Decimal, ParameterDirection.Input, precision: 18, scale: 2);

        return connection.Query<PaymentRow>(sql, parameters).AsList();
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
        // No discriminator predicate: NHibernate adds none when the root class of the hierarchy is queried.
        const string sql = @"
SELECT p.PaymentId, p.OrderId, p.Amount
FROM {{schema}}.Payments p
WHERE p.OrderId = @orderId";

        return connection.Query<PaymentRow>(sql, new { orderId }).AsList();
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
        // ASSUMPTION: 'week' is not an HQL function that the SQL Server dialects of NHibernate
        // register. The source would send week(...) to the server unchanged, and T-SQL has no
        // such function. The evident meaning is translated: the week of the year as
        // DATEPART(week, ...) counts it (with DATEFIRST 7: weeks start on Sunday, week 1
        // contains 1 January). It is not the ISO week.
        const string sql = @"
SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
FROM {{schema}}.ShopOrders o
WHERE DATEPART(week, o.PlacedAt) = @week";

        return connection.Query<ShopOrder>(sql, new { week }).AsList();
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
        // Ordered by PlacedAt only, exactly as the source; no tie-breaker is added.
        const string sql = @"
SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
FROM {{schema}}.ShopOrders o
WHERE o.CustomerId = @customerId
ORDER BY o.PlacedAt";

        return connection.Query<ShopOrder>(sql, new { customerId }).AsList();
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
        // NHibernate renders count(...) as count_big(...) on SQL Server and returns it as Int64,
        // and renders the HQL literal false as 0.
        const string sql = @"
SELECT o.CustomerId AS CustomerId, COUNT_BIG(o.OrderId) AS OpenOrders
FROM {{schema}}.ShopOrders o
WHERE o.IsCancelled = 0
GROUP BY o.CustomerId";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface: states that I am a Claude agent built on the Claude Agent SDK and names the model. Used only to fill in the 'model' field.",
    "Environment block of the interface: working directory path, platform, shell, OS version, current date, knowledge cutoff and file-handling notes. Ignored.",
    "System reminder attached by the interface containing the user's e-mail address. Ignored and not reproduced."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on my knowledge of NHibernate 5.x and Dapper 2.1.x, and the interface performed no search or tool call.",
    "Shop.hbm.xml maps no <subclass> for CardPayment or BankTransfer. As given, NHibernate would reject 'from CardPayment' (not mapped) and could not instantiate the abstract Payment. I assumed both are single-table subclasses of Payment in the table Payments, told apart by PaymentType.",
    "The discriminator value of CardPayment is not in the input. FindCardPayments therefore filters with PaymentType LIKE '%Card%', which matches 'Card', 'CardPayment' and NHibernate's default 'Shop.CardPayment' under the case-insensitive collation. Replace it with an equality on the real value.",
    "CardPayment.CardLast4 is assumed to be stored in a column named CardLast4 of Payments. If that column does not exist, FindCardPayments fails. The Iban column is not read by any query.",
    "PaymentLimits.ReviewThreshold is referenced but not defined in the input. I assumed 1000m, as the local constant reviewThreshold in FindPaymentsForReview.cs. This value is a guess and must be replaced with the real one.",
    "NHibernate binds :minAmount and :limit with the mapped type of Payment.Amount, decimal(18,2), so SqlClient adjusts the value to two decimals before comparing. I reproduced this with DynamicParameters (DbType.Decimal, precision 18, scale 2).",
    "As far as I know, the SQL Server dialects of NHibernate 5.7.0 register no HQL function 'week'. The source would pass week(...) to SQL Server unchanged, which rejects it as an unknown function, so FindOrdersInWeek probably throws in the source. I translated the evident intent as DATEPART(week, PlacedAt) = @week (US week numbering under DATEFIRST 7, not ISO week). If ISO weeks were meant, use DATEPART(iso_week, ...).",
    "Dapper cannot instantiate the abstract class Payment. I kept Payment abstract and added the concrete class PaymentRow : Payment with no further members. FindPaymentsForReview and FindPaymentsOfOrder return List<PaymentRow> with PaymentId, OrderId and Amount only, not CardPayment or BankTransfer instances.",
    "The two queries over the whole Payment hierarchy carry no discriminator predicate, because NHibernate adds none for the root class. Rows with an unknown or NULL PaymentType, on which NHibernate would throw, are returned.",
    "FindOpenOrderCounts uses COUNT_BIG, so OpenOrders is an Int64 as in NHibernate on SQL Server, and CustomerId is an Int32. The HQL literal false is written as 0. The order of the groups is unspecified, as in the source.",
    "FindOrdersOfCustomer orders by PlacedAt only, as the source does. Rows with equal PlacedAt come in whatever order SQL Server returns them.",
    "The source is assumed to have run with a SQL Server dialect of NHibernate (MsSql2012Dialect or later) and its SqlClient driver.",
    "Shop.hbm.xml has no counterpart file in Dapper. Its table, schema and column names are written into the SQL texts and the entity classes in Shop.cs; column names equal property names as mapped. ShopCustomer is kept although no query reads it.",
    "The 'virtual' modifiers are dropped. Under nullable reference types, Name is initialised to an empty string, and CardLast4 and Iban are declared string? because their nullability is unknown.",
    "The names of the static query classes (method name plus 'Query') and of the query files are my choice, since the input prescribes none. Each class has one public static method named after its source method.",
    "No command timeout, transaction or Dapper setting is set in the translation; these are left to the caller."
  ]
}
```
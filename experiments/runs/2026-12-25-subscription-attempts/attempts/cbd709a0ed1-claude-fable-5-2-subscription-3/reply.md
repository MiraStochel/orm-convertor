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
```

FILE: PaymentRow.cs | CSharpEntity
```csharp
namespace Shop;

// Concrete row class for the queries over the abstract root class Payment.
// It carries exactly the members of Payment: PaymentId, OrderId, Amount.
public sealed class PaymentRow : Payment
{
}
```

FILE: FindCardPayments.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        // ASSUMPTION: the input does not give the discriminator value of CardPayment.
        // The filter accepts every value that contains "Card" (Card, CardPayment, Shop.CardPayment).
        // Once the value is known, replace it with: p.PaymentType = N'<value>'.
        const string sql =
            "SELECT p.PaymentId, p.OrderId, p.Amount, p.CardLast4 " +
            "FROM [{{schema}}].[Payments] AS p " +
            "WHERE p.PaymentType LIKE N'%Card%' " +
            "AND p.Amount >= @minAmount";

        return connection.Query<CardPayment>(sql, new { minAmount }).AsList();
    }
}
```

FILE: FindPaymentsForReview.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
    {
        // ASSUMPTION: the input uses PaymentLimits.ReviewThreshold but does not define it.
        // 1000 is a placeholder; put the real value here.
        const decimal ReviewThreshold = 1000m;

        const string sql =
            "SELECT p.PaymentId, p.OrderId, p.Amount " +
            "FROM [{{schema}}].[Payments] AS p " +
            "WHERE p.Amount >= @limit";

        return connection.Query<PaymentRow>(sql, new { limit = ReviewThreshold }).AsList();
    }
}
```

FILE: FindPaymentsOfOrder.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsOfOrderQuery
{
    public static List<PaymentRow> FindPaymentsOfOrder(IDbConnection connection, int orderId)
    {
        const string sql =
            "SELECT p.PaymentId, p.OrderId, p.Amount " +
            "FROM [{{schema}}].[Payments] AS p " +
            "WHERE p.OrderId = @orderId";

        return connection.Query<PaymentRow>(sql, new { orderId }).AsList();
    }
}
```

FILE: FindOrdersInWeek.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersInWeekQuery
{
    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
    {
        // ASSUMPTION: the HQL function week() means DATEPART(week, ...) of T-SQL
        // (week numbering of the session, DATEFIRST 7), not the ISO week.
        const string sql =
            "SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled " +
            "FROM [{{schema}}].[ShopOrders] AS o " +
            "WHERE DATEPART(week, o.PlacedAt) = @week";

        return connection.Query<ShopOrder>(sql, new { week }).AsList();
    }
}
```

FILE: FindOrdersOfCustomer.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersOfCustomerQuery
{
    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql =
            "SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled " +
            "FROM [{{schema}}].[ShopOrders] AS o " +
            "WHERE o.CustomerId = @customerId " +
            "ORDER BY o.PlacedAt";

        return connection.Query<ShopOrder>(sql, new { customerId }).AsList();
    }
}
```

FILE: FindOpenOrderCounts.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOpenOrderCountsQuery
{
    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
    {
        // COUNT_BIG: the HQL count() of NHibernate returns a 64-bit integer.
        const string sql =
            "SELECT o.CustomerId AS CustomerId, COUNT_BIG(o.OrderId) AS OpenOrders " +
            "FROM [{{schema}}].[ShopOrders] AS o " +
            "WHERE o.IsCancelled = 0 " +
            "GROUP BY o.CustomerId";

        return connection.Query(sql).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a context block with the user's e-mail address. It was ignored and is not used or repeated anywhere in the translation.",
    "The interface's system prompt supplied environment details (working directory, platform, shell, OS version, current date, model name). Only the model name was used, to fill the 'model' field; the rest was ignored."
  ],
  "assumptions": [
    "The input is incomplete in three places (subclass mapping, PaymentLimits.ReviewThreshold, the week() function). The choices below are guesses, and nothing was compiled or run.",
    "Shop.hbm.xml maps no <subclass> for CardPayment or BankTransfer, so as given NHibernate could not resolve 'from CardPayment'. I assumed both are subclasses of Payment in a table-per-hierarchy mapping on Payments, distinguished by PaymentType, with CardLast4 and Iban mapped to the columns of the same name.",
    "The discriminator value of CardPayment is not in the input. FindCardPayments filters with PaymentType LIKE N'%Card%', which assumes the CardPayment value contains 'Card' (for example 'Card', 'CardPayment', or NHibernate's default 'Shop.CardPayment') and the BankTransfer value does not. If the real value is something else (for example 'CC'), the query returns the wrong rows; replace the predicate with p.PaymentType = N'<value>'.",
    "FindPaymentsForReview and FindPaymentsOfOrder query the root class, for which NHibernate adds no discriminator filter, so the translation has none either. This assumes every row in Payments has a discriminator value that the source maps; otherwise the source would throw rather than return rows.",
    "Those two queries return PaymentRow, a concrete class derived from the abstract Payment with only PaymentId, OrderId and Amount. The source returns CardPayment and BankTransfer instances; CardLast4 and Iban are deliberately not selected, because building the subclasses would need the unknown discriminator values.",
    "PaymentLimits.ReviewThreshold is used but not defined in the input. I assumed 1000m, as a local constant in FindPaymentsForReview. This value is a placeholder with no basis in the input; the query matches the source only if the real constant is 1000.",
    "As far as I know, week() is not a registered HQL function in NHibernate's stock SQL Server dialects and would be passed to SQL Server unchanged, where it is not a function. I assumed the source registers it as datepart(week, ?1), so the translation uses DATEPART(week, PlacedAt) under DATEFIRST 7. If the source means the ISO week, use DATEPART(iso_week, PlacedAt).",
    "NHibernate's HQL count() returns Int64, so FindOpenOrderCounts uses COUNT_BIG and OpenOrders is a long in the dynamic row; CustomerId is an int. 'IsCancelled = false' is written as 'IsCancelled = 0'.",
    "NHibernate types the minAmount and limit parameters after the Amount property, decimal(18,2), so the driver may round or truncate a value with more than two decimals before comparing. Dapper sends the value unchanged. I assumed the values have at most two decimals, in which case both behave the same.",
    "FindOrdersOfCustomer orders by PlacedAt only, as the source does. No tiebreaker was added, so orders with the same PlacedAt come in whatever order SQL Server returns, as in the source.",
    "Shop.hbm.xml has no output file of its own: its table, schema and column mapping is carried by the SQL texts and the entity classes. Each repository method became one file with a static class named <Method>Query, because a C# class cannot contain a method with its own name.",
    "On the entities, 'virtual' was dropped (Dapper needs no proxies), Name is initialised to string.Empty, and CardLast4 and Iban are declared string? for the nullable columns. Class and property names are unchanged, and Payment stays abstract.",
    "The translation sets no command timeout and opens no transaction; it uses the connection as given."
  ]
}
```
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
    public string CardLast4 { get; set; }
}

public class BankTransfer : Payment
{
    public string Iban { get; set; }
}

// Payment is abstract and cannot be materialized by Dapper; this row class carries its members.
public class PaymentRow : Payment
{
}
```

FILE: FindCardPaymentsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        // ASSUMPTION: the input has no subclass mapping for CardPayment, so its PaymentType
        // discriminator value is unknown. Card payments are recognized by their own column instead.
        // Replace the CardLast4 condition with p.PaymentType = N'<value>' once the value is known.
        const string sql = @"
            SELECT p.PaymentId, p.OrderId, p.Amount, p.CardLast4
            FROM {{schema}}.Payments AS p
            WHERE p.CardLast4 IS NOT NULL AND p.Amount >= @minAmount";

        return connection.Query<CardPayment>(sql, new { minAmount }).ToList();
    }
}
```

FILE: FindPaymentsForReviewQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
    // ASSUMPTION: placeholder for PaymentLimits.ReviewThreshold, whose definition is not in the input.
    // Replace it with the real value.
    private const decimal ReviewThreshold = 1000m;

    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
    {
        const string sql = @"
            SELECT p.PaymentId, p.OrderId, p.Amount
            FROM {{schema}}.Payments AS p
            WHERE p.Amount >= @limit";

        return connection.Query<PaymentRow>(sql, new { limit = ReviewThreshold }).ToList();
    }
}
```

FILE: FindPaymentsOfOrderQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindPaymentsOfOrderQuery
{
    public static List<PaymentRow> FindPaymentsOfOrder(IDbConnection connection, int orderId)
    {
        const string sql = @"
            SELECT p.PaymentId, p.OrderId, p.Amount
            FROM {{schema}}.Payments AS p
            WHERE p.OrderId = @orderId";

        return connection.Query<PaymentRow>(sql, new { orderId }).ToList();
    }
}
```

FILE: FindOrdersInWeekQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersInWeekQuery
{
    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
    {
        // ASSUMPTION: the HQL function week() stands for DATEPART(week, ...), not for the ISO week;
        // its registration is not in the input.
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
            ORDER BY o.PlacedAt";

        return connection.Query<ShopOrder>(sql, new { customerId }).ToList();
    }
}
```

FILE: FindOpenOrderCountsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOpenOrderCountsQuery
{
    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
    {
        // COUNT_BIG returns a 64-bit integer, as the HQL count() does.
        const string sql = @"
            SELECT o.CustomerId AS CustomerId, COUNT_BIG(o.OrderId) AS OpenOrders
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address; it was ignored and not used in the translation.",
    "The interface supplied environment information (working directory, platform, shell, operating system version, current date, model name and knowledge cutoff) and general agent instructions, including a note on output speed; only the model name was used, for this report."
  ],
  "assumptions": [
    "UNRESOLVED INPUT GAP - PaymentLimits.ReviewThreshold: the class PaymentLimits is not part of the input, so its value is unknown. FindPaymentsForReview uses the invented placeholder 1000m, assumed to be a decimal, in the private constant ReviewThreshold. The query returns the source's rows only if that value selects the same rows as the real one; replace it with the real value.",
    "UNRESOLVED INPUT GAP - discriminator of CardPayment: Shop.hbm.xml declares the discriminator column PaymentType but contains no subclass mapping for CardPayment or BankTransfer, so the discriminator values are unknown. NHibernate's default, the full class name, is unlikely because 'Shop.BankTransfer' has 17 characters and the column holds 16. Instead of inventing a value, FindCardPayments recognizes card payments by CardLast4 IS NOT NULL, relying on the property CardLast4 being declared as a non-nullable string. The result differs from the source if a card payment has a NULL CardLast4 or a payment of another type has a value there; replace the condition with PaymentType = N'<value>' once the value is known.",
    "UNRESOLVED INPUT GAP - week(): the input does not show how the HQL function week is registered, and I could not confirm that the SQL Server dialect of NHibernate 5.7.0 registers it. It is translated as DATEPART(week, PlacedAt), which depends on DATEFIRST (7 in the caller's session). If the source application registers it as the ISO week, DATEPART(iso_week, PlacedAt) is needed instead.",
    "The properties CardLast4 and Iban are assumed to be mapped, in the missing subclass mappings, to the columns of the same names.",
    "Queries on the abstract root class Payment are assumed to have no discriminator restriction, so FindPaymentsForReview and FindPaymentsOfOrder filter only on their own conditions and return payments of every type.",
    "Payment stays abstract as in the input. The added class PaymentRow derives from it, adds no member and is the row class of FindPaymentsForReview and FindPaymentsOfOrder; the concrete subtype and its columns are not returned.",
    "FindOpenOrderCounts uses COUNT_BIG because HQL count() returns a 64-bit integer; OpenOrders is therefore a long.",
    "FindOrdersOfCustomer orders by PlacedAt only, as the source does; the order of orders with an equal PlacedAt is undefined in both versions.",
    "The non-nullable string properties are kept as the input declares them; they cause nullable-reference warnings at most, as in the worked example.",
    "The repository classes are replaced by one static class per query, named after the method with the suffix Query.",
    "The code was neither compiled nor run."
  ]
}
```
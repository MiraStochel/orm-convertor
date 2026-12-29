FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

// Table: {{schema}}.ShopCustomers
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

// Table: {{schema}}.ShopOrders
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

// Table: {{schema}}.Payments (single table for all payment types, discriminator column PaymentType)
public abstract class Payment
{
    public int PaymentId { get; set; }
    public int OrderId { get; set; }
    public decimal Amount { get; set; }
}
```

FILE: PaymentRow.cs | CSharpEntity
```csharp
namespace Shop;

// Concrete row class for queries over all payments: Dapper cannot instantiate the abstract class Payment.
public class PaymentRow : Payment
{
}
```

FILE: CardPayment.cs | CSharpEntity
```csharp
namespace Shop;

// Table: {{schema}}.Payments
public class CardPayment : Payment
{
    public string? CardLast4 { get; set; }
}
```

FILE: BankTransfer.cs | CSharpEntity
```csharp
namespace Shop;

// Table: {{schema}}.Payments
public class BankTransfer : Payment
{
    public string? Iban { get; set; }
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
    // ASSUMPTION: the input does not contain the subclass mapping of CardPayment, so its discriminator
    // value is unknown. The subquery takes it from the rows that carry a CardLast4. Once the value is
    // known, replace the subquery with: p.PaymentType = '<discriminator value>'.
    private const string Sql = """
        SELECT p.PaymentId, p.OrderId, p.Amount, p.CardLast4
        FROM {{schema}}.Payments AS p
        WHERE p.PaymentType IN (
                SELECT c.PaymentType
                FROM {{schema}}.Payments AS c
                WHERE c.CardLast4 IS NOT NULL)
          AND p.Amount >= @minAmount
        """;

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
        => connection.Query<CardPayment>(Sql, new { minAmount }).ToList();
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
    // ASSUMPTION: the source reads PaymentLimits.ReviewThreshold, which the input does not contain.
    // 1000 is a placeholder, not a value taken from the source: replace it with the real threshold.
    private const decimal ReviewThreshold = 1000m;

    private const string Sql = """
        SELECT p.PaymentId, p.OrderId, p.Amount
        FROM {{schema}}.Payments AS p
        WHERE p.Amount >= @limit
        """;

    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
        => connection.Query<PaymentRow>(Sql, new { limit = ReviewThreshold }).ToList();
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
    private const string Sql = """
        SELECT p.PaymentId, p.OrderId, p.Amount
        FROM {{schema}}.Payments AS p
        WHERE p.OrderId = @orderId
        """;

    public static List<PaymentRow> FindPaymentsOfOrder(IDbConnection connection, int orderId)
        => connection.Query<PaymentRow>(Sql, new { orderId }).ToList();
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
    // ASSUMPTION: the input does not show how the HQL function week() is registered.
    // DATEPART(week, ...) follows DATEFIRST; if the source uses ISO weeks, change it to DATEPART(iso_week, ...).
    private const string Sql = """
        SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
        FROM {{schema}}.ShopOrders AS o
        WHERE DATEPART(week, o.PlacedAt) = @week
        """;

    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
        => connection.Query<ShopOrder>(Sql, new { week }).ToList();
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
    private const string Sql = """
        SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
        FROM {{schema}}.ShopOrders AS o
        WHERE o.CustomerId = @customerId
        ORDER BY o.PlacedAt
        """;

    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
        => connection.Query<ShopOrder>(Sql, new { customerId }).ToList();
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
    // COUNT_BIG: the HQL count() returns a 64-bit integer.
    private const string Sql = """
        SELECT o.CustomerId, COUNT_BIG(o.OrderId) AS OpenOrders
        FROM {{schema}}.ShopOrders AS o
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface (Claude Agent SDK): agent identity, a note on writing speed, and instructions on handling downloaded files and curl; not used for the translation",
    "Environment details supplied by the interface: working directory, operating system, shell, model name, knowledge cutoff, current date; only the model name was used, for this report",
    "The user's email address, supplied by the interface as a system reminder; ignored"
  ],
  "assumptions": [
    "MISSING INPUT, must be checked - PaymentLimits.ReviewThreshold: the class PaymentLimits is not in the input, so its value is unknown. FindPaymentsForReview uses 1000 as a placeholder. This is a guess; if the real threshold differs, the query returns the wrong rows. Replace the constant ReviewThreshold in FindPaymentsForReviewQuery.cs.",
    "MISSING INPUT, must be checked - discriminator of CardPayment: Shop.hbm.xml has no subclass mappings for CardPayment and BankTransfer, so their PaymentType values are unknown. The NHibernate default (the full class name) is unlikely, because 'Shop.BankTransfer' has 17 characters and the column length is 16. Instead of inventing a value, FindCardPayments takes the PaymentType values of the rows whose CardLast4 is not null. This is wrong if no card payment in the table has a CardLast4, or if another payment type also fills that column. Once the value is known, a plain comparison with it should replace the subquery.",
    "MISSING INPUT, must be checked - week(): as far as I know, the SQL Server dialects of NHibernate register no HQL function week, and T-SQL has no function of that name, so the application presumably registers it in a custom dialect that the input does not show. It is translated as DATEPART(week, PlacedAt), which depends on DATEFIRST (7 in the caller's session). If the registration uses ISO weeks, DATEPART(iso_week, PlacedAt) is needed, and the results differ.",
    "The columns of the subclass properties are not mapped in the input. They are assumed to be CardLast4 and Iban, named like the properties, nullable, and in the table Payments. Only CardLast4 is used in a query.",
    "Payment stays abstract as in the input. Dapper cannot instantiate it, so FindPaymentsForReview and FindPaymentsOfOrder return the added class PaymentRow, which inherits PaymentId, OrderId and Amount. The concrete subtype and its own columns, which NHibernate would materialise, are not returned.",
    "The queries over Payment have no filter on PaymentType, because NHibernate adds none for the root class of a hierarchy without force=\"true\". Every row is assumed to have a discriminator value that the source maps; for any other value NHibernate would throw, while the translation returns the row.",
    "minAmount is assumed to have at most two decimal places, like the column Amount. How NHibernate would bind a value with more decimal places was not verified.",
    "OpenOrders is returned as a 64-bit integer (COUNT_BIG), because the HQL count() returns Int64.",
    "FindOrdersOfCustomer orders by PlacedAt only, as the source does. The order of orders with an equal PlacedAt is undefined in both versions, and no tie-breaker was added.",
    "Each query class is named after its method with the suffix Query, because a C# class cannot contain a method with its own name.",
    "The modifier virtual was dropped, because only NHibernate proxies need it. Name is initialised to an empty string, and CardLast4 and Iban are declared as string?, to fit nullable reference types.",
    "The code was neither compiled nor run."
  ]
}
```
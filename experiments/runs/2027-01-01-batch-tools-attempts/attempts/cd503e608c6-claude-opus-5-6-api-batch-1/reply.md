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

// Concrete row class with the members of the abstract class Payment,
// which Dapper cannot instantiate.
public class PaymentRow : Payment
{
}
```

FILE: FindCardPayments.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    // ASSUMPTION: the subclass mapping of CardPayment, and with it its
    // discriminator value, is missing from the input. Only card payments fill
    // CardLast4, so the value is derived from the data: every PaymentType that
    // occurs on a row with a CardLast4 counts as the type of card payments.
    // Once the real value is known, replace the subquery with
    // p.[PaymentType] = N'<discriminator value>'.
    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[CardLast4]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[PaymentType] IN (
                SELECT c.[PaymentType]
                FROM [{{schema}}].[Payments] AS c
                WHERE c.[CardLast4] IS NOT NULL)
          AND p.[Amount] >= @minAmount
        """;

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
        => connection.Query<CardPayment>(Sql, new { minAmount }).ToList();
}
```

FILE: FindPaymentsForReview.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
    // ASSUMPTION: PaymentLimits.ReviewThreshold is used by the input but not
    // defined in it. This value is a guess with no basis in the input;
    // replace it with the real one before using this query.
    private const decimal ReviewThreshold = 500m;

    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[Amount] >= @limit
        """;

    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
        => connection.Query<PaymentRow>(Sql, new { limit = ReviewThreshold }).ToList();
}
```

FILE: FindPaymentsOfOrder.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindPaymentsOfOrderQuery
{
    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[OrderId] = @orderId
        """;

    public static List<PaymentRow> FindPaymentsOfOrder(IDbConnection connection, int orderId)
        => connection.Query<PaymentRow>(Sql, new { orderId }).ToList();
}
```

FILE: FindOrdersInWeek.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersInWeekQuery
{
    // ASSUMPTION: the definition of the HQL function week() is missing from the
    // input. It is read as the ISO 8601 week, because DATEPART(week, ...) was
    // found to return other rows than the source. Verify it against the
    // registration of the function in the source application.
    private const string Sql = """
        SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE DATEPART(iso_week, o.[PlacedAt]) = @week
        """;

    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
        => connection.Query<ShopOrder>(Sql, new { week }).ToList();
}
```

FILE: FindOrdersOfCustomer.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersOfCustomerQuery
{
    private const string Sql = """
        SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[CustomerId] = @customerId
        ORDER BY o.[PlacedAt]
        """;

    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
        => connection.Query<ShopOrder>(Sql, new { customerId }).ToList();
}
```

FILE: FindOpenOrderCounts.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOpenOrderCountsQuery
{
    // COUNT_BIG: count() in HQL returns a 64-bit integer.
    private const string Sql = """
        SELECT o.[CustomerId] AS [CustomerId], COUNT_BIG(o.[OrderId]) AS [OpenOrders]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[IsCancelled] = 0
        GROUP BY o.[CustomerId]
        """;

    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
        => connection.Query(Sql).ToList();
}
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction about how to phrase time estimates; it has no bearing on this task and did not influence the translation.",
    "The previous answer to this task and the result of its check, both supplied in the message."
  ],
  "assumptions": [
    "MISSING INPUT, STILL UNRESOLVED - PaymentLimits.ReviewThreshold: the class PaymentLimits is not in the input, so the threshold is unknown. The check showed that the earlier placeholder 1000 returns other rows than the source. FindPaymentsForReview now uses 500, which is again a pure guess with no basis in the input and may well be wrong too. The constant ReviewThreshold in FindPaymentsForReview.cs must be replaced with the real value.",
    "MISSING INPUT, MUST BE VERIFIED - discriminator of CardPayment: Shop.hbm.xml has no subclass mapping for CardPayment or BankTransfer, so the PaymentType value of card payments is unknown. The check showed that the earlier guess 'CARD' returns other rows than the source. FindCardPayments no longer guesses a literal: it takes every PaymentType that occurs on at least one row with a non-null CardLast4, assuming that only card payments fill that column. It returns wrong rows if another payment type also fills CardLast4, and misses card payments if no row of their type has a CardLast4. With the real value known, the subquery should be replaced by a comparison with that value.",
    "MISSING INPUT, MUST BE VERIFIED - HQL function week(): as far as I know, the SQL Server dialects of NHibernate do not register it, and T-SQL has no function WEEK(), so the source application presumably registers it in a custom dialect or configuration that was not supplied. The check showed that DATEPART(week, PlacedAt) returns other rows than the source, so it is now translated as the ISO week, DATEPART(iso_week, PlacedAt), the most likely remaining meaning. This is an inference, not confirmed by the input.",
    "The missing subclass mappings are assumed to map CardPayment.CardLast4 and BankTransfer.Iban to the columns of the same names in Payments (single-table inheritance).",
    "FindPaymentsForReview and FindPaymentsOfOrder have no filter on PaymentType, because NHibernate adds none for a query on the root class of the hierarchy unless the discriminator is forced. It is assumed that every PaymentType in the table belongs to a mapped subclass.",
    "Payment stays abstract as in the input. The two queries on Payment return the added concrete class PaymentRow, which inherits exactly the members of Payment; the concrete subtype and its CardLast4 or Iban, which the NHibernate objects carry, are not returned.",
    "count() is translated as COUNT_BIG, because NHibernate returns a 64-bit integer for it; OpenOrders is therefore a long in the dynamic rows.",
    "FindOrdersOfCustomer orders by PlacedAt only, as the source does; the order of orders with the same PlacedAt is undefined in both versions.",
    "CardLast4 and Iban are declared as nullable strings because their columns allow NULL. The virtual modifiers were dropped because Dapper uses no proxies.",
    "Each query method stands in a static class named after the method with the suffix Query, because a C# class cannot contain a method with its own name.",
    "This version was neither compiled nor run by me; the three changed queries have not been checked against the source."
  ]
}
```
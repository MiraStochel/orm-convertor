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
    // discriminator value, is missing from the input. Verify this value
    // against the real mapping or the data in Payments.PaymentType.
    private const string CardPaymentType = "CARD";

    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[CardLast4]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[PaymentType] = @paymentType
          AND p.[Amount] >= @minAmount
        """;

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
        => connection.Query<CardPayment>(Sql, new { paymentType = CardPaymentType, minAmount }).ToList();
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
    // defined in it. This value is a placeholder; replace it with the real one.
    private const decimal ReviewThreshold = 1000m;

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
    // input. It is read as DATEPART(week, ...), which depends on DATEFIRST (7 here);
    // if it was registered as the ISO week, use DATEPART(iso_week, ...) instead.
    private const string Sql = """
        SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE DATEPART(week, o.[PlacedAt]) = @week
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
    "A system instruction about how to phrase time estimates; it has no bearing on this task and did not influence the translation."
  ],
  "assumptions": [
    "MISSING INPUT, MUST BE VERIFIED - discriminator of CardPayment: Shop.hbm.xml has no subclass mapping for CardPayment or BankTransfer, so the PaymentType value of card payments is unknown. FindCardPayments uses the guess 'CARD' (it also matches 'Card' under the case-insensitive collation). NHibernate's default, the full class name, is unlikely because 'Shop.BankTransfer' has 17 characters and the column holds 16. If the real value differs, the query returns wrong or no rows; correct the constant CardPaymentType in FindCardPayments.cs.",
    "MISSING INPUT, MUST BE VERIFIED - PaymentLimits.ReviewThreshold: the class PaymentLimits is not in the input, so the threshold is unknown. FindPaymentsForReview uses the placeholder 1000, which is not derived from anything in the input; correct the constant ReviewThreshold in FindPaymentsForReview.cs.",
    "MISSING INPUT, MUST BE VERIFIED - HQL function week(): as far as I know, the SQL Server dialects of NHibernate do not register it, and T-SQL has no function WEEK(), so the source application presumably registers it in a custom dialect or configuration that was not supplied. It is translated as DATEPART(week, PlacedAt), which under DATEFIRST 7 starts weeks on Sunday and week 1 on January 1. If it was registered as the ISO week, DATEPART(iso_week, PlacedAt) is needed, and the rows differ.",
    "The missing subclass mappings are assumed to map CardPayment.CardLast4 and BankTransfer.Iban to the columns of the same names in Payments (single-table inheritance).",
    "FindPaymentsForReview and FindPaymentsOfOrder have no filter on PaymentType, because NHibernate adds none for a query on the root class of the hierarchy unless the discriminator is forced. It is assumed that every PaymentType in the table belongs to a mapped subclass; NHibernate would throw on an unknown one, the translation returns the row.",
    "Payment stays abstract as in the input. The two queries on Payment return the added concrete class PaymentRow, which inherits exactly the members of Payment; the concrete subtype and its CardLast4 or Iban, which the NHibernate objects carry, are not returned.",
    "count() is translated as COUNT_BIG, because NHibernate returns a 64-bit integer for it; OpenOrders is therefore a long in the dynamic rows.",
    "FindOrdersOfCustomer orders by PlacedAt only, as the source does; the order of orders with the same PlacedAt is undefined in both versions.",
    "CardLast4 and Iban are declared as nullable strings because their columns allow NULL. The virtual modifiers were dropped because Dapper uses no proxies.",
    "Each query method stands in a static class named after the method with the suffix Query, because a C# class cannot contain a method with its own name.",
    "The code was neither compiled nor run."
  ]
}
```
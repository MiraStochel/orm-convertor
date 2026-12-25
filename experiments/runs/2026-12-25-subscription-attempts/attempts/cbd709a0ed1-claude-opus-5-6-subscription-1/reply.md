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

// Concrete row class for queries over the abstract class Payment, which Dapper cannot instantiate.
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
    // ASSUMPTION: the input has no subclass mapping for CardPayment, so its discriminator value is not known.
    // Replace this value with the discriminator-value of the real mapping if it differs.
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
    // ASSUMPTION: the input does not contain PaymentLimits, so the value of PaymentLimits.ReviewThreshold
    // is not known. This is a placeholder: replace it with the real value.
    private const decimal ReviewThreshold = 1000.00m;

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
    // ASSUMPTION: the input does not show how the HQL function week() is registered.
    // It is taken as DATEPART(week, ...), not as DATEPART(iso_week, ...).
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
    // COUNT_BIG keeps the count a 64-bit integer, as HQL count() returns it.
    private const string Sql = """
        SELECT o.[CustomerId] AS [CustomerId], COUNT_BIG(o.[OrderId]) AS [OpenOrders]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[IsCancelled] = 0
        GROUP BY o.[CustomerId]
        """;

    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
        => connection.Query<dynamic>(Sql).ToList();
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder with the user's e-mail address, supplied automatically by the interface; not used in the translation.",
    "An environment description supplied by the interface (working directory, operating system, shell, file-handling advice, model name, current date); only the model name was used, for this report.",
    "A system instruction on how to state time estimates; not relevant to the translation."
  ],
  "assumptions": [
    "MISSING INPUT, MUST BE CHECKED - discriminator values: Shop.hbm.xml contains no subclass mapping for CardPayment and BankTransfer, so the PaymentType value of a card payment is unknown. The NHibernate default (the full class name) is unlikely, because 'Shop.BankTransfer' has 17 characters and the column holds 16. FindCardPayments uses the guess 'CARD' (compared case-insensitively under the given collation). If the real value differs, the query returns wrong or no rows; correct the constant CardPaymentType in FindCardPayments.cs.",
    "MISSING INPUT, MUST BE CHECKED - review threshold: the class PaymentLimits is not in the input, so the value of PaymentLimits.ReviewThreshold is unknown. FindPaymentsForReview uses the placeholder 1000.00, assumed to be a decimal, so that the files compile and the method keeps its signature without parameters. The value has no basis in the input; correct the constant ReviewThreshold in FindPaymentsForReview.cs.",
    "MISSING INPUT, MUST BE CHECKED - week(): as far as I know, the SQL Server dialects of NHibernate do not register an HQL function week, and T-SQL has no function of that name, so a custom dialect or function registration that is not shown is assumed. It was translated as DATEPART(week, PlacedAt), which depends on DATEFIRST (7 in the given session) and starts week 1 on January 1. If the registration uses ISO weeks, iso_week must replace week in FindOrdersInWeek.cs.",
    "The property mappings of the subclasses are also missing; CardPayment.CardLast4 and BankTransfer.Iban are assumed to map to the columns of the same names. Both are nullable strings because the columns are nullable.",
    "Payment stays abstract as in the input. FindPaymentsForReview and FindPaymentsOfOrder return the added concrete class PaymentRow, which inherits the members of Payment; the rows do not tell the subclass and do not carry CardLast4 or Iban.",
    "The queries on Payment have no filter on PaymentType, because NHibernate adds none for the root class of a hierarchy unless the discriminator is forced. All rows are assumed to have a discriminator value that is mapped in the source; NHibernate would throw an exception on any other value, while the translation returns the row.",
    "minAmount is assumed to have at most two decimal places, like the column Amount. NHibernate may round the parameter to the mapped scale of 2, while Dapper passes it unchanged.",
    "FindOrdersOfCustomer orders by PlacedAt only, as the source does; the order of orders with the same PlacedAt is undefined in both versions.",
    "FindOpenOrderCounts uses COUNT_BIG, so that OpenOrders is a 64-bit integer like the result of count() in HQL.",
    "The virtual modifiers were removed, since Dapper needs no proxies. The query classes are named after their method with the suffix Query, because a C# class cannot contain a method of its own name.",
    "The code was neither compiled nor run."
  ]
}
```
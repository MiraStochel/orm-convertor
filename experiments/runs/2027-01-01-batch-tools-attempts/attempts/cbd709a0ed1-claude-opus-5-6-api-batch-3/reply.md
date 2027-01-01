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

// Concrete row class for the queries over the abstract class Payment,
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
    // ASSUMPTION: the input does not contain the subclass mapping of CardPayment;
    // N'CARD' stands for its discriminator value and must be checked against it.
    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[CardLast4]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[PaymentType] = N'CARD'
          AND p.[Amount] >= CAST(@minAmount AS DECIMAL(18,2))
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
    // ASSUMPTION: the input does not contain PaymentLimits; 1000 stands for
    // PaymentLimits.ReviewThreshold and must be replaced with its real value.
    private const decimal ReviewThreshold = 1000m;

    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[Amount] >= CAST(@limit AS DECIMAL(18,2))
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
    // ASSUMPTION: the input does not contain the definition of the HQL function week();
    // it is read as DATEPART(week, ...), not as DATEPART(iso_week, ...).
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
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction supplied by the interface about how to word time estimates; it had no bearing on the translation and was not used."
  ],
  "assumptions": [
    "MISSING INPUT, MUST BE CHECKED - discriminator of CardPayment: Shop.hbm.xml maps only the abstract class Payment with the discriminator column PaymentType; the subclass mappings of CardPayment and BankTransfer, and so their discriminator values, are not in the input. NHibernate's default value (the full class name) is unlikely, because 'Shop.BankTransfer' has 17 characters and the column holds 16. FindCardPayments uses the guessed value N'CARD' (case-insensitive under the given collation). If the real value differs, the query returns wrong or no rows until the literal in FindCardPayments.cs is corrected.",
    "MISSING INPUT, MUST BE CHECKED - PaymentLimits.ReviewThreshold: the class PaymentLimits is not in the input and its value cannot be derived from it. FindPaymentsForReview uses the guessed placeholder 1000m in the private constant ReviewThreshold; replace it with the real value, otherwise the query may return different rows.",
    "MISSING INPUT, MUST BE CHECKED - HQL function week(): to my knowledge the SQL Server dialects of NHibernate do not register a function named week, so the application presumably registers it in a custom dialect or in its configuration, which is not in the input. It is translated as DATEPART(week, PlacedAt), which depends on DATEFIRST (7 in the caller's session). If the registration uses ISO weeks, replace it with DATEPART(iso_week, PlacedAt); the two give different rows for many dates.",
    "The missing subclass mappings are assumed to map CardPayment.CardLast4 to the column CardLast4 and BankTransfer.Iban to the column Iban of the table Payments, in the same single-table hierarchy.",
    "FindPaymentsForReview and FindPaymentsOfOrder have no filter on PaymentType, because NHibernate adds no discriminator condition for the root class of a hierarchy. NHibernate would throw on a row with an unmapped discriminator value; the translation returns such a row. The data is assumed to contain none.",
    "Payment stays abstract as in the input. Dapper cannot instantiate it, so the two queries over Payment return the added concrete class PaymentRow, which carries exactly the members of Payment (PaymentId, OrderId, Amount). The concrete subtype and its members CardLast4 and Iban are not returned by these two queries.",
    "As far as I know, NHibernate binds the amount parameters with the mapped type DECIMAL(18,2), so a value with more decimals is rounded to two before the comparison. CAST(@minAmount AS DECIMAL(18,2)) and CAST(@limit AS DECIMAL(18,2)) reproduce this.",
    "count() in HQL returns a 64-bit integer, so OpenOrders is computed with COUNT_BIG and is a long in the dynamic rows.",
    "FindOrdersOfCustomer orders by PlacedAt only, as the source does. The order of orders with an equal PlacedAt is undefined in the source and in the translation; no tie-breaker was added.",
    "The virtual modifiers, needed only for NHibernate proxies, were dropped. CardLast4 and Iban are declared as string? because their columns are nullable.",
    "Each query class is named after its method with the suffix Query, because a C# class cannot contain a method of its own name.",
    "The code was neither compiled nor run."
  ]
}
```
FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = "";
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

// Concrete row class for queries over all payments: Dapper cannot instantiate the abstract class Payment.
public class PaymentRow : Payment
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
    // The input does not contain the subclass mapping of CardPayment, so its discriminator value is unknown.
    // The subquery derives it from the data: the PaymentType of the rows that carry a CardLast4.
    // Once the value is known, replace the IN predicate with p.[PaymentType] = N'<value>'.
    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[CardLast4]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[Amount] >= CAST(@minAmount AS DECIMAL(18,2))
          AND p.[PaymentType] IN (
              SELECT c.[PaymentType]
              FROM [{{schema}}].[Payments] AS c
              WHERE c.[CardLast4] IS NOT NULL)
        """;

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
        => connection.Query<CardPayment>(Sql, new { minAmount }).AsList();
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
    // PLACEHOLDER: the input does not contain PaymentLimits.ReviewThreshold.
    // Replace this value with the real one before using the query.
    private const decimal ReviewThreshold = 1000.00m;

    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[Amount] >= @limit
        """;

    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
        => connection.Query<PaymentRow>(Sql, new { limit = ReviewThreshold }).AsList();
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
    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[OrderId] = @orderId
        """;

    public static List<PaymentRow> FindPaymentsOfOrder(IDbConnection connection, int orderId)
        => connection.Query<PaymentRow>(Sql, new { orderId }).AsList();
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
    // The input does not show how the HQL function week() is rendered; DATEPART(week, ...) is assumed.
    // If the source uses ISO weeks, replace "week" with "iso_week".
    private const string Sql = """
        SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE DATEPART(week, o.[PlacedAt]) = @week
        """;

    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
        => connection.Query<ShopOrder>(Sql, new { week }).AsList();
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
    private const string Sql = """
        SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[CustomerId] = @customerId
        ORDER BY o.[PlacedAt]
        """;

    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
        => connection.Query<ShopOrder>(Sql, new { customerId }).AsList();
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
    // COUNT_BIG returns a 64-bit integer, the type HQL count() has in the source.
    private const string Sql = """
        SELECT o.[CustomerId] AS [CustomerId], COUNT_BIG(o.[OrderId]) AS [OpenOrders]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[IsCancelled] = 0
        GROUP BY o.[CustomerId]
        """;

    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
        => connection.Query<dynamic>(Sql).AsList();
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "Interface-supplied context, not used for the translation: a system prompt describing the agent (Claude Agent SDK) with an instruction about time estimates",
    "Interface-supplied context, not used for the translation: the user's e-mail address",
    "Interface-supplied context, not used for the translation: environment details (working directory, operating system, shell, current date, handling of downloaded files); the model name in the report comes from there"
  ],
  "assumptions": [
    "FindPaymentsForReview: the class PaymentLimits is missing from the input, so the value of ReviewThreshold is unknown and cannot be derived. The constant 1000.00 in the query file is a placeholder, not a value taken from the source. If the real threshold is lower, the translation omits the payments between the two values; if it is higher, it returns too many. Replace the constant ReviewThreshold before relying on this query.",
    "FindCardPayments: Shop.hbm.xml contains no subclass mapping for CardPayment or BankTransfer, so the discriminator value of CardPayment is unknown (as the file stands, CardPayment is not mapped at all). I assumed the real mapping has subclasses discriminated by PaymentType, with CardLast4 mapped to the column of the same name. Instead of guessing a value, the query accepts every PaymentType that occurs on at least one row with a non-null CardLast4. If no card payment in the table has a CardLast4, card payments are missing from the result; if a row of another type carries a CardLast4, all rows of that type are returned as well. Once the value is known, replace the IN predicate with an equality on PaymentType.",
    "FindCardPayments: I assumed that NHibernate types the parameter minAmount after the mapped property, as decimal(18,2), and that the driver rounds the value to two decimals; the CAST reproduces this. It matters only for a minAmount with more than two decimals: if the source sends the value unrounded, or truncates it, payments at the boundary cent can be included or omitted differently.",
    "FindOrdersInWeek: the input does not show how the HQL function week() is rendered. I am not certain that the SQL Server dialects of NHibernate 5.7.0 register it; if nothing registers it, I expect the name to be passed through and SQL Server to reject it. I assumed a registration that renders DATEPART(week, PlacedAt), evaluated with DATEFIRST 7 (week 1 contains January 1, weeks start on Sunday). If the source uses ISO weeks (DATEPART(iso_week, ...)), orders on Sundays, around the turn of the year, and in every year whose ISO numbering is offset are assigned to another week, so other orders are returned.",
    "FindOrdersOfCustomer: the source orders by PlacedAt only, so the order of orders of one customer with the same PlacedAt is undefined in both versions. I kept the ORDER BY unchanged and added no tie-breaker, assuming that the equivalent statement gets the same execution plan and returns ties in the same order. If it does not, the same rows are returned but tied orders can be swapped."
  ]
}
```
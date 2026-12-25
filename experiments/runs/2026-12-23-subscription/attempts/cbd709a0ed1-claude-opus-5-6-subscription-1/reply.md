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
        // ASSUMPTION: the input does not contain the subclass mapping of CardPayment,
        // so the discriminator value 'CARD' is a guess to be checked against the data.
        const string sql = """
            SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[CardLast4]
            FROM [{{schema}}].[Payments] AS p
            WHERE p.[PaymentType] = N'CARD'
              AND p.[Amount] >= @minAmount
            """;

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
    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
    {
        // ASSUMPTION: the input does not contain PaymentLimits.ReviewThreshold;
        // 1000 is a placeholder to be replaced with the real value.
        const decimal limit = 1000m;

        const string sql = """
            SELECT p.[PaymentId], p.[OrderId], p.[Amount]
            FROM [{{schema}}].[Payments] AS p
            WHERE p.[Amount] >= @limit
            """;

        return connection.Query<PaymentRow>(sql, new { limit }).ToList();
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
        const string sql = """
            SELECT p.[PaymentId], p.[OrderId], p.[Amount]
            FROM [{{schema}}].[Payments] AS p
            WHERE p.[OrderId] = @orderId
            """;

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
        // ASSUMPTION: the input does not contain the registration of the HQL function week();
        // it is read as DATEPART(week, ...). If it was registered as the ISO 8601 week,
        // the date part must be iso_week instead.
        const string sql = """
            SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE DATEPART(week, o.[PlacedAt]) = @week
            """;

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
        const string sql = """
            SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE o.[CustomerId] = @customerId
            ORDER BY o.[PlacedAt]
            """;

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
        // COUNT_BIG: the HQL count() returns a 64-bit integer.
        const string sql = """
            SELECT o.[CustomerId] AS [CustomerId], COUNT_BIG(o.[OrderId]) AS [OpenOrders]
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE o.[IsCancelled] = 0
            GROUP BY o.[CustomerId]
            """;

        return connection.Query<dynamic>(sql).ToList();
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
    "The interface supplied the user's e-mail address; it was ignored and is not used in the translation.",
    "The interface supplied a system prompt with agent instructions and a description of the environment (working directory, platform, shell, operating system, date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "MISSING FROM THE INPUT, GUESSED - discriminator value of CardPayment: Shop.hbm.xml maps the discriminator column PaymentType but contains no subclass element for CardPayment or BankTransfer. FindCardPayments filters on PaymentType = N'CARD', which is a guess. NHibernate's default, the full class name, is unlikely because 'Shop.BankTransfer' has 17 characters and the column holds 16. If the real value differs, FindCardPayments returns wrong rows (probably none); correct the literal in FindCardPaymentsQuery.cs.",
    "MISSING FROM THE INPUT, GUESSED - PaymentLimits.ReviewThreshold: the class PaymentLimits is not among the input files. FindPaymentsForReview uses the placeholder 1000m, which nothing in the input supports. Replace the constant 'limit' in FindPaymentsForReviewQuery.cs with the real value; until then the rows of this query cannot be relied on.",
    "MISSING FROM THE INPUT, GUESSED - HQL function week(): to my knowledge the SQL Server dialects of NHibernate do not register it, and SQL Server has no function of that name, so the application presumably registers it in a custom dialect or configuration that was not supplied. It is translated as DATEPART(week, PlacedAt), which depends on DATEFIRST (7 in the caller's session). If it was registered as the ISO 8601 week, replace 'week' with 'iso_week' in FindOrdersInWeekQuery.cs; the two differ for many dates.",
    "The subclasses are assumed to be mapped in the same table, Payments, with the properties CardLast4 and Iban on the columns of the same names.",
    "FindPaymentsForReview and FindPaymentsOfOrder have no filter on PaymentType, because NHibernate adds none for the root class of a hierarchy by default. Every PaymentType in the data is assumed to belong to a mapped subclass; for an unknown value NHibernate would throw, whereas the translation returns the row.",
    "Payment stays abstract as in the input. The added class PaymentRow derives from it and is the row class of the two Payment queries; it carries PaymentId, OrderId and Amount only, not the subclass columns or the discriminator.",
    "count(o.OrderId) is translated as COUNT_BIG, because NHibernate returns the HQL count as a 64-bit integer; OpenOrders is therefore a long.",
    "FindOrdersOfCustomer orders by PlacedAt only, as the source does; the order of rows with equal PlacedAt is undefined in both versions.",
    "The virtual modifiers were dropped because Dapper uses no proxies. CardLast4 and Iban are nullable strings because their columns are nullable.",
    "Each query class is named after its method with the suffix Query, because a C# class cannot contain a method with its own name."
  ]
}
```
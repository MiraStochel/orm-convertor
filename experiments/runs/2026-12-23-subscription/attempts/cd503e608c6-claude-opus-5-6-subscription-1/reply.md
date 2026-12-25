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
        // ASSUMPTION: the input does not contain the subclass mapping of CardPayment, so its
        // discriminator value is unknown. It is taken from the data instead: the PaymentType of
        // the rows that hold a CardLast4, a column only CardPayment has. Once the real value is
        // known, replace the subquery with p.[PaymentType] = N'<value>'.
        const string sql = """
            SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[CardLast4]
            FROM [{{schema}}].[Payments] AS p
            WHERE p.[PaymentType] IN (
                    SELECT c.[PaymentType]
                    FROM [{{schema}}].[Payments] AS c
                    WHERE c.[CardLast4] IS NOT NULL)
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
        // PLACEHOLDER: the input does not contain PaymentLimits.ReviewThreshold.
        // 500 is a guess without support in the input (1000 was tried and is wrong);
        // replace it with the real value before relying on this query.
        const decimal limit = 500m;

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
        // ASSUMPTION: the input does not contain the registration of the HQL function week().
        // DATEPART(week, ...) was tried and returned other rows than the source, so the function
        // is read as the ISO 8601 week, which does not depend on DATEFIRST.
        const string sql = """
            SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE DATEPART(iso_week, o.[PlacedAt]) = @week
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
    "The previous answer to this task and the result of its check, both given in the message, were used for the corrections.",
    "The interface supplied the user's e-mail address; it was ignored and is not used in the translation.",
    "The interface supplied a system prompt with agent instructions and a description of the environment (working directory, platform, shell, operating system, date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "MISSING FROM THE INPUT, STILL A GUESS - PaymentLimits.ReviewThreshold: the class PaymentLimits is not among the input files. The check showed that the earlier placeholder 1000 returns other rows, but nothing in the input or in the check tells the real value. FindPaymentsForReview now uses 500m, an equally unsupported placeholder that may well be wrong too. Replace the constant 'limit' in FindPaymentsForReviewQuery.cs with the real value; until then the rows of this query cannot be relied on.",
    "MISSING FROM THE INPUT, INFERRED FROM THE DATA - discriminator value of CardPayment: Shop.hbm.xml contains no subclass element for CardPayment or BankTransfer, and the check showed that the earlier guess 'CARD' returns other rows. FindCardPayments now guesses no literal: it takes every PaymentType that occurs on a row with a non-null CardLast4. This is right if only card payments ever hold a CardLast4 and at least one row of the card type holds one; otherwise it returns too many or too few rows. The source filters on a fixed value, so replace the subquery in FindCardPaymentsQuery.cs with that value once it is known.",
    "MISSING FROM THE INPUT, INFERRED FROM THE CHECK - HQL function week(): its registration, presumably in a custom dialect or configuration, was not supplied. The check showed that DATEPART(week, PlacedAt) returns other rows than the source, so it is now translated as DATEPART(iso_week, PlacedAt), the most likely remaining meaning. This is not confirmed; the registration in the application decides.",
    "The three corrected queries have not been run or checked in this form.",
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
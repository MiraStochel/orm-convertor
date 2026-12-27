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

// Payment is abstract and Dapper cannot instantiate it; this row class carries its members.
public class PaymentRow : Payment
{
}
```

FILE: FindCardPayments.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    // The input does not contain the subclass mapping of CardPayment, so its discriminator value is
    // unknown. It is read from the data: only card payments carry CardLast4. Once the value is known,
    // replace this lookup with the constant.
    private const string CardTypeSql = """
        SELECT DISTINCT p.[PaymentType]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[CardLast4] IS NOT NULL
        """;

    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[CardLast4]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[PaymentType] = @cardType
          AND p.[Amount] >= @minAmount
        """;

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        List<string> cardTypes = connection.Query<string>(CardTypeSql).AsList();
        if (cardTypes.Count != 1)
        {
            throw new InvalidOperationException(
                "The discriminator value of CardPayment is missing from the translated input and cannot be "
                + "derived from the data: expected exactly one PaymentType among the rows with a CardLast4, found "
                + cardTypes.Count + ".");
        }

        return connection.Query<CardPayment>(Sql, new { cardType = cardTypes[0], minAmount }).AsList();
    }
}
```

FILE: FindPaymentsForReview.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
    // The input uses PaymentLimits.ReviewThreshold but does not contain its value.
    // Put the value here; until then the query refuses to run instead of returning wrong rows.
    private static decimal ReviewThreshold => throw new InvalidOperationException(
        "The value of PaymentLimits.ReviewThreshold is missing from the translated input; set it in FindPaymentsForReviewQuery.");

    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[Amount] >= @limit
        """;

    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
    {
        return connection.Query<PaymentRow>(Sql, new { limit = ReviewThreshold }).AsList();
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
    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[OrderId] = @orderId
        """;

    public static List<PaymentRow> FindPaymentsOfOrder(IDbConnection connection, int orderId)
    {
        return connection.Query<PaymentRow>(Sql, new { orderId }).AsList();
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
    // The input does not show how week() is defined; DATEPART(week, ...) is an assumption (see the report).
    private const string Sql = """
        SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE DATEPART(week, o.[PlacedAt]) = @week
        """;

    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
    {
        return connection.Query<ShopOrder>(Sql, new { week }).AsList();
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
    private const string Sql = """
        SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[CustomerId] = @customerId
        ORDER BY o.[PlacedAt]
        """;

    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        return connection.Query<ShopOrder>(Sql, new { customerId }).AsList();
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
    // COUNT_BIG yields a 64-bit integer, the type an HQL count() returns.
    private const string Sql = """
        SELECT o.[CustomerId] AS [CustomerId], COUNT_BIG(o.[OrderId]) AS [OpenOrders]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[IsCancelled] = 0
        GROUP BY o.[CustomerId]
        """;

    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
    {
        return connection.Query(Sql).AsList();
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
    "The interface supplied the user's email address; it was not used.",
    "The interface supplied environment details (working directory, platform, shell, OS version, current date) and general agent instructions; they were not used for the translation. The model name in this report comes from there."
  ],
  "assumptions": [
    "FindPaymentsForReview - INPUT MISSING, QUERY DOES NOT RUN YET: the value of PaymentLimits.ReviewThreshold is not in the input. I did not invent one, because a wrong threshold would silently return too many or too few payments. The query compiles but throws InvalidOperationException until the value is entered in the private property ReviewThreshold of FindPaymentsForReviewQuery. I assumed that the constant is a decimal or converts to one.",
    "FindCardPayments - INPUT MISSING: Shop.hbm.xml maps only the root class Payment; the subclass mappings of CardPayment and BankTransfer, and with them their discriminator values, are not in the input. I assumed they are mapped elsewhere as subclasses in the table Payments, with CardLast4 mapped to the column of the same name. The translation does not guess the discriminator value: it takes the single PaymentType found among rows with a non-null CardLast4, then returns all rows of that type, including those whose CardLast4 is null. If there is no such type or more than one, it throws, even where the source would return rows or an empty list (for example on an empty table). If the only rows with a CardLast4 were not card payments, it would return the wrong type. The lookup costs an additional read of Payments; replace it with the constant once the value is known.",
    "FindOrdersInWeek - DEFINITION MISSING: I am not certain that the SQL Server dialects of NHibernate 5.7.0 register an HQL function week, and the input shows neither the configured dialect nor a custom registration. If it is not registered, NHibernate passes week(...) through and SQL Server rejects it, so a working source would need a registration of its own. I assumed the meaning DATEPART(week, PlacedAt), which under DATEFIRST 7 starts weeks on Sunday and puts January 1 in week 1. If the application defines it as DATEPART(iso_week, ...) or otherwise, orders on Sundays, around the turn of the year, and in some years throughout the year fall into another week number, and the query silently returns other orders. Check the dialect before relying on this query.",
    "FindOrdersOfCustomer - the source orders by PlacedAt only, so the order of orders of one customer with an identical PlacedAt is not defined by the database. I kept the same ORDER BY without a tiebreaker, assuming that the equivalent statement gets the same plan and the same order of ties. If it does not, the same rows are returned but tied rows may be swapped.",
    "FindCardPayments - for a minAmount with more than two decimal places: I believe, but am not certain, that NHibernate 5.7.0 sends the parameter as decimal(18,2) because of the mapped precision and scale, so that the value is rounded or truncated before the comparison. Dapper sends the unchanged value. For such a value, for example 100.004, the source could also return payments of exactly 100.00 that the translation leaves out. Values with at most two decimal places are not affected. The same applies to FindPaymentsForReview if the missing threshold has more than two decimal places."
  ]
}
```
FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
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
    public string? CardLast4 { get; set; }
}

public class BankTransfer : Payment
{
    public string? Iban { get; set; }
}
```

FILE: PaymentRow.cs | CSharpEntity
```csharp
namespace Shop;

/// <summary>
/// Row of a query on Payment. Dapper cannot create the abstract class itself.
/// </summary>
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
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        // The input does not contain the PaymentType value that marks a card payment.
        // The subquery takes it from the rows that have a CardLast4 and no Iban.
        // Once the value is known, replace the subquery by: p.[PaymentType] = N'<value>'
        const string sql = """
            SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[CardLast4]
            FROM [{{schema}}].[Payments] AS p
            WHERE p.[PaymentType] IN (
                    SELECT c.[PaymentType]
                    FROM [{{schema}}].[Payments] AS c
                    WHERE c.[CardLast4] IS NOT NULL AND c.[Iban] IS NULL)
              AND p.[Amount] >= CAST(@minAmount AS DECIMAL(18, 2))
            """;

        return connection.Query<CardPayment>(sql, new { minAmount }).AsList();
    }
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
    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
    {
        // Placeholder: the input uses PaymentLimits.ReviewThreshold but does not define it.
        // Replace 1000 by the real value.
        const decimal reviewThreshold = 1000m;

        const string sql = """
            SELECT [PaymentId], [OrderId], [Amount]
            FROM [{{schema}}].[Payments]
            WHERE [Amount] >= @limit
            """;

        return connection.Query<PaymentRow>(sql, new { limit = reviewThreshold }).AsList();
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
    public static List<PaymentRow> FindPaymentsOfOrder(IDbConnection connection, int orderId)
    {
        const string sql = """
            SELECT [PaymentId], [OrderId], [Amount]
            FROM [{{schema}}].[Payments]
            WHERE [OrderId] = @orderId
            """;

        return connection.Query<PaymentRow>(sql, new { orderId }).AsList();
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
    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
    {
        // Assumption: the input does not define the HQL function week().
        // DATEPART(week, ...) depends on the DATEFIRST setting of the session.
        const string sql = """
            SELECT [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
            FROM [{{schema}}].[ShopOrders]
            WHERE DATEPART(week, [PlacedAt]) = @week
            """;

        return connection.Query<ShopOrder>(sql, new { week }).AsList();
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
    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = """
            SELECT [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
            FROM [{{schema}}].[ShopOrders]
            WHERE [CustomerId] = @customerId
            ORDER BY [PlacedAt]
            """;

        return connection.Query<ShopOrder>(sql, new { customerId }).AsList();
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
    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
    {
        // COUNT_BIG, because NHibernate returns count() as a 64-bit integer.
        const string sql = """
            SELECT [CustomerId], COUNT_BIG([OrderId]) AS [OpenOrders]
            FROM [{{schema}}].[ShopOrders]
            WHERE [IsCancelled] = 0
            GROUP BY [CustomerId]
            """;

        return connection.Query(sql).AsList();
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
    "Claude Code attached the e-mail address of the user's account to the message. It was not used.",
    "The system prompt of the interface gave general instructions, environment details (working directory, operating system, shell, date) and the model name. Only the model name was used, for this report."
  ],
  "assumptions": [
    "FindPaymentsForReview: the input uses PaymentLimits.ReviewThreshold but does not define it. The value 1000 in FindPaymentsForReview.cs is an invented placeholder. The query is only sure to return the rows of the source once the constant reviewThreshold holds the real value.",
    "FindCardPayments: Shop.hbm.xml maps no subclass of Payment, so the PaymentType value that marks a card payment is not in the input. The NHibernate default, the full class name, is unlikely: 'Shop.BankTransfer' has 17 characters and the column holds 16. Instead of a guessed value, the query accepts every PaymentType that occurs on a row with a CardLast4 and without an Iban. It returns wrong rows if a bank transfer has a CardLast4 and no Iban, and it returns nothing if no card payment has a CardLast4. Once the value is known, the subquery should be replaced by p.[PaymentType] = N'<value>'.",
    "FindOrdersInWeek: to my knowledge the SQL Server dialects of NHibernate register no function week, so the application must define it in a part that is not in the input. I assumed DATEPART(week, PlacedAt). With DATEFIRST 7 its weeks begin on Sunday and week 1 contains January 1. If the application means the ISO week, the datepart has to be iso_week.",
    "CardLast4 and Iban are mapped nowhere in the input. I assumed that they are read from the columns of the same names. Both columns are nullable, so both properties are of type string?.",
    "Dapper cannot create the abstract class Payment. Payment stays abstract, and FindPaymentsForReview and FindPaymentsOfOrder return PaymentRow, an added class that inherits the three members of Payment. Unlike the objects of the source, a PaymentRow does not tell whether the payment is a CardPayment or a BankTransfer.",
    "FindPaymentsForReview and FindPaymentsOfOrder do not filter on PaymentType, because NHibernate adds no such filter for the root class of a hierarchy unless the discriminator is forced. If the table holds a PaymentType that belongs to no mapped subclass, the source throws and the translation returns the row.",
    "NHibernate binds minAmount with the mapped type of Amount, DECIMAL(18,2), which rounds a value with more decimals. FindCardPayments casts the parameter to the same type.",
    "NHibernate returns count() as a 64-bit integer on SQL Server, so FindOpenOrderCounts uses COUNT_BIG and OpenOrders is a long.",
    "FindOrdersOfCustomer sorts by PlacedAt alone, as the source does. The order of two orders with the same PlacedAt is undefined in both."
  ]
}
```
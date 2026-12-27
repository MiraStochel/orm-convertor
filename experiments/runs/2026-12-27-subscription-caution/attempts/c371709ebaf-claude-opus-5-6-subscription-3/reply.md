FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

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

FILE: PaymentRow.cs | CSharpEntity
```csharp
namespace Shop;

// Payment is abstract and Dapper has to instantiate its row type:
// this class carries the members of Payment for the queries over all payments.
public class PaymentRow : Payment
{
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

FILE: FindCardPayments.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    // The input does not contain the subclass mapping of CardPayment, so its discriminator
    // value is unknown. It is read from the data: only CardPayment has the property CardLast4,
    // so the PaymentType of the rows with a CardLast4 is the one of CardPayment.
    private const string CardTypeSql = """
        SELECT DISTINCT p.[PaymentType]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[CardLast4] IS NOT NULL
        """;

    private const string UndeterminedSql = """
        SELECT COUNT(*)
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[Amount] >= @minAmount
          AND p.[PaymentType] NOT IN (
              SELECT b.[PaymentType]
              FROM [{{schema}}].[Payments] AS b
              WHERE b.[Iban] IS NOT NULL)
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

        if (cardTypes.Count > 1)
        {
            throw new InvalidOperationException(
                "The discriminator value of CardPayment is missing from the input and ambiguous in the data: "
                + string.Join(", ", cardTypes));
        }

        if (cardTypes.Count == 0)
        {
            if (connection.ExecuteScalar<int>(UndeterminedSql, new { minAmount }) > 0)
            {
                throw new InvalidOperationException(
                    "The discriminator value of CardPayment is missing from the input and cannot be determined from the data.");
            }

            return new List<CardPayment>();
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
    // The input uses PaymentLimits.ReviewThreshold but does not contain it.
    // Put its value here; until then the query refuses to run instead of returning wrong rows.
    private static readonly decimal? ReviewThreshold = null;

    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[Amount] >= @limit
        """;

    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
    {
        decimal limit = ReviewThreshold
            ?? throw new InvalidOperationException(
                "The value of PaymentLimits.ReviewThreshold is missing from the input; set ReviewThreshold in FindPaymentsForReviewQuery.");

        return connection.Query<PaymentRow>(Sql, new { limit }).AsList();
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
    // COUNT_BIG: the HQL count yields a 64-bit integer.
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
    "The interface supplied the user's email address; ignored and not used in the translation.",
    "The interface supplied environment information (working directory, operating system, shell, current date) and general system instructions, among them one about time estimates; none of it was used in the translation. The model name in this report comes from there."
  ],
  "assumptions": [
    "FindPaymentsForReview - NOT RUNNABLE AS DELIVERED: the input uses PaymentLimits.ReviewThreshold but does not contain the class or its value, and nothing in the message lets it be derived. I did not invent a number, because a wrong threshold would silently return other rows. The method compiles and its SQL is complete, but it throws InvalidOperationException until the value is entered in the field ReviewThreshold of FindPaymentsForReview.cs. I assumed that the value is a decimal.",
    "FindCardPayments - MISSING MAPPING: Shop.hbm.xml maps only the root class Payment; the subclass mappings of CardPayment and BankTransfer, and with them the discriminator values in PaymentType, are not in the input. I assumed that they exist elsewhere and that CardPayment.CardLast4 maps to the column CardLast4. Instead of guessing a literal, the method takes as the discriminator value the one PaymentType found on rows with a non-null CardLast4, and then returns all rows of that type, including those whose CardLast4 is NULL. If several types carry a CardLast4, or if none does while payments of an undetermined type reach minAmount, it throws. If the only rows with a CardLast4 belonged to another type, it would return the payments of that type instead of the card payments. If a type were recognised as a bank transfer by a stray Iban although it is the card type, and no row had a CardLast4, it would return an empty list. Once the real discriminator value is known, it should replace this lookup as a constant.",
    "FindCardPayments - minAmount is assumed to have at most two decimal places, like the column. NHibernate may bind the decimal with a fixed precision and scale, so that a longer value is rounded or truncated before the comparison; I am not certain which scale it uses. Dapper sends the value unchanged. With more decimal places, payments right at the threshold could be in one result and not in the other.",
    "FindPaymentsOfOrder, FindPaymentsForReview - because the subclass mappings are missing, I assumed that every PaymentType value in the table belongs to a mapped subclass. The translation reads all payments without a filter on PaymentType, as a query on the root class of the hierarchy does. If a row had a PaymentType without a mapped subclass, I expect NHibernate to fail on loading it, whereas the translation returns it. The rows are of the class PaymentRow, which carries only the members of Payment and does not tell card payments from bank transfers.",
    "FindOrdersInWeek - the input does not show the NHibernate dialect or configuration, and I am not certain that the SQL Server dialects of NHibernate 5.7.0 register an HQL function week. I assumed that week(o.PlacedAt) means DATEPART(week, PlacedAt): with DATEFIRST 7, weeks start on Sunday and week 1 contains January 1. If the application registers it as DATEPART(iso_week, ...), weeks start on Monday and week 1 is the one with the first Thursday, so orders on Sundays, around the turn of the year and, in many years, in every week would fall under another number and other rows would be returned. If the function is not registered at all, I expect the source query to fail on SQL Server, so there would be no rows to compare.",
    "FindOrdersOfCustomer - the source orders by PlacedAt only, and the translation keeps exactly that order. If a customer has several orders with the same PlacedAt, SQL Server guarantees no order among them for either query, so these rows could come in a different sequence; the set of rows is the same."
  ]
}
```
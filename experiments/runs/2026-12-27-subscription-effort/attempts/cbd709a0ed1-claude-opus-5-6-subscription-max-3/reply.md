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

public class Payment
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

FILE: FindCardPaymentsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        // The input does not map CardPayment, so its discriminator value is not known: N'CARD' is an assumption.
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
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
    public static List<Payment> FindPaymentsForReview(IDbConnection connection)
    {
        // The input does not define PaymentLimits.ReviewThreshold: this value is a placeholder.
        const decimal reviewThreshold = 1000m;

        const string sql = """
            SELECT p.[PaymentId], p.[OrderId], p.[Amount]
            FROM [{{schema}}].[Payments] AS p
            WHERE p.[Amount] >= @limit
            """;

        return connection.Query<Payment>(sql, new { limit = reviewThreshold }).ToList();
    }
}
```

FILE: FindPaymentsOfOrderQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsOfOrderQuery
{
    public static List<Payment> FindPaymentsOfOrder(IDbConnection connection, int orderId)
    {
        const string sql = """
            SELECT p.[PaymentId], p.[OrderId], p.[Amount]
            FROM [{{schema}}].[Payments] AS p
            WHERE p.[OrderId] = @orderId
            """;

        return connection.Query<Payment>(sql, new { orderId }).ToList();
    }
}
```

FILE: FindOrdersInWeekQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersInWeekQuery
{
    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
    {
        // The input does not define the HQL function week(): DATEPART(week, ...) is an assumption.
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
using System.Data;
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
using System.Data;
using Dapper;

namespace Shop;

public static class FindOpenOrderCountsQuery
{
    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
    {
        const string sql = """
            SELECT o.[CustomerId], COUNT_BIG(o.[OrderId]) AS [OpenOrders]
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
    "System prompt of the interface (Claude Agent SDK): general instructions and a description of the environment (working directory, operating system, shells, current date, model name). Only the model name was used, for this report; the rest was ignored.",
    "A system reminder with the e-mail address of the user's account: ignored."
  ],
  "assumptions": [
    "FindCardPayments, missing input: Shop.hbm.xml contains no subclass mapping for CardPayment or BankTransfer, so their discriminator values are not in the input. PaymentType = N'CARD' is a guess (under the case-insensitive collation it also matches 'Card'). If the stored value is another one, the query misses the card payments; put the discriminator-value of CardPayment into the SQL text.",
    "FindPaymentsForReview, missing input: PaymentLimits.ReviewThreshold is used but not defined. The value 1000 is a placeholder with no basis in the input; replace it with the real value, otherwise the rows can differ from those of the source.",
    "FindOrdersInWeek, missing input: to my knowledge the SQL Server dialects of NHibernate register no HQL function week(), so the application must register it itself, and that code is not in the input. I assumed DATEPART(week, PlacedAt), which under DATEFIRST 7 starts weeks on Sunday and always puts 1 January in week 1. If the registration means ISO weeks, the expression must be DATEPART(iso_week, PlacedAt).",
    "CardPayment.CardLast4 and BankTransfer.Iban read the columns of the same name, because their mapping is missing as well. Both are nullable strings because the columns allow NULL.",
    "Payment is a concrete class instead of an abstract one, because Dapper has to create instances of it. FindPaymentsForReview and FindPaymentsOfOrder return Payment objects with PaymentId, OrderId and Amount only, where NHibernate returns CardPayment and BankTransfer objects.",
    "FindPaymentsForReview and FindPaymentsOfOrder do not filter on PaymentType, because NHibernate adds no discriminator condition for the root class of a hierarchy unless the discriminator is mapped with force='true', which it is not here.",
    "OpenOrders is computed with COUNT_BIG and is a 64-bit integer, because NHibernate returns an HQL count() as Int64 on SQL Server.",
    "FindOrdersOfCustomer sorts by PlacedAt alone, as the source does; the order of orders with the same PlacedAt is undefined in both."
  ]
}
```
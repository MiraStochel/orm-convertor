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

FILE: FindCardPayments.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        // The discriminator value of CardPayment is not in the input.
        // Assumption: it is the PaymentType of the rows that have a CardLast4.
        const string sql = """
            SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[CardLast4]
            FROM [{{schema}}].[Payments] AS p
            WHERE p.[PaymentType] IN (
                    SELECT c.[PaymentType]
                    FROM [{{schema}}].[Payments] AS c
                    WHERE c.[CardLast4] IS NOT NULL)
              AND p.[Amount] >= @minAmount
            """;

        return connection.Query<CardPayment>(sql, new { minAmount }).AsList();
    }
}
```

FILE: FindPaymentsForReview.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
    public static List<Payment> FindPaymentsForReview(IDbConnection connection)
    {
        // The value of PaymentLimits.ReviewThreshold is not in the input.
        // Assumption: 1000 is a guess; put the real value here.
        const decimal reviewThreshold = 1000m;

        const string sql = """
            SELECT p.[PaymentId], p.[OrderId], p.[Amount]
            FROM [{{schema}}].[Payments] AS p
            WHERE p.[Amount] >= @limit
            """;

        return connection.Query<Payment>(sql, new { limit = reviewThreshold }).AsList();
    }
}
```

FILE: FindPaymentsOfOrder.cs | CSharpQuery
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

        return connection.Query<Payment>(sql, new { orderId }).AsList();
    }
}
```

FILE: FindOrdersInWeek.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersInWeekQuery
{
    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
    {
        // The definition of the HQL function week is not in the input.
        // Assumption: it stands for DATEPART(week, ...), not DATEPART(iso_week, ...).
        const string sql = """
            SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE DATEPART(week, o.[PlacedAt]) = @week
            """;

        return connection.Query<ShopOrder>(sql, new { week }).AsList();
    }
}
```

FILE: FindOrdersOfCustomer.cs | CSharpQuery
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

        return connection.Query<ShopOrder>(sql, new { customerId }).AsList();
    }
}
```

FILE: FindOpenOrderCounts.cs | CSharpQuery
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

        return connection.Query<dynamic>(sql).AsList();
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
    "System prompt of the interface (Claude Agent SDK): general working instructions and details of the environment (working directory, operating system, shells, date, model name). Not used for the translation; only the model name in this report comes from it.",
    "The e-mail address of the user, attached to the message automatically by Claude Code. Not used."
  ],
  "assumptions": [
    "The value of PaymentLimits.ReviewThreshold is missing: the class PaymentLimits is not among the input files. FindPaymentsForReview uses 1000, which is a guess that nothing in the input supports. If the real value differs, the query can return the wrong rows; replace the constant reviewThreshold in FindPaymentsForReview.cs.",
    "The mapping of the subclasses is missing: Shop.hbm.xml declares the discriminator column PaymentType for Payment but has no subclass element for CardPayment or BankTransfer, so their discriminator values are unknown. NHibernate's default, the full class name, does not fit: Shop.BankTransfer has 17 characters and the column holds 16. FindCardPayments does not guess a value: it takes as card payments all rows whose PaymentType also occurs on a row with a CardLast4. That is correct as long as CardLast4 is filled only on card payments and on at least one of them. When the value is known, replace the subquery with PaymentType = N'...'. The properties CardLast4 and Iban are assumed to map to the columns of the same name.",
    "The definition of the HQL function week is missing: as far as I know, NHibernate's SQL Server dialects do not register one, so the source must register it in code that is not in the input. FindOrdersInWeek assumes DATEPART(week, PlacedAt), which with DATEFIRST 7 starts week 1 on 1 January and every later week on a Sunday. If the source means ISO weeks, the numbers differ on every Sunday and on some other dates, and the query needs DATEPART(iso_week, PlacedAt).",
    "Payment is abstract in the source and a concrete class here, because Dapper has to create its instances. FindPaymentsForReview and FindPaymentsOfOrder return it with PaymentId, OrderId and Amount, so their rows do not show whether a payment is a CardPayment or a BankTransfer, and they do not carry CardLast4 or Iban.",
    "Both queries on Payment read every PaymentType without a filter, because NHibernate adds none for the root class of a hierarchy. This assumes that the table holds only payments whose PaymentType belongs to a mapped subclass; NHibernate would throw an exception on any other.",
    "count in HQL returns a 64-bit integer in NHibernate, so FindOpenOrderCounts uses COUNT_BIG and OpenOrders is a long.",
    "FindOrdersOfCustomer sorts by PlacedAt alone, as the source does. The order of orders with the same PlacedAt is undefined in the source and stays undefined here."
  ]
}
```
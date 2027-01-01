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

public class PaymentRow
{
    public int PaymentId { get; set; }
    public int OrderId { get; set; }
    public decimal Amount { get; set; }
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
        const string sql = """
            SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[CardLast4]
            FROM [{{schema}}].[Payments] AS p
            WHERE p.[PaymentType] = N'CardPayment'
              AND p.[Amount] >= @minAmount
            """;
        return connection.Query<CardPayment>(sql, new { minAmount }).ToList();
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
    private const decimal ReviewThreshold = 100.00m;

    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
    {
        const string sql = """
            SELECT p.[PaymentId], p.[OrderId], p.[Amount]
            FROM [{{schema}}].[Payments] AS p
            WHERE p.[Amount] >= @limit
            """;
        return connection.Query<PaymentRow>(sql, new { limit = ReviewThreshold }).ToList();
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

FILE: FindOrdersInWeek.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersInWeekQuery
{
    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
    {
        const string sql = """
            SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE DATEPART(week, o.[PlacedAt]) = @week
            """;
        return connection.Query<ShopOrder>(sql, new { week }).ToList();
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
        return connection.Query<ShopOrder>(sql, new { customerId }).ToList();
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
        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by my interface and not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The hbm file maps Payment as abstract with discriminator column PaymentType but maps no subclass elements, so CardPayment and BankTransfer are not mapped in NHibernate as written. The translation assumes the PaymentType values stored are the unqualified class names 'CardPayment' and 'BankTransfer' (the intended discriminator values).",
    "FindCardPayments filters PaymentType = N'CardPayment' and returns CardPayment rows (PaymentId, OrderId, Amount, CardLast4).",
    "FindPaymentsForReview and FindPaymentsOfOrder are polymorphic over Payment and return no discriminator filter; they return PaymentRow rows carrying the Payment members PaymentId, OrderId and Amount.",
    "PaymentLimits.ReviewThreshold is not in the input. The translation assumes the value 100.00m as a private constant in FindPaymentsForReviewQuery; it must be equal to the real PaymentLimits.ReviewThreshold for the comparison to hold.",
    "HQL week(o.PlacedAt) is translated to DATEPART(week, PlacedAt). With the session DATEFIRST 7 this gives the same week numbering as the source; the NHibernate week function is assumed to map to the same SQL Server function.",
    "FindOpenOrderCounts uses COUNT_BIG so that OpenOrders arrives as a 64-bit integer, matching the Int64 that NHibernate returns for count(); the column CustomerId is a 32-bit integer.",
    "The HQL 'o.IsCancelled = false' is translated to [IsCancelled] = 0 on the bit column.",
    "FindOrdersOfCustomer orders by PlacedAt only, with no tie-breaker, as the source does; rows with equal PlacedAt may come back in any order.",
    "Entity classes are named and typed after the columns they read. Payment stays abstract as in the input and is not instantiated by Dapper. The nullable columns CardLast4 and Iban are declared as nullable strings; non-nullable strings are initialized to string.Empty.",
    "Entity properties are non-virtual because Dapper does not need NHibernate proxies.",
    "The schema placeholder {{schema}} is written inside the brackets of every table name in the SQL texts and in the entity annotations where needed; the entity classes carry no table annotation.",
    "Implicit usings System, System.Collections.Generic and System.Linq are not repeated in the files; System.Data and Dapper are declared where used.",
    "FindOpenOrderCounts returns rows as Dapper dynamic objects obtained with Query(sql).ToList(), giving a List<dynamic>.",
    "Each query class is named <MethodName>Query because a method cannot share the name of its enclosing class."
  ]
}
```
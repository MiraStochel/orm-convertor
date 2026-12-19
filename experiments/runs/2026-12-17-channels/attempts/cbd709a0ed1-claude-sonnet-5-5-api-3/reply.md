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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        const string sql =
            "SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[CardLast4] " +
            "FROM [{{schema}}].[Payments] p " +
            "WHERE p.[PaymentType] = N'CardPayment' AND p.[Amount] >= @minAmount";
        return connection.Query<CardPayment>(sql, new { minAmount }).ToList();
    }
}
```

FILE: FindPaymentsForReview.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
    // PaymentLimits.ReviewThreshold is not part of the input; its value is assumed.
    private const decimal ReviewThreshold = 1000m;

    private sealed class Row
    {
        public int PaymentId { get; set; }
        public int OrderId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentType { get; set; } = string.Empty;
        public string? CardLast4 { get; set; }
        public string? Iban { get; set; }
    }

    public static List<Payment> FindPaymentsForReview(IDbConnection connection)
    {
        const string sql =
            "SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[PaymentType], p.[CardLast4], p.[Iban] " +
            "FROM [{{schema}}].[Payments] p " +
            "WHERE p.[Amount] >= @limit";
        var rows = connection.Query<Row>(sql, new { limit = ReviewThreshold });
        var result = new List<Payment>();
        foreach (var r in rows)
        {
            if (string.Equals(r.PaymentType, "CardPayment", StringComparison.OrdinalIgnoreCase))
            {
                result.Add(new CardPayment
                {
                    PaymentId = r.PaymentId,
                    OrderId = r.OrderId,
                    Amount = r.Amount,
                    CardLast4 = r.CardLast4
                });
            }
            else if (string.Equals(r.PaymentType, "BankTransfer", StringComparison.OrdinalIgnoreCase))
            {
                result.Add(new BankTransfer
                {
                    PaymentId = r.PaymentId,
                    OrderId = r.OrderId,
                    Amount = r.Amount,
                    Iban = r.Iban
                });
            }
        }
        return result;
    }
}
```

FILE: FindPaymentsOfOrder.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindPaymentsOfOrderQuery
{
    private sealed class Row
    {
        public int PaymentId { get; set; }
        public int OrderId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentType { get; set; } = string.Empty;
        public string? CardLast4 { get; set; }
        public string? Iban { get; set; }
    }

    public static List<Payment> FindPaymentsOfOrder(IDbConnection connection, int orderId)
    {
        const string sql =
            "SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[PaymentType], p.[CardLast4], p.[Iban] " +
            "FROM [{{schema}}].[Payments] p " +
            "WHERE p.[OrderId] = @orderId";
        var rows = connection.Query<Row>(sql, new { orderId });
        var result = new List<Payment>();
        foreach (var r in rows)
        {
            if (string.Equals(r.PaymentType, "CardPayment", StringComparison.OrdinalIgnoreCase))
            {
                result.Add(new CardPayment
                {
                    PaymentId = r.PaymentId,
                    OrderId = r.OrderId,
                    Amount = r.Amount,
                    CardLast4 = r.CardLast4
                });
            }
            else if (string.Equals(r.PaymentType, "BankTransfer", StringComparison.OrdinalIgnoreCase))
            {
                result.Add(new BankTransfer
                {
                    PaymentId = r.PaymentId,
                    OrderId = r.OrderId,
                    Amount = r.Amount,
                    Iban = r.Iban
                });
            }
        }
        return result;
    }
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
    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
    {
        const string sql =
            "SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled] " +
            "FROM [{{schema}}].[ShopOrders] o " +
            "WHERE DATEPART(week, o.[PlacedAt]) = @week";
        return connection.Query<ShopOrder>(sql, new { week }).ToList();
    }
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
    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql =
            "SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled] " +
            "FROM [{{schema}}].[ShopOrders] o " +
            "WHERE o.[CustomerId] = @customerId " +
            "ORDER BY o.[PlacedAt], o.[OrderId]";
        return connection.Query<ShopOrder>(sql, new { customerId }).ToList();
    }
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
    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
    {
        const string sql =
            "SELECT o.[CustomerId] AS CustomerId, COUNT_BIG(o.[OrderId]) AS OpenOrders " +
            "FROM [{{schema}}].[ShopOrders] o " +
            "WHERE o.[IsCancelled] = 0 " +
            "GROUP BY o.[CustomerId]";
        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "PaymentLimits.ReviewThreshold is not in the input. I assumed the value 1000 and put it in FindPaymentsForReviewQuery as a private const decimal. If the real value differs, change that constant.",
    "The mapping declares the PaymentType discriminator but no subclass elements or discriminator values. I assumed the values 'CardPayment' and 'BankTransfer' (the class names), compared case-insensitively in C#, and 'CardPayment' in the SQL of FindCardPayments. If the data uses other values (for example the full names 'Shop.CardPayment'), those literals must change.",
    "Dapper cannot instantiate an abstract class, so FindPaymentsForReview and FindPaymentsOfOrder read into a private row class. They then build CardPayment or BankTransfer instances and return them as List<Payment>. Payment stays abstract, as in the input. Rows with an unknown PaymentType are skipped. NHibernate would have thrown on such rows.",
    "HQL week(o.PlacedAt) has no T-SQL equivalent of the same name, and I am not sure NHibernate's SQL Server dialect registers it. I translated it to DATEPART(week, PlacedAt). The result depends on the session DATEFIRST setting (US default: Sunday first, week 1 contains 1 January). It is not ISO week numbering. If the source dialect used ISO weeks, the datepart must be iso_week.",
    "FindOpenOrderCounts uses COUNT_BIG so that OpenOrders is a 64-bit integer, as NHibernate's HQL count() returns. CustomerId is an int. The HQL condition IsCancelled = false became IsCancelled = 0.",
    "FindOrdersOfCustomer orders by PlacedAt as the input does. I added OrderId as a tie-breaker so the order is deterministic. The source order among equal PlacedAt values was undefined.",
    "Query classes are named <Method>Query because a C# class cannot contain a member with its own name. The method names and parameter names are as specified.",
    "CardLast4 is CHAR(4), so SQL Server returns it padded to 4 characters. I left it unchanged, as NHibernate would return it. Nullable columns (CardLast4, Iban) are string?; the non-null Name defaults to an empty string.",
    "No table or column attributes are used, since Dapper maps by column name and the SQL names the schema {{schema}} explicitly."
  ]
}
```
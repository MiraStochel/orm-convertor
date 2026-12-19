FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Payments", Schema = "{{schema}}")]
public abstract class Payment
{
    public int PaymentId { get; set; }
    public int OrderId { get; set; }
    public decimal Amount { get; set; }
}
```

FILE: CardPayment.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Payments", Schema = "{{schema}}")]
public class CardPayment : Payment
{
    public string? CardLast4 { get; set; }
}
```

FILE: BankTransfer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Payments", Schema = "{{schema}}")]
public class BankTransfer : Payment
{
    public string? Iban { get; set; }
}
```

FILE: PaymentRow.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Payments", Schema = "{{schema}}")]
public class PaymentRow
{
    public int PaymentId { get; set; }
    public int OrderId { get; set; }
    public decimal Amount { get; set; }
}
```

FILE: FindCardPayments.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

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
using Dapper;
using System.Data;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
    {
        const string sql = """
            SELECT p.[PaymentId], p.[OrderId], p.[Amount]
            FROM [{{schema}}].[Payments] AS p
            WHERE p.[Amount] >= @limit
            """;
        return connection.Query<PaymentRow>(sql, new { limit = PaymentLimits.ReviewThreshold }).ToList();
    }
}
```

FILE: FindPaymentsOfOrder.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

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
using Dapper;
using System.Data;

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
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrdersOfCustomerQuery
{
    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = """
            SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE o.[CustomerId] = @customerId
            ORDER BY o.[PlacedAt], o.[OrderId]
            """;
        return connection.Query<ShopOrder>(sql, new { customerId }).ToList();
    }
}
```

FILE: FindOpenOrderCounts.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOpenOrderCountsQuery
{
    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
    {
        const string sql = """
            SELECT o.[CustomerId], COUNT(o.[OrderId]) AS [OpenOrders]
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
  "model": "Claude, made by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The discriminator values of the Payments table are the unqualified class names 'CardPayment' and 'BankTransfer'. The input mapping gives no discriminator-value and no subclass elements for CardPayment and BankTransfer. NHibernate's default would be the full name (for example 'Shop.BankTransfer', 17 characters), which does not fit NVARCHAR(16), so I did not use it. If the data uses other values, the type filters in FindCardPayments must change.",
    "PaymentLimits.ReviewThreshold is used by the source but is not in the input. I reference it unchanged, as a decimal member of a static class PaymentLimits in namespace Shop, supplied by the caller. The translation does not compile without it, and its value must equal the source's value for the comparison to match.",
    "Payment is abstract and Dapper cannot instantiate it. FindPaymentsForReview and FindPaymentsOfOrder return PaymentRow, a concrete row class with the members of Payment (PaymentId, OrderId, Amount). Polymorphic rows are not split by subtype there, as in the source; CardPayment and BankTransfer rows are not returned by those two queries.",
    "FindCardPayments filters on PaymentType = 'CardPayment', which reproduces the NHibernate subclass filter of 'from CardPayment'.",
    "The HQL function week(o.PlacedAt) is translated as DATEPART(week, PlacedAt). This follows the server's DATEFIRST setting, which NHibernate's SQL also uses. It is not ISO week (DATEPART(ISO_WEEK)).",
    "FindOrdersOfCustomer adds OrderId as a secondary ORDER BY key so that rows with equal PlacedAt have a deterministic order. The source has no tie-breaker, so its order for ties is unspecified.",
    "FindOpenOrderCounts uses COUNT(OrderId), which returns int in SQL Server, matching NHibernate's Int32 result. The dynamic rows carry the columns CustomerId and OpenOrders.",
    "The hbm.xml mapping is not translated into a file, because the task forbids configuration. Its table, schema, key and column facts are carried by the [Table] attributes and by the SQL text instead. [Table] is informational for Dapper; the SQL names the tables directly.",
    "Every table reference is written as [{{schema}}].[TableName], with the placeholder left in place.",
    "The virtual modifiers of the source properties are removed, because no NHibernate proxies are needed. Non-nullable string properties are initialized to string.Empty for nullable reference types; nullable columns (CardLast4, Iban) are string?.",
    "Parameters are passed as anonymous objects with the source parameter names. The decimal parameter minAmount is sent by Dapper with its default decimal sizing, which is exact for amounts with at most two decimals.",
    "Nothing is created, altered or dropped; no repository class, configuration or connection string is produced."
  ]
}
```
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
using Dapper;
using System.Data;

namespace Shop;

public static class FindCardPaymentsQuery
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        const string sql = """
            SELECT p.PaymentId, p.OrderId, p.Amount, p.CardLast4
            FROM [{{schema}}].[Payments] AS p
            WHERE p.PaymentType = N'CardPayment'
              AND p.Amount >= @minAmount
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
    private static class PaymentLimits
    {
        public const decimal ReviewThreshold = 100.00m;
    }

    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
    {
        const string sql = """
            SELECT p.PaymentId, p.OrderId, p.Amount
            FROM [{{schema}}].[Payments] AS p
            WHERE p.Amount >= @limit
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
            SELECT p.PaymentId, p.OrderId, p.Amount
            FROM [{{schema}}].[Payments] AS p
            WHERE p.OrderId = @orderId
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
            SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE DATEPART(WEEK, o.PlacedAt) = @week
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
            SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE o.CustomerId = @customerId
            ORDER BY o.PlacedAt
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
            SELECT o.CustomerId, COUNT_BIG(o.OrderId) AS OpenOrders
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE o.IsCancelled = 0
            GROUP BY o.CustomerId
            """;
        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Discriminator values of Payment are the unqualified class names 'CardPayment' and 'BankTransfer'. The input maps Payment with a discriminator column but maps neither subclass, so the source as written does not define these values; the class-name values are the only ones that fit NVARCHAR(16) and match the intent.",
    "PaymentLimits.ReviewThreshold is referenced by the source but not defined in the input. Its value is unknown; the translation uses a private nested PaymentLimits class with ReviewThreshold = 100.00m as a placeholder. It must be set to the value of the source's PaymentLimits.ReviewThreshold, or the FindPaymentsForReview comparison will differ.",
    "The Shop.hbm.xml mapping is translated into the entity classes (names, types, nullability) and into the SQL text (table, schema, columns, discriminator). No configuration or mapping file is produced, as the rules require.",
    "Payment is kept as an abstract base class with CardPayment and BankTransfer deriving from it. Dapper maps inherited public properties, so CardPayment and BankTransfer rows are filled with PaymentId, OrderId and Amount.",
    "FindCardPayments filters on PaymentType = N'CardPayment' (the NHibernate subclass discriminator filter) and Amount >= @minAmount, and selects CardLast4 from the same row.",
    "FindPaymentsForReview and FindPaymentsOfOrder are polymorphic over Payment. They read all rows of Payments with no discriminator filter, and return the row class PaymentRow, which carries PaymentId, OrderId and Amount only.",
    "The HQL week(o.PlacedAt) is assumed to translate to DATEPART(WEEK, ...) in NHibernate's SQL Server dialect. Under the stated session settings (DATEFIRST 7) DATEPART(WEEK) therefore gives the same value.",
    "The HQL count(...) returns a 64-bit integer in NHibernate, so OpenOrders uses COUNT_BIG, which yields bigint and reads as long in the dynamic row. CustomerId stays int.",
    "The HQL literal false is translated to the BIT literal 0.",
    "FindOrdersOfCustomer keeps the source ORDER BY o.PlacedAt with no tie-breaker. Rows with the same PlacedAt have no defined order in the source either, so the order of such ties may differ.",
    "Non-null string properties are initialized to string.Empty to avoid nullable warnings; nullable columns CardLast4 and Iban are string?.",
    "The SQL is written as C# raw string literals, with the {{schema}} placeholder written in every table reference. The table name is written bracketed and qualified.",
    "Query methods take the open IDbConnection and do not set a command timeout, open a connection or start a transaction; these are left to the caller.",
    "The ShopCustomer entity is translated although no query uses it, because every input class is translated."
  ]
}
```
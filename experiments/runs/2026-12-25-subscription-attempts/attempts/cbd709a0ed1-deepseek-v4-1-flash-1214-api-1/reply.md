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

public class Payment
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
            SELECT
                p.PaymentId,
                p.OrderId,
                p.Amount,
                p.CardLast4
            FROM [{{schema}}].[Payments] AS p
            WHERE p.Amount >= @minAmount
              AND p.PaymentType = 'CardPayment'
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
    public static List<Payment> FindPaymentsForReview(IDbConnection connection)
    {
        const string sql = """
            SELECT
                p.PaymentId,
                p.OrderId,
                p.Amount
            FROM [{{schema}}].[Payments] AS p
            WHERE p.Amount >= @limit
            """;

        return connection.Query<Payment>(sql, new { limit = 1000m }).ToList();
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
            SELECT
                p.PaymentId,
                p.OrderId,
                p.Amount
            FROM [{{schema}}].[Payments] AS p
            WHERE p.OrderId = @orderId
            """;

        return connection.Query<Payment>(sql, new { orderId }).ToList();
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
            SELECT
                o.OrderId,
                o.CustomerId,
                o.PlacedAt,
                o.IsCancelled
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE DATEPART(WEEK, o.PlacedAt) = @week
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
            SELECT
                o.OrderId,
                o.CustomerId,
                o.PlacedAt,
                o.IsCancelled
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
using System.Data;
using Dapper;

namespace Shop;

public static class FindOpenOrderCountsQuery
{
    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
    {
        const string sql = """
            SELECT
                o.CustomerId AS CustomerId,
                CAST(COUNT(o.OrderId) AS bigint) AS OpenOrders
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE o.IsCancelled = 0
            GROUP BY o.CustomerId
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "OpenAI ChatGPT (exact model version not exposed in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "PaymentLimits.ReviewThreshold is not defined in the supplied input; it was assumed to be 1000m.",
    "The discriminator mapping for Payment was assumed to use NHibernate's default unqualified class names, so CardPayment rows have PaymentType = 'CardPayment' and BankTransfer rows would have PaymentType = 'BankTransfer'.",
    "Payment was made concrete so Dapper can materialize rows for queries returning the members of Payment; its name and properties are unchanged and CardPayment and BankTransfer still inherit from it.",
    "NHibernate's HQL week() function was translated as SQL Server DATEPART(WEEK, ...), and the HQL count projection was cast to bigint to preserve its Int64 result."
  ]
}
```
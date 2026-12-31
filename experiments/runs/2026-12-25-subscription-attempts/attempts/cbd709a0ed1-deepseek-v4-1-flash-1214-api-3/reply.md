FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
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
            SELECT p.PaymentId, p.OrderId, p.Amount, p.CardLast4
            FROM [{{schema}}].[Payments] AS p
            WHERE p.PaymentType = N'CardPayment'
              AND p.Amount >= @minAmount;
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
    private const decimal ReviewThreshold = 1000m;

    public static List<Payment> FindPaymentsForReview(IDbConnection connection)
    {
        const string sql = """
            SELECT PaymentId, OrderId, Amount
            FROM [{{schema}}].[Payments]
            WHERE Amount >= @limit;
            """;

        return connection.Query<Payment>(sql, new { limit = ReviewThreshold }).ToList();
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
            SELECT PaymentId, OrderId, Amount
            FROM [{{schema}}].[Payments]
            WHERE OrderId = @orderId;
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
            SELECT OrderId, CustomerId, PlacedAt, IsCancelled
            FROM [{{schema}}].[ShopOrders]
            WHERE DATEPART(week, PlacedAt) = @week;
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
            SELECT OrderId, CustomerId, PlacedAt, IsCancelled
            FROM [{{schema}}].[ShopOrders]
            WHERE CustomerId = @customerId
            ORDER BY PlacedAt;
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
            SELECT CustomerId, COUNT_BIG(OrderId) AS OpenOrders
            FROM [{{schema}}].[ShopOrders]
            WHERE IsCancelled = 0
            GROUP BY CustomerId;
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The source of PaymentLimits.ReviewThreshold was not included in the input, so FindPaymentsForReview assumes a threshold of 1000m.",
    "The hbm.xml file declares the abstract Payment discriminator mapping but no subclass mappings; the subclass discriminator values are assumed to be the unqualified class names 'CardPayment' and 'BankTransfer'.",
    "Payment is made concrete so Dapper can materialize rows returned by the base Payment queries; the inherited CardPayment and BankTransfer entities retain their subtype-specific properties.",
    "The NHibernate HQL week() function is translated using SQL Server DATEPART(week, ...), relying on the supplied DATEFIRST 7 session default.",
    "NHibernate HQL count() is assumed to produce a 64-bit integer, so COUNT_BIG is used to return OpenOrders as Int64 through Dapper."
  ]
}
```
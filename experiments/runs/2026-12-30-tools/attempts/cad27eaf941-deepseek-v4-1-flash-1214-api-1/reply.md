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

FILE: FindCardPaymentsQuery.cs | CSharpQuery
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
        const string sql = """
            SELECT p.PaymentId, p.OrderId, p.Amount, p.CardLast4
            FROM [{{schema}}].[Payments] p
            WHERE p.PaymentType = (
                SELECT TOP 1 PaymentType
                FROM [{{schema}}].[Payments]
                WHERE CardLast4 IS NOT NULL
                GROUP BY PaymentType
                ORDER BY COUNT(*) DESC
            )
              AND p.Amount >= @minAmount
            """;

        return connection.Query<CardPayment>(sql, new { minAmount }).ToList();
    }
}
```

FILE: FindPaymentsForReviewQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
    private const decimal ReviewThreshold = 1000m;

    public static List<Payment> FindPaymentsForReview(IDbConnection connection)
    {
        const string sql = """
            SELECT p.PaymentId, p.OrderId, p.Amount
            FROM [{{schema}}].[Payments] p
            WHERE p.PaymentType IN (
                SELECT PaymentType
                FROM [{{schema}}].[Payments]
                WHERE CardLast4 IS NOT NULL
                UNION
                SELECT PaymentType
                FROM [{{schema}}].[Payments]
                WHERE Iban IS NOT NULL
            )
              AND p.Amount >= @limit
            ORDER BY p.PaymentId
            """;

        return connection.Query<Payment>(sql, new { limit = ReviewThreshold }).ToList();
    }
}
```

FILE: FindPaymentsOfOrderQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindPaymentsOfOrderQuery
{
    public static List<Payment> FindPaymentsOfOrder(IDbConnection connection, int orderId)
    {
        const string sql = """
            SELECT p.PaymentId, p.OrderId, p.Amount
            FROM [{{schema}}].[Payments] p
            WHERE p.OrderId = @orderId
            """;

        return connection.Query<Payment>(sql, new { orderId }).ToList();
    }
}
```

FILE: FindOrdersInWeekQuery.cs | CSharpQuery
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
        const string sql = """
            SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM [{{schema}}].[ShopOrders] o
            WHERE DATEPART(wk, o.PlacedAt) = @week
            ORDER BY o.OrderId
            """;

        return connection.Query<ShopOrder>(sql, new { week }).ToList();
    }
}
```

FILE: FindOrdersOfCustomerQuery.cs | CSharpQuery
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
        const string sql = """
            SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM [{{schema}}].[ShopOrders] o
            WHERE o.CustomerId = @customerId
            ORDER BY o.PlacedAt
            """;

        return connection.Query<ShopOrder>(sql, new { customerId }).ToList();
    }
}
```

FILE: FindOpenOrderCountsQuery.cs | CSharpQuery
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
        const string sql = """
            SELECT o.CustomerId AS CustomerId, COUNT(o.OrderId) AS OpenOrders
            FROM [{{schema}}].[ShopOrders] o
            WHERE o.IsCancelled = 0
            GROUP BY o.CustomerId
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "unknown (AI assistant accessed via API)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "PaymentLimits.ReviewThreshold was not defined in the input; I assumed 1000m.",
    "The NHibernate discriminator values were not specified in the mapping; I inferred the card payment discriminator from rows having a non-null CardLast4, and limited the Payment query to payment types that appear with CardLast4 or Iban values.",
    "Payment was made concrete so Dapper can materialize the base Payment members for queries returning Payment; CardPayment and BankTransfer still inherit it.",
    "NHibernate's HQL week() was translated as T-SQL DATEPART(wk, ...), which uses the session's DATEFIRST 7 setting.",
    "ORDER BY clauses were added only where they preserve or stabilize the source query's ordering."
  ]
}
```
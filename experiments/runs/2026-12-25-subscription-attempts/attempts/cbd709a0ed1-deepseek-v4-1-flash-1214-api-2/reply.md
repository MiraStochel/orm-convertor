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

public static partial class PaymentRepository
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        const string sql = """
            SELECT PaymentId, OrderId, Amount, CardLast4
            FROM [{{schema}}].[Payments]
            WHERE PaymentType = N'CardPayment'
              AND Amount >= @minAmount;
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

public static partial class PaymentRepository
{
    public static List<Payment> FindPaymentsForReview(IDbConnection connection)
    {
        const decimal limit = 1000m;
        const string sql = """
            SELECT PaymentId, OrderId, Amount
            FROM [{{schema}}].[Payments]
            WHERE Amount >= @limit;
            """;

        return connection.Query<Payment>(sql, new { limit }).ToList();
    }
}
```

FILE: FindPaymentsOfOrder.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static partial class PaymentRepository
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

public static partial class OrderRepository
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

public static partial class OrderRepository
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

public static partial class OrderRepository
{
    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
    {
        const string sql = """
            SELECT CustomerId, COUNT_BIG(OrderId) AS OpenOrders
            FROM [{{schema}}].[ShopOrders]
            WHERE IsCancelled = 0
            GROUP BY CustomerId;
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "OpenAI ChatGPT (exact model version not disclosed by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input does not define PaymentLimits.ReviewThreshold; I assumed it is 1000m for FindPaymentsForReview.",
    "The omitted subclass mappings are taken to use NHibernate's default unqualified discriminator values, so card payments have PaymentType = N'CardPayment' and bank transfers have PaymentType = N'BankTransfer'.",
    "Payment was made concrete because Dapper must materialize rows for FindPaymentsForReview and FindPaymentsOfOrder; CardPayment and BankTransfer still inherit its members.",
    "NHibernate's week() function was translated to SQL Server DATEPART(week, PlacedAt), matching the supplied DATEFIRST 7 environment.",
    "NHibernate's count projection is represented as Int64, so COUNT_BIG was used for OpenOrders.",
    "CardLast4 and Iban were declared nullable strings because their database columns allow NULL, while Name was left non-nullable and initialized to avoid a nullable-reference warning."
  ]
}
```
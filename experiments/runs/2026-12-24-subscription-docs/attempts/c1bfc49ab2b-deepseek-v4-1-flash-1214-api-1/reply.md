FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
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

public static partial class PaymentRepository
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        var sql = @"
SELECT p.PaymentId, p.OrderId, p.Amount, p.CardLast4
FROM [{{schema}}].[Payments] AS p
WHERE p.PaymentType = N'CardPayment'
  AND p.Amount >= @minAmount";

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
        var sql = @"
SELECT p.PaymentId, p.OrderId, p.Amount
FROM [{{schema}}].[Payments] AS p
WHERE p.Amount >= @limit";

        return connection.Query<Payment>(sql, new { limit = 100m }).ToList();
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
        var sql = @"
SELECT p.PaymentId, p.OrderId, p.Amount
FROM [{{schema}}].[Payments] AS p
WHERE p.OrderId = @orderId";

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
        var sql = @"
SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
FROM [{{schema}}].[ShopOrders] AS o
WHERE DATEPART(week, o.PlacedAt) = @week";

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
        var sql = @"
SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
FROM [{{schema}}].[ShopOrders] AS o
WHERE o.CustomerId = @customerId
ORDER BY o.PlacedAt";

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
        var sql = @"
SELECT o.CustomerId,
       CAST(COUNT(o.OrderId) AS bigint) AS OpenOrders
FROM [{{schema}}].[ShopOrders] AS o
WHERE o.IsCancelled = 0
GROUP BY o.CustomerId";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "OpenAI ChatGPT (exact version not disclosed in the conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "PaymentLimits.ReviewThreshold was not defined in the supplied input; it was assumed to be 100m.",
    "The PaymentType discriminator values are the unqualified subclass names, so card payments have PaymentType = 'CardPayment'.",
    "Payment was made concrete so Dapper can materialize rows carrying its members; CardPayment and BankTransfer retain their inheritance from Payment.",
    "NHibernate HQL count returns Int64, so COUNT(o.OrderId) is cast to bigint to preserve the projected value type.",
    "NHibernate's HQL week function maps to SQL Server DATEPART(week, ...), using the session's DATEFIRST setting."
  ]
}
```
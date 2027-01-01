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
using Dapper;
using System.Data;

namespace Shop;

public static class FindCardPaymentsQuery
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        const string sql = """
            SELECT [PaymentId], [OrderId], [Amount], [CardLast4]
            FROM [{{schema}}].[Payments]
            WHERE [PaymentType] = 'Shop.CardPayment'
              AND [Amount] >= @minAmount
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
    // PaymentLimits is referenced by the source but is not part of the input.
    // The value below is a placeholder and must be set to PaymentLimits.ReviewThreshold of the application.
    private static class PaymentLimits
    {
        public const decimal ReviewThreshold = 0m;
    }

    public static List<Payment> FindPaymentsForReview(IDbConnection connection)
    {
        const string sql = """
            SELECT [PaymentId], [OrderId], [Amount]
            FROM [{{schema}}].[Payments]
            WHERE [Amount] >= @limit
            """;

        return connection.Query<Payment>(sql, new { limit = PaymentLimits.ReviewThreshold }).ToList();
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
    public static List<Payment> FindPaymentsOfOrder(IDbConnection connection, int orderId)
    {
        const string sql = """
            SELECT [PaymentId], [OrderId], [Amount]
            FROM [{{schema}}].[Payments]
            WHERE [OrderId] = @orderId
            """;

        return connection.Query<Payment>(sql, new { orderId }).ToList();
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
            SELECT [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
            FROM [{{schema}}].[ShopOrders]
            WHERE DATEPART(week, [PlacedAt]) = @week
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
            SELECT [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
            FROM [{{schema}}].[ShopOrders]
            WHERE [CustomerId] = @customerId
            ORDER BY [PlacedAt], [OrderId]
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
            SELECT [CustomerId], COUNT_BIG([OrderId]) AS [OpenOrders]
            FROM [{{schema}}].[ShopOrders]
            WHERE [IsCancelled] = 0
            GROUP BY [CustomerId]
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, Anthropic large language model (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Payment is translated as a concrete class (not abstract) so that Dapper can instantiate it; CardPayment and BankTransfer derive from it, so they carry the Payment members too. FindPaymentsOfOrder and FindPaymentsForReview return the Payment class as their row class.",
    "Shop.hbm.xml has no separate translation file: its mapping (table, schema, key, columns, types, nullability) is carried by the entity classes and the SQL texts.",
    "The hbm file declares no subclass elements for CardPayment and BankTransfer. I assumed NHibernate's default discriminator values, the full entity names 'Shop.CardPayment' and 'Shop.BankTransfer'. FindCardPayments filters on 'Shop.CardPayment' (16 characters, exactly the NVARCHAR(16) width). 'Shop.BankTransfer' is 17 characters and cannot be stored in PaymentType NVARCHAR(16); no query filters on it. If the stored discriminator values differ, the FindCardPayments filter must change.",
    "FindCardPayments returns CardPayment rows (PaymentId, OrderId, Amount, CardLast4) of the Payments rows whose PaymentType is 'Shop.CardPayment' and whose Amount is at least minAmount.",
    "FindPaymentsOfOrder and FindPaymentsForReview query all Payments rows, as the polymorphic 'from Payment' does, and select only the Payment members.",
    "PaymentLimits.ReviewThreshold is referenced by the source but is not part of the input. The translation declares a nested placeholder PaymentLimits.ReviewThreshold = 0m (decimal). It must be replaced with the real value of the application, or the comparison of FindPaymentsForReview will not match the source.",
    "The HQL function week(PlacedAt) is translated to DATEPART(week, PlacedAt). Its result depends on DATEFIRST, which the environment fixes at 7 (Sunday). I did not verify NHibernate's exact SQL Server translation of week; if it is DATEPART(iso_week, ...), FindOrdersInWeek would differ near year boundaries.",
    "FindOrdersOfCustomer orders by PlacedAt and then OrderId. The OrderId tie-breaker is added so that rows with equal PlacedAt have a deterministic order; the source has only ORDER BY PlacedAt.",
    "FindOpenOrderCounts uses COUNT_BIG so that OpenOrders is a 64-bit integer, as NHibernate's count returns. The IsCancelled = false predicate is written as IsCancelled = 0 (BIT).",
    "Query methods take no command timeout, transaction or connection setup: the caller supplies the open connection and its 120-second timeout.",
    "Query classes are named <Method>Query (for example FindCardPaymentsQuery), because a class cannot share its name with the method it holds. Query files are named after their method.",
    "Payment entity and row properties are non-nullable value types or strings as in the database; CardLast4 and Iban are nullable string properties, Name is a non-nullable string initialised to an empty string.",
    "Each file uses only the usings it needs beyond the implicit System, System.Collections.Generic and System.Linq: Dapper and System.Data in the query files; the entity files need none.",
    "The ISession constructor parameter of the repositories has no Dapper counterpart and is replaced by the IDbConnection parameter of each query method."
  ]
}
```
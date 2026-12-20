FILE: Shop.cs | CSharpEntity
```csharp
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

public abstract class Payment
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

public class PaymentRow : Payment
{
}
```

FILE: FindCardPayments.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[CardLast4]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[PaymentType] = N'Shop.CardPayment'
          AND p.[Amount] >= @minAmount
        """;

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        var parameters = new DynamicParameters();
        parameters.Add("minAmount", minAmount, DbType.Decimal, precision: 18, scale: 2);
        return connection.Query<CardPayment>(Sql, parameters).AsList();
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
    // PaymentLimits.ReviewThreshold is not part of the input; replace this value with the real one.
    private const decimal ReviewThreshold = 1000.00m;

    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[Amount] >= @limit
        """;

    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
    {
        var parameters = new DynamicParameters();
        parameters.Add("limit", ReviewThreshold, DbType.Decimal, precision: 18, scale: 2);
        return connection.Query<PaymentRow>(Sql, parameters).AsList();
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
    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[OrderId] = @orderId
        """;

    public static List<PaymentRow> FindPaymentsOfOrder(IDbConnection connection, int orderId)
    {
        return connection.Query<PaymentRow>(Sql, new { orderId }).AsList();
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
    private const string Sql = """
        SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE DATEPART(WEEK, o.[PlacedAt]) = @week
        """;

    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
    {
        return connection.Query<ShopOrder>(Sql, new { week }).AsList();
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
    private const string Sql = """
        SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[CustomerId] = @customerId
        ORDER BY o.[PlacedAt], o.[OrderId]
        """;

    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        return connection.Query<ShopOrder>(Sql, new { customerId }).AsList();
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
    private const string Sql = """
        SELECT o.[CustomerId] AS [CustomerId], COUNT_BIG(o.[OrderId]) AS [OpenOrders]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[IsCancelled] = 0
        GROUP BY o.[CustomerId]
        """;

    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
    {
        return connection.Query(Sql).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system context entry with the user's account email address (userEmail). It was ignored and is deliberately not reproduced here because it is private.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, date) and agent instructions. These were ignored for the translation."
  ],
  "assumptions": [
    "As written, the source cannot return payment rows. CardPayment and BankTransfer are not mapped as subclasses, so 'from CardPayment' fails with 'CardPayment is not mapped'. Payment is an abstract root with no mapped subclass, so loading any Payment row fails (WrongClassException or abstract-class instantiation). I translated the evident intent instead: a single-table hierarchy with the subclasses mapped by their default discriminator values.",
    "FindCardPayments filters on PaymentType = N'Shop.CardPayment'. This is NHibernate's default discriminator value (the full class name) for a <subclass> without discriminator-value, and it fits exactly in NVARCHAR(16). If the real data uses other discriminator values, change this literal.",
    "BankTransfer is kept as an entity but no query uses it. Its default discriminator value 'Shop.BankTransfer' (17 characters) would not fit in NVARCHAR(16), so its real mapping must use an explicit value.",
    "FindPaymentsForReview and FindPaymentsOfOrder query the root of the hierarchy. NHibernate adds no discriminator filter there, so all matching rows are returned. They are materialized into PaymentRow, a concrete subclass of the abstract Payment carrying PaymentId, OrderId and Amount, because Dapper cannot instantiate an abstract class.",
    "PaymentLimits.ReviewThreshold is not defined in the input. I assumed it is a decimal with the value 1000.00, held in a private constant in FindPaymentsForReviewQuery that must be set to the real value.",
    "Decimal parameters (minAmount, limit) are sent as decimal(18,2). This mirrors NHibernate, which takes the expected parameter type from the Amount property mapping (precision 18, scale 2).",
    "HQL week() is not registered in NHibernate's SQL Server dialects, so it would be passed through as week(...), which SQL Server rejects. I translated it as DATEPART(WEEK, PlacedAt), which is what NHibernate's extract(week from ...) emits. Its result depends on the session's DATEFIRST setting (Sunday-based under us_english). Use ISO_WEEK if ISO week numbers were intended.",
    "FindOrdersOfCustomer orders by PlacedAt as in the source and adds OrderId as a tie-breaker. The source leaves the order of ties undefined, so this keeps the order deterministic.",
    "FindOpenOrderCounts uses COUNT_BIG, so OpenOrders is a 64-bit integer, like NHibernate's HQL count (Int64). The HQL literal false is translated to 0. The order of the groups is unspecified, as in the source.",
    "Nullable columns CardLast4 and Iban are string?. ShopCustomer.Name is a non-nullable string initialized to string.Empty. CHAR(4) values keep their padding, as NHibernate returns them.",
    "The virtual modifiers (needed only for NHibernate proxies) are removed. Each query class is named <Method>Query, because a member may not share its enclosing type's name (CS0542). The method names stay as in the source.",
    "ShopCustomer is translated as an entity even though no query reads it."
  ]
}
```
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
using System.Data;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    private const string Sql =
        "SELECT PaymentId, OrderId, Amount, CardLast4 " +
        "FROM [{{schema}}].[Payments] " +
        "WHERE PaymentType = 'CardPayment' AND Amount >= @minAmount";

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
        => connection.Query<CardPayment>(Sql, new { minAmount }).ToList();
}
```

FILE: FindPaymentsForReview.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
    // PaymentLimits.ReviewThreshold is not defined in the input; this placeholder value must be replaced by the real threshold.
    private const decimal ReviewThreshold = 100.00m;

    private const string Sql =
        "SELECT PaymentId, OrderId, Amount " +
        "FROM [{{schema}}].[Payments] " +
        "WHERE PaymentType IN ('CardPayment', 'BankTransfer') AND Amount >= @limit";

    public static List<Payment> FindPaymentsForReview(IDbConnection connection)
        => connection.Query<Payment>(Sql, new { limit = ReviewThreshold }).ToList();
}
```

FILE: FindPaymentsOfOrder.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsOfOrderQuery
{
    private const string Sql =
        "SELECT PaymentId, OrderId, Amount " +
        "FROM [{{schema}}].[Payments] " +
        "WHERE OrderId = @orderId AND PaymentType IN ('CardPayment', 'BankTransfer')";

    public static List<Payment> FindPaymentsOfOrder(IDbConnection connection, int orderId)
        => connection.Query<Payment>(Sql, new { orderId }).ToList();
}
```

FILE: FindOrdersInWeek.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersInWeekQuery
{
    private const string Sql =
        "SELECT OrderId, CustomerId, PlacedAt, IsCancelled " +
        "FROM [{{schema}}].[ShopOrders] " +
        "WHERE DATEPART(week, PlacedAt) = @week";

    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
        => connection.Query<ShopOrder>(Sql, new { week }).ToList();
}
```

FILE: FindOrdersOfCustomer.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersOfCustomerQuery
{
    private const string Sql =
        "SELECT OrderId, CustomerId, PlacedAt, IsCancelled " +
        "FROM [{{schema}}].[ShopOrders] " +
        "WHERE CustomerId = @customerId " +
        "ORDER BY PlacedAt";

    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
        => connection.Query<ShopOrder>(Sql, new { customerId }).ToList();
}
```

FILE: FindOpenOrderCounts.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOpenOrderCountsQuery
{
    private const string Sql =
        "SELECT CustomerId, COUNT(OrderId) AS OpenOrders " +
        "FROM [{{schema}}].[ShopOrders] " +
        "WHERE IsCancelled = 0 " +
        "GROUP BY CustomerId";

    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
        => connection.Query(Sql).ToList();
}
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact version not stated)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The hbm file has no subclass mappings and no discriminator values. The discriminator values for the subclasses are assumed to be 'CardPayment' and 'BankTransfer', the names of the subclasses.",
    "Payment is no longer abstract, because Dapper must instantiate the type it maps rows to. CardPayment and BankTransfer derive from it and add CardLast4 and Iban.",
    "FindPaymentsForReview and FindPaymentsOfOrder return List<Payment>. Payment carries the members of Payment (PaymentId, OrderId, Amount), so no separate row class is needed.",
    "The polymorphic queries 'from Payment' are translated with PaymentType IN ('CardPayment', 'BankTransfer'), so only rows of the mapped subclasses are returned.",
    "PaymentLimits.ReviewThreshold is not defined in the input. It is translated to a private constant ReviewThreshold in FindPaymentsForReviewQuery with the placeholder value 100.00. The real value must be set before the rows can be compared.",
    "HQL week(o.PlacedAt) is translated to DATEPART(week, PlacedAt). This is the non-ISO week, which depends on the DATEFIRST setting of the session; both sides are assumed to run with the same setting.",
    "HQL 'o.IsCancelled = false' is translated to IsCancelled = 0, since BIT stores false as 0.",
    "The ORDER BY of FindOrdersOfCustomer is kept as ORDER BY PlacedAt, as in the source, with no tie-breaker. The order of rows with equal PlacedAt is left to the database.",
    "The queries without ORDER BY (FindCardPayments, FindPaymentsForReview, FindPaymentsOfOrder, FindOrdersInWeek, FindOpenOrderCounts) return rows in no guaranteed order, as in the source. The comparison is assumed to be order-insensitive for them.",
    "The 'virtual' modifiers of the entity properties are dropped, since Dapper and the plain entity shape do not need them. Name is initialized to string.Empty for nullable reference types. CardLast4 and Iban are nullable columns and are typed string?.",
    "CHAR(4) CardLast4 is returned by SQL Server padded to four characters, as NHibernate would return it, and is not trimmed.",
    "The repository files (PaymentRepository.cs, OrderRepository.cs) are represented by one query file per query, and the mapping file Shop.hbm.xml by the entity classes and the table names in the SQL. No repository class, configuration or connection string is produced, as the form requires.",
    "The schema placeholder {{schema}} is written in every SQL text as [{{schema}}].[Table].",
    "Dapper maps columns to properties by case-insensitive name, and anonymous parameter objects use the names of the source parameters."
  ]
}
```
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
    private const string Sql = @"
SELECT p.PaymentId, p.OrderId, p.Amount, p.CardLast4
FROM [{{schema}}].[Payments] AS p
WHERE p.PaymentType = N'CardPayment'
  AND p.Amount >= @minAmount";

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
        => connection.Query<CardPayment>(Sql, new { minAmount }).ToList();
}
```

FILE: FindPaymentsForReview.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
    // PaymentLimits.ReviewThreshold is referenced by the source but is not part of the input.
    // The value must be set to the source's value before the results are compared.
    private const decimal ReviewThreshold = 0m;

    private const string Sql = @"
SELECT p.PaymentId, p.OrderId, p.Amount
FROM [{{schema}}].[Payments] AS p
WHERE p.Amount >= @limit";

    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
        => connection.Query<PaymentRow>(Sql, new { limit = ReviewThreshold }).ToList();
}
```

FILE: FindPaymentsOfOrder.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindPaymentsOfOrderQuery
{
    private const string Sql = @"
SELECT p.PaymentId, p.OrderId, p.Amount
FROM [{{schema}}].[Payments] AS p
WHERE p.OrderId = @orderId";

    public static List<PaymentRow> FindPaymentsOfOrder(IDbConnection connection, int orderId)
        => connection.Query<PaymentRow>(Sql, new { orderId }).ToList();
}
```

FILE: FindOrdersInWeek.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrdersInWeekQuery
{
    private const string Sql = @"
SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
FROM [{{schema}}].[ShopOrders] AS o
WHERE DATEPART(week, o.PlacedAt) = @week";

    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
        => connection.Query<ShopOrder>(Sql, new { week }).ToList();
}
```

FILE: FindOrdersOfCustomer.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrdersOfCustomerQuery
{
    private const string Sql = @"
SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
FROM [{{schema}}].[ShopOrders] AS o
WHERE o.CustomerId = @customerId
ORDER BY o.PlacedAt, o.OrderId";

    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
        => connection.Query<ShopOrder>(Sql, new { customerId }).ToList();
}
```

FILE: FindOpenOrderCounts.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOpenOrderCountsQuery
{
    private const string Sql = @"
SELECT o.CustomerId, COUNT(o.OrderId) AS OpenOrders
FROM [{{schema}}].[ShopOrders] AS o
WHERE o.IsCancelled = 0
GROUP BY o.CustomerId
ORDER BY o.CustomerId";

    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
        => connection.Query<dynamic>(Sql).ToList();
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "PaymentLimits.ReviewThreshold is referenced by the source but its definition is not in the input. FindPaymentsForReviewQuery holds a private constant ReviewThreshold set to 0m as a placeholder. It must be set to the source's value before the rows are compared; with 0m the query returns every payment with a non-negative amount.",
    "The hbm file maps only Payment; the subclasses CardPayment and BankTransfer have no subclass mappings in the input. The translation assumes they are single-table subclasses of Payments with discriminator values 'CardPayment' and 'BankTransfer' (the default class-name values; the short names fit NVARCHAR(16)), with CardLast4 and Iban mapped to their columns.",
    "The polymorphic queries FindPaymentsForReview and FindPaymentsOfOrder return every row of Payments matching their condition, assuming every PaymentType value is 'CardPayment' or 'BankTransfer'. No ORDER BY is added to them, as the source has none.",
    "FindCardPayments filters on PaymentType = N'CardPayment' in addition to Amount >= @minAmount and returns CardPayment entities with PaymentId, OrderId, Amount and CardLast4.",
    "The HQL function week(o.PlacedAt) is translated as DATEPART(week, ...), which depends on DATEFIRST. It is assumed that the NHibernate SQL Server dialect maps week to datepart(week, ...) and not to ISO week. If the dialect uses ISO week, the SQL must use DATEPART(ISO_WEEK, ...) instead.",
    "The HQL literal false in o.IsCancelled = false is translated as 0 for the BIT column.",
    "FindOrdersOfCustomer orders by PlacedAt and then by OrderId. The OrderId tie-breaker is added so that rows with equal PlacedAt have a deterministic order; the source does not define one.",
    "FindOpenOrderCounts adds ORDER BY CustomerId for determinism. The source has no ordering. COUNT yields int, so OpenOrders is an int in the dynamic rows.",
    "FindPaymentsOfOrder and FindPaymentsForReview return PaymentRow, a row class carrying the members of Payment (PaymentId, OrderId, Amount), because the Payment class is abstract and Dapper cannot instantiate it. The PaymentType column is not selected.",
    "The entity classes keep the names and properties of the input, without the 'virtual' modifiers, which Dapper does not need. Properties of non-nullable string columns are initialized to string.Empty to avoid nullable warnings; CardLast4 and Iban, which are nullable columns, are string?.",
    "Table attributes from System.ComponentModel.DataAnnotations.Schema carry the schema placeholder. Dapper does not read them.",
    "Each query method is in a public static class named <Method>Query, in one file named <Method>.cs. Parameters are passed as anonymous objects with the source parameter names. Decimal and int parameters keep their source types.",
    "CHAR(4) values for CardLast4 are returned padded, as NHibernate would return them, and no trimming is applied."
  ]
}
```
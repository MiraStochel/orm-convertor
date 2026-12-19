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
        const string sql =
            "SELECT PaymentId, OrderId, Amount, CardLast4 FROM [{{schema}}].[Payments] " +
            "WHERE PaymentType = 'CardPayment' AND Amount >= @minAmount";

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
    // PaymentLimits.ReviewThreshold is not part of the input. This placeholder value
    // must be replaced with the value of the source constant before comparing results.
    private const decimal ReviewThreshold = 100.00m;

    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
    {
        const string sql =
            "SELECT PaymentId, OrderId, Amount FROM [{{schema}}].[Payments] " +
            "WHERE PaymentType IN ('CardPayment', 'BankTransfer') AND Amount >= @limit";

        return connection.Query<PaymentRow>(sql, new { limit = ReviewThreshold }).ToList();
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
        const string sql =
            "SELECT PaymentId, OrderId, Amount FROM [{{schema}}].[Payments] " +
            "WHERE PaymentType IN ('CardPayment', 'BankTransfer') AND OrderId = @orderId";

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
        const string sql =
            "SELECT OrderId, CustomerId, PlacedAt, IsCancelled FROM [{{schema}}].[ShopOrders] " +
            "WHERE DATEPART(ISO_WEEK, PlacedAt) = @week";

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
        const string sql =
            "SELECT OrderId, CustomerId, PlacedAt, IsCancelled FROM [{{schema}}].[ShopOrders] " +
            "WHERE CustomerId = @customerId ORDER BY PlacedAt, OrderId";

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
        const string sql =
            "SELECT CustomerId, CAST(COUNT(OrderId) AS BIGINT) AS OpenOrders " +
            "FROM [{{schema}}].[ShopOrders] " +
            "WHERE IsCancelled = 0 " +
            "GROUP BY CustomerId";

        return connection.Query<dynamic>(sql).ToList();
    }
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
    "PaymentLimits.ReviewThreshold is not in the input. FindPaymentsForReview uses a placeholder private constant 100.00m inside its query class; it must be replaced with the value of the source constant before comparing rows.",
    "The hbm file maps no subclass elements for CardPayment and BankTransfer. The translation takes the discriminator values as the NHibernate default class names 'CardPayment' and 'BankTransfer'.",
    "Payment is abstract in the mapping, so the root discriminator value 'Payment' is excluded. Polymorphic queries on Payment filter with PaymentType IN ('CardPayment', 'BankTransfer').",
    "HQL week(PlacedAt) is assumed to translate to DATEPART(ISO_WEEK, ...). This was not verified against the NHibernate SQL Server dialect. DATEPART(week, ...) would depend on the DATEFIRST setting and could differ at year boundaries.",
    "HQL count() is assumed to return a 64-bit integer in NHibernate, so the SQL casts COUNT to BIGINT to match the source value type. If the source returns 32-bit integers, remove the cast.",
    "FindOrdersOfCustomer adds OrderId as a secondary ORDER BY key. The source orders only by PlacedAt, so the order of ties is undefined there.",
    "FindCardPayments, FindPaymentsForReview, FindPaymentsOfOrder and FindOrdersInWeek have no ORDER BY, matching the source, which has none.",
    "FindPaymentsForReview and FindPaymentsOfOrder return PaymentRow, which carries the members of Payment: PaymentId, OrderId and Amount.",
    "The virtual modifiers are dropped. Payment is kept as an abstract class. CardLast4 and Iban are typed string? because their columns are nullable. Name is initialized to string.Empty for nullable reference types.",
    "Table attributes with Schema = \"{{schema}}\" are added to ShopCustomer, ShopOrder and Payment. They come from System.ComponentModel.DataAnnotations.Schema, which is part of the shared framework. Dapper does not use them.",
    "Each query class name is the query name with a Query suffix, for example FindCardPaymentsQuery. Each method takes the connection first and then its parameters under their source names.",
    "Parameters are passed as anonymous objects with the same names as the SQL parameters. The connection is not opened or disposed by the translated methods."
  ]
}
```
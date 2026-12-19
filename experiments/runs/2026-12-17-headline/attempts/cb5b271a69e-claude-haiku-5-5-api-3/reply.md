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
        const string sql = """
            SELECT PaymentId, OrderId, Amount, CardLast4
            FROM {{schema}}.Payments
            WHERE PaymentType = 'CardPayment' AND Amount >= @minAmount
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
    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
    {
        const string sql = """
            SELECT PaymentId, OrderId, Amount
            FROM {{schema}}.Payments
            WHERE Amount >= @limit
            """;
        return connection.Query<PaymentRow>(sql, new { limit = PaymentLimits.ReviewThreshold }).ToList();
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
        const string sql = """
            SELECT PaymentId, OrderId, Amount
            FROM {{schema}}.Payments
            WHERE OrderId = @orderId
            """;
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
        const string sql = """
            SELECT OrderId, CustomerId, PlacedAt, IsCancelled
            FROM {{schema}}.ShopOrders
            WHERE DATEPART(week, PlacedAt) = @week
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
            SELECT OrderId, CustomerId, PlacedAt, IsCancelled
            FROM {{schema}}.ShopOrders
            WHERE CustomerId = @customerId
            ORDER BY PlacedAt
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
            SELECT CustomerId, COUNT_BIG(OrderId) AS OpenOrders
            FROM {{schema}}.ShopOrders
            WHERE IsCancelled = 0
            GROUP BY CustomerId
            """;
        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated in this context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "{{schema}} is written as the schema of every table, in the SQL texts and nowhere else.",
    "The input maps only ShopCustomer, ShopOrder and the abstract Payment. CardPayment and BankTransfer have no subclass mapping, so the translation assumes single-table inheritance in table Payments: CardLast4 and Iban are columns of Payments, nullable (string? in the entities).",
    "Discriminator values are the short class names 'CardPayment' and 'BankTransfer'. The discriminator column is nvarchar(16); 'Shop.BankTransfer' (17 characters) would not fit, so the full entity name is not assumed.",
    "PaymentLimits.ReviewThreshold is used by FindPaymentsForReview as in the source. PaymentLimits is not part of the input, so the translation does not define it and does not invent its value. The caller must supply it as a decimal constant in namespace Shop; without it the assembly does not compile.",
    "FindPaymentsForReview and FindPaymentsOfOrder return PaymentRow (members PaymentId, OrderId, Amount of Payment) for all payment types, with no type filter, as the polymorphic HQL query does.",
    "FindCardPayments filters on PaymentType = 'CardPayment', which is the subclass polymorphic behaviour of 'from CardPayment'.",
    "The HQL week(o.PlacedAt) is taken to be SQL Server DATEPART(week, PlacedAt), as NHibernate's SQL Server dialect registers it; DATEFIRST is the same on both sides.",
    "HQL o.IsCancelled = false is translated to IsCancelled = 0 (bit).",
    "HQL count() returns Int64 in NHibernate, so COUNT_BIG is used and OpenOrders arrives as a 64-bit integer.",
    "FindOrdersOfCustomer orders by PlacedAt only, as the source does. Rows with equal PlacedAt have no defined relative order in either version, so no tie-breaker is added.",
    "Entity classes drop the 'virtual' modifier and keep Payment abstract; CardPayment and BankTransfer inherit from Payment, and Dapper maps the inherited properties.",
    "Entity string properties that map to NOT NULL columns are initialised to string.Empty for nullable reference types.",
    "Query classes are named <Method>Query (for example FindCardPaymentsQuery); their methods and parameters keep the source names.",
    "Dapper's ToList() is used to return lists; the anonymous parameter objects use the parameter names of the source methods.",
    "The implicit usings System, System.Collections.Generic and System.Linq are not repeated; only Dapper and System.Data are written as usings.",
    "Table names are written unbracketed as {{schema}}.TableName."
  ]
}
```
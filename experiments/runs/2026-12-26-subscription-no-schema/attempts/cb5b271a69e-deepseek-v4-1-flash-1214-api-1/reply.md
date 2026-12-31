FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; } = null!;
}

public class ShopOrder
{
    public virtual int OrderId { get; set; }
    public virtual int CustomerId { get; set; }
    public virtual DateTime PlacedAt { get; set; }
    public virtual bool IsCancelled { get; set; }
}

public abstract class Payment
{
    public virtual int PaymentId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual decimal Amount { get; set; }
}

public class CardPayment : Payment
{
    public virtual string CardLast4 { get; set; } = null!;
}

public class BankTransfer : Payment
{
    public virtual string Iban { get; set; } = null!;
}

public class PaymentRow
{
    public int PaymentId { get; set; }
    public int OrderId { get; set; }
    public decimal Amount { get; set; }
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
            SELECT PaymentId, OrderId, Amount
            FROM {{schema}}.Payments
            WHERE PaymentType IN ('CardPayment', 'Shop.CardPayment')
              AND Amount >= @minAmount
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
    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
    {
        const string sql = """
            SELECT PaymentId, OrderId, Amount
            FROM {{schema}}.Payments
            WHERE Amount >= @limit
            """;

        return connection.Query<PaymentRow>(sql, new { limit = 1000m }).ToList();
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
using System.Data;
using Dapper;

namespace Shop;

public static partial class OrderRepository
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
using System.Data;
using Dapper;

namespace Shop;

public static partial class OrderRepository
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
using System.Data;
using Dapper;

namespace Shop;

public static partial class OrderRepository
{
    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
    {
        const string sql = """
            SELECT CustomerId, COUNT_BIG(OrderId) AS OpenOrders
            FROM {{schema}}.ShopOrders
            WHERE IsCancelled = 0
            GROUP BY CustomerId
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
    "PaymentLimits.ReviewThreshold is not defined in the supplied input; its value is assumed to be 1000m.",
    "The mapping defines a string discriminator but no subclass elements. CardPayment rows are therefore assumed to use the default discriminator spelling 'CardPayment', or the fully qualified default 'Shop.CardPayment'; the SQL accepts either.",
    "CardLast4 and Iban are not mapped by the supplied Hibernate mapping, so they are not selected and retain their default null values.",
    "Payment remains abstract; the base-Payment queries materialize into the concrete PaymentRow class carrying Payment's members.",
    "HQL count returns Int64 in NHibernate, so COUNT_BIG is used to preserve the returned value type.",
    "HQL week(PlacedAt) is translated to DATEPART(week, PlacedAt), which has the same behavior under the specified DATEFIRST 7 session setting."
  ]
}
```
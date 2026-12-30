FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; }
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
    public string CardLast4 { get; set; }
}

public class BankTransfer : Payment
{
    public string Iban { get; set; }
}

public class PaymentRow
{
    public int PaymentId { get; set; }
    public int OrderId { get; set; }
    public decimal Amount { get; set; }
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
        const string sql = @"
            SELECT p.PaymentId, p.OrderId, p.Amount, p.CardLast4
            FROM {{schema}}.Payments AS p
            WHERE p.PaymentType = 'CardPayment' AND p.Amount >= @minAmount";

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

public static class PaymentLimits
{
    public const decimal ReviewThreshold = 100.00m;
}

public static class FindPaymentsForReviewQuery
{
    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
    {
        const string sql = @"
            SELECT p.PaymentId, p.OrderId, p.Amount
            FROM {{schema}}.Payments AS p
            WHERE p.Amount >= @limit";

        return connection.Query<PaymentRow>(sql, new { limit = PaymentLimits.ReviewThreshold }).ToList();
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
    public static List<PaymentRow> FindPaymentsOfOrder(IDbConnection connection, int orderId)
    {
        const string sql = @"
            SELECT p.PaymentId, p.OrderId, p.Amount
            FROM {{schema}}.Payments AS p
            WHERE p.OrderId = @orderId";

        return connection.Query<PaymentRow>(sql, new { orderId }).ToList();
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
        const string sql = @"
            SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM {{schema}}.ShopOrders AS o
            WHERE DATEPART(WEEK, o.PlacedAt) = @week";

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
        const string sql = @"
            SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM {{schema}}.ShopOrders AS o
            WHERE o.CustomerId = @customerId
            ORDER BY o.PlacedAt";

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
        const string sql = @"
            SELECT o.CustomerId AS CustomerId, COUNT(o.OrderId) AS OpenOrders
            FROM {{schema}}.ShopOrders AS o
            WHERE o.IsCancelled = 0
            GROUP BY o.CustomerId";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Qwen (Alibaba); my interface did not expose an explicit version string, so none is claimed",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml maps only the base class Payment with a discriminator on PaymentType and declares no <subclass>/<joined-subclass> entries, although the HQL refers to CardPayment. CardPayment and BankTransfer were therefore read as single-table subclasses of Payments, and the discriminator value was taken to be the class name: FindCardPayments filters on PaymentType = 'CardPayment'. Queries rooted at Payment (FindPaymentsForReview, FindPaymentsOfOrder) apply no discriminator filter, as NHibernate does for the root class.",
    "PaymentLimits.ReviewThreshold is referenced by the input but its class is not among the given files, so its value is unknown. A public static class PaymentLimits with ReviewThreshold = 100.00m was added so that FindPaymentsForReview compiles and keeps the source's parameter name 'limit'. The chosen value is a guess; if the real threshold differs, that query's row set differs.",
    "Payment is abstract, so Dapper cannot instantiate it. A concrete row class PaymentRow (PaymentId, OrderId, Amount - exactly the members of Payment) was added and is returned by FindPaymentsForReview and FindPaymentsOfOrder.",
    "HQL week(o.PlacedAt) has no exact T-SQL counterpart; it was translated to DATEPART(WEEK, o.PlacedAt), which under the session settings given (us_english, DATEFIRST 7) counts weeks starting Sunday, with the session's DATEFIRST in effect. DATEPART(ISO_WEEK, ...) was rejected because the session explicitly states DATEFIRST.",
    "FindOrdersOfCustomer keeps only ORDER BY o.PlacedAt, with no tie-breaker, to match the source ordering exactly.",
    "CardLast4 (CHAR(4)) and Iban are read as plain strings, untrimmed, as NHibernate's String mapping does; nullability annotations mirror the input declarations.",
    "One file per query method, each in a public static class named after the method plus 'Query'; the two repository classes were dissolved into their method files. Entity classes keep the input's names, properties and inheritance (CardPayment/BankTransfer derive from the abstract Payment); Dapper maps the inherited public properties.",
    "BankTransfer and ShopCustomer are translated as entity classes although no query in the input returns them.",
    "Every table reference is prefixed with {{schema}}; the code creates, alters and drops nothing and configures nothing.",
    "FindOpenOrderCounts returns List<dynamic> from the non-generic Dapper Query overload; its columns are aliased CustomerId and OpenOrders, matching the source's object[] projection positions."
  ]
}
```
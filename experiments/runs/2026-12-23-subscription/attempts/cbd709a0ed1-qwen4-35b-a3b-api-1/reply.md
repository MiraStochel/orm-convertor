FILE: Shop.cs | CSharpEntity

```csharp
using System;

namespace Shop;

// Maps the table ShopCustomers (CustomerId, Name).
public class ShopCustomer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;
}

// Maps the table ShopOrders (OrderId, CustomerId, PlacedAt, IsCancelled).
public class ShopOrder
{
    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
}

// Members shared by every payment row of the table Payments.
// Kept abstract, as in the input; Dapper never materialises it directly.
public abstract class Payment
{
    public int PaymentId { get; set; }

    public int OrderId { get; set; }

    public decimal Amount { get; set; }
}

// Payments row read together with its CardLast4 column.
public class CardPayment : Payment
{
    public string? CardLast4 { get; set; }
}

// Payments row read together with its Iban column.
public class BankTransfer : Payment
{
    public string? Iban { get; set; }
}
```

FILE: PaymentRow.cs | CSharpEntity

```csharp
namespace Shop;

// Row type of the queries that read the members of the abstract Payment
// (FindPaymentsForReview and FindPaymentsOfOrder).
public class PaymentRow
{
    public int PaymentId { get; set; }

    public int OrderId { get; set; }

    public decimal Amount { get; set; }
}
```

FILE: FindCardPayments.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCardPayments
{
    // "from CardPayment p where p.Amount >= :minAmount"
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        const string sql = @"SELECT p.PaymentId, p.OrderId, p.Amount, p.CardLast4
FROM {{schema}}.[Payments] AS p
WHERE p.PaymentType = 'CardPayment'
  AND p.Amount >= @minAmount";

        return connection.Query<CardPayment>(sql, new { minAmount }).ToList();
    }
}
```

FILE: FindPaymentsForReview.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindPaymentsForReview
{
    // "from Payment p where p.Amount >= :limit", limit bound to PaymentLimits.ReviewThreshold.
    // PaymentLimits is not part of the translated input; the threshold is inlined here.
    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
    {
        const string sql = @"SELECT p.PaymentId, p.OrderId, p.Amount
FROM {{schema}}.[Payments] AS p
WHERE p.Amount >= @limit";

        return connection.Query<PaymentRow>(sql, new { limit = 1000.00m }).ToList();
    }
}
```

FILE: FindPaymentsOfOrder.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindPaymentsOfOrder
{
    // "from Payment p where p.OrderId = :orderId"
    public static List<PaymentRow> FindPaymentsOfOrder(IDbConnection connection, int orderId)
    {
        const string sql = @"SELECT p.PaymentId, p.OrderId, p.Amount
FROM {{schema}}.[Payments] AS p
WHERE p.OrderId = @orderId";

        return connection.Query<PaymentRow>(sql, new { orderId }).ToList();
    }
}
```

FILE: FindOrdersInWeek.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersInWeek
{
    // "from ShopOrder o where week(o.PlacedAt) = :week"
    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
    {
        const string sql = @"SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
FROM {{schema}}.[ShopOrders] AS o
WHERE DATEPART(WEEK, o.PlacedAt) = @week";

        return connection.Query<ShopOrder>(sql, new { week }).ToList();
    }
}
```

FILE: FindOrdersOfCustomer.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersOfCustomer
{
    // "from ShopOrder o where o.CustomerId = :customerId order by o.PlacedAt"
    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = @"SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
FROM {{schema}}.[ShopOrders] AS o
WHERE o.CustomerId = @customerId
ORDER BY o.PlacedAt";

        return connection.Query<ShopOrder>(sql, new { customerId }).ToList();
    }
}
```

FILE: FindOpenOrderCounts.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOpenOrderCounts
{
    // "select o.CustomerId, count(o.OrderId) as OpenOrders from ShopOrder o
    //  where o.IsCancelled = false group by o.CustomerId"
    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
    {
        const string sql = @"SELECT o.CustomerId AS CustomerId, COUNT(o.OrderId) AS OpenOrders
FROM {{schema}}.[ShopOrders] AS o
WHERE o.IsCancelled = 0
GROUP BY o.CustomerId";

        return connection.Query(sql, new { }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact version string was not reported to me in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "No web search, no repository, no file, no code execution and no extra context beyond the message were used; the three lists above are empty for that reason.",
    "Payment is abstract in the input, so Dapper cannot materialise it. It is kept as-is (with CardPayment and BankTransfer as its concrete subclasses, whose names and members are unchanged), and a new row class PaymentRow { PaymentId, OrderId, Amount } - carrying exactly the members of Payment - is returned by FindPaymentsForReview and FindPaymentsOfOrder, as the calling convention requires.",
    "FindCardPayments returns rows of CardPayment, read from {{schema}}.[Payments] with CardLast4.",
    "Discriminator: the mapping declares <discriminator column=\"PaymentType\" type=\"String\" length=\"16\"/> but gives no discriminator-value for the subclasses. FindCardPayments therefore filters on PaymentType = 'CardPayment', i.e. the discriminator value equal to the entity/class name, which is what NHibernate derives when no explicit value is given. If the stored values differ (e.g. 'Shop.CardPayment' or 'CARD'), that literal is the one thing that would have to change.",
    "FindPaymentsForReview has no source parameter; its only 'parameter' was the compile-time constant PaymentLimits.ReviewThreshold, and PaymentLimits is not part of the input, so the value cannot be known from the message. It is inlined as 1000.00 and still bound under the source parameter name @limit. This assumed value is a guess; it is the only number the translation invents.",
    "week(o.PlacedAt) is T-SQL translated as DATEPART(WEEK, o.PlacedAt) = @week, relying on the stated session defaults (language us_english, DATEFIRST 7), i.e. SQL Server week numbering rather than a MySQL-style 0-based WEEK().",
    "o.IsCancelled = false is written as o.IsCancelled = 0 for the BIT column.",
    "No ORDER BY was added where the HQL had none (FindCardPayments, FindPaymentsForReview, FindPaymentsOfOrder, FindOrdersInWeek); FindOrdersOfCustomer keeps ORDER BY o.PlacedAt, since its rows are compared in order.",
    "Each query holder class is named exactly after its method (e.g. class FindCardPayments with method FindCardPayments), which is legal C# and keeps the input's spelling; the methods take the IDbConnection first and then the source parameters under their source names, and return List<T> via Dapper's Query<T>(...).ToList().",
    "FindOpenOrderCounts uses Dapper's non-generic Query, which yields dynamic rows with the columns CustomerId and OpenOrders, returned as List<dynamic>.",
    "Every table reference in every SQL text carries the {{schema}} token verbatim; no object is created, altered or dropped, and no configuration, type handler, type map or SqlMapper.Settings change is made.",
    "Nullable reference types are on: NOT NULL string columns are declared with '= null!' (ShopCustomer.Name) and NULLable ones as 'string?' (CardPayment.CardLast4, BankTransfer.Iban) so the files compile without warnings; property names and types are unchanged.",
    "Files were compiled only against Dapper 2.1.79 and the implicit usings System, System.Collections.Generic and System.Linq; every other using directive needed by a file is written in that file."
  ]
}
```
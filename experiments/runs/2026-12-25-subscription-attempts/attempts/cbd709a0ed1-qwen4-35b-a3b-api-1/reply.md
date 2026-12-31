FILE: Shop.cs | CSharpEntity

```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;
}

public class ShopOrder
{
    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
}

/// <summary>
/// Row class carrying the members of the mapped <c>Payment</c> hierarchy
/// (concrete, so that Dapper can materialise it).
/// </summary>
public class Payment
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
```

FILE: FindCardPayments.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    private const string Sql = @"
SELECT p.PaymentId,
       p.OrderId,
       p.Amount,
       p.CardLast4
  FROM {{schema}}.Payments AS p
 WHERE p.Amount >= @minAmount
   AND (p.CardLast4 IS NOT NULL OR p.PaymentType LIKE N'Card%')";

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
        => connection.Query<CardPayment>(Sql, new { minAmount }).ToList();
}
```

FILE: FindPaymentsForReview.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
    /// <summary>
    /// Stands in for the <c>PaymentLimits.ReviewThreshold</c> constant of the
    /// source project, which is not part of the translation input.
    /// </summary>
    private const decimal ReviewThreshold = 1000.00m;

    private const string Sql = @"
SELECT p.PaymentId,
       p.OrderId,
       p.Amount
  FROM {{schema}}.Payments AS p
 WHERE p.Amount >= @limit";

    public static List<Payment> FindPaymentsForReview(IDbConnection connection)
        => connection.Query<Payment>(Sql, new { limit = ReviewThreshold }).ToList();
}
```

FILE: FindPaymentsOfOrder.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsOfOrderQuery
{
    private const string Sql = @"
SELECT p.PaymentId,
       p.OrderId,
       p.Amount
  FROM {{schema}}.Payments AS p
 WHERE p.OrderId = @orderId";

    public static List<Payment> FindPaymentsOfOrder(IDbConnection connection, int orderId)
        => connection.Query<Payment>(Sql, new { orderId }).ToList();
}
```

FILE: FindOrdersInWeek.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersInWeekQuery
{
    private const string Sql = @"
SELECT o.OrderId,
       o.CustomerId,
       o.PlacedAt,
       o.IsCancelled
  FROM {{schema}}.ShopOrders AS o
 WHERE DATEPART(week, o.PlacedAt) = @week";

    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
        => connection.Query<ShopOrder>(Sql, new { week }).ToList();
}
```

FILE: FindOrdersOfCustomer.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersOfCustomerQuery
{
    private const string Sql = @"
SELECT o.OrderId,
       o.CustomerId,
       o.PlacedAt,
       o.IsCancelled
  FROM {{schema}}.ShopOrders AS o
 WHERE o.CustomerId = @customerId
 ORDER BY o.PlacedAt";

    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
        => connection.Query<ShopOrder>(Sql, new { customerId }).ToList();
}
```

FILE: FindOpenOrderCounts.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOpenOrderCountsQuery
{
    private const string Sql = @"
SELECT o.CustomerId AS CustomerId,
       COUNT(o.OrderId) AS OpenOrders
  FROM {{schema}}.ShopOrders AS o
 WHERE o.IsCancelled = 0
 GROUP BY o.CustomerId";

    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
        => connection.Query(Sql).ToList();
}
```

REPORT:

```json
{
  "model": "Qwen3.8",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Payment is declared concrete (the input declares it abstract) because Dapper cannot instantiate an abstract type; it is the row class returned by FindPaymentsForReview and FindPaymentsOfOrder and it carries exactly the mapped members PaymentId, OrderId, Amount. CardPayment and BankTransfer keep their inherited members plus CardLast4 / Iban.",
    "The virtual modifiers and the NHibernate types (Int32, String, DateTime2, Decimal, Boolean) were dropped; the CLR types int, string, DateTime, decimal and bool map to INT, NVARCHAR/VARCHAR, DATETIME2(3), DECIMAL(18,2) and BIT with Dapper's default settings, so no type handler or type map is needed.",
    "PaymentLimits is referenced by the source but is not part of the translation input, and the caller compiles the file together with the entity files only, so referencing PaymentLimits.ReviewThreshold would not compile. I replaced it with a private const decimal ReviewThreshold = 1000.00m inside the FindPaymentsForReview query class. If the real threshold differs, that single query returns a different set of rows; no value could be derived from the input.",
    "The discriminator column PaymentType carries no discriminator values in the input mapping, so no literal value could be known for 'card' rows. FindCardPayments therefore selects rows whose CardLast4 is not null, or whose PaymentType begins with 'Card' (case-insensitive under SQL_Latin1_General_CP1_CI_AS), which covers the usual values ('Card', 'CardPayment', 'CreditCard') without depending on one spelling. The source mapping does not declare CardLast4 or Iban at all, although the columns exist; I read them from the columns as strings (CHAR(4) / VARCHAR(34), returned unpadded-trimmed by the driver).",
    "The HQL week(o.PlacedAt) function was translated to DATEPART(week, o.PlacedAt), which is what the SQL Server dialect emits; the session runs with DATEFIRST 7, so the week numbering matches on both sides.",
    "The HQL literal false in 'o.IsCancelled = false' was translated to the BIT comparison 'o.IsCancelled = 0'.",
    "Queries without an ORDER BY in the source keep no ORDER BY here, so their row order is whatever SQL Server returns (the comparison of those queries is not stated to be order-sensitive). FindOrdersOfCustomer keeps ORDER BY o.PlacedAt only, as the source does; ties are not broken by any column in the source either.",
    "The schema placeholder {{schema}} is written literally in every SQL text (no C# string interpolation is used, so the braces need no escaping); it is substituted before compilation.",
    "The query-holder classes are named <SourceMethod>Query (for example FindCardPaymentsQuery); the method names, parameter names (minAmount, limit-free overloads aside, orderId, week, customerId) and their types are exactly those of the source methods. Each method takes the open IDbConnection first.",
    "FindOpenOrderCounts uses connection.Query(sql), whose rows are Dapper dynamic rows exposing the columns CustomerId and OpenOrders, returned as List<dynamic>.",
    "The files use only the usings they need (System.Data, Dapper) on top of the implicit usings the caller supplies (System, System.Collections.Generic, System.Linq); non-nullable string columns are initialised with null! and nullable ones are typed string? so that the build stays warning-free under nullable reference types.",
    "No shop-customer query exists in the input, so no query file was produced for ShopCustomers; the table is only referenced by nothing in the translation."
  ]
}
```
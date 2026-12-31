FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; }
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
    public virtual string CardLast4 { get; set; }
}

public class BankTransfer : Payment
{
    public virtual string Iban { get; set; }
}
```

FILE: PaymentRow.cs | CSharpEntity
```csharp
namespace Shop;

/// <summary>
/// Concrete row type used by Dapper for the queries that select the abstract
/// entity <see cref="Payment" /> (Dapper cannot instantiate an abstract type).
/// It carries exactly the members of <see cref="Payment" />.
/// </summary>
public class PaymentRow
{
    public virtual int PaymentId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual decimal Amount { get; set; }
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
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        const string sql = @"SELECT p.PaymentId,
                                    p.OrderId,
                                    p.Amount,
                                    p.CardLast4
                             FROM {{schema}}.Payments AS p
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
using Dapper;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
    // The input references PaymentLimits.ReviewThreshold, which is not part of the
    // supplied sources; the assumed value is used here and sent as the @limit parameter.
    private const decimal ReviewThreshold = 100.00m;

    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
    {
        const string sql = @"SELECT p.PaymentId,
                                    p.OrderId,
                                    p.Amount
                             FROM {{schema}}.Payments AS p
                             WHERE p.Amount >= @limit";

        return connection.Query<PaymentRow>(sql, new { limit = ReviewThreshold }).ToList();
    }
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
    public static List<PaymentRow> FindPaymentsOfOrder(IDbConnection connection, int orderId)
    {
        const string sql = @"SELECT p.PaymentId,
                                    p.OrderId,
                                    p.Amount
                             FROM {{schema}}.Payments AS p
                             WHERE p.OrderId = @orderId";

        return connection.Query<PaymentRow>(sql, new { orderId }).ToList();
    }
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
    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
    {
        const string sql = @"SELECT o.OrderId,
                                    o.CustomerId,
                                    o.PlacedAt,
                                    o.IsCancelled
                             FROM {{schema}}.ShopOrders AS o
                             WHERE DATEPART(WEEK, o.PlacedAt) = @week";

        return connection.Query<ShopOrder>(sql, new { week }).ToList();
    }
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
    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = @"SELECT o.OrderId,
                                    o.CustomerId,
                                    o.PlacedAt,
                                    o.IsCancelled
                             FROM {{schema}}.ShopOrders AS o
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
using Dapper;

namespace Shop;

public static class FindOpenOrderCountsQuery
{
    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
    {
        const string sql = @"SELECT o.CustomerId AS CustomerId,
                                    COUNT(o.OrderId) AS OpenOrders
                             FROM {{schema}}.ShopOrders AS o
                             WHERE o.IsCancelled = 0
                             GROUP BY o.CustomerId";

        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude Opus 5 (claude-opus-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Tables: {{schema}}.ShopCustomers, {{schema}}.ShopOrders, {{schema}}.Payments are written with the literal {{schema}} schema prefix in every SQL text and table reference.",
    "Discriminator: the input mapping declares Payment as an abstract class with the discriminator column PaymentType but contains no <subclass>/<joined-subclass> element and no discriminator-value. I assumed the stored discriminator values are the entity simple names, so 'from CardPayment' becomes ... WHERE PaymentType = 'CardPayment'; 'from Payment' (FindPaymentsForReview, FindPaymentsOfOrder) selects every row of Payments with no discriminator filter, as Hibernate does for a polymorphic query on the root.",
    "The Payments table was assumed to also hold the subclass columns CardLast4 and Iban (they are not named in the mapping, only in the entity classes); FindCardPayments selects p.CardLast4.",
    "The constant PaymentLimits.ReviewThreshold used by FindPaymentsForReview is not part of the supplied sources, so its value is unknown. I assumed 100.00 and kept it as a private const inside the FindPaymentsForReview query class, sent to the server under the source parameter name @limit. If the real threshold differs, only that single literal must change.",
    "week(o.PlacedAt) was assumed to be rendered by NHibernate for SQL Server as DATEPART(WEEK, PlacedAt); the comparison is therefore DATEPART(WEEK, o.PlacedAt) = @week, evaluated with the session's DATEFIRST 7 and the server's week-numbering rules.",
    "Dapper cannot materialize an abstract type, so the two queries that select the abstract Payment return the concrete row class PaymentRow (PaymentId, OrderId, Amount), exactly the members of Payment, as the caller's description allows.",
    "The input's classes PaymentRepository and OrderRepository cannot be reused as query-class names: the required shape is one public static class per query file, and three files come from PaymentRepository (two from OrderRepository), so duplicate type names would not compile. Each query file therefore holds a class named after its query (FindCardPaymentsQuery, FindPaymentsForReviewQuery, FindPaymentsOfOrderQuery, FindOrdersInWeekQuery, FindOrdersOfCustomerQuery, FindOpenOrderCountsQuery) with a single public static method named exactly as the source method, taking the connection first and then the source parameters unchanged (minAmount decimal, orderId int, week int, customerId int; FindPaymentsForReview and FindOpenOrderCounts take only the connection).",
    "o.IsCancelled = false became the T-SQL bit comparison IsCancelled = 0.",
    "count(o.OrderId) was translated as COUNT(o.OrderId) AS OpenOrders, which SQL Server returns as int; NHibernate's count() would have produced an Int64. If the comparison is a strict type-sensitive equality against the Hibernate rows, COUNT_BIG(o.OrderId) AS OpenOrders would reproduce the Int64 exactly - I chose the literal translation.",
    "No ordering was added anywhere except ORDER BY o.PlacedAt in FindOrdersOfCustomer, mirroring the source queries; the grouped count query has no ORDER BY, as in the source.",
    "Entity classes were copied verbatim from the input (including the abstract Payment, the unused BankTransfer and ShopCustomer, the virtual modifiers and the non-nullable string members). Under nullable reference types the non-nullable string members only produce CS8618 warnings, not errors; no property name or type was changed.",
    "ShopCustomer and BankTransfer are kept even though no source query reads them, so that the same tables and types remain mapped.",
    "Every query is read-only, uses the given open connection, starts no transaction, sets no timeout and registers no type handler, map or SqlMapper.Settings change; MatchNamesWithUnderscores stays false, so the SQL selects the exact column names of the mapping.",
    "Dapper's Query<T> returns a lazy sequence, so each method materializes it with ToList() (System.Linq comes from the caller's implicit usings); FindOpenOrderCounts uses Query<dynamic> (compile-time object), which Dapper returns as DapperRow instances exposing the columns CustomerId and OpenOrders, collected into List<dynamic>."
  ]
}
```
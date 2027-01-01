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
    public string? CardLast4 { get; set; }
}

public class BankTransfer : Payment
{
    public string? Iban { get; set; }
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
            WHERE p.PaymentType = 'Shop.CardPayment' AND p.Amount >= @minAmount";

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

public static class FindPaymentsForReviewQuery
{
    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
    {
        const string sql = @"
            SELECT p.PaymentId, p.OrderId, p.Amount
            FROM {{schema}}.Payments AS p
            WHERE p.Amount >= @limit
              AND p.PaymentType IN ('Shop.CardPayment', 'Shop.BankTransfer')";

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
            WHERE p.OrderId = @orderId
              AND p.PaymentType IN ('Shop.CardPayment', 'Shop.BankTransfer')";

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
            SELECT o.CustomerId, COUNT(o.OrderId) AS OpenOrders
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
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Discriminator values: NHibernate's default discriminator-value for a subclass is the full type name, so CardPayment rows are 'Shop.CardPayment' and BankTransfer rows are 'Shop.BankTransfer'. If the data stores the short names instead, the literals in the SQL must change.",
    "The column PaymentType is NVARCHAR(16), and 'Shop.BankTransfer' has 17 characters, so that value cannot be stored under the given table definition. The translation does not change the table; the discrepancy is reported only.",
    "Shop.hbm.xml maps Payment with a discriminator but no subclass elements for CardPayment or BankTransfer, so the source HQL 'from CardPayment' could not resolve as written. The translation assumes the subclasses are mapped with default discriminator values.",
    "Polymorphic queries on Payment (FindPaymentsForReview, FindPaymentsOfOrder) filter PaymentType IN ('Shop.CardPayment', 'Shop.BankTransfer'), as NHibernate does for mapped subclasses of an abstract root.",
    "PaymentLimits is not part of the input. The translation keeps the reference PaymentLimits.ReviewThreshold as in the source, in namespace Shop, so the caller's project must supply that class with the same value and a type usable as a query parameter. The translation neither defines nor guesses it.",
    "HQL week(PlacedAt) is translated to DATEPART(WEEK, PlacedAt); with the session's DATEFIRST 7 this numbers weeks as the source does.",
    "HQL 'IsCancelled = false' is translated to 'IsCancelled = 0' for the bit column.",
    "FindPaymentsForReview and FindPaymentsOfOrder return PaymentRow, which carries the members of Payment (PaymentId, OrderId, Amount). CardLast4 and Iban and the discriminator are not carried by the row class. Payment stays abstract, as in the source, and CardPayment and BankTransfer keep their subclass properties.",
    "FindOrdersOfCustomer orders by PlacedAt only, as in the source. Ties in PlacedAt have no defined order, so no tie-breaker was added.",
    "The count in FindOpenOrderCounts is COUNT, which returns int in SQL Server, as NHibernate's count returns Int32.",
    "CardLast4 and Iban are nullable strings because their columns are NULL-able. Non-nullable string properties carry no initializer, as in the example, which can produce nullable-reference warnings but no errors.",
    "The hbm.xml mapping file is not translated, as the example does not translate its mapping file; the mapping is expressed by the SQL text and the entity classes.",
    "SQL text uses {{schema}}.Table without brackets, as the example does, and every table is written with the {{schema}} placeholder."
  ]
}
```
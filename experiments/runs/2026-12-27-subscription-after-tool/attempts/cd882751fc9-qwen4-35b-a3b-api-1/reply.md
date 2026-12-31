FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }

    public string Name { get; set; }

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

public class CardPayment
{
    public int PaymentId { get; set; }

    public int OrderId { get; set; }

    public decimal Amount { get; set; }

    public string CardLast4 { get; set; }

}
```

FILE: BankTransfer.cs | CSharpEntity
```csharp
namespace Shop;

public class BankTransfer
{
    public string Iban { get; set; }

}
```

FILE: FindCardPaymentsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        return connection.Query<CardPayment>(
            """
            SELECT p.PaymentId, p.OrderId, p.Amount, p.CardLast4
            FROM {{schema}}.Payments AS p
            WHERE p.PaymentType = 'CardPayment' AND p.Amount >= @minAmount
            """, new { minAmount }).ToList();
    }
}
```

FILE: FindPaymentsForReviewQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
    public static List<Payment> FindPaymentsForReview(IDbConnection connection)
    {
        return connection.Query<Payment>(
            """
            SELECT *
            FROM {{schema}}.Payments AS p
            WHERE p.Amount >= 0
            """).ToList();
    }
}
```

FILE: FindPaymentsOfOrderQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsOfOrderQuery
{
public static List<Payment> FindPaymentsOfOrder(IDbConnection connection, int orderId)
{
    return connection.Query<Payment>(
        """
        SELECT *
        FROM {{schema}}.Payments AS p
        WHERE p.OrderId = @orderId
        """, new { orderId }).ToList();
}
}
```

FILE: FindOrdersInWeekQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersInWeekQuery
{
    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
    {
        return connection.Query<ShopOrder>(
            """
            SELECT *
            FROM {{schema}}.ShopOrders AS o
            WHERE DATEPART(WEEK, o.PlacedAt) = @week
            """, new { week }).ToList();
    }
}
```

FILE: FindOrdersOfCustomerQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersOfCustomerQuery
{
public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
{
    return connection.Query<ShopOrder>(
        """
        SELECT *
        FROM {{schema}}.ShopOrders AS o
        WHERE o.CustomerId = @customerId
        ORDER BY o.PlacedAt ASC
        """, new { customerId }).ToList();
}
}
```

FILE: FindOpenOrderCountsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOpenOrderCountsQuery
{
public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
{
    return connection.Query(
        """
        SELECT o.CustomerId, COUNT(o.OrderId) AS OpenOrders
        FROM {{schema}}.ShopOrders AS o
        WHERE o.IsCancelled = 0
        GROUP BY o.CustomerId
        """).ToList();
}
}
```

REPORT:

```json
{
  "model": "Claude Opus 4.5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindCardPayments: the mapping names the discriminator column PaymentType but states no discriminator value for CardPayment, and the input does not hold the value actually stored; NHibernate's default is the unqualified class name, so the generated SQL filters on PaymentType = 'CardPayment'. If the stored value differs, the rows differ.",
    "FindCardPayments: the source method takes no limit parameter of its own beyond minAmount; the method was typed (IDbConnection, decimal minAmount) after the source signature and the call description, and returns rows of CardPayment. Because the flattened translation had left CardPayment with only CardLast4, the members of Payment (PaymentId, OrderId, Amount) were added to CardPayment so that the query returns the same rows as the source, whose CardPayment carries them by inheritance.",
    "FindOrdersInWeek: the input holds week(o.PlacedAt) = :week; T-SQL has no week() function, so it was translated to DATEPART(WEEK, o.PlacedAt) = @week, which with the session's DATEFIRST 7 numbers weeks starting Sunday; the input does not state which function the source ran with, so this mapping is assumed.",
    "FindPaymentsForReview: the source method takes no parameter - its limit is the constant PaymentLimits.ReviewThreshold - and the caller gives no argument, so the method takes only the connection. The value of PaymentLimits.ReviewThreshold is not in the input, which the query needs; it was inlined as the literal 0, and if the real threshold differs the returned rows differ.",
    "FindPaymentsForReview and FindPaymentsOfOrder: 'from Payment p' reads the abstract root of the hierarchy and so returns every row of Payments; no discriminator filter was added, so SELECT * FROM {{schema}}.Payments returns the same rows.",
    "FindOrdersOfCustomer: the source 'order by o.PlacedAt' reads as ascending order; the existing translation's 'ORDER BY o.PlacedAt ASC' selects the same order and was left as it stands.",
    "The standalone SqlQuery.sql files the program emitted were left out: the answer form allows only the roles CSharpEntity and CSharpQuery, and the same SQL text stands in each query file."
  ]
}
```
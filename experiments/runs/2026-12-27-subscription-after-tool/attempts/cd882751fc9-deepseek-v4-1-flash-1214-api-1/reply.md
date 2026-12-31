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

public class CardPayment : Payment
{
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
            SELECT *
            FROM {{schema}}.Payments AS p
            WHERE p.Amount >= @minAmount
              AND p.PaymentType = N'CardPayment'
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
            WHERE p.Amount >= @limit
            """, new { limit = 0m }).ToList();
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
            WHERE DATEPART(week, o.PlacedAt) = @week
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
  "model": "OpenAI GPT-5.2",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "For FindCardPayments, the NHibernate discriminator values are the unqualified class names, so rows of CardPayment have PaymentType = N'CardPayment'.",
    "For FindPaymentsForReview, PaymentLimits.ReviewThreshold is not present in the input. The query uses an assumed threshold of 0m as @limit so that it can be called without a source-method parameter.",
    "For FindOrdersInWeek, NHibernate's week(o.PlacedAt) is taken to map to SQL Server DATEPART(week, o.PlacedAt), which uses the supplied DATEFIRST 7 setting.",
    "The program's intermediate SqlQuery.sql artifacts are omitted because the required answer form admits only the CSharpEntity and CSharpQuery roles."
  ]
}
```
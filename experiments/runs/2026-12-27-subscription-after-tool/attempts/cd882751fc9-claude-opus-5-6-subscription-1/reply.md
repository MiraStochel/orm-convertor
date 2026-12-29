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
    // The input does not state the PaymentType value of CardPayment, so the rows are
    // recognised by CardLast4, the column only a card payment fills. Once the value is
    // known, replace that condition with: p.PaymentType = N'<value>'
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        return connection.Query<CardPayment>(
            """
            SELECT p.PaymentId, p.OrderId, p.Amount, p.CardLast4
            FROM {{schema}}.Payments AS p
            WHERE p.CardLast4 IS NOT NULL
              AND p.Amount >= @minAmount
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
    // The input uses PaymentLimits.ReviewThreshold but does not contain its value.
    // Replace the throw expression with that value.
    private static decimal ReviewThreshold => throw new InvalidOperationException(
        "FindPaymentsForReview: the value of PaymentLimits.ReviewThreshold is not part of the translated input and has to be supplied.");

    public static List<Payment> FindPaymentsForReview(IDbConnection connection)
    {
        decimal limit = ReviewThreshold;

        return connection.Query<Payment>(
            """
            SELECT *
            FROM {{schema}}.Payments AS p
            WHERE p.Amount >= @limit
            """, new { limit }).ToList();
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
    // The input does not define the HQL function week. It is read as DATEPART(week, ...);
    // if the source registers it as the ISO week, replace week with iso_week.
    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
    {
        return connection.Query<ShopOrder>(
            """
            SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface (Claude Agent SDK / Claude Code) supplied the user's e-mail address, a description of the working environment (working directory, operating system, shell, date) and general instructions. None of it was used for the translation."
  ],
  "assumptions": [
    "FindPaymentsForReview - MISSING INPUT, THE QUERY DOES NOT RUN YET: the source compares Amount with PaymentLimits.ReviewThreshold, and neither the class PaymentLimits nor the value is in the input. No value was invented, because a guessed threshold would silently return wrong rows. The method now has the signature of its source method (only the connection) and throws an InvalidOperationException that names the missing value until the private property ReviewThreshold in FindPaymentsForReviewQuery.cs is given it. The type decimal is assumed from the comparison with Amount.",
    "FindCardPayments - MISSING INPUT, THE FILTER IS AN ASSUMPTION: Shop.hbm.xml declares the discriminator column PaymentType but holds no <subclass> element for CardPayment or BankTransfer, so the PaymentType value of a card payment is unknown. NHibernate's default, the full class name, is unlikely here: 'Shop.BankTransfer' has 17 characters and PaymentType holds 16. The query recognises card payments by CardLast4 IS NOT NULL instead. It differs from the source if a card payment has a NULL CardLast4 or a row of another type has CardLast4 filled. Once the value is known, the condition should become p.PaymentType = N'<value>'.",
    "FindOrdersInWeek - MISSING INPUT, THE MEANING OF week IS AN ASSUMPTION: the input does not define the HQL function week, and to my knowledge the SQL Server dialects of NHibernate do not register it, so the source presumably relies on a custom dialect or a registered function that was not supplied. It is translated as DATEPART(week, PlacedAt), which under DATEFIRST 7 starts weeks on Sunday and counts the week of January 1 as week 1. If the source means the ISO week, DATEPART(iso_week, PlacedAt) is needed, and the rows differ for many dates.",
    "CardPayment now derives from Payment, as in the input, because FindCardPayments has to return PaymentId, OrderId and Amount as well. Payment stays a non-abstract class, because Dapper has to instantiate it for FindPaymentsOfOrder and FindPaymentsForReview.",
    "BankTransfer was left as the program wrote it, without the base class Payment it has in the input, because no query returns it.",
    "FindPaymentsOfOrder, FindOrdersOfCustomer and FindOpenOrderCounts were left as the program wrote them.",
    "FindOpenOrderCounts: COUNT returns a 32-bit integer in OpenOrders, while count in HQL returns a 64-bit integer. The numbers are equal, but a comparison that is strict about the CLR type would need COUNT_BIG.",
    "FindOrdersOfCustomer: as in the source, the order of orders with the same PlacedAt is not determined.",
    "The files SqlQuery.sql, SqlQuery2.sql, SqlQuery3.sql and SqlQuery4.sql of the program were omitted: the task allows only the roles CSharpEntity and CSharpQuery, and their SQL texts stand in the query files.",
    "Nothing was compiled or run for this answer."
  ]
}
```
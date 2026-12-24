FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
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

// Concrete row class for the queries over the abstract class Payment:
// Dapper cannot instantiate an abstract class. It carries the members of Payment and nothing else.
public class PaymentRow : Payment
{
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
        // ASSUMPTION: the discriminator value of CardPayment is not part of the input
        // (Shop.hbm.xml maps no subclass). The list below holds the candidates that were guessed;
        // replace it with the real discriminator-value of CardPayment.
        const string sql = @"
            SELECT p.PaymentId, p.OrderId, p.Amount, p.CardLast4
            FROM {{schema}}.Payments AS p
            WHERE p.PaymentType IN (N'Card', N'CardPayment', N'Shop.CardPayment')
              AND p.Amount >= @minAmount";

        // NHibernate binds :minAmount with the type of p.Amount, DECIMAL(18,2).
        var parameters = new DynamicParameters();
        parameters.Add("minAmount", minAmount, DbType.Decimal, precision: 18, scale: 2);

        return connection.Query<CardPayment>(sql, parameters).ToList();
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
    // ASSUMPTION: stands for PaymentLimits.ReviewThreshold, which the input uses but does not define.
    // The value is a guess; replace it with the real threshold.
    private const decimal ReviewThreshold = 1000.00m;

    public static List<Payment> FindPaymentsForReview(IDbConnection connection)
    {
        const string sql = @"
            SELECT p.PaymentId, p.OrderId, p.Amount
            FROM {{schema}}.Payments AS p
            WHERE p.Amount >= @limit";

        // NHibernate binds :limit with the type of p.Amount, DECIMAL(18,2).
        var parameters = new DynamicParameters();
        parameters.Add("limit", ReviewThreshold, DbType.Decimal, precision: 18, scale: 2);

        return connection.Query<PaymentRow>(sql, parameters).ToList<Payment>();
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
    public static List<Payment> FindPaymentsOfOrder(IDbConnection connection, int orderId)
    {
        const string sql = @"
            SELECT p.PaymentId, p.OrderId, p.Amount
            FROM {{schema}}.Payments AS p
            WHERE p.OrderId = @orderId";

        return connection.Query<PaymentRow>(sql, new { orderId }).ToList<Payment>();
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
        // ASSUMPTION: the HQL function week() is not defined in the input and is not a function of
        // NHibernate's SQL Server dialects; it is taken as DATEPART(week, ...), not as the ISO week.
        const string sql = @"
            SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM {{schema}}.ShopOrders AS o
            WHERE DATEPART(week, o.PlacedAt) = @week";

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
        // NHibernate renders the HQL count() as COUNT_BIG on SQL Server, so OpenOrders is a 64-bit integer.
        const string sql = @"
            SELECT o.CustomerId AS CustomerId, COUNT_BIG(o.OrderId) AS OpenOrders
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
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder with the user's e-mail address. It was ignored and is not used anywhere in the answer.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name and ID). Only the model name was used, for the 'model' field of this report; the rest was ignored.",
    "The interface supplied a system instruction saying that I am a Claude agent built on Anthropic's Claude Agent SDK. It did not influence the translation."
  ],
  "assumptions": [
    "No tool was used, nothing was searched and no code was run; the answer rests only on this message and on what I know about NHibernate, Dapper and SQL Server. None of the code was compiled or executed.",
    "MISSING INPUT 1 (FindCardPayments): Shop.hbm.xml maps only the abstract root class Payment with the discriminator column PaymentType. It contains no <subclass> mapping for CardPayment or BankTransfer, so their discriminator values and the mapping of CardLast4 and Iban are not in the input. I assumed both are single-table subclasses mapped elsewhere, with CardLast4 and Iban read from the columns of the same names.",
    "MISSING INPUT 1, continued: the discriminator value of CardPayment is a guess. The query accepts PaymentType IN ('Card', 'CardPayment', 'Shop.CardPayment'): a short name, the class name, and NHibernate's default (the full class name). The collation is case-insensitive, so 'CARD' or 'card' also match. If the real value is something else, FindCardPayments returns the wrong rows; replace the list with the real discriminator-value.",
    "MISSING INPUT 2 (FindPaymentsForReview): PaymentLimits.ReviewThreshold is used by the source but defined nowhere in the input. I assumed 1000.00 and put it as a private constant ReviewThreshold in FindPaymentsForReviewQuery.cs. The value is arbitrary, and the rows match the source only once the real threshold is put in.",
    "MISSING INPUT 3 (FindOrdersInWeek): to my knowledge the SQL Server dialects of NHibernate register no HQL function 'week'. An unregistered function is passed into the SQL unchanged, and SQL Server has no WEEK() function, so the source as given would fail unless a custom dialect or a registered SQL function defines it. I assumed the definition datepart(week, ?1), the pattern the dialect uses for year, month and day, which under DATEFIRST 7 gives US week numbering. If the real definition is the ISO week (datepart(iso_week, ?1)), the rows differ.",
    "FindPaymentsForReview and FindPaymentsOfOrder: NHibernate adds no discriminator restriction for the root class of a hierarchy (the mapping has no force='true'), so the SQL filters only on Amount or OrderId. I assumed every row of Payments carries a discriminator value of a mapped subclass; a row with any other value makes the source throw.",
    "FindPaymentsForReview and FindPaymentsOfOrder return List<Payment> whose elements are PaymentRow, a concrete class added to Shop.cs because Dapper cannot instantiate the abstract Payment. The rows carry PaymentId, OrderId and Amount only; the concrete subclass (CardPayment or BankTransfer) and the columns CardLast4 and Iban are not materialised, because the discriminator values are unknown.",
    "Decimal parameters: as far as I know, NHibernate binds :minAmount and :limit with the type of the compared property Amount, DECIMAL(18,2), so a value with more than two decimals is adjusted to scale 2 by the driver. The translation binds @minAmount and @limit the same way. If NHibernate in fact binds them with its default decimal precision, results could differ for arguments with more than two decimals, and only for those.",
    "FindOpenOrderCounts: NHibernate renders the HQL count() as COUNT_BIG on SQL Server and returns Int64, so the translation uses COUNT_BIG and OpenOrders is a 64-bit integer. The HQL literal false is written as 0 for the BIT column.",
    "FindOrdersOfCustomer: the ORDER BY has only PlacedAt, as in the source. No tie-breaker was added, so the order of rows with equal PlacedAt is as undetermined as in the source.",
    "Files: Shop.hbm.xml has no file of its own in the answer; its table, schema and column mapping is carried by the entity classes and the SQL texts. PaymentRepository.cs and OrderRepository.cs became one query file per method (class <MethodName>Query, method <MethodName>), as the required form asks for no repository class.",
    "Entity classes: CardLast4 and Iban are typed string? because their columns are nullable. ShopCustomer.Name is initialised to string.Empty only to avoid a nullable warning. The virtual modifiers of NHibernate were dropped."
  ]
}
```
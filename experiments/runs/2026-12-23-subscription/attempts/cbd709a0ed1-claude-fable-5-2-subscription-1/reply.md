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
```

FILE: PaymentRow.cs | CSharpEntity
```csharp
namespace Shop;

// Concrete row class for the queries over the abstract class Payment:
// it carries exactly the members of Payment (PaymentId, OrderId, Amount).
public class PaymentRow : Payment
{
}
```

FILE: FindCardPayments.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    // ASSUMPTION: the input maps no subclass of Payment, so the discriminator value
    // of CardPayment is not given. The list below holds the NHibernate default
    // (full class name) and two conventional spellings; replace it with the real value.
    private const string Sql = @"
SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[CardLast4]
FROM [{{schema}}].[Payments] AS p
WHERE p.[PaymentType] IN (N'Shop.CardPayment', N'CardPayment', N'Card')
  AND p.[Amount] >= @minAmount";

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        var parameters = new DynamicParameters();
        parameters.Add("minAmount", minAmount, DbType.Decimal, precision: (byte)18, scale: (byte)2);
        return connection.Query<CardPayment>(Sql, parameters).ToList();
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

public static class FindPaymentsForReviewQuery
{
    // ASSUMPTION: PaymentLimits.ReviewThreshold is not part of the input.
    // 1000 is a placeholder; replace it with the real value of that constant.
    private const decimal ReviewThreshold = 1000m;

    private const string Sql = @"
SELECT p.[PaymentId], p.[OrderId], p.[Amount]
FROM [{{schema}}].[Payments] AS p
WHERE p.[Amount] >= @limit";

    public static List<Payment> FindPaymentsForReview(IDbConnection connection)
    {
        var parameters = new DynamicParameters();
        parameters.Add("limit", ReviewThreshold, DbType.Decimal, precision: (byte)18, scale: (byte)2);
        return connection.Query<PaymentRow>(Sql, parameters).ToList<Payment>();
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

public static class FindPaymentsOfOrderQuery
{
    private const string Sql = @"
SELECT p.[PaymentId], p.[OrderId], p.[Amount]
FROM [{{schema}}].[Payments] AS p
WHERE p.[OrderId] = @orderId";

    public static List<Payment> FindPaymentsOfOrder(IDbConnection connection, int orderId)
    {
        return connection.Query<PaymentRow>(Sql, new { orderId }).ToList<Payment>();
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

public static class FindOrdersInWeekQuery
{
    // ASSUMPTION: HQL week(x) is taken as DATEPART(week, x), the pattern of the
    // dialect's own year/month/day functions; it depends on the session's DATEFIRST.
    private const string Sql = @"
SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
FROM [{{schema}}].[ShopOrders] AS o
WHERE DATEPART(week, o.[PlacedAt]) = @week";

    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
    {
        return connection.Query<ShopOrder>(Sql, new { week }).ToList();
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

public static class FindOrdersOfCustomerQuery
{
    private const string Sql = @"
SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
FROM [{{schema}}].[ShopOrders] AS o
WHERE o.[CustomerId] = @customerId
ORDER BY o.[PlacedAt]";

    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        return connection.Query<ShopOrder>(Sql, new { customerId }).ToList();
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

public static class FindOpenOrderCountsQuery
{
    // COUNT_BIG: the HQL count(...) of NHibernate yields an Int64, so the column is BIGINT here.
    private const string Sql = @"
SELECT o.[CustomerId] AS [CustomerId], COUNT_BIG(o.[OrderId]) AS [OpenOrders]
FROM [{{schema}}].[ShopOrders] AS o
WHERE o.[IsCancelled] = 0
GROUP BY o.[CustomerId]";

    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached account context (the user's e-mail address). It was ignored and is not repeated here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name). It was ignored except for the model name reported above."
  ],
  "assumptions": [
    "MISSING INPUT - discriminator values: Shop.hbm.xml maps Payment with a discriminator column but maps no subclass, so the PaymentType values of CardPayment and BankTransfer are not given. As written, I expect the source to fail on 'from CardPayment' with 'CardPayment is not mapped'. I assumed the subclass mappings exist elsewhere. FindCardPayments filters PaymentType IN (N'Shop.CardPayment', N'CardPayment', N'Card'): the NHibernate default (full class name) plus two conventional spellings, matched case-insensitively under the stated collation. If the real value is another one, FindCardPayments returns wrong rows until the list is replaced.",
    "MISSING INPUT - PaymentLimits.ReviewThreshold: the class PaymentLimits is not in the input, so the threshold of FindPaymentsForReview is unknown. I used the placeholder 1000m as a private constant in FindPaymentsForReview.cs. The rows of this query match the source only if the real constant is 1000; otherwise replace the constant.",
    "UNCLEAR - week(): to my knowledge the SQL Server dialects of NHibernate register no HQL function 'week', so it would reach the server verbatim, and T-SQL has no WEEK() function. I translated it as DATEPART(week, PlacedAt), following the dialect's own datepart(year/month/day, ...) and extract(week from ...) rendering. This is the US week numbering under DATEFIRST 7. If ISO weeks were meant, DATEPART(iso_week, ...) is needed and rows differ around year boundaries and for Sundays.",
    "FindPaymentsForReview and FindPaymentsOfOrder return List<Payment> whose elements are the added concrete class PaymentRow : Payment (members PaymentId, OrderId, Amount only), because Payment is abstract and the subtype of a row cannot be decided without the discriminator values. They apply no discriminator filter, as NHibernate applies none when querying the root class. Rows with a PaymentType that no subclass maps are returned, whereas NHibernate would throw on them; I assumed there are none.",
    "CardPayment keeps CardLast4 and BankTransfer keeps Iban, mapped to the columns of the same name by assumption (their mapping is not in the input). CardLast4 is CHAR(4) and is returned with its padding, untrimmed.",
    "Decimal parameters (minAmount, limit) are sent as decimal(18,2) through DynamicParameters, because I believe NHibernate 5 types a query parameter after the mapped property it is compared with (Amount, precision 18, scale 2). This only matters for values with more than two decimals.",
    "FindOpenOrderCounts uses COUNT_BIG so that OpenOrders is an Int64, the type of the HQL count() in NHibernate; CustomerId is an Int32. Its rows are in no particular order, as in the source.",
    "FindOrdersOfCustomer orders by PlacedAt only, as the source does. Orders of one customer with identical PlacedAt have no defined relative order in either version.",
    "Shop.hbm.xml has no file of its own in the translation: Dapper has no mapping file, so its table, schema and column mapping is carried by the SQL texts and by the property names of the entity classes.",
    "The virtual modifiers were dropped (no proxies in Dapper). Name is initialised to string.Empty, and CardLast4 and Iban are typed string? to match their nullable columns and nullable reference types.",
    "Each query method sits in a static class named <MethodName>Query, because C# does not allow a method to have the name of its enclosing class.",
    "The implicit usings System, System.Collections.Generic and System.Linq are repeated in the files; this is harmless.",
    "No command timeout, transaction or session setting is set in the code; the queries rely on the caller's environment as described."
  ]
}
```
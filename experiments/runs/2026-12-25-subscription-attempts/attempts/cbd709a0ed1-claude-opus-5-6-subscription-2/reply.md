FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;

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

public abstract class Payment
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
    public string? CardLast4 { get; set; }
}
```

FILE: BankTransfer.cs | CSharpEntity
```csharp
namespace Shop;

public class BankTransfer : Payment
{
    public string? Iban { get; set; }
}
```

FILE: PaymentRow.cs | CSharpEntity
```csharp
namespace Shop;

// Concrete row class for the queries over the abstract class Payment,
// which Dapper cannot instantiate.
public class PaymentRow : Payment
{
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
    // ASSUMPTION: the input holds no subclass mapping for CardPayment, so its
    // discriminator value is not known. Replace this value with the
    // discriminator-value of the real mapping if it differs.
    private const string CardDiscriminator = "CARD";

    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[CardLast4]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[PaymentType] = @cardDiscriminator
          AND p.[Amount] >= @minAmount
        """;

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        var parameters = new DynamicParameters();
        parameters.Add("cardDiscriminator", CardDiscriminator, DbType.String, size: 16);
        parameters.Add("minAmount", minAmount, DbType.Decimal, precision: 18, scale: 2);

        return connection.Query<CardPayment>(Sql, parameters).AsList();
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
    // ASSUMPTION: the input uses PaymentLimits.ReviewThreshold but does not
    // contain its definition. 1000 is a placeholder, not a value taken from the
    // source: replace it with the real threshold.
    private const decimal ReviewThreshold = 1000m;

    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[Amount] >= @limit
        """;

    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
    {
        var parameters = new DynamicParameters();
        parameters.Add("limit", ReviewThreshold, DbType.Decimal, precision: 18, scale: 2);

        return connection.Query<PaymentRow>(Sql, parameters).AsList();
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
    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[OrderId] = @orderId
        """;

    public static List<PaymentRow> FindPaymentsOfOrder(IDbConnection connection, int orderId)
    {
        return connection.Query<PaymentRow>(Sql, new { orderId }).AsList();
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
    // ASSUMPTION: the input does not define the HQL function week(); it is read
    // as DATEPART(week, ...), which depends on DATEFIRST (7 in this session).
    // If the source registers it as the ISO week, use DATEPART(iso_week, ...).
    private const string Sql = """
        SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE DATEPART(week, o.[PlacedAt]) = @week
        """;

    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
    {
        return connection.Query<ShopOrder>(Sql, new { week }).AsList();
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
    private const string Sql = """
        SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[CustomerId] = @customerId
        ORDER BY o.[PlacedAt]
        """;

    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        return connection.Query<ShopOrder>(Sql, new { customerId }).AsList();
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
    // COUNT_BIG keeps the Int64 result that count() has in HQL.
    private const string Sql = """
        SELECT o.[CustomerId] AS [CustomerId], COUNT_BIG(o.[OrderId]) AS [OpenOrders]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[IsCancelled] = 0
        GROUP BY o.[CustomerId]
        """;

    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).AsList();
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
    "The interface supplied the user's email address; it was ignored.",
    "The interface supplied a system prompt with environment details (agent identity, working directory, platform, shell, operating system, current date, model name, notes on file handling and on time estimates); only the model name was used, for this report."
  ],
  "assumptions": [
    "MISSING INPUT, MUST BE CHECKED - PaymentLimits.ReviewThreshold: FindPaymentsForReview uses this value, but its definition is not in the input. The translation uses 1000 as a placeholder (constant ReviewThreshold in FindPaymentsForReview.cs). The number is a guess; unless it happens to select the same payments as the real threshold, the query returns different rows from the source.",
    "MISSING INPUT, MUST BE CHECKED - discriminator value of CardPayment: Shop.hbm.xml declares the discriminator column PaymentType but maps no subclass, so neither CardPayment nor BankTransfer has a known discriminator value. The translation assumes 'CARD' for CardPayment (constant CardDiscriminator in FindCardPayments.cs); under the case-insensitive collation it also matches 'Card'. NHibernate's default, the full class name, was not assumed because 'Shop.BankTransfer' has 17 characters and does not fit NVARCHAR(16). If the stored value differs, FindCardPayments returns wrong or no rows.",
    "MISSING INPUT, MUST BE CHECKED - HQL function week(): as far as I know, the SQL Server dialects of NHibernate 5.7.0 do not register it, and T-SQL has no function of that name, so the source presumably registers it in a custom dialect or configuration that is not in the input. It is translated as DATEPART(week, PlacedAt), evaluated with DATEFIRST 7. If the source registers the ISO week, DATEPART(iso_week, PlacedAt) is needed instead.",
    "The subclass mappings are assumed to map CardPayment.CardLast4 to the column CardLast4 and BankTransfer.Iban to the column Iban, following the names of the properties and columns.",
    "Payment stays abstract as in the input. FindPaymentsForReview and FindPaymentsOfOrder return the added concrete class PaymentRow, which inherits exactly PaymentId, OrderId and Amount; the concrete subtype of a payment and its CardLast4 or Iban are not carried.",
    "The queries over Payment do not filter on PaymentType, because NHibernate adds no discriminator condition for the root class of a hierarchy by default. NHibernate would throw on a row with an unmapped discriminator value; the translation returns that row.",
    "minAmount and limit are sent as decimal(18,2), on the understanding that NHibernate types these parameters after the mapped property Amount. This matters only for values with more than two decimal places.",
    "count(o.OrderId) is translated as COUNT_BIG, so OpenOrders is an Int64 as in NHibernate.",
    "FindOrdersOfCustomer orders by PlacedAt only, as the source does; the order of orders with the same PlacedAt is undefined in both versions, and no tie-breaker was added.",
    "The virtual modifiers, which only NHibernate proxies need, were removed. CardLast4 and Iban are nullable strings because their columns allow NULL; Name is initialized to an empty string to satisfy nullable reference types.",
    "The static class of each query file is named after its method with the suffix Query, because a C# class cannot contain a method with its own name.",
    "The code was neither compiled nor run."
  ]
}
```
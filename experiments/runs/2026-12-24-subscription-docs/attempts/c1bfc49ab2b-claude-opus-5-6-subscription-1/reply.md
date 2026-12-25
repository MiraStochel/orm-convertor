FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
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

// Concrete row class for queries over the abstract Payment, which Dapper cannot instantiate.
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
    // ASSUMPTION: the input does not contain the subclass mapping of CardPayment,
    // so the discriminator value 'CARD' is a guess. Verify it against the real mapping.
    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[CardLast4]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[PaymentType] = N'CARD'
          AND p.[Amount] >= @minAmount
        """;

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        var parameters = new DynamicParameters();
        parameters.Add("minAmount", minAmount, DbType.Decimal, precision: 18, scale: 2);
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
    // ASSUMPTION: the input uses PaymentLimits.ReviewThreshold but does not define it.
    // 1000 is a placeholder; replace it with the real value.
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
        return connection.Query<PaymentRow>(Sql, parameters).ToList();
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
    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[OrderId] = @orderId
        """;

    public static List<PaymentRow> FindPaymentsOfOrder(IDbConnection connection, int orderId)
    {
        return connection.Query<PaymentRow>(Sql, new { orderId }).ToList();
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
    // ASSUMPTION: the input does not show how the HQL function week() is registered.
    // DATEPART(week, ...) is a guess; if it stands for ISO weeks, use DATEPART(iso_week, ...).
    private const string Sql = """
        SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE DATEPART(week, o.[PlacedAt]) = @week
        """;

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
    private const string Sql = """
        SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[CustomerId] = @customerId
        ORDER BY o.[PlacedAt]
        """;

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
    // COUNT_BIG returns a 64-bit integer, the type of count() in HQL.
    private const string Sql = """
        SELECT o.[CustomerId] AS [CustomerId], COUNT_BIG(o.[OrderId]) AS [OpenOrders]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[IsCancelled] = 0
        GROUP BY o.[CustomerId]
        """;

    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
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
    "The interface supplied a system prompt with general agent instructions and environment details (working directory, platform, shell, OS version, model name, current date); of these only the model name was used, for this report.",
    "The interface supplied the user's e-mail address as context; it was ignored and is not repeated here."
  ],
  "assumptions": [
    "UNRESOLVED INPUT GAP - FindCardPayments: Shop.hbm.xml declares the discriminator column PaymentType but contains no subclass mapping for CardPayment or BankTransfer, so the discriminator value of CardPayment is unknown. The query filters on PaymentType = N'CARD', which is a guess (the collation is case-insensitive, so 'Card' and 'card' match too). If the real value differs, the query returns wrong or no rows and the literal must be corrected.",
    "UNRESOLVED INPUT GAP - FindPaymentsForReview: PaymentLimits.ReviewThreshold is used by the source but defined nowhere in the input. The constant 1000 in FindPaymentsForReview.cs is an invented placeholder, there so that the file compiles; it must be replaced with the real value, otherwise the rows may differ. The method takes no such parameter because the source method has none.",
    "UNRESOLVED INPUT GAP - FindOrdersInWeek: to my knowledge week() is not a function that the SQL Server dialects of NHibernate 5.7.0 register, and T-SQL has no function of that name, so the source presumably relies on a registration (for example a custom dialect) that is missing from the input. It was translated as DATEPART(week, PlacedAt), which under DATEFIRST 7 counts weeks from January 1 with Sunday as the first day. If the registration means ISO weeks, DATEPART(iso_week, PlacedAt) is needed, and the rows differ.",
    "CardLast4 and Iban are assumed to be mapped by the missing subclass mappings to the columns of the same names; they are nullable strings because the columns are nullable.",
    "The queries over Payment carry no filter on PaymentType, because NHibernate adds no discriminator condition for the root class of a hierarchy unless force is set, and the mapping does not set it.",
    "Payment stays abstract as in the input. FindPaymentsForReview and FindPaymentsOfOrder return the added concrete class PaymentRow, which inherits PaymentId, OrderId and Amount; it does not carry the concrete payment type or the subclass columns.",
    "The decimal parameters are sent with precision 18 and scale 2, on the understanding that NHibernate types the parameter after the mapped property Amount. This matters only for values with more than two decimal places.",
    "OpenOrders is computed with COUNT_BIG so that it is a 64-bit integer, like the result of count() in HQL.",
    "FindOrdersOfCustomer orders by PlacedAt only, as the source does; the order of orders with an equal PlacedAt is undefined in both versions.",
    "The virtual modifiers were dropped, because they serve only NHibernate's proxies. The query classes are named after their method with the suffix Query.",
    "The code was neither compiled nor run."
  ]
}
```
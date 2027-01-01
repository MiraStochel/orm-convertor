FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

// Table: [{{schema}}].[ShopCustomers]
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

// Table: [{{schema}}].[ShopOrders]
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

// Table: [{{schema}}].[Payments], discriminator column [PaymentType]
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

// Table: [{{schema}}].[Payments]
public class CardPayment : Payment
{
    public string? CardLast4 { get; set; }
}
```

FILE: BankTransfer.cs | CSharpEntity
```csharp
namespace Shop;

// Table: [{{schema}}].[Payments]
public class BankTransfer : Payment
{
    public string? Iban { get; set; }
}
```

FILE: PaymentRow.cs | CSharpEntity
```csharp
namespace Shop;

// Concrete row class for queries over the abstract class Payment,
// which Dapper cannot instantiate. It carries the members of Payment.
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
    // ASSUMPTION: the input has no subclass mapping for CardPayment, so its
    // discriminator value is not known. The subquery infers it from the data:
    // a PaymentType counts as a card type if some row of that type has a
    // CardLast4 and no Iban. Once the real value is known, replace the IN
    // condition with p.[PaymentType] = <value>.
    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[CardLast4]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[PaymentType] IN (
                SELECT c.[PaymentType]
                FROM [{{schema}}].[Payments] AS c
                WHERE c.[CardLast4] IS NOT NULL
                  AND c.[Iban] IS NULL)
          AND p.[Amount] >= @minAmount
        """;

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
        => connection.Query<CardPayment>(Sql, new { minAmount }).AsList();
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
    // UNRESOLVED: PaymentLimits.ReviewThreshold is not part of the input, so its
    // value is not known. 500 is a guess without support in the input; replace
    // it with the real value before this query is used.
    private const decimal ReviewThreshold = 500m;

    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[Amount] >= @limit
        """;

    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
        => connection.Query<PaymentRow>(Sql, new { limit = ReviewThreshold }).AsList();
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
        => connection.Query<PaymentRow>(Sql, new { orderId }).AsList();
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
    // ASSUMPTION: the input does not define the HQL function week(). It is taken
    // as the ISO 8601 week, which does not depend on DATEFIRST.
    private const string Sql = """
        SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE DATEPART(iso_week, o.[PlacedAt]) = @week
        """;

    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
        => connection.Query<ShopOrder>(Sql, new { week }).AsList();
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
        => connection.Query<ShopOrder>(Sql, new { customerId }).AsList();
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
    // COUNT_BIG: the HQL count() yields a 64-bit integer.
    private const string Sql = """
        SELECT o.[CustomerId] AS [CustomerId], COUNT_BIG(o.[OrderId]) AS [OpenOrders]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[IsCancelled] = 0
        GROUP BY o.[CustomerId]
        """;

    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
        => connection.Query<dynamic>(Sql).AsList();
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction on how to state time estimates; it has no bearing on the translation and was not used."
  ],
  "assumptions": [
    "MISSING INPUT, STILL UNRESOLVED - FindPaymentsForReview: the class PaymentLimits is not in the input, so the value of ReviewThreshold is unknown. The check showed that the earlier placeholder 1000 returns other rows, but not what the right value is. I replaced it with 500, which is again only a guess: nothing in the input or in the check supports this number, and the query must be expected to return wrong rows until the constant ReviewThreshold in FindPaymentsForReview.cs is set to the value of PaymentLimits.ReviewThreshold.",
    "MISSING INPUT, INFERRED FROM THE DATA - FindCardPayments: Shop.hbm.xml contains no subclass mapping for CardPayment or BankTransfer, so the discriminator value of CardPayment is unknown; the check showed that 'Card' returns other rows. Instead of guessing another literal, the query takes as card types all PaymentType values that occur on a row with a CardLast4 and without an Iban. This also returns card payments whose own CardLast4 is NULL. It returns wrong rows if no stored card payment has a CardLast4, or if a row of another payment type has a CardLast4 and no Iban. When the real value is known, compare PaymentType with it directly.",
    "MISSING INPUT, GUESSED MEANING - FindOrdersInWeek: the input does not define the HQL function week(), and to my knowledge NHibernate's SQL Server dialects do not register it, so the source presumably relies on a custom dialect or function registration that was not supplied. The check showed that DATEPART(week, PlacedAt) returns other rows, so I now use DATEPART(iso_week, PlacedAt), the most likely alternative. The registration itself should be consulted to confirm this.",
    "The properties CardPayment.CardLast4 and BankTransfer.Iban are assumed to map to the columns of the same names, since their subclass mappings are missing. Both are nullable strings because the columns are nullable.",
    "Payment stays abstract as in the input. Dapper cannot instantiate it, so FindPaymentsForReview and FindPaymentsOfOrder return PaymentRow, a concrete subclass with exactly the members of Payment (PaymentId, OrderId, Amount). The concrete subtype and the values of CardLast4 and Iban, which the NHibernate objects would carry, are not returned by these two queries.",
    "The queries over the root class Payment have no filter on PaymentType, because NHibernate adds no discriminator condition for the root of a hierarchy unless force is set. It is assumed that every stored PaymentType value belongs to a mapped subclass.",
    "FindOpenOrderCounts uses COUNT_BIG, so OpenOrders is a 64-bit integer like the result of count() in HQL.",
    "FindOrdersOfCustomer orders only by PlacedAt, as the source does; the order of rows with equal PlacedAt is undefined in both versions.",
    "The virtual modifiers were dropped because Dapper uses no proxies. ShopCustomer.Name is initialised to an empty string only to satisfy nullable reference types.",
    "Each query class is named after its method with the suffix Query, because a C# class cannot contain a method with its own name.",
    "I did not compile or run this version; the check described in the message applied to the previous answer, and the three changed queries have not been checked since."
  ]
}
```
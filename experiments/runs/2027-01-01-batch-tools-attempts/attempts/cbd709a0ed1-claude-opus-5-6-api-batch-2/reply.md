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
    // discriminator value is not known. Replace this with the real value.
    private const string CardDiscriminator = "Card";

    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[CardLast4]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[PaymentType] = @paymentType
          AND p.[Amount] >= @minAmount
        """;

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
        => connection.Query<CardPayment>(Sql, new { paymentType = CardDiscriminator, minAmount }).AsList();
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
    // ASSUMPTION: PaymentLimits.ReviewThreshold is not part of the input, so its
    // value is not known. 1000 is a placeholder; replace it with the real value.
    private const decimal ReviewThreshold = 1000m;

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
    // as DATEPART(week, ...), which follows DATEFIRST, and not as ISO_WEEK.
    private const string Sql = """
        SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE DATEPART(week, o.[PlacedAt]) = @week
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
  "contextUsed": [],
  "assumptions": [
    "MISSING INPUT, GUESSED VALUE - FindCardPayments: Shop.hbm.xml declares the discriminator column PaymentType but contains no subclass mapping for CardPayment or BankTransfer, so the discriminator value of CardPayment is unknown. I used 'Card' (case-insensitive under the stated collation). NHibernate's default, the full class name, seems unlikely because 'Shop.BankTransfer' has 17 characters and does not fit NVARCHAR(16). If the real value differs, the query returns wrong rows, probably none; correct the constant CardDiscriminator in FindCardPayments.cs.",
    "MISSING INPUT, PLACEHOLDER VALUE - FindPaymentsForReview: the class PaymentLimits is not in the input, so the value of ReviewThreshold is unknown. I used 1000 as a decimal; nothing in the input supports this number. Unless it happens to be right, the query can return wrong rows; correct the constant ReviewThreshold in FindPaymentsForReview.cs.",
    "MISSING INPUT, GUESSED MEANING - FindOrdersInWeek: the input does not define the HQL function week(), and to my knowledge NHibernate's SQL Server dialects do not register it, so the source presumably relies on a custom dialect or function registration that was not supplied. I translated it as DATEPART(week, PlacedAt), which depends on DATEFIRST (7 in the stated session). If the registration uses ISO weeks, replace it with DATEPART(iso_week, PlacedAt); the two give different week numbers in many years.",
    "The properties CardPayment.CardLast4 and BankTransfer.Iban are assumed to map to the columns of the same names, since their subclass mappings are missing. Both are nullable strings because the columns are nullable.",
    "Payment stays abstract as in the input. Dapper cannot instantiate it, so FindPaymentsForReview and FindPaymentsOfOrder return PaymentRow, a concrete subclass with exactly the members of Payment (PaymentId, OrderId, Amount). The concrete subtype and the values of CardLast4 and Iban, which the NHibernate objects would carry, are not returned by these two queries.",
    "The queries over the root class Payment have no filter on PaymentType, because NHibernate adds no discriminator condition for the root of a hierarchy unless force is set. It is assumed that every stored PaymentType value belongs to a mapped subclass; NHibernate would throw on an unknown value, while the translation returns the row.",
    "FindOpenOrderCounts uses COUNT_BIG, so OpenOrders is a 64-bit integer like the result of count() in HQL.",
    "FindOrdersOfCustomer orders only by PlacedAt, as the source does; the order of rows with equal PlacedAt is undefined in both versions.",
    "The virtual modifiers were dropped because Dapper uses no proxies. ShopCustomer.Name is initialised to an empty string only to satisfy nullable reference types.",
    "Each query class is named after its method with the suffix Query, because a C# class cannot contain a method with its own name.",
    "The code was not compiled or run."
  ]
}
```
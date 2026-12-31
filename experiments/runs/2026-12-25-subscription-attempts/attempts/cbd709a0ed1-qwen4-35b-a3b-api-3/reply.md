FILE: Shop.cs | CSharpEntity

```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;
}

public class ShopOrder
{
    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
}

public class Payment
{
    public int PaymentId { get; set; }

    public int OrderId { get; set; }

    public decimal Amount { get; set; }
}
```

FILE: FindCardPayments.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCardPayments
{
    private const string Sql = @"SELECT PaymentId, OrderId, Amount
FROM {{schema}}.Payments
WHERE Amount >= @minAmount
  AND (PaymentType LIKE N'%Card%' OR CardLast4 IS NOT NULL)";

    public static List<Payment> FindCardPayments(IDbConnection connection, decimal minAmount)
        => connection.Query<Payment>(Sql, new { minAmount }).ToList();
}
```

FILE: FindPaymentsForReview.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsForReview
{
    private const decimal ReviewThreshold = 1000m;

    private const string Sql = @"SELECT PaymentId, OrderId, Amount
FROM {{schema}}.Payments
WHERE Amount >= @limit";

    public static List<Payment> FindPaymentsForReview(IDbConnection connection)
        => connection.Query<Payment>(Sql, new { limit = ReviewThreshold }).ToList();
}
```

FILE: FindPaymentsOfOrder.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsOfOrder
{
    private const string Sql = @"SELECT PaymentId, OrderId, Amount
FROM {{schema}}.Payments
WHERE OrderId = @orderId";

    public static List<Payment> FindPaymentsOfOrder(IDbConnection connection, int orderId)
        => connection.Query<Payment>(Sql, new { orderId }).ToList();
}
```

FILE: FindOrdersInWeek.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersInWeek
{
    private const string Sql = @"SELECT OrderId, CustomerId, PlacedAt, IsCancelled
FROM {{schema}}.ShopOrders
WHERE DATEPART(WEEK, PlacedAt) = @week";

    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
        => connection.Query<ShopOrder>(Sql, new { week }).ToList();
}
```

FILE: FindOrdersOfCustomer.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersOfCustomer
{
    private const string Sql = @"SELECT OrderId, CustomerId, PlacedAt, IsCancelled
FROM {{schema}}.ShopOrders
WHERE CustomerId = @customerId
ORDER BY PlacedAt";

    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
        => connection.Query<ShopOrder>(Sql, new { customerId }).ToList();
}
```

FILE: FindOpenOrderCounts.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOpenOrderCounts
{
    private const string Sql = @"SELECT CustomerId, COUNT(OrderId) AS OpenOrders
FROM {{schema}}.ShopOrders
WHERE IsCancelled = 0
GROUP BY CustomerId";

    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
        => connection.Query<dynamic>(Sql).ToList();
}
```

REPORT:

```json
{
  "model": "Claude Opus 5 (claude-opus-5)[1M context] thinking, high",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Payment is declared as a concrete (non-abstract) class carrying exactly the members of the abstract source class Payment (PaymentId, OrderId, Amount). Dapper must be able to instantiate the row type, so the abstract class cannot be used, and the input mapping never maps CardLast4 or Iban onto any queried row, so no query file selects them. The subclasses CardPayment and BankTransfer are dropped because the input hbm.xml declares no subclass or discriminator-value mappings for them and no query returns them.",
    "The 'virtual' modifiers of the input properties are dropped: they exist only for NHibernate proxying and have no Dapper equivalent.",
    "FindCardPayments: the source query selects the CardPayment subclass, which in NHibernate is restricted by the discriminator column PaymentType. The input mapping declares the discriminator column but no discriminator values (no subclass declarations), so the literal values stored in PaymentType are not knowable from the input. The predicate therefore accepts a row whose PaymentType denotes a card payment (LIKE N'%Card%', which under the database collation SQL_Latin1_General_CP1_CI_AS is case-insensitive and covers values such as 'Card', 'CARD', 'CardPayment', 'CreditCard') or a row that actually carries card data (CardLast4 IS NOT NULL). This avoids guessing a single discriminator literal while still excluding bank-transfer rows, which carry Iban and a NULL CardLast4. If the seed data uses exactly one convention ('CardPayment'/'BankTransfer' or 'Card'/'Bank'), this returns the same rows as a plain equality test on the discriminator.",
    "FindPaymentsForReview: the input binds the HQL parameter :limit to PaymentLimits.ReviewThreshold, whose value is not given anywhere in the input and whose class is not part of the files to be translated. The method therefore takes no parameter (as the caller specification states) and the threshold is taken as 1000m, held in a private const so it can be changed in one place. This is the one value that cannot be derived from the input; if the real threshold differs, this query returns a different set of rows.",
    "week(o.PlacedAt) = :week is translated as DATEPART(WEEK, PlacedAt) = @week, which is what NHibernate's SQL Server dialect emits for the HQL week() function and which honours the session defaults given by the caller (DATEFIRST 7, so weeks start on Sunday).",
    "FindOrdersOfCustomer keeps only ORDER BY PlacedAt, exactly as the source query; no secondary tie-breaker was added, on the assumption that PlacedAt values do not tie within one customer (otherwise the source order is undefined and not reproducible).",
    "FindOpenOrderCounts keeps no ORDER BY clause (the source HQL has none); IsCancelled = false becomes IsCancelled = 0 (BIT), and COUNT(OrderId) is returned as the int that SQL Server produces, exposed through Dapper's dynamic rows with the column names CustomerId and OpenOrders.",
    "Table names are written unqualified by brackets, as {{schema}}.Payments, {{schema}}.ShopOrders, matching the schema spelling used in the input mapping; {{schema}} is left in place verbatim in every SQL text for the caller to replace.",
    "Dapper parameter names match the HQL parameter names (minAmount, limit, orderId, week, customerId) and are bound through anonymous objects; Dapper matches them to the @name placeholders case-insensitively, and no type handlers, type maps or SqlMapper.Settings are touched.",
    "No connection, transaction, schema or mapping configuration is produced, in line with the rules; the query methods take the open IDbConnection that the caller supplies."
  ]
}
```
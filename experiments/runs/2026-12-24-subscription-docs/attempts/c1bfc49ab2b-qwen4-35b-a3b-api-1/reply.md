FILE: Shop.cs | CSharpEntity
```csharp
using System;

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

public class CardPayment : Payment
{
    public string? CardLast4 { get; set; }
}

public class BankTransfer : Payment
{
    public string? Iban { get; set; }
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
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
        => connection.Query<CardPayment>(@"
SELECT [PaymentId], [OrderId], [Amount], [CardLast4]
FROM {{schema}}.[Payments]
WHERE [Amount] >= @minAmount
  AND ([PaymentType] = N'CardPayment' OR [CardLast4] IS NOT NULL)",
            new { minAmount }).ToList();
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
    public static List<Payment> FindPaymentsForReview(IDbConnection connection)
        => connection.Query<Payment>(@"
SELECT [PaymentId], [OrderId], [Amount]
FROM {{schema}}.[Payments]
WHERE [Amount] >= 1000.00").ToList();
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
    public static List<Payment> FindPaymentsOfOrder(IDbConnection connection, int orderId)
        => connection.Query<Payment>(@"
SELECT [PaymentId], [OrderId], [Amount]
FROM {{schema}}.[Payments]
WHERE [OrderId] = @orderId",
            new { orderId }).ToList();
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
    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
        => connection.Query<ShopOrder>(@"
SELECT [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
FROM {{schema}}.[ShopOrders]
WHERE DATEPART(WEEK, [PlacedAt]) = @week",
            new { week }).ToList();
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
    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
        => connection.Query<ShopOrder>(@"
SELECT [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
FROM {{schema}}.[ShopOrders]
WHERE [CustomerId] = @customerId
ORDER BY [PlacedAt]",
            new { customerId }).ToList();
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
    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
        => connection.Query(@"
SELECT [CustomerId], COUNT([OrderId]) AS [OpenOrders]
FROM {{schema}}.[ShopOrders]
WHERE [IsCancelled] = 0
GROUP BY [CustomerId]").ToList();
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the serving interface does not report an exact version string",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Payment was abstract in the input. Dapper must instantiate the type it materializes, so Payment is translated as a concrete plain class carrying exactly its members (PaymentId, OrderId, Amount) and is the row type of FindPaymentsForReview and FindPaymentsOfOrder. The subclasses CardPayment and BankTransfer are kept (concrete, inheriting from Payment) and map the same {{schema}}.[Payments] table, so CardPayment is the row type of FindCardPayments.",
    "Dapper has no discriminator support, so the type filter NHibernate applied through <discriminator column=\"PaymentType\"> has to be written into the SQL. The input declares no discriminator values, so the stored values are unknown; FindCardPayments therefore selects card rows with [PaymentType] = N'CardPayment' (NHibernate's default discriminator value, the entity name) OR [CardLast4] IS NOT NULL. Either test alone identifies the card rows for a consistent seed; the disjunction only over-selects if a non-card row carries a card number.",
    "PaymentLimits.ReviewThreshold is referenced by the input but is not defined in any input file, and FindPaymentsForReview takes no parameter, so the threshold had to be baked into the SQL text. The literal 1000.00 was chosen; it must be replaced by the real constant value if it differs. The HQL parameter :limit disappears with it.",
    "week(o.PlacedAt) = :week was translated as DATEPART(WEEK, [PlacedAt]) = @week, the T-SQL rendering of the HQL week() function for SQL Server, which under the stated session (us_english, DATEFIRST 7) matches the week numbering the source would have used.",
    "No ORDER BY was added to the queries whose HQL had none (FindCardPayments, FindPaymentsForReview, FindPaymentsOfOrder, FindOpenOrderCounts). FindOrdersOfCustomer keeps only ORDER BY [PlacedAt], as in the source; no tie-breaking column was added.",
    "FindOpenOrderCounts returns untyped rows via connection.Query; COUNT([OrderId]) is an int in T-SQL, so the Dapper rows carry CustomerId (int) and OpenOrders (int). [IsCancelled] = 0 is the BIT rendering of IsCancelled = false.",
    "The remaining parameter names are kept verbatim (minAmount, orderId, week, customerId) and are passed as an anonymous object; the caller's types (decimal, int, int, int) are used unchanged.",
    "The 'virtual' modifiers and NHibernate property accessors are dropped, since Dapper needs plain public properties. Because the caller compiles with nullable reference types, NOT NULL string columns use '= null!;' and the nullable columns (CardLast4 CHAR(4), Iban VARCHAR(34)) are 'string?'.",
    "Each query file holds one public static class named after its method with a 'Query' suffix, because the input's repository classes are replaced by static methods and class names must be unique in the single assembly; method names and their parameters are unchanged.",
    "Every table reference is schema-qualified with {{schema}} and bracket-quoted; the placeholders stay in the SQL strings and are replaced by the caller. No table is created, altered or dropped.",
    "ShopCustomer and BankTransfer are mapped although no query returns them, so that every class and table of the input is covered.",
    "Nothing is configured: Dapper runs with its defaults, the given open Microsoft.Data.SqlClient.SqlConnection is used as-is, no transaction is begun, and the command timeout stays with the caller."
  ]
}
```
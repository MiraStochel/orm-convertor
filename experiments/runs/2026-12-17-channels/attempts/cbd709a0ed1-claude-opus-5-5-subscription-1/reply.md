FILE: Shop.cs | CSharpEntity
```csharp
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
using System.Data;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        const string sql = @"
SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[CardLast4]
FROM [{{schema}}].[Payments] AS p
WHERE p.[PaymentType] = N'Shop.CardPayment'
  AND p.[Amount] >= @minAmount;";

        return connection.Query<CardPayment>(sql, new { minAmount }).ToList();
    }
}
```

FILE: FindPaymentsForReview.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
    // Stands in for PaymentLimits.ReviewThreshold, which the input references but does not define.
    // Replace the default with the real threshold of the application.
    public static decimal ReviewThreshold { get; set; } = 1000m;

    public static List<Payment> FindPaymentsForReview(IDbConnection connection)
    {
        const string sql = @"
SELECT p.[PaymentId], p.[OrderId], p.[Amount]
FROM [{{schema}}].[Payments] AS p
WHERE p.[Amount] >= @limit;";

        return connection.Query<Payment>(sql, new { limit = ReviewThreshold }).ToList();
    }
}
```

FILE: FindPaymentsOfOrder.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsOfOrderQuery
{
    public static List<Payment> FindPaymentsOfOrder(IDbConnection connection, int orderId)
    {
        const string sql = @"
SELECT p.[PaymentId], p.[OrderId], p.[Amount]
FROM [{{schema}}].[Payments] AS p
WHERE p.[OrderId] = @orderId;";

        return connection.Query<Payment>(sql, new { orderId }).ToList();
    }
}
```

FILE: FindOrdersInWeek.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersInWeekQuery
{
    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
    {
        const string sql = @"
SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
FROM [{{schema}}].[ShopOrders] AS o
WHERE DATEPART(week, o.[PlacedAt]) = @week;";

        return connection.Query<ShopOrder>(sql, new { week }).ToList();
    }
}
```

FILE: FindOrdersOfCustomer.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersOfCustomerQuery
{
    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = @"
SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
FROM [{{schema}}].[ShopOrders] AS o
WHERE o.[CustomerId] = @customerId
ORDER BY o.[PlacedAt] ASC;";

        return connection.Query<ShopOrder>(sql, new { customerId }).ToList();
    }
}
```

FILE: FindOpenOrderCounts.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOpenOrderCountsQuery
{
    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
    {
        const string sql = @"
SELECT o.[CustomerId] AS [CustomerId], COUNT_BIG(o.[OrderId]) AS [OpenOrders]
FROM [{{schema}}].[ShopOrders] AS o
WHERE o.[IsCancelled] = 0
GROUP BY o.[CustomerId];";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached the user's account e-mail address as context. It was not used, and its value is not repeated here.",
    "The interface supplied environment details: working directory, operating system, shell, current date, and a note that it runs on the Claude Agent SDK. None of these were used."
  ],
  "assumptions": [
    "General principle: wherever the NHibernate source actually returns rows, the translation returns the same rows. Where the source as given cannot return rows because it throws or does not compile, the translation implements the evident intent. Each such case is listed below.",
    "The mapping has no <subclass> elements for CardPayment and BankTransfer. In NHibernate, 'from CardPayment' therefore fails with 'CardPayment is not mapped', so FindCardPayments never returns rows in the source. The translation selects the rows whose PaymentType equals N'Shop.CardPayment'. That is the default discriminator value NHibernate would give an unmapped-value subclass, which is the fully qualified class name. If the real data uses another value, change that literal.",
    "The default discriminator value 'Shop.BankTransfer' has 17 characters and does not fit NVARCHAR(16). BankTransfer is not used by any query and is kept only as an entity class.",
    "Payment is abstract in the input, and Dapper cannot instantiate an abstract class. Payment is therefore made a concrete class, and FindPaymentsForReview and FindPaymentsOfOrder return List<Payment>. The 'virtual' modifiers were dropped because they are only needed for NHibernate proxies.",
    "In the source, hydrating any Payment row would fail. The discriminator lookup finds no matching subclass, or the class is abstract and cannot be instantiated. The source therefore succeeds only when no row matches, and then it returns an empty list. The translation also returns an empty list in that case. When rows match, it returns them with PaymentId, OrderId and Amount. Following NHibernate's behaviour for a root class without force=\"true\", no discriminator filter is applied.",
    "PaymentLimits.ReviewThreshold is referenced by the input but defined nowhere, so the input does not compile. It is replaced by the public settable static property FindPaymentsForReviewQuery.ReviewThreshold. Its default of 1000m is an arbitrary placeholder; set it to the real threshold. It is bound to the SQL parameter @limit, which is the name the source uses.",
    "As far as I know, the HQL function week() is not registered by the NHibernate SQL Server dialects. It would be passed through as week(...), which SQL Server rejects, so the source FindOrdersInWeek fails. The translation uses DATEPART(week, PlacedAt), which is SQL Server's own week number. That value counts from week 1 on 1 January and depends on the session's DATEFIRST setting; with the us_english default, weeks start on Sunday.",
    "In HQL, count() returns Int64. COUNT_BIG is therefore used so that OpenOrders comes back as long, as in the source's object[]. CustomerId is int. The HQL literal 'false' is rendered as 0.",
    "FindOrdersOfCustomer keeps the source's ordering, ORDER BY PlacedAt ascending, and adds no tie-breaker. The SQL has the same shape as the SQL NHibernate generates, so rows with equal PlacedAt keep the same unspecified order.",
    "The query classes are named <MethodName>Query because C# forbids a member having the same name as its enclosing type.",
    "Nullable reference types: Name is non-nullable and initialised to string.Empty. CardLast4 and Iban are string? because their columns are NULL-able. CHAR(4) values are returned with their padding, as they are in NHibernate.",
    "The entity file relies on the implicit using System for DateTime. The query files declare 'using System.Data;' and 'using Dapper;'. The SQL text is plain, not interpolated, so {{schema}} stays literal and is replaced before compilation."
  ]
}
```
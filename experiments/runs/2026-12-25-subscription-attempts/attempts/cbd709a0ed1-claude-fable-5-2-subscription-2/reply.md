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

// Concrete row class for the queries over the abstract Payment hierarchy:
// it carries exactly the members of Payment (PaymentId, OrderId, Amount).
public class PaymentRow : Payment
{
}
```

FILE: FindCardPayments.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    // ASSUMPTION: the input does not contain the subclass mapping of CardPayment, so its
    // discriminator value is unknown. The predicate accepts every PaymentType that contains
    // "Card" (case-insensitive under the database collation), e.g. 'Card', 'CARD',
    // 'CardPayment' or NHibernate's default 'Shop.CardPayment'.
    // The CAST reproduces the decimal(18,2) parameter NHibernate binds for Amount.
    private const string Sql =
        "SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[CardLast4] " +
        "FROM [{{schema}}].[Payments] AS p " +
        "WHERE p.[PaymentType] LIKE N'%Card%' " +
        "AND p.[Amount] >= CAST(@minAmount AS DECIMAL(18, 2))";

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
        => connection.Query<CardPayment>(Sql, new { minAmount }).AsList();
}
```

FILE: FindPaymentsForReview.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
    // ASSUMPTION: the source binds PaymentLimits.ReviewThreshold, a member that is not part
    // of the input. Its real value is unknown; 1000 is a placeholder that has to be replaced
    // with the value of the source application.
    private const decimal ReviewThreshold = 1000m;

    private const string Sql =
        "SELECT p.[PaymentId], p.[OrderId], p.[Amount] " +
        "FROM [{{schema}}].[Payments] AS p " +
        "WHERE p.[Amount] >= CAST(@limit AS DECIMAL(18, 2))";

    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
        => connection.Query<PaymentRow>(Sql, new { limit = ReviewThreshold }).AsList();
}
```

FILE: FindPaymentsOfOrder.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsOfOrderQuery
{
    private const string Sql =
        "SELECT p.[PaymentId], p.[OrderId], p.[Amount] " +
        "FROM [{{schema}}].[Payments] AS p " +
        "WHERE p.[OrderId] = @orderId";

    public static List<PaymentRow> FindPaymentsOfOrder(IDbConnection connection, int orderId)
        => connection.Query<PaymentRow>(Sql, new { orderId }).AsList();
}
```

FILE: FindOrdersInWeek.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersInWeekQuery
{
    // ASSUMPTION: "week" is not an HQL function that NHibernate registers for SQL Server;
    // the source must get it from a dialect customisation that is not part of the input.
    // It is taken to mean DATEPART(week, ...) (US week numbering under DATEFIRST 7).
    private const string Sql =
        "SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled] " +
        "FROM [{{schema}}].[ShopOrders] AS o " +
        "WHERE DATEPART(week, o.[PlacedAt]) = @week";

    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
        => connection.Query<ShopOrder>(Sql, new { week }).AsList();
}
```

FILE: FindOrdersOfCustomer.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersOfCustomerQuery
{
    private const string Sql =
        "SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled] " +
        "FROM [{{schema}}].[ShopOrders] AS o " +
        "WHERE o.[CustomerId] = @customerId " +
        "ORDER BY o.[PlacedAt]";

    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
        => connection.Query<ShopOrder>(Sql, new { customerId }).AsList();
}
```

FILE: FindOpenOrderCounts.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOpenOrderCountsQuery
{
    // NHibernate types HQL count(...) as Int64, so the count is returned as BIGINT (long).
    private const string Sql =
        "SELECT o.[CustomerId] AS [CustomerId], COUNT_BIG(o.[OrderId]) AS [OpenOrders] " +
        "FROM [{{schema}}].[ShopOrders] AS o " +
        "WHERE o.[IsCancelled] = 0 " +
        "GROUP BY o.[CustomerId]";

    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
        => connection.Query(Sql).AsList();
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "An automatically attached context note from the interface carrying the user's account e-mail address; it was ignored and is not used anywhere in the translation.",
    "An environment description from the interface (working directory, operating system, shell, current date, model identity); only the model identity was used, for the 'model' field of this report."
  ],
  "assumptions": [
    "MISSING INPUT - discriminator values: Shop.hbm.xml maps Payment with a discriminator column PaymentType but contains no <subclass> mapping for CardPayment or BankTransfer, so their discriminator values are not known. As given, 'from CardPayment' would not even be a mapped entity; I assume the subclasses are mapped elsewhere. FindCardPayments therefore filters with PaymentType LIKE N'%Card%' (case-insensitive under the stated collation), which covers 'Card', 'CARD', 'CardPayment' and NHibernate's default value 'Shop.CardPayment'. If the real discriminator value of CardPayment does not contain 'card', or the value of another subclass does, this predicate must be replaced with PaymentType = N'<real value>'.",
    "MISSING INPUT - PaymentLimits.ReviewThreshold: the class PaymentLimits is not part of the input, so the value bound to :limit in FindPaymentsForReview is unknown. I used a placeholder constant of 1000 inside the query class (private, so it cannot collide with a PaymentLimits class). The rows of FindPaymentsForReview match the source only if the real threshold is 1000; otherwise the constant must be changed.",
    "MISSING INPUT - week(): NHibernate 5.x registers no HQL function 'week' for its SQL Server dialects, and SQL Server has no WEEK() function, so the source can only work with a dialect customisation that is not shown. I assumed it means DATEPART(week, PlacedAt), i.e. US week numbering under the session's DATEFIRST 7 / us_english. If the source registers ISO weeks, DATEPART(iso_week, ...) must be used instead.",
    "Polymorphic queries 'from Payment' (FindPaymentsForReview, FindPaymentsOfOrder): NHibernate adds no discriminator filter for the root class of a single-table hierarchy, so the SQL has none either. I assume every row of Payments carries a discriminator value that the source maps.",
    "Payment stays abstract as in the input; because Dapper cannot materialise an abstract class, the two Payment queries return List<PaymentRow>, where PaymentRow is a concrete class derived from Payment with exactly its members (PaymentId, OrderId, Amount) and no subclass columns.",
    "Decimal parameters: NHibernate binds :minAmount and :limit with the mapped type of Amount, decimal(18,2), and Microsoft.Data.SqlClient rounds the value to that scale by default. The SQL reproduces this with CAST(@p AS DECIMAL(18,2)). This is from my memory of NHibernate and SqlClient behaviour; it changes nothing for values with at most two decimals. It assumes the source runs on Microsoft.Data.SqlClient with default switches (rounding, not truncation).",
    "FindOpenOrderCounts: NHibernate types HQL count() as Int64, so OpenOrders is returned with COUNT_BIG as a 64-bit integer (long); CustomerId is a 32-bit integer. The HQL literal false is translated to 0.",
    "FindOrdersOfCustomer orders by PlacedAt only, exactly like the source; no tie-breaker was added, so rows with an identical PlacedAt are in the same server-chosen order as in the source query, and I assume the test data has no such ties or does not depend on them.",
    "The 'virtual' modifiers required by NHibernate proxies were dropped. Nullable columns (CardLast4, Iban) are typed string?; Name is a non-nullable string initialised to an empty string. CardLast4 is CHAR(4) and is returned as stored, without trimming, as NHibernate does.",
    "The static classes are named <MethodName>Query because a C# class cannot contain a member with its own name. The queries set no command timeout and open no transaction; they use the connection as given.",
    "The schema placeholder is written in plain (non-interpolated) string literals as a bracketed identifier, on the assumption that it is replaced textually before compilation."
  ]
}
```
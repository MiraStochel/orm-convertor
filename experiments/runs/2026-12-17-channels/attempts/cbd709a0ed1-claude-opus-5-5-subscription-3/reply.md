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
    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[CardLast4]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[PaymentType] = N'Shop.CardPayment'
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
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
    // Stand-in for PaymentLimits.ReviewThreshold, which is not part of the input.
    private const decimal ReviewThreshold = 1000m;

    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[Amount] >= @limit
        """;

    public static List<Payment> FindPaymentsForReview(IDbConnection connection)
    {
        var parameters = new DynamicParameters();
        parameters.Add("limit", ReviewThreshold, DbType.Decimal, precision: 18, scale: 2);
        return connection.Query<Payment>(Sql, parameters).ToList();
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
    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[OrderId] = @orderId
        """;

    public static List<Payment> FindPaymentsOfOrder(IDbConnection connection, int orderId)
    {
        return connection.Query<Payment>(Sql, new { orderId }).ToList();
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
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersOfCustomerQuery
{
    private const string Sql = """
        SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[CustomerId] = @customerId
        ORDER BY o.[PlacedAt], o.[OrderId]
        """;

    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        return connection.Query<ShopOrder>(Sql, new { customerId }).ToList();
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
    private const string Sql = """
        SELECT o.[CustomerId] AS [CustomerId], COUNT_BIG(o.[OrderId]) AS [OpenOrders]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[IsCancelled] = 0
        GROUP BY o.[CustomerId]
        """;

    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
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
    "The interface attached a 'userEmail' context entry (the user's email address). It was ignored and is not reproduced here.",
    "The interface supplied environment information in the system prompt (working directory, platform/OS, shell, current date, model name). It was ignored for the translation; only the model name was used, to fill in this report."
  ],
  "assumptions": [
    "The hbm.xml maps only the abstract Payment and has no <subclass> elements for CardPayment or BankTransfer. As written, NHibernate would fail 'from CardPayment' with 'CardPayment is not mapped'. Any Payment row loaded by 'from Payment' would raise a WrongClassException or an instantiation error. I translated the evident intent: a single-table hierarchy discriminated by PaymentType.",
    "CardPayment rows are those with PaymentType = N'Shop.CardPayment'. This is NHibernate's default discriminator value for a subclass mapped without an explicit discriminator-value: the fully qualified class name, and it fits NVARCHAR(16). If the real data uses other values, such as 'Card', this literal must change.",
    "FindCardPayments selects CardLast4 into CardPayment.CardLast4, as the entity declares it. The given mapping does not map that column.",
    "FindPaymentsForReview and FindPaymentsOfOrder filter on no discriminator, because NHibernate's polymorphic query on the root of a single-table hierarchy adds no discriminator condition. They return only the Payment members: PaymentId, OrderId and Amount.",
    "Payment is no longer abstract, because Dapper cannot materialize an abstract class. It serves as the row class for FindPaymentsForReview and FindPaymentsOfOrder. CardPayment and BankTransfer still derive from it.",
    "PaymentLimits.ReviewThreshold is not part of the input, and its value is unknown. I used a private constant of 1000m in FindPaymentsForReviewQuery; replace it with the application's real value.",
    "Each decimal parameter is bound as DbType.Decimal with precision 18 and scale 2. NHibernate infers the parameter type from the compared property, Amount Decimal(18,2), and SqlClientDriver sets precision and scale, so rounding or truncation of the parameter value behaves the same.",
    "To my knowledge, NHibernate's MsSql dialects register no HQL 'week' function. The source would pass 'week(...)' through unchanged, and SQL Server would reject it. I translated it as DATEPART(week, PlacedAt), which depends on the session's @@DATEFIRST (the default US setting is Sunday as first day, and January 1 falls in week 1).",
    "HQL count() on the MsSql dialects renders as count_big and returns Int64. I used COUNT_BIG, so OpenOrders is a long.",
    "The HQL literal 'false' on the BIT column becomes 0.",
    "FindOrdersOfCustomer orders by PlacedAt, with OrderId as a deterministic tie-breaker. The source leaves the order of equal PlacedAt values undefined.",
    "Non-nullable string columns are non-nullable string properties initialised to string.Empty. The nullable columns CardLast4 (CHAR(4), returned padded as stored) and Iban are string?.",
    "Each query lives in a static class named '<Method>Query', because C# forbids a member with the same name as its enclosing type. The method names and parameter names are unchanged.",
    "All entity classes are in one file, Shop.cs, as in the input."
  ]
}
```
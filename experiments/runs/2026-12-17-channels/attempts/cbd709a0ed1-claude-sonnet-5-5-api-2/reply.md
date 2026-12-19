FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = "";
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

// Concrete row class carrying the members of the abstract Payment,
// used by the queries that return polymorphic Payment rows.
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
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        const string sql =
            "SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[CardLast4] " +
            "FROM [{{schema}}].[Payments] p " +
            "WHERE p.[PaymentType] IN (N'CardPayment', N'Shop.CardPayment') AND p.[Amount] >= @minAmount";
        return connection.Query<CardPayment>(sql, new { minAmount }).ToList();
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
    // PaymentLimits.ReviewThreshold is not part of the input; its value is assumed (see report).
    private const decimal ReviewThreshold = 1000m;

    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
    {
        const string sql =
            "SELECT p.[PaymentId], p.[OrderId], p.[Amount] " +
            "FROM [{{schema}}].[Payments] p " +
            "WHERE p.[Amount] >= @limit";
        return connection.Query<PaymentRow>(sql, new { limit = ReviewThreshold }).ToList();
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
    public static List<PaymentRow> FindPaymentsOfOrder(IDbConnection connection, int orderId)
    {
        const string sql =
            "SELECT p.[PaymentId], p.[OrderId], p.[Amount] " +
            "FROM [{{schema}}].[Payments] p " +
            "WHERE p.[OrderId] = @orderId";
        return connection.Query<PaymentRow>(sql, new { orderId }).ToList();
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
    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
    {
        const string sql =
            "SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled] " +
            "FROM [{{schema}}].[ShopOrders] o " +
            "WHERE DATEPART(week, o.[PlacedAt]) = @week";
        return connection.Query<ShopOrder>(sql, new { week }).ToList();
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
    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql =
            "SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled] " +
            "FROM [{{schema}}].[ShopOrders] o " +
            "WHERE o.[CustomerId] = @customerId " +
            "ORDER BY o.[PlacedAt], o.[OrderId]";
        return connection.Query<ShopOrder>(sql, new { customerId }).ToList();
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
    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
    {
        const string sql =
            "SELECT o.[CustomerId] AS CustomerId, COUNT(o.[OrderId]) AS OpenOrders " +
            "FROM [{{schema}}].[ShopOrders] o " +
            "WHERE o.[IsCancelled] = 0 " +
            "GROUP BY o.[CustomerId]";
        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic), Claude model; exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "PaymentLimits.ReviewThreshold is used by the input but its definition is not part of it. I assumed the value 1000 and put it as a private const decimal in FindPaymentsForReviewQuery. If the real value differs, that constant must be changed; FindPaymentsForReview will return different rows until it is.",
    "The input mapping declares the discriminator column PaymentType but maps no subclasses and no discriminator values, so the real values are unknown. For CardPayment I assumed PaymentType is 'CardPayment' or 'Shop.CardPayment' (the NHibernate default is the entity name) and filter with IN over both. If the data uses another value such as 'Card', FindCardPayments will miss rows.",
    "FindPaymentsForReview and FindPaymentsOfOrder select all Payments rows regardless of PaymentType, as a polymorphic query on the root class would. They return PaymentRow, a concrete class derived from the abstract Payment, because Dapper cannot instantiate an abstract class. PaymentRow carries only PaymentId, OrderId and Amount.",
    "BankTransfer is translated as an entity class (Iban) but no query uses it.",
    "week() in HQL is translated to DATEPART(week, PlacedAt), which is what the NHibernate SQL Server dialect generates. The result depends on the session's DATEFIRST setting in the same way as the source.",
    "The HQL 'IsCancelled = false' became 'IsCancelled = 0'.",
    "FindOrdersOfCustomer orders by PlacedAt and then by OrderId as a deterministic tie-breaker; the source only orders by PlacedAt, so the order of ties is undefined there.",
    "Nullable reference types: ShopCustomer.Name is initialised to an empty string; CardLast4 and Iban are string? because their columns are nullable.",
    "COUNT returns int in SQL Server, so OpenOrders arrives as Int32 in the dynamic rows. CustomerId is an int.",
    "Each query file holds one static class named <MethodName>Query with the method named like the source method. Entity classes use plain auto-properties without the virtual keyword.",
    "The schema placeholder {{schema}} is written in every SQL text inside ordinary (non-interpolated) C# string literals."
  ]
}
```
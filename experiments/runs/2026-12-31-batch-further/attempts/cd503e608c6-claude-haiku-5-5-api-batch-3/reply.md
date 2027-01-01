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

public class PaymentRow
{
    public int PaymentId { get; set; }
    public int OrderId { get; set; }
    public decimal Amount { get; set; }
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
    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[CardLast4]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[PaymentType] = N'Shop.CardPayment'
          AND p.[Amount] >= @minAmount
        """;

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
        => connection.Query<CardPayment>(Sql, new { minAmount }).ToList();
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
    // Placeholder: must be set to the value of PaymentLimits.ReviewThreshold of the source.
    private const decimal ReviewThreshold = 100.00m;

    private const string Sql = """
        SELECT p.[PaymentId], p.[OrderId], p.[Amount]
        FROM [{{schema}}].[Payments] AS p
        WHERE p.[PaymentType] IN (N'Shop.CardPayment', N'Shop.BankTransfer')
          AND p.[Amount] >= @limit
        """;

    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
        => connection.Query<PaymentRow>(Sql, new { limit = ReviewThreshold }).ToList();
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
        WHERE p.[PaymentType] IN (N'Shop.CardPayment', N'Shop.BankTransfer')
          AND p.[OrderId] = @orderId
        """;

    public static List<PaymentRow> FindPaymentsOfOrder(IDbConnection connection, int orderId)
        => connection.Query<PaymentRow>(Sql, new { orderId }).ToList();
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
    private const string Sql = """
        SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE DATEPART(ISO_WEEK, o.[PlacedAt]) = @week
        """;

    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
        => connection.Query<ShopOrder>(Sql, new { week }).ToList();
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
        => connection.Query<ShopOrder>(Sql, new { customerId }).ToList();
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
    private const string Sql = """
        SELECT o.[CustomerId], COUNT_BIG(o.[OrderId]) AS [OpenOrders]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[IsCancelled] = 0
        GROUP BY o.[CustomerId]
        """;

    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
        => connection.Query<dynamic>(Sql).ToList();
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "PaymentLimits.ReviewThreshold is not defined in the input. Its value is unknown; FindPaymentsForReview.cs carries a placeholder constant ReviewThreshold = 100.00m that must be replaced with the real value of the source before the rows can be compared.",
    "The hbm mapping gives no discriminator-value for CardPayment and BankTransfer. I assumed NHibernate's default, the full class name, so the discriminator values are 'Shop.CardPayment' and 'Shop.BankTransfer'. 'Shop.CardPayment' (16 characters) fits NVARCHAR(16); 'Shop.BankTransfer' (17 characters) does not fit, so with ANSI_WARNINGS on no row can carry that value, and the filter matches it only in that sense.",
    "Polymorphic queries on the abstract Payment (FindPaymentsForReview, FindPaymentsOfOrder) filter PaymentType IN ('Shop.CardPayment', 'Shop.BankTransfer'), the concrete discriminator values, since Payment itself is abstract. FindCardPayments filters PaymentType = 'Shop.CardPayment'.",
    "FindPaymentsForReview and FindPaymentsOfOrder return the row class PaymentRow, which carries the members of Payment (PaymentId, OrderId, Amount) and not PaymentType, CardLast4 or Iban.",
    "HQL week(o.PlacedAt) is translated as DATEPART(ISO_WEEK, PlacedAt), the function that NHibernate's SQL Server dialect emits for week. This is independent of the DATEFIRST setting of the session.",
    "HQL count returns Int64 in NHibernate, so the translation uses COUNT_BIG, which returns bigint and yields long values in Dapper, to keep the value types of OpenOrders equal to the source.",
    "The HQL boolean literal false is translated as the BIT value 0.",
    "The public virtual modifiers of the NHibernate entities are dropped, since the classes are now plain. Payment remains abstract, and CardPayment and BankTransfer keep inheriting from Payment as in the input.",
    "The entity properties are typed after the columns: CardLast4 and Iban are nullable strings, while NOT NULL columns map to non-nullable types. Name is initialised to string.Empty to avoid nullable warnings.",
    "FindOrdersOfCustomer orders by PlacedAt only, as in the source. Ties on PlacedAt have no defined order in either version, so the in-order comparison can differ only for tied rows.",
    "FindCardPayments and FindOrdersInWeek have no ORDER BY, as in the source; their rows are compared as sets.",
    "FindOpenOrderCounts returns List<dynamic> rows created by Dapper with the columns CustomerId and OpenOrders from the SQL aliases.",
    "Query methods without source parameters take no parameter object. The caller's command timeout and connection settings are not changed by the translation.",
    "Each query class is named after its method with the suffix Query, because each file holds one static class with one method. The file names follow the method names with the extension .cs.",
    "The schema placeholder {{schema}} is written as the schema of every table in the SQL text and in no other place."
  ]
}
```
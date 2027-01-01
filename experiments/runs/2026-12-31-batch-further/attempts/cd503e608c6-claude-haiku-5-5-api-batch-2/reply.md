FILE: Shop.cs | CSharpEntity
```csharp
using System;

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
    private const string Sql = @"
SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[CardLast4]
FROM [{{schema}}].[Payments] AS p
WHERE p.[PaymentType] = N'Shop.CardPayment'
  AND p.[Amount] >= @minAmount";

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        var parameters = new DynamicParameters();
        parameters.Add("minAmount", minAmount, DbType.Decimal, precision: (byte)18, scale: (byte)2);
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
    private const string Sql = @"
SELECT p.[PaymentId], p.[OrderId], p.[Amount]
FROM [{{schema}}].[Payments] AS p
WHERE p.[Amount] >= @limit";

    internal static class PaymentLimits
    {
        // Placeholder: the value of PaymentLimits.ReviewThreshold is not part of the input.
        // Replace 0m with the real threshold before use.
        public const decimal ReviewThreshold = 0m;
    }

    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
    {
        var parameters = new DynamicParameters();
        parameters.Add("limit", PaymentLimits.ReviewThreshold, DbType.Decimal, precision: (byte)18, scale: (byte)2);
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
    private const string Sql = @"
SELECT p.[PaymentId], p.[OrderId], p.[Amount]
FROM [{{schema}}].[Payments] AS p
WHERE p.[OrderId] = @orderId";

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
    private const string Sql = @"
SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
FROM [{{schema}}].[ShopOrders] AS o
WHERE DATEPART(ISO_WEEK, o.[PlacedAt]) = @week";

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
    private const string Sql = @"
SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
FROM [{{schema}}].[ShopOrders] AS o
WHERE o.[CustomerId] = @customerId
ORDER BY o.[PlacedAt], o.[OrderId]";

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
    private const string Sql = @"
SELECT o.[CustomerId], CAST(COUNT(o.[OrderId]) AS BIGINT) AS [OpenOrders]
FROM [{{schema}}].[ShopOrders] AS o
WHERE o.[IsCancelled] = 0
GROUP BY o.[CustomerId]";

    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
        => connection.Query(Sql).ToList();
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no Dapper counterpart and is not translated as a file. Its table, column, key and discriminator facts are carried by the SQL texts and the entity classes. The repository files are not translated as classes, per the rules; their queries are translated as one query file each.",
    "CardPayment and BankTransfer are not mapped as <subclass> elements in Shop.hbm.xml. The translation assumes the NHibernate default discriminator value for the subclass, which is the full entity name 'Shop.CardPayment' (16 characters, which fits NVARCHAR(16)). If the source's discriminator values differ, FindCardPayments will still differ.",
    "'Shop.BankTransfer' is 17 characters and does not fit PaymentType NVARCHAR(16), so BankTransfer rows cannot be stored with the default discriminator. No query filters on it. BankTransfer exists only as an entity class.",
    "FindPaymentsForReview uses PaymentLimits.ReviewThreshold, which is not defined anywhere in the input and whose value cannot be determined from the input. The translation keeps the parameterless signature and defines a nested placeholder constant PaymentLimits.ReviewThreshold = 0m inside FindPaymentsForReviewQuery. This is not the source's value. The real threshold must be substituted; until then this query is expected to differ from the source.",
    "Decimal parameters (minAmount, limit) are passed through Dapper's DynamicParameters with DbType.Decimal, precision 18 and scale 2, matching the Amount column DECIMAL(18,2). This avoids relying on SqlClient inferring the scale of a decimal parameter bound through Dapper's default DbType handling.",
    "The polymorphic queries on Payment (FindPaymentsForReview, FindPaymentsOfOrder) read all rows of the Payments table, whatever their PaymentType, and return PaymentRow carrying PaymentId, OrderId and Amount, the members of Payment.",
    "HQL week(o.PlacedAt) is translated as DATEPART(ISO_WEEK, PlacedAt). The assumption is that NHibernate's SQL Server 'week' function renders the ISO week, not DATEPART(week), which depends on DATEFIRST (7 here). This is a changed assumption from the previous translation, which used DATEPART(week) and was found to differ from the source.",
    "HQL count() returns Int64 in NHibernate, so OpenOrders is CAST to BIGINT, and the dynamic rows carry a 64-bit OpenOrders value.",
    "The HQL 'IsCancelled = false' is translated as 'IsCancelled = 0' (BIT).",
    "FindOrdersOfCustomer adds OrderId as a secondary sort key after PlacedAt, so that ties have a deterministic order. The source has only 'order by PlacedAt'. If the source yields ties in another order, the in-order comparison may differ.",
    "The unordered queries (FindCardPayments, FindPaymentsForReview, FindPaymentsOfOrder, FindOrdersInWeek, FindOpenOrderCounts) have no ORDER BY, as in the source.",
    "Each query class is named <Method>Query because a class cannot have the same name as its method inside it. Each query file has exactly one public static class with one public static method.",
    "Entity classes drop 'virtual' and are plain classes. Non-nullable strings are initialised to string.Empty to avoid nullable warnings. CHAR(4) and VARCHAR(34) NULL columns are typed string?. CardPayment and BankTransfer inherit from Payment, so Dapper maps the inherited properties.",
    "The SQL texts use the literal placeholder {{schema}} in every table reference, to be replaced before compilation. The CHAR(4) padding of CardLast4 is left as the database returns it.",
    "The discriminator value is a literal in the SQL text rather than a parameter, because it is a fixed value of the mapping."
  ]
}
```
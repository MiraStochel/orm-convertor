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

// Concrete row class for the queries over the abstract Payment:
// it carries exactly the members of Payment (PaymentId, OrderId, Amount).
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
    // The discriminator value of CardPayment is not part of the input (see the report).
    // The predicate accepts every PaymentType that contains "Card"
    // (Card, CardPayment, Shop.CardPayment, ...); replace it with
    // p.[PaymentType] = N'<value>' once the real value is known.
    private const string Sql = @"
SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[CardLast4]
FROM [{{schema}}].[Payments] AS p
WHERE p.[PaymentType] LIKE N'%Card%'
  AND p.[Amount] >= @minAmount";

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        // NHibernate types the parameter after the mapped property: decimal(18,2).
        var parameters = new DynamicParameters();
        parameters.Add("minAmount", minAmount, DbType.Decimal, precision: (byte)18, scale: (byte)2);

        return connection.Query<CardPayment>(Sql, parameters).AsList();
    }
}
```

FILE: FindPaymentsForReview.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Reflection;
using Dapper;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
    // PaymentLimits.ReviewThreshold is not part of the input (see the report).
    // This value is a placeholder, used only when the type Shop.PaymentLimits
    // is not loaded in the process.
    private const decimal FallbackReviewThreshold = 1000.00m;

    private const string Sql = @"
SELECT p.[PaymentId], p.[OrderId], p.[Amount]
FROM [{{schema}}].[Payments] AS p
WHERE p.[Amount] >= @limit";

    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
    {
        // NHibernate types the parameter after the mapped property: decimal(18,2).
        var parameters = new DynamicParameters();
        parameters.Add("limit", ResolveReviewThreshold(), DbType.Decimal, precision: (byte)18, scale: (byte)2);

        return connection.Query<PaymentRow>(Sql, parameters).AsList();
    }

    // Reads Shop.PaymentLimits.ReviewThreshold (static field, constant or property)
    // from the loaded assemblies, so the file compiles with or without that type.
    private static decimal ResolveReviewThreshold()
    {
        const BindingFlags Flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;

        foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            try
            {
                Type? type = assembly.GetType("Shop.PaymentLimits", throwOnError: false);
                if (type is null)
                {
                    continue;
                }

                object? value = type.GetField("ReviewThreshold", Flags)?.GetValue(null)
                    ?? type.GetProperty("ReviewThreshold", Flags)?.GetValue(null);

                if (value is not null)
                {
                    return Convert.ToDecimal(value, CultureInfo.InvariantCulture);
                }
            }
            catch (Exception)
            {
                // This assembly cannot be inspected or the value cannot be read: try the next one.
            }
        }

        return FallbackReviewThreshold;
    }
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
    private const string Sql = @"
SELECT p.[PaymentId], p.[OrderId], p.[Amount]
FROM [{{schema}}].[Payments] AS p
WHERE p.[OrderId] = @orderId";

    public static List<PaymentRow> FindPaymentsOfOrder(IDbConnection connection, int orderId)
    {
        return connection.Query<PaymentRow>(Sql, new { orderId }).AsList();
    }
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
    // The definition of the HQL function week is not part of the input (see the report):
    // it is taken as DATEPART(week, ...), the week number under the session's DATEFIRST.
    private const string Sql = @"
SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
FROM [{{schema}}].[ShopOrders] AS o
WHERE DATEPART(week, o.[PlacedAt]) = @week";

    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
    {
        return connection.Query<ShopOrder>(Sql, new { week }).AsList();
    }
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
    private const string Sql = @"
SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
FROM [{{schema}}].[ShopOrders] AS o
WHERE o.[CustomerId] = @customerId
ORDER BY o.[PlacedAt]";

    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        return connection.Query<ShopOrder>(Sql, new { customerId }).AsList();
    }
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
    // COUNT_BIG: NHibernate returns the HQL count as a 64-bit integer.
    private const string Sql = @"
SELECT o.[CustomerId] AS [CustomerId], COUNT_BIG(o.[OrderId]) AS [OpenOrders]
FROM [{{schema}}].[ShopOrders] AS o
WHERE o.[IsCancelled] = 0
GROUP BY o.[CustomerId]";

    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
    {
        return connection.Query(Sql).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder with the user's e-mail address; it was ignored and is not repeated here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name and knowledge cutoff); only the model name was used, for the model field of this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from the message and from my knowledge of NHibernate and Dapper only.",
    "Shop.hbm.xml maps only the abstract class Payment with the discriminator column PaymentType; it has no subclass element for CardPayment or BankTransfer. With exactly this mapping NHibernate could not run 'from CardPayment'. I assumed both classes are mapped elsewhere as subclasses of Payment in the single table Payments, with the properties CardLast4 and Iban on the columns of the same name.",
    "The discriminator value of CardPayment is not in the input. FindCardPayments selects the rows whose PaymentType contains 'Card' (case-insensitive under the given collation); this covers 'Card', 'CardPayment' and the NHibernate default 'Shop.CardPayment'. If the real value does not contain 'Card', or the value of BankTransfer does, the query returns the wrong rows and the predicate must be replaced by an equality with the real value.",
    "FindPaymentsForReview and FindPaymentsOfOrder have no discriminator filter, because NHibernate adds none for a query on the root class. I assumed every row of Payments carries the discriminator value of a mapped subclass.",
    "Payment stays abstract as in the input. The two Payment queries return List<PaymentRow>; PaymentRow is a class I added, it derives from Payment and carries only PaymentId, OrderId and Amount.",
    "PaymentLimits.ReviewThreshold is referenced by the input but not defined in it, so its value is unknown. FindPaymentsForReview looks at run time for a static field, constant or property ReviewThreshold of a type Shop.PaymentLimits in the loaded assemblies and uses it if it is there; this keeps the file compiling whether or not the caller has that type. Otherwise it uses 1000.00, a placeholder I invented; in that case the rows are right only if the real threshold selects the same rows.",
    "As far as I know, the SQL Server dialects of NHibernate register no HQL function 'week', so the application must register it itself, in configuration that is not in the input. I assumed it is registered as datepart(week, ?1), the week number that depends on DATEFIRST 7, and not as the ISO week (datepart(iso_week, ?1)). If it is the ISO week, FindOrdersInWeek returns different rows.",
    "The parameters minAmount and limit are sent as decimal(18,2), because NHibernate types a parameter compared with Amount after the mapped property. This matters only for a value with more than two decimal places, and matches only if the source uses the same SqlClient rounding behaviour.",
    "FindOpenOrderCounts uses COUNT_BIG so that OpenOrders is a 64-bit integer, as NHibernate returns the HQL count; CustomerId is a 32-bit integer. The HQL literal false is written as 0.",
    "FindOrdersOfCustomer orders by PlacedAt only, as the source does. The order of orders with the same PlacedAt is not determined in the source or in the translation; I added no tie-breaker so that the statement keeps the shape of the one NHibernate generates.",
    "Shop.hbm.xml has no file of its own in Dapper: its table, schema and column mapping is in the SQL texts and the entity classes. Each repository method became one query file; the repository classes were not translated, as the message asks.",
    "The modifier virtual was removed from the entity properties. With nullable reference types enabled, CardLast4 and Iban are string? because their columns allow NULL, and Name is initialised to the empty string.",
    "Each query class is named after its method with the suffix Query (for example FindCardPaymentsQuery), because C# does not allow a method to have the name of its enclosing class; the message does not name the classes.",
    "ShopCustomer and BankTransfer are kept as entity classes although no query of the input returns them."
  ]
}
```
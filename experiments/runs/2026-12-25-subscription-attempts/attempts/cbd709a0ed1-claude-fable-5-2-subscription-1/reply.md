FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

// Row of [{{schema}}].[ShopCustomers].
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
}

// Row of [{{schema}}].[ShopOrders].
public class ShopOrder
{
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

// Common columns of [{{schema}}].[Payments] (single-table hierarchy, discriminator column PaymentType).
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

// Concrete row of [{{schema}}].[Payments] for the polymorphic queries on the abstract Payment:
// it carries the members of Payment plus the discriminator and the subclass columns.
public class PaymentRow : Payment
{
    public string PaymentType { get; set; } = string.Empty;
    public string? CardLast4 { get; set; }
    public string? Iban { get; set; }
}
```

FILE: FindCardPaymentsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        // ASSUMPTION: the input does not contain the <subclass> mapping of CardPayment, so its
        // discriminator value is unknown. The candidates accepted here are a short name, the class
        // name and NHibernate's default (the full class name). Replace the list with the real value.
        const string sql = """
            SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[CardLast4]
            FROM [{{schema}}].[Payments] AS p
            WHERE p.[PaymentType] IN (N'Card', N'CardPayment', N'Shop.CardPayment')
              AND p.[Amount] >= @minAmount
            """;

        // NHibernate binds the parameter with the mapped type of Amount, decimal(18,2).
        var parameters = new DynamicParameters();
        parameters.Add("minAmount", minAmount, DbType.Decimal, precision: (byte)18, scale: (byte)2);

        return connection.Query<CardPayment>(sql, parameters).AsList();
    }
}
```

FILE: FindPaymentsForReviewQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
    // ASSUMPTION: the source reads PaymentLimits.ReviewThreshold, which the input does not define.
    // 1000.00 is a placeholder; replace it with the real constant.
    private const decimal ReviewThreshold = 1000.00m;

    public static List<Payment> FindPaymentsForReview(IDbConnection connection)
    {
        const string sql = """
            SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[PaymentType], p.[CardLast4], p.[Iban]
            FROM [{{schema}}].[Payments] AS p
            WHERE p.[Amount] >= @limit
            """;

        // NHibernate binds the parameter with the mapped type of Amount, decimal(18,2).
        var parameters = new DynamicParameters();
        parameters.Add("limit", ReviewThreshold, DbType.Decimal, precision: (byte)18, scale: (byte)2);

        return new List<Payment>(connection.Query<PaymentRow>(sql, parameters));
    }
}
```

FILE: FindPaymentsOfOrderQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsOfOrderQuery
{
    public static List<Payment> FindPaymentsOfOrder(IDbConnection connection, int orderId)
    {
        const string sql = """
            SELECT p.[PaymentId], p.[OrderId], p.[Amount], p.[PaymentType], p.[CardLast4], p.[Iban]
            FROM [{{schema}}].[Payments] AS p
            WHERE p.[OrderId] = @orderId
            """;

        return new List<Payment>(connection.Query<PaymentRow>(sql, new { orderId }));
    }
}
```

FILE: FindOrdersInWeekQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersInWeekQuery
{
    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
    {
        // ASSUMPTION: "week" is not an HQL function of NHibernate's SQL Server dialects, so the
        // input does not define what it means. It is taken as datepart(week, ?1): the T-SQL week
        // number under DATEFIRST 7, not the ISO week.
        const string sql = """
            SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE DATEPART(week, o.[PlacedAt]) = @week
            """;

        return connection.Query<ShopOrder>(sql, new { week }).AsList();
    }
}
```

FILE: FindOrdersOfCustomerQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersOfCustomerQuery
{
    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = """
            SELECT o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE o.[CustomerId] = @customerId
            ORDER BY o.[PlacedAt]
            """;

        return connection.Query<ShopOrder>(sql, new { customerId }).AsList();
    }
}
```

FILE: FindOpenOrderCountsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOpenOrderCountsQuery
{
    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
    {
        // HQL count() yields Int64 in NHibernate, so COUNT_BIG keeps OpenOrders a 64-bit integer.
        const string sql = """
            SELECT o.[CustomerId] AS [CustomerId], COUNT_BIG(o.[OrderId]) AS [OpenOrders]
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE o.[IsCancelled] = 0
            GROUP BY o.[CustomerId]
            """;

        return connection.Query(sql).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface's system prompt: agent identity, model name and ID, knowledge cutoff, current date, working directory, platform, shell and OS details, and file-handling notes. Ignored for the translation; only the model name was used, to fill the 'model' field.",
    "An automatically attached context note with the user's e-mail address. Ignored; the value is not reproduced here."
  ],
  "assumptions": [
    "UNDETERMINED - FindCardPayments: Shop.hbm.xml maps only the abstract Payment with a discriminator column; the <subclass> mappings of CardPayment and BankTransfer, and so their discriminator values, are not in the input. As given, 'from CardPayment' would fail in NHibernate (CardPayment is not mapped). I assumed the subclasses are mapped in a file not shown. Because the value is unknown, the query accepts PaymentType IN ('Card', 'CardPayment', 'Shop.CardPayment'): a short name, the class name and NHibernate's default (the full class name). The comparison is case-insensitive under the stated collation. This is a guess and must be replaced with the real discriminator value.",
    "I assumed CardPayment.CardLast4 maps to the column CardLast4 and BankTransfer.Iban to the column Iban, since their property mappings are also missing.",
    "UNDETERMINED - FindPaymentsForReview: the source reads PaymentLimits.ReviewThreshold, which the input does not define. I used the placeholder 1000.00 as a private constant in the query class; it must be replaced with the real value. I did not declare a PaymentLimits type, to avoid clashing with one the application may already have.",
    "UNDETERMINED - FindOrdersInWeek: 'week' is, to my knowledge, not an HQL function registered by NHibernate 5.7's SQL Server dialects; unregistered, it would be passed to SQL Server as week(...), which is not valid T-SQL. I assumed a custom dialect registration equivalent to datepart(week, ?1), that is DATEPART(week, PlacedAt) under DATEFIRST 7. If the source means the ISO week, replace it with DATEPART(iso_week, ...).",
    "FindPaymentsForReview and FindPaymentsOfOrder return List<Payment> whose elements are PaymentRow, a concrete class I added that derives from the abstract Payment. It carries PaymentId, OrderId and Amount plus PaymentType, CardLast4 and Iban. Rows are not materialised as CardPayment or BankTransfer because that would depend on the unknown discriminator values.",
    "The two polymorphic queries carry no discriminator filter, because NHibernate adds none when querying the root class without force='true'. NHibernate would throw WrongClassException for a row with an unmapped discriminator value; the translation returns such rows instead.",
    "The decimal parameters minAmount and limit are sent as decimal(18,2). From memory, NHibernate types an HQL parameter after the mapped property it is compared with (Amount, precision 18, scale 2), so SqlClient adjusts a value with more than two decimals to scale 2; DynamicParameters reproduces this. If NHibernate in fact sends a wider decimal, results differ only for a minAmount with more than two decimal places.",
    "FindOpenOrderCounts uses COUNT_BIG so that OpenOrders is a 64-bit integer, as HQL count() returns Int64 in NHibernate (from memory, its SQL Server dialect also renders count as count_big). CustomerId is a 32-bit integer. Row order is unspecified, as in the source.",
    "FindOrdersOfCustomer orders by PlacedAt only, exactly as the source; rows with equal PlacedAt have no defined order in either version.",
    "I assumed a stock NHibernate configuration: a SQL Server dialect, no filters, no 'where' attribute, no interceptors and no other mapping files that change these queries.",
    "Shop.hbm.xml has no Dapper counterpart file; its content is carried by the entity classes in Shop.cs and by the SQL texts. PaymentRepository.cs and OrderRepository.cs are each split into one query file per method.",
    "Each query class is named <MethodName>Query, because a C# class cannot contain a member with its own name.",
    "The 'virtual' modifiers were dropped, since Dapper needs no proxies. Nullable annotations follow the column nullability: Name is non-null, CardLast4 and Iban are nullable.",
    "No tool, search or file access was used by me, and none was performed by the interface as far as I can tell."
  ]
}
```
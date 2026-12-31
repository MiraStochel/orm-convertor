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
    {
        const string sql = """
            SELECT p.PaymentId, p.OrderId, p.Amount, p.CardLast4
            FROM [{{schema}}].[Payments] AS p
            WHERE p.PaymentType = N'CardPayment'
              AND p.Amount >= @minAmount
            """;

        return connection.Query<CardPayment>(sql, new { minAmount }, commandTimeout: 120).ToList();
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
    public static List<Payment> FindPaymentsForReview(IDbConnection connection)
    {
        // Assumed value for PaymentLimits.ReviewThreshold, omitted from the input.
        const decimal limit = 1000.00m;

        const string sql = """
            SELECT p.PaymentId, p.OrderId, p.Amount
            FROM [{{schema}}].[Payments] AS p
            WHERE p.Amount >= @limit
            """;

        return connection.Query<Payment>(sql, new { limit }, commandTimeout: 120).ToList();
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
    public static List<Payment> FindPaymentsOfOrder(IDbConnection connection, int orderId)
    {
        const string sql = """
            SELECT p.PaymentId, p.OrderId, p.Amount
            FROM [{{schema}}].[Payments] AS p
            WHERE p.OrderId = @orderId
            """;

        return connection.Query<Payment>(sql, new { orderId }, commandTimeout: 120).ToList();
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
        const string sql = """
            SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE DATEPART(week, o.PlacedAt) = @week
            """;

        return connection.Query<ShopOrder>(sql, new { week }, commandTimeout: 120).ToList();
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
        const string sql = """
            SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE o.CustomerId = @customerId
            ORDER BY o.PlacedAt ASC
            """;

        return connection.Query<ShopOrder>(sql, new { customerId }, commandTimeout: 120).ToList();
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
        const string sql = """
            SELECT o.CustomerId AS CustomerId, COUNT_BIG(o.OrderId) AS OpenOrders
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE o.IsCancelled = 0
            GROUP BY o.CustomerId
            """;

        return connection.Query<dynamic>(sql, commandTimeout: 120).ToList();
    }
}
```
REPORT:
```json
{
  "model": "GPT-6 (Codex, exact revision unavailable)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied Codex instructions, a local skill catalog, workspace and project metadata, sandbox permissions, and prior command approvals. I ignored these as sources for the translation."
  ],
  "assumptions": [
    "The input omits PaymentLimits.ReviewThreshold. I used 1000.00m as a placeholder. FindPaymentsForReview can return different rows until the constant matches the application's actual threshold.",
    "Shop.hbm.xml declares Payment abstract and supplies no subclass mappings or discriminator values. I assumed CardPayment maps to PaymentType = N'CardPayment' and that every Payments row represents a mapped concrete subtype. The supplied mapping alone cannot establish which rows the source payment queries return.",
    "I made Payment concrete so Dapper can materialize the three shared members requested for FindPaymentsForReview and FindPaymentsOfOrder. I mapped CardLast4 and Iban as nullable strings according to the database columns.",
    "I assumed the source dialect translates week(PlacedAt) to SQL Server DATEPART(week, PlacedAt), which uses the supplied DATEFIRST 7 setting.",
    "I used COUNT_BIG to return the Int64 result expected from NHibernate HQL count.",
    "FindOrdersOfCustomer orders only by PlacedAt, as in the source. SQL Server can return tied timestamps in either order, so exact ordering among ties is unverified.",
    "The SQL statements carry the table and column mappings from Shop.hbm.xml. I did not compile or run the translation, as requested."
  ]
}
```
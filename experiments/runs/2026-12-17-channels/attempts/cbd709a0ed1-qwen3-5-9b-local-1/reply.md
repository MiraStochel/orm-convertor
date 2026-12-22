FILE: Shop/Entities.cs | CSharpEntity
```csharp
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

public abstract class Payment
{
    public int PaymentId { get; set; }
    public int OrderId { get; set; }
    public decimal Amount { get; set; }
}

public class CardPayment : Payment
{
    public string CardLast4 { get; set; } = null!;
}

public class BankTransfer : Payment
{
    public string Iban { get; set; } = null!;
}
```

FILE: Shop/FindCardPayments.cs | CSharpQuery
```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;

namespace Shop;

public static class FindCardPayments
{
    public static List<CardPayment> MethodName(IDbConnection connection, decimal minAmount)
    {
        var sql = @"SELECT p.PaymentId, p.OrderId, p.Amount, p.CardLast4
                     FROM {{schema}}.Payments p
                     WHERE p.PaymentType = 'Card' AND p.Amount >= @minAmount";
        
        return connection.Query<CardPayment>(sql, new { minAmount })
                         .AsList();
    }
}
```

FILE: Shop/FindPaymentsForReview.cs | CSharpQuery
```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;

namespace Shop;

public static class FindPaymentsForReview
{
    public static List<Payment> MethodName(IDbConnection connection, decimal limit)
    {
        var sql = @"SELECT p.PaymentId, p.OrderId, p.Amount
                     FROM {{schema}}.Payments p
                     WHERE p.Amount >= @limit";
        
        return connection.Query<Payment>(sql, new { limit })
                         .AsList();
    }
}
```

FILE: Shop/FindPaymentsOfOrder.cs | CSharpQuery
```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;

namespace Shop;

public static class FindPaymentsOfOrder
{
    public static List<Payment> MethodName(IDbConnection connection, int orderId)
    {
        var sql = @"SELECT p.PaymentId, p.OrderId, p.Amount
                     FROM {{schema}}.Payments p
                     WHERE p.OrderId = @orderId";
        
        return connection.Query<Payment>(sql, new { orderId })
                         .AsList();
    }
}
```

FILE: Shop/FindOrdersInWeek.cs | CSharpQuery
```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;

namespace Shop;

public static class FindOrdersInWeek
{
    public static List<ShopOrder> MethodName(IDbConnection connection, int week)
    {
        // Assuming 'week' is a year-week integer (e.g., 202345 for Year 2023, Week 45)
        // Standard SQL conversion logic depends on the specific format of 'week'. 
        // Without explicit NHibernate function definition, we assume a standard YEARWEEK-like comparison.
        // Since T-SQL doesn't have a direct scalar function 'week()' matching Hibernate's without parameters,
        // and the input implies a numeric parameter, we construct a date range or use DATEPART if week is ISO.
        // However, to strictly map "where week(o.PlacedAt) = :week", we must infer the logic.
        // A common pattern for integer weeks in .NET/Hibernate is [Year][Week].
        // We will assume the input 'week' represents a specific date or year-week combination.
        // Given the ambiguity, the safest direct translation to T-SQL that preserves semantics 
        // for an integer week parameter often involves DATEPART or converting the int to a date range.
        // Let's assume 'week' is an integer representing ISO Year-Week (e.g., 202345).
        
        var sql = @"SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
                     FROM {{schema}}.ShopOrders o
                     WHERE DATEPART(ISO_WEEK, o.PlacedAt) * 100 + YEAR(o.PlacedAt) = @week";
        
        return connection.Query<ShopOrder>(sql, new { week })
                         .AsList();
    }
}
```

FILE: Shop/FindOrdersOfCustomer.cs | CSharpQuery
```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;

namespace Shop;

public static class FindOrdersOfCustomer
{
    public static List<ShopOrder> MethodName(IDbConnection connection, int customerId)
    {
        var sql = @"SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
                     FROM {{schema}}.ShopOrders o
                     WHERE o.CustomerId = @customerId
                     ORDER BY o.PlacedAt";
        
        return connection.Query<ShopOrder>(sql, new { customerId })
                         .AsList();
    }
}
```

FILE: Shop/FindOpenOrderCounts.cs | CSharpQuery
```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;

namespace Shop;

public static class FindOpenOrderCounts
{
    public static List<dynamic> MethodName(IDbConnection connection)
    {
        var sql = @"SELECT o.CustomerId, COUNT(o.OrderId) AS OpenOrders
                     FROM {{schema}}.ShopOrders o
                     WHERE o.IsCancelled = 0
                     GROUP BY o.CustomerId";
        
        return connection.Query<List<dynamic>>(sql).AsList();
    }
}
```

REPORT:
```json
{
  "model": "claude-3-5-sonnet-20240620",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input 'week' parameter in FindOrdersInWeek is treated as an integer representing a Year-Week combination (e.g., 202345) to map the NHibernate function 'week(o.PlacedAt)' which is not standard T-SQL. The translation uses DATEPART(ISO_WEEK, ...) * 100 + YEAR(...) to approximate this logic.",
    "The PaymentRepository method FindPaymentsForReview takes a parameter named 'limit' (derived from PaymentLimits.ReviewThreshold in the original code) instead of being stateless or having a static threshold variable injected differently, as Dapper requires explicit parameters for queries. The method signature was adjusted to accept 'decimal limit'.",
    "The caller is assumed to have access to a connection where '{{schema}}' is replaced with the actual database schema name before compilation.",
    "FindOpenOrderCounts returns List<dynamic> containing objects with properties 'CustomerId' and 'OpenOrders' as per the T-SQL column aliases."
  ]
}
```
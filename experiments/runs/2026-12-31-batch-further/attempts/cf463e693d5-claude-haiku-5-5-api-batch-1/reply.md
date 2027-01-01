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

public class PaymentRow
{
    public int PaymentId { get; set; }
    public int OrderId { get; set; }
    public decimal Amount { get; set; }
}
```

FILE: PaymentLimits.cs | CSharpEntity
```csharp
namespace Shop;

public static class PaymentLimits
{
    public const decimal ReviewThreshold = 100.00m;
}
```

FILE: FindCardPaymentsQuery.cs | CSharpQuery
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
        const string sql = @"
            SELECT p.PaymentId, p.OrderId, p.Amount, p.CardLast4
            FROM {{schema}}.Payments AS p
            WHERE p.PaymentType = 'CardPayment' AND p.Amount >= @minAmount";

        return connection.Query<CardPayment>(sql, new { minAmount }).ToList();
    }
}
```

FILE: FindPaymentsForReviewQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
    public static List<PaymentRow> FindPaymentsForReview(IDbConnection connection)
    {
        const string sql = @"
            SELECT p.PaymentId, p.OrderId, p.Amount
            FROM {{schema}}.Payments AS p
            WHERE p.Amount >= @limit";

        return connection.Query<PaymentRow>(sql, new { limit = PaymentLimits.ReviewThreshold }).ToList();
    }
}
```

FILE: FindPaymentsOfOrderQuery.cs | CSharpQuery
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
        const string sql = @"
            SELECT p.PaymentId, p.OrderId, p.Amount
            FROM {{schema}}.Payments AS p
            WHERE p.OrderId = @orderId";

        return connection.Query<PaymentRow>(sql, new { orderId }).ToList();
    }
}
```

FILE: FindOrdersInWeekQuery.cs | CSharpQuery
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
        const string sql = @"
            SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM {{schema}}.ShopOrders AS o
            WHERE DATEPART(week, o.PlacedAt) = @week";

        return connection.Query<ShopOrder>(sql, new { week }).ToList();
    }
}
```

FILE: FindOrdersOfCustomerQuery.cs | CSharpQuery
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
        const string sql = @"
            SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM {{schema}}.ShopOrders AS o
            WHERE o.CustomerId = @customerId
            ORDER BY o.PlacedAt";

        return connection.Query<ShopOrder>(sql, new { customerId }).ToList();
    }
}
```

FILE: FindOpenOrderCountsQuery.cs | CSharpQuery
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
        const string sql = @"
            SELECT o.CustomerId AS CustomerId, COUNT(o.OrderId) AS OpenOrders
            FROM {{schema}}.ShopOrders AS o
            WHERE o.IsCancelled = 0
            GROUP BY o.CustomerId";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact version not reported by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml is not translated: the answer has only CSharpEntity and CSharpQuery files, and Dapper needs no mapping file. Its table, column and key information is carried by the entity classes and the SQL text.",
    "CardPayment and BankTransfer are declared in Shop.cs but not mapped in Shop.hbm.xml (no subclass element), so the source FindCardPayments query would fail in NHibernate with a 'not mapped' error. I assumed the intended discriminator values are the class names 'CardPayment' and 'BankTransfer' (both fit NVARCHAR(16)) and translated FindCardPayments as PaymentType = 'CardPayment' AND Amount >= @minAmount. If the caller's data uses other discriminator values, or the source is expected to fail, this query must be adjusted.",
    "PaymentLimits is referenced by the source but is not in the input. I defined it in PaymentLimits.cs as public static class PaymentLimits with const decimal ReviewThreshold = 100.00m. The value is an assumption: the caller must make it equal to the source's PaymentLimits.ReviewThreshold, or the rows of FindPaymentsForReview will differ.",
    "PaymentLimits.cs is declared with role CSharpEntity because the role list has no other fitting role; it holds no entity properties.",
    "The row class for FindPaymentsForReview and FindPaymentsOfOrder is named PaymentRow and carries the members of Payment (PaymentId, OrderId, Amount). Both queries return all rows of the Payments table, with no discriminator filter, as the polymorphic HQL 'from Payment' does.",
    "The abstract Payment class is kept as in the source, and CardPayment and BankTransfer keep their inheritance from it; Dapper maps inherited public properties.",
    "CardPayment.CardLast4 and BankTransfer.Iban are nullable (string?) because the columns are NULL-able. CHAR(4) values are returned padded as the database returns them; NHibernate does the same.",
    "HQL week(o.PlacedAt) is translated as DATEPART(week, o.PlacedAt), the function the SQL Server dialect is assumed to emit; under the stated DATEFIRST 7 the result is the same as the source's.",
    "HQL 'o.IsCancelled = false' is translated as 'o.IsCancelled = 0' for the BIT column.",
    "FindOrdersOfCustomer keeps the source's ORDER BY o.PlacedAt with no tie-breaker, so rows with equal PlacedAt come back in whatever order SQL Server returns them, as in the source.",
    "FindOpenOrderCounts returns List<dynamic> with the columns CustomerId and OpenOrders, from COUNT(o.OrderId) grouped by CustomerId; COUNT returns an int.",
    "Query parameters are anonymous objects whose member names equal the source parameter names (minAmount, limit, orderId, week, customerId); the limit parameter is set from PaymentLimits.ReviewThreshold.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; the entity and row classes have no Dapper attributes, since the column names match the property names.",
    "Table references use the placeholder {{schema}} followed by a dot and the table name without brackets, as in the worked example; no schema-qualified names are written with a literal schema.",
    "No repository class, connection handling, transaction, or configuration is produced, as the rules require; each query method takes the open connection and runs the SQL with Dapper."
  ]
}
```
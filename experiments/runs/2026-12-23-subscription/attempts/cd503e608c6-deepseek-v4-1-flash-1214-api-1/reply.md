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

public static partial class PaymentRepository
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        const string sql = """
            SELECT [PaymentId], [OrderId], [Amount], [CardLast4]
            FROM [{{schema}}].[Payments]
            WHERE [PaymentType] = N'Shop.CardPayment'
              AND [Amount] >= @minAmount
            """;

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

public static partial class PaymentRepository
{
    public static List<Payment> FindPaymentsForReview(IDbConnection connection)
    {
        const string sql = """
            SELECT [PaymentId], [OrderId], [Amount]
            FROM [{{schema}}].[Payments]
            WHERE [PaymentType] IN (N'Shop.CardPayment', N'Shop.BankTransfer', N'Shop.BankTransfe')
              AND [Amount] >= @limit
            """;

        const decimal limit = 1000m;

        return connection.Query<Payment>(sql, new { limit }).ToList();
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

public static partial class PaymentRepository
{
    public static List<Payment> FindPaymentsOfOrder(IDbConnection connection, int orderId)
    {
        const string sql = """
            SELECT [PaymentId], [OrderId], [Amount]
            FROM [{{schema}}].[Payments]
            WHERE [PaymentType] IN (N'Shop.CardPayment', N'Shop.BankTransfer', N'Shop.BankTransfe')
              AND [OrderId] = @orderId
            """;

        return connection.Query<Payment>(sql, new { orderId }).ToList();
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

public static partial class OrderRepository
{
    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
    {
        const string sql = """
            SELECT [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
            FROM [{{schema}}].[ShopOrders]
            WHERE DATEPART(ISO_WEEK, [PlacedAt]) = @week
            """;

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

public static partial class OrderRepository
{
    public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = """
            SELECT [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
            FROM [{{schema}}].[ShopOrders]
            WHERE [CustomerId] = @customerId
            ORDER BY [PlacedAt]
            """;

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

public static partial class OrderRepository
{
    public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
    {
        const string sql = """
            SELECT [CustomerId],
                   CAST(COUNT([OrderId]) AS BIGINT) AS [OpenOrders]
            FROM [{{schema}}].[ShopOrders]
            WHERE [IsCancelled] = 0
            GROUP BY [CustomerId]
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "OpenAI GPT-5 (exact API build not exposed)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "PaymentLimits.ReviewThreshold is not defined in the supplied input; it was assumed to be 1000m.",
    "NHibernate's default discriminator value was taken to be the namespace-qualified entity name, so CardPayment rows use PaymentType = N'Shop.CardPayment'.",
    "Because Shop.BankTransfer is 17 characters while PaymentType is NVARCHAR(16), both N'Shop.BankTransfer' and its possible 16-character truncation N'Shop.BankTransfe' are accepted when filtering polymorphic Payment queries.",
    "Polymorphic Payment queries were restricted to the mapped discriminator values so that unmapped discriminator values are excluded.",
    "NHibernate's SQL Server week function was translated as DATEPART(ISO_WEEK, ...).",
    "Payment was made concrete because Dapper must materialize rows for queries declared to return Payment; subclass-only members are not selected for those queries.",
    "The grouped count is cast to BIGINT so the dynamic OpenOrders value has the Int64 type returned by NHibernate for count aggregates.",
    "Nullable database string columns CardLast4 and Iban are represented as nullable strings."
  ]
}
```
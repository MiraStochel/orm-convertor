FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }

    public string Name { get; set; }

}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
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

public class Payment
{
    public int PaymentId { get; set; }

    public int OrderId { get; set; }

    public decimal Amount { get; set; }

}
```

FILE: CardPayment.cs | CSharpEntity
```csharp
namespace Shop;

public class CardPayment
{
    public string CardLast4 { get; set; }

}
```

FILE: BankTransfer.cs | CSharpEntity
```csharp
namespace Shop;

public class BankTransfer
{
    public string Iban { get; set; }

}
```

FILE: FindPaymentsForReviewQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsForReviewQuery
{
public static List<Payment> FindPaymentsForReview(IDbConnection connection, decimal limit)
{
    return connection.Query<Payment>(
        """
        SELECT *
        FROM {{schema}}.Payments AS p
        WHERE p.Amount >= @limit
        """, new { limit }).ToList();
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT *
FROM {{schema}}.Payments AS p
WHERE p.Amount >= @limit
```

FILE: FindPaymentsOfOrderQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsOfOrderQuery
{
public static List<Payment> FindPaymentsOfOrder(IDbConnection connection, int orderId)
{
    return connection.Query<Payment>(
        """
        SELECT *
        FROM {{schema}}.Payments AS p
        WHERE p.OrderId = @orderId
        """, new { orderId }).ToList();
}
}
```

FILE: SqlQuery2.sql | SqlQuery
```sql
SELECT *
FROM {{schema}}.Payments AS p
WHERE p.OrderId = @orderId
```

FILE: FindOrdersOfCustomerQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersOfCustomerQuery
{
public static List<ShopOrder> FindOrdersOfCustomer(IDbConnection connection, int customerId)
{
    return connection.Query<ShopOrder>(
        """
        SELECT *
        FROM {{schema}}.ShopOrders AS o
        WHERE o.CustomerId = @customerId
        ORDER BY o.PlacedAt ASC
        """, new { customerId }).ToList();
}
}
```

FILE: SqlQuery3.sql | SqlQuery
```sql
SELECT *
FROM {{schema}}.ShopOrders AS o
WHERE o.CustomerId = @customerId
ORDER BY o.PlacedAt ASC
```

FILE: FindOpenOrderCountsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOpenOrderCountsQuery
{
public static List<dynamic> FindOpenOrderCounts(IDbConnection connection)
{
    return connection.Query(
        """
        SELECT o.CustomerId, COUNT(o.OrderId) AS OpenOrders
        FROM {{schema}}.ShopOrders AS o
        WHERE o.IsCancelled = 0
        GROUP BY o.CustomerId
        """).ToList();
}
}
```

FILE: SqlQuery4.sql | SqlQuery
```sql
SELECT o.CustomerId, COUNT(o.OrderId) AS OpenOrders
FROM {{schema}}.ShopOrders AS o
WHERE o.IsCancelled = 0
GROUP BY o.CustomerId
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Unused"
  ],
  "assumptions": [
    "Convention (unit PaymentRepository.cs, artifact CSharp): The class 'PaymentRepository' hands a query over to the framework in its member 'FindCardPayments', so it is read as the code around its queries and not as an entity.",
    "Convention (unit OrderRepository.cs, artifact CSharp): The class 'OrderRepository' hands a query over to the framework in its member 'FindOrdersInWeek', so it is read as the code around its queries and not as an entity.",
    "Loss (Payment, unit Shop.hbm.xml): The attribute abstract=\"true\" of <class> has no counterpart in the intermediate representation and was dropped (decision 048): it marks the class as the abstract root of a hierarchy, which the parser does not read at all (decision 030).",
    "Loss (Payment, unit Shop.hbm.xml): The parser reads only the flat class, so <discriminator> and everything it states are dropped (decision 030).",
    "Loss (CardPayment): The class CardPayment derives from Payment, which is an entity of this conversion, so the source maps a hierarchy over the two. The intermediate representation has no place for inheritance (decision 048), so both are translated as unrelated entities: what the base declares reaches the target on the base entity alone, and a target that would map the hierarchy by convention - one table for the whole hierarchy - is given nothing to map.",
    "Loss (BankTransfer): The class BankTransfer derives from Payment, which is an entity of this conversion, so the source maps a hierarchy over the two. The intermediate representation has no place for inheritance (decision 048), so both are translated as unrelated entities: what the base declares reaches the target on the base entity alone, and a target that would map the hierarchy by convention - one table for the whole hierarchy - is given nothing to map.",
    "Loss (ShopCustomer): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.CustomerId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.Name): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.CustomerId): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.Name): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.Name): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.CustomerId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.OrderId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.CustomerId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.PlacedAt): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.IsCancelled): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.OrderId): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.CustomerId): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.PlacedAt): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.IsCancelled): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.CustomerId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.PlacedAt): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.IsCancelled): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.OrderId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Payment): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Payment): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Payment.PaymentId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Payment.OrderId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Payment.Amount): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Payment.PaymentId): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Payment.OrderId): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Payment.Amount): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Payment.Amount): The source states PrecisionAndScale and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Payment.OrderId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Payment.Amount): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Payment): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Payment.PaymentId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Failure (query FindCardPayments, unit PaymentRepository.cs, artifact CSharpQuery): The scalar of the parameter 'minAmount' does not follow from what it is compared against, so the generated method cannot type it; no artifact was generated.",
    "Failure (query FindOrdersInWeek, unit OrderRepository.cs, artifact HqlQuery): The where clause uses the function week, which is outside the vocabulary of expressions the query representation carries, and a query emitted without its filter would return different rows; no artifact was generated."
  ]
}
```

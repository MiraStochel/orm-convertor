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

public class CardPayment : Payment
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

FILE: FindCardPaymentsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    // The value of the column PaymentType that marks a row as a CardPayment.
    // The input does not hold it: Shop.hbm.xml declares the discriminator column,
    // but no <subclass> and no discriminator-value for CardPayment.
    // Set it to the value of the source mapping; until then the query refuses to run.
    private static readonly string? CardPaymentDiscriminator = null;

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        string paymentType = CardPaymentDiscriminator
            ?? throw new InvalidOperationException(
                "FindCardPayments: the discriminator value of CardPayment (column PaymentType) is not part of the translated input; set FindCardPaymentsQuery.CardPaymentDiscriminator.");

        return connection.Query<CardPayment>(
            """
            SELECT p.PaymentId, p.OrderId, p.Amount, p.CardLast4
            FROM [{{schema}}].[Payments] AS p
            WHERE p.PaymentType = @paymentType
              AND p.Amount >= @minAmount
            """, new { paymentType, minAmount }).ToList();
    }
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
    // The source binds :limit to PaymentLimits.ReviewThreshold.
    // The input does not hold the class PaymentLimits, so the value is unknown.
    // Set it to the value of the source (or replace the field with PaymentLimits.ReviewThreshold
    // where that class is compiled in); until then the query refuses to run.
    private static readonly decimal? ReviewThreshold = null;

    public static List<Payment> FindPaymentsForReview(IDbConnection connection)
    {
        decimal limit = ReviewThreshold
            ?? throw new InvalidOperationException(
                "FindPaymentsForReview: the value of PaymentLimits.ReviewThreshold is not part of the translated input; set FindPaymentsForReviewQuery.ReviewThreshold.");

        return connection.Query<Payment>(
            """
            SELECT *
            FROM {{schema}}.Payments AS p
            WHERE p.Amount >= @limit
            """, new { limit }).ToList();
    }
}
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

FILE: FindOrdersInWeekQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersInWeekQuery
{
    public static List<ShopOrder> FindOrdersInWeek(IDbConnection connection, int week)
    {
        // week(o.PlacedAt) of the source is read as the T-SQL date part "week"
        // (session settings of the caller: DATEFIRST 7, us_english).
        return connection.Query<ShopOrder>(
            """
            SELECT o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE DATEPART(week, o.PlacedAt) = @week
            """, new { week }).ToList();
    }
}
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

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), completing a translation begun by the rule-based program 'tool 2.5.1'",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface: an environment description (working directory, platform, shell, OS version, current date) and the model name - ignored, except the model name used in this report.",
    "Account context attached by the interface (the user's e-mail address) - ignored and not repeated here.",
    "Record of the rule-based program (tool 2.5.1): database catalog: Unused."
  ],
  "assumptions": [
    "Incompleteness (query FindPaymentsForReview): THIS QUERY DOES NOT RETURN THE ROWS OF THE SOURCE AS DELIVERED - it throws InvalidOperationException. The source method takes no parameter and binds :limit to PaymentLimits.ReviewThreshold, and no input file declares PaymentLimits, so the threshold is not in the input. The method now has the signature the caller uses (connection only), which removes the binding error, and keeps the SQL of the program. The threshold is the unset field FindPaymentsForReviewQuery.ReviewThreshold; no value was invented, because any number would return wrong rows without an error. To finish: set the field, or replace it with PaymentLimits.ReviewThreshold where that class is compiled in. It is not referenced directly because the caller compiles only these files and an undeclared name would break the whole assembly.",
    "Incompleteness (query FindCardPayments): THIS QUERY DOES NOT RETURN THE ROWS OF THE SOURCE AS DELIVERED - it throws InvalidOperationException. Shop.hbm.xml maps Payment with the discriminator column PaymentType but holds no <subclass> element and no discriminator-value for CardPayment (or BankTransfer), so the value of PaymentType that marks a card payment is not in the input. Read literally, NHibernate would reject the HQL because CardPayment is not mapped. The query is written in full (columns PaymentId, OrderId, Amount, CardLast4; filter PaymentType = @paymentType AND Amount >= @minAmount), with the discriminator value as the unset field FindCardPaymentsQuery.CardPaymentDiscriminator. NHibernate's default for a subclass mapped without a value (the full class name, 'Shop.CardPayment') was not assumed: the subclass is not mapped at all, and the sibling default 'Shop.BankTransfer' (17 characters) would not fit the NVARCHAR(16) column. A filter on CardLast4 IS NOT NULL was not assumed either. To finish: set the field to the discriminator-value of the source mapping.",
    "Correction of the program's record (query FindCardPayments): the Failure about the type of 'minAmount' does not apply; the task states it is a decimal and it is compared with Amount DECIMAL(18,2). The method takes 'decimal minAmount'.",
    "Assumption (query FindOrdersInWeek): to my knowledge the SQL Server dialects of NHibernate 5.7.0 register no HQL function 'week', so NHibernate would pass week(o.PlacedAt) to the server unchanged and SQL Server would reject it, unless the application registers the function in a custom dialect or configuration. The input holds no such registration, so the meaning of 'week' is not in the input. I decided on the direct T-SQL reading DATEPART(week, o.PlacedAt) = @week, which under the caller's session (DATEFIRST 7, us_english) numbers weeks from Sunday with 1 January always in week 1. If the source means the ISO week, replace it with DATEPART(iso_week, o.PlacedAt); the two differ for many dates, so check this query against the source.",
    "Change (CardPayment): the class now derives from Payment, as in the input, because FindCardPayments returns CardPayment rows that must carry PaymentId, OrderId and Amount beside CardLast4. Dapper maps no hierarchy from this; the base only supplies the members. Payment stays non-abstract, as the program wrote it, because Dapper must instantiate it for FindPaymentsForReview and FindPaymentsOfOrder. BankTransfer is left as the program wrote it (only Iban, no base class) because no query needs it.",
    "Removed files: SqlQuery.sql, SqlQuery2.sql, SqlQuery3.sql and SqlQuery4.sql (role SqlQuery) are not in this answer. The task allows only the roles CSharpEntity and CSharpQuery with the extension .cs, and each file only repeated the SQL text already embedded in its query file.",
    "Left as it stands (query FindPaymentsOfOrder): NHibernate adds no discriminator restriction to a query on the root class of a hierarchy, so SELECT without a PaymentType filter selects the same rows. The source returns CardPayment and BankTransfer instances; the translation returns Payment rows with PaymentId, OrderId and Amount, as the task asks. The same holds for the SQL of FindPaymentsForReview.",
    "Left as it stands (query FindOrdersOfCustomer): same filter and ORDER BY o.PlacedAt as the source; rows with equal PlacedAt have no defined order in the source either, so no tie-breaker was added.",
    "Left as it stands, with an observation (query FindOpenOrderCounts): the rows and values match the source. However, NHibernate's SQL Server dialect renders count as count_big and returns OpenOrders as Int64, while COUNT in the translation returns Int32. If the comparison is strict about the CLR type, change COUNT(o.OrderId) to COUNT_BIG(o.OrderId). It was not changed because the query ran, carries no reservation and the instruction was to leave it.",
    "Convention (new and corrected query files): the queries written here name the table as [{{schema}}].[Table] with an explicit column list; the files kept from the program keep its spelling {{schema}}.Table and SELECT *. Dapper ignores selected columns that have no member in the row class (PaymentType, CardLast4, Iban for Payment).",
    "Carried over from the program - Convention (unit PaymentRepository.cs, unit OrderRepository.cs): the classes PaymentRepository and OrderRepository are read as the code around their queries and not as entities; no repository class is emitted.",
    "Carried over from the program - Loss (Payment, unit Shop.hbm.xml): abstract=\"true\" and <discriminator> have no counterpart in the target and are dropped; Dapper has no mapping and no hierarchy. The discriminator column is used only in the SQL text of FindCardPayments.",
    "Carried over from the program - Loss (BankTransfer): the class is translated without its base Payment and reaches the target as an unrelated class with the single member Iban. The same Loss for CardPayment no longer holds, see the change above.",
    "Carried over from the program - Loss (ShopCustomer, ShopOrder, Payment and their members): table name, schema name, column names, database types, length, precision and scale, nullability, primary key and key strategy (assigned) are not recorded on the classes, because Dapper has no mapping to record them. The table and schema names stand in the SQL text of each query, and the property names equal the column names.",
    "Interface: no tool was used and nothing was searched; the context the interface supplied is named in contextUsed and was not used for the translation."
  ]
}
```
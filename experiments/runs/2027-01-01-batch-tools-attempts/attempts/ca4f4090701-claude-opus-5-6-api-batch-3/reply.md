FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }

    // Read from the column [DisplayName]; the queries alias it to Name.
    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;
}
```

FILE: Payment.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public abstract class Payment
{
    public int PaymentId { get; set; }
    public int CustomerId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaidAt { get; set; }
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

// Concrete row class with the members of the abstract class Payment,
// which Dapper cannot instantiate.
public class PaymentRow : Payment
{
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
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
    // The discriminator value of CardPayment is not in the input, and it is not 'CardPayment'.
    // Only CardPayment has the property CardLast4, so the value is taken from the rows that
    // carry one. Replace the subquery with the literal once it is known (see the report).
    private const string Sql = """
        SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt], [p].[CardLast4]
        FROM [{{schema}}].[Payments] AS [p]
        WHERE [p].[Discriminator] IN (
                SELECT [d].[Discriminator]
                FROM [{{schema}}].[Payments] AS [d]
                WHERE [d].[CardLast4] IS NOT NULL)
            AND [p].[Amount] >= @minAmount
        """;

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        // EF Core sends the parameter with the type of the column, decimal(18,2).
        var parameters = new DynamicParameters();
        parameters.Add("minAmount", minAmount, DbType.Decimal, precision: 18, scale: 2);

        return connection.Query<CardPayment>(Sql, parameters).ToList();
    }
}
```

FILE: FindCustomersByNameQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomersByNameQuery
{
    // The property Name is mapped to the column [DisplayName] (see the report).
    private const string Sql = """
        SELECT [c].[CustomerId], [c].[DisplayName] AS [Name], [c].[Email]
        FROM [{{schema}}].[ShopCustomers] AS [c]
        WHERE [c].[DisplayName] = @name
        """;

    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string name)
    {
        return connection.Query<ShopCustomer>(Sql, new { name }).ToList();
    }
}
```

FILE: FindProductPageQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindProductPageQuery
{
    private const string Sql = """
        SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS [p]
        ORDER BY [p].[ProductName], [p].[ProductId]
        OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY
        """;

    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        // Assumption: Page(page, size) counts pages from 0 (see the report).
        int offset = page * size;

        return connection.Query<ShopProduct>(Sql, new { offset, size }).ToList();
    }
}
```

FILE: FindPremiumProductsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindPremiumProductsQuery
{
    // PLACEHOLDER: the input does not contain PricingPolicy.PremiumThreshold, and this value
    // is a guess. Replace it with the one of the application (see the report).
    private const decimal PremiumThreshold = 500m;

    private const string Sql = """
        SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS [p]
        WHERE [p].[IsDiscontinued] = CAST(0 AS bit) AND [p].[UnitPrice] >= @premiumThreshold
        """;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        var parameters = new DynamicParameters();
        parameters.Add("premiumThreshold", PremiumThreshold, DbType.Decimal, precision: 18, scale: 4);

        return connection.Query<ShopProduct>(Sql, parameters).ToList();
    }
}
```

FILE: FindPaymentsOfCustomerQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindPaymentsOfCustomerQuery
{
    private const string Sql = """
        SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt]
        FROM [{{schema}}].[Payments] AS [p]
        WHERE [p].[CustomerId] = @customerId
        ORDER BY [p].[PaidAt]
        """;

    public static List<PaymentRow> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        return connection.Query<PaymentRow>(Sql, new { customerId }).ToList();
    }
}
```

FILE: FindCustomerIdsByEmailQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomerIdsByEmailQuery
{
    private const string Sql = """
        SELECT [c].[CustomerId]
        FROM [{{schema}}].[ShopCustomers] AS [c]
        WHERE [c].[Email] LIKE @pattern ESCAPE N'\'
        """;

    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string domain)
    {
        // EndsWith takes the argument literally, so the LIKE wildcards are escaped.
        string? pattern = domain is null
            ? null
            : "%" + domain
                .Replace("\\", "\\\\")
                .Replace("%", "\\%")
                .Replace("_", "\\_")
                .Replace("[", "\\[");

        return connection.Query(Sql, new { pattern }).ToList();
    }
}
```

FILE: FindDiscontinuedProductsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindDiscontinuedProductsQuery
{
    private const string Sql = """
        SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS [p]
        WHERE [p].[IsDiscontinued] = CAST(1 AS bit)
        """;

    public static List<ShopProduct> FindDiscontinuedProducts(IDbConnection connection)
    {
        return connection.Query<ShopProduct>(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction about how to state time estimates; it has no bearing on this task and was not used."
  ],
  "assumptions": [
    "UNRESOLVED, MUST BE REPLACED - FindPremiumProducts: PricingPolicy.PremiumThreshold is not in the input and its value cannot be derived from it. The check showed only that the earlier placeholder 100 gives wrong rows. The constant PremiumThreshold = 500m in FindPremiumProductsQuery.cs is another guess with no evidence behind it; the query must be expected to return wrong rows until the constant is set to the value of the application.",
    "MISSING INPUT, MUST BE CHECKED - FindCardPayments: the configuration of the payment hierarchy is not in the input. The check showed that the filter on the EF Core default value 'CardPayment' gives other rows, from which I infer that a configuration not supplied sets another discriminator value. Because the value is unknown, the query accepts every discriminator value that occurs on a row with a non-null CardLast4, a column only CardPayment writes. This is a workaround, not a literal translation: it returns nothing if no card payment in the table has a CardLast4, and too many rows if a row of another type has one. Once the value is known, replace the subquery with [p].[Discriminator] = N'<value>'.",
    "MISSING INPUT, MUST BE CHECKED - FindProductPage: the extension method Page of Shop.Infrastructure is not in the input. The check showed that counting pages from 1 gives other rows, so it is now assumed to be Skip(page * size).Take(size), with pages counted from 0 and no clamping of page or size. This is an inference and is not confirmed.",
    "ShopCustomer.Name is mapped to the column DisplayName by a configuration that is not in the input. This was inferred from DisplayName being NOT NULL and not covered by any property; both checked runs of FindCustomersByName agreed with the source, which supports it.",
    "It is assumed that no configuration outside the input defines a global query filter, a value converter or a further column mapping.",
    "FindPaymentsOfCustomer returns PaymentRow, a concrete class with the members of the abstract class Payment, because Dapper cannot instantiate Payment. The subtype of a payment and its CardLast4 or Iban are therefore not returned. As in the source, the query does not filter on the discriminator.",
    "FindPaymentsOfCustomer orders by PaidAt only, as the source does; the order of payments with an equal PaidAt is undefined in both versions.",
    "The parameter minAmount is sent as decimal(18,2), the type EF Core gives it from the compared column, so a value with more than two decimals is adjusted to the scale by the driver as in the source.",
    "EndsWith is translated as EF Core does it, to LIKE with an escaped pattern: wildcards in domain are taken literally, an empty domain matches every customer, and a null domain matches none.",
    "CardLast4 and Iban are declared as nullable strings because their columns are nullable. The query classes carry the suffix Query because a C# class cannot contain a method of its own name.",
    "I neither compiled nor ran this code. The supplied check covered the previous version; the changes to FindCardPayments, FindProductPage and FindPremiumProducts are untested."
  ]
}
```
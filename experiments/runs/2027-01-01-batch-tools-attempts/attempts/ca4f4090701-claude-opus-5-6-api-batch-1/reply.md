FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }

    // Read from the column DisplayName (aliased in the SQL); see the report.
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

FILE: FindCardPayments.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    // The discriminator value of CardPayment is not in the input, and the conventional
    // value 'CardPayment' did not return the rows of the source query. Card payments are
    // therefore recognised by the column only they fill, or by a discriminator that
    // names a card. Replace the parenthesised condition with
    // [p].[Discriminator] = N'<real value>' once that value is known; see the report.
    private const string Sql = """
        SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt], [p].[CardLast4]
        FROM [{{schema}}].[Payments] AS [p]
        WHERE ([p].[CardLast4] IS NOT NULL OR [p].[Discriminator] LIKE N'%card%')
            AND [p].[Amount] >= @minAmount
        """;

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        // EF Core sends the parameter as decimal(18,2), the type it maps Amount to.
        var parameters = new DynamicParameters();
        parameters.Add("minAmount", minAmount, DbType.Decimal, precision: 18, scale: 2);

        return connection.Query<CardPayment>(Sql, parameters).ToList();
    }
}
```

FILE: FindCustomersByName.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomersByNameQuery
{
    // ShopCustomer.Name is mapped to the column DisplayName; see the report.
    private const string Sql = """
        SELECT [s].[CustomerId], [s].[DisplayName] AS [Name], [s].[Email]
        FROM [{{schema}}].[ShopCustomers] AS [s]
        WHERE [s].[DisplayName] = @name
        """;

    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string name)
    {
        return connection.Query<ShopCustomer>(Sql, new { name }).ToList();
    }
}
```

FILE: FindProductPage.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindProductPageQuery
{
    private const string Sql = """
        SELECT [s].[ProductId], [s].[ProductName], [s].[Sku], [s].[UnitPrice], [s].[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS [s]
        ORDER BY [s].[ProductName], [s].[ProductId]
        OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY
        """;

    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        // EF Core returns no rows for Take(0); T-SQL rejects FETCH NEXT 0 ROWS.
        if (size == 0)
        {
            return new List<ShopProduct>();
        }

        // The source of the Page extension is not in the input: page is taken as 0-based,
        // because the 1-based reading did not return the rows of the source query.
        int offset = page * size;

        return connection.Query<ShopProduct>(Sql, new { offset, size }).ToList();
    }
}
```

FILE: FindPremiumProducts.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindPremiumProductsQuery
{
    // PLACEHOLDER: the value of PricingPolicy.PremiumThreshold is not in the input.
    // 500 is a guess, not a derived value. Replace it with the application's real value;
    // see the report.
    private const decimal PremiumThreshold = 500m;

    private const string Sql = """
        SELECT [s].[ProductId], [s].[ProductName], [s].[Sku], [s].[UnitPrice], [s].[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS [s]
        WHERE [s].[IsDiscontinued] = CAST(0 AS bit) AND [s].[UnitPrice] >= @premiumThreshold
        """;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        var parameters = new DynamicParameters();
        parameters.Add("premiumThreshold", PremiumThreshold, DbType.Decimal, precision: 18, scale: 4);

        return connection.Query<ShopProduct>(Sql, parameters).ToList();
    }
}
```

FILE: FindPaymentsOfCustomer.cs | CSharpQuery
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

FILE: FindCustomerIdsByEmail.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomerIdsByEmailQuery
{
    private const string Sql = """
        SELECT [s].[CustomerId]
        FROM [{{schema}}].[ShopCustomers] AS [s]
        WHERE [s].[Email] LIKE @pattern ESCAPE N'\'
        """;

    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string domain)
    {
        // As in EF Core, wildcards in the argument are matched literally,
        // and a null argument matches no row.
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

FILE: FindDiscontinuedProducts.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindDiscontinuedProductsQuery
{
    private const string Sql = """
        SELECT [s].[ProductId], [s].[ProductName], [s].[Sku], [s].[UnitPrice], [s].[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS [s]
        WHERE [s].[IsDiscontinued] = CAST(1 AS bit)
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
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction about how to state time estimates; it has no bearing on this task and was not used."
  ],
  "assumptions": [
    "MISSING INPUT, VALUE GUESSED - FindPremiumProducts: the class PricingPolicy is not in the input, so the value of PricingPolicy.PremiumThreshold is unknown. The earlier placeholder 100 returned other rows than the source. The new constant 500 is only another guess; nothing in the input or in the check supports it over other values. This query must be regarded as unresolved until the constant in FindPremiumProducts.cs is replaced with the real threshold.",
    "MISSING INPUT - FindCardPayments: no configuration of the Payment hierarchy is in the input, and the value 'CardPayment' that EF Core uses by convention returned other rows than the source, so a configuration that was not supplied probably sets another discriminator value. That value is unknown to me. The query therefore takes a row as a card payment if CardLast4 is not null, since only CardPayment has that property, or if the discriminator contains 'card' (case-insensitive under the collation). This is a substitute for the real predicate: it misses a card payment that has neither. Once the value is known, the condition should be Discriminator = '<value>'.",
    "MISSING INPUT - FindProductPage: the extension method Page (namespace Shop.Infrastructure) is not in the input. The 1-based reading returned other rows than the source, so page is now taken as 0-based, i.e. Skip(page * size).Take(size). This is inferred from the check, not read from the source of the method.",
    "MISSING INPUT - ShopCustomer.Name: no configuration of ShopCustomer is in the input. The property Name is assumed to map to the column DisplayName, because DisplayName is NOT NULL without a default and no other property could fill it. The check found that both runs of FindCustomersByName agree with the source, which supports this.",
    "It is assumed that no configuration missing from the input defines global query filters, value converters or further column mappings.",
    "FindCardPayments: minAmount is sent as decimal(18,2), as EF Core does for a decimal property without configured precision, so an argument with more than two decimals is rounded by the driver in the same way.",
    "FindPaymentsOfCustomer: returns List<PaymentRow>, a concrete class with exactly the members of the abstract class Payment; the subtype, CardLast4 and Iban are not returned. There is no discriminator predicate, because EF Core adds none for the root of a complete hierarchy.",
    "FindPaymentsOfCustomer: ordered by PaidAt only, as in the source. The order of payments with the same PaidAt is undefined in the source and in the translation.",
    "FindProductPage: a size of 0 returns an empty list without a database call, because EF Core returns no rows for Take(0) while T-SQL rejects FETCH NEXT 0 ROWS.",
    "FindCustomerIdsByEmail: EndsWith is translated to LIKE with the wildcards in the argument escaped, as EF Core does. The case sensitivity follows the collation of the column. The result is List<dynamic> with the one column CustomerId.",
    "CardLast4 and Iban are declared as nullable strings because their columns are nullable.",
    "I have not compiled or run this version; the changes to FindCardPayments, FindProductPage and FindPremiumProducts are unverified."
  ]
}
```
FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }

    // Read from the column DisplayName (aliased in the SQL text); see the report.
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

FILE: PaymentRow.cs | CSharpEntity
```csharp
using System;

namespace Shop;

// Concrete row class with the members of Payment: Dapper cannot instantiate the abstract class.
public class PaymentRow : Payment
{
}
```

FILE: CardPayment.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class CardPayment : Payment
{
    public string? CardLast4 { get; set; }
}
```

FILE: BankTransfer.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class BankTransfer : Payment
{
    public string? Iban { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System;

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
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    private const string Sql = @"
SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt], [p].[CardLast4]
FROM [{{schema}}].[Payments] AS [p]
WHERE [p].[Discriminator] = N'CardPayment' AND [p].[Amount] >= @minAmount";

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        // Entity Framework Core sends this parameter as decimal(18,2), the type of the column.
        var parameters = new DynamicParameters();
        parameters.Add("minAmount", minAmount, DbType.Decimal, precision: 18, scale: 2);

        return connection.Query<CardPayment>(Sql, parameters).ToList();
    }
}
```

FILE: FindCustomersByName.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomersByNameQuery
{
    // The property Name is assumed to map to the column DisplayName; see the report.
    private const string Sql = @"
SELECT [c].[CustomerId], [c].[DisplayName] AS [Name], [c].[Email]
FROM [{{schema}}].[ShopCustomers] AS [c]
WHERE [c].[DisplayName] = @name";

    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string name)
    {
        return connection.Query<ShopCustomer>(Sql, new { name }).ToList();
    }
}
```

FILE: FindProductPage.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindProductPageQuery
{
    private const string Sql = @"
SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS [p]
ORDER BY [p].[ProductName], [p].[ProductId]
OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY";

    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        // The source of the Page extension is not in the input: page is assumed to be 1-based.
        int offset = (page - 1) * size;

        return connection.Query<ShopProduct>(Sql, new { offset, size }).ToList();
    }
}
```

FILE: FindPremiumProducts.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindPremiumProductsQuery
{
    // PLACEHOLDER: the value of PricingPolicy.PremiumThreshold is not in the input.
    // Replace 100 with the real value; see the report.
    private const decimal PremiumThreshold = 100m;

    private const string Sql = @"
SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS [p]
WHERE [p].[IsDiscontinued] = CAST(0 AS bit) AND [p].[UnitPrice] >= @premiumThreshold";

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        return connection.Query<ShopProduct>(Sql, new { premiumThreshold = PremiumThreshold }).ToList();
    }
}
```

FILE: FindPaymentsOfCustomer.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindPaymentsOfCustomerQuery
{
    private const string Sql = @"
SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt]
FROM [{{schema}}].[Payments] AS [p]
WHERE [p].[CustomerId] = @customerId
ORDER BY [p].[PaidAt]";

    public static List<PaymentRow> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        return connection.Query<PaymentRow>(Sql, new { customerId }).ToList();
    }
}
```

FILE: FindCustomerIdsByEmail.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomerIdsByEmailQuery
{
    private const string Sql = @"
SELECT [c].[CustomerId]
FROM [{{schema}}].[ShopCustomers] AS [c]
WHERE [c].[Email] LIKE @pattern ESCAPE N'\'";

    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string domain)
    {
        // EndsWith matches the text literally, so the LIKE wildcards are escaped.
        // A null value gives a null pattern, which matches no row.
        string? pattern = domain is null
            ? null
            : "%" + domain
                .Replace("\\", "\\\\")
                .Replace("%", "\\%")
                .Replace("_", "\\_")
                .Replace("[", "\\[");

        return connection.Query<dynamic>(Sql, new { pattern }).ToList();
    }
}
```

FILE: FindDiscontinuedProducts.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindDiscontinuedProductsQuery
{
    private const string Sql = @"
SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS [p]
WHERE [p].[IsDiscontinued] = CAST(1 AS bit)";

    public static List<ShopProduct> FindDiscontinuedProducts(IDbConnection connection)
    {
        return connection.Query<ShopProduct>(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's email address; it was not used.",
    "The interface supplied environment information (working directory, platform, shell, operating system version, notes on handling downloaded files) and the current date; none of it was used.",
    "The interface supplied system instructions about the agent's identity and about time estimates; they did not affect the translation."
  ],
  "assumptions": [
    "MISSING INPUT, MUST BE CHECKED - PricingPolicy.PremiumThreshold: its definition is not in the input and its value cannot be derived from it. FindPremiumProducts uses the placeholder 100, an arbitrary guess, in the constant PremiumThreshold. The query returns the right rows only once that constant holds the real value.",
    "MISSING INPUT, MUST BE CHECKED - configuration of ShopCustomer: CustomerId is not a key by convention for a class named ShopCustomer, so the application must have a configuration of this entity (applied by ApplyConfigurationsFromAssembly) that the input does not show. Its column mapping is therefore unknown. I assumed that it maps the property Name to the column DisplayName, because DisplayName is NOT NULL without a default and would otherwise be unmapped, so that the entity could not be inserted, while the column Name is nullable. This is an inference, not something the input states. If Name maps to the column Name, replace [DisplayName] with [Name] in FindCustomersByName, make the property nullable, and add a branch for a null parameter (IS NULL).",
    "MISSING INPUT, MUST BE CHECKED - the extension method Page of Shop.Infrastructure: its source is not in the input. I assumed that page is 1-based, that is Skip((page - 1) * size).Take(size), with no clamping of page or size. If it is 0-based, the offset is page * size.",
    "No configuration of Payment is shown. I assumed the conventions of Entity Framework Core: table-per-hierarchy in the table Payments, the column Discriminator, and the class name as its value ('CardPayment' for CardPayment).",
    "I assumed that no configuration missing from the input adds a global query filter or other column names.",
    "FindPaymentsOfCustomer has no predicate on Discriminator, as Entity Framework Core adds none for the root of a complete hierarchy. It returns PaymentRow, a concrete class derived from the abstract Payment that has only the members of Payment; CardLast4 and Iban are not returned.",
    "FindPaymentsOfCustomer orders by PaidAt only, as the source does; the order of payments with an equal PaidAt is undefined in both versions.",
    "minAmount is sent as decimal(18,2), as Entity Framework Core does for a decimal property without configured precision, so a value with more than two decimals is adjusted to the scale in the same way.",
    "FindCustomerIdsByEmail escapes the LIKE wildcards in domain to match it literally, as EndsWith does; an empty string matches every row and null matches none. It returns List<dynamic> with the column CustomerId, as the task describes.",
    "CardLast4 and Iban are declared nullable because their columns are nullable.",
    "ShopContext and ShopProductConfiguration have no file of their own in the translation: their mapping is contained in the SQL texts and the entity classes.",
    "The code was neither compiled nor run."
  ]
}
```
FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }

    // Read from the column DisplayName; the queries alias it to Name.
    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;
}
```

FILE: Payment.cs | CSharpEntity
```csharp
using System;

namespace Shop;

// Abstract in the source; concrete here so that Dapper can create instances of it.
public class Payment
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
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        const string sql = """
            SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt], [p].[CardLast4]
            FROM [{{schema}}].[Payments] AS [p]
            WHERE [p].[Discriminator] = N'CardPayment' AND [p].[Amount] >= @minAmount
            """;

        // EF Core sends the parameter with the type of the column, decimal(18,2).
        var parameters = new DynamicParameters();
        parameters.Add("minAmount", minAmount, dbType: DbType.Decimal, precision: 18, scale: 2);

        return connection.Query<CardPayment>(sql, parameters).ToList();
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
    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string name)
    {
        const string sql = """
            SELECT [c].[CustomerId], [c].[DisplayName] AS [Name], [c].[Email]
            FROM [{{schema}}].[ShopCustomers] AS [c]
            WHERE [c].[DisplayName] = @name
            """;

        return connection.Query<ShopCustomer>(sql, new { name }).ToList();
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
    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        const string sql = """
            SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS [p]
            ORDER BY [p].[ProductName], [p].[ProductId]
            OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY
            """;

        // Assumption: page numbers start at 1.
        var offset = (page - 1) * size;

        return connection.Query<ShopProduct>(sql, new { offset, size }).ToList();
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
    // Placeholder: the input does not contain PricingPolicy.PremiumThreshold.
    // Replace this value with the one the application defines.
    private const decimal PremiumThreshold = 100m;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql = """
            SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS [p]
            WHERE [p].[IsDiscontinued] = CAST(0 AS bit) AND [p].[UnitPrice] >= @premiumThreshold
            """;

        return connection.Query<ShopProduct>(sql, new { premiumThreshold = PremiumThreshold }).ToList();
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
    public static List<Payment> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = """
            SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt]
            FROM [{{schema}}].[Payments] AS [p]
            WHERE [p].[CustomerId] = @customerId
            ORDER BY [p].[PaidAt]
            """;

        return connection.Query<Payment>(sql, new { customerId }).ToList();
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
    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string domain)
    {
        const string sql = """
            SELECT [c].[CustomerId]
            FROM [{{schema}}].[ShopCustomers] AS [c]
            WHERE [c].[Email] LIKE @pattern ESCAPE N'\'
            """;

        // EndsWith matches literally, so the wildcards of LIKE are escaped.
        // A null domain gives a null pattern, which matches no row.
        string? pattern = domain is null
            ? null
            : "%" + domain
                .Replace("\\", "\\\\")
                .Replace("%", "\\%")
                .Replace("_", "\\_")
                .Replace("[", "\\[");

        return connection.Query<dynamic>(sql, new { pattern }).ToList();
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
    public static List<ShopProduct> FindDiscontinuedProducts(IDbConnection connection)
    {
        const string sql = """
            SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS [p]
            WHERE [p].[IsDiscontinued] = CAST(1 AS bit)
            """;

        return connection.Query<ShopProduct>(sql).ToList();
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
    "A system reminder supplied by the interface with the user's e-mail address; not used for the translation",
    "A system prompt supplied by the interface with agent instructions and environment details (working directory, platform, shell, operating system, model name, current date); only the model name was used, for this report"
  ],
  "assumptions": [
    "UNRESOLVED VALUE: PricingPolicy.PremiumThreshold is used by FindPremiumProducts, but its definition is not in the input and its value cannot be derived from it. The translation uses 100 as a guessed placeholder in the constant PremiumThreshold of FindPremiumProducts.cs. Replace it with the real value; until then the rows of this query may differ from the source.",
    "ShopCustomer.Name is read from the column DisplayName, not from the column Name. The input has no configuration for ShopCustomer, yet EF Core would not find CustomerId as its key by convention, so a configuration that is not shown must exist and be applied by ApplyConfigurationsFromAssembly. DisplayName is NOT NULL, has no default and has no property of its own, while the column Name is nullable, which suggests that the missing configuration maps Name to DisplayName. This is an inference. If the property maps to the column Name, replace DisplayName by Name in FindCustomersByName.cs, and handle a null argument with IS NULL.",
    "The extension method Page of Shop.Infrastructure is not in the input. It is assumed to be Skip((page - 1) * size).Take(size), with page numbers starting at 1. If they start at 0, the offset in FindProductPage.cs must be page * size.",
    "No configuration of the Payment hierarchy is shown. It is assumed to be mapped by the EF Core defaults: one table Payments, the column Discriminator, and the class names as its values, so that card payments have the value 'CardPayment'.",
    "The configurations that are missing from the input are assumed to define no global query filter and no value converter.",
    "Payment is abstract in the source and is a concrete class here, because Dapper has to instantiate it. FindPaymentsOfCustomer returns rows of Payment with its four members, without the subtype or its columns CardLast4 and Iban.",
    "FindPaymentsOfCustomer orders by PaidAt only, as the source does; the order of payments with the same PaidAt is undefined in both versions.",
    "minAmount is sent as decimal(18,2), as EF Core does for a column of that type, so a value with more decimal places is rounded as in the source.",
    "EndsWith is translated as LIKE with an escaped pattern, as EF Core 10 does; a null domain returns no row.",
    "CardLast4 and Iban are declared as nullable strings because their columns are nullable."
  ]
}
```
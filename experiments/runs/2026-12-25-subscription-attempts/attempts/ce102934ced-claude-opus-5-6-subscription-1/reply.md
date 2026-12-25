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

// Not abstract, unlike the source: Dapper has to instantiate it as a row class.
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
    private const string Sql = """
        SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt], [p].[CardLast4]
        FROM [{{schema}}].[Payments] AS [p]
        WHERE [p].[Discriminator] = N'CardPayment' AND [p].[Amount] >= @minAmount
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

FILE: FindCustomersByName.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomersByNameQuery
{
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
        // Assumption: the Page extension of the source, which is not in the input, counts pages from 1.
        int offset = (page - 1) * size;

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
    // Replace 100 with the real value of the application before relying on this query.
    private const decimal PremiumThreshold = 100m;

    private const string Sql = """
        SELECT [s].[ProductId], [s].[ProductName], [s].[Sku], [s].[UnitPrice], [s].[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS [s]
        WHERE [s].[IsDiscontinued] = CAST(0 AS bit) AND [s].[UnitPrice] >= @premiumThreshold
        """;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        return connection.Query<ShopProduct>(Sql, new { premiumThreshold = PremiumThreshold }).ToList();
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

    public static List<Payment> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        return connection.Query<Payment>(Sql, new { customerId }).ToList();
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
        // As in EF Core, wildcards in the argument are matched literally; a null argument matches no row.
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The user's email address, supplied automatically by the interface; not used",
    "Environment details supplied by the interface (working directory, operating system, shell, current date, handling notes for files and commands); not used for the translation",
    "The model name and ID supplied by the interface; used only for the model field of this report"
  ],
  "assumptions": [
    "UNRESOLVED VALUE - FindPremiumProducts: PricingPolicy.PremiumThreshold is used by the source, but its definition is not in the input and nothing in the input indicates its value. The constant 100 in FindPremiumProducts.cs is an arbitrary placeholder so that the file compiles; the query returns the right rows only by chance until the constant is replaced with the real value.",
    "FindProductPage: the extension method Page (namespace Shop.Infrastructure) is not in the input. It is assumed to count pages from 1, i.e. Skip((page - 1) * size).Take(size). If it counts from 0, the offset has to be page * size. Any other behaviour of it, such as clamping of page or size, is unknown and not reproduced.",
    "ShopCustomer.Name is assumed to be mapped to the column DisplayName, not to the column Name. This is an inference: CustomerId is not a key by EF Core convention for a class named ShopCustomer, so a configuration class for ShopCustomer that the input does not show must exist and be applied by ApplyConfigurationsFromAssembly; and DisplayName is NOT NULL without a default, so the application could not insert a customer if the entity did not map it, while the column Name is nullable. If the hidden configuration keeps the column Name, replace DisplayName with Name in FindCustomersByName.cs, make the property nullable and treat a null argument as IS NULL.",
    "The hidden configuration of ShopCustomer, and any hidden configuration of the payment classes, is assumed to add nothing else that changes results: no global query filter, no value converter, and Email mapped to the column Email.",
    "The payment classes are assumed to use the table-per-hierarchy defaults of EF Core: the column Discriminator holds the class names, 'CardPayment' and 'BankTransfer'.",
    "Payment is a concrete class instead of an abstract one, because Dapper has to instantiate it. FindPaymentsOfCustomer returns rows with the members of Payment only, not instances of CardPayment or BankTransfer, and applies no discriminator filter, as EF Core does for the root of a complete hierarchy. EF Core would throw on an unknown discriminator value; the translation returns the row.",
    "FindPaymentsOfCustomer orders by PaidAt only, as the source does; the order of payments of one customer with the same PaidAt is undefined in both versions.",
    "FindCardPayments sends minAmount as decimal(18,2), because EF Core gives the parameter the type of the column; an argument with more than two decimals is therefore rounded as in the source.",
    "FindCustomerIdsByEmail reproduces the translation of EndsWith with a parameter in EF Core: LIKE with a leading % and with the characters \\, %, _ and [ escaped; an empty argument matches every row, a null argument none.",
    "CardLast4 and Iban are declared as nullable strings because their columns are nullable.",
    "Each query class is named after its method with the suffix Query, because a C# class cannot contain a method of its own name.",
    "The code was neither compiled nor run."
  ]
}
```
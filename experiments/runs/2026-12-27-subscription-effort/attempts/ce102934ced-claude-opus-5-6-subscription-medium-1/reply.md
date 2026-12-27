FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string? Name { get; set; }
    public string Email { get; set; } = null!;
}
```

FILE: Payment.cs | CSharpEntity
```csharp
using System;

namespace Shop;

// Not abstract, unlike the source: Dapper has to instantiate it as the row class of FindPaymentsOfCustomer.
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

FILE: FindCardPayments.query.cs | CSharpQuery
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
        // EF Core sends the parameter as decimal(18,2); the CAST reproduces its rounding.
        const string sql = """
            SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt], [p].[CardLast4]
            FROM [{{schema}}].[Payments] AS [p]
            WHERE [p].[Discriminator] = N'CardPayment'
              AND [p].[Amount] >= CAST(@minAmount AS decimal(18,2))
            """;

        return connection.Query<CardPayment>(sql, new { minAmount }).ToList();
    }
}
```

FILE: FindCustomersByName.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomersByNameQuery
{
    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string? name)
    {
        // EF Core compares with C# null semantics: a null argument finds the rows whose Name is NULL.
        const string sql = """
            SELECT [c].[CustomerId], [c].[Name], [c].[Email]
            FROM [{{schema}}].[ShopCustomers] AS [c]
            WHERE [c].[Name] = @name
               OR (@name IS NULL AND [c].[Name] IS NULL)
            """;

        return connection.Query<ShopCustomer>(sql, new { name }).ToList();
    }
}
```

FILE: FindProductPage.query.cs | CSharpQuery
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

        // Assumption: the Page extension, whose source is not in the input, counts pages from 1.
        int offset = (page - 1) * size;

        return connection.Query<ShopProduct>(sql, new { offset, size }).ToList();
    }
}
```

FILE: FindPremiumProducts.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindPremiumProductsQuery
{
    // TODO: set this to the value of PricingPolicy.PremiumThreshold, which the input does not contain.
    private static readonly decimal? PremiumThreshold = null;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql = """
            SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS [p]
            WHERE [p].[IsDiscontinued] = CAST(0 AS bit)
              AND [p].[UnitPrice] >= CAST(@premiumThreshold AS decimal(18,4))
            """;

        decimal premiumThreshold = PremiumThreshold
            ?? throw new InvalidOperationException(
                "The value of PricingPolicy.PremiumThreshold was not part of the translated input; set FindPremiumProductsQuery.PremiumThreshold.");

        return connection.Query<ShopProduct>(sql, new { premiumThreshold }).ToList();
    }
}
```

FILE: FindPaymentsOfCustomer.query.cs | CSharpQuery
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

FILE: FindCustomerIdsByEmail.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomerIdsByEmailQuery
{
    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string? domain)
    {
        const string sql = """
            SELECT [c].[CustomerId]
            FROM [{{schema}}].[ShopCustomers] AS [c]
            WHERE [c].[Email] LIKE @pattern ESCAPE N'\'
            """;

        // As in EF Core, wildcards in the argument are matched literally, and a null argument finds no rows.
        string? pattern = domain is null
            ? null
            : "%" + domain
                .Replace("\\", "\\\\")
                .Replace("%", "\\%")
                .Replace("_", "\\_")
                .Replace("[", "\\[");

        return connection.Query(sql, new { pattern }).ToList();
    }
}
```

FILE: FindDiscontinuedProducts.query.cs | CSharpQuery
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
    "The interface supplied the user's email address; it was ignored.",
    "The interface supplied a system prompt with environment information (working directory, operating system, shell, current date, model name) and general agent instructions; only the model name was used, for this report."
  ],
  "assumptions": [
    "UNRESOLVED - FindPremiumProducts: PricingPolicy.PremiumThreshold is not in the input and its value cannot be derived from it. No value was invented: the method compiles, but throws an InvalidOperationException until the private field PremiumThreshold in FindPremiumProducts.query.cs is set to the real value. The SQL is otherwise complete.",
    "FindProductPage: the Page extension of Shop.Infrastructure is not in the input. It is assumed to count pages from 1, i.e. Skip((page - 1) * size).Take(size), with no clamping of its arguments. If it counts from 0, the offset must be page * size.",
    "ShopCustomer.Name is mapped to the column Name by EF Core convention, because the input contains no configuration for ShopCustomer. The table also has a NOT NULL column DisplayName, and ShopContext applies every configuration in its assembly, so a configuration missing from the input could map Name to DisplayName; in that case FindCustomersByName must select and filter [DisplayName] AS [Name].",
    "No configuration for Payment is in the input either, so the EF Core table-per-hierarchy conventions are assumed: the column Discriminator holds the class names, 'CardPayment' and 'BankTransfer'.",
    "It is assumed that no global query filters or other model settings exist outside the files shown.",
    "The source is assumed to be compiled without nullable reference types, so ShopCustomer.Name is optional and a null name finds the rows whose Name is NULL. Properties over nullable columns are declared as string?.",
    "Payment is no longer abstract, because Dapper must instantiate it as the row class of FindPaymentsOfCustomer. That query returns the four members of Payment for every row, not CardPayment or BankTransfer instances, and does not filter on the discriminator, as EF Core does not for the root of a hierarchy.",
    "FindPaymentsOfCustomer orders by PaidAt only, as the source does; the order of payments with an equal PaidAt is undefined in both versions.",
    "FindCardPayments casts minAmount to decimal(18,2), because EF Core sends the parameter with that default precision and scale, which rounds values with more decimals.",
    "FindCustomerIdsByEmail reproduces the LIKE pattern of EF Core for EndsWith: wildcards are escaped, an empty domain finds all customers, a null domain finds none.",
    "ShopContext and ShopProductConfiguration have no file of their own in the translation; their mapping is contained in the SQL texts and the entity classes."
  ]
}
```
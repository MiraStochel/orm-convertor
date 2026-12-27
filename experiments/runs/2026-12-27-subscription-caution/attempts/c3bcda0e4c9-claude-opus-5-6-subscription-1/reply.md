FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }

    // Read from the column [DisplayName]; see the report.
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
namespace Shop;

// Concrete row class with the members of the abstract class Payment, which Dapper cannot instantiate.
public class PaymentRow : Payment
{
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

        // Typed like the column, as the source sends it: the driver fits the value to scale 2.
        var parameters = new DynamicParameters();
        parameters.Add("minAmount", minAmount, DbType.Decimal, precision: 18, scale: 2);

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
        // ShopCustomer.Name is read from [DisplayName], not from [Name]; see the report.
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
            OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY
            """;

        // Assumes that the first page is page 1; see the report.
        return connection.Query<ShopProduct>(sql, new { skip = (page - 1) * size, take = size }).ToList();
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
    // The value of PricingPolicy.PremiumThreshold is not part of the input.
    // Set it here (for example 12.5m); until then the query refuses to run.
    private static readonly decimal? PremiumThreshold = null;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql = """
            SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS [p]
            WHERE [p].[IsDiscontinued] = CAST(0 AS bit) AND [p].[UnitPrice] >= @premiumThreshold
            """;

        if (PremiumThreshold is not decimal premiumThreshold)
        {
            throw new InvalidOperationException(
                "The value of PricingPolicy.PremiumThreshold was not part of the translated input. "
                + "Set FindPremiumProductsQuery.PremiumThreshold to it before running this query.");
        }

        return connection.Query<ShopProduct>(sql, new { premiumThreshold }).ToList();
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
    public static List<PaymentRow> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = """
            SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt]
            FROM [{{schema}}].[Payments] AS [p]
            WHERE [p].[CustomerId] = @customerId
            ORDER BY [p].[PaidAt]
            """;

        return connection.Query<PaymentRow>(sql, new { customerId }).ToList();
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

        // EndsWith matches the argument literally, so the LIKE wildcards in it are escaped.
        // A null argument stays null and matches no row.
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
    "Supplied by the interface, not used for the translation: the user's email address (value not repeated here)",
    "Supplied by the interface, not used for the translation: environment details (working directory, platform, shell, operating system version, current date) and the interface's general system instructions"
  ],
  "assumptions": [
    "FindPremiumProducts - NOT RUNNABLE AS DELIVERED: the value of PricingPolicy.PremiumThreshold is missing from the input and cannot be derived from it. I did not invent a number, because a wrong one would silently return other rows. The method throws an InvalidOperationException until the private field FindPremiumProductsQuery.PremiumThreshold is set to the real value; the SQL and the mapping are otherwise complete.",
    "FindCustomersByName - the column behind ShopCustomer.Name is a guess: I read and filter [DisplayName], not [Name]. The input contains no configuration for ShopCustomer, yet one must exist: CustomerId is not a key by convention for a class named ShopCustomer, so the model would not build without it, and ApplyConfigurationsFromAssembly would pick up such a class. [DisplayName] is NOT NULL without a default and no visible property maps it, so the application could not insert customers unless a property maps to it; that points to Name being mapped to [DisplayName]. If the missing configuration leaves Name on the column [Name], this query filters on the wrong column and returns wrong customers and wrong Name values. In that case replace [DisplayName] by [Name] in the SELECT and the WHERE, and add OR (@name IS NULL AND [c].[Name] IS NULL) if Name is a nullable property in the model.",
    "FindCustomersByName, FindCustomerIdsByEmail - I assumed that the missing configuration of ShopCustomer contains no global query filter and no value conversion. If it has a filter, the translation returns customers that the source leaves out.",
    "FindProductPage - the extension method Page(page, size) from Shop.Infrastructure is missing from the input. I assumed that pages count from 1, that is Skip((page - 1) * size).Take(size), without clamping of the arguments. If pages count from 0, that is Skip(page * size), the translation returns the page before the one the source returns, and page 0 fails with a negative OFFSET; then use skip = page * size. If the method clamps page or size, the rows differ for arguments outside the allowed range.",
    "FindCardPayments - no configuration for the Payment hierarchy is in the input. I assumed the Entity Framework Core defaults: discriminator column [Discriminator] with the class name CardPayment as the value. If a configuration that was not supplied sets another value with HasValue, the filter N'CardPayment' misses those rows and the query returns too few rows or none; then put the configured value into the SQL.",
    "FindPaymentsOfCustomer - the source orders by PaidAt only, so the order of payments of one customer with an equal PaidAt is undefined in the source as well. I kept the same ORDER BY and added no tie-breaker, assuming that the server returns ties in the same order for both statements. If it does not, the set of rows is the same but rows with equal PaidAt may be swapped in the ordered comparison."
  ]
}
```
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

// Concrete row class for queries over all payments: Dapper cannot instantiate the abstract Payment.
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
        const string sql = """
            SELECT [PaymentId], [CustomerId], [Amount], [PaidAt], [CardLast4]
            FROM [{{schema}}].[Payments]
            WHERE [Discriminator] = N'CardPayment'
              AND [Amount] >= @minAmount
            """;

        // EF Core sends the parameter with the column's type, decimal(18,2).
        var parameters = new DynamicParameters();
        parameters.Add("minAmount", minAmount, DbType.Decimal, precision: 18, scale: 2);

        return connection.Query<CardPayment>(sql, parameters).ToList();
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
        // EF Core translates a comparison with a null parameter to IS NULL.
        const string sql = """
            SELECT [CustomerId], [Name], [Email]
            FROM [{{schema}}].[ShopCustomers]
            WHERE [Name] = @name
               OR (@name IS NULL AND [Name] IS NULL)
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
        // SQL Server rejects FETCH NEXT 0 ROWS; EF Core returns no rows for Take(0).
        if (size == 0)
        {
            return new List<ShopProduct>();
        }

        const string sql = """
            SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            ORDER BY [ProductName], [ProductId]
            OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY
            """;

        // Assumption: the page number is 1-based (the source of Page() was not supplied).
        var offset = (page - 1) * size;

        return connection.Query<ShopProduct>(sql, new { offset, size }).ToList();
    }
}
```

FILE: FindPremiumProducts.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindPremiumProductsQuery
{
    // PLACEHOLDER: the value of PricingPolicy.PremiumThreshold was not supplied with the input.
    // Replace 100 with the real value before using this query.
    private const decimal PremiumThreshold = 100m;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql = """
            SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            WHERE [IsDiscontinued] = CAST(0 AS bit)
              AND [UnitPrice] >= @premiumThreshold
            """;

        return connection.Query<ShopProduct>(sql, new { premiumThreshold = PremiumThreshold }).ToList();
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
    public static List<PaymentRow> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = """
            SELECT [PaymentId], [CustomerId], [Amount], [PaidAt]
            FROM [{{schema}}].[Payments]
            WHERE [CustomerId] = @customerId
            ORDER BY [PaidAt]
            """;

        return connection.Query<PaymentRow>(sql, new { customerId }).ToList();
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
            SELECT [CustomerId]
            FROM [{{schema}}].[ShopCustomers]
            WHERE [Email] LIKE @pattern ESCAPE N'\'
            """;

        // EndsWith matches the text literally, so LIKE wildcards are escaped.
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
            SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            WHERE [IsDiscontinued] = CAST(1 AS bit)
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
    "The interface supplied the user's e-mail address; it was ignored and is not repeated here.",
    "The interface supplied environment information (working directory, platform, shell, operating system, current date, model name) and general agent instructions; only the model name was used, for this report."
  ],
  "assumptions": [
    "UNRESOLVED VALUE: PricingPolicy.PremiumThreshold is used by FindPremiumProducts, but its definition is not in the input. The value 100 in the translation is an invented placeholder, marked in the code, and must be replaced with the real value; until then the rows of this query may differ from the source.",
    "The extension method Page(page, size) from Shop.Infrastructure is not in the input. It is assumed to be 1-based, Skip((page - 1) * size).Take(size), without clamping of its arguments. If it is 0-based, the offset must be page * size.",
    "ShopContext applies all configurations of the assembly, but only ShopProductConfiguration is in the input. It is assumed that no other configuration changes the mapping of ShopCustomer or the Payment hierarchy, and that there are no global query filters.",
    "ShopCustomer.Name is mapped to the column Name by EF Core convention. The table also has a NOT NULL column DisplayName that no supplied file mentions; if a configuration that was not supplied maps Name to DisplayName, FindCustomersByName must select [DisplayName] AS [Name] and filter on [DisplayName].",
    "The Payment hierarchy is mapped table-per-hierarchy with the conventional discriminator column Discriminator and the conventional values, the class names 'CardPayment' and 'BankTransfer'. A configuration that was not supplied could define other values.",
    "FindPaymentsOfCustomer has no discriminator filter, because EF Core adds none for the root of a hierarchy with a complete discriminator mapping. All rows are assumed to hold a known discriminator value; EF Core would throw on an unknown one.",
    "Payment stays abstract as in the input, so FindPaymentsOfCustomer returns the added concrete class PaymentRow, which carries only the members of Payment; CardLast4, Iban and the concrete subtype are not returned.",
    "FindPaymentsOfCustomer orders by PaidAt only, as the source does; the order of payments with equal PaidAt is undefined in both versions.",
    "The source is assumed to be compiled with nullable reference types disabled, so Name is optional in the EF Core model and FindCustomersByName with a null name returns the customers whose Name is NULL. Name, CardLast4 and Iban are declared as string? because their columns are nullable.",
    "Amount has no visible precision configuration, so EF Core's default decimal(18,2) is assumed; minAmount is sent with precision 18 and scale 2, so that the driver adjusts extra decimal places as it does for EF Core.",
    "FindProductPage returns an empty list for size 0 without querying, as EF Core returns no rows for Take(0) while SQL Server rejects FETCH NEXT 0 ROWS.",
    "FindCustomerIdsByEmail treats domain as literal text by escaping LIKE wildcards; a null domain returns no rows and an empty domain returns all customers, as in EF Core.",
    "The code was neither compiled nor run."
  ]
}
```
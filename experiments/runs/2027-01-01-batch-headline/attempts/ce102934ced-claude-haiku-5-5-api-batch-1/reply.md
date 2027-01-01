FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string? Name { get; set; }
    public string Email { get; set; } = string.Empty;
}

public abstract class Payment
{
    public int PaymentId { get; set; }
    public int CustomerId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaidAt { get; set; }
}

public class CardPayment : Payment
{
    public string? CardLast4 { get; set; }
}

public class BankTransfer : Payment
{
    public string? Iban { get; set; }
}

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: PaymentRow.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class PaymentRow
{
    public int PaymentId { get; set; }
    public int CustomerId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaidAt { get; set; }
}
```

FILE: FindCardPayments.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCardPaymentsQuery
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        const string sql = @"
SELECT p.PaymentId, p.CustomerId, p.Amount, p.PaidAt, p.CardLast4
FROM [{{schema}}].[Payments] AS p
WHERE p.Discriminator = N'CardPayment'
  AND p.Amount >= @minAmount;";

        return connection.Query<CardPayment>(sql, new { minAmount }).ToList();
    }
}
```

FILE: FindCustomersByName.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomersByNameQuery
{
    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string name)
    {
        const string sql = @"
SELECT c.CustomerId, c.Name, c.Email
FROM [{{schema}}].[ShopCustomers] AS c
WHERE c.Name = @name
   OR (c.Name IS NULL AND @name IS NULL);";

        return connection.Query<ShopCustomer>(sql, new { name }).ToList();
    }
}
```

FILE: FindProductPage.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindProductPageQuery
{
    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        const string sql = @"
SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
FROM [{{schema}}].[ShopProducts] AS p
ORDER BY p.ProductName, p.ProductId
OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY;";

        int offset = (page - 1) * size;

        return connection.Query<ShopProduct>(sql, new { offset, size }).ToList();
    }
}
```

FILE: FindPremiumProducts.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindPremiumProductsQuery
{
    // Placeholder for PricingPolicy.PremiumThreshold, which the input does not supply.
    private const decimal PremiumThreshold = 100.00m;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql = @"
SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.IsDiscontinued = 0
  AND p.UnitPrice >= @threshold;";

        return connection.Query<ShopProduct>(sql, new { threshold = PremiumThreshold }).ToList();
    }
}
```

FILE: FindPaymentsOfCustomer.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindPaymentsOfCustomerQuery
{
    public static List<PaymentRow> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = @"
SELECT p.PaymentId, p.CustomerId, p.Amount, p.PaidAt
FROM [{{schema}}].[Payments] AS p
WHERE p.CustomerId = @customerId
  AND p.Discriminator IN (N'BankTransfer', N'CardPayment')
ORDER BY p.PaidAt, p.PaymentId;";

        return connection.Query<PaymentRow>(sql, new { customerId }).ToList();
    }
}
```

FILE: FindCustomerIdsByEmail.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomerIdsByEmailQuery
{
    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string domain)
    {
        const string sql = @"
SELECT c.CustomerId
FROM [{{schema}}].[ShopCustomers] AS c
WHERE c.Email LIKE N'%' + REPLACE(REPLACE(REPLACE(REPLACE(@domain, N'\', N'\\'), N'%', N'\%'), N'_', N'\_'), N'[', N'\[') ESCAPE '\';";

        return connection.Query<dynamic>(sql, new { domain }).ToList();
    }
}
```

FILE: FindDiscontinuedProducts.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindDiscontinuedProductsQuery
{
    public static List<ShopProduct> FindDiscontinuedProducts(IDbConnection connection)
    {
        const string sql = @"
SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.IsDiscontinued = 1;";

        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic model; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs and ShopProductConfiguration.cs produce no file: they are EF Core only (DbContext, model configuration). Their schema and mapping facts are used directly in the SQL text, and no repository, configuration or context is produced.",
    "Shop.cs is translated to plain entity classes. ShopCustomer keeps only the columns the input maps (CustomerId, Name, Email); DisplayName is not mapped. Payment stays abstract; CardPayment and BankTransfer keep their inherited properties.",
    "Name, CardLast4 and Iban are typed string? because their columns are NULL. Non-null strings are initialised to string.Empty to avoid nullable warnings.",
    "The TPH discriminator values are the type names, as EF Core defaults them: 'CardPayment' and 'BankTransfer'. The data is assumed to hold no other discriminator values.",
    "FindCardPayments filters on Discriminator = 'CardPayment' as EF Core does for the derived type, and maps CardLast4 only (Iban is not read).",
    "FindPaymentsOfCustomer returns PaymentRow, which carries only the four members of Payment (PaymentId, CustomerId, Amount, PaidAt). It filters Discriminator IN ('BankTransfer', 'CardPayment') as EF Core does for the abstract base. It orders by PaidAt and adds PaymentId as a tie-breaker, since EF Core's order among equal PaidAt values is undefined.",
    "The Page extension from Shop.Infrastructure is not in the input. It is assumed to be 1-based: Skip((page - 1) * size).Take(size), translated to ORDER BY ... OFFSET ... FETCH NEXT. The offset is computed in C#. The translation assumes page is at least 1 and size is greater than 0.",
    "PricingPolicy.PremiumThreshold is not in the input. FindPremiumProducts uses a private constant PremiumThreshold = 100.00m as a placeholder. It must be replaced with the real value before the comparison is meaningful.",
    "FindCustomersByName compares with = and also matches NULL to NULL, because EF Core translates a comparison with a possibly null parameter that way. Case and accent sensitivity come from the column collation.",
    "FindCustomerIdsByEmail translates EndsWith(domain) as LIKE with a pattern of percent followed by the escaped domain. The escape covers backslash, percent, underscore and left bracket, with ESCAPE set to backslash. This avoids the trailing-space behaviour of LEN and RIGHT. Case and accent sensitivity come from the collation. Like the source, it has no ORDER BY.",
    "FindCustomerIdsByEmail returns List<dynamic> with one CustomerId column, as the task specifies for projections.",
    "FindPremiumProducts and FindDiscontinuedProducts have no ORDER BY, as in the source. FindCardPayments and FindCustomersByName have no ORDER BY either.",
    "CardLast4 is CHAR(4), so values are returned padded as stored, as EF Core would return them.",
    "Each query file holds a public static class named after its method with the suffix Query. The methods keep the names and parameter names of the source methods.",
    "The SQL is written as verbatim strings with the literal placeholder {{schema}} in every table reference. No connection, timeout or session setting is added by the translation.",
    "The translation has not been compiled or run against a database."
  ]
}
```
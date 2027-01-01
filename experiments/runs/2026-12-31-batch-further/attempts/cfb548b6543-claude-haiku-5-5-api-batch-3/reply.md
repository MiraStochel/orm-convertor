FILE: Shop.cs | CSharpEntity
```csharp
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

public class PaymentRow
{
    public int PaymentId { get; set; }
    public int CustomerId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaidAt { get; set; }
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
SELECT [PaymentId], [CustomerId], [Amount], [PaidAt], [CardLast4]
FROM [{{schema}}].[Payments]
WHERE [Discriminator] = N'CardPayment'
  AND [Amount] >= @minAmount";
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
SELECT [CustomerId], [Name], [Email]
FROM [{{schema}}].[ShopCustomers]
WHERE ([Name] = @name OR ([Name] IS NULL AND @name IS NULL))";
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
SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
FROM [{{schema}}].[ShopProducts]
ORDER BY [ProductName], [ProductId]
OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY";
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
    // The value of PricingPolicy.PremiumThreshold is not part of the input.
    // 0m is a placeholder and must be set to the value of PricingPolicy.PremiumThreshold.
    public static class PricingPolicy
    {
        public const decimal PremiumThreshold = 0m;
    }

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql = @"
SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
FROM [{{schema}}].[ShopProducts]
WHERE [IsDiscontinued] = 0
  AND [UnitPrice] >= @premiumThreshold";
        return connection.Query<ShopProduct>(sql, new { premiumThreshold = PricingPolicy.PremiumThreshold }).ToList();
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
SELECT [PaymentId], [CustomerId], [Amount], [PaidAt]
FROM [{{schema}}].[Payments]
WHERE [CustomerId] = @customerId
ORDER BY [PaidAt]";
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
SELECT [CustomerId]
FROM [{{schema}}].[ShopCustomers]
WHERE [Email] LIKE N'%' + REPLACE(REPLACE(REPLACE(REPLACE(@domain, N'\', N'\\'), N'%', N'\%'), N'_', N'\_'), N'[', N'\[') ESCAPE '\'";
        return connection.Query(sql, new { domain }).ToList();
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
SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
FROM [{{schema}}].[ShopProducts]
WHERE [IsDiscontinued] = 1";
        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs and ShopProductConfiguration.cs are EF Core only and have no Dapper counterpart; they are not translated (no repository, no configuration). Their facts are used: the tables and columns, the key, and the precision and length of the product columns.",
    "The TPH discriminator values are the EF Core defaults: the type names 'CardPayment' and 'BankTransfer'. The abstract base Payment is assumed to have no rows with discriminator 'Payment'.",
    "FindCardPayments filters on Discriminator = N'CardPayment', as EF Core does for ctx.CardPayments; the subtype has no further subtypes.",
    "FindPaymentsOfCustomer returns PaymentRow, which carries the four members of Payment (PaymentId, CustomerId, Amount, PaidAt). CardLast4 and Iban are not carried, and no discriminator filter is applied, because ctx.Payments has none.",
    "FindPaymentsOfCustomer orders by PaidAt only, without a tie-breaker, as the source does.",
    "The Page extension in Shop.Infrastructure is not part of the input. It is assumed to be Skip((page - 1) * size).Take(size) with 1-based pages, translated to OFFSET (page - 1) * size ROWS FETCH NEXT size ROWS ONLY after ORDER BY ProductName, ProductId. If Page is defined differently, the offset must change.",
    "FETCH NEXT requires size greater than zero; size 0 gives an SQL Server error, which may differ from the source's behavior.",
    "PricingPolicy.PremiumThreshold is not part of the input, so its value is unknown. The translation uses the placeholder 0m in a nested PricingPolicy class of FindPremiumProductsQuery. The placeholder must be replaced by the real value, or the results will not match the source.",
    "FindPremiumProducts keeps the threshold comparison as a parameter; the !IsDiscontinued condition becomes IsDiscontinued = 0 and the NOT NULL bit makes the two equivalent.",
    "FindCustomersByName uses null-safe equality, because EF Core applies C# null semantics to a nullable parameter: a null name matches rows where Name IS NULL.",
    "FindCustomerIdsByEmail translates EndsWith(domain) to LIKE with the pattern escaped for backslash, percent, underscore and left bracket, using ESCAPE '\\'. This gives a literal suffix match; the CI_AS collation makes it case-insensitive, as in the source. A null domain yields no rows, whereas the source throws.",
    "FindCustomerIdsByEmail returns List<dynamic> with a CustomerId member, as the task allows for projections.",
    "Nullable columns (Name, CardLast4, Iban) are mapped to string?. Non-nullable string columns are mapped to string with an empty default. ShopCustomer does not carry DisplayName, because the source does not read that column.",
    "The abstract class Payment is kept as in the input. It is not materialized by Dapper; CardPayment and BankTransfer inherit its members, which Dapper maps through the public inherited properties.",
    "Each query method is in a public static class named <Method>Query, as the form requires one public static class per file. Each file keeps the name of its input file with the .cs extension.",
    "Column names in the SQL are bracketed and the schema placeholder {{schema}} is written in every table reference. Literal 'CardPayment' is compared as N'CardPayment', matching the NVARCHAR discriminator.",
    "Dapper runs with its default buffered reads; ToList() materializes the results. Parameter names equal the anonymous-object property names."
  ]
}
```
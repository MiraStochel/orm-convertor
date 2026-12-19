FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string? Name { get; set; }
    public string Email { get; set; } = string.Empty;
}
```

FILE: Payment.cs | CSharpEntity
```csharp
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

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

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
using System.Data;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        const string sql = @"
SELECT [PaymentId], [CustomerId], [Amount], [PaidAt], [CardLast4]
FROM [{{schema}}].[Payments]
WHERE [Discriminator] = N'CardPayment' AND [Amount] >= @minAmount";

        return connection.Query<CardPayment>(sql, new { minAmount }).ToList();
    }
}
```

FILE: FindCustomersByName.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersByNameQuery
{
    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string name)
    {
        const string sql = @"
SELECT [CustomerId], [Name], [Email]
FROM [{{schema}}].[ShopCustomers]
WHERE [Name] = @name OR ([Name] IS NULL AND @name IS NULL)";

        return connection.Query<ShopCustomer>(sql, new { name }).ToList();
    }
}
```

FILE: FindProductPage.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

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
using System.Data;
using Dapper;

namespace Shop;

public static class FindPremiumProductsQuery
{
    private const decimal PremiumThreshold = 100.00m;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql = @"
SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
FROM [{{schema}}].[ShopProducts]
WHERE [IsDiscontinued] = 0 AND [UnitPrice] >= @premiumThreshold";

        return connection.Query<ShopProduct>(sql, new { premiumThreshold = PremiumThreshold }).ToList();
    }
}
```

FILE: FindPaymentsOfCustomer.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsOfCustomerQuery
{
    public static List<PaymentRow> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = @"
SELECT [PaymentId], [CustomerId], [Amount], [PaidAt]
FROM [{{schema}}].[Payments]
WHERE [CustomerId] = @customerId
ORDER BY [PaidAt], [PaymentId]";

        return connection.Query<PaymentRow>(sql, new { customerId }).ToList();
    }
}
```

FILE: FindCustomerIdsByEmail.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerIdsByEmailQuery
{
    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string domain)
    {
        const string sql = @"
SELECT [CustomerId]
FROM [{{schema}}].[ShopCustomers]
WHERE [Email] LIKE @pattern ESCAPE '\'";

        string pattern = "%" + EscapeLike(domain);

        return connection.Query(sql, new { pattern }).ToList();
    }

    private static string EscapeLike(string value)
    {
        return value
            .Replace("\\", "\\\\")
            .Replace("%", "\\%")
            .Replace("_", "\\_")
            .Replace("[", "\\[");
    }
}
```

FILE: FindDiscontinuedProducts.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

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
  "model": "Claude, by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table reference uses the schema placeholder {{schema}} in the form [{{schema}}].[Table].",
    "Shop.Infrastructure (the Page extension) was not supplied. Assumed 1-based paging: Skip((page - 1) * size).Take(size), translated to OFFSET (page - 1) * size ROWS FETCH NEXT size ROWS ONLY. Page and size are assumed to be positive; the translation does not guard against other values.",
    "PricingPolicy.PremiumThreshold was not supplied. The translation uses a placeholder constant of 100.00 in FindPremiumProductsQuery. The real value must be substituted before the result can be compared with the source.",
    "Discriminator values are the EF Core defaults for TPH: 'CardPayment' and 'BankTransfer' (the type names). FindCardPayments filters on 'CardPayment'. BankTransfer has no query.",
    "Payment stays abstract, and CardPayment and BankTransfer keep inheriting from it. Dapper maps inherited public properties, so Query<CardPayment> works.",
    "FindPaymentsOfCustomer returns PaymentRow, a concrete row class with the members of Payment (PaymentId, CustomerId, Amount, PaidAt). It reads no discriminator filter, because the source DbSet of Payment covers every type. ORDER BY PaidAt is followed by PaymentId as a tiebreaker so that rows with equal PaidAt have a stable order. EF itself does not add this tiebreaker.",
    "FindCustomersByName uses the null-matching form ([Name] = @name OR ([Name] IS NULL AND @name IS NULL)), which mirrors EF Core's null semantics for equality with a parameter.",
    "FindCustomerIdsByEmail translates EndsWith(domain) into LIKE with a '%' prefix and the wildcard characters %, _, [ and \\ escaped in C#, with ESCAPE '\\'. Collation is assumed to be the database default, as in EF.",
    "FindCustomerIdsByEmail returns List<dynamic> because it is a projection with one column CustomerId.",
    "ShopCustomer does not carry DisplayName, because the source entity does not have that property. The query selects only the columns the entity reads.",
    "Nullability: Name, CardLast4 and Iban are typed as string? because their columns are NULL. Other string properties are non-nullable with an empty-string default.",
    "CHAR(4) CardLast4 is returned as stored, so any padding in the database is kept as is.",
    "Each query method's class is named <MethodName>Query, because a C# class cannot share its name with a member.",
    "Shop.cs is split into one entity file per class. The using Shop.Infrastructure directive of FindProductPage.query.cs is dropped, since the translation does not use that namespace.",
    "ShopContext.cs and ShopProductConfiguration.cs are EF-only (DbContext and mapping configuration) and produce no translated file. The configured facts they carry (key, max length, non-Unicode Sku, precision 18,4) are reflected only in the column types and the entity types.",
    "The file names of the query files keep the input names, which already end in .cs."
  ]
}
```
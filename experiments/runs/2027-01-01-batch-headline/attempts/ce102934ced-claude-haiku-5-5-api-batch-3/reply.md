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
SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt], [p].[CardLast4]
FROM [{{schema}}].[Payments] AS [p]
WHERE [p].[Discriminator] = N'CardPayment' AND [p].[Amount] >= @minAmount";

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
SELECT [c].[CustomerId], [c].[Name], [c].[Email]
FROM [{{schema}}].[ShopCustomers] AS [c]
WHERE ([c].[Name] = @name) OR ([c].[Name] IS NULL AND @name IS NULL)";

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
SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS [p]
ORDER BY [p].[ProductName], [p].[ProductId]
OFFSET (@page - 1) * @size ROWS FETCH NEXT @size ROWS ONLY";

        return connection.Query<ShopProduct>(sql, new { page, size }).ToList();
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
    private const decimal PremiumThreshold = 100.00m;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql = @"
SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS [p]
WHERE [p].[IsDiscontinued] = 0 AND [p].[UnitPrice] >= @premiumThreshold";

        return connection.Query<ShopProduct>(sql, new { premiumThreshold = PremiumThreshold }).ToList();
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
SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt]
FROM [{{schema}}].[Payments] AS [p]
WHERE [p].[CustomerId] = @customerId
ORDER BY [p].[PaidAt], [p].[PaymentId]";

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
SELECT [c].[CustomerId]
FROM [{{schema}}].[ShopCustomers] AS [c]
WHERE [c].[Email] LIKE N'%' + REPLACE(REPLACE(REPLACE(REPLACE(@domain, N'\', N'\\'), N'%', N'\%'), N'_', N'\_'), N'[', N'\[') ESCAPE N'\'";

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
SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS [p]
WHERE [p].[IsDiscontinued] = 1";

        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.Infrastructure.Page (used by FindProductPage) is not in the input. Assumed 1-based paging: OFFSET (page - 1) * size ROWS FETCH NEXT size ROWS ONLY, with page >= 1 and size >= 1. If the real extension is 0-based or differs, FindProductPage must be changed. With size 0 the SQL raises an error, whereas EF Take(0) returns no rows.",
    "PricingPolicy.PremiumThreshold (used by FindPremiumProducts) is not in the input. The value 100.00 is a placeholder assumption and must be replaced by the real constant; until then FindPremiumProducts may not return the rows of the source.",
    "ShopContext.cs and ShopProductConfiguration.cs are not translated into files: they only configure EF Core, and the rules forbid configuration and repository code. Their relevant facts (schema, lengths, non-Unicode Sku, precision of UnitPrice) are carried by the explicit schema in the SQL and by the column types.",
    "Shop.cs is split into one entity file per class. Payment stays abstract; CardPayment and BankTransfer inherit its members, and Dapper maps inherited public properties.",
    "FindPaymentsOfCustomer returns PaymentRow, a plain class with the four members of Payment (PaymentId, CustomerId, Amount, PaidAt), because Payment is abstract and cannot be instantiated by Dapper. Discriminator, CardLast4 and Iban are not selected.",
    "FindPaymentsOfCustomer has no discriminator filter, because the source queries the abstract root, and all rows are assumed to carry 'CardPayment' or 'BankTransfer'. The discriminator values are EF's default type names.",
    "FindCardPayments filters Discriminator = N'CardPayment', which is the discriminator EF adds for the derived type CardPayment.",
    "FindPaymentsOfCustomer orders by PaidAt and then PaymentId. The source orders only by PaidAt, so the order of ties is undefined there; PaymentId is added as a deterministic tiebreaker.",
    "FindCustomersByName compares Name null-safely (matching null to null), as EF does for a nullable column compared with a C# == on a possibly null value. The comparison otherwise uses the database collation, as EF does.",
    "FindCustomerIdsByEmail translates EndsWith(domain) to LIKE with the parameter escaped for %, _, [ and \\, and ESCAPE N'\\'. This keeps the literal suffix semantics of EF; case and trailing-space behaviour follow SQL_Latin1_General_CP1_CI_AS. It returns List<dynamic> with the column CustomerId.",
    "Entity properties carry only the columns the entity reads: ShopCustomer has no DisplayName, ShopProduct and the payment classes have no unselected columns. Nullable columns (Name, CardLast4, Iban) are string?; NOT NULL strings are initialised to string.Empty.",
    "Query classes are named with a Query suffix (for example FindCardPaymentsQuery) because a class and a method cannot share a name in C#. Each file keeps the file name of its input.",
    "The using Shop.Infrastructure directive of FindProductPage is dropped, because the paging is now in SQL and the namespace is not available to the caller.",
    "Queries without ORDER BY in the source (FindCardPayments, FindCustomersByName, FindCustomerIdsByEmail, FindPremiumProducts, FindDiscontinuedProducts) have no ORDER BY here either.",
    "The caller's session settings and the default mapping of Dapper are assumed: DATETIME2 maps to DateTime, DECIMAL to decimal, BIT to bool, and CHAR(4) returns its stored value as stored.",
    "A null domain passed to FindCustomerIdsByEmail is sent as NULL and returns no rows, whereas EF throws an ArgumentNullException. This edge case is not reproduced."
  ]
}
```
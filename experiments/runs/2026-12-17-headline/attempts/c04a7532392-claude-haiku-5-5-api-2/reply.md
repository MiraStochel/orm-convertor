FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }
}
```

FILE: Payment.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Payments", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    public int ProductId { get; set; }
    public string? ProductName { get; set; }
    public string? Sku { get; set; }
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
using System.Data;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        const string sql = """
            SELECT [PaymentId], [CustomerId], [Amount], [PaidAt], [CardLast4]
            FROM [{{schema}}].[Payments]
            WHERE [Discriminator] = N'CardPayment' AND [Amount] >= @minAmount
            """;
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
        const string sql = """
            SELECT [CustomerId], [Name], [Email]
            FROM [{{schema}}].[ShopCustomers]
            WHERE [Name] = @name
            """;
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
        const string sql = """
            SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            ORDER BY [ProductName], [ProductId]
            OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY
            """;
        return connection.Query<ShopProduct>(sql, new { offset = (page - 1) * size, size }).ToList();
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
    private const decimal PremiumThreshold = 100m;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql = """
            SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            WHERE [IsDiscontinued] = 0 AND [UnitPrice] >= @premiumThreshold
            """;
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
        const string sql = """
            SELECT [PaymentId], [CustomerId], [Amount], [PaidAt]
            FROM [{{schema}}].[Payments]
            WHERE [CustomerId] = @customerId
            ORDER BY [PaidAt], [PaymentId]
            """;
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
        const string sql = """
            SELECT [CustomerId]
            FROM [{{schema}}].[ShopCustomers]
            WHERE [Email] LIKE N'%' + @pattern ESCAPE N'\'
            """;
        string? pattern = domain is null ? null : EscapeLike(domain);
        return connection.Query<dynamic>(sql, new { pattern }).ToList();
    }

    private static string EscapeLike(string value) =>
        value.Replace("\\", "\\\\")
             .Replace("%", "\\%")
             .Replace("_", "\\_")
             .Replace("[", "\\[");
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
        const string sql = """
            SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            WHERE [IsDiscontinued] = 1
            """;
        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names follow EF Core conventions: DbSet property names are used, giving ShopCustomers, ShopProducts and Payments, all in schema {{schema}}; column names equal property names.",
    "Payment, CardPayment and BankTransfer form a TPH hierarchy in table Payments with the default discriminator column Discriminator and default values CardPayment and BankTransfer; Payment is abstract, so no rows carry a root discriminator value.",
    "Nullability of columns follows EF Core inference for a project without nullable reference types: string properties map to nullable columns and are typed string? here; int, decimal, bool and DateTime columns are not nullable.",
    "PricingPolicy.PremiumThreshold is not in the input and cannot be referenced by the translation. Assumed value 100m as a private constant in FindPremiumProducts; it must be replaced with the real threshold for the comparison to be valid.",
    "Shop.Infrastructure.Page is not in the input. Assumed semantics: 1-based page, Skip((page - 1) * size).Take(size), translated to OFFSET (page - 1) * size ROWS FETCH NEXT size ROWS ONLY. If the real helper is 0-based or differs, FindProductPage must change. Page below 1 or size below 1 yields a SQL error for negative offset or zero fetch.",
    "FindProductPage orders by ProductName then ProductId, as the source does.",
    "FindPaymentsOfCustomer orders by PaidAt and adds PaymentId as a tie-breaker, because the source leaves the order of rows with equal PaidAt undefined. Without the tie-breaker the order among ties is not guaranteed to match.",
    "PaymentRow is the row class for FindPaymentsOfCustomer. It carries the four members of Payment (PaymentId, CustomerId, Amount, PaidAt) and no subtype members, since the source returns Payment and the members of Payment are what the request requires.",
    "FindCustomerIdsByEmail returns List<dynamic> with one column CustomerId, as the request specifies, although the source returns List<int>.",
    "EndsWith(domain) is translated to LIKE with the domain escaped for the wildcards %, _ and [ and the backslash escape character, so the match is a literal suffix match as in EF Core. A null domain yields no rows, as the NULL pattern does in SQL.",
    "FindCardPayments, FindCustomersByName, FindPremiumProducts, FindDiscontinuedProducts and FindCustomerIdsByEmail have no ordering in the source, so none is added.",
    "ShopContext.cs and ShopProductConfiguration.cs produce no file, because the request excludes configuration and no repository class. Their information is carried into the Table attributes, the SQL text and the entity types. The configured maximum lengths, the Unicode setting, the precision and the ValueGeneratedNever setting do not change which rows are read.",
    "Table attributes on the entity classes are documentation only; Dapper does not read them. The Table attribute is placed on the root Payment class only, since CardPayment and BankTransfer share its table.",
    "Dapper maps columns to properties by case-insensitive name and ignores unmapped columns; the queries select only the columns each row class needs.",
    "No database driver, connection string or transaction handling is included; the caller supplies an open IDbConnection."
  ]
}
```
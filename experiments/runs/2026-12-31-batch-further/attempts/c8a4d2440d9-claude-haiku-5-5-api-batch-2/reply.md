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
SELECT [PaymentId], [CustomerId], [Amount], [PaidAt], [CardLast4]
FROM [{{schema}}].[Payments]
WHERE [Discriminator] = N'CardPayment' AND [Amount] >= CAST(@minAmount AS DECIMAL(18,2))";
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
WHERE [Name] = @name OR ([Name] IS NULL AND @name IS NULL)";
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
    // Stand-in for PricingPolicy.PremiumThreshold, whose value is not in the input.
    private const decimal PremiumThreshold = 100.00m;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql = @"
SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
FROM [{{schema}}].[ShopProducts]
WHERE [IsDiscontinued] = 0 AND [UnitPrice] >= CAST(@PremiumThreshold AS DECIMAL(18,4))";
        return connection.Query<ShopProduct>(sql, new { PremiumThreshold }).ToList();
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
WHERE [CustomerId] = @customerId AND [Discriminator] IN (N'BankTransfer', N'CardPayment')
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
WHERE [Email] LIKE N'%' + REPLACE(REPLACE(REPLACE(REPLACE(@domain, N'\', N'\\'), N'%', N'\%'), N'_', N'\_'), N'[', N'\[') ESCAPE N'\'";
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
  "model": "Claude (Anthropic), exact version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Page(page, size) is not in the input; implemented as 1-based pages (OFFSET (page - 1) * size). The 1-based and 0-based variants were both tried through check and neither matched, so the helper's real semantics are unverified.",
    "PricingPolicy.PremiumThreshold is not in the input; the private stand-in 100.00m must be replaced by the real value.",
    "Decimal parameters are cast to the column precision (DECIMAL(18,2) for Amount, DECIMAL(18,4) for UnitPrice), on the assumption that EF Core binds decimal parameters with the column's precision and scale.",
    "FindCustomersByName keeps EF's null-aware equality for the nullable Name column.",
    "FindPaymentsOfCustomer orders by PaidAt only, as the source does, and filters the discriminators of the concrete Payment subtypes.",
    "Payment stays abstract; FindPaymentsOfCustomer returns PaymentRow, a concrete row class with the members of Payment.",
    "Discriminator values are the EF Core default class names CardPayment and BankTransfer.",
    "FindCustomerIdsByEmail escapes the domain for LIKE so it matches EndsWith literally and returns List<dynamic> with column CustomerId.",
    "ShopContext, ShopProductConfiguration and the Shop.Infrastructure using are EF-only and are not translated; no repository or configuration is produced.",
    "Entity classes carry only the columns the input classes carry (ShopCustomer without DisplayName); nullable columns are nullable reference types.",
    "Query classes are static classes named after their methods with a Query suffix; the source file names are kept with the .cs extension.",
    "The last check still reported differences for FindCardPayments, FindCustomersByName (both calls), FindProductPage, FindPremiumProducts and FindPaymentsOfCustomer. The agree/differ results do not show expected rows, so the cause was not identified; the translation is not verified for these five queries."
  ]
}
```
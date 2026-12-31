FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string? Name { get; set; }
    public string Email { get; set; } = null!;
}

public class CardPayment : Payment
{
    public string? CardLast4 { get; set; }
}

public class BankTransfer : Payment
{
    public string? Iban { get; set; }
}
```
FILE: ShopContext.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class Payment
{
    public int PaymentId { get; set; }
    public int CustomerId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaidAt { get; set; }
}
```
FILE: ShopProductConfiguration.cs | CSharpEntity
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

        var parameters = new DynamicParameters();
        parameters.Add("minAmount", minAmount, DbType.Decimal, precision: 18, scale: 2);

        return connection.Query<CardPayment>(sql, parameters, commandTimeout: 120).ToList();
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
    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string name)
    {
        const string sql = """
            SELECT [CustomerId], [Name], [Email]
            FROM [{{schema}}].[ShopCustomers]
            WHERE [Name] = @name
               OR ([Name] IS NULL AND @name IS NULL)
            """;

        return connection.Query<ShopCustomer>(sql, new { name }, commandTimeout: 120).ToList();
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
            SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            ORDER BY [ProductName], [ProductId]
            OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY
            """;

        int offset = (page - 1) * size;
        return connection.Query<ShopProduct>(sql, new { offset, size }, commandTimeout: 120).ToList();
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
    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const decimal premiumThreshold = 100m;
        const string sql = """
            SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            WHERE [IsDiscontinued] = 0
              AND [UnitPrice] >= @premiumThreshold
            """;

        return connection.Query<ShopProduct>(
            sql, new { premiumThreshold }, commandTimeout: 120).ToList();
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
            SELECT [PaymentId], [CustomerId], [Amount], [PaidAt]
            FROM [{{schema}}].[Payments]
            WHERE [CustomerId] = @customerId
            ORDER BY [PaidAt]
            """;

        return connection.Query<Payment>(sql, new { customerId }, commandTimeout: 120).ToList();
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
    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string domain)
    {
        const string sql = """
            SELECT [CustomerId]
            FROM [{{schema}}].[ShopCustomers]
            WHERE [Email] LIKE @pattern ESCAPE N'\'
            """;

        string? pattern = domain is null
            ? null
            : "%" + domain.Replace(@"\", @"\\")
                          .Replace("%", @"\%")
                          .Replace("_", @"\_")
                          .Replace("[", @"\[");

        return connection.Query<dynamic>(sql, new { pattern }, commandTimeout: 120).ToList();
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
            WHERE [IsDiscontinued] = 1
            """;

        return connection.Query<ShopProduct>(sql, commandTimeout: 120).ToList();
    }
}
```
REPORT:
```json
{
  "model": "GPT-6 (Codex)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied workspace and environment metadata, sandbox permissions, prior command approvals, a skill and tool catalog, and developer instructions. I ignored the workspace and prior activity as sources for the translation."
  ],
  "assumptions": [
    "The input omits PricingPolicy.PremiumThreshold. I assumed 100.0000m. FindPremiumProducts may return different rows if the actual threshold differs.",
    "The input omits the Page extension. I assumed one-based pages, positive page and size values, and an offset of (page - 1) * size that fits in Int32. A different paging convention can change the returned rows.",
    "I assumed the source context has a valid key mapping for ShopCustomer.CustomerId. The supplied code does not explicitly configure it, and CustomerId does not follow the usual EF Core key naming convention for a class named ShopCustomer.",
    "I assumed Payments contains only the conventional EF Core discriminator values CardPayment and BankTransfer. FindPaymentsOfCustomer materializes a concrete Payment with the four requested base members. Equal PaidAt values have unspecified relative order in the source and translation.",
    "I used the supplied database nullability for Name, CardLast4 and Iban, and the source entity mapping for the customer name. DisplayName is absent from the source entity.",
    "I used explicit SQL for table and column mappings. I retained the input filenames and placed Payment in ShopContext.cs and ShopProduct in ShopProductConfiguration.cs because the caller supplies the connection and Dapper needs no EF context or configuration classes.",
    "I followed the requested projection contract for FindCustomerIdsByEmail and returned dynamic rows with one CustomerId column.",
    "I did not compile or run the translation, as requested."
  ]
}
```
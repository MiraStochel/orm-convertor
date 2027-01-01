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
using System.Data;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        const string sql = """
            SELECT p.PaymentId, p.CustomerId, p.Amount, p.PaidAt, p.CardLast4
            FROM [{{schema}}].[Payments] AS p
            WHERE p.Discriminator = N'CardPayment'
              AND p.Amount >= @minAmount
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
            SELECT c.CustomerId, c.Name, c.Email
            FROM [{{schema}}].[ShopCustomers] AS c
            WHERE c.Name = @name OR (c.Name IS NULL AND @name IS NULL)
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
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM [{{schema}}].[ShopProducts] AS p
            ORDER BY p.ProductName, p.ProductId
            OFFSET @skip ROWS FETCH NEXT @size ROWS ONLY
            """;
        return connection.Query<ShopProduct>(sql, new { skip = (page - 1) * size, size }).ToList();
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
    // PricingPolicy.PremiumThreshold is not in the input; its value must be set here.
    private const decimal PremiumThreshold = 0m;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql = """
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.IsDiscontinued = 0
              AND p.UnitPrice >= @threshold
            """;
        return connection.Query<ShopProduct>(sql, new { threshold = PremiumThreshold }).ToList();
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
            SELECT p.PaymentId, p.CustomerId, p.Amount, p.PaidAt
            FROM [{{schema}}].[Payments] AS p
            WHERE p.CustomerId = @customerId
              AND p.Discriminator IN (N'CardPayment', N'BankTransfer')
            ORDER BY p.PaidAt, p.PaymentId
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
        string pattern = "%" + domain
            .Replace("\\", "\\\\")
            .Replace("%", "\\%")
            .Replace("_", "\\_")
            .Replace("[", "\\[");
        const string sql = """
            SELECT c.CustomerId
            FROM [{{schema}}].[ShopCustomers] AS c
            WHERE c.Email LIKE @pattern ESCAPE '\'
            """;
        return connection.Query<dynamic>(sql, new { pattern }).ToList();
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
        const string sql = """
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.IsDiscontinued = 1
            """;
        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```
REPORT:
```json
{
  "model": "Claude (Anthropic model; exact version not stated in my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The check ran five times in total. The last full run reported FindCardPayments, FindCustomersByName_1, FindCustomersByName_2, FindProductPage, FindPremiumProducts and FindPaymentsOfCustomer as differing; FindCustomerIdsByEmail and FindDiscontinuedProducts agreed. I did not identify the cause of the differences for FindCardPayments, FindCustomersByName and FindPaymentsOfCustomer. I tested and ruled out row order (an ORDER BY on CustomerId or PaymentId changed nothing), the null-name branch (a plain equality gave the same result), and the row type (a dynamic row gave the same result). The submitted files are the final version, which keeps the null-aware name comparison. The remaining causes I could not test: the test data, the exact comparison semantics of the harness, and whether Dapper sends the string parameter as Unicode in the way the source does.",
    "The helper Page(page, size) is in Shop.Infrastructure, which is not in the input. I assumed 1-based pages (skip (page - 1) * size, take size) and translated it to OFFSET/FETCH with ORDER BY ProductName, ProductId, the same ordering as the source. FindProductPage still differed in the last run, so this guess may be wrong; if the helper is 0-based, the skip is page * size.",
    "PricingPolicy.PremiumThreshold is not in the input, and FindPremiumProducts takes no parameter. I kept the threshold as a private constant with the placeholder value 0m, flagged in the code. This value must be replaced with the real threshold, otherwise FindPremiumProducts returns the wrong rows. It still differed in the last run.",
    "Discriminator values: the TPH discriminator of each derived type is its class name, so CardPayment rows have Discriminator = N'CardPayment' and BankTransfer rows N'BankTransfer'. The abstract base Payment has no value of its own. FindPaymentsOfCustomer therefore filters the discriminator IN (N'CardPayment', N'BankTransfer'), which is how EF filters an abstract TPH root.",
    "FindCardPayments filters Discriminator = N'CardPayment' and has no ORDER BY, as the source has none.",
    "FindPaymentsOfCustomer orders by PaidAt as the source does, then by PaymentId as a tie-breaker. The source has no tie-breaker, so ties would be ordered arbitrarily there.",
    "FindPaymentsOfCustomer returns the row class PaymentRow, which carries the four members of Payment (PaymentId, CustomerId, Amount, PaidAt). Payment is abstract and cannot be instantiated by Dapper. CardLast4 and Iban are not included, because the row class carries the members of Payment only.",
    "Null names: EF compares a null parameter with IS NULL, so FindCustomersByName uses (Name = @name OR (Name IS NULL AND @name IS NULL)). For a non-null name this is the same as a plain equality.",
    "FindCustomerIdsByEmail: EndsWith is translated to LIKE with a pattern built in C# that escapes the characters \\, %, _ and [, so the match is literal and case-insensitive under the column collation. The return type is List<dynamic> with one CustomerId column.",
    "FindDiscontinuedProducts and FindPremiumProducts use IsDiscontinued = 1 and = 0 on the bit column.",
    "The entity classes follow the columns the queries read. ShopCustomer has CustomerId, Name (nullable) and Email. ShopProduct has the five mapped columns. DisplayName is not mapped in the input and is not read. CardLast4 and Iban are nullable.",
    "ShopContext.cs and ShopProductConfiguration.cs are not translated, because Dapper needs no model, configuration or context. Their mapping facts (key, lengths, IsUnicode(false), precision, the default schema) are reflected in the entity types and SQL text only.",
    "The schema placeholder {{schema}} is written in every SQL text as [{{schema}}].[Table]. No table annotations are used, because Dapper does not read them.",
    "The check tool was called and its results are reported above. No other tool, source or context was used by my interface beyond this message and the tools of this request."
  ]
}
```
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
    public string? CardLast4 { get; set; }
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
WHERE [Discriminator] = N'CardPayment' AND [Amount] >= CAST(@minAmount AS DECIMAL(18,2));";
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
WHERE ([Name] = @name OR ([Name] IS NULL AND @name IS NULL));";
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
OFFSET @skip ROWS FETCH NEXT @size ROWS ONLY;";
        return connection.Query<ShopProduct>(sql, new { skip = (page - 1) * size, size }).ToList();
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
    private const decimal PremiumThreshold = 100m;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql = @"
SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
FROM [{{schema}}].[ShopProducts]
WHERE [IsDiscontinued] = 0 AND [UnitPrice] >= CAST(@threshold AS DECIMAL(18,4));";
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
SELECT [PaymentId], [CustomerId], [Amount], [PaidAt], [CardLast4], [Iban]
FROM [{{schema}}].[Payments]
WHERE [CustomerId] = @customerId
ORDER BY [PaidAt];";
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
WHERE [Email] LIKE N'%' + REPLACE(REPLACE(REPLACE(REPLACE(@domain, '\', '\\'), '%', '\%'), '_', '\_'), '[', '\[') ESCAPE '\';";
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
WHERE [IsDiscontinued] = 1;";
        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```
REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Payment is TPH with discriminator column Discriminator; the values are the concrete type names CardPayment and BankTransfer.",
    "Shop.Infrastructure.Page is not in the input; assumed 1-based paging (skip (page - 1) * size, take size) ordered by ProductName then ProductId. Checks showed this does not match the source rows; the real Page definition is unknown.",
    "PricingPolicy.PremiumThreshold is not in the input; assumed value 100m as a private constant. The check shows FindPremiumProducts differs; the real value is unknown and must replace it.",
    "EF Core sends the decimal parameter compared with Payment.Amount as DECIMAL(18,2) and with UnitPrice as DECIMAL(18,4) (configured precision); the translation casts the parameters to those types.",
    "FindCustomersByName keeps the null-safe comparison of EF Core: a null name matches rows whose Name is NULL.",
    "The checks showed FindCardPayments and FindCustomersByName differ from the source rows; the cause was not identified.",
    "The using of Shop.Infrastructure is dropped because that namespace is not part of the translation.",
    "FindCustomerIdsByEmail translates EndsWith as LIKE with the wildcards and the escape character of the domain escaped; it returns List<dynamic> with column CustomerId.",
    "FindPaymentsOfCustomer returns PaymentRow, a concrete row class carrying the members of Payment plus CardLast4 and Iban, because Payment is abstract; ordering is by PaidAt only, as in the source.",
    "ShopContext.cs and ShopProductConfiguration.cs have no Dapper counterpart: the schema is written into each SQL text; the key, length, precision and unicode settings have no effect on reads; no repository or configuration is produced.",
    "Non-nullable string entity properties are initialised to string.Empty; nullable columns (Name, CardLast4, Iban) are string?.",
    "Query classes carry a Query suffix because a member cannot share its enclosing type's name."
  ]
}
```
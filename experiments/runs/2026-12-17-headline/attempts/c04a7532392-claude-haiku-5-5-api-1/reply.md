FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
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

FILE: FindCardPayments.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCardPaymentsQuery
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        const string sql = """
            SELECT PaymentId, CustomerId, Amount, PaidAt, CardLast4
            FROM {{schema}}.Payments
            WHERE Discriminator = 'CardPayment'
              AND Amount >= @minAmount
            """;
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
        const string sql = """
            SELECT CustomerId, Name, Email
            FROM {{schema}}.ShopCustomers
            WHERE Name = @name
            """;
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
        const string sql = """
            SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued
            FROM {{schema}}.ShopProducts
            ORDER BY ProductName, ProductId
            OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY
            """;
        return connection.Query<ShopProduct>(sql, new { offset = (page - 1) * size, size }).ToList();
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
    private static class PricingPolicy
    {
        // Placeholder: PricingPolicy is not part of the input; replace the value with the real threshold.
        public const decimal PremiumThreshold = 100.00m;
    }

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql = """
            SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued
            FROM {{schema}}.ShopProducts
            WHERE IsDiscontinued = 0
              AND UnitPrice >= @premiumThreshold
            """;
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
        const string sql = """
            SELECT PaymentId, CustomerId, Amount, PaidAt
            FROM {{schema}}.Payments
            WHERE CustomerId = @customerId
              AND Discriminator IN ('CardPayment', 'BankTransfer')
            ORDER BY PaidAt, PaymentId
            """;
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
        string pattern = "%" + domain
            .Replace("\\", "\\\\")
            .Replace("%", "\\%")
            .Replace("_", "\\_")
            .Replace("[", "\\[");
        const string sql = """
            SELECT CustomerId
            FROM {{schema}}.ShopCustomers
            WHERE Email LIKE @pattern ESCAPE '\'
            """;
        return connection.Query<dynamic>(sql, new { pattern }).ToList();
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
        const string sql = """
            SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued
            FROM {{schema}}.ShopProducts
            WHERE IsDiscontinued = 1
            """;
        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Tables are named after their DbSet properties: ShopCustomers, ShopProducts and Payments, in the schema {{schema}}; columns are named after the properties.",
    "Payment is a TPH hierarchy with the EF default discriminator column 'Discriminator' and the values 'CardPayment' and 'BankTransfer' (the type names). Payment is abstract, so no row has a 'Payment' discriminator.",
    "CardPayment and BankTransfer keep their inheritance from Payment; Dapper maps inherited properties. Payment stays abstract and is not queried directly.",
    "FindCardPayments filters Discriminator = 'CardPayment'; FindPaymentsOfCustomer filters Discriminator IN ('CardPayment', 'BankTransfer'), as EF does for the abstract root. Neither query has an ORDER BY, as in the source.",
    "FindPaymentsOfCustomer returns PaymentRow, a non-abstract row class with the four members of Payment only (PaymentId, CustomerId, Amount, PaidAt). Its order is PaidAt, then PaymentId as a tie-breaker added to the source's OrderBy(PaidAt).",
    "The Page extension in namespace Shop.Infrastructure is not in the input. It is assumed to be 1-based: Skip((page - 1) * size).Take(size), translated as OFFSET (page - 1) * size ROWS FETCH NEXT size ROWS ONLY. The using of Shop.Infrastructure is dropped because the namespace is not translated. If Page is zero-based, the offset must be page * size.",
    "PricingPolicy.PremiumThreshold is not in the input. A placeholder value of 100.00 is used in a private nested class inside FindPremiumProductsQuery. The real value must replace it, or the premium query will return the wrong rows.",
    "ShopCustomer.Name, ShopCustomer.Email, ShopProduct.ProductName and ShopProduct.Sku are NOT NULL, as EF convention makes non-nullable reference types required. CardLast4 and Iban are nullable because they are shared TPH columns.",
    "string.EndsWith(domain) is translated as a literal suffix match: the domain is escaped for LIKE (backslash, %, _ and [ escaped with ESCAPE '\\') and the pattern is '%' + escaped domain.",
    "FindCustomerIdsByEmail returns List<dynamic> with one column CustomerId, as the spec requires for a projection.",
    "Booleans are compared as bit values (IsDiscontinued = 0 or 1). Decimal, datetime2 and string parameters are passed as Dapper's default SQL Server types.",
    "The query classes are named FindXxxQuery because a class cannot share its name with the method it holds (CS0542).",
    "ShopContext and ShopProductConfiguration are not translated: the rules forbid repository and configuration code. Their relevant facts are reflected only in the SQL: default schema, table names, the ProductId key, and the ProductName, Sku and UnitPrice mappings, none of which need a Dapper counterpart.",
    "FindProductPage uses page and size as given, with the offset computed in C# as (page - 1) * size, so an int overflow would wrap rather than raise a SQL error.",
    "Dapper's Query buffers results by default, so List results are produced by ToList() on the returned sequence."
  ]
}
```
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
SELECT [PaymentId], [CustomerId], [Amount], [PaidAt], [CardLast4]
FROM [{{schema}}].[Payments]
WHERE [Discriminator] = N'CardPayment'
  AND [Amount] >= CAST(@minAmount AS DECIMAL(18,2));";

        return connection.Query<CardPayment>(sql, new { minAmount }).AsList();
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
WHERE ([Name] = @name OR (@name IS NULL AND [Name] IS NULL));";

        return connection.Query<ShopCustomer>(sql, new { name }).AsList();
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
        if (size <= 0)
        {
            return new List<ShopProduct>();
        }

        int offset = (page - 1) * size;

        const string sql = @"
SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
FROM [{{schema}}].[ShopProducts]
ORDER BY [ProductName], [ProductId]
OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY;";

        return connection.Query<ShopProduct>(sql, new { offset, size }).AsList();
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
    // Placeholder: PricingPolicy is not part of the input. Its real value must be substituted.
    internal static class PricingPolicy
    {
        public const decimal PremiumThreshold = 100.00m;
    }

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql = @"
SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
FROM [{{schema}}].[ShopProducts]
WHERE [IsDiscontinued] = 0
  AND [UnitPrice] >= CAST(@premiumThreshold AS DECIMAL(18,4));";

        return connection.Query<ShopProduct>(sql, new { premiumThreshold = PricingPolicy.PremiumThreshold }).AsList();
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
ORDER BY [PaidAt];";

        return connection.Query<PaymentRow>(sql, new { customerId }).AsList();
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

        const string sql = @"
SELECT [CustomerId]
FROM [{{schema}}].[ShopCustomers]
WHERE [Email] LIKE @pattern ESCAPE '\';";

        return connection.Query(sql, new { pattern }).AsList();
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

        return connection.Query<ShopProduct>(sql).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input's Shop.Infrastructure.Page(page, size) extension is not in the input. It is assumed to mean Skip((page - 1) * size).Take(size), i.e. page is 1-based. Pages below 1 are not handled and produce a negative offset, which SQL Server rejects.",
    "FindProductPage returns an empty list when size is 0 or less, because SQL Server rejects FETCH NEXT 0 ROWS. The behaviour of the real Page helper for such sizes is unknown.",
    "PricingPolicy.PremiumThreshold is not in the input. The translation carries a placeholder nested class PricingPolicy with PremiumThreshold = 100.00m. The real value must be substituted before FindPremiumProducts can match the source. The nested class keeps the file compilable on its own.",
    "The query classes are named with a Query suffix (FindCardPaymentsQuery, and so on), because a method may not carry the name of its enclosing class.",
    "The Payment hierarchy is single-table (TPH) with the EF Core default discriminator: the discriminator values are 'CardPayment' and 'BankTransfer', and the table holds no other values. Payment is abstract, so it has no discriminator value of its own.",
    "FindCardPayments filters on Discriminator = N'CardPayment' and maps into CardPayment, which inherits the Payment members. Dapper maps inherited public properties.",
    "FindPaymentsOfCustomer runs on the abstract base type, so it does not filter on Discriminator. Dapper cannot instantiate an abstract class, so the result is a concrete row class, PaymentRow, which carries only the members of Payment. CardLast4, Iban and the subtype are not part of its rows.",
    "FindPaymentsOfCustomer orders only by PaidAt, as the source does, without a tie-breaker. Rows with equal PaidAt may come back in any order.",
    "The decimal parameters are wrapped in CAST(... AS DECIMAL(18,2)) for minAmount and CAST(... AS DECIMAL(18,4)) for the premium threshold. This mirrors the precision and scale that EF Core gives a comparison parameter, so that the value is rounded the same way.",
    "FindCustomersByName handles a null name as EF Core does for a null parameter: it matches rows where Name IS NULL. Otherwise it compares with =, under the column collation.",
    "FindCustomerIdsByEmail translates EndsWith(domain) as LIKE with a pattern of '%' followed by the domain, with the wildcards %, _ and [ and the backslash escaped by a backslash (ESCAPE '\\'). Trailing spaces in the domain are significant under LIKE. I assumed that EF Core also matches them this way; this is not verified.",
    "FindCustomerIdsByEmail returns List<dynamic> with one column CustomerId, as the specification asks for a projection. It is therefore not a List<int>, as the source method returns.",
    "ShopContext.cs and ShopProductConfiguration.cs are EF Core configuration and are not translated into code. Their mapping facts (table and column names, string lengths, IsUnicode(false) for Sku, precision 18,4 for UnitPrice, ValueGeneratedNever for ProductId) are reflected in the SQL and entity types. No repository or configuration is produced.",
    "Entity classes take nullability from the database: Name, CardLast4 and Iban are nullable, and NOT NULL columns are non-nullable with empty-string initializers.",
    "Column and parameter names in the SQL follow the input's property names. Dapper matches columns to properties case-insensitively.",
    "Every table is written as [{{schema}}].[TableName] in the SQL text, as the rules require. The SQL uses T-SQL OFFSET/FETCH paging and no table is created or altered.",
    "The input's query files carry no namespace and no class, so the translation places each query in a public static class in namespace Shop."
  ]
}
```
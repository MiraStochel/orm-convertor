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

public class Payment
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
            SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt], [p].[CardLast4]
            FROM [{{schema}}].[Payments] AS [p]
            WHERE [p].[Discriminator] = N'CardPayment' AND [p].[Amount] >= @minAmount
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
    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string? name)
    {
        const string sql = """
            SELECT [c].[CustomerId], [c].[Name], [c].[Email]
            FROM [{{schema}}].[ShopCustomers] AS [c]
            WHERE [c].[Name] = @name OR ([c].[Name] IS NULL AND @name IS NULL)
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
            SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS [p]
            ORDER BY [p].[ProductName], [p].[ProductId]
            OFFSET (@page - 1) * @size ROWS FETCH NEXT @size ROWS ONLY
            """;

        return connection.Query<ShopProduct>(sql, new { page, size }).ToList();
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
            SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS [p]
            WHERE [p].[IsDiscontinued] = CAST(0 AS bit) AND [p].[UnitPrice] >= @premiumThreshold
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
    public static List<Payment> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = """
            SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt]
            FROM [{{schema}}].[Payments] AS [p]
            WHERE [p].[Discriminator] IN (N'BankTransfer', N'CardPayment')
              AND [p].[CustomerId] = @customerId
            ORDER BY [p].[PaidAt], [p].[PaymentId]
            """;

        return connection.Query<Payment>(sql, new { customerId }).ToList();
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
    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string? domain)
    {
        const string sql = """
            SELECT [c].[CustomerId]
            FROM [{{schema}}].[ShopCustomers] AS [c]
            WHERE [c].[Email] LIKE @domain ESCAPE N'\'
            """;

        string? pattern = domain is null
            ? null
            : "%" + domain
                .Replace("\\", "\\\\")
                .Replace("%", "\\%")
                .Replace("_", "\\_")
                .Replace("[", "\\[");

        return connection.Query<dynamic>(sql, new { domain = pattern }).ToList();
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
            SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS [p]
            WHERE [p].[IsDiscontinued] = CAST(1 AS bit)
            """;

        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder containing the user's account email address (a saved fact about the user); it was ignored, not used in the translation and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, model name, date); it was ignored except for naming the model in this report."
  ],
  "assumptions": [
    "ShopContext.cs and ShopProductConfiguration.cs have no Dapper counterpart (the answer may contain no configuration class); their mapping information (schema, table names, key, column types) is expressed in the SQL texts and entity property types instead.",
    "Tables are those named by the DbSet properties: ShopCustomers, ShopProducts and Payments (TPH for Payment/CardPayment/BankTransfer with the Discriminator column). The DisplayName column is not mapped by the source entity and is therefore not read.",
    "EF Core default discriminator values are the CLR type names: N'CardPayment' and N'BankTransfer'. FindPaymentsOfCustomer filters on these two values; rows with any other value would make EF fail to materialize, so the filter does not change the result for valid data.",
    "Payment is declared non-abstract in the translation because Dapper cannot instantiate an abstract class; FindPaymentsOfCustomer returns List<Payment> carrying the Payment members (PaymentId, CustomerId, Amount, PaidAt).",
    "FindPaymentsOfCustomer orders by PaidAt and then by PaymentId as a deterministic tie-breaker; the source leaves the order of equal PaidAt values undefined.",
    "The extension Page(page, size) from Shop.Infrastructure is not given; it is assumed to be 1-based: Skip((page - 1) * size).Take(size), translated to OFFSET (@page - 1) * @size ROWS FETCH NEXT @size ROWS ONLY.",
    "PricingPolicy.PremiumThreshold is not given; it is assumed to be the decimal 100 and is held as a private constant in the query class so that the file compiles on its own.",
    "c.Name == name follows EF Core's C# null semantics: equal values, or both null. The parameter is declared string? so that null can be passed.",
    "c.Email.EndsWith(domain) follows EF Core's SQL Server translation for a parameter: LIKE with the pattern '%' + escaped domain and ESCAPE N'\\', escaping \\, %, _ and [ on the client. A null domain yields no rows, and an empty domain matches every row.",
    "FindCustomerIdsByEmail returns List<dynamic>, one row per customer with the single column CustomerId.",
    "Nullable columns (Name, CardLast4, Iban) map to string?; NOT NULL string columns map to string initialized to string.Empty to satisfy nullable reference types.",
    "All query classes and entities are in the namespace Shop; the query classes are named <Method>Query so that they do not clash with the entity class names."
  ]
}
```
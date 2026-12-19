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

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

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
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomersByNameQuery
{
    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string name)
    {
        const string sql = """
            SELECT [CustomerId], [Name], [Email]
            FROM [{{schema}}].[ShopCustomers]
            WHERE ([Name] = @name OR ([Name] IS NULL AND @name IS NULL))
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
            SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            ORDER BY [ProductName], [ProductId]
            OFFSET @skip ROWS FETCH NEXT @size ROWS ONLY
            """;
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
    private const decimal PremiumThreshold = 100.00m;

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
using Dapper;
using System.Data;

namespace Shop;

public static class FindPaymentsOfCustomerQuery
{
    public static List<PaymentRow> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = """
            SELECT [PaymentId], [CustomerId], [Amount], [PaidAt]
            FROM [{{schema}}].[Payments]
            WHERE [CustomerId] = @customerId
            ORDER BY [PaidAt]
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
            SELECT [CustomerId]
            FROM [{{schema}}].[ShopCustomers]
            WHERE [Email] LIKE @pattern ESCAPE '\'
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
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.cs is translated into one entity file with all entity classes. Payment stays abstract, as in the input; CardPayment and BankTransfer inherit from it, and Dapper maps inherited public properties.",
    "FindPaymentsOfCustomer returns PaymentRow, a plain class with the four members of Payment (PaymentId, CustomerId, Amount, PaidAt), because an abstract Payment cannot be instantiated. Its rows are not typed as CardPayment or BankTransfer, and the Discriminator column is not read.",
    "The discriminator value for CardPayment is the EF default, the class short name 'CardPayment'. FindCardPayments filters on Discriminator = N'CardPayment'.",
    "FindCardPayments has no ORDER BY, as in the source. FindPaymentsOfCustomer orders only by PaidAt, as in the source, so the order of rows with equal PaidAt is undefined in both.",
    "ShopContext.cs and ShopProductConfiguration.cs have no translated file, because the output contains no repository, configuration or context. Their mappings are reflected in the SQL: the schema, the table and column names, the key, the NVARCHAR and VARCHAR types (Sku is non-unicode), and the decimal precision of UnitPrice. The DisplayName column of ShopCustomers is not read, because the input entity has no such property.",
    "The Page extension from Shop.Infrastructure was not provided. I assumed Skip((page - 1) * size).Take(size), with 1-based page numbers, and I reproduced it as OFFSET (page - 1) * size ROWS FETCH NEXT size ROWS ONLY. I assumed page >= 1 and size >= 1. The ordering is ProductName, then ProductId, as in the source.",
    "PricingPolicy.PremiumThreshold was not provided, so its value is unknown. I used the placeholder private constant PremiumThreshold = 100.00m in FindPremiumProductsQuery. It must be replaced with the real value before the results can be compared. The method signature keeps only the connection, as in the source.",
    "The null comparison in FindCustomersByName reproduces EF's null semantics for a nullable column compared with a parameter: (Name = @name OR (Name IS NULL AND @name IS NULL)). Equality follows the database collation.",
    "EndsWith(domain) is translated to LIKE with a pattern of '%' plus the domain, with the wildcards '%', '_', '[' and the escape character '\\' escaped and ESCAPE '\\'. This matches EF's literal suffix semantics under the database collation. A null domain is not handled.",
    "FindCustomerIdsByEmail returns List<dynamic> with one column CustomerId, as the task specifies, not List<int> as in the source.",
    "Nullable columns map to string? (Name, CardLast4, Iban). Non-null string columns are initialised to string.Empty to avoid nullable warnings.",
    "Entity files carry 'using System;' because DateTime is used, and the entity shape names no implicit usings. Query files carry only 'using Dapper;' and 'using System.Data;', because the caller supplies System, System.Collections.Generic and System.Linq.",
    "Every SQL text uses the placeholder {{schema}} for each table. The query methods use raw string literals (C# 11 and later), which the C# 14 build supports.",
    "The code was not compiled or run, and no database was queried."
  ]
}
```
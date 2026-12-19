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
            WHERE [Discriminator] = N'CardPayment'
              AND [Amount] >= @minAmount;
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
            WHERE (@name IS NULL AND [Name] IS NULL) OR [Name] = @name;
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
            OFFSET (@page - 1) * @size ROWS FETCH NEXT @size ROWS ONLY;
            """;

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
    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const decimal premiumThreshold = 100.00m;

        const string sql = """
            SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            WHERE [IsDiscontinued] = 0
              AND [UnitPrice] >= @premiumThreshold;
            """;

        return connection.Query<ShopProduct>(sql, new { premiumThreshold }).ToList();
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
            ORDER BY [PaidAt], [PaymentId];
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
        const string sql = """
            SELECT [CustomerId]
            FROM [{{schema}}].[ShopCustomers]
            WHERE [Email] LIKE N'%' + REPLACE(REPLACE(REPLACE(REPLACE(@domain, N'\', N'\\'), N'%', N'\%'), N'_', N'\_'), N'[', N'\[') ESCAPE N'\';
            """;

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
        const string sql = """
            SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            WHERE [IsDiscontinued] = 1;
            """;

        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not reported to me by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs and ShopProductConfiguration.cs have no Dapper counterpart and produce no file: there is no DbContext, no model configuration and no connection string. Their facts are carried by the SQL text (schema, table and column names, the discriminator) and by the existing database (key, max length, non-Unicode Sku, DECIMAL(18,4) UnitPrice).",
    "The schema placeholder {{schema}} is written in every SQL text as [{{schema}}].[Table]; no table attributes are used.",
    "Shop.cs is kept as one entity file with the same class names and namespace Shop. Dapper maps inherited public properties, so CardPayment and BankTransfer keep deriving from the abstract Payment.",
    "ShopCustomer maps only CustomerId, Name and Email, as in the input. The NOT NULL column DisplayName is not read because the input entity does not have it.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; nullable columns (Name, CardLast4, Iban) are string?.",
    "The TPH discriminator values are the EF Core default, the type short names: 'CardPayment' and 'BankTransfer'. FindCardPayments filters on Discriminator = 'CardPayment'. The table may hold other discriminator values; they are excluded as EF would exclude them.",
    "FindPaymentsOfCustomer queries the base type Payment, so EF applies no discriminator filter and returns both kinds. Its row class PaymentRow carries exactly the four members of Payment (PaymentId, CustomerId, Amount, PaidAt); CardLast4 and Iban are not included.",
    "FindPaymentsOfCustomer orders by PaidAt and then PaymentId. The input orders by PaidAt only; PaymentId is added as a deterministic tie-breaker, which may differ from EF's order only where two payments of one customer share the same PaidAt.",
    "The source extension Page(page, size) from Shop.Infrastructure was not given. It is assumed to be 1-based: Skip((page - 1) * size).Take(size), translated to OFFSET (@page - 1) * @size ROWS FETCH NEXT @size ROWS ONLY. The using of Shop.Infrastructure is dropped. Invalid values (page < 1, size < 0) are not reproduced and would raise an error in SQL Server.",
    "PricingPolicy.PremiumThreshold was not given. It is assumed to be 100.00m and is declared as a local constant in FindPremiumProducts, so the translation compiles without PricingPolicy. If the real value differs, change the constant.",
    "The predicate !IsDiscontinued is translated as IsDiscontinued = 0 and IsDiscontinued = 1 is used for FindDiscontinuedProducts; the column is NOT NULL, so no null handling is needed.",
    "FindCustomersByName: the comparison c.Name == name is assumed to be translated by EF Core with null compensation, so a null name matches rows where Name IS NULL. The SQL is (@name IS NULL AND [Name] IS NULL) OR [Name] = @name.",
    "FindCustomerIdsByEmail: EndsWith(domain) is assumed to be translated by EF Core as LIKE with a pattern of '%' followed by the escaped domain (backslash, %, _ and [ escaped with ESCAPE '\\'). Comparison follows the column collation, as in EF. The return type is List<dynamic> because the result is a projection with one column CustomerId.",
    "No ORDER BY is added to queries that have none in the input (FindCardPayments, FindCustomersByName, FindPremiumProducts, FindCustomerIdsByEmail, FindDiscontinuedProducts); the caller is assumed to compare those as unordered sets.",
    "Dapper matches columns to properties case-insensitively and ignores columns without a matching property, as used here.",
    "Each query file contains one public static class named after the query with the suffix Query, holding one public static method named after the source method. The file names keep the input names with the .cs extension."
  ]
}
```
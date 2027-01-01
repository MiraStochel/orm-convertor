FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string? Name { get; set; }
    public string Email { get; set; }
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
    public string ProductName { get; set; }
    public string Sku { get; set; }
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
        const string sql = @"
            SELECT p.PaymentId, p.CustomerId, p.Amount, p.PaidAt, p.CardLast4
            FROM [{{schema}}].[Payments] AS p
            WHERE p.Discriminator = N'CardPayment' AND p.Amount >= @minAmount";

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
        const string sql = @"
            SELECT c.CustomerId, c.Name, c.Email
            FROM [{{schema}}].[ShopCustomers] AS c
            WHERE c.Name = @name OR (c.Name IS NULL AND @name IS NULL)";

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
        if (size <= 0)
        {
            return new List<ShopProduct>();
        }

        int offset = (page - 1) * size;

        const string sql = @"
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM [{{schema}}].[ShopProducts] AS p
            ORDER BY p.ProductName, p.ProductId
            OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY";

        return connection.Query<ShopProduct>(sql, new { offset, size }).ToList();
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
    // PricingPolicy.PremiumThreshold is not part of the input. This placeholder value must be
    // replaced with the value of PricingPolicy.PremiumThreshold before the results are compared.
    private const decimal PremiumThreshold = 100m;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql = @"
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.IsDiscontinued = 0 AND p.UnitPrice >= @threshold";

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
    public static List<Payment> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = @"
            SELECT p.PaymentId, p.CustomerId, p.Amount, p.PaidAt
            FROM [{{schema}}].[Payments] AS p
            WHERE p.CustomerId = @customerId
              AND p.Discriminator IN (N'CardPayment', N'BankTransfer')
            ORDER BY p.PaidAt, p.PaymentId";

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
    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string domain)
    {
        string pattern = "%" + domain
            .Replace("\\", "\\\\")
            .Replace("%", "\\%")
            .Replace("_", "\\_")
            .Replace("[", "\\[");

        const string sql = @"
            SELECT c.CustomerId AS CustomerId
            FROM [{{schema}}].[ShopCustomers] AS c
            WHERE c.Email LIKE @pattern ESCAPE '\'";

        return connection.Query(sql, new { pattern }).ToList();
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
        const string sql = @"
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.IsDiscontinued = 1";

        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "PricingPolicy.PremiumThreshold is not in the input. FindPremiumProductsQuery uses a placeholder constant of 100m, which must be replaced with the real value before comparing results.",
    "Shop.Infrastructure.Page is not in the input. It is assumed to be 1-based: Skip((page - 1) * size).Take(size). The translation computes the offset in C# and uses OFFSET/FETCH; page values below 1 are not guarded, and size values of 0 or less return an empty list.",
    "The TPH discriminator values are the entity type short names, 'CardPayment' and 'BankTransfer', since no HasDiscriminator or value configuration exists. The discriminator filter is applied to Payments queries as EF Core applies it for the abstract root.",
    "Payment is made non-abstract so Dapper can instantiate it. FindPaymentsOfCustomer returns Payment rows carrying only the four members of Payment (PaymentId, CustomerId, Amount, PaidAt); CardLast4 and Iban are not returned by that query.",
    "FindPaymentsOfCustomer orders by PaidAt and then PaymentId as a tie-breaker, which EF Core does not add. Ties on PaidAt are otherwise unordered in both versions.",
    "FindCustomersByName uses a null-safe comparison, (Name = @name OR (Name IS NULL AND @name IS NULL)), which matches EF Core's default null semantics for a nullable column compared with a parameter.",
    "FindCustomerIdsByEmail translates EndsWith as LIKE with the domain's LIKE wildcards and backslash escaped and a leading %, using ESCAPE '\\'. Case-insensitivity comes from the collation, as in EF Core. Its rows are List<dynamic> with one column CustomerId.",
    "Query classes are named with a Query suffix (for example FindCardPaymentsQuery), because a C# method cannot share its enclosing class's name. The query file names are kept from the input and end in .cs.",
    "ShopContext.cs and ShopProductConfiguration.cs have no Dapper counterpart and are not translated into files. Their facts are reflected in the SQL: schema, Name nullability, Sku as VARCHAR(32), and UnitPrice precision. The FindProductPage extension method in Shop.Infrastructure is replaced by inline OFFSET/FETCH SQL.",
    "The DisplayName column of ShopCustomers is not mapped by EF Core and is not read, so it is absent from the entity and the SQL.",
    "Nullable columns (Name, CardLast4, Iban) are typed as nullable reference types. The other string properties are typed as non-nullable, as in the input.",
    "No table annotations are written on the entity classes. Dapper does not need them, and the schema appears in every SQL text as [{{schema}}].[Table].",
    "The implicit usings System.Collections.Generic and System.Linq are not repeated in the files, since the caller supplies them. Each file has the using directives it needs beyond those.",
    "Decimal parameters are passed as C# decimal values, which SqlClient sends with a precision and scale derived from the value. The comparisons with decimal(18,2) and decimal(18,4) columns are numerically exact."
  ]
}
```
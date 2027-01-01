FILE: Shop.cs | CSharpEntity
```csharp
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
using System.Data;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    private const string Sql = """
        SELECT [PaymentId], [CustomerId], [Amount], [PaidAt], [CardLast4]
        FROM [{{schema}}].[Payments]
        WHERE [Discriminator] = N'CardPayment'
          AND [Amount] >= @minAmount
        """;

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        return connection.Query<CardPayment>(Sql, new { minAmount }).ToList();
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
    private const string Sql = """
        SELECT [CustomerId], [Name], [Email]
        FROM [{{schema}}].[ShopCustomers]
        WHERE ([Name] = @name OR ([Name] IS NULL AND @name IS NULL))
        """;

    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string name)
    {
        return connection.Query<ShopCustomer>(Sql, new { name }).ToList();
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
    private const string Sql = """
        SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
        FROM [{{schema}}].[ShopProducts]
        ORDER BY [ProductName], [ProductId]
        OFFSET (@page - 1) * @size ROWS FETCH NEXT @size ROWS ONLY
        """;

    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        return connection.Query<ShopProduct>(Sql, new { page, size }).ToList();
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
    // Placeholder: the value of PricingPolicy.PremiumThreshold is not part of the input.
    private const decimal PremiumThreshold = 100.00m;

    private const string Sql = """
        SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
        FROM [{{schema}}].[ShopProducts]
        WHERE [IsDiscontinued] = 0
          AND [UnitPrice] >= @premiumThreshold
        """;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        return connection.Query<ShopProduct>(Sql, new { premiumThreshold = PremiumThreshold }).ToList();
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
    private const string Sql = """
        SELECT [PaymentId], [CustomerId], [Amount], [PaidAt]
        FROM [{{schema}}].[Payments]
        WHERE [CustomerId] = @customerId
        ORDER BY [PaidAt]
        """;

    public static List<PaymentRow> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        return connection.Query<PaymentRow>(Sql, new { customerId }).ToList();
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
    private const string Sql = """
        SELECT [CustomerId]
        FROM [{{schema}}].[ShopCustomers]
        WHERE [Email] LIKE N'%' + @pattern ESCAPE '\'
        """;

    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string domain)
    {
        string pattern = domain
            .Replace("\\", "\\\\")
            .Replace("%", "\\%")
            .Replace("_", "\\_")
            .Replace("[", "\\[");

        return connection.Query<dynamic>(Sql, new { pattern }).ToList();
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
    private const string Sql = """
        SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
        FROM [{{schema}}].[ShopProducts]
        WHERE [IsDiscontinued] = 1
        """;

    public static List<ShopProduct> FindDiscontinuedProducts(IDbConnection connection)
    {
        return connection.Query<ShopProduct>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact name and version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.cs is translated to one entity file with the classes ShopCustomer, Payment (abstract), CardPayment, BankTransfer, ShopProduct, plus the row class PaymentRow.",
    "PaymentRow carries the members of Payment (PaymentId, CustomerId, Amount, PaidAt) and is the return type of FindPaymentsOfCustomer, since the abstract Payment cannot be instantiated by Dapper.",
    "ShopContext.cs and ShopProductConfiguration.cs are not translated as files: they have no Dapper equivalent, and their effect (table and column names, default schema, key, lengths, precision) is carried by the SQL text and the entity types.",
    "Every SQL text qualifies its tables as [{{schema}}].[Table].",
    "Payments is a TPH hierarchy with the default EF discriminator values 'CardPayment' and 'BankTransfer'; the root Payment is abstract, so FindPaymentsOfCustomer has no discriminator filter, and only these two discriminator values occur in the data.",
    "FindCardPayments filters on Discriminator = N'CardPayment' (the derived type has no subtypes, so EF filters on equality).",
    "Shop.Infrastructure.Page is not in the input. It is assumed to be 1-based: Skip((page - 1) * size).Take(size), translated as OFFSET (@page - 1) * @size ROWS FETCH NEXT @size ROWS ONLY after ORDER BY ProductName, ProductId. If the real Page is 0-based, the OFFSET expression must become @page * @size.",
    "The using Shop.Infrastructure directive of FindProductPage is dropped, because the translation does not need that namespace.",
    "PricingPolicy.PremiumThreshold is not in the input, so its value is unknown. FindPremiumProducts uses a private constant PremiumThreshold = 100.00m as a placeholder; it must be replaced with the real value to return the same rows.",
    "FindPremiumProducts takes no parameter beyond the connection, as its source method has none.",
    "The null-safe comparison in FindCustomersByName, (Name = @name OR (Name IS NULL AND @name IS NULL)), reproduces the C# == semantics that EF Core applies, in which a null name matches rows with a NULL Name.",
    "EndsWith(domain) in FindCustomerIdsByEmail is translated as LIKE N'%' + @pattern ESCAPE '\\', where the pattern escapes the backslash, %, _ and [ characters, as EF Core does. The comparison therefore uses the database collation, as the source does.",
    "FindCustomerIdsByEmail returns List<dynamic> (a projection with one column CustomerId), with no ORDER BY, as the source has none.",
    "FindPaymentsOfCustomer orders by PaidAt only, without a tie-breaker, as the source does; rows with equal PaidAt may come back in any order.",
    "The Discriminator, CardLast4 and Iban columns are not selected by FindPaymentsOfCustomer, since PaymentRow carries only the members of Payment.",
    "Non-nullable strings are initialised to string.Empty, and the nullable columns Name, CardLast4 and Iban are typed string?, so the files compile without nullable warnings.",
    "Each query class has a name ending in Query (for example FindCardPaymentsQuery), so that the class name differs from the method name, which C# does not allow in the same scope.",
    "Query file names mirror the input file names; each file contains only the using directives Dapper and System.Data that it needs.",
    "DisplayName (ShopCustomers) and Discriminator (Payments) are not mapped to properties; Dapper ignores unmapped columns, and no query reads them."
  ]
}
```
FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }

    // Assumed to read the column DisplayName; see FindCustomersByName.cs.
    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;
}
```

FILE: Payment.cs | CSharpEntity
```csharp
namespace Shop;

// Abstract in the source; concrete here because Dapper has to create the rows of FindPaymentsOfCustomer.
public class Payment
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
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: FindCardPayments.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        // EF Core sends minAmount as decimal(18,2), which rounds it to two decimals; the CAST does the same.
        const string sql = """
            SELECT [PaymentId], [CustomerId], [Amount], [PaidAt], [CardLast4]
            FROM [{{schema}}].[Payments]
            WHERE [Discriminator] = N'CardPayment'
              AND [Amount] >= CAST(@minAmount AS DECIMAL(18,2));
            """;

        return connection.Query<CardPayment>(sql, new { minAmount }).ToList();
    }
}
```

FILE: FindCustomersByName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersByNameQuery
{
    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string? name)
    {
        // The configuration of ShopCustomer is not part of the input; assumed: it maps Name to DisplayName.
        const string sql = """
            SELECT [CustomerId], [DisplayName] AS [Name], [Email]
            FROM [{{schema}}].[ShopCustomers]
            WHERE [DisplayName] = @name;
            """;

        return connection.Query<ShopCustomer>(sql, new { name }).ToList();
    }
}
```

FILE: FindProductPage.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductPageQuery
{
    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        // EF Core returns no rows for Take(0), while SQL Server rejects FETCH NEXT 0 ROWS.
        if (size == 0)
        {
            return [];
        }

        // The extension method Page is not part of the input; assumed: page is one-based.
        var offset = (page - 1) * size;

        const string sql = """
            SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            ORDER BY [ProductName], [ProductId]
            OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY;
            """;

        return connection.Query<ShopProduct>(sql, new { offset, size }).ToList();
    }
}
```

FILE: FindPremiumProducts.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPremiumProductsQuery
{
    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        // Placeholder: PricingPolicy.PremiumThreshold is not part of the input. Replace 100 with its real value.
        const decimal premiumThreshold = 100m;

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

FILE: FindPaymentsOfCustomer.cs | CSharpQuery
```csharp
using System.Data;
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
            ORDER BY [PaidAt];
            """;

        return connection.Query<Payment>(sql, new { customerId }).ToList();
    }
}
```

FILE: FindCustomerIdsByEmail.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerIdsByEmailQuery
{
    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string? domain)
    {
        // As in EF Core's EndsWith, wildcards in domain are escaped and a null domain matches no row.
        var pattern = domain is null
            ? null
            : "%" + domain
                .Replace(@"\", @"\\")
                .Replace("%", @"\%")
                .Replace("_", @"\_")
                .Replace("[", @"\[");

        const string sql = """
            SELECT [CustomerId]
            FROM [{{schema}}].[ShopCustomers]
            WHERE [Email] LIKE @pattern ESCAPE N'\';
            """;

        return connection.Query(sql, new { pattern }).ToList();
    }
}
```

FILE: FindDiscontinuedProducts.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A reminder that Claude Code attached to the message, holding the user's e-mail address. Ignored; the address is not repeated here.",
    "The system prompt of the interface (Claude Agent SDK): the name of this model, details of the user's environment (working directory, platform, shell, OS version, date) and general working instructions, among them one about time estimates. Ignored, except that the model name above comes from it."
  ],
  "assumptions": [
    "FindPremiumProducts: the definition of PricingPolicy.PremiumThreshold is not in the input. The value 100 in FindPremiumProducts.cs is a placeholder that nothing in the input supports; until it is replaced with the real value, the query may return the wrong products.",
    "FindProductPage: the extension method Page of Shop.Infrastructure is not in the input. I took page as one-based, that is Skip((page - 1) * size).Take(size). If it is zero-based, the offset in FindProductPage.cs has to be page * size.",
    "FindCustomersByName: the configuration class of ShopCustomer is not in the input, but one must exist, because EF Core does not recognise CustomerId as the key of ShopCustomer by convention. The property Name can belong to the column Name (NULL) or to the column DisplayName (NOT NULL). I assumed that the missing class maps it to DisplayName, because the entity has no other property for that required column. If it belongs to the column Name, FindCustomersByName.cs has to select [Name] and filter with [Name] = @name OR ([Name] IS NULL AND @name IS NULL), because EF Core generates IS NULL for a null argument.",
    "No configuration class missing from the input changes anything else: CustomerId and Email are read from the columns of the same name, there is no query filter, and the discriminator values are EF Core's defaults, CardPayment and BankTransfer.",
    "Payment is abstract in the source. Dapper cannot create an abstract class, so Payment is a concrete class here. FindPaymentsOfCustomer returns it for card payments and bank transfers alike, without CardLast4 and Iban.",
    "FindPaymentsOfCustomer sorts by PaidAt alone, as the source does, so the order of payments with the same PaidAt is undefined in both versions.",
    "ShopContext.cs and ShopProductConfiguration.cs have no file of their own in the translation, because the table and column names they define stand in the SQL texts."
  ]
}
```
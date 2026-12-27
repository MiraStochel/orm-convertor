FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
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

// Payment is abstract and Dapper cannot create it, so its members are read into this class.
public class PaymentRow : Payment
{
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
    // EF Core sends minAmount as decimal(18,2), which rounds it to two decimals; the CAST does the same.
    private const string Sql = """
        SELECT [PaymentId], [CustomerId], [Amount], [PaidAt], [CardLast4]
        FROM [{{schema}}].[Payments]
        WHERE [Discriminator] = N'CardPayment'
          AND [Amount] >= CAST(@minAmount AS decimal(18, 2))
        """;

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        return connection.Query<CardPayment>(Sql, new { minAmount }).ToList();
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
    // Assumes that the configuration of ShopCustomer, which the input lacks, maps Name to DisplayName.
    private const string Sql = """
        SELECT [CustomerId], [DisplayName] AS [Name], [Email]
        FROM [{{schema}}].[ShopCustomers]
        WHERE [DisplayName] = @name
        """;

    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string name)
    {
        return connection.Query<ShopCustomer>(Sql, new { name }).ToList();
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
    // Assumes that Page, which the input lacks, is Skip((page - 1) * size).Take(size): the first page is 1.
    private const string Sql = """
        SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
        FROM [{{schema}}].[ShopProducts]
        ORDER BY [ProductName], [ProductId]
        OFFSET (@page - 1) * @size ROWS
        FETCH NEXT @size ROWS ONLY
        """;

    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        return connection.Query<ShopProduct>(Sql, new { page, size }).ToList();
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
    // Placeholder: the input does not contain the value of PricingPolicy.PremiumThreshold.
    private const decimal PremiumThreshold = 100m;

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

FILE: FindPaymentsOfCustomer.cs | CSharpQuery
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

FILE: FindCustomerIdsByEmail.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerIdsByEmailQuery
{
    private const string Sql = """
        SELECT [CustomerId]
        FROM [{{schema}}].[ShopCustomers]
        WHERE [Email] LIKE N'%' + @domain ESCAPE N'\'
        """;

    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string domain)
    {
        // EndsWith compares literally, so the wildcards of LIKE are escaped. A null argument matches no row.
        var escapedDomain = domain?.Replace(@"\", @"\\")
            .Replace("%", @"\%")
            .Replace("_", @"\_")
            .Replace("[", @"\[");

        return connection.Query(Sql, new { domain = escapedDomain }).ToList();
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "Claude Code attached a system reminder with the e-mail address of the user. I ignored it.",
    "The system prompt of the interface described the agent, gave a rule for time estimates and described the environment (working directory, platform, shell, operating system version, date, model name, handling of downloaded files). I ignored it, except for the model name in this report."
  ],
  "assumptions": [
    "FindPremiumProducts: the input does not contain PricingPolicy.PremiumThreshold, and nothing in it suggests the value. The constant 100 in FindPremiumProducts.cs is a placeholder I chose. If the real threshold differs, the query can return wrong rows, so put the real value there before you use it.",
    "FindCustomersByName: the input lacks the configuration class of ShopCustomer. One must exist, because EF Core does not accept CustomerId as the key of ShopCustomer by convention. I assumed that it maps the property Name to the column DisplayName: that column is NOT NULL without a default, so EF Core could not insert a customer if no property were mapped to it, whereas the column Name is nullable. This is an inference; the input does not state it. If the property is mapped to the column Name instead, the query has to read and compare [Name], and a null argument has to match the rows where [Name] is NULL.",
    "FindProductPage: the input does not contain the extension method Page of Shop.Infrastructure. I assumed Skip((page - 1) * size).Take(size), so the first page is 1. If the first page is 0, the offset has to be @page * @size. I also assumed that size is at least 1, because SQL Server rejects FETCH NEXT 0 ROWS.",
    "FindCardPayments: the input shows no configuration of the Payment classes. I assumed the EF Core conventions, by which the column Discriminator holds the class name, here 'CardPayment'.",
    "FindCardPayments: EF Core sends minAmount as decimal(18,2) and so rounds it to two decimals. The CAST in the SQL does the same.",
    "FindPaymentsOfCustomer: Payment is abstract, so Dapper cannot create it. I added the class PaymentRow, which derives from Payment and adds no member. Unlike the source, the result does not show whether a row is a CardPayment or a BankTransfer. Payments with the same PaidAt come in no defined order, as in the source.",
    "FindCustomerIdsByEmail: EF Core escapes the LIKE wildcards in the argument of EndsWith, so the method escapes them too.",
    "ShopContext.cs and ShopProductConfiguration.cs have no file of their own in the translation. Their table and column names stand in the SQL texts, and Dapper has no counterpart for the key, length and precision settings.",
    "I neither compiled nor ran the translation."
  ]
}
```
FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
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

// Row class of FindPaymentsOfCustomer: Dapper cannot create the abstract Payment.
public class PaymentRow : Payment
{
}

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
        // EF Core sends minAmount as decimal(18,2); the CAST rounds it in the same way.
        const string sql = """
            SELECT [PaymentId], [CustomerId], [Amount], [PaidAt], [CardLast4]
            FROM [{{schema}}].[Payments]
            WHERE [Discriminator] = N'CardPayment'
              AND [Amount] >= CAST(@minAmount AS DECIMAL(18,2))
            """;

        return connection.Query<CardPayment>(sql, new { minAmount }).AsList();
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
    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string name)
    {
        // Assumes that the ShopCustomer configuration missing from the input maps Name to DisplayName (see the report).
        const string sql = """
            SELECT [CustomerId], [DisplayName] AS [Name], [Email]
            FROM [{{schema}}].[ShopCustomers]
            WHERE [DisplayName] = @name
            """;

        return connection.Query<ShopCustomer>(sql, new { name }).AsList();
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

        const string sql = """
            SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            ORDER BY [ProductName], [ProductId]
            OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY
            """;

        // Assumes that the Page extension missing from the input counts pages from 1 (see the report).
        return connection.Query<ShopProduct>(sql, new { offset = (page - 1) * size, size }).AsList();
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
    // Placeholder: the input uses PricingPolicy.PremiumThreshold but does not contain its value (see the report).
    private const decimal PremiumThreshold = 100m;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql = """
            SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            WHERE [IsDiscontinued] = 0
              AND [UnitPrice] >= @premiumThreshold
            """;

        return connection.Query<ShopProduct>(sql, new { premiumThreshold = PremiumThreshold }).AsList();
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
    public static List<PaymentRow> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = """
            SELECT [PaymentId], [CustomerId], [Amount], [PaidAt]
            FROM [{{schema}}].[Payments]
            WHERE [CustomerId] = @customerId
            ORDER BY [PaidAt]
            """;

        return connection.Query<PaymentRow>(sql, new { customerId }).AsList();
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
    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string domain)
    {
        const string sql = """
            SELECT [CustomerId]
            FROM [{{schema}}].[ShopCustomers]
            WHERE [Email] LIKE @pattern ESCAPE N'\'
            """;

        // EndsWith takes every character literally, so the LIKE wildcards are escaped. A null domain matches no row.
        string? pattern = domain is null
            ? null
            : "%" + domain.Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_").Replace("[", @"\[");

        return connection.Query(sql, new { pattern }).AsList();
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
            WHERE [IsDiscontinued] = 1
            """;

        return connection.Query<ShopProduct>(sql).AsList();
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
    "The email address of the user's account, attached to the message automatically by Claude Code. Not used.",
    "The system prompt of the interface: working directory, operating system, shell, date, model name and general instructions. Not used, except for the model name given in this report."
  ],
  "assumptions": [
    "FindCustomersByName: the configuration of ShopCustomer is missing from the input. One must exist, because CustomerId is not a key by EF Core convention and the model would not build without it. The table has both Name (NULL) and DisplayName (NOT NULL, no default), and the application could not insert a customer if DisplayName were unmapped. I therefore assumed that the missing configuration maps the property Name to the column DisplayName, so the query filters on DisplayName and returns it as Name. The input does not state this. If Name maps to the column Name, select [Name] and filter with [Name] = @name OR ([Name] IS NULL AND @name IS NULL), because EF Core also matches NULL rows when name is null.",
    "FindPremiumProducts: the value of PricingPolicy.PremiumThreshold is not in the input and cannot be derived from it. The 100 in the code is a placeholder I chose, so the rows may be wrong until the constant PremiumThreshold in FindPremiumProducts.cs is set to the real value.",
    "FindProductPage: the extension method Page from Shop.Infrastructure is not in the input. I assumed Skip((page - 1) * size).Take(size), so page 1 is the first page and size has no upper limit. If pages count from 0, the offset is page * size.",
    "FindProductPage: for size = 0 the method returns an empty list without running the SQL, because EF Core returns no rows in that case and SQL Server rejects FETCH NEXT 0 ROWS.",
    "FindCardPayments: the input configures no discriminator values, so I assumed the EF Core default, which is the class name, and filter on N'CardPayment'.",
    "FindCardPayments: EF Core sends minAmount as decimal(18,2), which rounds it to two decimal places. The CAST in the SQL keeps that behaviour.",
    "FindPaymentsOfCustomer: Payment stays abstract as in the input, and Dapper cannot create it. The method returns the added class PaymentRow, which has exactly the members of Payment and does not show whether a payment is a card payment or a bank transfer.",
    "FindPaymentsOfCustomer: there is no filter on Discriminator, because EF Core adds none for the root of the hierarchy. The order is by PaidAt alone, as in the source, so payments with the same PaidAt have no defined order in either version.",
    "FindCustomerIdsByEmail: EndsWith is translated the way EF Core does it, as LIKE with %, _, [ and \\ escaped. A null domain returns no rows.",
    "ShopContext.cs and ShopProductConfiguration.cs have no file of their own in the translation. The schema, table names and column names they define are written in the SQL texts."
  ]
}
```
FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string? Name { get; set; }
    public string Email { get; set; } = "";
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

FILE: PaymentRow.cs | CSharpEntity
```csharp
namespace Shop;

// Concrete row class for queries over the abstract Payment: Dapper cannot instantiate Payment itself.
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
    public string ProductName { get; set; } = "";
    public string Sku { get; set; } = "";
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
    private const string Sql = """
        SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt], [p].[CardLast4]
        FROM [{{schema}}].[Payments] AS [p]
        WHERE [p].[Discriminator] = N'CardPayment' AND [p].[Amount] >= @minAmount
        """;

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        // EF Core sends the parameter as decimal(18,2), the type of the compared column.
        var parameters = new DynamicParameters();
        parameters.Add("minAmount", minAmount, DbType.Decimal, precision: 18, scale: 2);

        return connection.Query<CardPayment>(Sql, parameters).ToList();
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
    // EF Core compares with C# null semantics: a null name finds the rows whose Name is NULL.
    private const string Sql = """
        SELECT [c].[CustomerId], [c].[Name], [c].[Email]
        FROM [{{schema}}].[ShopCustomers] AS [c]
        WHERE [c].[Name] = @name OR ([c].[Name] IS NULL AND @name IS NULL)
        """;

    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string? name)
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
    private const string Sql = """
        SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS [p]
        ORDER BY [p].[ProductName], [p].[ProductId]
        OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY
        """;

    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        // SQL Server rejects FETCH NEXT 0 ROWS; EF Core returns no rows for Take(0).
        if (size == 0)
        {
            return new List<ShopProduct>();
        }

        // Assumption: the Page extension, which is not part of the input, counts pages from 1.
        int skip = (page - 1) * size;

        return connection.Query<ShopProduct>(Sql, new { skip, take = size }).ToList();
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
    // ASSUMED VALUE: PricingPolicy.PremiumThreshold is not part of the input.
    // Replace 100 with the real value of the application.
    private const decimal PremiumThreshold = 100m;

    private const string Sql = """
        SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS [p]
        WHERE [p].[IsDiscontinued] = CAST(0 AS bit) AND [p].[UnitPrice] >= @premiumThreshold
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
        SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt]
        FROM [{{schema}}].[Payments] AS [p]
        WHERE [p].[CustomerId] = @customerId
        ORDER BY [p].[PaidAt]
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
        SELECT [c].[CustomerId]
        FROM [{{schema}}].[ShopCustomers] AS [c]
        WHERE [c].[Email] LIKE @pattern ESCAPE N'\'
        """;

    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string? domain)
    {
        // As in EF Core, wildcards in the argument are matched literally; a null argument finds no rows.
        string? pattern = domain is null
            ? null
            : "%" + domain
                .Replace("\\", "\\\\")
                .Replace("%", "\\%")
                .Replace("_", "\\_")
                .Replace("[", "\\[");

        return connection.Query<dynamic>(Sql, new { pattern }).ToList();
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
        SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS [p]
        WHERE [p].[IsDiscontinued] = CAST(1 AS bit)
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
    "The interface supplied the user's e-mail address; it was not used for the translation.",
    "The interface supplied environment information (working directory, operating system, shell, model name, current date); only the model name was used, for this report.",
    "The interface supplied general system instructions for the agent; they contain nothing about this application."
  ],
  "assumptions": [
    "UNVERIFIABLE VALUE: PricingPolicy.PremiumThreshold is used by FindPremiumProducts, but its definition is not in the input. The value 100 is a guess, held in the constant PremiumThreshold of FindPremiumProducts.cs. It must be replaced with the real value; until then the query may return different rows from the source.",
    "The extension method Page(page, size) from Shop.Infrastructure is not in the input. It is assumed to count pages from 1 and to mean Skip((page - 1) * size).Take(size), without clamping its arguments. If it counts from 0, the offset in FindProductPage.cs must be page * size.",
    "ShopContext applies all configurations of the assembly, but the input shows only ShopProductConfiguration. It is assumed that no other configuration changes the mapping of ShopCustomer or Payment (column names, discriminator, query filters), so the EF Core conventions apply.",
    "ShopCustomer.Name is therefore mapped to the column Name. The table also has a NOT NULL column DisplayName, which no class of the input mentions; if a configuration that is not shown maps Name to DisplayName, the column in FindCustomersByName.cs must be changed.",
    "Payment, CardPayment and BankTransfer are mapped table-per-hierarchy to Payments with the default discriminator values, the class names 'CardPayment' and 'BankTransfer'.",
    "FindPaymentsOfCustomer has no discriminator filter, because EF Core adds none for the root of a completely mapped hierarchy. For a row with an unknown discriminator value EF Core would throw, whereas the translation returns the row; such rows are assumed not to exist.",
    "Payment stays abstract, so FindPaymentsOfCustomer returns the added class PaymentRow, which inherits exactly the members of Payment. The concrete subtype and its members CardLast4 and Iban are not returned by this query.",
    "FindPaymentsOfCustomer orders by PaidAt only, as the source does; the order of payments with an equal PaidAt is undefined in both versions.",
    "FindCardPayments sends minAmount as decimal(18,2), as EF Core does by default for the property Amount, so a value with more decimal places is rounded to two places.",
    "The source is assumed to be compiled without nullable reference types, which makes ShopCustomer.Name optional; FindCustomersByName with a null name therefore returns the rows whose Name is NULL.",
    "FindCustomerIdsByEmail escapes the LIKE wildcards %, _ and [ and the escape character in domain, as EF Core does for EndsWith; a null domain returns no rows.",
    "FindProductPage returns an empty list for size 0, as EF Core does for Take(0).",
    "Properties for nullable columns, and the string parameters name and domain, are declared as string? because the caller compiles with nullable reference types enabled."
  ]
}
```
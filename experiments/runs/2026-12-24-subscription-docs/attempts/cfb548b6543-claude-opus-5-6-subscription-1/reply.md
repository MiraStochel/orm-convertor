FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string? Name { get; set; }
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

FILE: PaymentRow.cs | CSharpEntity
```csharp
namespace Shop;

// Concrete row class for queries over all payments: Dapper cannot instantiate the abstract Payment.
public class PaymentRow : Payment
{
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
    private const string Sql = """
        SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt], [p].[CardLast4]
        FROM [{{schema}}].[Payments] AS [p]
        WHERE [p].[Discriminator] = N'CardPayment' AND [p].[Amount] >= @minAmount
        """;

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        // EF Core sends the parameter with the type of the column, decimal(18,2).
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
    // EF Core compares with C# null semantics: a null argument finds the rows whose Name is NULL.
    private const string Sql = """
        SELECT [c].[CustomerId], [c].[Name], [c].[Email]
        FROM [{{schema}}].[ShopCustomers] AS [c]
        WHERE [c].[Name] = @name OR (@name IS NULL AND [c].[Name] IS NULL)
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
        OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY
        """;

    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        // Assumption: the Page extension, whose source is not in the input, counts pages from 1.
        int offset = (page - 1) * size;

        return connection.Query<ShopProduct>(Sql, new { offset, size }).ToList();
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
    // PLACEHOLDER: the value of PricingPolicy.PremiumThreshold is not in the input.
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
        // EndsWith matches its argument literally, so the LIKE wildcards in it are escaped.
        // A null argument gives a null pattern, which matches no row.
        string? pattern = domain is null
            ? null
            : "%" + domain
                .Replace("\\", "\\\\")
                .Replace("%", "\\%")
                .Replace("_", "\\_")
                .Replace("[", "\\[");

        return connection.Query(Sql, new { pattern }).ToList();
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
    "The user's email address, supplied automatically by the interface; not used in the translation",
    "Environment details supplied by the interface (working directory, platform, shell, OS version, current date) and its general system instructions; not used in the translation"
  ],
  "assumptions": [
    "UNRESOLVED VALUE - FindPremiumProducts: the source of PricingPolicy.PremiumThreshold is not in the input. The value 100 in the translation is a guess that serves as a placeholder, not a value derived from the input; it must be replaced with the real one, otherwise the query can return wrong rows.",
    "FindProductPage: the source of the Page extension (Shop.Infrastructure) is not in the input. It is assumed to count pages from 1, that is Skip((page - 1) * size).Take(size), without clamping its arguments. If it counts from 0, the offset must be page * size.",
    "ShopCustomer: ShopContext applies all configurations of the assembly, but the input shows only the one for ShopProduct. No other configuration is assumed to exist, so the property Name is mapped by convention to the column Name. The table also has a NOT NULL column DisplayName that nothing in the input mentions; if a configuration that is not shown maps Name to DisplayName, the column in FindCustomersByName must be changed to [DisplayName] AS [Name].",
    "Payment: no configuration of the hierarchy is shown, so the EF Core conventions are assumed: table-per-hierarchy in Payments, the column Discriminator, and the class names as its values ('CardPayment', 'BankTransfer'). If a configuration that is not shown sets other values, the literal in FindCardPayments must be changed.",
    "No global query filter is assumed to exist in a configuration that is not shown.",
    "FindCardPayments: the parameter minAmount is sent as decimal(18,2), as EF Core does for a decimal property with its default mapping, so an argument with more than two decimal places is adjusted to the scale of 2 in the same way.",
    "FindCustomersByName: the source is assumed to be compiled without nullable reference types, so Name is an optional property and a null argument finds the rows whose Name is NULL. The parameter is declared as string? for this reason.",
    "FindCustomerIdsByEmail: EndsWith is translated to LIKE with an escaped pattern, as EF Core does; an empty domain matches every customer and a null domain matches none. The result is List<dynamic> with the single column CustomerId.",
    "FindPaymentsOfCustomer: Payment stays abstract as in the input, and Dapper cannot instantiate it, so the query returns the added class PaymentRow, which inherits exactly the members of Payment. The concrete type of each payment and the columns CardLast4 and Iban are not returned.",
    "FindPaymentsOfCustomer: the source orders by PaidAt only, and so does the translation; the order of payments with the same PaidAt is undefined in both. No tie-breaker was added.",
    "Properties that read nullable columns (Name, CardLast4, Iban) are declared as string?, because the caller compiles with nullable reference types enabled.",
    "Each query class is named after its method with the suffix Query, because a C# class cannot contain a method with its own name.",
    "The code was neither compiled nor run."
  ]
}
```
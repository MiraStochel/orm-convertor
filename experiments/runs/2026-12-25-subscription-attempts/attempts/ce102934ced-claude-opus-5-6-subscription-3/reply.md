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
using System;

namespace Shop;

// Not abstract, unlike the source class: Dapper has to instantiate it as the row class of FindPaymentsOfCustomer.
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
using System.Collections.Generic;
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

        return connection.Query<CardPayment>(Sql, parameters).AsList();
    }
}
```

FILE: FindCustomersByName.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersByNameQuery
{
    // A null name matches the rows whose Name is NULL, as in EF Core.
    private const string Sql = """
        SELECT [s].[CustomerId], [s].[Name], [s].[Email]
        FROM [{{schema}}].[ShopCustomers] AS [s]
        WHERE [s].[Name] = @name OR ([s].[Name] IS NULL AND @name IS NULL)
        """;

    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string? name)
    {
        return connection.Query<ShopCustomer>(Sql, new { name }).AsList();
    }
}
```

FILE: FindProductPage.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductPageQuery
{
    private const string Sql = """
        SELECT [s].[ProductId], [s].[ProductName], [s].[Sku], [s].[UnitPrice], [s].[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS [s]
        ORDER BY [s].[ProductName], [s].[ProductId]
        OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY
        """;

    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        // ASSUMPTION: the source of the Page(page, size) extension was not supplied; pages are taken to count from 1.
        var offset = (page - 1) * size;

        return connection.Query<ShopProduct>(Sql, new { offset, size }).AsList();
    }
}
```

FILE: FindPremiumProducts.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindPremiumProductsQuery
{
    // PLACEHOLDER: the value of PricingPolicy.PremiumThreshold was not supplied with the input.
    // 100 is a guess; replace it with the real value of the application.
    private const decimal PremiumThreshold = 100m;

    private const string Sql = """
        SELECT [s].[ProductId], [s].[ProductName], [s].[Sku], [s].[UnitPrice], [s].[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS [s]
        WHERE [s].[IsDiscontinued] = CAST(0 AS BIT) AND [s].[UnitPrice] >= @premiumThreshold
        """;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        return connection.Query<ShopProduct>(Sql, new { premiumThreshold = PremiumThreshold }).AsList();
    }
}
```

FILE: FindPaymentsOfCustomer.cs | CSharpQuery
```csharp
using System.Collections.Generic;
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

    public static List<Payment> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        return connection.Query<Payment>(Sql, new { customerId }).AsList();
    }
}
```

FILE: FindCustomerIdsByEmail.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerIdsByEmailQuery
{
    private const string Sql = """
        SELECT [s].[CustomerId]
        FROM [{{schema}}].[ShopCustomers] AS [s]
        WHERE [s].[Email] LIKE @pattern ESCAPE N'\'
        """;

    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string? domain)
    {
        // EndsWith takes the value literally, so the LIKE wildcards in it are escaped. A null value matches no row.
        string? pattern = domain is null
            ? null
            : "%" + domain
                .Replace(@"\", @"\\")
                .Replace("%", @"\%")
                .Replace("_", @"\_")
                .Replace("[", @"\[");

        return connection.Query<dynamic>(Sql, new { pattern }).AsList();
    }
}
```

FILE: FindDiscontinuedProducts.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindDiscontinuedProductsQuery
{
    private const string Sql = """
        SELECT [s].[ProductId], [s].[ProductName], [s].[Sku], [s].[UnitPrice], [s].[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS [s]
        WHERE [s].[IsDiscontinued] = CAST(1 AS BIT)
        """;

    public static List<ShopProduct> FindDiscontinuedProducts(IDbConnection connection)
    {
        return connection.Query<ShopProduct>(Sql).AsList();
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
    "The user's email address, attached automatically by Claude Code; not used in the translation",
    "Environment information from the interface (working directory, platform, shell, OS version, current date, model name) and its general system instructions; not used in the translation, except the model name for this report"
  ],
  "assumptions": [
    "UNRESOLVED - FindPremiumProducts: the class PricingPolicy is not in the input, so the value of PremiumThreshold is unknown. The translation uses 100 as a placeholder, which is a guess with no support in the input. The query returns the right rows only if the constant PremiumThreshold in FindPremiumProducts.cs is set to the real value.",
    "UNRESOLVED - FindProductPage: the extension method Page(page, size) from Shop.Infrastructure is not in the input. It is assumed to count pages from 1, i.e. Skip((page - 1) * size).Take(size), with no clamping of the arguments. If it counts from 0, the offset must be page * size.",
    "UNRESOLVED - ShopCustomer.Name: ShopContext applies all configurations of the assembly, but the input contains only ShopProductConfiguration. With no configuration of ShopCustomer visible, Name is mapped by the EF Core convention to the column [Name]. The table also has a column [DisplayName] NOT NULL that no property maps, which may mean that a configuration missing from the input maps Name to [DisplayName]. In that case FindCustomersByName must select [DisplayName] AS [Name] and filter on [DisplayName].",
    "Payments: no configuration of the hierarchy is in the input, so the EF Core conventions are assumed: table per hierarchy in [Payments], discriminator column [Discriminator], discriminator values equal to the class names ('CardPayment', 'BankTransfer'). If a missing configuration sets other values, the literal in FindCardPayments must change.",
    "No configuration missing from the input is assumed to define a global query filter, a value converter or another column or table name.",
    "Payment is a concrete class instead of an abstract one, because Dapper must instantiate it as the row class of FindPaymentsOfCustomer. The rows carry the four members of Payment and are not materialized as CardPayment or BankTransfer.",
    "FindPaymentsOfCustomer has no discriminator filter, as EF Core generates none for the root of a completely mapped hierarchy. EF Core would throw on a row with an unknown discriminator value; the translation returns it. Such rows are assumed not to exist.",
    "FindPaymentsOfCustomer orders by PaidAt only, as the source does; the order of payments with an equal PaidAt is undefined in both versions.",
    "FindCardPayments sends minAmount as decimal(18,2), the type EF Core gives the parameter by default for Amount, so a value with more than two decimals is rounded as in the source.",
    "The source is assumed to be compiled without nullable reference types, so ShopCustomer.Name is optional and a null argument of FindCustomersByName matches rows with a NULL name. Properties over nullable columns are declared as string?, and the parameters name and domain are declared as string? to accept null.",
    "FindCustomerIdsByEmail escapes the LIKE wildcards in domain, as EF Core does for EndsWith with a parameter, and returns List<dynamic> with the column CustomerId. A null domain returns no row.",
    "Each static class is named after its query with the suffix Query, because a C# class cannot contain a method with its own name."
  ]
}
```
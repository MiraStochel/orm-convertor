FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }

    // Read from the column [DisplayName]; the queries alias it to Name.
    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;
}
```

FILE: Payment.cs | CSharpEntity
```csharp
using System;

namespace Shop;

// Not abstract, unlike the source class: Dapper has to instantiate it.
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
using System.Linq;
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomersByNameQuery
{
    private const string Sql = """
        SELECT [s].[CustomerId], [s].[DisplayName] AS [Name], [s].[Email]
        FROM [{{schema}}].[ShopCustomers] AS [s]
        WHERE [s].[DisplayName] = @name OR ([s].[DisplayName] IS NULL AND @name IS NULL)
        """;

    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string? name)
    {
        return connection.Query<ShopCustomer>(Sql, new { name }).ToList();
    }
}
```

FILE: FindProductPage.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
        // Assumption: the Page extension, which the input does not contain, counts pages from 1.
        int offset = (page - 1) * size;

        return connection.Query<ShopProduct>(Sql, new { offset, size }).ToList();
    }
}
```

FILE: FindPremiumProducts.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindPremiumProductsQuery
{
    // PLACEHOLDER: the input does not contain PricingPolicy, so its value is unknown.
    // Replace this with the real value of PricingPolicy.PremiumThreshold.
    private const decimal PremiumThreshold = 100m;

    private const string Sql = """
        SELECT [s].[ProductId], [s].[ProductName], [s].[Sku], [s].[UnitPrice], [s].[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS [s]
        WHERE [s].[IsDiscontinued] = CAST(0 AS bit) AND [s].[UnitPrice] >= @premiumThreshold
        """;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        var parameters = new DynamicParameters();
        parameters.Add("premiumThreshold", PremiumThreshold, DbType.Decimal, precision: 18, scale: 4);

        return connection.Query<ShopProduct>(Sql, parameters).ToList();
    }
}
```

FILE: FindPaymentsOfCustomer.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
        return connection.Query<Payment>(Sql, new { customerId }).ToList();
    }
}
```

FILE: FindCustomerIdsByEmail.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
        // As in EF Core: wildcards in the value are matched literally, and null matches no row.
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindDiscontinuedProductsQuery
{
    private const string Sql = """
        SELECT [s].[ProductId], [s].[ProductName], [s].[Sku], [s].[UnitPrice], [s].[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS [s]
        WHERE [s].[IsDiscontinued] = CAST(1 AS bit)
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
    "The interface supplied the user's e-mail address; it was not used in the translation.",
    "The interface supplied environment information (working directory, operating system, shell, current date, model name); only the model name was used, for this report.",
    "The interface supplied general system instructions (agent identity, writing speed for time estimates, handling of untrusted files); they were not used in the translation."
  ],
  "assumptions": [
    "UNRESOLVED VALUE - FindPremiumProducts: PricingPolicy.PremiumThreshold is not in the input and cannot be derived from it. The constant 100 is a placeholder, not a known value; the query returns the source's rows for certain only after it is replaced with the real value.",
    "FindProductPage: the extension method Page of Shop.Infrastructure is not in the input. It is assumed to count pages from 1, i.e. Skip((page - 1) * size).Take(size), without clamping its arguments. If it counts from 0, the offset must be page * size.",
    "ShopCustomer.Name is assumed to be mapped to the column DisplayName, not to the column Name. The input contains no configuration for ShopCustomer, but one must exist: CustomerId is not a key by EF Core convention for a class named ShopCustomer, so the model would be invalid without it. DisplayName is NOT NULL without a default and no other property maps it, which suggests that the missing configuration maps Name to it. This is an inference; if it is wrong, replace [DisplayName] with [Name] in FindCustomersByName.",
    "The missing configuration is assumed to add nothing else that changes results, such as a query filter or a value converter. The table name ShopCustomers comes from the DbSet name and the given DDL.",
    "Payments is mapped as table per hierarchy with the EF Core defaults: the column Discriminator holds the class names 'CardPayment' and 'BankTransfer'. No configuration in the input says otherwise.",
    "FindPaymentsOfCustomer does not filter on the discriminator, as EF Core does not for the root of a complete hierarchy. The table is assumed to hold no other discriminator values; EF Core would throw on such a row.",
    "Payment is a concrete class here instead of an abstract one, because Dapper has to instantiate it. FindPaymentsOfCustomer returns only the members of Payment, not CardLast4 or Iban.",
    "FindPaymentsOfCustomer orders by PaidAt only, as the source does; the order of payments with equal PaidAt is undefined in both versions.",
    "Payment.Amount is assumed to have the EF Core default type decimal(18,2), so minAmount is sent as decimal(18,2), as EF Core would send it; a value with more decimal places is adjusted to two by the driver.",
    "A null name matches rows whose column is NULL and a null domain matches no row, following EF Core's null semantics. Both parameters are declared as string? for that reason.",
    "FindCustomerIdsByEmail returns List<dynamic> with the single column CustomerId, as the task specifies, instead of List<int>.",
    "CardLast4 and Iban are declared as nullable strings because their columns are nullable.",
    "The code was neither compiled nor run."
  ]
}
```
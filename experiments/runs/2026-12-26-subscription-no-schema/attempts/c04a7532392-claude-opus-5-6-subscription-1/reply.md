FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }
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

// Concrete row class with the members of the abstract class Payment, which Dapper cannot instantiate.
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
    public string? ProductName { get; set; }
    public string? Sku { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: FindCardPaymentsQuery.cs | CSharpQuery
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
        // EF Core sends the parameter with the type of the column, decimal(18,2) by convention.
        var parameters = new DynamicParameters();
        parameters.Add("minAmount", minAmount, DbType.Decimal, precision: 18, scale: 2);

        return connection.Query<CardPayment>(Sql, parameters).ToList();
    }
}
```

FILE: FindCustomersByNameQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomersByNameQuery
{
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

FILE: FindProductPageQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
        // Assumption: Page(page, size) of Shop.Infrastructure counts pages from 1.
        var offset = (page - 1) * size;

        return connection.Query<ShopProduct>(Sql, new { offset, size }).ToList();
    }
}
```

FILE: FindPremiumProductsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindPremiumProductsQuery
{
    // PLACEHOLDER: the input does not contain PricingPolicy, so the real value of
    // PricingPolicy.PremiumThreshold is unknown. Replace 100 with that value.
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

FILE: FindPaymentsOfCustomerQuery.cs | CSharpQuery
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

    public static List<PaymentRow> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        return connection.Query<PaymentRow>(Sql, new { customerId }).ToList();
    }
}
```

FILE: FindCustomerIdsByEmailQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
        // As in EF Core, the wildcards in the value are escaped; a null value matches no row.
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

FILE: FindDiscontinuedProductsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
    "The user's email address, supplied by the interface (ignored)",
    "Environment details supplied by the interface: working directory, platform, shell, OS version, current date, model name (only the model name was used, for this report)",
    "General system instructions of the interface: agent identity, handling of time estimates and of downloaded files (no influence on the translation)"
  ],
  "assumptions": [
    "UNRESOLVED VALUE: PricingPolicy.PremiumThreshold is used by FindPremiumProducts, but PricingPolicy is not in the input. The value 100 in FindPremiumProductsQuery.cs is a placeholder, not a derived value; the query returns the source's rows only if it is replaced with the real threshold (or happens to select the same rows).",
    "The extension method Page(page, size) from Shop.Infrastructure is not in the input. It is assumed to be 1-based and without clamping of its arguments: Skip((page - 1) * size).Take(size). If it is 0-based, the offset must be page * size.",
    "The input has no configuration for ShopCustomer, although EF Core needs one: CustomerId is not a key by convention for a class named ShopCustomer. ApplyConfigurationsFromAssembly therefore probably applies a configuration that was not supplied. The table is assumed to be ShopCustomers (the DbSet name), with the columns CustomerId, Name and Email and no query filter.",
    "The input has no configuration for Payment, CardPayment and BankTransfer. The EF Core conventions are assumed: table-per-hierarchy in the table Payments, a string column Discriminator with the values 'CardPayment' and 'BankTransfer', the columns CardLast4 and Iban, and no query filter.",
    "ShopProduct is mapped to the table ShopProducts (the DbSet name), with columns named after the properties and no query filter.",
    "Payment.Amount has no configured precision in the input, so decimal(18,2) is assumed by convention. minAmount is sent as decimal(18,2), as EF Core does, so a value with more than two decimals is rounded before the comparison. If a configuration that was not supplied gives Amount another scale, the scale in FindCardPaymentsQuery.cs must be changed.",
    "Payment stays abstract as in the source, and Dapper cannot instantiate it. FindPaymentsOfCustomer therefore returns the added class PaymentRow, which carries exactly the members of Payment; the concrete subtype and the columns CardLast4 and Iban are not returned by this query.",
    "FindPaymentsOfCustomer orders by PaidAt only, as the source does; the order of payments with equal PaidAt is undefined in both versions.",
    "FindCustomersByName with a null name returns the customers whose Name is NULL, following the null semantics of EF Core.",
    "FindCustomerIdsByEmail reproduces the EF Core translation of EndsWith: LIKE with escaped wildcards. A null domain returns no rows, and an empty domain returns all customers with a non-null Email. Email is assumed to be a Unicode column (nvarchar).",
    "String properties are declared as string? because the nullability of the columns is not known and the caller compiles with nullable reference types enabled. The parameters name and domain are string? for the same reason.",
    "Each query class carries the suffix Query, because a C# member cannot have the same name as its enclosing type; the method names are those of the source.",
    "ShopContext and ShopProductConfiguration have no file of their own in the translation: their mapping (schema, table and column names) is contained in the SQL texts."
  ]
}
```
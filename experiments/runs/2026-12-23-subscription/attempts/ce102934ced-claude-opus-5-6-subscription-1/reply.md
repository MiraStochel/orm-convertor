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

// Concrete row class with the members of the abstract Payment, which Dapper cannot instantiate.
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
        SELECT [c].[CustomerId], [c].[DisplayName] AS [Name], [c].[Email]
        FROM [{{schema}}].[ShopCustomers] AS [c]
        WHERE [c].[DisplayName] = @name
        """;

    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string name)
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
        SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS [p]
        ORDER BY [p].[ProductName], [p].[ProductId]
        OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY
        """;

    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        // Assumption: page is 1-based (the source of the Page extension is not in the input).
        return connection.Query<ShopProduct>(Sql, new { skip = (page - 1) * size, take = size }).ToList();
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
    // ASSUMPTION: the input does not contain PricingPolicy, so this value is a guess.
    // Replace it with the value of PricingPolicy.PremiumThreshold.
    private const decimal PremiumThreshold = 100m;

    private const string Sql = """
        SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS [p]
        WHERE [p].[IsDiscontinued] = CAST(0 AS bit) AND [p].[UnitPrice] >= @premiumThreshold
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

    public static List<PaymentRow> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        return connection.Query<PaymentRow>(Sql, new { customerId }).ToList();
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
        SELECT [c].[CustomerId]
        FROM [{{schema}}].[ShopCustomers] AS [c]
        WHERE [c].[Email] LIKE @domainPattern ESCAPE N'\'
        """;

    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string domain)
    {
        // EndsWith matches the text literally, so the LIKE wildcards in it are escaped.
        // A null domain gives a null pattern, which matches no row.
        string? domainPattern = domain is null
            ? null
            : "%" + domain
                .Replace(@"\", @"\\")
                .Replace("%", @"\%")
                .Replace("_", @"\_")
                .Replace("[", @"\[");

        return connection.Query(Sql, new { domainPattern }).ToList();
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
    "The interface supplied the user's email address; it was ignored and not used in the translation.",
    "The interface supplied a system prompt with environment details (working directory, operating system, shell, current date, model name) and general instructions on file handling and time estimates; only the model name was used, for this report."
  ],
  "assumptions": [
    "MISSING INPUT, value guessed: PricingPolicy is not in the input, so the value of PricingPolicy.PremiumThreshold is unknown. FindPremiumProducts uses 100 as a placeholder with no evidence behind it. Replace the constant PremiumThreshold in FindPremiumProducts.cs with the real value; until then its rows may differ from those of the source.",
    "MISSING INPUT, semantics assumed: the extension method Page of Shop.Infrastructure is not in the input. It is taken as 1-based: Skip((page - 1) * size).Take(size). If it is 0-based or limits its arguments, the skip expression in FindProductPage.cs must change.",
    "MISSING INPUT, mapping inferred: no configuration of ShopCustomer is in the input, although one must exist, because EF Core does not find CustomerId as the key of ShopCustomer by convention and the context applies all configurations of the assembly. The property Name is assumed to be mapped there to the column DisplayName: DisplayName is NOT NULL without a default, so the application could not insert a customer if it left that column unmapped, while the column Name is nullable. This is an inference, not a fact of the input. If Name maps to the column Name, replace [DisplayName] AS [Name] and the filter on [DisplayName] in FindCustomersByName.cs with [Name].",
    "No configuration of Payment is in the input. The EF Core defaults are assumed: table-per-hierarchy in the table Payments, the column Discriminator and the class names as its values, so card payments are the rows with the value 'CardPayment'.",
    "Any configuration that is missing from the input is assumed to define no global query filter and no value converter.",
    "FindPaymentsOfCustomer has no filter on Discriminator, because EF Core generates none for the root of a hierarchy with a complete discriminator mapping. Every row is assumed to hold a mapped discriminator value.",
    "Payment stays abstract as in the input. Dapper cannot instantiate it, so FindPaymentsOfCustomer returns the added class PaymentRow, which inherits the four members of Payment and adds none.",
    "FindPaymentsOfCustomer orders by PaidAt only, as the source does. The order of payments with the same PaidAt is undefined in the source and in the translation.",
    "minAmount is sent as decimal(18,2), as EF Core is expected to do by taking the type of the column Amount; a value with more decimal places is rounded to two in the same way.",
    "EndsWith is translated to LIKE with the characters %, _, [ and the backslash escaped, as EF Core does for a parameter. An empty domain matches every customer and a null domain matches none.",
    "CardLast4 and Iban are declared as nullable strings because their columns are nullable. BankTransfer is translated although no query returns it.",
    "The code was neither compiled nor run."
  ]
}
```
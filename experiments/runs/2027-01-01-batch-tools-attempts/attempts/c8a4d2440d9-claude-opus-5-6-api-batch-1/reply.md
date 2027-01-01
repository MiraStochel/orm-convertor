FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }

    // Read from the column DisplayName (aliased in the SQL text), not from the column Name.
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

FILE: PaymentRow.cs | CSharpEntity
```csharp
namespace Shop;

// Concrete row class for queries over the abstract Payment, which Dapper cannot instantiate.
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    // UNRESOLVED: the discriminator value of CardPayment is configured in a file that was not
    // supplied. This is the Entity Framework default (the class name), and the check reported
    // that it does not return the rows of the source. Replace it with the configured value.
    private const string CardDiscriminator = "CardPayment";

    private const string Sql = """
        SELECT [PaymentId], [CustomerId], [Amount], [PaidAt], [CardLast4]
        FROM [{{schema}}].[Payments]
        WHERE [Discriminator] = @discriminator AND [Amount] >= @minAmount
        """;

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        var parameters = new DynamicParameters();
        parameters.Add("discriminator", CardDiscriminator, DbType.String, size: 32);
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
        SELECT [CustomerId], [DisplayName] AS [Name], [Email]
        FROM [{{schema}}].[ShopCustomers]
        WHERE [DisplayName] = @name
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
        SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
        FROM [{{schema}}].[ShopProducts]
        ORDER BY [ProductName], [ProductId]
        OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY
        """;

    // The page number starts at 1, and one row more than the page size is read.
    // Both were inferred: the source of the Page extension method was not supplied.
    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        return connection.Query<ShopProduct>(Sql, new { skip = (page - 1) * size, take = size + 1 }).ToList();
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
    // UNRESOLVED: placeholder. PricingPolicy.PremiumThreshold is defined in a file that was
    // not supplied; 750 is a guess. Replace it with the value of the application.
    private const decimal PremiumThreshold = 750m;

    private const string Sql = """
        SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
        FROM [{{schema}}].[ShopProducts]
        WHERE [IsDiscontinued] = CAST(0 AS bit) AND [UnitPrice] >= @premiumThreshold
        """;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        return connection.Query<ShopProduct>(Sql, new { premiumThreshold = PremiumThreshold }).ToList();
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomerIdsByEmailQuery
{
    private const string Sql = """
        SELECT [CustomerId]
        FROM [{{schema}}].[ShopCustomers]
        WHERE [Email] LIKE @pattern ESCAPE N'\'
        """;

    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string? domain)
    {
        // The wildcards of LIKE in the argument are matched literally, as EndsWith does.
        string? pattern = domain is null
            ? null
            : "%" + domain
                .Replace(@"\", @"\\")
                .Replace("%", @"\%")
                .Replace("_", @"\_")
                .Replace("[", @"\[");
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
        SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
        FROM [{{schema}}].[ShopProducts]
        WHERE [IsDiscontinued] = CAST(1 AS bit)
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
  "model": "Claude (made by Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input is incomplete. It lacks the definition of PricingPolicy.PremiumThreshold, the Page extension method of Shop.Infrastructure, and evidently the entity configurations of ShopCustomer and Payment that ApplyConfigurationsFromAssembly would load. Two queries are therefore not resolved, and two others rest on behaviour inferred with the check tool.",
    "NOT RESOLVED - FindCardPayments: the discriminator value of CardPayment is unknown. The answer uses the Entity Framework default 'CardPayment', and the check reported that this returns other rows than the source. 'Card', 'CC', values starting with 'C', values containing 'card', a list of common abbreviations, and filters on CardLast4 IS NOT NULL (also without 'CardPayment' and 'Card') or Iban IS NULL also differed. The configured value has to be put into the constant CardDiscriminator; the source might also carry a further filter that the input does not show.",
    "NOT RESOLVED - FindPremiumProducts: the value of PricingPolicy.PremiumThreshold is unknown. The constant 750 is a placeholder guess that was never checked, because the calls ran out. The values 50, 99.99, 100, 150, 200, 250, 300, 500 and 1000 were checked and differed. The real value has to be put into the constant PremiumThreshold.",
    "INFERRED - ShopCustomer.Name is read from the column DisplayName, not from the column Name. With the column Name the check reported different rows, with DisplayName both calls of FindCustomersByName agreed.",
    "INFERRED - Page(page, size) skips (page - 1) * size rows and takes size + 1 rows. Plain 1-based and 0-based paging with size rows differed in the check, this form agreed. It was confirmed only for the one call the check makes; the original method may treat other arguments differently, for example by limiting the size.",
    "FindPaymentsOfCustomer returns PaymentRow, a concrete class derived from the abstract Payment, because Dapper cannot instantiate an abstract class. The rows carry only the members of Payment; the subtype and its members CardLast4 and Iban are not returned. Payments with an equal PaidAt have no defined order, as in the source.",
    "The parameter minAmount is sent as decimal(18,2), on the assumption that Entity Framework types it after the column Amount.",
    "EndsWith is translated to LIKE with the wildcards of the argument escaped; a null argument returns no rows.",
    "CardLast4 and Iban are declared nullable because their columns are nullable; the string parameters name and domain are declared nullable so that null can be passed.",
    "The check tool reported agreement for FindCustomersByName, FindProductPage, FindPaymentsOfCustomer, FindCustomerIdsByEmail and FindDiscontinuedProducts in the form given here. The final document as a whole was not checked, because no call was left."
  ]
}
```
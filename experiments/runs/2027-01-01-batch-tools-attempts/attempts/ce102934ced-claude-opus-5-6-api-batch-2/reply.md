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

// Concrete row class with the members of Payment: Dapper cannot instantiate the abstract class.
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
    // EF Core sends the parameter with the type of the column, decimal(18,2); the CAST does the same rounding.
    private const string Sql = """
        SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt], [p].[CardLast4]
        FROM [{{schema}}].[Payments] AS [p]
        WHERE [p].[Discriminator] = N'CardPayment'
          AND [p].[Amount] >= CAST(@minAmount AS decimal(18,2))
        """;

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        return connection.Query<CardPayment>(Sql, new { minAmount }).ToList();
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
    // ASSUMPTION: the property Name is mapped to the column [DisplayName] (see the report).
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
        OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY
        """;

    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        // EF Core returns no rows for Take(0), whereas T-SQL rejects FETCH NEXT 0 ROWS.
        if (size == 0)
        {
            return new List<ShopProduct>();
        }

        // ASSUMPTION: Page(page, size) counts pages from 1 (see the report).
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
    // ASSUMPTION: placeholder value. PricingPolicy.PremiumThreshold is not part of the input;
    // replace this with the real value (see the report).
    private const decimal PremiumThreshold = 100m;

    private const string Sql = """
        SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS [p]
        WHERE [p].[IsDiscontinued] = CAST(0 AS bit)
          AND [p].[UnitPrice] >= CAST(@premiumThreshold AS decimal(18,4))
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
        WHERE [c].[Email] LIKE @pattern ESCAPE N'\'
        """;

    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string domain)
    {
        // EndsWith matches the text literally, so the LIKE wildcards are escaped, the escape character first.
        // A null domain gives a null pattern, which matches no row, as in EF Core.
        string? pattern = domain is null
            ? null
            : "%" + domain
                .Replace(@"\", @"\\")
                .Replace("%", @"\%")
                .Replace("_", @"\_")
                .Replace("[", @"\[");

        return connection.Query<dynamic>(Sql, new { pattern }).ToList();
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
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction supplied by the interface about how to state time estimates; it had no bearing on the translation and was not used."
  ],
  "assumptions": [
    "MISSING INPUT, VALUE INVENTED: PricingPolicy.PremiumThreshold is used by FindPremiumProducts, but PricingPolicy is not in the input. The value 100 is a placeholder, not derived from anything in the input. It stands as the constant PremiumThreshold in FindPremiumProducts.cs and must be replaced with the real value; until then the rows of this query may be wrong.",
    "MISSING INPUT: the extension method Page(page, size) from Shop.Infrastructure is not in the input. It is assumed to count pages from 1, that is Skip((page - 1) * size).Take(size), with no clamping of page or size. If it counts from 0, the offset in FindProductPage.cs must be page * size.",
    "MISSING INPUT: the configuration of ShopCustomer is not in the input. One must exist, because CustomerId is not a key by EF Core convention for a class named ShopCustomer, and ApplyConfigurationsFromAssembly would pick it up. The property Name is assumed to be mapped there to the column DisplayName: that column is NOT NULL without a default and no other property covers it, so the entity could not be inserted otherwise, while the column Name is nullable. This is an inference. If Name maps to the column Name, FindCustomersByName.cs must select and filter [Name] instead, with an additional IS NULL branch for a null parameter.",
    "No configuration of the Payment hierarchy is in the input. The EF Core conventions are assumed: table-per-hierarchy in Payments, the column Discriminator, and the class names 'CardPayment' and 'BankTransfer' as its values. A hidden configuration with other discriminator values would change FindCardPayments.",
    "No global query filters are assumed on any entity; the visible files show none, but configurations that were not supplied could define some.",
    "FindPaymentsOfCustomer returns PaymentRow, a concrete class derived from the abstract Payment, with exactly the four members of Payment. The concrete subtype and the columns CardLast4 and Iban, which the source materializes on CardPayment and BankTransfer objects, are not returned.",
    "FindPaymentsOfCustomer has no discriminator predicate, because EF Core adds none for the root of a hierarchy with a complete discriminator mapping. EF Core would throw on an unknown discriminator value; the translation returns such a row.",
    "FindPaymentsOfCustomer orders by PaidAt only, as the source does; the order of payments with the same PaidAt is undefined in both versions.",
    "EF Core sends minAmount as decimal(18,2), which rounds a value with more decimal places. The translation reproduces this with CAST(@minAmount AS decimal(18,2)).",
    "FindProductPage returns an empty list for size = 0, as EF Core does for Take(0), because T-SQL rejects FETCH NEXT 0 ROWS.",
    "FindCustomerIdsByEmail uses LIKE with escaped wildcards, as EF Core does for EndsWith with a parameter; the comparison follows the case-insensitive collation of the database, and a null domain returns no rows.",
    "CardLast4 and Iban are declared as string? because their columns are nullable. ShopContext and ShopProductConfiguration have no counterpart in Dapper; their mapping is contained in the SQL texts.",
    "The code was neither compiled nor run."
  ]
}
```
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
    // ASSUMPTION: the discriminator value of CardPayment is not part of the input, and the conventional
    // value 'CardPayment' is not the right one. Only a CardPayment can carry a CardLast4, so the value is
    // read from the rows that have one. Once the real value is known, replace the subquery with
    // [p].[Discriminator] = N'<value>' (see the report).
    // EF Core sends the parameter with the type of the column, decimal(18,2); the CAST does the same rounding.
    private const string Sql = """
        SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt], [p].[CardLast4]
        FROM [{{schema}}].[Payments] AS [p]
        WHERE [p].[Discriminator] IN (
                SELECT [d].[Discriminator]
                FROM [{{schema}}].[Payments] AS [d]
                WHERE [d].[CardLast4] IS NOT NULL)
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
    // The property Name is mapped to the column [DisplayName] (see the report).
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

        // ASSUMPTION: Page(page, size) counts pages from 0 (see the report).
        int offset = page * size;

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
    // ASSUMPTION: placeholder value, a guess. PricingPolicy.PremiumThreshold is not part of the input;
    // replace this with the real value (see the report).
    private const decimal PremiumThreshold = 500m;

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
    "MISSING INPUT, VALUE GUESSED, NOT RESOLVED: PricingPolicy.PremiumThreshold is used by FindPremiumProducts, but PricingPolicy is not in the input. The check showed that the earlier placeholder 100 gives other rows than the source, but not what the real value is. The value 500 that stands there now is another guess, not derived from anything in the input. The constant PremiumThreshold in FindPremiumProducts.cs must be replaced with the real value; until then the rows of this query are to be treated as wrong.",
    "MISSING INPUT: the discriminator values of the Payment hierarchy are not in the input. The check showed that FindCardPayments with the conventional value 'CardPayment' returns other rows than the source, from which I conclude that a configuration that was not supplied sets another value. The translation does not guess that value: it takes as card payments all rows whose Discriminator occurs on a row with a non-null CardLast4, because only CardPayment has that property. This fails if no card payment in the table has a CardLast4, or if a row of another type has one. When the real value is known, the subquery in FindCardPayments.cs should be replaced with a comparison with it.",
    "MISSING INPUT: the extension method Page(page, size) from Shop.Infrastructure is not in the input. The check showed that counting pages from 1 gives other rows than the source, so it is now assumed to count from 0, that is Skip(page * size).Take(size), with no clamping of page or size. This is an inference that has not been checked.",
    "MISSING INPUT: the configuration of ShopCustomer is not in the input. The property Name is assumed to be mapped to the column DisplayName, because that column is NOT NULL without a default and no other property covers it. The check found that both runs of FindCustomersByName agree with the source, which supports this.",
    "The Payment hierarchy is assumed to be mapped as table-per-hierarchy to the table Payments with the discriminator column Discriminator, as the table suggests.",
    "No global query filters are assumed on any entity; the visible files show none, but configurations that were not supplied could define some.",
    "FindPaymentsOfCustomer returns PaymentRow, a concrete class derived from the abstract Payment, with exactly the four members of Payment. The concrete subtype and the columns CardLast4 and Iban, which the source materializes on CardPayment and BankTransfer objects, are not returned.",
    "FindPaymentsOfCustomer has no discriminator predicate, because EF Core adds none for the root of a hierarchy with a complete discriminator mapping. EF Core would throw on an unknown discriminator value; the translation returns such a row.",
    "FindPaymentsOfCustomer orders by PaidAt only, as the source does; the order of payments with the same PaidAt is undefined in both versions.",
    "EF Core sends minAmount as decimal(18,2), which rounds a value with more decimal places. The translation reproduces this with CAST(@minAmount AS decimal(18,2)).",
    "FindProductPage returns an empty list for size = 0, as EF Core does for Take(0), because T-SQL rejects FETCH NEXT 0 ROWS.",
    "FindCustomerIdsByEmail uses LIKE with escaped wildcards, as EF Core does for EndsWith with a parameter; the comparison follows the case-insensitive collation of the database, and a null domain returns no rows.",
    "CardLast4 and Iban are declared as string? because their columns are nullable. ShopContext and ShopProductConfiguration have no counterpart in Dapper; their mapping is contained in the SQL texts.",
    "I neither compiled nor ran the code; the changes to FindCardPayments, FindProductPage and FindPremiumProducts have not been checked."
  ]
}
```
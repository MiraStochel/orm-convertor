FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }

    // Read from the column [DisplayName]; the queries alias it to Name (see the report).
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
    // ASSUMPTION: the discriminator value of CardPayment is not in the input, and the EF Core
    // default 'CardPayment' did not return the right rows. The subquery reads the value from the
    // data: only card payments fill [CardLast4]. Once the configured value is known, replace the
    // subquery with a comparison to it (see the report).
    private const string Sql = """
        SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt], [p].[CardLast4]
        FROM [{{schema}}].[Payments] AS [p]
        WHERE [p].[Amount] >= @minAmount
          AND [p].[Discriminator] IN (
              SELECT [c].[Discriminator]
              FROM [{{schema}}].[Payments] AS [c]
              WHERE [c].[CardLast4] IS NOT NULL)
        """;

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        // EF Core sends the parameter with the type of the column, decimal(18,2).
        var parameters = new DynamicParameters();
        parameters.Add("minAmount", minAmount, dbType: DbType.Decimal, precision: 18, scale: 2);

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
    // ASSUMPTION: the property Name is mapped to the column [DisplayName] (see the report).
    private const string Sql = """
        SELECT [s].[CustomerId], [s].[DisplayName] AS [Name], [s].[Email]
        FROM [{{schema}}].[ShopCustomers] AS [s]
        WHERE [s].[DisplayName] = @name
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
        SELECT [s].[ProductId], [s].[ProductName], [s].[Sku], [s].[UnitPrice], [s].[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS [s]
        ORDER BY [s].[ProductName], [s].[ProductId]
        OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY
        """;

    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        // ASSUMPTION: the source's Page(page, size) counts pages from 0 (see the report).
        var offset = page * size;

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
    // PLACEHOLDER: the value of PricingPolicy.PremiumThreshold is not in the input.
    // 500 is a guess; replace it with the real value (see the report).
    private const decimal PremiumThreshold = 500m;

    private const string Sql = """
        SELECT [s].[ProductId], [s].[ProductName], [s].[Sku], [s].[UnitPrice], [s].[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS [s]
        WHERE [s].[IsDiscontinued] = CAST(0 AS bit) AND [s].[UnitPrice] >= @premiumThreshold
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
        SELECT [s].[CustomerId]
        FROM [{{schema}}].[ShopCustomers] AS [s]
        WHERE [s].[Email] LIKE @pattern ESCAPE N'\'
        """;

    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string domain)
    {
        // As in EF Core: wildcards in the argument are literals, and a null argument matches no row.
        string? pattern = domain is null ? null : "%" + EscapeLike(domain);

        return connection.Query(Sql, new { pattern }).ToList();
    }

    private static string EscapeLike(string value)
    {
        return value
            .Replace("\\", "\\\\")
            .Replace("%", "\\%")
            .Replace("_", "\\_")
            .Replace("[", "\\[");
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
  "model": "Claude, made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction about how to give time estimates; it had no effect on the translation."
  ],
  "assumptions": [
    "UNRESOLVED, VALUE GUESSED - FindPremiumProducts: the class PricingPolicy is not in the input, so the value of PricingPolicy.PremiumThreshold is unknown. The check showed that the earlier guess, 100, selects the wrong rows, but not what the right value is. The constant 500 in FindPremiumProducts.cs is another guess without evidence behind it, and this query may well still return wrong rows. Replace the constant with the real value before using the query.",
    "MISSING INPUT, INFERRED - FindCardPayments: no configuration of the Payment hierarchy is in the input. The check showed that filtering on the EF Core default discriminator value 'CardPayment' returns the wrong rows, so I concluded that a configuration that is not shown sets another value. As that value is unknown, the query reads it from the data: it accepts every discriminator value carried by at least one row with a non-null [CardLast4], a column only card payments fill. This returns the right rows if at least one card payment has a CardLast4 and no row of another type has one. Once the configured value is known, replace the subquery with [Discriminator] = N'<value>', which is also simpler and faster.",
    "MISSING INPUT, INFERRED - FindProductPage: the extension method Page from Shop.Infrastructure is not in the input. The check showed that counting pages from 1 returns the wrong rows, so I now assume pages counted from 0, that is Skip(page * size).Take(size), without clamping of page or size. This is the most likely alternative, not a confirmed one.",
    "MISSING INPUT, INFERRED - ShopCustomer mapping: no configuration of ShopCustomer is in the input. I assumed that the property Name is mapped to the NOT NULL column [DisplayName] and not to the nullable column [Name]; the check found that both runs of FindCustomersByName agree with the source under this assumption.",
    "Any configuration that is not shown could also hold a global query filter, a value converter or other column names; I assumed there are none apart from the mapping of Name to [DisplayName] and the discriminator values.",
    "FindPaymentsOfCustomer does not filter on the discriminator, as EF Core does not for the root of a complete hierarchy. I assumed the table holds no discriminator values unknown to the model, for which EF Core would throw.",
    "FindPaymentsOfCustomer returns PaymentRow, a concrete class derived from the abstract Payment, with only the members of Payment; the subtype and its columns CardLast4 and Iban are not returned.",
    "FindPaymentsOfCustomer orders by PaidAt only, as the source does; the order of payments with an equal PaidAt is undefined in both versions.",
    "FindCardPayments sends minAmount as decimal(18,2), as EF Core does for the column type, so a value with more than two decimals is converted in the same way.",
    "FindCustomerIdsByEmail reproduces EndsWith with an escaped LIKE pattern: %, _, [ and \\ in the argument are literals, an empty argument matches every row, a null argument matches none.",
    "FindCustomerIdsByEmail returns List<dynamic> with the one column CustomerId, as the task requires, instead of the List<int> of the source.",
    "The query classes carry the suffix Query, because a C# class cannot contain a method with its own name.",
    "CardLast4 and Iban are declared as nullable strings after their nullable columns; the other string properties are non-nullable.",
    "ShopContext.cs and ShopProductConfiguration.cs have no file of their own in the translation: Dapper has no context or model configuration, so their content went into the SQL texts.",
    "I did not compile or run this version. The check results quoted here belong to the previous version; the changes to FindCardPayments, FindProductPage and FindPremiumProducts are unchecked."
  ]
}
```
FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }

    // Read from the column DisplayName (see the report).
    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;
}

// Abstract in the source; concrete here because Dapper has to instantiate it.
public class Payment
{
    public int PaymentId { get; set; }
    public int CustomerId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaidAt { get; set; }
}

public class CardPayment : Payment
{
    public string? CardLast4 { get; set; }
}

public class BankTransfer : Payment
{
    public string? Iban { get; set; }
}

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
        // Entity Framework Core types the parameter after the column, decimal(18,2),
        // so a value with more decimals is brought to two decimals by the driver.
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
    // ShopCustomer.Name is assumed to be mapped to the column DisplayName (see the report).
    private const string Sql = """
        SELECT [s].[CustomerId], [s].[DisplayName] AS [Name], [s].[Email]
        FROM [{{schema}}].[ShopCustomers] AS [s]
        WHERE [s].[DisplayName] = @name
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
        // SQL Server rejects FETCH NEXT 0 ROWS; an empty page has no rows.
        if (size == 0)
        {
            return new List<ShopProduct>();
        }

        // The first page is assumed to be page 1 (see the report).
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
    // PLACEHOLDER: the input does not contain PricingPolicy.PremiumThreshold.
    // Replace this value with the real one before use (see the report).
    private const decimal PremiumThreshold = 100m;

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
        // The argument is literal text: its LIKE wildcards are escaped.
        // A null argument stays null and matches no row.
        string? pattern = domain is null ? null : "%" + EscapeLikePattern(domain);

        return connection.Query<dynamic>(Sql, new { pattern }).ToList();
    }

    private static string EscapeLikePattern(string value)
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address; ignored.",
    "The interface supplied environment details (working directory, platform, shell, operating system, date, model name) and general working instructions; only the model name was used, for this report."
  ],
  "assumptions": [
    "FindPremiumProducts: PricingPolicy.PremiumThreshold is not in the input and its value cannot be derived from it. The value 100 in the translation is a placeholder guess, not a translated value. If the real threshold is higher, the translation returns extra products; if it is lower, products are missing. Replace the constant PremiumThreshold in FindPremiumProducts.cs with the real value before relying on this query.",
    "FindCustomersByName: the mapping of ShopCustomer is incomplete in the input. By convention Entity Framework Core finds only Id or ShopCustomerId as its key, not CustomerId, so a configuration that is not shown must exist, presumably picked up by ApplyConfigurationsFromAssembly. The table has both Name (nullable) and DisplayName (NOT NULL, no default). I assumed that the missing configuration maps the property Name to the column DisplayName, because otherwise the entity could not insert a row into the table. This is an inference, not something the input states. If Name is mapped to the column Name, the translation filters on the wrong column and returns wrong Name values and other rows. In that case use [Name] in the SELECT and the WHERE, and add OR ([s].[Name] IS NULL AND @name IS NULL), which is how the source treats a null argument when the property is optional.",
    "FindCustomersByName, FindCustomerIdsByEmail: I assumed that the missing configuration of ShopCustomer contains no global query filter, no value converter and no other column for Email. A query filter would make the source return fewer rows than the translation; a converter or another column would change the values or the matches.",
    "FindProductPage: the extension method Page of Shop.Infrastructure is not in the input. I assumed that pages count from 1, that is Skip((page - 1) * size).Take(size), with no clamping of page or size. If pages count from 0, the translation returns the page before the requested one, and page 0 fails with a negative OFFSET. If Page clamps its arguments, the rows differ for arguments outside its limits.",
    "FindCardPayments: no discriminator configuration is shown, so I assumed the default value, the class name 'CardPayment', in the column Discriminator, and no global query filter on Payment. If a configuration that is not shown sets another value, the translation returns no rows or the wrong ones.",
    "FindPaymentsOfCustomer: I assumed that the discriminator mapping is complete, which is the default, so that the source reads the root type without a filter on Discriminator, and that no global query filter exists on Payment. If a row of the customer has a discriminator value the model does not know, the source throws while the translation returns the row; if the mapping was configured as incomplete, the source omits that row while the translation returns it.",
    "FindPaymentsOfCustomer: the source orders by PaidAt only, so the order of payments of one customer with the same PaidAt is undefined in the source and in the translation. I kept the same ORDER BY and added no tie-breaker. With such ties the two results may differ in order, not in content.",
    "FindPaymentsOfCustomer: Payment is concrete in the translation, and the rows carry only the four members of Payment. The source returns CardPayment and BankTransfer instances; their runtime type, CardLast4 and Iban are not returned.",
    "FindCardPayments: I assumed that the source was compiled without nullable reference types, as its unannotated string properties suggest, so that CardLast4 is optional. If they were enabled, the source would throw on a card payment whose CardLast4 is NULL, while the translation returns the row with null."
  ]
}
```
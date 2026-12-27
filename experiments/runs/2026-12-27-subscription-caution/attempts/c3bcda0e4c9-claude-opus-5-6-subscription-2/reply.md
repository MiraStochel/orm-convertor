FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }

    // Read from the column DisplayName (see the assumptions in the report).
    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;
}

public abstract class Payment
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

FILE: PaymentRow.cs | CSharpEntity
```csharp
using System;

namespace Shop;

// Row class with the members of Payment, which is abstract and cannot be instantiated by Dapper.
public class PaymentRow
{
    public int PaymentId { get; set; }
    public int CustomerId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaidAt { get; set; }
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
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        const string sql = """
            SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt], [p].[CardLast4]
            FROM [{{schema}}].[Payments] AS [p]
            WHERE [p].[Discriminator] = N'CardPayment' AND [p].[Amount] >= @minAmount
            """;

        // Entity Framework Core sends the parameter with the precision and scale of the column.
        var parameters = new DynamicParameters();
        parameters.Add("minAmount", minAmount, DbType.Decimal, precision: 18, scale: 2);

        return connection.Query<CardPayment>(sql, parameters).ToList();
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
    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string name)
    {
        // The property Name is read from the column DisplayName (see the assumptions in the report).
        // The IS NULL branch keeps the C# meaning of "== null" should the column be a nullable one.
        const string sql = """
            SELECT [s].[CustomerId], [s].[DisplayName] AS [Name], [s].[Email]
            FROM [{{schema}}].[ShopCustomers] AS [s]
            WHERE [s].[DisplayName] = @name OR ([s].[DisplayName] IS NULL AND @name IS NULL)
            """;

        return connection.Query<ShopCustomer>(sql, new { name }).ToList();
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
    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        // SQL Server rejects FETCH NEXT 0 ROWS; Take(0) yields no rows.
        if (size == 0)
        {
            return new List<ShopProduct>();
        }

        // Assumes that the first page is page 1 (see the assumptions in the report).
        int offset = (page - 1) * size;

        const string sql = """
            SELECT [s].[ProductId], [s].[ProductName], [s].[Sku], [s].[UnitPrice], [s].[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS [s]
            ORDER BY [s].[ProductName], [s].[ProductId]
            OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY
            """;

        return connection.Query<ShopProduct>(sql, new { offset, size }).ToList();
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
    // PLACEHOLDER: the input does not contain PricingPolicy, so this value is a guess.
    // Replace it with the value of PricingPolicy.PremiumThreshold.
    private const decimal PremiumThreshold = 100m;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql = """
            SELECT [s].[ProductId], [s].[ProductName], [s].[Sku], [s].[UnitPrice], [s].[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS [s]
            WHERE [s].[IsDiscontinued] = CAST(0 AS bit) AND [s].[UnitPrice] >= @premiumThreshold
            """;

        var parameters = new DynamicParameters();
        parameters.Add("premiumThreshold", PremiumThreshold, DbType.Decimal, precision: 18, scale: 4);

        return connection.Query<ShopProduct>(sql, parameters).ToList();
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
    public static List<PaymentRow> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        // As in the source, the order of payments with the same PaidAt is not defined.
        const string sql = """
            SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt]
            FROM [{{schema}}].[Payments] AS [p]
            WHERE [p].[CustomerId] = @customerId
            ORDER BY [p].[PaidAt]
            """;

        return connection.Query<PaymentRow>(sql, new { customerId }).ToList();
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
    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string domain)
    {
        // The wildcards of LIKE in the argument are matched literally; a null argument matches no row.
        string? pattern = domain is null
            ? null
            : "%" + domain
                .Replace("\\", "\\\\")
                .Replace("%", "\\%")
                .Replace("_", "\\_")
                .Replace("[", "\\[");

        const string sql = """
            SELECT [s].[CustomerId]
            FROM [{{schema}}].[ShopCustomers] AS [s]
            WHERE [s].[Email] LIKE @pattern ESCAPE N'\'
            """;

        return connection.Query(sql, new { pattern }).ToList();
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
    public static List<ShopProduct> FindDiscontinuedProducts(IDbConnection connection)
    {
        const string sql = """
            SELECT [s].[ProductId], [s].[ProductName], [s].[Sku], [s].[UnitPrice], [s].[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS [s]
            WHERE [s].[IsDiscontinued] = CAST(1 AS bit)
            """;

        return connection.Query<ShopProduct>(sql).ToList();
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
    "System prompt of the interface (Claude Agent SDK): general instructions, including one on time estimates and one on handling downloaded files; not used for the translation",
    "Environment details supplied by the interface: working directory, platform, shell, operating system version, current date, model name; not used for the translation, except the model name for this report",
    "The user's e-mail address, supplied by the interface; ignored"
  ],
  "assumptions": [
    "FindPremiumProducts: the input does not contain PricingPolicy, so the value of PricingPolicy.PremiumThreshold is unknown. The translation uses the placeholder 100, which is a guess with no support in the input. If the real value differs, the query returns too many products (real value higher) or too few (real value lower). Replace the constant PremiumThreshold in FindPremiumProducts.cs with the real value before relying on this query.",
    "FindCustomersByName: the configuration of ShopCustomer is missing from the input. CustomerId is not a key by the conventions of Entity Framework Core (they look for Id or ShopCustomerId), so the model needs a configuration that is not shown, probably a class picked up by ApplyConfigurationsFromAssembly. I assumed that it maps the property Name to the column DisplayName, because DisplayName is NOT NULL without a default and no other property covers it, while the column Name is nullable. This is an inference, not something the input states. If Name is mapped to the column Name, the filter tests the wrong column, so other customers may be returned, with other values in Name, and a null argument would have to return the customers whose Name is NULL. In that case replace [DisplayName] by [Name] in the SQL of FindCustomersByName.cs.",
    "FindCustomersByName, FindCustomerIdsByEmail: I assumed that the missing configuration of ShopCustomer contains nothing else that changes rows, such as a global query filter, a value converter or another column for Email. With a query filter the source would return fewer customers than the translation.",
    "FindProductPage: the extension method Page of Shop.Infrastructure is missing from the input. I assumed Skip((page - 1) * size).Take(size), so that the first page is page 1, with no clamping of the arguments. If pages count from 0, every call returns the page before the expected one, and page 0 fails with a negative OFFSET; the offset would then have to be page * size. If the helper clamps page or size, results differ for out-of-range arguments.",
    "FindProductPage: for size 0 I assumed that Entity Framework Core 10.0.10 returns an empty list for Take(0) and does not send FETCH NEXT 0 ROWS, which SQL Server rejects. If that does not hold, the source raises an error where the translation returns no rows.",
    "FindCardPayments, FindPaymentsOfCustomer: no configuration of Payment is shown, and an unseen one could exist in the assembly. I assumed the conventions: one table for the hierarchy, the column Discriminator, the class name 'CardPayment' as the value of card payments, and no query filter. If other discriminator values are configured, FindCardPayments returns no rows or the wrong ones; a query filter would make the source return fewer rows in both queries. FindPaymentsOfCustomer does not filter on the discriminator; for a row whose discriminator belongs to no mapped class, the source is expected to raise an error where the translation returns the row.",
    "FindPaymentsOfCustomer: the source orders by PaidAt only, so the order of payments of one customer with the same PaidAt is not defined by the database. The translation keeps the same ORDER BY and adds no tie-breaker, assuming that the equivalent statement gets the same execution plan and returns ties in the same order. If it does not, the same rows are returned, but tied rows may be in another order."
  ]
}
```
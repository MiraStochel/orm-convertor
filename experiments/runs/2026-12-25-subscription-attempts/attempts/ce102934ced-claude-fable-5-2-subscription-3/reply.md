FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string? Name { get; set; }
    public string Email { get; set; } = string.Empty;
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
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: FindCardPayments.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    // TPH hierarchy: CardPayment rows are the rows of [Payments] whose discriminator is 'CardPayment'.
    // EF Core sends @minAmount typed as decimal(18,2) (the type of the Amount property), so the value is
    // rounded to two decimals before the comparison; the CAST reproduces that.
    private const string Sql = @"
SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt], [p].[CardLast4]
FROM [{{schema}}].[Payments] AS [p]
WHERE [p].[Discriminator] = N'CardPayment'
  AND [p].[Amount] >= CAST(@minAmount AS decimal(18, 2))";

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        return connection.Query<CardPayment>(Sql, new { minAmount }).AsList();
    }
}
```

FILE: FindCustomersByName.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersByNameQuery
{
    // EF Core applies C# null semantics: a null argument matches the rows whose Name IS NULL.
    private const string Sql = @"
SELECT [c].[CustomerId], [c].[Name], [c].[Email]
FROM [{{schema}}].[ShopCustomers] AS [c]
WHERE [c].[Name] = @name
   OR ([c].[Name] IS NULL AND @name IS NULL)";

    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string? name)
    {
        return connection.Query<ShopCustomer>(Sql, new { name }).AsList();
    }
}
```

FILE: FindProductPage.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductPageQuery
{
    private const string Sql = @"
SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS [p]
ORDER BY [p].[ProductName], [p].[ProductId]
OFFSET @skip ROWS FETCH NEXT @size ROWS ONLY";

    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        // ASSUMPTION: the source calls the extension method Page(page, size) from Shop.Infrastructure,
        // whose definition is not part of the input. It is assumed to be
        // Skip((page - 1) * size).Take(size), i.e. page numbers start at 1.
        // If the source numbers pages from 0, change the next line to: var skip = page * size;
        var skip = (page - 1) * size;

        return connection.Query<ShopProduct>(Sql, new { skip, size }).AsList();
    }
}
```

FILE: FindPremiumProducts.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindPremiumProductsQuery
{
    // The source compares UnitPrice with PricingPolicy.PremiumThreshold. Neither the class PricingPolicy
    // nor the value of PremiumThreshold is part of the input, and the value is not invented here.
    // Set this field to the value of PricingPolicy.PremiumThreshold of the source application
    // (for example: = 100m;) - until then the method throws instead of returning wrong rows.
    private static readonly decimal? PremiumThreshold = null;

    private const string Sql = @"
SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS [p]
WHERE [p].[IsDiscontinued] = CAST(0 AS bit)
  AND [p].[UnitPrice] >= @premiumThreshold";

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        if (PremiumThreshold is not decimal premiumThreshold)
        {
            throw new NotSupportedException(
                "FindPremiumProducts cannot be run: the value of PricingPolicy.PremiumThreshold is not part of " +
                "the translated input. Set FindPremiumProductsQuery.PremiumThreshold to the value used by the source application.");
        }

        return connection.Query<ShopProduct>(Sql, new { premiumThreshold }).AsList();
    }
}
```

FILE: FindPaymentsOfCustomer.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsOfCustomerQuery
{
    // The source orders by PaidAt only; the order of rows with equal PaidAt is as undefined here as it is there.
    private const string Sql = @"
SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt], [p].[Discriminator], [p].[CardLast4], [p].[Iban]
FROM [{{schema}}].[Payments] AS [p]
WHERE [p].[CustomerId] = @customerId
ORDER BY [p].[PaidAt]";

    public static List<Payment> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        var rows = connection.Query<PaymentRow>(Sql, new { customerId }).AsList();
        var result = new List<Payment>(rows.Count);

        foreach (var row in rows)
        {
            // Same materialization as the TPH hierarchy of the source: the discriminator selects the class.
            Payment payment = row.Discriminator switch
            {
                "CardPayment" => new CardPayment { CardLast4 = row.CardLast4 },
                "BankTransfer" => new BankTransfer { Iban = row.Iban },
                _ => throw new InvalidOperationException(
                    "Unable to materialize a row of type 'Payment': no class matches the discriminator value '" +
                    row.Discriminator + "'.")
            };

            payment.PaymentId = row.PaymentId;
            payment.CustomerId = row.CustomerId;
            payment.Amount = row.Amount;
            payment.PaidAt = row.PaidAt;

            result.Add(payment);
        }

        return result;
    }

    private sealed class PaymentRow
    {
        public int PaymentId { get; set; }
        public int CustomerId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaidAt { get; set; }
        public string? Discriminator { get; set; }
        public string? CardLast4 { get; set; }
        public string? Iban { get; set; }
    }
}
```

FILE: FindCustomerIdsByEmail.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Dapper;

namespace Shop;

public static class FindCustomerIdsByEmailQuery
{
    // EF Core translates EndsWith(parameter) into LIKE with a pattern built on the client:
    // '%' + the value with its LIKE wildcards escaped by '\'.
    private const string Sql = @"
SELECT [c].[CustomerId]
FROM [{{schema}}].[ShopCustomers] AS [c]
WHERE [c].[Email] LIKE @domain_endswith ESCAPE N'\'";

    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string? domain)
    {
        var domain_endswith = BuildEndsWithPattern(domain);

        return connection.Query(Sql, new { domain_endswith }).AsList();
    }

    private static string? BuildEndsWithPattern(string? value)
    {
        if (value is null)
        {
            // LIKE NULL matches no row, as in the source.
            return null;
        }

        if (value.Length == 0)
        {
            // Every string ends with the empty string, but LIKE '' matches only the empty string.
            return "%";
        }

        var builder = new StringBuilder(value.Length + 8);
        builder.Append('%');

        foreach (var c in value)
        {
            if (c == '%' || c == '_' || c == '[' || c == '\\')
            {
                builder.Append('\\');
            }

            builder.Append(c);
        }

        return builder.ToString();
    }
}
```

FILE: FindDiscontinuedProducts.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindDiscontinuedProductsQuery
{
    private const string Sql = @"
SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS [p]
WHERE [p].[IsDiscontinued] = CAST(1 AS bit)";

    public static List<ShopProduct> FindDiscontinuedProducts(IDbConnection connection)
    {
        return connection.Query<ShopProduct>(Sql).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system prompt describing the agent and its environment (working directory, platform, shell, OS version, current date, model name). Only the model name was used, for the 'model' field of this report; the rest was ignored.",
    "The interface attached a context note with the user's e-mail address. It was ignored and is not reproduced here."
  ],
  "assumptions": [
    "NOT TRANSLATABLE AS GIVEN - FindPremiumProducts: the source compares UnitPrice with PricingPolicy.PremiumThreshold, but neither the class PricingPolicy nor its value is in the input. I did not invent a value. The file compiles and holds the complete SQL, but the method throws NotSupportedException until the private field PremiumThreshold in FindPremiumProductsQuery is set to the source's value. The value is compared as given, without rounding to decimal(18,4); this matches the source for any threshold with at most four decimals.",
    "UNVERIFIED GUESS - FindProductPage: the extension method Page(page, size) from Shop.Infrastructure is not in the input. I assumed it is Skip((page - 1) * size).Take(size), i.e. page numbers start at 1, with no clamping of arguments. If the source numbers pages from 0 or does anything else, the returned rows differ; the offset is computed in one marked line of the method.",
    "ShopContext.cs and ShopProductConfiguration.cs have no file of their own in the translation, because the task allows no configuration or repository class. Their content (default schema, table names from the DbSet names, key and column types) is carried by the SQL texts and the entity classes.",
    "Table mapping follows EF Core conventions and matches the given DDL: ShopCustomer -> ShopCustomers, ShopProduct -> ShopProducts, and Payment, CardPayment and BankTransfer -> one table Payments (table per hierarchy) with the column Discriminator holding the class names 'CardPayment' and 'BankTransfer'.",
    "The column ShopCustomers.DisplayName is not mapped by the source entity, so it is neither selected nor added to ShopCustomer.",
    "FindCustomersByName: EF Core applies C# null semantics, so a null argument returns the customers whose Name IS NULL. The SQL reproduces this, and the parameter is declared string?.",
    "FindCardPayments: EF Core sends minAmount as decimal(18,2), the default mapping of the Amount property, and I assumed Microsoft.Data.SqlClient rounds the value to that scale (its default). The SQL therefore casts the parameter to decimal(18,2). For arguments with at most two decimals this changes nothing.",
    "FindCustomerIdsByEmail: EF Core translates EndsWith with a parameter into LIKE with a client-built pattern ('%' plus the value, with %, _, [ and the backslash escaped). The translation builds the same pattern: a null argument returns no rows and an empty string returns all customers. The method returns List<dynamic> with one column CustomerId; the SQL parameter is named domain_endswith, as EF Core names it.",
    "FindPaymentsOfCustomer returns List<Payment> holding CardPayment and BankTransfer instances, as the source does. Payment stays abstract, so the rows are read into a private row class and converted by discriminator. An unknown discriminator value throws InvalidOperationException, as EF Core's materializer does.",
    "FindPaymentsOfCustomer orders by PaidAt only, exactly as the source. The order of payments with the same PaidAt is undefined in the source, and I added no tie-breaker; an ordered comparison is only reliable where PaidAt values of one customer are distinct.",
    "Discriminator values are assumed to be stored exactly as 'CardPayment' and 'BankTransfer'. FindCardPayments filters with the case-insensitive database collation as EF Core's SQL does, but does not reproduce EF Core's exception for a value that differs only in case or trailing spaces.",
    "Queries without OrderBy in the source (FindCardPayments, FindCustomersByName, FindPremiumProducts, FindCustomerIdsByEmail, FindDiscontinuedProducts) return their rows in no defined order, as in the source.",
    "Each query class is named after its method with the suffix Query (for example FindCardPaymentsQuery.FindCardPayments), because C# does not allow a member to carry the name of its enclosing type.",
    "Because the caller compiles with nullable reference types enabled, properties over nullable columns (Name, CardLast4, Iban) are declared string?, and non-nullable string properties are initialised to string.Empty. Names and CLR types are otherwise unchanged.",
    "Query files keep the input's file names (ending in .query.cs); the two input files without a counterpart are named above."
  ]
}
```
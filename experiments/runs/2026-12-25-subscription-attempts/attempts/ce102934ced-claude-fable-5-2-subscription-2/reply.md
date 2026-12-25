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
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        // The source sends minAmount as a decimal(18,2) parameter (the type of the column Amount in its model),
        // so the driver rounds the value to two decimal places before the comparison. The CAST does the same.
        const string sql = """
            SELECT p.[PaymentId], p.[CustomerId], p.[Amount], p.[PaidAt], p.[CardLast4]
            FROM [{{schema}}].[Payments] AS p
            WHERE p.[Discriminator] = N'CardPayment'
              AND p.[Amount] >= CAST(@minAmount AS decimal(18,2))
            """;

        return connection.Query<CardPayment>(sql, new { minAmount }).ToList();
    }
}
```

FILE: FindCustomersByName.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomersByNameQuery
{
    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string? name)
    {
        // The source compares with C# null semantics: a null name finds the rows whose Name is NULL.
        const string sql = """
            SELECT c.[CustomerId], c.[Name], c.[Email]
            FROM [{{schema}}].[ShopCustomers] AS c
            WHERE c.[Name] = @name
               OR (c.[Name] IS NULL AND @name IS NULL)
            """;

        return connection.Query<ShopCustomer>(sql, new { name }).ToList();
    }
}
```

FILE: FindProductPage.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindProductPageQuery
{
    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        // The extension method Page(page, size) of Shop.Infrastructure is not part of the input.
        // Assumed: Skip((page - 1) * size).Take(size), with page counted from 1.
        const string sql = """
            SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS p
            ORDER BY p.[ProductName], p.[ProductId]
            OFFSET (@page - 1) * @size ROWS FETCH NEXT @size ROWS ONLY
            """;

        return connection.Query<ShopProduct>(sql, new { page, size }).ToList();
    }
}
```

FILE: FindPremiumProducts.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindPremiumProductsQuery
{
    // The source compares UnitPrice with PricingPolicy.PremiumThreshold. The class PricingPolicy is not part
    // of the input, so its value is unknown to this translation and no value is invented here.
    // Put the value of the application's PricingPolicy.PremiumThreshold here.
    private static readonly decimal? PremiumThreshold = null;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        if (PremiumThreshold is not decimal premiumThreshold)
        {
            throw new InvalidOperationException(
                "FindPremiumProducts needs the value of PricingPolicy.PremiumThreshold, which the translated input " +
                "does not contain. Set FindPremiumProductsQuery.PremiumThreshold to that value.");
        }

        const string sql = """
            SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.[IsDiscontinued] = 0
              AND p.[UnitPrice] >= @premiumThreshold
            """;

        return connection.Query<ShopProduct>(sql, new { premiumThreshold }).ToList();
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
    public static List<Payment> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = """
            SELECT p.[PaymentId], p.[CustomerId], p.[Amount], p.[PaidAt], p.[Discriminator], p.[CardLast4], p.[Iban]
            FROM [{{schema}}].[Payments] AS p
            WHERE p.[CustomerId] = @customerId
            ORDER BY p.[PaidAt]
            """;

        var result = new List<Payment>();

        using (var reader = connection.ExecuteReader(sql, new { customerId }))
        {
            // One row parser per concrete class of the hierarchy; the column Discriminator selects it.
            var cardPayment = reader.GetRowParser<Payment>(typeof(CardPayment));
            var bankTransfer = reader.GetRowParser<Payment>(typeof(BankTransfer));
            int discriminator = reader.GetOrdinal("Discriminator");

            while (reader.Read())
            {
                string value = reader.GetString(discriminator);
                switch (value)
                {
                    case "CardPayment":
                        result.Add(cardPayment(reader));
                        break;
                    case "BankTransfer":
                        result.Add(bankTransfer(reader));
                        break;
                    default:
                        throw new InvalidOperationException(
                            "Unable to materialize a row of 'Payments': unknown discriminator value '" + value + "'.");
                }
            }
        }

        return result;
    }
}
```

FILE: FindCustomerIdsByEmail.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Dapper;

namespace Shop;

public static class FindCustomerIdsByEmailQuery
{
    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string? domain)
    {
        // The source translates EndsWith(parameter) into LIKE with a pattern whose wildcards are escaped
        // on the client; the same pattern is built here and sent under the name of the parameter.
        const string sql = """
            SELECT c.[CustomerId]
            FROM [{{schema}}].[ShopCustomers] AS c
            WHERE c.[Email] LIKE @domain ESCAPE N'\'
            """;

        return connection.Query(sql, new { domain = ToEndsWithPattern(domain) }).ToList();
    }

    private static string? ToEndsWithPattern(string? value)
    {
        if (value is null)
        {
            // LIKE NULL is never true: no row, as in the source.
            return null;
        }

        if (value.Length == 0)
        {
            // Every string ends with the empty string.
            return "%";
        }

        var builder = new StringBuilder(value.Length + 1);
        builder.Append('%');
        foreach (char c in value)
        {
            if (c is '%' or '_' or '[' or '\\')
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
using System.Linq;
using Dapper;

namespace Shop;

public static class FindDiscontinuedProductsQuery
{
    public static List<ShopProduct> FindDiscontinuedProducts(IDbConnection connection)
    {
        const string sql = """
            SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.[IsDiscontinued] = 1
            """;

        return connection.Query<ShopProduct>(sql).ToList();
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
    "A system reminder supplied by the interface that carries the email address of the user's account. It was ignored and is not used or reproduced in the translation.",
    "An environment block supplied by the interface (working directory, platform, shell, OS version, current date, model name). It was ignored except for the model name, which fills the field 'model' of this report."
  ],
  "assumptions": [
    "NOT TRANSLATABLE AS GIVEN - FindPremiumProducts: the source reads PricingPolicy.PremiumThreshold, and the class PricingPolicy is not in the input. I did not invent a value. The file compiles and holds the full SQL, but the method throws InvalidOperationException until the private field FindPremiumProductsQuery.PremiumThreshold is set to the application's value. I assumed the value converts to decimal and has at most four decimal places.",
    "UNVERIFIED GUESS - FindProductPage: the extension method Page(page, size) of Shop.Infrastructure is not in the input. I assumed the common form Skip((page - 1) * size).Take(size), with page counted from 1. If the application counts pages from 0, the OFFSET expression must be @page * @size.",
    "The source project is assumed to compile without nullable reference types (Shop.cs has no annotations), so ShopCustomer.Name is an optional column in the EF model, as in the table. FindCustomersByName therefore keeps the C# null semantics of EF Core: a null name returns the rows whose Name is NULL.",
    "EF Core conventions are assumed for everything the input does not configure: tables ShopCustomers, ShopProducts and Payments named after the DbSet properties, one table for the Payment hierarchy with the column Discriminator, and the discriminator values 'CardPayment' and 'BankTransfer'.",
    "FindPaymentsOfCustomer returns List<Payment> whose elements are CardPayment or BankTransfer instances, chosen by Discriminator with Dapper row parsers, so each row has the members of Payment plus those of its own class. Payment stays abstract. A row with any other discriminator value throws InvalidOperationException, as the source would fail to materialize it.",
    "FindPaymentsOfCustomer orders by PaidAt only, as the source does. The order of payments with equal PaidAt is undefined in both versions; I assumed the compared data has no such ties.",
    "FindCardPayments: EF Core sends minAmount as a decimal(18,2) parameter (its default mapping for the unconfigured property Amount), and Microsoft.Data.SqlClient rounds the value to that scale. The translation reproduces this with CAST(@minAmount AS decimal(18,2)).",
    "FindCustomerIdsByEmail: EF Core 10 translates EndsWith with a parameter into LIKE with a client-side escaped pattern and ESCAPE '\\'. The translation builds the same pattern ('%' plus the value with %, _, [ and \\ escaped) and sends it as @domain. A null domain returns no row and an empty domain returns every row, as in the source.",
    "FindCustomerIdsByEmail returns List<dynamic> with one column CustomerId per row, following the stated shape for projections, instead of List<int>.",
    "The entity classes read only the columns the source model maps; ShopCustomers.DisplayName is not read. String properties over nullable columns (Name, CardLast4, Iban) are declared string?, and those over NOT NULL columns are initialised to string.Empty, so the files compile cleanly with nullable reference types enabled. The query parameters name and domain are declared string? because the SQL handles null.",
    "ShopContext.cs and ShopProductConfiguration.cs have no file of their own in the translation, because the answer may contain no configuration. Their content (default schema, table names, keys, column types) is carried by the SQL texts and the entity classes.",
    "The query classes are named <MethodName>Query, because a C# class cannot contain a method with its own name. The query files keep the input file names; the entity classes stay together in Shop.cs.",
    "The SQL texts are non-interpolated raw string literals, so the placeholder {{schema}} stands in them literally until it is replaced. The schema name is assumed to be valid inside square brackets.",
    "No command timeout, transaction or session setting is set by the translation; the caller's environment applies."
  ]
}
```
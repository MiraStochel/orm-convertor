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

FILE: PaymentRow.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class PaymentRow
{
    public int PaymentId { get; set; }
    public int CustomerId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaidAt { get; set; }
}
```

FILE: FindCardPayments.query.cs | CSharpQuery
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
            WHERE [p].[Discriminator] = N'CardPayment'
              AND [p].[Amount] >= CAST(@minAmount AS decimal(18, 2))
            """;

        return connection.Query<CardPayment>(sql, new { minAmount }).ToList();
    }
}
```

FILE: FindCustomersByName.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomersByNameQuery
{
    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string? name)
    {
        const string sql = """
            SELECT [s].[CustomerId], [s].[Name], [s].[Email]
            FROM [{{schema}}].[ShopCustomers] AS [s]
            WHERE [s].[Name] = @name
               OR ([s].[Name] IS NULL AND @name IS NULL)
            """;

        return connection.Query<ShopCustomer>(sql, new { name }).ToList();
    }
}
```

FILE: FindProductPage.query.cs | CSharpQuery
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
        // ASSUMPTION: Shop.Infrastructure.Page(page, size) is not part of the input.
        // It is taken as 1-based paging: Skip((page - 1) * size).Take(size).
        int offset = unchecked((page - 1) * size);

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

FILE: FindPremiumProducts.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindPremiumProductsQuery
{
    // ASSUMPTION: PricingPolicy.PremiumThreshold is not part of the input.
    // The value below is a placeholder and must be replaced with the real threshold.
    private const decimal PremiumThreshold = 100m;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql = """
            SELECT [s].[ProductId], [s].[ProductName], [s].[Sku], [s].[UnitPrice], [s].[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS [s]
            WHERE [s].[IsDiscontinued] = CAST(0 AS bit)
              AND [s].[UnitPrice] >= CAST(@premiumThreshold AS decimal(18, 4))
            """;

        return connection.Query<ShopProduct>(sql, new { premiumThreshold = PremiumThreshold }).ToList();
    }
}
```

FILE: FindPaymentsOfCustomer.query.cs | CSharpQuery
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

FILE: FindCustomerIdsByEmail.query.cs | CSharpQuery
```csharp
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
        // Same LIKE pattern as EF Core builds for EndsWith with a parameter:
        // null stays null (no row), "" becomes "%", otherwise "%" + the escaped value.
        string? domain_endswith;
        if (domain is null)
        {
            domain_endswith = null;
        }
        else if (domain.Length == 0)
        {
            domain_endswith = "%";
        }
        else
        {
            var builder = new StringBuilder("%", domain.Length + 8);
            foreach (char c in domain)
            {
                if (c == '%' || c == '_' || c == '[' || c == '\\')
                {
                    builder.Append('\\');
                }

                builder.Append(c);
            }

            domain_endswith = builder.ToString();
        }

        const string sql = """
            SELECT [s].[CustomerId]
            FROM [{{schema}}].[ShopCustomers] AS [s]
            WHERE [s].[Email] LIKE @domain_endswith ESCAPE N'\'
            """;

        return connection.Query(sql, new { domain_endswith }).ToList();
    }
}
```

FILE: FindDiscontinuedProducts.query.cs | CSharpQuery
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
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder with the user's e-mail address; it was ignored and is not reproduced here.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model name and knowledge cutoff); only the model name was used, for the 'model' field of this report.",
    "No memory, saved fact, custom instruction, project or uploaded file was used."
  ],
  "assumptions": [
    "UNRESOLVED INPUT - FindProductPage: the extension method Page(page, size) from Shop.Infrastructure is not in the input. I assumed 1-based paging, Skip((page - 1) * size).Take(size), with the offset computed in unchecked C# int arithmetic. If the real helper is 0-based (Skip(page * size)), the single line computing 'offset' must change. This query's rows are therefore not verified against the source.",
    "UNRESOLVED INPUT - FindPremiumProducts: PricingPolicy.PremiumThreshold is not in the input and cannot be referenced, because the caller compiles only these files. I used a placeholder constant of 100m, assumed to be a decimal, in FindPremiumProductsQuery.PremiumThreshold. It must be replaced with the real value; until then the rows of this query are not verified against the source.",
    "ShopContext.cs and ShopProductConfiguration.cs have no output file of their own, because the answer form allows only entity and query files. Their content (default schema {{schema}}, table names from the DbSet names, key, column facets) is carried by the SQL texts.",
    "The assembly holds no IEntityTypeConfiguration other than the ShopProductConfiguration shown, so everything else maps by EF Core conventions: tables ShopCustomers, ShopProducts and Payments, and columns named after the properties.",
    "ShopCustomer.Name maps to the column [Name], not [DisplayName]. [DisplayName] is not mapped by the source entity, so it is neither read nor added to the class.",
    "Payment, CardPayment and BankTransfer are a table-per-hierarchy mapping on [Payments] with the conventional discriminator column [Discriminator] and the values 'CardPayment' and 'BankTransfer'. FindCardPayments filters on N'CardPayment'. FindPaymentsOfCustomer adds no discriminator filter, as EF Core adds none for the root of a complete hierarchy; the table is assumed to hold only these two discriminator values (EF Core would throw on any other).",
    "FindPaymentsOfCustomer returns the new class PaymentRow, which has exactly the four members of Payment (PaymentId, CustomerId, Amount, PaidAt), because Payment is abstract and Dapper cannot instantiate it. CardLast4, Iban and Discriminator are not returned. The ORDER BY is [PaidAt] only, as in the source, so rows with equal PaidAt have no defined order in either version.",
    "Payment.Amount has no configured precision, so EF Core maps it as decimal(18,2) and sends @minAmount with precision 18 and scale 2 (SqlClient rounds the value). The translation reproduces this with CAST(@minAmount AS decimal(18, 2)). The threshold in FindPremiumProducts is cast to decimal(18, 4) for the same reason, from HasPrecision(18, 4).",
    "The source project is compiled without nullable reference types (the entity strings carry no annotation or initializer), so ShopCustomer.Name is an optional property. FindCustomersByName with a null name therefore returns the rows whose [Name] IS NULL, as EF Core's null semantics do; a non-null name is compared with '='.",
    "FindCustomerIdsByEmail follows EF Core 10's translation of EndsWith with a parameter: [Email] LIKE pattern ESCAPE backslash, where the pattern is built in C# as '%' plus the value with %, _, [ and backslash escaped by a backslash. An empty value gives '%', and a null value gives a NULL pattern and no rows. It returns List<dynamic> with the single column CustomerId.",
    "The parameters 'name' and 'domain' are declared as string? so that a null argument compiles without warnings under nullable reference types; the names and runtime types are unchanged.",
    "In the translated entity classes, strings read from nullable columns (Name, CardLast4, Iban) are declared string?, and strings read from NOT NULL columns are initialised with string.Empty to compile without nullable warnings. Payment stays abstract, as in the input.",
    "Each query file holds one public static class named after the method with the suffix 'Query' (for example FindCardPaymentsQuery.FindCardPayments), because C# does not allow a method to have the name of its enclosing class. The output files keep the input file names.",
    "The query files repeat the implicit usings System.Collections.Generic and System.Linq explicitly; this is harmless when the caller also supplies them.",
    "No command timeout, transaction or Dapper setting is set by the translation; the queries use the connection as given.",
    "No tool was used and nothing was compiled or run; the code is unverified against a compiler or a database."
  ]
}
```
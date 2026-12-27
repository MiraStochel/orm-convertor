FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }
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
    public string? ProductName { get; set; }
    public string? Sku { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: PaymentRow.cs | CSharpEntity
```csharp
namespace Shop;

// Concrete row class for queries over the whole Payment hierarchy (Payment itself is abstract
// and cannot be instantiated by Dapper). It carries exactly the members of Payment:
// PaymentId, CustomerId, Amount, PaidAt.
public class PaymentRow : Payment
{
}
```

FILE: FindCardPayments.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        // EF Core sends the parameter typed like the compared column (decimal(18,2) by convention),
        // so the value is rounded to two decimals before the comparison; the CAST does the same.
        const string sql = """
            SELECT p.[PaymentId], p.[CustomerId], p.[Amount], p.[PaidAt], p.[CardLast4]
            FROM [{{schema}}].[Payments] AS p
            WHERE p.[Discriminator] = N'CardPayment'
              AND p.[Amount] >= CAST(@minAmount AS decimal(18, 2))
            """;

        return connection.Query<CardPayment>(sql, new { minAmount }).AsList();
    }
}
```

FILE: FindCustomersByName.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersByNameQuery
{
    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string name)
    {
        // EF Core translates a null argument to "[Name] IS NULL"; the second branch keeps that.
        const string sql = """
            SELECT c.[CustomerId], c.[Name], c.[Email]
            FROM [{{schema}}].[ShopCustomers] AS c
            WHERE c.[Name] = @name
               OR (@name IS NULL AND c.[Name] IS NULL)
            """;

        return connection.Query<ShopCustomer>(sql, new { name }).AsList();
    }
}
```

FILE: FindProductPage.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductPageQuery
{
    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        // ASSUMPTION: the extension Page(page, size) of Shop.Infrastructure is not part of the input.
        // It is taken as 1-based paging: Skip((page - 1) * size).Take(size).
        // If the real helper is 0-based, the offset must be page * size instead.
        const string sql = """
            SELECT s.[ProductId], s.[ProductName], s.[Sku], s.[UnitPrice], s.[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS s
            ORDER BY s.[ProductName], s.[ProductId]
            OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY
            """;

        int offset = (page - 1) * size;

        return connection.Query<ShopProduct>(sql, new { offset, size }).AsList();
    }
}
```

FILE: FindPremiumProducts.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPremiumProductsQuery
{
    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        // PLACEHOLDER: the source compares with PricingPolicy.PremiumThreshold, whose value is not
        // part of the input. 100m is NOT a known value; replace it with the real threshold.
        // Until then this query is not guaranteed to return the rows of the source.
        const decimal premiumThreshold = 100m;

        const string sql = """
            SELECT s.[ProductId], s.[ProductName], s.[Sku], s.[UnitPrice], s.[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS s
            WHERE s.[IsDiscontinued] = CAST(0 AS bit)
              AND s.[UnitPrice] >= @premiumThreshold
            """;

        return connection.Query<ShopProduct>(sql, new { premiumThreshold }).AsList();
    }
}
```

FILE: FindPaymentsOfCustomer.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsOfCustomerQuery
{
    public static List<PaymentRow> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        // Whole hierarchy (card payments and bank transfers), as the source: no discriminator filter.
        const string sql = """
            SELECT p.[PaymentId], p.[CustomerId], p.[Amount], p.[PaidAt]
            FROM [{{schema}}].[Payments] AS p
            WHERE p.[CustomerId] = @customerId
            ORDER BY p.[PaidAt]
            """;

        return connection.Query<PaymentRow>(sql, new { customerId }).AsList();
    }
}
```

FILE: FindCustomerIdsByEmail.query.cs | CSharpQuery
```csharp
using System.Data;
using System.Text;
using Dapper;

namespace Shop;

public static class FindCustomerIdsByEmailQuery
{
    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string domain)
    {
        const string sql = """
            SELECT c.[CustomerId]
            FROM [{{schema}}].[ShopCustomers] AS c
            WHERE c.[Email] LIKE @domain_endswith ESCAPE N'\'
            """;

        // Same pattern as EF Core builds for EndsWith(parameter) on SQL Server:
        // null stays null (no row), "" becomes "%", otherwise "%" + the value with
        // the characters %, _, [ and \ escaped by \.
        string? pattern;
        if (domain is null)
        {
            pattern = null;
        }
        else if (domain.Length == 0)
        {
            pattern = "%";
        }
        else
        {
            var builder = new StringBuilder(domain.Length + 8);
            builder.Append('%');
            foreach (char c in domain)
            {
                if (c is '%' or '_' or '[' or '\\')
                {
                    builder.Append('\\');
                }

                builder.Append(c);
            }

            pattern = builder.ToString();
        }

        return connection.Query(sql, new { domain_endswith = pattern }).AsList();
    }
}
```

FILE: FindDiscontinuedProducts.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindDiscontinuedProductsQuery
{
    public static List<ShopProduct> FindDiscontinuedProducts(IDbConnection connection)
    {
        const string sql = """
            SELECT s.[ProductId], s.[ProductName], s.[Sku], s.[UnitPrice], s.[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS s
            WHERE s.[IsDiscontinued] = CAST(1 AS bit)
            """;

        return connection.Query<ShopProduct>(sql).AsList();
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
    "An automatically attached note with the email address of the user's account: ignored, not used anywhere in the translation and not repeated here.",
    "An environment description supplied by the interface (working directory, platform and OS, shell, current date, model name): ignored, except that the model name fills the 'model' field of this report."
  ],
  "assumptions": [
    "NOT VERIFIABLE - FindPremiumProducts: the value of PricingPolicy.PremiumThreshold is not part of the input, and the class is not available to the caller's build. The SQL is translated in full, but the threshold is a placeholder local constant (100m) that is not a known value. Until it is replaced with the real value, this query is not guaranteed to return the rows of the source.",
    "NOT VERIFIABLE - FindProductPage: the extension method Page(page, size) of Shop.Infrastructure is not part of the input. I assumed 1-based paging, Skip((page - 1) * size).Take(size), which gives OFFSET (page - 1) * size ROWS FETCH NEXT size ROWS ONLY. If the helper is 0-based, the offset must be page * size; if it clamps or validates its arguments, that is not reproduced.",
    "Hidden configuration: ShopContext calls ApplyConfigurationsFromAssembly, but only ShopProductConfiguration is shown. ShopCustomer has no key by EF convention (CustomerId is neither Id nor ShopCustomerId), so the model as shown would not build; at least one configuration that is not shown must exist. I assumed that the configurations not shown declare only keys and change no table name, column name, column type, inheritance strategy, discriminator or query filter.",
    "Table and column names follow EF Core conventions: tables [{{schema}}].[ShopCustomers], [{{schema}}].[ShopProducts] and [{{schema}}].[Payments] (named after the DbSet properties), and columns named after the properties.",
    "Payment, CardPayment and BankTransfer are mapped table-per-hierarchy in the single table Payments, with a string column Discriminator holding the type names 'CardPayment' and 'BankTransfer'. FindCardPayments filters on Discriminator = N'CardPayment'; FindPaymentsOfCustomer has no discriminator filter, as EF Core generates none for the root of a complete hierarchy.",
    "FindCardPayments: EF Core types the parameter like the compared column Amount (decimal(18,2) by convention, no precision configured), and Microsoft.Data.SqlClient rounds the value to that scale. The translation reproduces this with CAST(@minAmount AS decimal(18, 2)). If Amount is configured with another precision in a configuration that is not shown, the cast must be adjusted.",
    "FindPaymentsOfCustomer returns List<PaymentRow>. PaymentRow is a new concrete class deriving from the abstract Payment with no members of its own, so it carries exactly PaymentId, CustomerId, Amount and PaidAt. The subtype and the subtype columns (CardLast4, Iban) are not returned, following the calling contract stated in the task.",
    "FindPaymentsOfCustomer orders by PaidAt only, as the source does. The order of rows with equal PaidAt is not determined by the source, so it is not determined by the translation either.",
    "FindCustomerIdsByEmail: EF Core 10 translates EndsWith(parameter) to LIKE @p ESCAPE N'\\' with a pattern built on the client: null stays null (no row), the empty string becomes '%', otherwise '%' plus the value with %, _, [ and \\ escaped by \\. The translation builds the same pattern in C#. It returns List<dynamic> with the single column CustomerId.",
    "FindCustomersByName: for a null argument EF Core generates [Name] IS NULL. The translation keeps this with an additional OR (@name IS NULL AND c.[Name] IS NULL) branch.",
    "String properties of the entity classes are declared string? because the build has nullable reference types enabled and the nullability of the columns is unknown (the source declares them without nullable annotations). The runtime type and the values are unchanged.",
    "ShopContext.cs and ShopProductConfiguration.cs have no counterpart file in Dapper. Their content (schema, table names, key, column lengths and precision) is carried by the SQL texts and the entity classes. The lengths and precision of ShopProduct columns do not influence any of the given queries.",
    "Each query class is named <MethodName>Query, because a C# member cannot have the name of its enclosing type. Query files keep the input file names (*.query.cs), the entity classes stay in Shop.cs, and PaymentRow is in its own file.",
    "No command timeout, transaction or session setting is set by the translation; the queries use the connection as given.",
    "No tool was used and no search was done; the translation relies only on this message and on general knowledge of EF Core, Dapper and SQL Server. Nothing was compiled or run, so the code is untested."
  ]
}
```
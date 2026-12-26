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

FILE: FindCardPayments.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    // Amount is decimal(18,2) in the EF Core model (convention), and EF Core sends the parameter with that
    // precision and scale, so the driver rounds the value to two decimals; the CAST reproduces this.
    private const string Sql = """
        SELECT [p].[PaymentId], [p].[Amount], [p].[CustomerId], [p].[PaidAt], [p].[CardLast4]
        FROM [{{schema}}].[Payments] AS [p]
        WHERE [p].[Discriminator] = N'CardPayment'
          AND [p].[Amount] >= CAST(@minAmount AS decimal(18, 2))
        """;

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        return connection.Query<CardPayment>(Sql, new { minAmount }).ToList();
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
    // EF Core compares with C# null semantics: a null name finds the rows whose Name is NULL.
    private const string Sql = """
        SELECT [c].[CustomerId], [c].[Email], [c].[Name]
        FROM [{{schema}}].[ShopCustomers] AS [c]
        WHERE [c].[Name] = @name
           OR (@name IS NULL AND [c].[Name] IS NULL)
        """;

    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string? name)
    {
        return connection.Query<ShopCustomer>(Sql, new { name }).ToList();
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
    // ASSUMPTION: the extension method Page(page, size) of Shop.Infrastructure is not part of the input.
    // It is taken as one-based paging: Skip((page - 1) * size).Take(size).
    private const string Sql = """
        SELECT [s].[ProductId], [s].[IsDiscontinued], [s].[ProductName], [s].[Sku], [s].[UnitPrice]
        FROM [{{schema}}].[ShopProducts] AS [s]
        ORDER BY [s].[ProductName], [s].[ProductId]
        OFFSET (@page - 1) * @size ROWS FETCH NEXT @size ROWS ONLY
        """;

    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        return connection.Query<ShopProduct>(Sql, new { page, size }).ToList();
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
    // ASSUMPTION: PricingPolicy.PremiumThreshold is not part of the input; its value is taken as 100.
    private const decimal PremiumThreshold = 100m;

    // UnitPrice is decimal(18,4) in the EF Core model; the value compared with it is typed the same way.
    private const string Sql = """
        SELECT [s].[ProductId], [s].[IsDiscontinued], [s].[ProductName], [s].[Sku], [s].[UnitPrice]
        FROM [{{schema}}].[ShopProducts] AS [s]
        WHERE [s].[IsDiscontinued] = CAST(0 AS bit)
          AND [s].[UnitPrice] >= CAST(@premiumThreshold AS decimal(18, 4))
        """;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        return connection.Query<ShopProduct>(Sql, new { premiumThreshold = PremiumThreshold }).ToList();
    }
}
```

FILE: FindPaymentsOfCustomer.query.cs | CSharpQuery
```csharp
using System;
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsOfCustomerQuery
{
    // Same statement as EF Core sends for the table-per-hierarchy root: all columns of the hierarchy,
    // no discriminator filter, ordered by PaidAt only (ties are not broken, as in the source).
    private const string Sql = """
        SELECT [p].[PaymentId], [p].[Amount], [p].[CustomerId], [p].[Discriminator], [p].[PaidAt], [p].[Iban], [p].[CardLast4]
        FROM [{{schema}}].[Payments] AS [p]
        WHERE [p].[CustomerId] = @customerId
        ORDER BY [p].[PaidAt]
        """;

    public static List<Payment> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        var rows = new List<Payment>();

        using (var reader = connection.ExecuteReader(Sql, new { customerId }))
        {
            var cardPaymentParser = reader.GetRowParser<Payment>(typeof(CardPayment));
            var bankTransferParser = reader.GetRowParser<Payment>(typeof(BankTransfer));
            var discriminatorOrdinal = reader.GetOrdinal("Discriminator");

            while (reader.Read())
            {
                var discriminator = reader.IsDBNull(discriminatorOrdinal)
                    ? null
                    : reader.GetString(discriminatorOrdinal);

                switch (discriminator)
                {
                    case "CardPayment":
                        rows.Add(cardPaymentParser(reader));
                        break;
                    case "BankTransfer":
                        rows.Add(bankTransferParser(reader));
                        break;
                    default:
                        throw new InvalidOperationException(
                            "Unable to materialize a row of 'Payments': unknown discriminator value '" + discriminator + "'.");
                }
            }
        }

        return rows;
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
    private const string Sql = """
        SELECT [c].[CustomerId]
        FROM [{{schema}}].[ShopCustomers] AS [c]
        WHERE [c].[Email] LIKE @domain ESCAPE N'\'
        """;

    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string? domain)
    {
        // EF Core 10 translates EndsWith(parameter) into LIKE with a pattern that it builds on the client.
        var pattern = ToEndsWithPattern(domain);
        return connection.Query(Sql, new { domain = pattern }).ToList();
    }

    private static string? ToEndsWithPattern(string? value)
    {
        if (value is null)
        {
            // LIKE NULL matches no row.
            return null;
        }

        if (value.Length == 0)
        {
            // Every non-null string ends with the empty string.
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
using System.Data;
using Dapper;

namespace Shop;

public static class FindDiscontinuedProductsQuery
{
    private const string Sql = """
        SELECT [s].[ProductId], [s].[IsDiscontinued], [s].[ProductName], [s].[Sku], [s].[UnitPrice]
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
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached an account context block containing the user's email address; it was ignored and its value is not reproduced here.",
    "The interface's system prompt supplied an environment description (working directory, platform, shell, OS version, current date, model name); only the model name was used, for the 'model' field of this report, and the rest was ignored."
  ],
  "assumptions": [
    "INPUT INCOMPLETE - FindProductPage: the extension method Page(page, size) from Shop.Infrastructure is not in the input. Assumed one-based paging, Skip((page - 1) * size).Take(size), written as OFFSET (@page - 1) * @size ROWS FETCH NEXT @size ROWS ONLY. If the real helper is zero-based or does anything else, this query returns a different page.",
    "INPUT INCOMPLETE - FindPremiumProducts: PricingPolicy.PremiumThreshold is not in the input. Assumed the decimal value 100, held in the private constant PremiumThreshold of FindPremiumProductsQuery. If the real value differs, this query returns different rows; the constant is the only place to correct.",
    "INPUT INCOMPLETE - model configuration: ShopContext calls ApplyConfigurationsFromAssembly, but only ShopProductConfiguration is shown. ShopCustomer has no conventional key (CustomerId is neither Id nor ShopCustomerId), so at least one configuration that is not shown must exist. Assumed that no unseen configuration changes a table name, column name, column type, discriminator, inheritance strategy or adds a query filter.",
    "Table names follow the EF Core convention (DbSet property names): ShopCustomers, ShopProducts and Payments, all in {{schema}}; columns are named after the properties.",
    "Payment, CardPayment and BankTransfer are mapped table-per-hierarchy to the single table Payments, with a string column Discriminator holding 'CardPayment' or 'BankTransfer' and nullable columns CardLast4 and Iban.",
    "FindCardPayments filters on Discriminator = N'CardPayment', as EF Core does for the derived set.",
    "FindCardPayments: Amount has no configured precision, so EF Core maps it to decimal(18,2) and sends minAmount with that precision and scale; Microsoft.Data.SqlClient then rounds the value to two decimals by default. CAST(@minAmount AS decimal(18, 2)) reproduces this. The threshold of FindPremiumProducts is cast to decimal(18, 4) for the same reason (HasPrecision(18, 4)).",
    "FindCustomerIdsByEmail: EF Core 10 translates EndsWith with a parameter into LIKE with a client-built pattern and ESCAPE backslash: '%' plus the value with %, _, [ and backslash escaped; an empty value becomes '%'; a null value matches no row. The same pattern is built in C# and passed as @domain.",
    "FindCustomerIdsByEmail returns List<dynamic> whose rows have the single member CustomerId.",
    "FindCustomersByName: a null name returns the rows whose Name is NULL, as EF Core's null semantics do; for a non-null name the predicate is a plain equality.",
    "FindPaymentsOfCustomer: Payment stays abstract as in the input, which Dapper cannot instantiate. The method returns List<Payment> whose elements are CardPayment or BankTransfer instances, as the source does, chosen per row by the Discriminator column with Dapper's ExecuteReader and GetRowParser instead of connection.Query<TRow>. A row with any other discriminator value throws, as EF Core's materializer does.",
    "FindPaymentsOfCustomer orders by PaidAt only, like the source; the order of rows with equal PaidAt is not defined in either version. The statement mirrors the column list and predicate EF Core sends so that the same plan is likely; no tie-breaker was added.",
    "ShopContext.cs and ShopProductConfiguration.cs have no counterpart file, because the answer may contain no configuration or repository class; their content (schema, table names, key, column types) is folded into the SQL texts and entity classes.",
    "String properties and string parameters are declared string? because the caller compiles with nullable reference types enabled and the columns may contain NULL; the runtime types are unchanged.",
    "Query files keep the input file names (*.query.cs); each static class is named <MethodName>Query because a class cannot share its name with its method.",
    "No command timeout, transaction or setting is configured in the translation; Dapper defaults are used.",
    "No tool was used and nothing was searched, opened, run, read or written."
  ]
}
```
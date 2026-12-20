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

public class PaymentRow : Payment
{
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
using System.Data;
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

        var parameters = new DynamicParameters();
        parameters.Add("minAmount", minAmount, DbType.Decimal, ParameterDirection.Input, null, (byte)18, (byte)2);

        return connection.Query<CardPayment>(sql, parameters).AsList();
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
    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string? name)
    {
        const string sql = """
            SELECT [c].[CustomerId], [c].[Name], [c].[Email]
            FROM [{{schema}}].[ShopCustomers] AS [c]
            WHERE [c].[Name] = @name OR ([c].[Name] IS NULL AND @name IS NULL)
            """;

        var parameters = new DynamicParameters();
        parameters.Add("name", name, DbType.String, ParameterDirection.Input, 4000);

        return connection.Query<ShopCustomer>(sql, parameters).AsList();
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
        const string sql = """
            SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS [p]
            ORDER BY [p].[ProductName], [p].[ProductId]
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
    private const decimal PremiumThreshold = 100m;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql = """
            SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS [p]
            WHERE [p].[IsDiscontinued] = CAST(0 AS bit) AND [p].[UnitPrice] >= @premiumThreshold
            """;

        var parameters = new DynamicParameters();
        parameters.Add("premiumThreshold", PremiumThreshold, DbType.Decimal, ParameterDirection.Input, null, (byte)18, (byte)4);

        return connection.Query<ShopProduct>(sql, parameters).AsList();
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
        const string sql = """
            SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt]
            FROM [{{schema}}].[Payments] AS [p]
            WHERE [p].[CustomerId] = @customerId
              AND [p].[Discriminator] IN (N'BankTransfer', N'CardPayment')
            ORDER BY [p].[PaidAt]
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
    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string? domain)
    {
        const string sql = """
            SELECT [c].[CustomerId]
            FROM [{{schema}}].[ShopCustomers] AS [c]
            WHERE [c].[Email] LIKE @pattern ESCAPE N'\'
            """;

        string? pattern = domain is null ? null : "%" + EscapeLike(domain);

        var parameters = new DynamicParameters();
        parameters.Add("pattern", pattern, DbType.String, ParameterDirection.Input, 4000);

        return connection.Query(sql, parameters).AsList();
    }

    private static string EscapeLike(string value)
    {
        var builder = new StringBuilder(value.Length * 2);
        foreach (char ch in value)
        {
            if (ch == '\\' || ch == '%' || ch == '_' || ch == '[')
            {
                builder.Append('\\');
            }
            builder.Append(ch);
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
    public static List<ShopProduct> FindDiscontinuedProducts(IDbConnection connection)
    {
        const string sql = """
            SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS [p]
            WHERE [p].[IsDiscontinued] = CAST(1 AS bit)
            """;

        return connection.Query<ShopProduct>(sql).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's account email address as automatic context; it was ignored, not used in the translation and is not reproduced here.",
    "The interface supplied environment information (working directory, platform/OS, shell, current date, model identity, tool availability notes); it was ignored except for naming the model in this report."
  ],
  "assumptions": [
    "The Payment hierarchy is mapped by EF Core convention as table-per-hierarchy on table Payments, with discriminator column Discriminator and values equal to the CLR type names ('CardPayment', 'BankTransfer'); the abstract Payment has no discriminator value.",
    "FindCardPayments filters on Discriminator = N'CardPayment'. FindPaymentsOfCustomer filters on Discriminator IN (N'BankTransfer', N'CardPayment'): EF would fail to materialize rows with any other value, so this filter does not change the result for valid data.",
    "FindPaymentsOfCustomer returns the concrete row class PaymentRow, which derives from the abstract Payment and carries exactly its members (PaymentId, CustomerId, Amount, PaidAt). The order is ORDER BY PaidAt only, as EF generates; ties on PaidAt are not ordered further, matching the EF query.",
    "The Amount property is unconfigured, so EF maps it as decimal(18,2) and sends minAmount as a decimal(18,2) parameter; the translation sends it with precision 18 and scale 2 to round the same way.",
    "Shop.Infrastructure.Page(page, size) is not given; it is assumed to be 1-based, i.e. Skip((page - 1) * size).Take(size), translated as OFFSET/FETCH.",
    "PricingPolicy.PremiumThreshold is not given; it is assumed to be 100m and is kept as a private constant in the query class. It is sent as a decimal(18,4) parameter, matching the UnitPrice mapping. If the real value differs, only that constant needs to change.",
    "EF's null semantics for c.Name == name are reproduced as '[Name] = @name OR ([Name] IS NULL AND @name IS NULL)', so a null name returns the customers whose Name is NULL.",
    "Email.EndsWith(domain) follows EF Core's SQL Server translation for a parameter: LIKE '%' + escaped value with ESCAPE N'\\', escaping \\, %, _ and [ on the client. A null domain yields LIKE NULL (no rows); an empty domain matches all rows.",
    "FindCustomerIdsByEmail returns List<dynamic> with a single column CustomerId, as the task specifies for this projection.",
    "String properties whose columns are nullable (Name, CardLast4, Iban) are declared string? because nullable reference types are enabled; non-nullable string columns are initialized to string.Empty. The CLR types are unchanged.",
    "The unmapped column ShopCustomers.DisplayName is not read, as in the EF model.",
    "Each query class is named <MethodName>Query, because the task does not specify the class name."
  ]
}
```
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

FILE: FindCardPayments.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        const string sql = @"SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt], [p].[CardLast4]
FROM [{{schema}}].[Payments] AS [p]
WHERE [p].[Discriminator] = N'CardPayment' AND [p].[Amount] >= @minAmount";

        var parameters = new DynamicParameters();
        parameters.Add("minAmount", minAmount, dbType: DbType.Decimal, direction: ParameterDirection.Input, precision: 18, scale: 2);

        return connection.Query<CardPayment>(sql, parameters).ToList();
    }
}
```

FILE: FindCustomersByName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersByNameQuery
{
    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string? name)
    {
        const string sql = @"SELECT [s].[CustomerId], [s].[Name], [s].[Email]
FROM [{{schema}}].[ShopCustomers] AS [s]
WHERE [s].[Name] = @name OR ([s].[Name] IS NULL AND @name IS NULL)";

        return connection.Query<ShopCustomer>(sql, new { name }).ToList();
    }
}
```

FILE: FindProductPage.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductPageQuery
{
    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        const string sql = @"SELECT [s].[ProductId], [s].[ProductName], [s].[Sku], [s].[UnitPrice], [s].[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS [s]
ORDER BY [s].[ProductName], [s].[ProductId]
OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY";

        int offset = (page - 1) * size;

        return connection.Query<ShopProduct>(sql, new { offset, size }).ToList();
    }
}
```

FILE: FindPremiumProducts.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPremiumProductsQuery
{
    private const decimal PremiumThreshold = 100m;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql = @"SELECT [s].[ProductId], [s].[ProductName], [s].[Sku], [s].[UnitPrice], [s].[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS [s]
WHERE [s].[IsDiscontinued] = CAST(0 AS bit) AND [s].[UnitPrice] >= @premiumThreshold";

        var parameters = new DynamicParameters();
        parameters.Add("premiumThreshold", PremiumThreshold, dbType: DbType.Decimal, direction: ParameterDirection.Input, precision: 18, scale: 4);

        return connection.Query<ShopProduct>(sql, parameters).ToList();
    }
}
```

FILE: FindPaymentsOfCustomer.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsOfCustomerQuery
{
    public static List<Payment> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = @"SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt], [p].[Discriminator], [p].[CardLast4], [p].[Iban]
FROM [{{schema}}].[Payments] AS [p]
WHERE [p].[CustomerId] = @customerId
ORDER BY [p].[PaidAt], [p].[PaymentId]";

        var result = new List<Payment>();

        using IDataReader reader = connection.ExecuteReader(sql, new { customerId });
        int discriminatorOrdinal = reader.GetOrdinal("Discriminator");
        Func<IDataReader, Payment> cardParser = reader.GetRowParser<Payment>(typeof(CardPayment));
        Func<IDataReader, Payment> bankParser = reader.GetRowParser<Payment>(typeof(BankTransfer));

        while (reader.Read())
        {
            string discriminator = reader.GetString(discriminatorOrdinal);
            Payment row = discriminator switch
            {
                "CardPayment" => cardParser(reader),
                "BankTransfer" => bankParser(reader),
                _ => throw new InvalidOperationException(
                    "Unable to materialize entity instance of type 'Payment'. No discriminators matched the discriminator value '" + discriminator + "'.")
            };
            result.Add(row);
        }

        return result;
    }
}
```

FILE: FindCustomerIdsByEmail.cs | CSharpQuery
```csharp
using System.Data;
using System.Text;
using Dapper;

namespace Shop;

public static class FindCustomerIdsByEmailQuery
{
    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string? domain)
    {
        const string sql = @"SELECT [s].[CustomerId]
FROM [{{schema}}].[ShopCustomers] AS [s]
WHERE [s].[Email] LIKE @domainPattern ESCAPE N'\'";

        string? domainPattern = null;
        if (domain is not null)
        {
            var builder = new StringBuilder("%", domain.Length * 2 + 1);
            foreach (char c in domain)
            {
                if (c is '%' or '_' or '[' or '\\')
                {
                    builder.Append('\\');
                }
                builder.Append(c);
            }
            domainPattern = builder.ToString();
        }

        return connection.Query(sql, new { domainPattern }).ToList();
    }
}
```

FILE: FindDiscontinuedProducts.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindDiscontinuedProductsQuery
{
    public static List<ShopProduct> FindDiscontinuedProducts(IDbConnection connection)
    {
        const string sql = @"SELECT [s].[ProductId], [s].[ProductName], [s].[Sku], [s].[UnitPrice], [s].[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS [s]
WHERE [s].[IsDiscontinued] = CAST(1 AS bit)";

        return connection.Query<ShopProduct>(sql).ToList();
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
    "The interface attached a 'userEmail' context entry (the user's email address) and an environment description (working directory, platform, shell, date). Both were ignored for the translation, and the address is not repeated here."
  ],
  "assumptions": [
    "PricingPolicy.PremiumThreshold is not defined in the input. I assumed its value is 100m and made it a private const inside FindPremiumProductsQuery so the file compiles. Replace it with the real value if it differs. It is sent as a decimal(18,4) parameter, matching the UnitPrice mapping.",
    "The extension Page(page, size) from Shop.Infrastructure is not given. I assumed 1-based pages, i.e. Skip((page - 1) * size).Take(size), translated to OFFSET (page - 1) * size ROWS FETCH NEXT size ROWS ONLY.",
    "TPH discriminator values are the EF defaults 'CardPayment' and 'BankTransfer' (the entity type short names). Querying the root Payments set applies no discriminator filter, as with EF's default complete discriminator. An unknown discriminator value throws, as EF materialization does.",
    "Payment stays abstract. FindPaymentsOfCustomer returns List<Payment> whose rows are CardPayment or BankTransfer instances, built with Dapper's GetRowParser by discriminator, just as EF returns derived instances.",
    "FindPaymentsOfCustomer orders by PaidAt as the source does, plus PaymentId as a tie-breaker so ordered comparison is deterministic when PaidAt values are equal (EF itself orders only by PaidAt).",
    "ShopCustomer.Name is treated as optional (the column is NULL and the input entity uses no nullable annotations). c.Name == name is translated with C# null semantics: a null name matches rows whose Name is NULL, like EF's null-parameter handling.",
    "Email.EndsWith(domain) is translated the way EF Core 8+ does for a parameter: LIKE with the parameter rewritten on the client as '%' + value, escaping %, _, [ and \\ with ESCAPE N'\\'. A null domain yields no rows.",
    "Payment.Amount has no configured precision, so EF maps it as decimal(18,2). The minAmount parameter is therefore sent with precision 18 and scale 2, as EF sends it.",
    "The DisplayName column of ShopCustomers is not mapped by the input model and is not read. The Discriminator column is read only to pick the derived type.",
    "Query classes are named <MethodName>Query because a C# member cannot have the same name as its enclosing type. The methods keep the source names and parameter names.",
    "All entity classes are kept in the single file Shop.cs in namespace Shop. Nullable reference annotations (string?) are used for nullable columns, and non-nullable string properties are initialized to string.Empty to avoid nullable warnings."
  ]
}
```
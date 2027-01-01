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
using System.Data;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    private const string Sql = @"
SELECT [PaymentId], [CustomerId], [Amount], [PaidAt], [CardLast4]
FROM [{{schema}}].[Payments]
WHERE [Discriminator] = N'CardPayment'
  AND [Amount] >= @minAmount;";

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        var parameters = new DynamicParameters();
        parameters.Add("minAmount", minAmount, DbType.Decimal, ParameterDirection.Input, null, 18, 2);
        return connection.Query<CardPayment>(Sql, parameters).ToList();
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
    private const string Sql = @"
SELECT [CustomerId], [Name], [Email]
FROM [{{schema}}].[ShopCustomers]
WHERE ([Name] = @name OR ([Name] IS NULL AND @name IS NULL));";

    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string name)
    {
        var parameters = new DynamicParameters();
        parameters.Add("name", name, DbType.String, ParameterDirection.Input, 100);
        return connection.Query<ShopCustomer>(Sql, parameters).ToList();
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
    private const string Sql = @"
SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
FROM [{{schema}}].[ShopProducts]
ORDER BY [ProductName], [ProductId]
OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY;";

    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        return connection.Query<ShopProduct>(Sql, new { skip = page * size, take = size }).ToList();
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
    // Placeholder: the value of PricingPolicy.PremiumThreshold is not in the input and must be set to the source value.
    private static class PricingPolicy
    {
        public const decimal PremiumThreshold = 100m;
    }

    private const string Sql = @"
SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
FROM [{{schema}}].[ShopProducts]
WHERE [IsDiscontinued] = 0
  AND [UnitPrice] >= @threshold;";

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        var parameters = new DynamicParameters();
        parameters.Add("threshold", PricingPolicy.PremiumThreshold, DbType.Decimal, ParameterDirection.Input, null, 18, 4);
        return connection.Query<ShopProduct>(Sql, parameters).ToList();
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
    private const string Sql = @"
SELECT [PaymentId], [CustomerId], [Amount], [PaidAt]
FROM [{{schema}}].[Payments]
WHERE [CustomerId] = @customerId
ORDER BY [PaidAt], [PaymentId];";

    public static List<PaymentRow> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        return connection.Query<PaymentRow>(Sql, new { customerId }).ToList();
    }
}
```

FILE: FindCustomerIdsByEmail.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerIdsByEmailQuery
{
    private const string Sql = @"
SELECT [CustomerId]
FROM [{{schema}}].[ShopCustomers]
WHERE [Email] LIKE N'%' + REPLACE(REPLACE(REPLACE(REPLACE(@domain, N'\', N'\\'), N'%', N'\%'), N'_', N'\_'), N'[', N'\[') ESCAPE N'\';";

    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string domain)
    {
        return connection.Query(Sql, new { domain }).ToList();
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
    private const string Sql = @"
SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
FROM [{{schema}}].[ShopProducts]
WHERE [IsDiscontinued] = 1;";

    public static List<ShopProduct> FindDiscontinuedProducts(IDbConnection connection)
    {
        return connection.Query<ShopProduct>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact version is not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs and ShopProductConfiguration.cs are EF Core-only (DbContext, model configuration) and have no Dapper counterpart in the requested deliverable; they are not translated. Their information (table, key, lengths, non-unicode Sku, precision 18,4) is reflected in the SQL, the parameter types and the entity types.",
    "The Payment hierarchy is mapped as EF Core TPH with the default discriminator values 'CardPayment' and 'BankTransfer' (the input configures no discriminator). FindCardPayments filters on Discriminator = N'CardPayment'.",
    "Dapper cannot instantiate the abstract Payment or pick a subtype by discriminator, so FindPaymentsOfCustomer returns PaymentRow, which carries the four members of Payment (PaymentId, CustomerId, Amount, PaidAt). CardLast4 and Iban are not returned by that query.",
    "FindPaymentsOfCustomer orders by PaidAt and, as a tie-breaker, PaymentId, because the source has no tie-breaker; this only matters if two payments of a customer share a PaidAt.",
    "The Page(page, size) helper from Shop.Infrastructure is not in the input. It is assumed to be 0-based and to mean Skip(page * size).Take(size), translated to OFFSET @skip ROWS FETCH NEXT @take ROWS. The 1-based reading used earlier did not match the source, so the 0-based reading is adopted; the using directive for Shop.Infrastructure is dropped. If the real helper differs, FindProductPage must change.",
    "FindProductPage requires size to be positive, because FETCH NEXT 0 ROWS and negative values are errors in SQL Server.",
    "PricingPolicy.PremiumThreshold is not in the input, so its value is unknown. It is declared as a private nested placeholder constant with the value 100m in FindPremiumProducts. The placeholder must be replaced with the source value for the rows to match; this is not resolved by the translation.",
    "Parameters are typed as EF Core types them from the mapped columns, so that the comparisons happen at the same precision: minAmount as DECIMAL(18,2) (Amount), the threshold as DECIMAL(18,4) (UnitPrice), and name as NVARCHAR(100) (Name). Without this, the decimal parameters would keep their own scale and compare at a different precision than the source.",
    "FindCustomersByName reproduces EF Core's null semantics for C# == : a null name matches rows whose Name is NULL, and a non-null name matches by equality.",
    "FindCustomerIdsByEmail reproduces EF Core's EndsWith translation: LIKE with a leading %, the domain's wildcard characters (\\, %, _, [) escaped, and ESCAPE N'\\'. A null domain yields no rows in SQL, where EF would fail on the C# call.",
    "FindCustomerIdsByEmail returns List<dynamic> with one column CustomerId, as the task specifies, instead of List<int>.",
    "Equality and LIKE comparisons on text rely on the database collation SQL_Latin1_General_CP1_CI_AS, as EF Core's translations do.",
    "FindCardPayments, FindPremiumProducts and FindDiscontinuedProducts have no ORDER BY, as in the source.",
    "The entity ShopCustomer keeps the members of the input entity (CustomerId, Name, Email) and omits DisplayName, which the input entity does not have. Nullable columns (Name, CardLast4, Iban) are typed as nullable reference types; NOT NULL string columns are initialised to string.Empty.",
    "Each query class is named <MethodName>Query, because a class cannot share its name with a method it contains. Entity files carry using System; for DateTime. Query files rely only on the implicit usings, plus System.Data and Dapper.",
    "The translation was not compiled or run; no tool was used."
  ]
}
```
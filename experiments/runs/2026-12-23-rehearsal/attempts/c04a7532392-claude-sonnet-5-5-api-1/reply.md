FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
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
    public string CardLast4 { get; set; } = null!;
}

public class BankTransfer : Payment
{
    public string Iban { get; set; } = null!;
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

public class PaymentRow
{
    public int PaymentId { get; set; }
    public int CustomerId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaidAt { get; set; }
    public string? CardLast4 { get; set; }
    public string? Iban { get; set; }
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
        const string sql = @"
SELECT p.[PaymentId], p.[CustomerId], p.[Amount], p.[PaidAt], p.[CardLast4]
FROM [{{schema}}].[Payments] AS p
WHERE p.[Discriminator] = N'CardPayment' AND p.[Amount] >= @minAmount";

        var parameters = new DynamicParameters();
        parameters.Add("minAmount", minAmount, DbType.Decimal, ParameterDirection.Input, null, 18, 2);

        return connection.Query<CardPayment>(sql, parameters).ToList();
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
        const string sql = @"
SELECT c.[CustomerId], c.[Name], c.[Email]
FROM [{{schema}}].[ShopCustomers] AS c
WHERE c.[Name] = @name OR (c.[Name] IS NULL AND @name IS NULL)";

        return connection.Query<ShopCustomer>(sql, new { name }).ToList();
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
        const string sql = @"
SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS p
ORDER BY p.[ProductName], p.[ProductId]
OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY";

        int offset = (page - 1) * size;

        return connection.Query<ShopProduct>(sql, new { offset, size }).ToList();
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
    // The value of PricingPolicy.PremiumThreshold is not part of the input; this value is an assumption.
    private const decimal PremiumThreshold = 100m;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql = @"
SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.[IsDiscontinued] = 0 AND p.[UnitPrice] >= @threshold";

        var parameters = new DynamicParameters();
        parameters.Add("threshold", PremiumThreshold, DbType.Decimal, ParameterDirection.Input, null, 18, 4);

        return connection.Query<ShopProduct>(sql, parameters).ToList();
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
        const string sql = @"
SELECT p.[PaymentId], p.[CustomerId], p.[Amount], p.[PaidAt], p.[CardLast4], p.[Iban]
FROM [{{schema}}].[Payments] AS p
WHERE p.[CustomerId] = @customerId
ORDER BY p.[PaidAt], p.[PaymentId]";

        return connection.Query<PaymentRow>(sql, new { customerId }).ToList();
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
    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string domain)
    {
        const string sql = @"
SELECT c.[CustomerId]
FROM [{{schema}}].[ShopCustomers] AS c
WHERE @domain = N'' OR (c.[Email] IS NOT NULL AND @domain IS NOT NULL AND RIGHT(c.[Email], LEN(@domain)) = @domain)";

        return connection.Query(sql, new { domain }).ToList();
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
        const string sql = @"
SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.[IsDiscontinued] = 1";

        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic), model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names follow the EF Core conventions, with the schema {{schema}} from HasDefaultSchema: ShopCustomers, ShopProducts and Payments. The names come from the DbSet property names, and the table names in the input's configuration are not overridden.",
    "Payment, CardPayment and BankTransfer use the default table-per-hierarchy mapping. All three are stored in the one table Payments, with a string column Discriminator holding 'CardPayment' or 'BankTransfer', and nullable columns CardLast4 and Iban. FindCardPayments filters on Discriminator = 'CardPayment'.",
    "Payment is abstract, so Dapper cannot materialize it. FindPaymentsOfCustomer returns a new concrete row class PaymentRow (file PaymentRow.cs). It carries PaymentId, CustomerId, Amount, PaidAt and, for the derived types, CardLast4 and Iban. It has no Discriminator member.",
    "Query classes are named <Method>Query (e.g. FindCardPaymentsQuery) because C# forbids a method with the same name as its enclosing class. The method names are unchanged.",
    "Amount uses the EF default decimal(18,2), so the minAmount parameter is sent as decimal(18,2), as EF would send it. UnitPrice is decimal(18,4), per the configuration.",
    "The source of the Page(page, size) extension in Shop.Infrastructure was not given. I assumed 1-based pages: Skip((page - 1) * size).Take(size), which becomes OFFSET/FETCH.",
    "The value of PricingPolicy.PremiumThreshold was not given, so I assumed 100m as a private constant in FindPremiumProductsQuery. This is a guess and must be replaced with the real value if it differs.",
    "FindPaymentsOfCustomer adds PaymentId as a second sort key after PaidAt, to make the order deterministic. The source has only PaidAt.",
    "FindCustomerIdsByEmail reproduces EF's SQL translation of EndsWith with a parameter: @domain = N'' OR (Email IS NOT NULL AND @domain IS NOT NULL AND RIGHT(Email, LEN(@domain)) = @domain). It returns List<dynamic> with one column CustomerId.",
    "FindCustomersByName uses EF's null-compatible equality (Name = @name OR both are NULL). The comparison is case-insensitive through the database collation, as in EF.",
    "Entity string properties are initialized with null! to satisfy nullable reference types. The column nullability of the existing tables is assumed to match the EF conventions."
  ]
}
```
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
using Dapper;
using System.Data;

namespace Shop;

public static class FindCardPaymentsQuery
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        const string sql = """
            SELECT [PaymentId], [CustomerId], [Amount], [PaidAt], [CardLast4]
            FROM [{{schema}}].[Payments]
            WHERE [Discriminator] = N'CardPayment' AND [Amount] >= @minAmount
            """;
        return connection.Query<CardPayment>(sql, new { minAmount }).ToList();
    }
}
```

FILE: FindCustomersByName.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomersByNameQuery
{
    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string name)
    {
        const string sql = """
            SELECT [CustomerId], [Name], [Email]
            FROM [{{schema}}].[ShopCustomers]
            WHERE [Name] = @name OR ([Name] IS NULL AND @name IS NULL)
            """;
        return connection.Query<ShopCustomer>(sql, new { name }).ToList();
    }
}
```

FILE: FindProductPage.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindProductPageQuery
{
    // The Page extension of Shop.Infrastructure is not in the input; it is taken as 1-based paging.
    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        const string sql = """
            SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            ORDER BY [ProductName], [ProductId]
            OFFSET (@page - 1) * @size ROWS FETCH NEXT @size ROWS ONLY
            """;
        return connection.Query<ShopProduct>(sql, new { page, size }).ToList();
    }
}
```

FILE: FindPremiumProducts.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindPremiumProductsQuery
{
    // PricingPolicy.PremiumThreshold is not in the input. 0m is a placeholder and must be replaced
    // with the real value of the threshold.
    private const decimal PremiumThreshold = 0m;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql = """
            SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            WHERE [IsDiscontinued] = 0 AND [UnitPrice] >= @PremiumThreshold
            """;
        return connection.Query<ShopProduct>(sql, new { PremiumThreshold }).ToList();
    }
}
```

FILE: FindPaymentsOfCustomer.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindPaymentsOfCustomerQuery
{
    public static List<PaymentRow> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = """
            SELECT [PaymentId], [CustomerId], [Amount], [PaidAt]
            FROM [{{schema}}].[Payments]
            WHERE [CustomerId] = @customerId
              AND [Discriminator] IN (N'BankTransfer', N'CardPayment')
            ORDER BY [PaidAt], [PaymentId]
            """;
        return connection.Query<PaymentRow>(sql, new { customerId }).ToList();
    }
}
```

FILE: FindCustomerIdsByEmail.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomerIdsByEmailQuery
{
    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string domain)
    {
        const string sql = """
            SELECT [CustomerId]
            FROM [{{schema}}].[ShopCustomers]
            WHERE [Email] LIKE N'%' + REPLACE(REPLACE(REPLACE(REPLACE(@domain, N'\', N'\\'), N'%', N'\%'), N'_', N'\_'), N'[', N'\[') ESCAPE N'\'
            """;
        return connection.Query(sql, new { domain }).ToList();
    }
}
```

FILE: FindDiscontinuedProducts.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindDiscontinuedProductsQuery
{
    public static List<ShopProduct> FindDiscontinuedProducts(IDbConnection connection)
    {
        const string sql = """
            SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            WHERE [IsDiscontinued] = 1
            """;
        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model; exact version not verifiable from within this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindProductPage: the Page extension of Shop.Infrastructure is not in the input. It is taken as 1-based paging: skip (page - 1) * size rows, take size rows, after the input's ordering by ProductName then ProductId. Page values below 1 are not handled.",
    "FindPremiumProducts: PricingPolicy.PremiumThreshold is not in the input. The value 0m is a placeholder held in a private constant of the query class and must be replaced with the real threshold before the rows can be compared. The method keeps the parameterless signature of its source.",
    "FindPaymentsOfCustomer: Payment is abstract, so Dapper cannot create it. The query returns PaymentRow, a concrete class that carries the members of Payment (PaymentId, CustomerId, Amount, PaidAt). Payment itself is kept in Shop.cs unchanged.",
    "Payment is a table-per-hierarchy mapping on [Payments] with discriminator [Discriminator]. Discriminator values are taken as the class names CardPayment and BankTransfer, which is EF Core's default. Because Payment is abstract, the base query is filtered to those two values, as EF Core does; rows with other discriminator values are excluded.",
    "FindPaymentsOfCustomer: ORDER BY PaidAt is kept and PaymentId is added as a tie-breaker, since EF Core gives no defined order for equal PaidAt values. The rows are compared in order.",
    "FindCardPayments, FindDiscontinuedProducts and FindPremiumProducts have no ORDER BY, as in the input.",
    "FindCustomersByName: EF Core compares a nullable column with a possibly null parameter with null-aware logic. The translation uses ([Name] = @name OR ([Name] IS NULL AND @name IS NULL)) to match that.",
    "FindCustomerIdsByEmail: EndsWith is translated as a LIKE pattern with the wildcard characters %, _ and [ escaped by a backslash and ESCAPE N'\\'. The result is one row per customer with the column CustomerId, returned as List<dynamic>. The exact SQL EF Core generates for a parameterized EndsWith may differ in edge cases such as trailing spaces, but the matching rows for ordinary data are the same.",
    "String parameters are sent as NVARCHAR by Dapper. The only columns compared with a string parameter (Name, Email) are NVARCHAR, so no DbString is needed. Sku and Iban are VARCHAR and are not compared with parameters.",
    "The decimal parameters (minAmount, PremiumThreshold) are compared with DECIMAL columns, and the comparisons are exact, so no rounding is introduced.",
    "Nullability follows the columns: Name, CardLast4 and Iban are NULL-able and are typed string?. NOT NULL string columns are typed string with an empty-string initializer, which avoids nullable warnings.",
    "Only the columns that the entity or row class carries are selected. DisplayName, Discriminator and the columns of the other subclass are not selected.",
    "ShopContext.cs and ShopProductConfiguration.cs have no translated output file, because the task forbids repository and configuration classes. Their mapping is carried by the SQL text, which uses [{{schema}}] for every table (the schema replacing HasDefaultSchema), and by the entity types, which carry the key, the lengths and the precisions only as far as the queries need them.",
    "The query classes are named after their methods with a Query suffix (for example FindCardPaymentsQuery). The method names and parameter names are kept as in the input.",
    "The queries run with the connection given to them and no transaction is started by the translation. The command timeout and the session settings are those supplied by the caller."
  ]
}
```
FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomer", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }
}
```

FILE: Payment.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Payment", Schema = "{{schema}}")]
public abstract class Payment
{
    public int PaymentId { get; set; }
    public int CustomerId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaidAt { get; set; }
}
```

FILE: CardPayment.cs | CSharpEntity
```csharp
namespace Shop;

public class CardPayment : Payment
{
    public string? CardLast4 { get; set; }
}
```

FILE: BankTransfer.cs | CSharpEntity
```csharp
namespace Shop;

public class BankTransfer : Payment
{
    public string? Iban { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProduct", Schema = "{{schema}}")]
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
    private const string Sql = """
        SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt], [p].[CardLast4]
        FROM [{{schema}}].[Payment] AS [p]
        WHERE [p].[Discriminator] = N'CardPayment' AND [p].[Amount] >= @minAmount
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
    private const string Sql = """
        SELECT [c].[CustomerId], [c].[Name], [c].[Email]
        FROM [{{schema}}].[ShopCustomer] AS [c]
        WHERE [c].[Name] = @name
        """;

    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string name)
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
    // Assumption: Page(page, size) of Shop.Infrastructure is translated as a 1-based page:
    // skip (page - 1) * size rows, take size rows.
    private const string Sql = """
        SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
        FROM [{{schema}}].[ShopProduct] AS [p]
        ORDER BY [p].[ProductName], [p].[ProductId]
        OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY
        """;

    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        return connection.Query<ShopProduct>(Sql, new { offset = (page - 1) * size, size }).ToList();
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
    // Placeholder: the value of PricingPolicy.PremiumThreshold is not part of the input.
    // Replace 100m with the value of the source constant before use.
    private const decimal PremiumThreshold = 100m;

    private const string Sql = """
        SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
        FROM [{{schema}}].[ShopProduct] AS [p]
        WHERE [p].[IsDiscontinued] = 0 AND [p].[UnitPrice] >= @premiumThreshold
        """;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        return connection.Query<ShopProduct>(Sql, new { premiumThreshold = PremiumThreshold }).ToList();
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
    private const string Sql = """
        SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt]
        FROM [{{schema}}].[Payment] AS [p]
        WHERE [p].[CustomerId] = @customerId
        ORDER BY [p].[PaidAt]
        """;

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
    private const string Sql = """
        SELECT [c].[CustomerId]
        FROM [{{schema}}].[ShopCustomer] AS [c]
        WHERE [c].[Email] LIKE N'%' + REPLACE(REPLACE(REPLACE(REPLACE(@domain, N'\', N'\\'), N'%', N'\%'), N'_', N'\_'), N'[', N'\[') ESCAPE N'\'
        """;

    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string domain)
    {
        return connection.Query<dynamic>(Sql, new { domain }).ToList();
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
        SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
        FROM [{{schema}}].[ShopProduct] AS [p]
        WHERE [p].[IsDiscontinued] = 1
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
  "model": "Claude (Anthropic); exact model version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names follow EF Core conventions: ShopCustomer and ShopProduct are the entity type names; the TPH hierarchy of Payment is one table named Payment, since Payment is the root of the hierarchy.",
    "Columns are named after the properties (no column renames exist in the input). The TPH discriminator column is named Discriminator (EF default), holding 'CardPayment' and 'BankTransfer'. Payment is abstract, so only these two values occur.",
    "CardLast4 and Iban are nullable columns in the shared Payment table, and string columns are nullable in the database, so the entity string properties are typed string? to match NULLs.",
    "The Table attributes on the entity classes are documentation only; Dapper does not read them. System.ComponentModel.DataAnnotations.Schema is part of the .NET shared framework, not a package.",
    "Shop.Infrastructure.Page is not in the input, so its behaviour is unknown. It is translated as a 1-based page: OFFSET (page - 1) * size ROWS FETCH NEXT size ROWS ONLY. If Page is 0-based, the offset expression in FindProductPageQuery must become page * size. The using Shop.Infrastructure directive is dropped because Page is replaced by SQL.",
    "FindProductPage with size <= 0 or page < 1 is not handled specially: SQL Server rejects a zero FETCH count and a negative OFFSET, so such calls throw.",
    "PricingPolicy.PremiumThreshold is not in the input. The translation uses a private constant PremiumThreshold = 100m as a placeholder, which must be replaced by the source value. Until then FindPremiumProducts may return different rows from the source.",
    "FindPaymentsOfCustomer keeps the Payment hierarchy: it selects all payments of the customer from the Payment table without a discriminator filter, and maps to PaymentRow, which carries the four members of Payment. Rows with equal PaidAt have no defined order, as in the source.",
    "FindCardPayments filters on Discriminator = 'CardPayment' and selects PaymentId, CustomerId, Amount, PaidAt and CardLast4 into CardPayment.",
    "FindCustomerIdsByEmail translates EndsWith(domain) to LIKE with the pattern escaped (backslash, percent, underscore and left bracket) and ESCAPE '\\', so that the domain is matched literally as a suffix. It returns List<dynamic> with the column CustomerId, as the projection rule requires.",
    "Payment and the entity classes keep the input's inheritance and abstract Payment. Dapper maps inherited settable properties to CardPayment and BankTransfer.",
    "ShopContext.cs and ShopProductConfiguration.cs produce no files. Their effects are represented in the SQL (schema, table and column names, discriminator) and in the Table attributes. Key, generation, max length, non-unicode and precision settings affect only writes or schema, not these reads.",
    "The using System; directive in Payment.cs and PaymentRow.cs repeats the implicit global using; this is harmless. The query files use only the System.Data and Dapper usings, relying on the implicit System.Linq for ToList().",
    "Dapper matches SQL parameter names to anonymous-object members case-insensitively. Parameter-free queries call Query without a parameter object.",
    "Queries run with the connection's default command timeout and transaction, with no added transaction handling."
  ]
}
```
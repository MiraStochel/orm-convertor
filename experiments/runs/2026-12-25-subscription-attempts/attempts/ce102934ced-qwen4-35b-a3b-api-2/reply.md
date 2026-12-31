FILE: Shop.cs | CSharpEntity

```csharp
using System;

namespace Shop;

// Mapped table: {{schema}}.[ShopCustomers]
// (Key: CustomerId. [DisplayName] exists in the table but is not a member of the entity.)
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string? Name { get; set; }
    public string Email { get; set; } = null!;
}

// Mapped table: {{schema}}.[Payments], table-per-hierarchy on the column [Discriminator].
public abstract class Payment
{
    public int PaymentId { get; set; }
    public int CustomerId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaidAt { get; set; }
}

// Discriminator value: 'CardPayment'
public class CardPayment : Payment
{
    public string? CardLast4 { get; set; }
}

// Discriminator value: 'BankTransfer'
public class BankTransfer : Payment
{
    public string? Iban { get; set; }
}

// Mapped table: {{schema}}.[ShopProducts]
// (Key: ProductId, ValueGeneratedNever; ProductName nvarchar(100); Sku varchar(32); UnitPrice decimal(18,4).)
public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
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

public static class FindCardPayments
{
    // EF source: ctx.CardPayments.Where(p => p.Amount >= minAmount)
    // CardPayment is the derived type of the hierarchy on {{schema}}.[Payments],
    // so the discriminator column is filtered with the EF default value 'CardPayment'.
    private const string Sql = """
        SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt], [p].[CardLast4]
        FROM {{schema}}.[Payments] AS [p]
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
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomersByName
{
    // EF source: ctx.ShopCustomers.Where(c => c.Name == name)
    private const string Sql = """
        SELECT [c].[CustomerId], [c].[Name], [c].[Email]
        FROM {{schema}}.[ShopCustomers] AS [c]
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
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindProductPage
{
    // EF source: ctx.ShopProducts.OrderBy(p => p.ProductName).ThenBy(p => p.ProductId).Page(page, size)
    // Page(page, size) is read as the 0-based page/size pair: SKIP page * size, TAKE size.
    private const string Sql = """
        SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
        FROM {{schema}}.[ShopProducts] AS [p]
        ORDER BY [p].[ProductName], [p].[ProductId]
        OFFSET @skip ROWS FETCH NEXT @size ROWS ONLY
        """;

    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        var skip = page * size;
        return connection.Query<ShopProduct>(Sql, new { skip, size }).ToList();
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

public static class FindPremiumProducts
{
    // EF source: ctx.ShopProducts.Where(p => !p.IsDiscontinued && p.UnitPrice >= PricingPolicy.PremiumThreshold)
    // PricingPolicy.PremiumThreshold lives in Shop.Infrastructure, which is not part of the input,
    // so its value is reproduced here as a constant.
    public const decimal PremiumThreshold = 100.00m;

    private const string Sql = """
        SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
        FROM {{schema}}.[ShopProducts] AS [p]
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
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

// Row of {{schema}}.[Payments] carrying the members of the abstract class Payment
// (Dapper cannot instantiate the abstract Payment itself).
public sealed class PaymentRow
{
    public int PaymentId { get; set; }
    public int CustomerId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaidAt { get; set; }
}

public static class FindPaymentsOfCustomer
{
    // EF source: ctx.Payments.Where(p => p.CustomerId == customerId).OrderBy(p => p.PaidAt)
    // No discriminator filter: the root set of the hierarchy reads every row of {{schema}}.[Payments].
    private const string Sql = """
        SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt]
        FROM {{schema}}.[Payments] AS [p]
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
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

// One row per customer, one column: CustomerId.
public sealed class CustomerIdRow
{
    public int CustomerId { get; set; }
}

public static class FindCustomerIdsByEmail
{
    // EF source: ctx.ShopCustomers.Where(c => c.Email.EndsWith(domain)).Select(c => c.CustomerId)
    // EndsWith becomes a suffix LIKE; as in EF, wildcards inside @domain are not escaped.
    private const string Sql = """
        SELECT [c].[CustomerId]
        FROM {{schema}}.[ShopCustomers] AS [c]
        WHERE [c].[Email] LIKE N'%' + @domain
        """;

    public static List<CustomerIdRow> FindCustomerIdsByEmail(IDbConnection connection, string domain)
    {
        return connection.Query<CustomerIdRow>(Sql, new { domain }).ToList();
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

public static class FindDiscontinuedProducts
{
    // EF source: ctx.ShopProducts.Where(p => p.IsDiscontinued)
    private const string Sql = """
        SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
        FROM {{schema}}.[ShopProducts] AS [p]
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
  "model": "Claude (Anthropic); my interface did not report an exact model version string to me, so I cannot state one with certainty.",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs and ShopProductConfiguration.cs are EF configuration files with no Dapper counterpart; per the rule 'nothing else: no configuration', they produce no file. Their content is folded into the translation: the default schema {{schema}} is written into every SQL text, the key of ShopProduct (ProductId, ValueGeneratedNever) and the column types/precisions (ProductName nvarchar(100), Sku varchar(32), UnitPrice decimal(18,4)) are reflected by the entity property types, and the DbSet-to-table mapping is reflected by the table names in the SQL.",
    "Payments is treated as one hierarchy on the single table {{schema}}.[Payments] keyed by the [Discriminator] column (EF TPH default, since CardPayment and BankTransfer share the members of Payment and the table has a Discriminator column). The default EF discriminator values are the short type names, so 'CardPayment' (and 'BankTransfer') are used as literals; the collation is case-insensitive, so the exact casing is not critical.",
    "ctx.CardPayments therefore filters Discriminator = 'CardPayment'; ctx.Payments (FindPaymentsOfCustomer) applies no discriminator filter, because the root set reads every row of {{schema}}.[Payments].",
    "Payment is abstract in the input, and Dapper cannot materialise an abstract type, so FindPaymentsOfCustomer returns List<PaymentRow>, a row class in FindPaymentsOfCustomer.query.cs carrying exactly the members of Payment (PaymentId, CustomerId, Amount, PaidAt), as the task prescribes.",
    "PricingPolicy.PremiumThreshold (namespace Shop.Infrastructure) is not part of the input, so its numeric value is unknown. It is reproduced as the constant FindPremiumProducts.PremiumThreshold = 100.00m; if the real constant differs, that value is the only thing that must be changed.",
    "Shop.Infrastructure.Page(page, size) is unknown; it is read as the 0-based page/size pair, i.e. SKIP page * size, TAKE size (OFFSET @skip ROWS FETCH NEXT @size ROWS ONLY), with the offset computed in C# because SQL Server accepts variables there and it keeps the parameter types exact.",
    "FindCustomerIdsByEmail returns List<CustomerIdRow> with a single CustomerId column, as described in the task; Email.EndsWith(domain) becomes Email LIKE N'%' + @domain, mirroring EF's translation. As in EF, wildcard characters contained in @domain are not escaped, and a null domain yields no rows.",
    "ShopCustomer does not expose the [DisplayName] column, so it is not selected, even though the column exists in {{schema}}.[ShopCustomers].",
    "Column lists and predicates follow the SQL EF Core would generate for these tables (bracketed aliases [p], [c], NOT/=/0-1 for the BIT column); queries without OrderBy in the source are left unordered, so only FindProductPage and FindPaymentsOfCustomer have a guaranteed order (ORDER BY PaidAt alone, exactly as the source orders it - rows with equal PaidAt keep whatever order SQL Server produces, as in EF).",
    "Nullable annotations (string? / = null!) were added only to satisfy nullable reference types without changing property names or types; Dapper fills them from the result sets.",
    "Every table is written with the literal schema placeholder {{schema}} ({{schema}}.[ShopCustomers], {{schema}}.[Payments], {{schema}}.[ShopProducts]); the placeholder is not touched by anything in the code."
  ]
}
```
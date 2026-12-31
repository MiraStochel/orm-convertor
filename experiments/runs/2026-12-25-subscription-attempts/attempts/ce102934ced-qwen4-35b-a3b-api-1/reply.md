FILE: Shop.cs | CSharpEntity

```csharp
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
namespace Shop;

// Row type for queries over {{schema}}.[Payments] that the source method typed as the
// abstract class Payment: Dapper cannot materialise an abstract type, so the four members
// declared by Payment are carried by this plain row class instead.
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

public static class FindCardPayments
{
    // ctx.CardPayments is the TPH derived set over {{schema}}.[Payments], so the
    // discriminator value of the class (its name) filters the rows.
    private const string Sql = @"
SELECT
    [p].[PaymentId],
    [p].[CustomerId],
    [p].[Amount],
    [p].[PaidAt],
    [p].[CardLast4]
FROM [{{schema}}].[Payments] AS [p]
WHERE [p].[Discriminator] = N'CardPayment' AND [p].[Amount] >= @minAmount";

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

public static class FindCustomersByName
{
    private const string Sql = @"
SELECT
    [c].[CustomerId],
    [c].[Name],
    [c].[Email]
FROM [{{schema}}].[ShopCustomers] AS [c]
WHERE [c].[Name] = @name";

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

public static class FindProductPage
{
    private const string Sql = @"
SELECT
    [p].[ProductId],
    [p].[ProductName],
    [p].[Sku],
    [p].[UnitPrice],
    [p].[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS [p]
ORDER BY [p].[ProductName], [p].[ProductId]
OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY";

    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        // Page(page, size) is read as a one-based page number of <size> rows:
        // Skip((page - 1) * size).Take(size). The offset is kept non-negative so that
        // T-SQL never sees a negative OFFSET value.
        int offset = (page - 1) * size;
        if (offset < 0)
        {
            offset = 0;
        }

        return connection.Query<ShopProduct>(Sql, new { offset, size }).ToList();
    }
}
```

FILE: FindPremiumProducts.query.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPremiumProducts
{
    // PricingPolicy.PremiumThreshold is not part of the input; the constant the source
    // query compares UnitPrice with is reproduced here (see the report).
    private const decimal PremiumThreshold = 100.00m;

    private const string Sql = @"
SELECT
    [p].[ProductId],
    [p].[ProductName],
    [p].[Sku],
    [p].[UnitPrice],
    [p].[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS [p]
WHERE [p].[IsDiscontinued] = 0 AND [p].[UnitPrice] >= @premiumThreshold";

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

public static class FindPaymentsOfCustomer
{
    private const string Sql = @"
SELECT
    [p].[PaymentId],
    [p].[CustomerId],
    [p].[Amount],
    [p].[PaidAt]
FROM [{{schema}}].[Payments] AS [p]
WHERE [p].[CustomerId] = @customerId
ORDER BY [p].[PaidAt]";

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

public static class FindCustomerIdsByEmail
{
    private const string Sql = @"
SELECT
    [c].[CustomerId]
FROM [{{schema}}].[ShopCustomers] AS [c]
WHERE [c].[Email] LIKE N'%' + @domain";

    public static List<int> FindCustomerIdsByEmail(IDbConnection connection, string domain)
    {
        return connection.Query<int>(Sql, new { domain }).ToList();
    }
}
```

FILE: FindDiscontinuedProducts.query.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindDiscontinuedProducts
{
    private const string Sql = @"
SELECT
    [p].[ProductId],
    [p].[ProductName],
    [p].[Sku],
    [p].[UnitPrice],
    [p].[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS [p]
WHERE [p].[IsDiscontinued] = 1";

    public static List<ShopProduct> FindDiscontinuedProducts(IDbConnection connection)
    {
        return connection.Query<ShopProduct>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude Opus 4.1 (as delivered through this chat interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs and ShopProductConfiguration.cs have no Dapper counterpart: the answer form allows only CSharpEntity and CSharpQuery, so no file was produced for them. Their content is reproduced by the SQL text (table {{schema}}.[...]) and by the SELECT column lists; the mapping constraints in the configuration (max lengths, IsUnicode(false), precision 18,4) have no meaning for Dapper and are dropped. No table annotation or mapping attribute was needed because every column name equals the property name it reads, and DefaultTypeMap.MatchNamesWithUnderscores is false.",
    "Every table is written as {{schema}}.[Table] in the SQL text, literally, in non-interpolated (verbatim) C# strings so that the braces survive until the caller substitutes the schema.",
    "Payment is abstract in the input and Dapper cannot instantiate an abstract type, so FindPaymentsOfCustomer returns List<PaymentRow>, a new row class carrying exactly the members Payment declares (PaymentId, CustomerId, Amount, PaidAt), selected from {{schema}}.[Payments] with the same filter and the same ORDER BY PaidAt. The remaining Payment-derived classes are kept as in the input.",
    "ctx.CardPayments is a TPH derived set over {{schema}}.[Payments], so FindCardPayments filters [Discriminator] = N'CardPayment' (Entity Framework's default discriminator value is the class name). The discriminator value of BankTransfer would be N'BankTransfer'; no input query reads BankTransfers, so that set is only declared as an entity class.",
    "PricingPolicy.PremiumThreshold is not part of the input and FindPremiumProducts takes no parameter, so the threshold is embedded as the constant 100.00m and passed as @premiumThreshold. If the real constant differs, only the numeric value in that constant has to change; the query shape (IsDiscontinued = 0 AND UnitPrice >= @premiumThreshold) is unaffected.",
    "The helper Page(page, size) from Shop.Infrastructure is not part of the input. It is read as a one-based page number: OFFSET (page - 1) * size ROWS FETCH NEXT size ROWS ONLY, with the offset clamped to 0 so a non-positive page yields the first page instead of a negative OFFSET (which T-SQL rejects). If Page were zero-based (Skip(page * size)), the offset expression would have to be page * size.",
    "c.Email.EndsWith(domain) is translated as [Email] LIKE N'%' + @domain, without the wildcard escaping Entity Framework applies to '%', '_' and '['; the search terms are assumed to be wildcard-free e-mail domain suffixes.",
    "No ORDER BY was added to FindCardPayments, FindCustomersByName, FindPremiumProducts, FindDiscontinuedProducts and FindCustomerIdsByEmail, because their source queries are unordered; the two queries the caller compares in order (FindProductPage, FindPaymentsOfCustomer) keep the ordering the source expresses (ProductName, ProductId and PaidAt).",
    "c.Name == name is a plain equality (no IS NULL rewriting) and !p.IsDiscontinued / p.IsDiscontinued are compared against the BIT column as 0 / 1.",
    "FindCustomerIdsByEmail is a single-column projection, so the method returns List<int> through connection.Query<int> rather than List<dynamic>; the SQL still emits exactly one column, CustomerId, one row per customer.",
    "Nullable annotations follow the columns: string? for the nullable columns (Name, CardLast4, Iban) and non-nullable string with an empty-string initialiser for the NOT NULL ones (Email, ProductName, Sku); this only affects nullability metadata, not the runtime types or values.",
    "Each query class carries the name of its query and holds the single public static method of the same name, taking IDbConnection first and then the source method's parameters under the same names; Dapper receives them as anonymous objects with those names, and no type handlers, type maps, transactions or connection handling are added."
  ]
}
```
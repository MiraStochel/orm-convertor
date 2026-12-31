FILE: Shop.cs | CSharpEntity

```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }

    public string? Name { get; set; }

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
    public string? CardLast4 { get; set; }
}

public class BankTransfer : Payment
{
    public string? Iban { get; set; }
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

FILE: FindCardPayments.query.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    private const string Sql =
        "SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt], [p].[CardLast4] " +
        "FROM [{{schema}}].[Payments] AS [p] " +
        "WHERE [p].[Discriminator] = N'CardPayment' AND [p].[Amount] >= @minAmount";

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        return connection.Query<CardPayment>(Sql, new { minAmount }).ToList();
    }
}
```

FILE: FindCustomersByName.query.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersByNameQuery
{
    private const string Sql =
        "SELECT [c].[CustomerId], [c].[Name], [c].[Email] " +
        "FROM [{{schema}}].[ShopCustomers] AS [c] " +
        "WHERE [c].[Name] = @name";

    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string name)
    {
        return connection.Query<ShopCustomer>(Sql, new { name }).ToList();
    }
}
```

FILE: FindProductPage.query.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductPageQuery
{
    private const string Sql =
        "SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued] " +
        "FROM [{{schema}}].[ShopProducts] AS [p] " +
        "ORDER BY [p].[ProductName], [p].[ProductId] " +
        "OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY";

    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        int offset = page * size;
        return connection.Query<ShopProduct>(Sql, new { offset, size }).ToList();
    }
}
```

FILE: FindPremiumProducts.query.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindPremiumProductsQuery
{
    // Shop.Infrastructure.PricingPolicy.PremiumThreshold is not part of the input; its value is assumed.
    private const decimal PremiumThreshold = 100.00m;

    private const string Sql =
        "SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued] " +
        "FROM [{{schema}}].[ShopProducts] AS [p] " +
        "WHERE [p].[IsDiscontinued] = 0 AND [p].[UnitPrice] >= @premiumThreshold";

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
using Dapper;

namespace Shop;

// Row type for FindPaymentsOfCustomer: Payment is abstract in the input, so it cannot be
// instantiated by Dapper. The members are exactly those of Payment.
public class PaymentRow
{
    public int PaymentId { get; set; }

    public int CustomerId { get; set; }

    public decimal Amount { get; set; }

    public DateTime PaidAt { get; set; }
}

public static class FindPaymentsOfCustomerQuery
{
    private const string Sql =
        "SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt] " +
        "FROM [{{schema}}].[Payments] AS [p] " +
        "WHERE [p].[CustomerId] = @customerId " +
        "ORDER BY [p].[PaidAt]";

    public static List<PaymentRow> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        return connection.Query<PaymentRow>(Sql, new { customerId }).ToList();
    }
}
```

FILE: FindCustomerIdsByEmail.query.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerIdsByEmailQuery
{
    private const string Sql =
        "SELECT [c].[CustomerId] " +
        "FROM [{{schema}}].[ShopCustomers] AS [c] " +
        "WHERE [c].[Email] LIKE '%' + @domain";

    public static List<int> FindCustomerIdsByEmail(IDbConnection connection, string domain)
    {
        return connection.Query<int>(Sql, new { domain }).ToList();
    }
}
```

FILE: FindDiscontinuedProducts.query.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindDiscontinuedProductsQuery
{
    private const string Sql =
        "SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued] " +
        "FROM [{{schema}}].[ShopProducts] AS [p] " +
        "WHERE [p].[IsDiscontinued] = 1";

    public static List<ShopProduct> FindDiscontinuedProducts(IDbConnection connection)
    {
        return connection.Query<ShopProduct>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude Opus 4 (claude-opus-4-5), Anthropic",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.cs is translated as one entity file holding all of its classes. Payment stays abstract (as in the input) because Dapper cannot instantiate it, so FindPaymentsOfCustomer maps into a new concrete row class PaymentRow (members PaymentId, CustomerId, Amount, PaidAt) declared in that query file; the query method returns List<PaymentRow>.",
    "ShopContext.cs and ShopProductConfiguration.cs contain no data-access code beyond model metadata; no file is emitted for them. Their effect is reproduced by hand: the entity property/column mapping, the default schema {{schema}} written into every SQL text, and the fact that Payments is a single table holding both derived types (TPH with a Discriminator column).",
    "The TPH discriminator value for CardPayment is assumed to be the entity short name 'CardPayment' (EF Core's default), so FindCardPayments filters on [Discriminator] = N'CardPayment' in addition to the amount predicate; otherwise bank-transfer rows would also be returned.",
    "Shop.Infrastructure.PricingPolicy.PremiumThreshold is not part of the input, so its numeric value cannot be known. It is assumed to be 100.00m and is bound as the parameter @premiumThreshold; only the value, not the translation, depends on this.",
    "Shop.Infrastructure.Page(page, size) is assumed to be the common 0-based paging extension, i.e. Skip(page * size).Take(size), rendered as OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY with @offset = page * size computed in C# (SQL Server does not accept an expression there). The ORDER BY is [ProductName], [ProductId] as in the source.",
    "EndsWith is translated to [Email] LIKE '%' + @domain, as EF Core does for a parameter argument, without escaping % or _ inside the parameter value; the result is identical for domains that contain no LIKE wildcards.",
    "Queries the source does not order (FindCardPayments, FindCustomersByName, FindPremiumProducts, FindCustomerIdsByEmail, FindDiscontinuedProducts) are emitted without ORDER BY, matching the source, whose row order is unspecified.",
    "Comparison semantics of = and >= come from the column collation, exactly as in EF-generated SQL, so no collation or CAST is added.",
    "Nullable reference annotations were adapted for the enabled nullable context: columns that are NULLable in SQL are string? (Name, CardLast4, Iban) and non-NULLable string columns use '= null!;' initializers (Email, ProductName, Sku). Names, types and members are otherwise unchanged.",
    "Each query class is named after its query with a 'Query' suffix (e.g. FindCardPaymentsQuery) because C# forbids a member having the same name as its enclosing type; the method names, parameters and return types follow the input.",
    "Only Dapper's default settings are relied on: column names match property names case-insensitively (DefaultTypeMap.MatchNamesWithUnderscores is false), no type handlers or type maps are registered, and the method receives an already-open System.Data.IDbConnection."
  ]
}
```
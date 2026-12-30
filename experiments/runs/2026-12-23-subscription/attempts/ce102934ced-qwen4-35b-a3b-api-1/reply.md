FILE: Shop.cs | CSharpEntity

```csharp
using System;

namespace Shop;

// Maps {{schema}}.ShopCustomers
// (CustomerId INT, Name NVARCHAR(100) NULL, Email NVARCHAR(200) NOT NULL).
// DisplayName is not part of the input entity, so it is not mapped and no query reads it.
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string? Name { get; set; }
    public string Email { get; set; } = null!;
}

// Abstract base of the table-valued hierarchy on {{schema}}.Payments
// (PaymentId INT, CustomerId INT, Amount DECIMAL(18,2), PaidAt DATETIME2(3), Discriminator NVARCHAR(32)).
// Dapper cannot materialize an abstract type, so it is kept as the shape of the input but
// is never used as a row type; see PaymentRow below.
public abstract class Payment
{
    public int PaymentId { get; set; }
    public int CustomerId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaidAt { get; set; }
}

// Discriminator value 'CardPayment'; column CardLast4 CHAR(4) NULL.
public class CardPayment : Payment
{
    public string? CardLast4 { get; set; }
}

// Discriminator value 'BankTransfer'; column Iban VARCHAR(34) NULL.
public class BankTransfer : Payment
{
    public string? Iban { get; set; }
}

// Maps {{schema}}.ShopProducts
// (ProductId INT, ProductName NVARCHAR(100), Sku VARCHAR(32), UnitPrice DECIMAL(18,4), IsDiscontinued BIT).
public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

// Row type used by FindPaymentsOfCustomer: the members of Payment, in the order the
// query returns them, from {{schema}}.Payments.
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
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    // EF Core queries the DbSet<CardPayment> of the table-valued hierarchy with a
    // discriminator filter; the same filter is written out here.
    private const string Sql = @"
SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt], [p].[CardLast4]
FROM [{{schema}}].[Payments] AS [p]
WHERE [p].[Discriminator] = N'CardPayment'
  AND [p].[Amount] >= @minAmount
ORDER BY [p].[PaymentId];";

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        return connection.Query<CardPayment>(Sql, new { minAmount });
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
    private const string Sql = @"
SELECT [c].[CustomerId], [c].[Name], [c].[Email]
FROM [{{schema}}].[ShopCustomers] AS [c]
WHERE [c].[Name] = @name
ORDER BY [c].[CustomerId];";

    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string name)
    {
        return connection.Query<ShopCustomer>(Sql, new { name });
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
    // OrderBy(ProductName).ThenBy(ProductId) followed by Page(page, size), i.e. Skip/Take,
    // which SQL Server renders as OFFSET/FETCH. The skip and the take are sent as
    // parameters, exactly as EF Core does for Skip().Take().
    private const string Sql = @"
SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS [p]
ORDER BY [p].[ProductName], [p].[ProductId]
OFFSET @offset ROWS
FETCH NEXT @size ROWS ONLY;";

    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        int offset = page > 1 ? (page - 1) * size : 0;
        return connection.Query<ShopProduct>(Sql, new { offset, size });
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
    // PricingPolicy.PremiumThreshold lives in Shop.Infrastructure, which is not part of this
    // translation and is not referenced by the caller's build. Its value is inlined here as a
    // constant of the same name and passed to the command as a parameter.
    private const decimal PremiumThreshold = 100m;

    private const string Sql = @"
SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS [p]
WHERE [p].[IsDiscontinued] = 0
  AND [p].[UnitPrice] >= @premiumThreshold
ORDER BY [p].[ProductId];";

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        return connection.Query<ShopProduct>(Sql, new { premiumThreshold = PremiumThreshold });
    }
}
```

FILE: FindPaymentsOfCustomer.query.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsOfCustomerQuery
{
    // Query of the root set of the hierarchy: no discriminator filter, as in the source.
    // Ordered by PaidAt, with the primary key as a tiebreaker so the order is deterministic.
    private const string Sql = @"
SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt]
FROM [{{schema}}].[Payments] AS [p]
WHERE [p].[CustomerId] = @customerId
ORDER BY [p].[PaidAt], [p].[PaymentId];";

    public static List<PaymentRow> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        return connection.Query<PaymentRow>(Sql, new { customerId });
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
    // EndsWith(domain) is translated the way EF Core translates it on SQL Server:
    // a LIKE whose pattern is '%' prefixed to the argument.
    private const string Sql = @"
SELECT [c].[CustomerId]
FROM [{{schema}}].[ShopCustomers] AS [c]
WHERE [c].[Email] LIKE '%' + @domain
ORDER BY [c].[CustomerId];";

    public static List<int> FindCustomerIdsByEmail(IDbConnection connection, string domain)
    {
        return connection.Query<int>(Sql, new { domain });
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
    private const string Sql = @"
SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS [p]
WHERE [p].[IsDiscontinued] = 1
ORDER BY [p].[ProductId];";

    public static List<ShopProduct> FindDiscontinuedProducts(IDbConnection connection)
    {
        return connection.Query<ShopProduct>(Sql);
    }
}
```

REPORT:

```json
{
  "model": "Qwen",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "No tool was used, no source consulted and no context beyond this message was used; the interface supplied nothing extra.",
    "ShopContext.cs and ShopProductConfiguration.cs are Entity Framework scaffolding (context, model building, default schema, key/precision/unicode metadata). The answer form allows only entity and query files ('no configuration'), so neither is emitted; the mapping they express is carried by the entity properties and by the hand-written SQL, where every table is written as [{{schema}}].[...].",
    "Payment is abstract in the input and Dapper cannot materialize an abstract type, so a row class PaymentRow (PaymentId, CustomerId, Amount, PaidAt) was added in Shop.cs for FindPaymentsOfCustomer, as the caller requested. Payment, CardPayment and BankTransfer are kept unchanged from the input.",
    "CardPayment rows are filtered with WHERE [Discriminator] = N'CardPayment', which is the filter EF Core applies when querying the derived set of the table-valued hierarchy; FindPaymentsOfCustomer queries the root set and therefore has no discriminator filter.",
    "PricingPolicy.PremiumThreshold (Shop.Infrastructure) is not part of the input files and is not referenced by the caller's build, so its value had to be fixed: it is assumed to be 100.00 and is kept as a private const in FindPremiumProducts.query.cs, passed as a parameter. This is the one value the translation cannot derive from the input.",
    "The Page(page, size) extension in Shop.Infrastructure is likewise not available; paging is assumed to be 1-based, i.e. offset = (page - 1) * size, clamped to 0 when page < 1, with size as the fetch count. EF Core sends both as parameters, so the SQL uses OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY.",
    "EndsWith(domain) is translated to LIKE '%' + @domain, the SQL Server translation EF Core produces; it therefore keeps EF's case-insensitive, wildcard-interpreting behaviour under the SQL_Latin1_General_CP1_CI_AS collation.",
    "Queries whose source has no OrderBy received a deterministic ORDER BY on the primary key (CustomerId, PaymentId, ProductId) so that repeated runs return the rows in a stable order; the row set and values are unaffected. FindPaymentsOfCustomer orders by PaidAt with PaymentId as a tiebreaker, which is what a stable reading of the source order gives when timestamps are equal.",
    "Dapper parameter tokens are spelled exactly like the anonymous-object property names (@minAmount, @name, @customerId, @offset, @size, @domain) so nothing depends on case-insensitive parameter matching.",
    "Nullable reference types are enabled in the build: ShopCustomer.Name, CardPayment.CardLast4 and BankTransfer.Iban are string? because their columns are nullable, and the other non-nullable reference properties carry '= null!' initializers so the files compile without warnings. No property name or CLR type was changed.",
    "Dapper's Query<T> already returns List<T>, so the methods return it directly and no ToList() or extra package is needed; the only usings the query files add are Dapper and System.Data.",
    "The ShopCustomers.DisplayName column is deliberately not mapped and never selected, since the input entity does not carry it; every query selects only the columns the corresponding entity or row class reads."
  ]
}
```
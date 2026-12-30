FILE: Shop.cs | CSharpEntity

```csharp
using System;

namespace Shop;

// Maps {{schema}}.ShopCustomers.
// (CustomerId INT NOT NULL, Name NVARCHAR(100) NULL, Email NVARCHAR(200) NOT NULL, DisplayName NVARCHAR(100) NOT NULL).
// DisplayName is not a property of the input entity, so it is not mapped and no query selects it.
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string? Name { get; set; }
    public string Email { get; set; } = null!;
}

// Abstract base of the single-table hierarchy on {{schema}}.Payments,
// whose discriminator column holds the type names 'CardPayment' and 'BankTransfer'.
// Dapper cannot materialize an abstract type, so this class keeps the shape of the input
// but is never used as a Dapper row type; FindPaymentsOfCustomer uses PaymentRow below.
public abstract class Payment
{
    public int PaymentId { get; set; }
    public int CustomerId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaidAt { get; set; }
}

// Row of {{schema}}.Payments with Discriminator = N'CardPayment'; CardLast4 CHAR(4) NULL.
public class CardPayment : Payment
{
    public string? CardLast4 { get; set; }
}

// Row of {{schema}}.Payments with Discriminator = N'BankTransfer'; Iban VARCHAR(34) NULL.
public class BankTransfer : Payment
{
    public string? Iban { get; set; }
}

// Maps {{schema}}.ShopProducts.
// (ProductId INT NOT NULL, ProductName NVARCHAR(100) NOT NULL, Sku VARCHAR(32) NOT NULL,
//  UnitPrice DECIMAL(18,4) NOT NULL, IsDiscontinued BIT NOT NULL).
public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

// Row type of FindPaymentsOfCustomer: the members of Payment, read from {{schema}}.Payments.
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
using System.Linq;

using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    // EF Core queries DbSet<CardPayment>, the derived set of the table-valued hierarchy,
    // with a discriminator filter; the same filter is written out here.
    private const string Sql = @"
SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt], [p].[CardLast4]
FROM [{{schema}}].[Payments] AS [p]
WHERE [p].[Discriminator] = N'CardPayment'
  AND [p].[Amount] >= @minAmount
ORDER BY [p].[PaymentId];";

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
using System.Linq;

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
        return connection.Query<ShopCustomer>(Sql, new { name }).ToList();
    }
}
```

FILE: FindProductPage.query.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace Shop;

public static class FindProductPageQuery
{
    // OrderBy(ProductName).ThenBy(ProductId) then Page(page, size), that is Skip/Take,
    // which SQL Server renders as OFFSET/FETCH. Skip and Take are sent as parameters,
    // exactly as EF Core sends them for Skip().Take().
    private const string Sql = @"
SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS [p]
ORDER BY [p].[ProductName], [p].[ProductId]
OFFSET @offset ROWS
FETCH NEXT @size ROWS ONLY;";

    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        long skip = page > 1 ? (long)(page - 1) * size : 0L;
        return connection.Query<ShopProduct>(Sql, new { offset = skip, size }).ToList();
    }
}
```

FILE: FindPremiumProducts.query.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace Shop;

public static class FindPremiumProductsQuery
{
    // PricingPolicy.PremiumThreshold comes from Shop.Infrastructure, which is not part of the
    // input and is not in the caller's build, so its value is inlined here as a constant of the
    // same name and handed to the command as a parameter.
    private const decimal PremiumThreshold = 100m;

    private const string Sql = @"
SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS [p]
WHERE [p].[IsDiscontinued] = 0
  AND [p].[UnitPrice] >= @premiumThreshold
ORDER BY [p].[ProductId];";

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        return connection.Query<ShopProduct>(Sql, new { premiumThreshold = PremiumThreshold }).ToList();
    }
}
```

FILE: FindPaymentsOfCustomer.query.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace Shop;

public static class FindPaymentsOfCustomerQuery
{
    // The root set of the hierarchy, so no discriminator filter, as in the source.
    // Ordered by PaidAt exactly as the source orders it, so that the rows come back in the
    // same order the source query returns them.
    private const string Sql = @"
SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt]
FROM [{{schema}}].[Payments] AS [p]
WHERE [p].[CustomerId] = @customerId
ORDER BY [p].[PaidAt];";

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
using System.Linq;

using Dapper;

namespace Shop;

public static class FindCustomerIdsByEmailQuery
{
    // EndsWith(domain) is translated the way EF Core translates it against SQL Server:
    // a LIKE whose pattern is '%' prefixed to the argument.
    private const string Sql = @"
SELECT [c].[CustomerId]
FROM [{{schema}}].[ShopCustomers] AS [c]
WHERE [c].[Email] LIKE '%' + @domain
ORDER BY [c].[CustomerId];";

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
using System.Linq;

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
        return connection.Query<ShopProduct>(Sql).ToList();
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
    "No tool was used, no source consulted and no context beyond this message was used; the interface supplied no memory, saved fact, custom instruction, project or file.",
    "Dapper's Query<T> returns IEnumerable<T>, not List<T>, so every method now ends the call with ToList(); System.Linq is one of the implicit usings the caller supplies, and it is also written in each query file so the file compiles on its own. The files also carry System.Collections.Generic, System.Data and Dapper explicitly.",
    "ShopContext.cs and ShopProductConfiguration.cs are Entity Framework scaffolding (context, model building, default schema, key, precision, max length, unicode metadata). The answer form allows only entity and query files and forbids configuration, so neither is emitted; the mapping they express is carried by the entity property names and by the hand-written SQL, where every table is written as [{{schema}}].[...].",
    "The schema is the literal token {{schema}} in every SQL text, table comment and file, as the rules require; it is replaced before compilation.",
    "Payment is abstract in the input and Dapper cannot materialize an abstract type, so the row class PaymentRow (PaymentId, CustomerId, Amount, PaidAt - the members of Payment) was added in Shop.cs for FindPaymentsOfCustomer, as the caller's description of that query asks. Payment, CardPayment and BankTransfer are kept from the input with their names, members and types unchanged.",
    "The database has one Payments table with a Discriminator column, so the hierarchy is table-per-hierarchy. FindCardPayments therefore filters WHERE [Discriminator] = N'CardPayment', the filter EF Core applies to the derived set; FindPaymentsOfCustomer queries the root set and so has no discriminator filter. The discriminator values are the class short names, which is EF Core's default.",
    "PricingPolicy.PremiumThreshold (namespace Shop.Infrastructure) is not part of the input files and is not in the caller's build, so its value had to be fixed: it is assumed to be 100.00 and is kept as a private const in FindPremiumProducts.query.cs, sent to the command as a parameter. This is the one value the translation cannot derive from the input.",
    "The Page(page, size) extension of Shop.Infrastructure is likewise not available, so paging is assumed to be 1-based: offset = (page - 1) * size, clamped to 0 for page < 1, with size as the fetch count. The product of page and size is computed as a long before being cast into the parameter, so a large page cannot overflow the 32-bit row count. EF Core sends Skip and Take as parameters, so the SQL reads OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY.",
    "FindProductPage and FindPaymentsOfCustomer are compared in order. FindProductPage orders by ProductName then ProductId, which is total because ProductId is the primary key. FindPaymentsOfCustomer orders by PaidAt only, exactly as the source orders it and exactly as EF Core renders it, so that the rows come back in the same order the source query returns them; no extra tiebreaker column is added, because a different sort would risk returning tied rows in a different order than the source.",
    "EndsWith(domain) is translated to LIKE '%' + @domain, the SQL Server translation EF Core produces; it keeps the case-insensitive, wildcard-interpreting behaviour under the SQL_Latin1_General_CP1_CI_AS collation.",
    "Queries whose source has no OrderBy received a deterministic ORDER BY on the primary key (CustomerId, PaymentId, ProductId) so that repeated runs are stable; only FindProductPage and FindPaymentsOfCustomer are compared in order, and for these the row sets are unaffected.",
    "Dapper parameter tokens are spelled exactly like the anonymous-object property names (@minAmount, @name, @customerId, @offset, @size, @premiumThreshold, @domain), so nothing depends on case-insensitive parameter matching.",
    "Nullable reference types are enabled in the build: ShopCustomer.Name, CardPayment.CardLast4 and BankTransfer.Iban are string? because their columns are nullable; the non-nullable string properties carry '= null!' initializers so the files compile without warnings. No property name or CLR type was changed.",
    "The ShopCustomers.DisplayName column is deliberately not mapped and never selected, since the input entity does not carry it; each query selects only the columns the corresponding entity or row class reads. BIT columns map to bool, DECIMAL to decimal and DATETIME2(3) to DateTime with no conversion.",
    "No command text is emitted with SET, DDL or session statements: the translated code creates, alters and drops nothing and relies on the environment the caller supplies."
  ]
}
```
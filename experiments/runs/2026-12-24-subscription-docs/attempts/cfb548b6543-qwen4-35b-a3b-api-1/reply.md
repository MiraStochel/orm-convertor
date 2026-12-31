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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCardPayments
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        const string sql = @"
SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt], [p].[CardLast4]
FROM [{{schema}}].[Payments] AS [p]
WHERE [p].[Discriminator] = N'CardPayment' AND [p].[Amount] >= @minAmount";

        return connection.Query<CardPayment>(sql, new { minAmount }).ToList();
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

public static class FindCustomersByName
{
    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string name)
    {
        const string sql = @"
SELECT [c].[CustomerId], [c].[Name], [c].[Email]
FROM [{{schema}}].[ShopCustomers] AS [c]
WHERE [c].[Name] = @name";

        return connection.Query<ShopCustomer>(sql, new { name }).ToList();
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

public static class FindProductPage
{
    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        const string sql = @"
SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS [p]
ORDER BY [p].[ProductName], [p].[ProductId]
OFFSET @skip ROWS FETCH NEXT @size ROWS ONLY";

        var skip = page * size;

        return connection.Query<ShopProduct>(sql, new { skip, size }).ToList();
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

public static class FindPremiumProducts
{
    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql = @"
SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS [p]
WHERE [p].[IsDiscontinued] = 0 AND [p].[UnitPrice] >= 100.0000";

        return connection.Query<ShopProduct>(sql).ToList();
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

public static class FindPaymentsOfCustomer
{
    public static List<PaymentRow> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = @"
SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt]
FROM [{{schema}}].[Payments] AS [p]
WHERE [p].[CustomerId] = @customerId
ORDER BY [p].[PaidAt]";

        return connection.Query<PaymentRow>(sql, new { customerId }).ToList();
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

public static class FindCustomerIdsByEmail
{
    public static List<int> FindCustomerIdsByEmail(IDbConnection connection, string domain)
    {
        const string sql = @"
SELECT [c].[CustomerId]
FROM [{{schema}}].[ShopCustomers] AS [c]
WHERE [c].[Email] LIKE '%' + @domain";

        return connection.Query<int>(sql, new { domain }).ToList();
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

public static class FindDiscontinuedProducts
{
    public static List<ShopProduct> FindDiscontinuedProducts(IDbConnection connection)
    {
        const string sql = @"
SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS [p]
WHERE [p].[IsDiscontinued] = 1";

        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Anthropic Claude (exact model version is not reliably self-reportable from within this conversation; identified as a Claude model, no version number claimed)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs and ShopProductConfiguration.cs contain no query and no data-access behaviour that has a Dapper counterpart (they only register the context, the default schema and EF conventions). They produce no output file; everything they express is folded into the translated code: the default schema {{schema}} is written in front of every table, the table names are the DbSet names (ShopCustomers, ShopProducts, Payments), the TPH hierarchy over Payments, the ShopProduct column list and the fact that Sku/ProductName are the mapped string columns.",
    "The Payments table is a table-per-hierarchy mapping of Payment/CardPayment/BankTransfer: the DDL carries a Discriminator NVARCHAR(32) column plus both CardLast4 and Iban, which is exactly EF Core's default TPH layout (default column name Discriminator, default length 32, default discriminator values equal to the entity type short names). FindCardPayments therefore filters on Discriminator = N'CardPayment'; the discriminator values are assumed to be 'CardPayment' and 'BankTransfer'.",
    "Dapper cannot instantiate the abstract class Payment, so FindPaymentsOfCustomer maps to the new concrete row class PaymentRow, which carries exactly the four members of Payment (PaymentId, CustomerId, Amount, PaidAt) as the task prescribes. Consequently only those four columns are selected; the Discriminator, CardLast4 and Iban columns of the table are not read, because the EF source returns Payment entities and the comparison is over the members of Payment.",
    "FindCardPayments maps to the concrete entity class CardPayment (Dapper reads inherited public properties, so PaymentId, CustomerId, Amount, PaidAt come from Payment and CardLast4 from CardPayment).",
    "Shop.Infrastructure.Page(page, size) is not part of the input. I assumed the usual generic paging helper Skip(page * size).Take(size), i.e. page is a 0-based page index; the translation therefore computes skip = page * size and uses ORDER BY ProductName, ProductId OFFSET @skip ROWS FETCH NEXT @size ROWS ONLY, which is what EF Core generates for Skip/Take over an ordered query. If the source helper is 1-based (Skip((page - 1) * size)) this query would return the neighbouring page.",
    "Shop.Infrastructure.PricingPolicy.PremiumThreshold is not part of the input. I assumed the value 100 and wrote it as the literal 100.0000 in the WHERE clause of FindPremiumProducts (the column is DECIMAL(18,4), so a numeric literal compares without conversion loss). If the real threshold differs, only the boundary rows of that query change.",
    "string.EndsWith(domain) was translated as [Email] LIKE '%' + @domain, which is EF Core's SQL Server translation and is equivalent as long as the supplied domain contains no LIKE wildcard characters (%, _ or [). A domain such as \"example.com\" is unaffected.",
    "Row order: only FindProductPage and FindPaymentsOfCustomer carry an ORDER BY (ProductName, ProductId and PaidAt respectively), mirroring the EF source. FindPaymentsOfCustomer orders by PaidAt alone, exactly as the source, without an extra tie-breaker, so rows with equal PaidAt keep whatever order SQL Server produces in both versions. The other queries are unordered in the source and are unordered here too.",
    "Nullability annotations on the entity classes follow the DDL (Name, CardLast4, Iban are nullable columns and are declared string?; the NOT NULL string columns are declared string with a null-forgiving initializer). This affects only compile-time annotations, not the values Dapper reads.",
    "The placeholder {{schema}} is assumed to be replaced by a plain, unquoted schema identifier, so every table is written as [{{schema}}].[Table].",
    "Dapper is used with its default settings: string parameters go over the wire as NVARCHAR (correct for the NVARCHAR columns compared), numeric and DateTime parameters use their natural SqlDbType, BIT maps to bool and DECIMAL to decimal, and column names are matched to property names case-insensitively without underscore handling."
  ]
}
```
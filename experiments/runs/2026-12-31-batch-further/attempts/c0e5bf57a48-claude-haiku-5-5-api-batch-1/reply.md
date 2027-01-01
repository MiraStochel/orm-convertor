FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string? Name { get; set; }
    public string Email { get; set; }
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

public class PaymentRow : Payment
{
}

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public string Sku { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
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
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        const string sql = @"
            SELECT p.PaymentId, p.CustomerId, p.Amount, p.PaidAt, p.CardLast4
            FROM [{{schema}}].[Payments] AS p
            WHERE p.Discriminator = N'CardPayment' AND p.Amount >= @minAmount";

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

public static class FindCustomersByNameQuery
{
    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string name)
    {
        const string sql = @"
            SELECT c.CustomerId, c.Name, c.Email
            FROM [{{schema}}].[ShopCustomers] AS c
            WHERE c.Name = @name OR (c.Name IS NULL AND @name IS NULL)";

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

public static class FindProductPageQuery
{
    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        // Assumed semantics of the Page extension (its source is not in the input):
        // one-based pages, Skip((page - 1) * size).Take(size).
        const string sql = @"
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM [{{schema}}].[ShopProducts] AS p
            ORDER BY p.ProductName, p.ProductId
            OFFSET @skip ROWS FETCH NEXT @size ROWS ONLY";

        int skip = (page - 1) * size;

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

public static class FindPremiumProductsQuery
{
    // PricingPolicy.PremiumThreshold is not part of the input; its value is supplied by the caller.
    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection, decimal premiumThreshold)
    {
        const string sql = @"
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.IsDiscontinued = 0 AND p.UnitPrice >= @premiumThreshold";

        return connection.Query<ShopProduct>(sql, new { premiumThreshold }).ToList();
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
    public static List<PaymentRow> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = @"
            SELECT p.PaymentId, p.CustomerId, p.Amount, p.PaidAt
            FROM [{{schema}}].[Payments] AS p
            WHERE p.CustomerId = @customerId AND p.Discriminator IN (N'CardPayment', N'BankTransfer')
            ORDER BY p.PaidAt";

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

public static class FindCustomerIdsByEmailQuery
{
    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string domain)
    {
        // EndsWith is translated as a literal suffix match: LIKE with the wildcards % _ [ escaped.
        const string sql = @"
            SELECT c.CustomerId
            FROM [{{schema}}].[ShopCustomers] AS c
            WHERE c.Email LIKE N'%' + REPLACE(REPLACE(REPLACE(REPLACE(@domain, N'\', N'\\'), N'%', N'\%'), N'_', N'\_'), N'[', N'\[') ESCAPE N'\'";

        return connection.Query(sql, new { domain }).ToList();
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
    public static List<ShopProduct> FindDiscontinuedProducts(IDbConnection connection)
    {
        const string sql = @"
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.IsDiscontinued = 1";

        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not disclosed to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.Infrastructure.Page is not in the input. Assumed it means Skip((page - 1) * size).Take(size), i.e. one-based pages, applied after ORDER BY ProductName, ProductId; translated to OFFSET/FETCH with the offset computed in C#. page and size are assumed to be at least 1.",
    "PricingPolicy.PremiumThreshold is not in the input, so its value is unknown. FindPremiumProducts takes an extra decimal parameter premiumThreshold, which deviates from the stated calling convention; the caller must pass the value of PricingPolicy.PremiumThreshold.",
    "No HasDiscriminator or HasValue configuration exists in the input, so EF's default TPH discriminator values are assumed: 'CardPayment' and 'BankTransfer'.",
    "Payment is abstract, so EF filters the root query with Discriminator IN ('CardPayment', 'BankTransfer'); the translation of FindPaymentsOfCustomer reproduces this filter.",
    "FindPaymentsOfCustomer returns PaymentRow, a class carrying only the members of Payment (PaymentId, CustomerId, Amount, PaidAt). CardLast4 and Iban are not carried. Its ORDER BY uses PaidAt only, as EF does, with no tie-breaker.",
    "Name, CardLast4 and Iban are typed as string? because their columns are NULL-able. DisplayName of ShopCustomers is not mapped, since no query reads it.",
    "FindCustomersByName reproduces EF null semantics: a null name matches rows whose Name is NULL.",
    "FindCustomerIdsByEmail translates EndsWith as a literal, case-insensitive (per collation) suffix match using LIKE with escaped wildcards. Its result is List<dynamic> with the column CustomerId. A null domain yields no rows (assumed).",
    "ShopContext and ShopProductConfiguration produce no output file: they only configure EF (schema, key, lengths, precision, unicode, no generated keys), and the translation reflects their effects in the SQL and entity types.",
    "BankTransfer is translated as an entity class but has no query, since no input query uses it.",
    "Schema names are written in brackets as [{{schema}}].[Table] in every SQL text. No table annotations or mapping attributes are needed in Dapper.",
    "Using directives for the implicit usings System.Collections.Generic and System.Linq are kept as in the example; they are redundant but harmless.",
    "The Dapper queries use the default command timeout of the connection; no transaction is opened."
  ]
}
```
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

public class Payment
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
    public string ProductName { get; set; }
    public string Sku { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: FindCardPaymentsQuery.cs | CSharpQuery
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

FILE: FindCustomersByNameQuery.cs | CSharpQuery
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
            WHERE (c.Name = @name OR (c.Name IS NULL AND @name IS NULL))";

        return connection.Query<ShopCustomer>(sql, new { name }).ToList();
    }
}
```

FILE: FindProductPageQuery.cs | CSharpQuery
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
        const string sql = @"
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM [{{schema}}].[ShopProducts] AS p
            ORDER BY p.ProductName, p.ProductId
            OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY";

        return connection.Query<ShopProduct>(sql, new { offset = (page - 1) * size, size }).ToList();
    }
}
```

FILE: FindPremiumProductsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindPremiumProductsQuery
{
    // Placeholder: the value of PricingPolicy.PremiumThreshold is not part of the input and must be replaced.
    private const decimal PremiumThreshold = 0m;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql = @"
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.IsDiscontinued = 0 AND p.UnitPrice >= @premiumThreshold";

        return connection.Query<ShopProduct>(sql, new { premiumThreshold = PremiumThreshold }).ToList();
    }
}
```

FILE: FindPaymentsOfCustomerQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindPaymentsOfCustomerQuery
{
    public static List<Payment> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = @"
            SELECT p.PaymentId, p.CustomerId, p.Amount, p.PaidAt
            FROM [{{schema}}].[Payments] AS p
            WHERE p.CustomerId = @customerId
              AND p.Discriminator IN (N'CardPayment', N'BankTransfer')
            ORDER BY p.PaidAt, p.PaymentId";

        return connection.Query<Payment>(sql, new { customerId }).ToList();
    }
}
```

FILE: FindCustomerIdsByEmailQuery.cs | CSharpQuery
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
        const string sql = @"
            SELECT c.CustomerId
            FROM [{{schema}}].[ShopCustomers] AS c
            WHERE c.Email LIKE @pattern ESCAPE '\'";

        string pattern = "%" + domain
            .Replace("\\", "\\\\")
            .Replace("%", "\\%")
            .Replace("_", "\\_")
            .Replace("[", "\\[");

        return connection.Query(sql, new { pattern }).ToList();
    }
}
```

FILE: FindDiscontinuedProductsQuery.cs | CSharpQuery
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
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Payments is a single-table hierarchy with the default EF Core discriminator: the values are the type names 'CardPayment' and 'BankTransfer'. Payment is abstract in the source, so polymorphic queries on Payment filter Discriminator IN ('CardPayment', 'BankTransfer'); FindCardPayments filters Discriminator = 'CardPayment'.",
    "The entity Payment is not abstract in the translation, because Dapper must instantiate it; CardPayment and BankTransfer inherit from it. The FindPaymentsOfCustomer row class carries only the four members of Payment (PaymentId, CustomerId, Amount, PaidAt).",
    "Nullable columns (ShopCustomers.Name, Payments.CardLast4, Payments.Iban) are typed as nullable reference types in the entity classes, following the column nullability. DisplayName is not mapped, as in the source entity.",
    "Entity classes carry no data annotations; the tables and columns are named by the queries' SQL text, which uses explicit column lists.",
    "FindProductPage: the Page extension of Shop.Infrastructure is not part of the input. It is assumed to be 1-based (page 1 is the first page) and to skip (page - 1) * size rows and take size rows; this is written as OFFSET ... FETCH NEXT. The using directive for Shop.Infrastructure is dropped because that namespace is not available. page and size are assumed to be at least 1, since FETCH NEXT 0 is an error in SQL Server.",
    "FindPremiumProducts: PricingPolicy.PremiumThreshold is not part of the input, so its value is unknown. A private constant PremiumThreshold = 0m stands in for it and must be replaced with the real value. Until then the translation will not match the source.",
    "FindPremiumProducts and FindDiscontinuedProducts: !p.IsDiscontinued and p.IsDiscontinued become IsDiscontinued = 0 and IsDiscontinued = 1.",
    "FindCustomersByName: EF Core's null-safe equality is assumed, so a null name matches rows whose Name is NULL, through (c.Name = @name OR (c.Name IS NULL AND @name IS NULL)).",
    "FindCustomerIdsByEmail: EndsWith is assumed to be translated by EF Core as a LIKE pattern with the domain's wildcards escaped (backslash, %, _, [) and ESCAPE '\\'. The result is returned as List<dynamic> with one column CustomerId. A null domain is not handled.",
    "FindPaymentsOfCustomer: the source orders only by PaidAt. PaymentId is added as a tie-breaker so that rows with equal PaidAt come in a fixed order; the source's order for such ties is undefined.",
    "FindCardPayments: no ordering is applied, as in the source; the rows are compared without an order requirement.",
    "The SQL text uses [{{schema}}].[Table] throughout, and the names of the query methods, their parameters and the entity classes are kept as the input has them.",
    "No database-level behaviour beyond the tables given is assumed. The collation (SQL_Latin1_General_CP1_CI_AS) decides string comparison and ordering in the same way for both EF Core and SQL Server."
  ]
}
```
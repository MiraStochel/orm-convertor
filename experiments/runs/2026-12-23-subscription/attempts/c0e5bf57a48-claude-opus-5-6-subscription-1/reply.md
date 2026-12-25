FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; }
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
    public string CardLast4 { get; set; }
}

public class BankTransfer : Payment
{
    public string Iban { get; set; }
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
            FROM {{schema}}.Payments AS p
            WHERE p.Discriminator = N'CardPayment' AND p.Amount >= @minAmount";

        // Entity Framework Core types the parameter after the column, DECIMAL(18,2).
        var parameters = new DynamicParameters();
        parameters.Add("minAmount", minAmount, DbType.Decimal, precision: 18, scale: 2);

        return connection.Query<CardPayment>(sql, parameters).ToList();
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
        // The property Name is read from the column DisplayName (see the report).
        const string sql = @"
            SELECT c.CustomerId, c.DisplayName AS Name, c.Email
            FROM {{schema}}.ShopCustomers AS c
            WHERE c.DisplayName = @name";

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
            FROM {{schema}}.ShopProducts AS p
            ORDER BY p.ProductName, p.ProductId
            OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY";

        // The first page is page 1 (see the report).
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
    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        // Placeholder for PricingPolicy.PremiumThreshold, whose value the input does not give (see the report).
        const decimal premiumThreshold = 100m;

        const string sql = @"
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM {{schema}}.ShopProducts AS p
            WHERE p.IsDiscontinued = 0 AND p.UnitPrice >= @premiumThreshold";

        return connection.Query<ShopProduct>(sql, new { premiumThreshold }).ToList();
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
            FROM {{schema}}.Payments AS p
            WHERE p.CustomerId = @customerId
            ORDER BY p.PaidAt";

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
            SELECT c.CustomerId AS CustomerId
            FROM {{schema}}.ShopCustomers AS c
            WHERE c.Email LIKE @pattern ESCAPE N'\'";

        // EndsWith matches the text literally, so the wildcards of LIKE are escaped.
        string? pattern = domain is null
            ? null
            : "%" + domain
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
            FROM {{schema}}.ShopProducts AS p
            WHERE p.IsDiscontinued = 1";

        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address; it was not used and is not repeated here.",
    "The interface supplied environment information (working directory, platform, shell, operating system version, current date, model name) and general agent instructions; only the model name was used, for this report."
  ],
  "assumptions": [
    "UNVERIFIED VALUE: PricingPolicy.PremiumThreshold is not defined in the input, and nothing in the input indicates its value. FindPremiumProducts uses 100 as a placeholder guess; replace the constant premiumThreshold with the real value, otherwise the query may return different rows.",
    "UNVERIFIED MAPPING: the configuration of ShopCustomer is not in the input, but one must exist, because CustomerId is not a key of ShopCustomer by convention. The property Name is assumed to be mapped to the column DisplayName: Name is a non-nullable string, DisplayName is NOT NULL and otherwise mapped to nothing, while the column Name is nullable. If the property is mapped to the column Name instead, replace c.DisplayName with c.Name in FindCustomersByName.",
    "UNVERIFIED PAGING: the extension method Page of Shop.Infrastructure is not in the input. It is assumed to be one-based, that is Skip((page - 1) * size).Take(size). If it is zero-based, the offset is page * size.",
    "UNVERIFIED DISCRIMINATOR: no configuration of Payment is in the input. The hierarchy is assumed to be mapped to the one table Payments with the default discriminator values, the class names, so card payments are the rows with Discriminator = 'CardPayment'.",
    "No configuration missing from the input is assumed to define a global query filter, a value converter or another column name.",
    "Payment is a concrete class instead of an abstract one, because Dapper has to instantiate it. FindPaymentsOfCustomer returns rows with the four members of Payment, without the subtype and its CardLast4 or Iban.",
    "FindPaymentsOfCustomer orders by PaidAt only, as the source does; the order of payments with an equal PaidAt is undefined in both.",
    "FindPaymentsOfCustomer has no discriminator filter, because Entity Framework Core adds none for the root of a hierarchy with a complete discriminator mapping.",
    "minAmount is sent as DECIMAL(18,2), the type Entity Framework Core is assumed to infer from the column Amount, so a value with more decimal places is adjusted by the driver as in the source.",
    "EndsWith is translated to LIKE with the wildcards in domain escaped; a null domain returns no row and an empty domain returns every customer.",
    "ShopContext and ShopProductConfiguration have no counterpart in Dapper; their mapping is contained in the SQL texts.",
    "The query files and classes are named after the source method with the suffix Query, as in the example."
  ]
}
```